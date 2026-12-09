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
export function blockers({ pull, checkRuns, checkTotal = checkRuns.length, workflows = [], status, threads }) {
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
  if (0 === checkRuns.length && 0 === (status?.total_count ?? 0) && 0 < workflows.length) {
    reasons.push(
      `No checks have been created yet (workflows that run on this pull request: ${workflows.join(", ")}). Run this again once CI has reported.`,
    );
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

// GitHub matches paths filters against the first 300 changed files of a pull request only.
const PATH_FILTER_FILE_LIMIT = 300;
const PULL_REQUEST_EVENTS = new Set(["pull_request", "pull_request_target"]);
// Events that never put a check on the head commit of a pull request. Any event not listed here is assumed to.
const IGNORED_EVENTS = new Set([
  "branch_protection_rule",
  "delete",
  "discussion",
  "discussion_comment",
  "fork",
  "gollum",
  "issue_comment",
  "issues",
  "label",
  "merge_group",
  "milestone",
  "page_build",
  "public",
  "registry_package",
  "release",
  "repository_dispatch",
  "schedule",
  "watch",
  "workflow_call",
  "workflow_dispatch",
]);
const FILTER_KEYS = new Set(["paths", "paths-ignore", "branches", "branches-ignore"]);
const PUSH_FILTER_KEYS = new Set([...FILTER_KEYS, "tags", "tags-ignore"]);
// Keys that do not decide whether a workflow runs. types includes synchronize by default, and a list without it is not told apart here.
const OTHER_KEYS = new Set(["types"]);
// The cost of a match grows with the length of the pattern, so a pattern longer than this is not read.
const PATTERN_LENGTH_LIMIT = 200;

/**
 * Splits a GitHub filter pattern into tokens.
 *
 * `*` matches anything but `/`, `**` matches anything, `**` followed by a slash matches zero or more folders, and
 * `[...]` is a character class
 * (https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#filter-pattern-cheat-sheet).
 * `?`, `+` and `\` change the character before them, which is not read here: such a pattern throws, and the caller
 * then assumes the workflow may run.
 *
 * @param {string} pattern The pattern without a leading `!`.
 * @returns {Array<{kind: string, test?: (char: string) => boolean}>} The tokens.
 */
function tokenize(pattern) {
  if (PATTERN_LENGTH_LIMIT < pattern.length || /[?+\\]/.test(pattern)) {
    throw new Error(`Unreadable pattern: ${pattern}`);
  }
  const tokens = [];
  for (let i = 0; i < pattern.length; i++) {
    const char = pattern[i];
    if ("*" === char && "*" === pattern[i + 1] && "/" === pattern[i + 2]) {
      // **/ matches zero or more folders, so **/README.md also matches the README.md at the top.
      tokens.push({ kind: "folders" });
      i += 2;
    } else if ("*" === char && "*" === pattern[i + 1]) {
      tokens.push({ kind: "any" });
      i++;
    } else if ("*" === char) {
      tokens.push({ kind: "segment" });
    } else if ("[" === char) {
      const end = pattern.indexOf("]", i + 1);
      if (-1 === end) {
        throw new Error(`Unreadable pattern: ${pattern}`);
      }
      const set = new RegExp(`^${pattern.slice(i, end + 1)}$`);
      tokens.push({ kind: "char", test: (value) => set.test(value) });
      i = end;
    } else {
      tokens.push({ kind: "char", test: (value) => value === char });
    }
  }
  return tokens;
}

/**
 * Tells whether a GitHub filter pattern matches a whole path or branch name.
 *
 * The match is a table over pattern and value positions rather than a regular expression, so its time grows with the
 * product of the two lengths and a pattern from a pull request cannot make it hang.
 *
 * @param {string} pattern The pattern without a leading `!`.
 * @param {string} value The path or branch name.
 * @returns {boolean} Whether the pattern matches.
 */
export function globMatches(pattern, value) {
  const tokens = tokenize(pattern);
  // matches[i][j] tells whether tokens[i] onward match all of value[j] onward.
  const matches = Array.from({ length: tokens.length + 1 }, () => new Array(value.length + 1).fill(false));
  matches[tokens.length][value.length] = true;
  for (let i = tokens.length - 1; 0 <= i; i--) {
    const token = tokens[i];
    for (let j = value.length; 0 <= j; j--) {
      const char = value[j];
      if ("char" === token.kind) {
        matches[i][j] = j < value.length && token.test(char) && matches[i + 1][j + 1];
      } else if ("segment" === token.kind) {
        matches[i][j] = matches[i + 1][j] || (j < value.length && "/" !== char && matches[i][j + 1]);
      } else if ("any" === token.kind) {
        matches[i][j] = matches[i + 1][j] || (j < value.length && matches[i][j + 1]);
      } else {
        let found = matches[i + 1][j];
        for (let k = j; !found && k < value.length; k++) {
          found = "/" === value[k] && matches[i + 1][k + 1];
        }
        matches[i][j] = found;
      }
    }
  }
  return matches[0][0];
}

/**
 * Tells whether a filter list selects a value. A later pattern overrides an earlier one, and `!` excludes.
 *
 * @param {string[]} patterns The filter list.
 * @param {string} value A path or a branch name.
 * @returns {boolean} Whether the last pattern that matches includes the value.
 */
export function filterSelects(patterns, value) {
  let selected = false;
  for (const pattern of patterns) {
    const negated = pattern.startsWith("!");
    if (globMatches(negated ? pattern.slice(1) : pattern, value)) {
      selected = !negated;
    }
  }
  return selected;
}

/**
 * Reads one YAML scalar or flow sequence written on a single line.
 *
 * @param {string} text The value after the colon.
 * @returns {string[] | null} The items, or null when the text is not a plain scalar or flow sequence.
 */
function readInlineList(text) {
  const value = text.trim();
  if ("" === value) {
    return [];
  }
  // An unquoted *, & or ! is a YAML alias, anchor or tag, not part of a pattern.
  const unquote = (item) => {
    const trimmed = item.trim();
    const quoted = trimmed.match(/^(['"])(.*)\1$/);
    if (null !== quoted) {
      return quoted[2];
    }
    return /^[*&!]/.test(trimmed) || /['"]/.test(trimmed) ? null : trimmed;
  };
  if (value.startsWith("[") && value.endsWith("]")) {
    const inner = value.slice(1, -1).trim();
    if ("" === inner) {
      return [];
    }
    const items = inner.match(/\s*(?:'[^']*'|"[^"]*"|[^,'"]+)\s*(?:,|$)/g);
    if (null === items || items.join("") !== inner) {
      return null;
    }
    const values = items.map((item) => unquote(item.replace(/,$/, "")));
    return values.includes(null) ? null : values;
  }
  if (/^[\w.*/'"!-][^:{}[\]]*$/.test(value)) {
    const single = unquote(value);
    return null === single ? null : [single];
  }
  return null;
}

/**
 * Reads the triggers of a workflow file that can put a check on the head commit of a pull request.
 *
 * Only the forms these repositories use are read: `on:` as a scalar, a flow sequence, or a block mapping whose filters
 * are scalars, flow sequences or block sequences. Events that never check the head commit are left out. Anything else
 * returns null, and the caller then assumes the workflow may run, which keeps the merge blocked rather than letting it
 * through.
 *
 * @param {string} text The workflow file.
 * @returns {Map<string, Record<string, string[]>> | null} The pull_request, pull_request_target and push events and
 *   their filters, or null.
 */
export function readTriggers(text) {
  const lines = text
    .split(/\r?\n/)
    .map((line) => line.replace(/\s+#.*$/, ""))
    .filter((line) => "" !== line.trim() && !/^\s*#/.test(line));
  const start = lines.findIndex((line) => /^(?:on|"on"|'on'|true):/.test(line));
  if (-1 === start) {
    return null;
  }
  const triggers = new Map();
  const inline = lines[start].replace(/^[^:]+:/, "");
  if ("" !== inline.trim()) {
    const events = readInlineList(inline);
    if (null === events) {
      return null;
    }
    for (const event of events) {
      if (PULL_REQUEST_EVENTS.has(event) || "push" === event) {
        triggers.set(event, {});
      } else if (!IGNORED_EVENTS.has(event)) {
        return null;
      }
    }
    return triggers;
  }
  const body = [];
  for (const line of lines.slice(start + 1)) {
    if (!/^\s/.test(line)) {
      break;
    }
    body.push(line);
  }
  const indentOf = (line) => line.match(/^\s*/)[0].length;
  const eventIndent = body.length > 0 ? indentOf(body[0]) : 0;
  for (let i = 0; i < body.length; i++) {
    if (indentOf(body[i]) !== eventIndent) {
      continue;
    }
    const match = body[i].trim().match(/^([\w-]+):(.*)$/);
    if (null === match) {
      return null;
    }
    const [, event, rest] = match;
    if (IGNORED_EVENTS.has(event)) {
      continue;
    }
    if (!PULL_REQUEST_EVENTS.has(event) && "push" !== event) {
      return null;
    }
    if ("" !== rest.trim() && "{}" !== rest.trim() && "null" !== rest.trim()) {
      return null;
    }
    const allowed = "push" === event ? PUSH_FILTER_KEYS : FILTER_KEYS;
    const filters = {};
    let key = null;
    for (let j = i + 1; j < body.length && indentOf(body[j]) > eventIndent; j++) {
      const item = body[j].trim();
      if (item.startsWith("- ")) {
        if (null === key || null === filters[key]) {
          return null;
        }
        const values = readInlineList(item.slice(2));
        if (null === values || 1 !== values.length) {
          return null;
        }
        filters[key].push(values[0]);
        continue;
      }
      const option = item.match(/^([\w-]+):(.*)$/);
      if (null === option) {
        return null;
      }
      key = option[1];
      if (OTHER_KEYS.has(key)) {
        filters[key] = null;
        continue;
      }
      if (!allowed.has(key)) {
        return null;
      }
      const values = readInlineList(option[2]);
      if (null === values) {
        return null;
      }
      filters[key] = values;
    }
    for (const name of Object.keys(filters)) {
      if (null === filters[name]) {
        delete filters[name];
      } else if (0 === filters[name].length) {
        // How GitHub treats an empty filter has not been checked, so it blocks the merge.
        return null;
      }
    }
    triggers.set(event, filters);
  }
  return triggers;
}

/**
 * Tells whether a workflow can put a check on the head commit of a pull request, judged by its triggers and filters.
 *
 * A push is judged by the head branch alone. Its paths filters compare the commits of each push, which can differ from
 * the files of the pull request, so they are not used to rule the workflow out.
 *
 * @param {Map<string, Record<string, string[]>> | null} triggers The triggers, or null when they could not be read.
 * @param {{base: string, head: string, files: string[], filesComplete: boolean}} change The base and head branches
 *   and the changed files.
 * @returns {boolean} False only when the workflow surely does not run.
 */
export function mayRunOnPullRequest(triggers, { base, head, files, filesComplete }) {
  if (null === triggers) {
    return true;
  }
  for (const [event, filters] of triggers) {
    const isPush = "push" === event;
    const hasBranches = filters.branches || filters["branches-ignore"];
    // A push filtered by tags alone does not run for a push to a branch.
    if (isPush && !hasBranches && (filters.tags || filters["tags-ignore"])) {
      continue;
    }
    const branch = isPush ? head : base;
    if (filters.branches && !filterSelects(filters.branches, branch)) {
      continue;
    }
    if (filters["branches-ignore"] && filterSelects(filters["branches-ignore"], branch)) {
      continue;
    }
    if (isPush) {
      return true;
    }
    const paths = filters.paths;
    const ignored = filters["paths-ignore"];
    if (!paths && !ignored) {
      return true;
    }
    if (!filesComplete) {
      return true;
    }
    if (paths && files.some((file) => filterSelects(paths, file))) {
      return true;
    }
    if (ignored && files.some((file) => !filterSelects(ignored, file))) {
      return true;
    }
  }
  return false;
}

/**
 * Lists the workflows that can still produce checks on the pull request.
 *
 * Dependabot and other GitHub features add workflows under dynamic/, which never run on a pull request. A workflow
 * whose triggers or path filters exclude the pull request produces no check either, so a pull request that changes
 * only Markdown can have no checks at all.
 *
 * @param {(args: string[]) => string} gh The gh runner.
 * @param {string} repo The repository.
 * @param {any} pull The pull request.
 * @returns {string[]} The paths of the workflows that may run.
 */
function workflowsThatMayRun(gh, repo, pull) {
  const active = (api(gh, [`repos/${repo}/actions/workflows?per_page=${PER_PAGE}`]).workflows ?? []).filter(
    (workflow) => "active" === workflow.state && String(workflow.path ?? "").startsWith(".github/workflows/"),
  );
  if (0 === active.length) {
    return [];
  }
  const files = [];
  const changed = pull.changed_files ?? Infinity;
  let fetched = 0;
  if (changed <= PATH_FILTER_FILE_LIMIT) {
    for (let page = 1; fetched < changed; page++) {
      const batch = api(gh, [`repos/${repo}/pulls/${pull.number}/files?per_page=${PER_PAGE}&page=${page}`]);
      if (0 === batch.length) {
        break;
      }
      fetched += batch.length;
      files.push(...batch.flatMap((file) => [file.filename, file.previous_filename].filter(Boolean)));
    }
  }
  const change = { base: pull.base.ref, head: pull.head.ref, files, filesComplete: changed <= fetched };
  // pull_request runs the head version of a workflow and pull_request_target the base version. Both are read, and either one running blocks the merge.
  const refs = [pull.head.sha, pull.base.sha ?? pull.base.ref];
  return active
    .filter((workflow) =>
      refs.some((ref) => {
        try {
          const content = api(gh, [`repos/${repo}/contents/${workflow.path}?ref=${ref}`]).content ?? "";
          return mayRunOnPullRequest(readTriggers(Buffer.from(content, "base64").toString("utf8")), change);
        } catch {
          // A workflow or pattern that cannot be read counts as one that may run, so the merge is blocked rather than let through.
          return true;
        }
      }),
    )
    .map((workflow) => workflow.path);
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
  let workflows = [];
  let status;
  let threads;
  try {
    pull = api(gh, [`repos/${repo}/pulls/${number}`]);
    const sha = pull.head.sha;
    const runs = api(gh, [`repos/${repo}/commits/${sha}/check-runs?per_page=${PER_PAGE}`]);
    checkRuns = runs.check_runs;
    checkTotal = runs.total_count ?? checkRuns.length;
    if (0 === checkRuns.length) {
      workflows = workflowsThatMayRun(gh, repo, pull);
    }
    status = readStatus(gh, repo, sha);
    if (null === status) {
      log(
        "The legacy commit status could not be read for lack of permission. The check runs decide.",
      );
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
