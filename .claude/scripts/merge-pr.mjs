/**
 * Merges one pull request with the GitHub REST API after checking that it is ready.
 *
 * Usage: node .claude/scripts/merge-pr.mjs <owner/name> <number> <merge|squash>
 *
 * This is the only way the AI merges a pull request. The hook merge-guard.mjs asks the user before a merge into a
 * protected base and denies every other form of merge, so the values must be written as they are, one pull request
 * per command. REST is used because `gh pr merge` calls GraphQL, which cloud sessions refuse.
 *
 * Before merging, the script requires an open, non-draft pull request, finished and successful checks on the
 * latest commit, and no unresolved review thread. The squash title is built from the pull request title and number.
 *
 * Exit code: 0 when merged, 1 when not merged (the reason is printed), 2 for a usage error.
 */

import { execFileSync } from "node:child_process";
import { pathToFileURL } from "node:url";

const EXIT_MERGED = 0;
const EXIT_NOT_MERGED = 1;
const EXIT_USAGE = 2;
const GH_TIMEOUT_MS = 30000;
const PER_PAGE = 100;
// Check conclusions counted as passing. skipped and neutral are what a check reports when, for example, its paths filter kept it from running.
const PASSING_CONCLUSIONS = new Set(["success", "skipped", "neutral"]);

export const USAGE = "Usage: node .claude/scripts/merge-pr.mjs <owner/name> <number> <merge|squash>";

/**
 * Runs gh with the given arguments and returns stdout.
 *
 * @param {string[]} args The arguments of gh.
 * @returns {string} The standard output.
 */
function runGh(args) {
  return execFileSync("gh", args, { encoding: "utf8", timeout: GH_TIMEOUT_MS, stdio: ["ignore", "pipe", "pipe"] });
}

/**
 * Calls the GitHub REST API and parses the JSON answer.
 *
 * @param {(args: string[]) => string} gh The gh runner.
 * @param {string[]} args The arguments after "gh api".
 * @returns {any} The parsed answer.
 */
function api(gh, args) {
  return JSON.parse(gh(["api", ...args]));
}

/**
 * Parses the command-line arguments.
 *
 * @param {string[]} argv The arguments after the script path.
 * @returns {{repo: string, number: number, method: "merge" | "squash"} | null} The target, or null when invalid.
 */
export function parseArgs(argv) {
  if (3 !== argv.length) {
    return null;
  }
  const [repo, number, method] = argv;
  if (!/^[\w.-]+\/[\w.-]+$/.test(repo) || !/^[1-9][0-9]*$/.test(number) || !["merge", "squash"].includes(method)) {
    return null;
  }
  return { repo, number: Number(number), method };
}

/**
 * Lists the problems that stop the merge.
 *
 * @param {{pull: any, checkRuns: any[], status: any, threads: any[]}} state The pull request and its checks.
 * @returns {string[]} The reasons in Japanese. Empty when the pull request can be merged.
 */
export function blockers({ pull, checkRuns, checkTotal = checkRuns.length, workflows = 0, status, threads }) {
  const reasons = [];
  if ("open" !== pull.state) {
    reasons.push("The pull request is not open.");
  }
  if (pull.draft) {
    reasons.push("The pull request is a draft.");
  }
  if (checkTotal > checkRuns.length) {
    reasons.push(`There are ${checkTotal} checks, more than one request can read.`);
  }
  // Right after a push or after a pull request is opened, the checks may not exist yet even though there are workflows.
  if (0 === checkRuns.length && 0 === (status?.total_count ?? 0) && 0 < workflows) {
    reasons.push("No checks have been created yet. Run this again once CI has reported.");
  }
  const running = checkRuns.filter((run) => "completed" !== run.status).map((run) => run.name);
  if (0 < running.length) {
    reasons.push(`Checks are still running (${running.join(", ")}). Run this again once they have finished.`);
  }
  const failed = checkRuns
    .filter((run) => "completed" === run.status && !PASSING_CONCLUSIONS.has(run.conclusion))
    .map((run) => `${run.name}: ${run.conclusion}`);
  if (0 < failed.length) {
    reasons.push(`Some checks did not pass (${failed.join(", ")}).`);
  }
  // The legacy commit status stays pending when no status has been reported at all.
  if (0 < (status?.total_count ?? 0) && "success" !== status.state) {
    reasons.push(`The commit status is not success (${status.state}).`);
  }
  // A thread whose resolved state cannot be read is treated as unresolved.
  const unresolved = threads.filter((thread) => true !== (thread.is_resolved ?? thread.isResolved ?? thread.resolved));
  if (0 < unresolved.length) {
    reasons.push(`There are ${unresolved.length} unresolved review threads.`);
  }
  return reasons;
}

/**
 * Counts the active workflows written in .github/workflows/.
 *
 * Dependabot and other GitHub features add workflows under dynamic/, which never run on a pull request. Counting them
 * would stop every merge in a repository without CI.
 *
 * @param {{workflows?: {path?: string, state?: string}[]}} answer The answer of actions/workflows.
 * @returns {number} The number of workflows that can run on a pull request.
 */
function countPullRequestWorkflows(answer) {
  return (answer.workflows ?? []).filter(
    (workflow) => "active" === workflow.state && String(workflow.path ?? "").startsWith(".github/workflows/"),
  ).length;
}

/**
 * Reads the combined commit status, or null when the token may not read it.
 *
 * Tokens of cloud sessions can lack the statuses permission and get HTTP 403. The repositories run their CI as
 * GitHub Actions, which report check runs, so the merge is judged by the check runs alone in that case.
 *
 * @param {(args: string[]) => string} gh The gh runner.
 * @param {string} repo The repository.
 * @param {string} sha The commit.
 * @returns {any | null} The combined status, or null.
 */
function readStatus(gh, repo, sha) {
  try {
    return api(gh, [`repos/${repo}/commits/${sha}/status`]);
  } catch (error) {
    if (/\b403\b|not accessible/i.test(String(error?.message ?? error) + String(error?.stderr ?? ""))) {
      return null;
    }
    throw error;
  }
}

/**
 * Reads the review threads of a pull request.
 *
 * Cloud sessions serve them at the REST path pulls/<n>/ccr/review_threads. On other machines that path does not
 * exist, so GraphQL is used instead.
 *
 * @param {(args: string[]) => string} gh The gh runner.
 * @param {string} repo The repository.
 * @param {number} number The pull request number.
 * @returns {any[]} The threads.
 */
function readThreads(gh, repo, number) {
  try {
    return api(gh, [`repos/${repo}/pulls/${number}/ccr/review_threads`]);
  } catch {
    const [owner, name] = repo.split("/");
    const query =
      "query($owner:String!,$name:String!,$number:Int!){repository(owner:$owner,name:$name){pullRequest(number:$number){reviewThreads(first:100){nodes{isResolved}}}}}";
    const answer = api(gh, [
      "graphql",
      "-f",
      `query=${query}`,
      "-f",
      `owner=${owner}`,
      "-f",
      `name=${name}`,
      "-F",
      `number=${number}`,
    ]);
    return answer.data.repository.pullRequest.reviewThreads.nodes;
  }
}

/**
 * Checks the pull request and merges it when nothing stops it.
 *
 * @param {string[]} argv The arguments after the script path.
 * @param {{gh?: (args: string[]) => string, log?: (line: string) => void}} [io] The gh runner and the printer.
 * @returns {number} The exit code.
 */
export function run(argv, { gh = runGh, log = console.log } = {}) {
  const target = parseArgs(argv);
  if (null === target) {
    log(USAGE);
    return EXIT_USAGE;
  }
  const { repo, number, method } = target;
  let pull;
  let checkRuns;
  let checkTotal;
  let workflows = 0;
  let status;
  let threads;
  try {
    pull = api(gh, [`repos/${repo}/pulls/${number}`]);
    const sha = pull.head.sha;
    const runs = api(gh, [`repos/${repo}/commits/${sha}/check-runs?per_page=${PER_PAGE}`]);
    checkRuns = runs.check_runs;
    checkTotal = runs.total_count ?? checkRuns.length;
    if (0 === checkRuns.length) {
      workflows = countPullRequestWorkflows(api(gh, [`repos/${repo}/actions/workflows?per_page=${PER_PAGE}`]));
    }
    status = readStatus(gh, repo, sha);
    if (null === status) {
      log("The legacy commit status could not be read for lack of permission. The check runs decide.");
    }
    threads = readThreads(gh, repo, number);
  } catch (error) {
    log(
      `Pull request #${number} was not merged because its state could not be read. ${String(error?.message ?? error).split("\n")[0]}`,
    );
    return EXIT_NOT_MERGED;
  }
  const reasons = blockers({ pull, checkRuns, checkTotal, workflows, status, threads });
  if (0 < reasons.length) {
    log(`Pull request #${number} (base ${pull.base.ref}) was not merged.`);
    for (const reason of reasons) {
      log(`- ${reason}`);
    }
    return EXIT_NOT_MERGED;
  }
  // Passing sha makes GitHub refuse the merge if a commit was pushed after the checks above were read.
  const args = [
    "-X",
    "PUT",
    `repos/${repo}/pulls/${number}/merge`,
    "-f",
    `merge_method=${method}`,
    "-f",
    `sha=${pull.head.sha}`,
  ];
  if ("squash" === method) {
    args.push("-f", `commit_title=${pull.title} (#${number})`);
  }
  try {
    const answer = api(gh, args);
    log(`Merged pull request #${number} into ${pull.base.ref} (${method}, ${String(answer.sha ?? "").slice(0, 7)}).`);
    return EXIT_MERGED;
  } catch (error) {
    log(`GitHub refused to merge pull request #${number}. ${String(error?.message ?? error).split("\n")[0]}`);
    return EXIT_NOT_MERGED;
  }
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  process.exitCode = run(process.argv.slice(2));
}
