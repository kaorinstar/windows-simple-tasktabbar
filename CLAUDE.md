# CLAUDE.md

Guidance for AI coding assistants working in this repository.

## What this application is

A slim always-on bar above the Windows taskbar that shows every open window as a Chrome-style
tab.

**The problem it solves is that the window you want to switch to keeps ending up behind the
one you were just using.** Merging several windows into one container is deliberately out of
scope. This application only displays windows and switches between them. Do not change that
decision.

## Language policy

- **All code, comments, identifiers, commit messages, and documentation are written in
  English.** This project is published publicly.
- A file whose name ends `.ja.md` is the Japanese translation of the file beside it:
  `README.ja.md`, `docs/architecture.ja.md`, `version.ja.md` and `SECURITY.ja.md`. When you change
  the English file, update its translation in the same commit so the two stay in sync.
- **User-facing strings are never written where they are drawn.** Each one has a name in
  `src/WindowsSimpleTaskTabBar.Core/Localization/StringId.cs` and a line in every table in
  `UiStrings.cs`. English is the source language and the fallback. A name left out of a table
  fails the tests, so a string added to one table is added to all of them in the same commit.
- The interface is written in the twelve languages of #35. A thirteenth costs one table in
  `UiStrings.cs` and one row in `Languages.All`, and nothing else. Keep that property.
- **A translation follows the words the platform already uses.** Before writing or changing a
  table, look up what the same thing is called in that language by Windows 11's own settings,
  File Explorer and the taskbar menus, and by Edge and Chrome for anything to do with tabs. The
  term already on the user's screen beats a literal rendering of the English, and "nobody here
  reads that language" is a reason to go and look it up rather than a reason to leave it. English
  and Japanese are the two anyone here reads, so every other table is checked against those
  sources; a correction from someone who reads the language settles it over any of this.

## Nothing private in a public place

This repository is public, so its issues, pull requests, comments, commit messages, code and
documentation never contain the name, link, number or contents of a private repository, or the name
of a customer. When something is adapted from a private repository, write "from another repository"
and explain what matters here. An edit does not remove the old text: a body or comment keeps its
edit history, and a pull request keeps its commits. Check the text before it is sent.

## Build and test

```
dotnet restore
dotnet build -c Release -warnaserror
dotnet test -c Release
```

Warnings are treated as errors. Do not call a task finished while a warning remains.

Producing the executable that is actually distributed:

```
dotnet publish src/WindowsSimpleTaskTabBar/WindowsSimpleTaskTabBar.csproj -c Release -f net48 -o artifacts
```

A release carries that executable three ways: on its own, inside a portable ZIP, and inside an
installer built from `installer/WindowsSimpleTaskTabBar.iss` by Inno Setup, which runs on Windows
only. `release.yml` assembles all three; there is nothing to build here for the other two.

## Verification

Layout and activation behaviour cannot be confirmed by building alone. After changing code,
state clearly what a human needs to check by running the application. "It builds" is not the
same as "it works".

## Asking the user to do something

This application only runs on Windows, and the environment an assistant works in usually cannot
run it. Anything that needs a real machine is handed to the user, so writing that hand-off is
part of the work rather than an afterthought.

Give them this, in this order, and nothing else:

1. **What to do**, numbered in the order it is performed.
2. **The exact URL** for anything on GitHub. Never "from the Actions tab" or "in the settings":
   paste the link.
3. **Commands that can be pasted as they are**, with the branch name and the paths already
   filled in. Not a template with a placeholder left in it.
4. **What to look at**, phrased so the answer is yes or no.
5. **What to send back** when the answer is no.

Leave out the design, the reasoning, and anything already reported. If the reasoning matters it
belongs in the pull request, not in the instruction. A person who has to scroll past an
explanation to find the command has been given a worse instruction, not a fuller one.

### Handing over a build to test

Two routes. Give whichever fits, with the branch name already substituted, and do not make the
reader choose between them without saying which one you mean.

**From GitHub, when there is no .NET SDK on the Windows machine**

1. Open https://github.com/kaorinstar/windows-simple-tasktabbar/actions/workflows/release.yml
2. **Run workflow** → Branch: the branch to test → **Run workflow**. There are no other inputs.
3. When the run finishes, open it and download the artifact named `WindowsSimpleTaskTabBar`
   from the Artifacts section at the bottom of the page.
4. Unzip it. It holds the three files a release carries: `WindowsSimpleTaskTabBar.exe`, which is
   the net48 build and the one that ships, the installer, and the portable ZIP. To test the
   application itself, run the executable.

A manual run publishes nothing. It stamps the version from `Directory.Build.props` and creates
no release; only pushing a `v*` tag does that.

**On a Windows machine with the .NET 8 SDK**

```
git fetch origin <branch>
git checkout <branch>
dotnet publish src/WindowsSimpleTaskTabBar/WindowsSimpleTaskTabBar.csproj -c Release -f net48 -o artifacts
```

The executable is `artifacts\WindowsSimpleTaskTabBar.exe`.

**`build.yml` is not a route to a build.** It compiles and tests and then packages nothing, so
there is no artifact on it to download. Do not send anyone to a `build.yml` run for a file.

## When the user raises a problem

1. Decide whether it is an incidental fix.
2. **An incidental fix** is committed on the branch already in progress, as a commit of its own
   whose subject starts `Incidentally,`, and listed in the pull request. It gets no issue.
3. **Anything else gets an issue, filed without asking first.** A new feature or a change in how
   the application behaves takes the shape of `.github/ISSUE_TEMPLATE/feature.md`, with sections
   1-8 filled in. Everything else takes the shape of `.github/ISSUE_TEMPLATE/task.md`: `Problem`,
   `Proposal`, `Notes`, `Done when`.
4. Link the issue and stop. The user reads it.
5. **Once the user says it is right**, create the branch and start. If they ask for changes, edit
   the issue and stop again.

An incidental fix meets all three of these: a branch is already in progress; it needs no
explanation to be seen as right — a typo, a comment, a dead link, a stale number or name; and it
changes no behaviour and no string a user sees. **When in doubt it is not one.** A change to a
string in `UiStrings.cs` is never one, because it has to be made in every table.

Stopping at step 4 is the only stop before the work, except when a change in behaviour that has not
been approved turns up (see "A change in how the application behaves for its users").
Filing the issue is not a question to ask:
what the user is asked to judge is the issue as written, which is quicker to check than a draft
in the conversation and is already where the work will be tracked.

A feature issue is linked only once all eight sections are filled in, and approving it approves the
scope as written: what it changes, what it leaves out, and its appetite, the most time it is worth.
When the work runs past the appetite, the scope is cut rather than the time extended, and what was
cut is left as a comment on the issue. The sections follow Shape Up's appetite, no-gos and rabbit
holes (https://basecamp.com/shapeup/1.2-chapter-03, https://basecamp.com/shapeup/1.5-chapter-06).

A proposal for a mechanism or a working rule, in an issue or anywhere else, starts from the form in
common use. Check it in a primary source first and cite the URL in the proposal.

### A problem found while working on something else

The goal is what the user first asked for, plus the issues approved when the work started. Only the
user adds to it. A defect found along the way, including one from a review, is handled as follows,
whether or not it was there before:

1. One caused by the current change is fixed.
2. One that has to be fixed before the goal can be finished is fixed, and the reason is stated. So is
   the same defect the goal fixes when it is in another field of the same window.
3. Anything else is filed as an issue and left there: no further investigation, no fix, and the pull
   request is not widened for it. File only what happens in ordinary use. That includes a documented
   step that fails when followed, a check that gives a wrong result and a tool that does not run; it
   does not include typos or dated wording. A problem that needs rare conditions is not filed, but
   one that loses user data for good gets one line in the final report. **A vulnerability is never
   written in a public issue; tell the user directly.** A matter of taste is not filed.

When the user says to go ahead with an issue filed under 3, say that it is outside the goal and ask
once whether to do it in this session. A report lists what is left of the goal separately from what
was only filed. When nothing is left of the goal, stop, and do not suggest further work. A request
to investigate ends with the findings; filing and fixing wait until they are asked for.

### A change in how the application behaves for its users

A change to what the user sees or does (the steps, the text, defaults, shortcuts, saved settings, what
is accepted, what happens on its own) is **explained and approved before the work starts**, even when
it comes from a bug fix or a security fix.

- Look first for a fix that leaves the behaviour alone. If there is none, stop before writing it and
  explain what happens now, what would happen instead, who is affected and when, the risk of leaving
  it, and the alternatives.
- The choices always include "leave the behaviour as it is". An urgent risk is reported first, never
  changed silently.
- When it is unclear whether the present behaviour is intended, treat it as intended.
- An approved issue that already states the change needs no second approval.

### Listing the failure cases before writing behaviour

Before writing code that changes how the application behaves, list the cases in which it could go
wrong, and write them down as the test list first. Then write the behaviour to satisfy that list.

### A requirement too large for one issue

A requirement that does not fit "one session and one pull request, checked by a test or by a hand
check on Windows" is split into a parent issue and sub-issues. Piling it into one issue runs past
the appetite and leaves no way to see how much of it is done.

- **The parent** holds sections 1-8 for the whole requirement, has "the sub-issues are closed in
  dependency order" under Done when, and lists the sub-issues in dependency order as a checklist.
- **Each sub-issue** opens with `Parent: #n` and `Depends on: #n`, has its own sections 1-8, and an
  appetite of one session at most.
- **One sub-issue, one branch, one pull request.** The branch takes the sub-issue's number; the pull
  request says `Closes #sub-issue` and `Refs #parent`. The parent is closed once every sub-issue is.
- **Link them with GitHub's sub-issue feature.** A number written in the body does not make an issue
  a sub-issue, and the parent then shows no progress. The API takes the issue's ID, not its number:

  ```
  gh api repos/{owner}/{repo}/issues/<parent>/sub_issues \
    -F sub_issue_id="$(gh api repos/{owner}/{repo}/issues/<sub-issue> --jq .id)"
  ```

- **One approval.** The parent and its sub-issues are filed together, and approving the parent
  approves every sub-issue, so step 4 stays the only stop. A sub-issue added later is the only one
  checked on its own.
- **Work found later** becomes another sub-issue only when the parent's goal cannot be finished
  without it. Anything else is filed as a separate issue and not started.

These are the tracking issues "Not yet implemented" points to. Sources for the shape: GitHub's
sub-issues, "to break down larger pieces of work into tasks"
(https://docs.github.com/en/issues/tracking-your-work-with-issues/using-issues/adding-sub-issues),
and Shape Up's scopes, which "can be finished independently of each other"
(https://basecamp.com/shapeup/3.3-chapter-12).

## Design rules

Full details are in `docs/architecture.md`. The three rules that matter most:

1. **All `DllImport` declarations live in `Interop/NativeMethods.cs`.** Do not add them
   elsewhere.
2. **Logic independent of the UI and the Windows API goes in
   `src/WindowsSimpleTaskTabBar.Core/`.** Code placed there is testable on any platform.
   Consider it first when adding new calculations.
3. **Core sources are compiled into the application rather than referenced as a DLL.** This
   keeps distribution to a single executable. Do not change it to a project reference.

Calls flow in one direction only:

```
Program.cs → UI/BarHost.cs → UI/MainForm.cs → Services/WindowService.cs → Interop/NativeMethods.cs
                                    ↓
                     Core/Layout/TabStrip.cs, Core/Layout/BarMetrics.cs
```

`BarHost` is the application and `MainForm` is one bar. There is one host and one bar per
monitor, and the host owns everything there is one of: the settings, the tray icon, the caches,
the event hooks and the timer.

## Conventions

- Line endings are LF, except `.bat`, `.cmd`, and `.ps1`, which use CRLF. This is enforced by
  `.gitattributes`.
- Branch names are `<type>/<issue number>-<short description>`, for example `fix/18-tab-layout`,
  `feat/13-tray-icon`, `ci/27-split-workflow`, `docs/20-version-file`. The types are `feat`,
  `fix`, `docs`, `ci` and `chore`. Drop the issue number when the work has no issue.
  A Claude Code session is assigned a `claude/...` branch by default. **That name is not part of
  this convention** — it describes the session rather than the change. Point it out and move the
  work to a branch that follows the convention before pushing.
- Run git as `git -C <path>`. Do not `cd` into another directory and then run git: Claude Code
  asks for approval every time, because git there could run that directory's hooks
  (https://code.claude.com/docs/en/permissions, "Read-only commands").
  The PreToolUse hook `.claude/hooks/block-cd-git.mjs` blocks a command that puts `cd` and git together, before it runs.
- Merge a pull request with `node .claude/scripts/merge-pr.mjs <owner/name> <number> squash`, one
  pull request per command (this repository allows squash merges only), every value written out and nothing chained to it. The script uses REST
  alone, because `gh pr merge` calls GraphQL and cloud sessions refuse it, and it merges nothing
  while a check on the head commit is running or failed or a review thread is unresolved.
  **Merge only when the user has asked for that merge in the conversation** (for example "merge
  it", or "through merge" given before the work starts). The PreToolUse hook
  `.claude/hooks/merge-guard.mjs` does not ask before a merge here (see "Branches" below), and
  denies any other form of merge with the reason sent back to the assistant. A deny is used because the reason of an ask is shown to the user alone,
  so the assistant kept writing the same command (https://code.claude.com/docs/en/hooks,
  "PreToolUse decision control"; #159).
- **Branches.** Compare this list before copying a rule or a setting from another repository, so
  that a rule written for a different set of branches is not carried over.
  - Long-lived branches: `main` only.
  - Working branches: `<type>/<issue number>-<short description>` (above), plus Dependabot's own
    `dependabot/...`. All are merged into `main` through a pull request.
  - Branches whose merges the hook confirms: none. `.claude/settings.json` sets
    `CLAUDE_CONFIRM_MERGE_BASES` to an empty value under `env`, so a merge through
    `merge-pr.mjs` is not confirmed by the hook; the user's instruction in the conversation is the
    approval. A value under `env` there overrides the shell's environment variable.
  - When a long-lived branch such as `develop` or `staging` is added, change this list and
    `CLAUDE_CONFIRM_MERGE_BASES` in the same pull request. The value is a comma-separated list of
    branch names, for example `main,staging`.
- Two target frameworks are supported: `net8.0-windows` and `net48`. Differences are handled
  with `#if NETFRAMEWORK`. **Do not break the net48 target.** Running on the .NET Framework 4.8
  that ships with Windows 10 and 11 is a hard distribution requirement.

### Code comments

Write a comment only when it is one of the cases below. A comment that is not on the list is not
written. The language is set by "Language policy" above.

| Write | Do not write |
|---|---|
| XML doc comments (`///`) on public and internal members | What the code does, said again in words |
| A workaround for Windows, .NET or Win32 behaviour, or a limit of a library or tool, with what breaks if it is removed | Something noticed while working |
| Something that looks wrong and is deliberate, with the reason | How a change came about; Git keeps the history |
| A cap on a count or a shortcut in the work, with what to do once it is exceeded | Code that is no longer used; delete it instead of commenting it out |
| Why a block is inside `#if NETFRAMEWORK` | |
| Unfinished work: `// TODO: what (#issue)`. A TODO without an issue number is not left in | |

- **Say why, not what.** Good: `// Skip hung windows: attaching to one froze the bar (#150).`
  Bad: `// Skip hung windows.` (the code said that already, and the reason is missing).
- **A workaround kept in the code has its reason at that spot**: what is wrong, what happens if it
  is removed, or until when it stays. A workaround with no comment is not left in.
- **When the reason does not fit in a line or two, write it under "Things that look redundant but
  are not" below** and point to it from the code, for example `// See CLAUDE.md, "The two-second
  safety-net refresh".` A reference to an issue (`#150`) or to `docs/architecture.md` is also fine.
- **When unsure, ask: without this sentence, would the next reader change the code and be wrong?**
  If yes, write it. If no, do not.

## Working while other sessions are open

Several sessions are usually writing on this repository at the same time, so `main` moves while a
branch is being written. A branch that meets `main` only at the end meets every one of those
changes at once, in a single conflict, and the session that wrote them has finished by then.

Merge `main` in **while the work is still in progress** rather than once at the end:

- At the start of a session.
- Whenever `main` has moved and those commits touch a file this branch also touches.
- Before pushing. That one is not optional.

`/sync-main` is the whole sequence: fetch, merge, resolve, then build and test the merged result,
because two changes that are each correct can still be wrong together. Two kinds of conflict there
are conflicts by addition rather than by disagreement, and both sides are kept: a string added to
`Localization/UiStrings.cs` by each side, and an entry added under `## Unreleased` in `version.md`
and `version.ja.md` by each side.

`.claude/hooks/check-main.sh` is the check on its own. It fetches `main`, reports how many commits
this branch is behind and which of the files they changed this branch has also changed, and merges
nothing. Run it at any time with `sh .claude/hooks/check-main.sh`; it prints nothing when there is
nothing to say.

`.claude/settings.json` runs it at the start of a session, and again before a `Bash` call at most
once every fifteen minutes. Before a `git push` it runs every time and refuses the push while
`main` is unmerged, because a push is the point at which the branch becomes something another
session can build on. A branch deletion, a tag push and a dry run are exempt, because none of them
carries the branch's work. Hooks are read when a session starts, so a change to either file takes
effect in the next session rather than in the one that made it.

`.claude/hooks/check-main.test.sh` is the test for it. Run it with
`sh .claude/hooks/check-main.test.sh`; it builds its own repositories under a temporary directory
and needs no network. It lists every form of `git push` that has a reason to be typed, with what
the check should do about each. **Four of those cases are there because the check refused work it
had no business refusing** — deleting a branch, a dry run, a search whose pattern contained the
words, and a command whose name merely starts with them. A check that stops work it was never
guarding against teaches whoever meets it to route around the check. Add the next form to that
list before changing the detection.

**Merge `main` into the branch; never rebase the branch onto `main`.** The branch is usually
already pushed, and rewriting it invalidates the copy anyone else is working from.

## Things that look redundant but are not

### The three-step activation in `Services/WindowService.cs`

Windows prevents a process that is not in the foreground from bringing a window forward, so a
plain `SetForegroundWindow` call fails. `Activate` tries three strategies in order:

1. `SetForegroundWindow` directly
2. `AttachThreadInput` against the foreground and target input threads, then activate. A thread
   whose window `IsHungAppWindow` reports as hung is not attached: sharing its input queue made
   the bar freeze along with it, whichever tab was clicked (#150)
3. An Alt key press and release to lift the foreground lock, then activate

**This sequence is the core of the application.** Which strategy succeeds depends on the
environment. Do not simplify it on the grounds that it currently works.

The bar itself is intentionally allowed to activate on click — it does not set
`WS_EX_NOACTIVATE` — because a process already in the foreground is exempt from the
restriction.

### The two-second safety-net refresh

`SetWinEventHook` occasionally misses events. The periodic refresh covers that case.

### `shellexec` and the `[Code]` section in `installer/WindowsSimpleTaskTabBar.iss`

Setup still has `unins000.dat`, the uninstall log, open while its last page offers to start the
bar, and a program it starts as its own child can be handed that open file along with it. The bar
then holds the log for as long as it runs, and the next uninstall stops before it has begun,
reporting that a file is in use by another process and naming a file the user has never heard of.
Exiting the bar is the only way out of it, and nothing on screen says so. `shellexec` starts the
bar through the shell instead, with nothing of Setup's passed on.

The `[Code]` section closes a running bar so that its executable can be replaced or removed. It
holds the ground `AppMutex` used to. `AppMutex` named the mutex `Program.cs` creates, and Inno
Setup checks that at Setup's own start, before Restart Manager has been asked to close anything,
so it turned every upgrade into "close it now, then click OK" and took the automatic close away
before it could happen (#119). The two hooks the section uses are the two points where a script
can still stop the work: `CurStepChanged(ssInstall)`, after the user has chosen to install, and
`CurUninstallStepChanged(usAppMutexCheck)`, after the user has confirmed the uninstall. `Abort`
ends Setup or the uninstaller from those two and from nowhere else, which is why they are the
ones used.

Three things about it are load-bearing:

- **The bar is asked to close, never terminated.** `WM_CLOSE` reaches `OnFormClosing`, which
  unregisters the AppBar and gives the desktop its space back. This is also why
  `CloseApplications` is `yes` rather than `force`.
- **The wait watches the mutex, not the window.** The window goes first; the mutex is gone once
  the process has ended, which is what Setup is waiting for.
- **The fallback message is Inno Setup's own** (`msgSetupAppRunningError`,
  `msgUninstallAppRunningError`), so a bar that will not close produces the sentence it always
  produced, in every language Inno Setup ships, with nothing written here to translate.

The uninstaller never asks Windows to close anything - Restart Manager is Setup's alone - so on
that side the `[Code]` section is the only thing between an uninstall and a running bar. That is
what failed on a real machine as #107, and what `shellexec` above was written for. Neither can be
dropped on the grounds that the installer works without it.

## Not yet implemented

The list of planned work lives in the issue tracker, not here, so that there is one copy of it to
keep current. Take priorities from there:

https://github.com/kaorinstar/windows-simple-tasktabbar/issues

The open issues that have sub-issues are the tracking issues, and each one lists its sub-issues in
priority order. Read those first; what sits under none of them stands on its own in the same list.

**Do not write the list out again, here or in the roadmap sections of `README.md` and
`README.ja.md`.** It stood in all three files at once, beside the issues that already tracked it,
and had drifted from them by the time it was replaced with this pointer (#23): one item had been
absorbed into another issue and another had no issue at all. Planned work becomes an issue, and
finishing it then means closing that issue rather than editing three files.

**Naming the issues drifts the same way, so do not name them either.** A shorter copy is still a
copy: this section called #1 one of the tracking issues holding most of the work, and listed #35 as
still to do, when both had been closed and their work finished. A number written here has to be
checked against the tracker before it can be trusted, which is the work the pointer removes. Issue
numbers elsewhere in this file point at a decision already taken and closed, which is why they do
not go stale.

The known limitations below are the one exception, and they follow their own rule: the entry stays
and links to its issue rather than describing the plan, because the entry describes what the
application does today and disappears when the issue is closed.

## Known limitations

- A window owned by an elevated application cannot be fully controlled, because of Windows
  integrity levels. `SetForegroundWindow` still tends to succeed, since `Activate` is called with
  the bar already in the foreground, so switching to a window that is on screen works. The
  `ShowWindowAsync(SW_RESTORE)` that `Activate` issues first is refused, so a minimized window
  stays minimized, and closing is refused too. Neither returns an error a user would see. Task
  Manager is the example most people meet, because it elevates itself on an administrator
  account. Running this application elevated removes the limit but means running elevated
  permanently.
- Full-screen applications cover the bar. This is normal AppBar behaviour.
- The order a user drags tabs into is not saved, so it is lost when the application exits.
  Turning grouping off also leaves the tabs where grouping put them: the order they opened in is
  not recorded anywhere.
- Two applications whose executables share a file name are treated as one application.
- A tab never shrinks below its icon and the first four characters of its title. Past that the
  row scrolls, so on a narrow screen only part of the row is visible at a time.

## Continuous integration

`.claude/rules/ci.md` holds the detail. It loads when a file under `.github/` or `installer/` is
read or edited. What has to hold in every session:

- `build.yml` builds and tests, and packages nothing. `release.yml` builds, tests and packages, and
  publishes when a `v*` tag is pushed.
- Both files carry the same build and test steps. **Change them together.**
- The `build` and `analyse` checks are required on `main`. Do not move the Markdown skip back onto
  the trigger of a workflow: a skipped workflow reports no check, and the pull request cannot merge
  (#165).
- Every action is pinned to a full commit SHA, with its version in a comment beside it.

## Releasing

The `releasing` skill holds the steps. **Use it whenever a release is asked for.** What has to hold in
every session:

- **Every change that a user would notice adds its entry to `## Unreleased` in the same pull request
  that makes the change**, in both `version.md` and `version.ja.md`.
- Tags are `vMAJOR.MINOR.PATCH`. **Do not reintroduce date-based tags.**
- An assistant cannot push a tag. **Do not hand anyone `git tag` and `git push` commands to run on
  their own machine.** The skill has the steps to hand over instead.

## History

The initial design and implementation were produced in a chat session with Claude running on
Linux. The `net48` build was verified there, but the application has not been exercised on
Windows from that environment.

## Choosing a model for subagents

**When calling the Agent tool, name the `model` explicitly. Default to a light model
(`sonnet` or `haiku`).**

| Model | Work to send there |
|---|---|
| `haiku` / `sonnet` | Locating files, grep-style enumeration, mechanical checks, routine work |
| `opus` | Cross-cutting contradiction hunts, design judgement, anything hard to undo |

- **Explore defaults to a light model** — its job is to find where things are.
- **Use Opus when you judge it necessary.** This is not an instruction to economise; it is an
  instruction not to spend Opus on work a light model already handles.
- **Do not take a light model's answer on trust.** If the output is shallow or looks like it
  missed something, send it again on Opus rather than building on it.

Each subagent call consumes its own context, so the number of calls is what drives the cost.
