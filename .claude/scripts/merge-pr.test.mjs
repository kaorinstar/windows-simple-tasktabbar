import assert from "node:assert/strict";
import { test } from "node:test";

import { blockers, filterSelects, mayRunOnPullRequest, parseArgs, readTriggers, run, USAGE } from "./merge-pr.mjs";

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
    number: 12,
    changed_files: (state.files ?? ["app/Models/User.php"]).length,
    ...state.pull,
  };
  const workflowFiles = state.workflowFiles ?? {};
  const answers = [
    [/\/pulls\/\d+$/, pull],
    [
      /\/check-runs/,
      {
        check_runs: state.checkRuns ?? [{ name: "checks", status: "completed", conclusion: "success" }],
        total_count: state.checkTotal,
      },
    ],
    [/\/pulls\/\d+\/files/, (state.files ?? ["app/Models/User.php"]).map((filename) => ({ filename }))],
    [/\/contents\//, null],
    [
      /\/actions\/workflows/,
      {
        workflows: Array.from({ length: state.workflows ?? 0 }, () => ({
          path: ".github/workflows/checks.yml",
          state: "active",
        }))
          .concat(Object.keys(workflowFiles).map((path) => ({ path, state: "active" })))
          .concat(state.extraWorkflows ?? []),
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
      if (pattern.test(path) && /\/contents\//.test(path)) {
        const file = path.replace(/^.*\/contents\/|\?.*$/g, "");
        const ref = path.replace(/^.*[?&]ref=/, "");
        const files = ref === pull.base.ref && state.baseWorkflowFiles ? state.baseWorkflowFiles : workflowFiles;
        const yaml = files[file] ?? "on:\n  pull_request:\n";
        if (yaml instanceof Error) {
          throw yaml;
        }
        return JSON.stringify({ content: Buffer.from(yaml).toString("base64") });
      }
      if (pattern.test(path) && state.filePages && /\/pulls\/\d+\/files/.test(path)) {
        return JSON.stringify(state.filePages[Number(path.replace(/^.*[?&]page=/, "")) - 1] ?? []);
      }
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

const CI_IGNORING_DOCS =
  "on:\n  pull_request:\n    types: [opened, synchronize]\n    paths-ignore:\n      - '**/*.md'\n      - 'docs/**'\n";

test("merges a pull request whose files all match paths-ignore, even with no checks", () => {
  const { gh } = fakeGh({
    checkRuns: [],
    files: ["CLAUDE.md", "docs/writing-guide.md"],
    workflowFiles: { ".github/workflows/ci.yml": CI_IGNORING_DOCS },
  });
  assert.equal(run(["o/r", "12", "merge"], { gh, log: () => {} }), 0);
});

test("names the workflow and stops when one should run but no checks exist", () => {
  const { gh, calls } = fakeGh({
    checkRuns: [],
    files: ["CLAUDE.md", "app/Models/User.php"],
    workflowFiles: { ".github/workflows/ci.yml": CI_IGNORING_DOCS },
  });
  const lines = [];
  assert.equal(run(["o/r", "12", "merge"], { gh, log: (line) => lines.push(line) }), 1);
  assert.match(lines.join("\n"), /\.github\/workflows\/ci\.yml/);
  assert.ok(!calls.some((args) => args.includes("PUT")));
});

test("counts renamed files once and stops when the file list could not be read to the end", () => {
  const { gh } = fakeGh({
    checkRuns: [],
    pull: { changed_files: 2 },
    filePages: [[{ filename: "docs/new.md", previous_filename: "docs/old.md" }]],
    workflowFiles: { ".github/workflows/ci.yml": CI_IGNORING_DOCS },
  });
  const lines = [];
  assert.equal(run(["o/r", "12", "merge"], { gh, log: (line) => lines.push(line) }), 1);
  assert.match(lines.join("\n"), /ci\.yml/);
});

test("stops on a workflow that cannot be fetched or whose triggers cannot be read", () => {
  for (const yaml of [new Error("not found"), "on:\n  pull_request:\n    paths: ${{ x }}\n", "name: x\n"]) {
    const { gh } = fakeGh({ checkRuns: [], files: ["README.md"], workflowFiles: { ".github/workflows/x.yml": yaml } });
    assert.equal(run(["o/r", "12", "merge"], { gh, log: () => {} }), 1, String(yaml));
  }
});

test("stops on a workflow that runs on a push to the head branch, whatever its pull request triggers", () => {
  const { gh } = fakeGh({
    checkRuns: [],
    files: ["README.md"],
    workflowFiles: { ".github/workflows/ci.yml": "on:\n  push:\n    branches: ['**']\n" },
  });
  assert.equal(run(["o/r", "12", "merge"], { gh, log: () => {} }), 1);
});

test("stops when the base version of a workflow runs (pull_request_target runs the base version)", () => {
  const { gh } = fakeGh({
    checkRuns: [],
    files: ["README.md"],
    workflowFiles: { ".github/workflows/ci.yml": CI_IGNORING_DOCS },
    baseWorkflowFiles: { ".github/workflows/ci.yml": "on:\n  pull_request_target:\n" },
  });
  assert.equal(run(["o/r", "12", "merge"], { gh, log: () => {} }), 1);
});

test("filterSelects matches the way GitHub does (**/ also matches the top level, ! excludes)", () => {
  assert.equal(filterSelects(["**/*.md"], "CLAUDE.md"), true);
  assert.equal(filterSelects(["**/*.md"], "docs/a/b.md"), true);
  assert.equal(filterSelects(["*.md"], "docs/a.md"), false);
  assert.equal(filterSelects(["docs/**"], "docs/a/b.php"), true);
  assert.equal(filterSelects(["resources/**/*.js"], "resources/js/app.js"), true);
  assert.equal(filterSelects(["hooks/table-hscroll*.blade.php"], "hooks/table-hscroll-x.blade.php"), true);
  assert.equal(filterSelects(["docs/**", "!docs/keep.md"], "docs/keep.md"), false);
  assert.equal(filterSelects(["a.b"], "aXb"), false);
  assert.equal(filterSelects(["v[0-9]*"], "v1.2"), true);
  assert.throws(() => filterSelects(["file?.md"], "file.md"));
  assert.throws(() => filterSelects(["a+.md"], "aaa.md"));
  assert.throws(() => filterSelects(["a[b"], "ab"));
});

test("filterSelects stays fast on deep paths and patterns with many *", () => {
  const started = Date.now();
  const deep = `${"a/".repeat(60)}y`;
  assert.equal(filterSelects(["**/**/**/**/**/**/**/x"], deep), false);
  assert.equal(filterSelects([`${"*a".repeat(20)}*b`], "a".repeat(150)), false);
  assert.ok(Date.now() - started < 1000);
});

test("readTriggers reads the forms in use and returns null for the rest", () => {
  assert.deepEqual(
    [...readTriggers("on: [push, pull_request]\n")],
    [
      ["push", {}],
      ["pull_request", {}],
    ],
  );
  assert.deepEqual([...readTriggers("on: push\n")], [["push", {}]]);
  assert.equal(readTriggers("on: [check_suite]\n"), null);
  assert.equal(readTriggers("on:\n  workflow_run:\n    workflows: [ci]\n"), null);
  assert.deepEqual([...readTriggers("on:\n  push:\n    tags: ['v*']\n")], [["push", { tags: ["v*"] }]]);
  assert.deepEqual(
    [...readTriggers("on:\n  pull_request:\n    paths: ['a,b/**', c]\n")],
    [["pull_request", { paths: ["a,b/**", "c"] }]],
  );
  assert.equal(readTriggers("on:\n  pull_request:\n    paths: *docs\n"), null);
  assert.equal(readTriggers("on:\n  pull_request:\n    paths: []\n"), null);
  assert.equal(readTriggers("on:\n  pull_request:\n    paths:\n"), null);
  assert.deepEqual([...readTriggers("on:\n  schedule:\n    - cron: '0 0 * * *'\n  workflow_dispatch:\n")], []);
  assert.deepEqual(
    [...readTriggers("'on':\n  # note\n  pull_request:\n    branches: [main]\n    paths:\n      - 'src/**' # note\n")],
    [["pull_request", { branches: ["main"], paths: ["src/**"] }]],
  );
  assert.equal(readTriggers("name: x\n"), null);
  assert.equal(readTriggers("on:\n  pull_request: {types: [opened]}\n"), null);
  assert.equal(readTriggers("on:\n  pull_request:\n    paths-ignore: '**/*.md'\n    unknown: x\n"), null);
});

test("mayRunOnPullRequest considers the base branch and diffs over 300 files", () => {
  const change = { base: "develop", files: ["README.md"], filesComplete: true };
  assert.equal(mayRunOnPullRequest(new Map([["pull_request", { branches: ["main"] }]]), change), false);
  assert.equal(mayRunOnPullRequest(new Map([["pull_request", { "branches-ignore": ["develop"] }]]), change), false);
  assert.equal(mayRunOnPullRequest(new Map([["pull_request", { branches: ["develop"] }]]), change), true);
  assert.equal(mayRunOnPullRequest(new Map([["pull_request", { "paths-ignore": ["**/*.md"] }]]), change), false);
  assert.equal(
    mayRunOnPullRequest(new Map([["pull_request", { "paths-ignore": ["**/*.md"] }]]), {
      ...change,
      filesComplete: false,
    }),
    true,
  );
  assert.equal(mayRunOnPullRequest(new Map(), change), false);
  const pushed = { ...change, head: "fix/1-x" };
  assert.equal(mayRunOnPullRequest(new Map([["push", { branches: ["main"] }]]), pushed), false);
  assert.equal(mayRunOnPullRequest(new Map([["push", { branches: ["**"] }]]), pushed), true);
  assert.equal(mayRunOnPullRequest(new Map([["push", {}]]), pushed), true);
  assert.equal(mayRunOnPullRequest(new Map([["push", { tags: ["v*"] }]]), pushed), false);
  assert.equal(mayRunOnPullRequest(new Map([["push", { branches: ["fix/**"], paths: ["src/**"] }]]), pushed), true);
  assert.equal(mayRunOnPullRequest(null, change), true);
});
