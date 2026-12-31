---
name: releasing
description: Use when preparing or publishing a release of WindowsSimpleTaskTabBar - choosing the version number, renaming the Unreleased heading in version.md and version.ja.md, setting the Version in Directory.Build.props, quoting the size of the executable, and handing the tag over to the user.
---

# Releasing

Tags are `vMAJOR.MINOR.PATCH`, as semantic versioning describes, for example `v0.1.0`. Below
`1.0.0` the minor number covers additions and changes, and the patch number covers fixes alone. No
leading zeros: the tag, minus its leading `v`, is passed to the build as `-p:Version`, and every
part of `AssemblyVersion` must be a plain integer, which `01` is not. A published executable
therefore reports the version of its release in its file properties. Every other build keeps the
`<Version>` in `Directory.Build.props`.

Date-based tags (`vYYYY.M.D`) were used while #20 and #22 were written, and dropped before the
first release. GitHub already prints the date of every release, so a date in the number added
little, and it could say neither how large a change was nor that the application is still before
`1.0.0`. **Do not reintroduce them.** Windows compares versions numerically, so a release published
as `2026.9.6` could never be followed by `1.0.0`.

`version.md` is the changelog, newest version at the top, one section per version.
`version.ja.md` is its Japanese translation and is updated in the same commit, as the language
policy requires. `.github/workflows/release.yml` reads the section whose heading matches the tag
and uses it as the release notes, so the entry has to be committed **before** the tag is pushed. A
malformed tag, a missing section or an empty one fails the workflow before anything is built.

**Every change that a user would notice adds its entry to `## Unreleased` in the same pull request
that makes the change**, in both files. Both files also name `## Unreleased` in the paragraph
that explains them, so rename the heading itself rather than the first match in the file: doing
the latter left v0.5.0 with its notes swallowed by that paragraph and no heading for the tag to
match. Preparing a release is then renaming that heading to the
version number rather than reconstructing the list from the commit log afterwards. No tag matches
`Unreleased`, so forgetting to rename it fails the workflow instead of publishing an empty
release.

**The same pull request sets the `<Version>` in `Directory.Build.props` to the number being
released.** Nothing fails when this one is missed, which is the difficulty with it: the release
itself takes its number from the tag and is correct either way, and only local builds, branch
builds and manual runs of `release.yml` carry the stale value into the file properties of the
executable. That is how it sat at `0.1.0` until after v0.3.0 had been published (#64). Rename the
heading and set the version together.

Each entry in `version.md` quotes the size of that release's executable. Take it from the "Show
the size of the net48 build" step of `build.yml`, which prints it on every run, rather than
copying the entry above it: the figure sat at 23 KB while the application grew to more than twice
that, and it reached a published release that way. The READMEs say only "under 250 KB" and point
at `version.md`, so there is one number to keep right rather than five. Raise that bound when a
release passes it, as v0.5.0 and v0.7.0 did, rather than quoting the size itself in two more
files.

That step is the one thing `build.yml` does that `release.yml` does not. It is there because the
number is needed while a release is being prepared, which happens in a pull request, and pull
requests run `build.yml`.

## An assistant cannot push the tag

The credentials a Claude Code session is given push branches, not tags: `git push origin v0.3.0`
comes back `HTTP 403` from GitHub, and there is no tag or release call among the GitHub tools
either. **Do not hand anyone `git tag` and `git push` commands to run on their own machine.** They
are working from a browser, and asking them to find a clone and a terminal is asking them to do
the awkward part of the job by hand.

Everything up to the tag is an assistant's to do: the changelog heading renamed to the version,
the `<Version>` in `Directory.Build.props` set to that same number, the size read from the build,
the pull request, and its merge once the user has asked for it (`CLAUDE.md`, "Merge a pull
request"). Then hand over exactly this:

1. Open https://github.com/kaorinstar/windows-simple-tasktabbar/releases/new
2. **Choose a tag** → type the version, for example `v0.3.0` → pick
   **Create new tag: v0.3.0 on publish**
3. Check **Target** is `main`
4. Leave the title and the description empty. `release.yml` fills them from `version.md`
5. **Publish release**

Publishing creates the tag, the tag runs `release.yml`, and the workflow attaches the net48
executable and replaces the description with the matching section of `version.md`. Watch it at
https://github.com/kaorinstar/windows-simple-tasktabbar/actions/workflows/release.yml and check
the result at https://github.com/kaorinstar/windows-simple-tasktabbar/releases: the executable
attached, the notes from `version.md`, and the size in those notes matching the size of the file
beside them.
