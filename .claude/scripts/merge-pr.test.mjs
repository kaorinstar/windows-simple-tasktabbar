import assert from "node:assert/strict";
import { test } from "node:test";

import { blockers, parseArgs, run, USAGE } from "./merge-pr.mjs";

const SHA = "abc1234def";

/**
 * Builds a fake gh that answers the REST paths of one pull request.
 *
 * @param {{pull?: object, checkRuns?: object[], status?: object, threads?: object[] | Error, merge?: object | Error}} [state] The answers.
 * @returns {{gh: (args: string[]) => string, calls: string[][]}} The runner and the recorded calls.
 */
function fakeGh(state = {}) {
  const calls = [];
  const pull = {
    state: "open",
    draft: false,
    title: "Title",
    base: { ref: "develop" },
    head: { sha: SHA },
    ...state.pull,
  };
  const answers = [
    [/\/pulls\/\d+$/, pull],
    [
      /\/check-runs/,
      {
        check_runs: state.checkRuns ?? [{ name: "checks", status: "completed", conclusion: "success" }],
        total_count: state.checkTotal,
      },
    ],
    [
      /\/actions\/workflows/,
      {
        workflows: Array.from({ length: state.workflows ?? 0 }, () => ({
          path: ".github/workflows/checks.yml",
          state: "active",
        })).concat(state.extraWorkflows ?? []),
      },
    ],
    [/\/status$/, state.status ?? { state: "pending", total_count: 0 }],
    [/\/ccr\/review_threads$/, state.threads ?? []],
    [/\/merge$/, state.merge ?? { sha: "fedcba9876", merged: true }],
  ];
  const gh = (args) => {
    calls.push(args);
    const path = args.find((arg) => arg.startsWith("repos/")) ?? args[1];
    for (const [pattern, answer] of answers) {
      if (pattern.test(path)) {
        if (answer instanceof Error) {
          throw answer;
        }
        return JSON.stringify(answer);
      }
    }
    throw new Error(`unexpected ${args.join(" ")}`);
  };
  return { gh, calls };
}

test("Missing or malformed arguments print the usage and exit 2", () => {
  for (const argv of [
    [],
    ["o/r", "5"],
    ["o/r", "5", "rebase"],
    ["o", "5", "merge"],
    ["o/r", "05", "merge"],
    ["o/r", "$n", "merge"],
    ["o/r", "5", "merge", "x"],
  ]) {
    const lines = [];
    assert.equal(
      run(argv, { gh: () => assert.fail("gh must not be called"), log: (line) => lines.push(line) }),
      2,
      argv.join(" "),
    );
    assert.deepEqual(lines, [USAGE]);
    assert.equal(parseArgs(argv), null);
  }
});

test("A ready pull request is merged with its sha", () => {
  const { gh, calls } = fakeGh();
  const lines = [];
  assert.equal(run(["o/r", "12", "merge"], { gh, log: (line) => lines.push(line) }), 0);
  const merge = calls.at(-1);
  assert.deepEqual(merge, [
    "api",
    "-X",
    "PUT",
    "repos/o/r/pulls/12/merge",
    "-f",
    "merge_method=merge",
    "-f",
    `sha=${SHA}`,
  ]);
  assert.match(lines[0], /into develop/);
});

test("The squash title is built from the pull request title and number", () => {
  const { gh, calls } = fakeGh({ pull: { title: "Fix login" } });
  assert.equal(run(["o/r", "12", "squash"], { gh, log: () => {} }), 0);
  assert.deepEqual(calls.at(-1).slice(-2), ["-f", "commit_title=Fix login (#12)"]);
});

test("Running or failed checks block the merge", () => {
  for (const checkRuns of [
    [{ name: "checks", status: "in_progress", conclusion: null }],
    [{ name: "checks", status: "queued", conclusion: null }],
    [{ name: "checks", status: "completed", conclusion: "failure" }],
    [{ name: "lint", status: "completed", conclusion: "cancelled" }],
  ]) {
    const { gh, calls } = fakeGh({ checkRuns });
    assert.equal(run(["o/r", "12", "merge"], { gh, log: () => {} }), 1);
    assert.ok(!calls.some((args) => args.includes("PUT")), JSON.stringify(checkRuns));
  }
});

test("Skipped checks, and a repository without workflows, do not block the merge", () => {
  for (const checkRuns of [[{ name: "dusk", status: "completed", conclusion: "skipped" }], []]) {
    const { gh } = fakeGh({ checkRuns });
    assert.equal(run(["o/r", "12", "merge"], { gh, log: () => {} }), 0);
  }
});

test("A commit status other than success blocks the merge", () => {
  const { gh } = fakeGh({ status: { state: "failure", total_count: 1 } });
  assert.equal(run(["o/r", "12", "merge"], { gh, log: () => {} }), 1);
});

test("Unresolved threads, and threads whose state cannot be read, block the merge", () => {
  for (const threads of [[{ is_resolved: false }], [{ isResolved: false }], [{}]]) {
    const { gh } = fakeGh({ threads });
    assert.equal(run(["o/r", "12", "merge"], { gh, log: () => {} }), 1, JSON.stringify(threads));
  }
  const { gh } = fakeGh({ threads: [{ is_resolved: true }, { isResolved: true }] });
  assert.equal(run(["o/r", "12", "merge"], { gh, log: () => {} }), 0);
});

test("A closed or draft pull request is not merged", () => {
  for (const pull of [{ state: "closed" }, { draft: true }]) {
    const { gh } = fakeGh({ pull });
    assert.equal(run(["o/r", "12", "merge"], { gh, log: () => {} }), 1);
  }
});

test("An unreadable state or a refusal from GitHub exits 1", () => {
  const { gh } = fakeGh({ threads: new Error("not found") });
  // Without the ccr path and without GraphQL, the threads cannot be read.
  assert.equal(run(["o/r", "12", "merge"], { gh, log: () => {} }), 1);
  const refused = fakeGh({ merge: new Error("Head branch was modified") });
  assert.equal(run(["o/r", "12", "merge"], { gh: refused.gh, log: () => {} }), 1);
});

test("blockers returns nothing when there is no problem", () => {
  const pull = { state: "open", draft: false };
  assert.deepEqual(blockers({ pull, checkRuns: [], status: { total_count: 0, state: "pending" }, threads: [] }), []);
});

test("No checks while workflows exist blocks the merge", () => {
  const { gh, calls } = fakeGh({ checkRuns: [], workflows: 2 });
  assert.equal(run(["o/r", "12", "merge"], { gh, log: () => {} }), 1);
  assert.ok(!calls.some((args) => args.includes("PUT")));
});

test("More checks than one request can read blocks the merge", () => {
  const { gh } = fakeGh({ checkTotal: 150 });
  assert.equal(run(["o/r", "12", "merge"], { gh, log: () => {} }), 1);
});

test("A commit status unreadable for lack of permission leaves the decision to the checks", () => {
  const { gh } = fakeGh({ status: new Error("Resource not accessible by integration (HTTP 403)") });
  const lines = [];
  assert.equal(run(["o/r", "12", "merge"], { gh, log: (line) => lines.push(line) }), 0);
  assert.match(lines[0], /could not be read for lack of permission/);
  const other = fakeGh({ status: new Error("Not Found (HTTP 404)") });
  assert.equal(run(["o/r", "12", "merge"], { gh: other.gh, log: () => {} }), 1);
});

test("No status, no checks and existing workflows block the merge", () => {
  const { gh } = fakeGh({ checkRuns: [], workflows: 1, status: new Error("HTTP 403") });
  assert.equal(run(["o/r", "12", "merge"], { gh, log: () => {} }), 1);
});

test("Dynamic workflows such as Dependabot's, and disabled workflows, are not counted", () => {
  const { gh } = fakeGh({
    checkRuns: [],
    extraWorkflows: [
      { path: "dynamic/dependabot/dependabot-updates", state: "active" },
      { path: ".github/workflows/old.yml", state: "disabled_manually" },
    ],
  });
  assert.equal(run(["o/r", "12", "merge"], { gh, log: () => {} }), 0);
});
