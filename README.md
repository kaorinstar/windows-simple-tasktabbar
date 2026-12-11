# windows-simple-tasktabbar

[日本語版はこちら / Japanese version](README.ja.md)

A slim always-on bar that sits above the Windows taskbar and shows every open window as a
Chrome-style tab.

It does **not** merge windows into a single container. It only displays them and switches
between them.

![A row of tabs, one for each open window, sitting directly above the Windows taskbar](docs/images/bar.png)

## Why

Windows restricts which processes may bring a window to the foreground. Because of that
restriction, the window you want often stays behind the one you were just using, and the
taskbar button flashes instead of switching. This application works around that with a
three-step activation strategy — see [Reliable window activation](#reliable-window-activation).

## Behaviour

- **Click a tab** — brings that window to the front, restoring it if minimized.
- **Click the active tab** — minimizes it, the same as the Windows taskbar.
- **Click the ×, or middle-click a tab** — closes that window.
- **Drag a tab sideways** — moves it to another position. The others step aside as it passes
  them, Esc abandons the move, and dragging against either end scrolls the row. With grouping
  on, a tab moves within its own group, and dragging it past a neighbouring group carries the
  whole group with it. A window that is the only one of its application travels on its own.
- **Right-click a tab** — opens a menu with Close, Close other tabs, Close tabs to the left,
  Close tabs to the right, Minimize and Exclude this application.
- **Right-click the space around the tabs** — opens a menu with Settings, Refresh and Exit, and
  one entry that adds the bar to the Start menu (or removes it again). The entry is for the
  portable ZIP and the bare executable. With it, typing the name in the Start menu starts the bar
  again after Exit.
- **Press a shortcut to switch to a tab** — an option in the settings. Choose Ctrl+F1 - F9,
  Ctrl+Alt+F1 - F9 or Alt+1 - 9, and the first nine tabs show their number. The key with that
  number does what a click on the tab does, from whatever application has focus, on the bar of
  the display you are working on. It is off until you choose a set, because each set stops the
  same keys working in other applications while the bar runs: Word uses Ctrl+F1 to show or hide
  the ribbon, for example. If another application already holds one of the keys, the bar says
  which.
- **Scroll the wheel over the bar, or click the arrows at either end** — moves the row when
  there are more tabs than fit. The row also follows the window you switch to.
- **Group tabs by application** — an option in the settings. Windows of one application sit
  together and share a colour along the top edge of their tabs, with a rule between one group
  and the next. A new window joins its application rather than the end of the row. Applications
  can be combined into one named group of your own, with a colour you pick. It is off until you
  turn it on.
- **Exclude an application** — an option in the settings. A background utility or a chat client
  you never switch to with the bar can be kept off it, so the tabs you do use are wider. The
  windows stay open and nothing is closed: only their tabs go. Right-clicking a tab excludes its
  application in one step, and the settings list it beside everything else that is running, so
  the choice can be undone. An application that is not running can be excluded by typing its
  name.
- **Put your applications in an order** — an option in the settings. Name the applications you
  want nearest the left end, in the order you want them there, and a new window takes its place
  in the row rather than the right end of it. An application the list does not name keeps its
  tab at the right end, which is what every tab did before. Changing the list reorders the row
  at once, and dragging a tab still moves it wherever you like. With grouping on, one list
  decides both which group comes first and the order inside one.
- The tab list updates automatically when windows open, close, change title, or gain focus.
  A two-second timer runs as a safety net.
- **Choose the colours** — an option in the settings: follow Windows, always light, or always
  dark. Following Windows is the default, and the bar repaints as soon as that setting changes,
  including the automatic switch some people schedule. Light and dark stay as you set them.
- **Choose where the bar sits** — an option in the settings: follow the taskbar, the bottom of
  the screen, or the top. Following the taskbar is the default, so moving the Windows taskbar to
  the top of the screen takes the bar up there with it, with nothing to set and no restart. A
  taskbar down the left or the right side leaves the bar at the bottom, because the row of tabs
  is horizontal.
- **A bar on every display** — each one lists the windows on its own display, so a window always
  has a bar beside it. Drag a window to the other display and its tab follows within a moment. A
  window maximized on either display stops above that display's bar, and each display is drawn at
  its own scale factor, so two displays at 100% and 150% both look right. Plugging a display in
  or taking it away adds or removes its bar. **Main display only** in the settings leaves one
  bar, which then lists every window wherever it is.
- **A new version** — the bar checks for one when it starts and tells you when there is one.
  Nothing is downloaded. See [Updates](#updates).

- **Choose the language** — an option in the settings: follow Windows, or one of twelve
  languages. English, Japanese, Simplified Chinese, Traditional Chinese, Russian, German, French,
  Spanish, Portuguese (Brazil), Korean, Polish and Italian. Following Windows is the default, and
  a display language that is none of the twelve shows English. The font follows the language, so
  Chinese, Japanese and Korean each get their own rather than one another's letter shapes.
  Each language uses the words Windows itself uses for the same thing. English and Japanese are
  the two the maintainer can check; corrections to the rest are welcome.

With grouping turned on, the windows of one application sit together and share a colour along
the top edge of their tabs, with a rule between one group and the next.

![Tabs grouped by application, each group marked with its own colour and separated by a rule](docs/images/grouping.png)

The settings:

![The settings window in two columns: language, bar height, colours, tab order, window preview and updates on the left, bar position, displays, tab groups and excluded applications on the right](docs/images/settings.png)

## Download

Three files are attached to each
[release](https://github.com/kaorinstar/windows-simple-tasktabbar/releases), all carrying the
same build. Take whichever suits you.

- **`WindowsSimpleTaskTabBar-Setup-<version>.exe`** — the installer. It adds a Start menu entry
  (found by typing the name) and an uninstaller, and offers an **Automatically start WindowsSimpleTaskTabBar** checkbox. It
  speaks ten of the twelve languages the bar does; the other two see it in English.
- **`WindowsSimpleTaskTabBar-<version>.zip`** — portable. The executable, `LICENSE` and both
  READMEs, for anyone who cannot or would rather not run an installer.
- **`WindowsSimpleTaskTabBar.exe`** — the executable on its own, under 250 KB. Each release entry
  in [version.md](version.md) gives the size of that release.

It targets .NET Framework 4.8, which ships with Windows 10 version 1903 and later and with
Windows 11, so nothing has to be installed. It is a single file with no configuration file
beside it, and it is built AnyCPU, so it also runs on ARM versions of Windows without
emulating x64.

Only this one build is published. A build carrying its own copy of .NET 8 would be about
69 MB and x64 only, and would help solely on versions of Windows that are themselves out of
support.

## Install

**With the installer**

1. Run `WindowsSimpleTaskTabBar-Setup-<version>.exe`.
2. Tick **Automatically start WindowsSimpleTaskTabBar** if you want the bar there at every
   logon.
3. The last page starts the bar.

It installs into `%LOCALAPPDATA%\Programs\WindowsSimpleTaskTabBar` for your account alone, so it
never asks for administrator rights. Installing a newer version over an older one, and
uninstalling, both close a bar that is running for you, so there is nothing to exit by hand
first. Uninstalling is done from
**Settings > Apps**, and takes the Start menu entry and the startup shortcut with it. Your
settings stay in `%APPDATA%\WindowsSimpleTaskTabBar\settings.json`, so installing again keeps
them.

**Without the installer**

1. Put the executable in any folder, for example `C:\Tools\WindowsSimpleTaskTabBar\`.
2. Double-click it.
3. To start it with Windows, press `Windows` + `R`, enter `shell:startup`, and place a shortcut
   to the executable in the folder that opens.

Neither the installer nor the executable is code-signed, so SmartScreen shows a warning the
first time each of them is run. Choose **More info** and then **Run anyway**.

To exit, right-click the bar and choose **Exit**.

## Updates

Neither the installer nor the executable replaces itself, and there is no package manager entry,
so nothing else would tell you that a new version exists. The bar therefore reads the version
number of the newest release from `github.com` shortly after it starts.

- **It reads one number.** Nothing about you or your machine is sent, and nothing is stored
  anywhere but on your own computer.
- **Nothing is downloaded and nothing is replaced.** If a newer release exists, the notification
  area says so, and the menu gains **Update available: v0.6.0...**, which opens the release page
  in your browser. You download the new release and put it in place yourself, exactly as you did
  to install it: run the new installer over the old copy, or replace the executable.
- **At most once a day**, and each release is announced once rather than at every logon. The
  menu entry keeps naming the new version for as long as you are running an older one, so it is
  still there the next time you start the bar.
- **To turn it off**, right-click the bar, choose **Settings...**, and clear the box under
  **Updates**. **Check for updates...** stays in the menu, so you can still ask whenever you
  like.

The time of the last check is kept in `%APPDATA%\WindowsSimpleTaskTabBar\settings.json` beside
your other settings.

## Build from source

The only requirement is the .NET 8 SDK. The build can be verified on Linux and macOS as well,
although the application itself only runs on Windows.

```
dotnet restore
dotnet build -c Release
dotnet test -c Release
```

Producing the executable that is distributed:

```
dotnet publish src/WindowsSimpleTaskTabBar/WindowsSimpleTaskTabBar.csproj -c Release -f net48 -o artifacts
```

The installer is built from that executable with [Inno Setup](https://jrsoftware.org/isinfo.php),
which runs on Windows only. The version is passed in on the command line, and the script refuses
to compile without it:

```
ISCC /DAppVersion=0.7.0 installer\WindowsSimpleTaskTabBar.iss
```

## Repository layout

```
├── src/
│   ├── WindowsSimpleTaskTabBar.Core/    Logic with no UI or Windows API dependency
│   └── WindowsSimpleTaskTabBar/         The application
├── tests/
│   └── WindowsSimpleTaskTabBar.Tests/   Unit tests
├── docs/                                Design notes
├── installer/                           The Inno Setup script for the installer
└── .github/workflows/                   Continuous integration
```

See [docs/architecture.md](docs/architecture.md) for details.

## Continuous integration

Two workflows run on Windows.

`build.yml` verifies. Every push to `main`, and every pull request that is ready for review and changes more than
Markdown, runs a build and the unit tests. Warnings are treated as errors, so a warning fails the build. The dependencies are checked
against the list of known vulnerabilities first, and a match fails the build too. Nothing is
packaged, and the run has read-only access to the repository.

`release.yml` distributes. Pushing a tag such as `v0.1.0` builds, tests, packages, and creates a
release with the installer, the portable ZIP and the executable attached. Starting the same
workflow by hand produces the same three files as a downloadable build artifact and creates no
release, so a change to it can be tried out before a tag is pushed.

The net8 target is built and tested on every run as well, as a second compiler over the same
source, but it is not published.

## Releasing

Releases are tagged `vMAJOR.MINOR.PATCH`, as [semantic versioning](https://semver.org/) describes:
`v0.1.0`, with no leading zeros. Below `1.0.0` the minor number rises when something is added or
changed, and the patch number when something is only fixed.

1. Rename the `## Unreleased` heading at the top of `version.md` to the new version, and do the
   same in `version.ja.md`. Entries are written under that heading as each change lands, so the
   list should already be there; add anything missing, and write it as what changed for someone
   using the application rather than which pull requests were merged.
2. Commit both files to `main`.
3. Tag that commit and push the tag:

   ```
   git tag v0.1.0
   git push origin v0.1.0
   ```

The release workflow then builds, tests, packages the three files and creates the release, using
that section of `version.md` as the release notes. The executable is stamped with the version from
the tag, so its file properties in Windows say which release it came from, and the installer and
the ZIP carry that same number in their names. A tag in the wrong
format, or one with no section in `version.md`, fails the workflow before anything is built, so no
half-finished release is published.

## Reliable window activation

Windows prevents a process that is not in the foreground from bringing a window forward. A
plain `SetForegroundWindow` call therefore fails, and the taskbar button flashes instead.

`Services/WindowService.cs` tries three strategies in order:

1. Call `SetForegroundWindow` directly.
2. If that fails, temporarily attach this thread to the input threads of both the current
   foreground window and the target window (`AttachThreadInput`), then activate. A thread whose
   window has stopped responding is left out, so a frozen application cannot freeze the bar.
3. If that also fails, send an Alt key press and release to lift the foreground lock, then
   activate.

The bar itself is allowed to activate when clicked; it does not use `WS_EX_NOACTIVATE`. A
process that is already in the foreground is not subject to the restriction, which raises the
success rate. The bar is thin, so the visual effect is negligible.

## Known limitations

- **A window owned by an elevated application cannot be fully controlled.** Windows integrity
  levels stop a normal process from acting on one. Switching to a window that is already on
  screen usually works, because the bar is in the foreground by the time it asks; restoring one
  from minimized does not, and neither does closing it, and Windows reports no error either way.
  Task Manager is the example most people meet, because it elevates itself on an administrator
  account. Running this application elevated removes the limit, but then it runs elevated
  permanently.
- **Full-screen applications cover the bar.** This is normal AppBar behaviour.
- **The order is not remembered between runs.** Tabs come back in the order Windows lists the
  windows in. Turning grouping off leaves the tabs where grouping put them rather than restoring
  the order they opened in, which is not recorded anywhere.
- **Two different applications with the same executable name share a group.** Applications are
  matched on the file name, because that is what people recognise, so two unrelated programs
  both installed as `app.exe` are treated as one.
- **A tab never shrinks below its icon and the first four characters of its title.** Past that
  the row scrolls, so on a narrow screen only part of the row is visible at a time. Nothing is
  hidden: every window is still reachable by scrolling.

## Roadmap

Planned work is kept in the [issue tracker](https://github.com/kaorinstar/windows-simple-tasktabbar/issues)
rather than listed here, so there is one list to keep up to date. Two issues collect most of it:
[#1](https://github.com/kaorinstar/windows-simple-tasktabbar/issues/1) for the tab strip and
[#2](https://github.com/kaorinstar/windows-simple-tasktabbar/issues/2) for the settings.

## Contributing

Issues and pull requests are welcome. Please keep the following in mind:

- Code, comments, and documentation are written in English. A file whose name ends `.ja.md` is
  the Japanese translation of the file beside it, kept in sync with the English original in the
  same commit.
- Interface text is not written where it is drawn. Every string has a name in
  `src/WindowsSimpleTaskTabBar.Core/Localization/StringId.cs` and a line in each table in
  `UiStrings.cs`. A translation that reads wrongly to a native speaker is worth an issue or a
  pull request, and a new language costs one table there and one row in `Languages.cs`.
- The build must pass with `-warnaserror`.
- The `net48` target must keep working. Shipping a single executable that needs no runtime
  install is a core requirement of this project.

## Security

A vulnerability goes to the private form linked from [SECURITY.md](SECURITY.md), not to an issue.
That file also writes out what the application reaches — no network connection at all, one
settings file, one registry value read — so a report can be judged against it.

## License

MIT
