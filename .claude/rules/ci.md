---
paths:
  - ".github/**"
  - "installer/**"
---

# Continuous integration

Two workflows build on Windows, so that a verification run never needs write access to the
repository.

- `.github/workflows/build.yml` builds and tests for every push to `main` and for every
  pull request that is ready for review and changes something other than Markdown. A draft pull
  request runs nothing. One that changes only `.md` files runs a short `changes` job that lists
  the files, and the build job is then skipped by its `if`. That is deliberate: the ruleset on
  `main` requires the `build` and `analyse` checks, a workflow skipped by `paths-ignore` reports
  no check at all, and a job skipped by `if` reports success (#165). Do not move the Markdown skip
  back onto the trigger. It packages nothing and runs with `contents: read`.
- `.github/workflows/release.yml` builds, tests and packages. Pushing a tag such as `v0.1.0`
  publishes a release with three files attached: the installer, the portable ZIP and the net48
  executable. Starting it by hand produces the same three as a build artifact and creates no
  release, which is the only way to try a change to the packaging before a tag exists, since
  `build.yml` packages nothing. Only this workflow gets `contents: write`.

  The installer is Inno Setup reading `installer/WindowsSimpleTaskTabBar.iss`, installed onto the
  runner with Chocolatey because the image does not carry it. The script takes its version on the
  command line and refuses to compile without one, so the tag stays the single place a version is
  written. It installs for the current user, under `%LOCALAPPDATA%\Programs`, and asks for no
  administrator rights; its **Automatically start WindowsSimpleTaskTabBar** checkbox is a shortcut
  in `shell:startup` and nothing else, which is why uninstalling takes it away again.

  The wizard is offered in ten of the twelve languages the bar has, from the files Inno Setup
  installs, and every word it says is Inno Setup's own. Keep it that way: a sentence written into
  the script would have to be translated ten times by whoever adds the eleventh language.

  **A language file the installed Inno Setup does not have fails the compile**, which is what
  happened when the two Chinese languages were named: both `.isl` files are in Inno Setup's
  source tree, but the release Chocolatey installs does not carry them yet. Naming a language
  therefore needs a manual `release.yml` run on the branch to prove it, and a tag pushed without
  one leaves a tag with no release under it. Shipping a copy of an `.isl` beside the script is
  the way to add a language the compiler lacks, and nobody has needed it enough to do it.

A third file, `.github/workflows/report-build-status.yml`, is called by both once their build job
finishes, and only for pushes. On a failure it opens an issue labelled `ci-failure`, or comments on
the one already open rather than opening a second; on the next success it comments on that issue
too. It never closes it: a green build shows the symptom is gone, not that the cause was
understood. Pull requests are excluded on purpose, since a failing pull request already shows the
failure on itself. `issues: write` is granted to the calling job alone, so the build keeps its
read-only token. Nothing is built there, so it runs on Linux.

Both files carry the same build and test steps. Change them together, and change the `pull_request`
trigger, the draft condition and the `changes` job of `build.yml` and `codeql.yml` together too. The one deliberate
difference is the version: a release build takes it from the tag, while a verification build keeps
the value in `Directory.Build.props`.

Both check the dependencies for known vulnerabilities before building, with
`dotnet list package --vulnerable --include-transitive`. That command exits 0 whether or not it
finds anything, so the step reads its output and fails explicitly. Do not replace it with a NuGet
package: the check comes with the SDK. It covers other people's code only, so the code written here
is analysed separately.

A fourth file, `.github/workflows/codeql.yml`, is that analysis. CodeQL reads this project's own C#
on every push to `main`, on every pull request under the same two exceptions as `build.yml`
(a draft, and Markdown only), and weekly, because GitHub updates its queries and a
run over unchanged code can find what the run before it could not. It analyses without a build, so
it neither needs Windows nor puts a third copy of the build steps in this repository, and
`security-events: write` is granted to its job alone. Code scanning is free on public repositories
alone, which is why the file arrived when the repository was published (#26).

Every action is pinned to a full commit SHA, with its version in a comment beside it. A tag is a
pointer its owner can move, and `softprops/action-gh-release` is a third-party action that runs
with write access. `.github/dependabot.yml` watches NuGet and the actions weekly, so pinning does
not mean going stale, and its pull requests run `build.yml` like any other, since they are not drafts. Dependabot names its
own branches (`dependabot/...`), which is outside the naming convention in `CLAUDE.md` and cannot
be changed.

The net48 build is the only one distributed, and all three packages carry it: .NET Framework 4.8
ships with every supported version of Windows, and the build is AnyCPU, so it covers ARM as well.
The net8 target is still built and tested on every run, as a second compiler over the same
source.
