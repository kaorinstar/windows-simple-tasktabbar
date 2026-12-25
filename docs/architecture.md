# Architecture

[日本語版はこちら / Japanese version](architecture.ja.md)

## Repository layout

```
windows-simple-tasktabbar/
├── WindowsSimpleTaskTabBar.sln    Solution file
├── Directory.Build.props          Settings shared by every project
├── global.json                    .NET SDK version pin
├── .editorconfig                  Code style and line endings
├── .gitattributes                 Line endings as stored in Git
├── .gitignore
├── LICENSE
├── CLAUDE.md                      Notes for AI coding assistants
├── README.md                      English
├── README.ja.md                   Japanese
├── version.md                     Changelog, and the source of the release notes
├── version.ja.md                  Japanese translation
├── .github/
│   └── workflows/
│       ├── build.yml              Build and test, on pushes and ready pull requests
│       ├── release.yml            Build, test, package, and publish a release
│       └── report-build-status.yml  Open an issue when a push fails to build
├── docs/
│   ├── architecture.md            This document
│   └── architecture.ja.md         Japanese translation
├── installer/
│   └── WindowsSimpleTaskTabBar.iss  The installer, as release.yml builds it
├── tools/
│   └── make-app-icon.py           Draws the application icon
├── src/
│   ├── WindowsSimpleTaskTabBar.Core/       Logic with no UI dependency
│   │   ├── Filtering/
│   │   │   └── WindowExclusion.cs          Which windows are left off the bar
│   │   ├── Focus/
│   │   │   └── ActiveMark.cs               Which tab is marked as the window in front
│   │   ├── Grouping/
│   │   │   └── TabGrouping.cs              Which group a tab is in, and the row's order
│   │   ├── Layout/
│   │   │   ├── BarMetrics.cs               Drawing sizes, from bar height and DPI
│   │   │   ├── BarPlacement.cs             Which screen edge the bar sits on, and where
│   │   │   └── TabStrip.cs                 Tab width, overflow, scroll arithmetic
│   │   ├── Localization/
│   │   │   ├── LanguageInfo.cs             One language: its name and its font
│   │   │   ├── Languages.cs                The languages offered, and which one to use
│   │   │   ├── StringId.cs                 The name of every piece of interface text
│   │   │   ├── UiStrings.cs                What each one says, in each language
│   │   │   └── UiText.cs                   The text in one language, as callers read it
│   │   ├── Ordering/
│   │   │   └── AppPriority.cs              Where a tab goes, from the user's order
│   │   ├── Preview/
│   │   │   └── PreviewPlacement.cs         How big a window preview is, and where it sits
│   │   ├── Monitors/
│   │   │   └── MonitorMap.cs               Which monitor a window is on
│   │   ├── Settings/
│   │   │   ├── AppGroup.cs                 One group the user defined by hand
│   │   │   └── AppSettings.cs              The settings and their defaults
│   │   ├── Shortcuts/
│   │   │   └── TabShortcuts.cs             The keys that reach a numbered tab
│   │   ├── Theme/
│   │   │   └── BarPalette.cs               The colours to draw with, from the setting
│   │   └── Update/
│   │       ├── ReleaseVersion.cs           Reading and comparing release version numbers
│   │       └── UpdateCheckSchedule.cs      Whether a check for a new release is due
│   └── WindowsSimpleTaskTabBar/            The application
│       ├── Program.cs                      Entry point
│       ├── Properties/
│       │   └── app.ico                     The application icon
│       ├── Interop/
│       │   └── NativeMethods.cs            Windows API declarations
│       ├── Services/
│       │   ├── ProcessInfoCache.cs         The executable behind each window, remembered
│       │   ├── SettingsStore.cs            Reading and writing the settings file
│       │   ├── TabHotkeys.cs               Holding the tab shortcuts, and hearing them pressed
│       │   ├── UpdateService.cs            Asking GitHub for the newest release
│       │   └── WindowService.cs            Enumerate, activate, close windows
│       └── UI/
│           ├── AccentPalette.cs            The square of colour shown beside each accent
│           ├── BarHost.cs                  The application: the bars, the tray icon, the timer
│           ├── MainForm.cs                 One bar: AppBar registration, painting, input
│           ├── PreviewWindow.cs            The window a live preview is drawn in
│           ├── SettingsForm.cs             The settings dialog
│           └── UiFonts.cs                  The font of the active language, with a fallback
└── tests/
    └── WindowsSimpleTaskTabBar.Tests/      Unit tests
        ├── ActiveMarkTests.cs
        ├── AppPriorityTests.cs
        ├── AppSettingsTests.cs
        ├── BarMetricsTests.cs
        ├── BarPaletteTests.cs
        ├── BarPlacementTests.cs
        ├── LocalizationTests.cs
        ├── MonitorMapTests.cs
        ├── PreviewPlacementTests.cs
        ├── ReleaseVersionTests.cs
        ├── TabGroupingTests.cs
        ├── TabStripTests.cs
        ├── UpdateCheckScheduleTests.cs
        └── WindowExclusionTests.cs
```

## Why src and tests are separate

This follows the common .NET convention. Keeping sources and tests in one directory becomes
hard to navigate as soon as the number of projects grows.

## Why Core is a separate project

`WindowsSimpleTaskTabBar.Core` holds only logic that depends on neither the UI nor the Windows
API. That gives two benefits:

1. **It can be tested on any operating system.** Code that calls the Windows API only runs on
   Windows, so mixing the two would restrict where tests can run.
2. **The test surface is explicit.** Calculations and rules live in Core; painting and API
   calls live in the application.

Core targets `netstandard2.0` so that both .NET 8 and .NET Framework 4.8 can consume it.

The application **compiles the Core sources directly rather than referencing the DLL**. A DLL
reference would mean shipping two files, which conflicts with the goal of distributing a single
executable. The test project references Core as a normal library.

## Multi-targeting

`src/WindowsSimpleTaskTabBar/WindowsSimpleTaskTabBar.csproj` declares two target frameworks:

```xml
<TargetFrameworks>net8.0-windows;net48</TargetFrameworks>
```

One build produces both, from the same sources:

- **`net48`** targets .NET Framework 4.8, which ships with Windows 10 version 1903 and later and
  with Windows 11. Users install nothing. **This is the only build distributed.**
- **`net8.0-windows`** targets .NET 8. It is built and tested on every run but never published:
  it is a second compiler over the same source, and it keeps the door open should .NET Framework
  stop being an option.

A build carrying its own copy of .NET 8 was published for a while and has been dropped. At about
69 MB and x64 only, it helped solely on versions of Windows that are themselves out of support,
and .NET Framework 4.8 can be installed there anyway.

Differences between the two are handled with `#if NETFRAMEWORK` in `Program.cs`.

## Layering

```
Program.cs
   ↓
UI/BarHost.cs   ──→  Core/Filtering/              (which windows are left off the bars)
   │             ──→  Core/Focus/                 (which window is marked as in front)
   │             ──→  Core/Monitors/              (which monitor a window is on)
   ↓
UI/MainForm.cs  ──→  Core/Layout/                 (calculations)
   │             ──→  Core/Grouping/              (which tab is in which group)
   │             ──→  Core/Ordering/              (where a tab goes in the row)
   │             ──→  Core/Localization/          (what every piece of text says)
   │             ──→  Core/Preview/               (how big a window preview is, and where)
   ↓
Services/WindowService.cs                        (window operations)
   ↓
Interop/NativeMethods.cs                         (Windows API)
```

`BarHost` is the application and `MainForm` is one bar. There is one host and one bar per
monitor, and the host owns everything there is one of: the settings, the tray icon, the caches,
the event hooks and the 250 ms timer that drives the whole thing.

Calls only go downward. `DllImport` declarations live exclusively in `Interop/NativeMethods.cs`
and must not appear anywhere else.

## Key implementation notes

### Sitting beside the taskbar

`UI/MainForm.cs` registers an AppBar through `SHAppBarMessage`, which reserves part of the
desktop work area. Windows takes one registration per monitor, so each bar reserves a strip of
its own monitor. Because the area is reserved, maximized windows do not cover the bar.

The reservation is held by Explorer, and is lost when Explorer restarts. Windows then broadcasts
the registered message `TaskbarCreated`, and each bar answers it by registering again. The old
registration is removed first, because Windows 10 also sends the message when the scale factor of
the primary display changes, with the registration still in place.

The reserved area alone does not keep off a window that is not maximized and has been dragged or
sized over the strip. The **Always on top** setting makes the bar topmost as well. It is on by
default; turned off, it leaves the bar among ordinary windows as the Windows taskbar is. Since nothing else
is laid out in the strip, topmost only puts the bar above windows placed over it. With the setting
on, while a full-screen application is open on
the bar's monitor the bar drops to the bottom of the z-order instead, and comes back when it
closes, as Microsoft's documentation of `ABN_FULLSCREENAPP` requires. The bar does not wait for
that notification, which did not arrive for a browser in full screen on a real machine and names
no monitor when it does. On every tick of the timer each bar checks whether the foreground window
covers its own monitor, leaving out the desktop and the shell's other windows;
`BarPlacement.Covers` is that comparison. The same check reads the setting, so changing it takes
effect without a restart.

The edge the bar reserves is a setting, and by default it is the edge the Windows taskbar is on:
`ABM_GETTASKBARPOS` answers where the taskbar is, and `Core/Layout/BarPlacement.cs` turns that
and the setting into the edge and the rectangle. `UpdateAppBarPosition` settles both on every
call rather than once at start-up, and the AppBar callback already runs it whenever the taskbar
moves, so the bar follows a taskbar dragged to the other edge without a restart.

A taskbar down the left or the right side leaves the bar at the bottom. The row of tabs is
horizontal, so there is no side edge for it to follow the taskbar onto; standing the bar on one
is tracked separately (#17).

Everything the bar draws is mirrored when it sits at the top: the tabs hang from its top edge,
their corners are rounded underneath, a group's accent runs along the edge facing the desktop,
the line that marks the bar off from the desktop moves to the foot of the bar, and a window
preview hangs below it rather than above.

### One bar per monitor

Each monitor carries a bar, and each bar lists the windows on its own monitor. The setting is in
`AppSettings.Monitors`; **Main display only** leaves one bar on the primary monitor, and that one
lists every window in the session, because a window it left out would have nothing to reach it
from.

`BarHost.SyncBars` is the only place bars are created and destroyed. It runs at start-up, when
the setting changes, and when the display arrangement changes: a monitor that appeared gets a
bar, a monitor that disappeared loses one, and a monitor that moved has its bar moved with it.
Bars are matched to monitors by device name rather than by position, because the position is the
thing that changes.

`SystemEvents.DisplaySettingsChanged` reports the change, and it arrives on a thread of its
own, so the handler sets a flag and the timer acts on it. Creating and destroying windows
belongs on the thread that owns them, and the timer is already the one place work is started
from. A bar that sees `WM_DISPLAYCHANGE` sets the same flag, which covers what the event misses,
and both go through `SyncBars`, which is idempotent.

Which windows go to which bar is worked out once per pass, in `BarHost.Refresh`: enumerating the
windows, reading the executable behind each one and fetching icons have the same answer on every
monitor, so doing them per bar would be the same work several times over. Each bar is then handed
its own list and decides the order, the grouping, the scrolling and the drawing for itself. A
window dragged to another monitor simply stops appearing in one list and starts appearing in
another, on the pass after it moved, so nothing has to watch for the move itself.

A bar is created without being shown. `BarHost.SyncBars` makes the window with `MainForm.Prepare`,
which creates the handle and nothing else: `OnHandleCreated` reads that monitor's scale factor,
builds the sizes from it and reserves the strip while nothing is on screen, and the first
`SetWindows` shows the finished bar. Shown first and positioned afterwards, a bar arrived as an
empty white window at the size the constructor guessed and was then moved and resized under the
user - once for the scale factor, once for the strip the system granted, and once more for each
AppBar message that followed. Plugging in a monitor showed all of it happening. `Form` is also
given `ShowWithoutActivation`, because a bar now appears when a monitor is plugged in as well as
at start-up, and that can be at any moment; a click on the bar still activates it, which is what
the three-step activation relies on.

`Core/Monitors/MonitorMap.cs` holds the arithmetic: given a window rectangle and the monitor
rectangles, the monitor the window covers most of, or the nearest one when it covers none of
any. That is the rule `MONITOR_DEFAULTTONEAREST` applies, done here so it can be tested without
a screen and so the answer is a position in the list of bars rather than a monitor handle that
would have to be matched back to one.

**A minimized window is the exception, and it is the reason this is not a one-line lookup.**
Windows parks one at roughly (-32000, -32000), which is on no monitor and nearest to whichever
monitor reaches furthest towards the top left. Its tab would appear on a bar it has nothing to do
with, and clicking it would restore the window onto a different monitor from the one whose bar
was clicked. `WindowService.RestoredBounds` reads `rcNormalPosition` from `GetWindowPlacement`
for such a window instead, which is where it comes back to.

Monitors can run at different scale factors. The process is per-monitor DPI aware, and each bar
reads `GetDpiForWindow` on its own handle and builds its own `BarMetrics` from it. A bar is given
its monitor's rectangle before its window is created, so Windows creates it on that monitor and
the first reading is already the right one.

### Three-step activation

See the README section on reliable window activation. The three strategies are deliberate: which
one succeeds varies by environment, so none of them should be removed as redundant.

### Keyboard shortcuts for numbered tabs

A shortcut does what a click on the tab does, and nothing more: `MainForm.ClickTabAt` calls the
same `ClickTab` a click does. A number is a position in the row, counted from the left, and it is
drawn on the tab, because positions shift as windows open and close and the user has to be able to
see which window a key reaches.

The keys are a fixed list in `Core/Shortcuts/TabShortcuts.cs`, and the setting is off by default.
`RegisterHotKey` takes a combination away from every other application while the bar runs, and
none is free: Word, Chrome, Excel, File Explorer and the Windows taskbar between them use Ctrl, Ctrl+Shift
and the Windows key with a digit or an F key. Ctrl+Alt with a digit is not offered at all, because
Windows treats AltGr as Ctrl+Alt and the bar would stop AltGr typing characters on European
layouts. F12 is reserved for the debugger.

There is one set of shortcuts for the whole application, so `BarHost` holds them, through a
message-only window in `Services/TabHotkeys.cs`; a bar comes and goes with its monitor. A number
reaches the bar of the monitor that holds the foreground window, placed by the same
`MonitorMap.Owner` that deals windows to the bars. A combination another application already holds
is reported once, in a notification from the tray icon, and the others stay registered.

### Too many tabs to fit

Tabs share the width evenly until they reach the minimum in `Core/Layout/BarMetrics.cs`, which
is wide enough for the icon and the first four characters of the title. Below that they stop
shrinking and the row scrolls instead, by the mouse wheel, by an arrow at each end, or
automatically when the foreground window changes. No tab is ever dropped: a window missing from
the bar is the one failure this application must not have.

An icon-only stage was tried and removed. A row of windows from one application shows the same
icon over and over, so the text is the only thing that tells them apart.

### Marking the active tab

The tab of the window in the foreground is drawn with an outline and is otherwise exactly the same
tab as every other one - the same bounds, the same size, the same place for its icon and its title.

Colour could not carry it alone. The active fill against an inactive tab is 1.27 to 1 on the light
palette and 1.63 to 1 on the dark one, where WCAG asks for 3 to 1 to tell one part of an interface
from another, and reaching that by fill alone would mean a mid grey tab in a light bar - every
other tab paying for the one being marked. `BarPalette.TabActiveOutline` carries it instead, and
`BarPaletteTests` holds it to 3 to 1 against both the fill it surrounds and the bar behind it.

Drawing the active tab taller was tried first and removed. A group's accent runs along the top edge
of its tabs, and `DrawGroupBand` puts it at the tab's own top so that the accent joins up across
the row. Raising one tab moved its accent down from the edge it shares with its neighbours and
squared off the ends the corner radius had rounded, so the band came out of line exactly where a
group most needs to read as one. Height and the accent cannot both own the top edge.

The outline is drawn before the accent, so a marked tab keeps the full thickness of its band and
the outline marks it down the sides. Its foot goes one outline width past the bottom of the bar:
the outline follows a closed path, and a bottom edge left on the last row of pixels would be drawn
as a line under the tab rather than the open foot a tab standing on the edge of the bar should
have.

### Which tab the mark goes on

Not simply the foreground window. The bar activates itself when it is clicked, as the section on
three-step activation explains, so touching the bar at all takes the foreground away from the
window the user was in. A click hands it back on release, through `ClickTab`. A drag does not: it
ends with no window to activate, so the bar is still in front when the button comes up, and the
row would sit unmarked until the user went somewhere else. The fill alone made that easy to miss;
an outline does not.

So `WindowToMark` asks `Core/Focus/ActiveMark.cs` instead, and a window of this application's own
never takes the mark - the window that held it keeps it, which is what the Windows taskbar does
with its own highlight while it is being used. A window the bar does not list cannot hold the mark
either, so a handle Windows has since given to something else cannot inherit one.

`ActiveMark` is given three booleans rather than window handles, so the rule can be tested on any
platform while asking Windows which window is which stays in the UI layer. `IsOwnWindow` compares
process ids rather than handles: the bar is not the only window this application puts on screen,
and the settings dialog or a menu can be what a click leaves in the foreground.

This also settles a piece of timing. `ClickTab` minimizes a tab that is already in front, and it
reads `tab.Active` to decide. That flag used to depend on whether the 250 ms refresh happened to
land between the press and the release; now the mark stays put while the bar is in front, so the
answer is the same either way.

Giving the active tab a larger share of the width was considered and dropped as well (#9).
`TabStrip.Measure` returns one width for the whole row and four calculations read it, so two
widths would mean rebuilding all four. The active tab also changes whenever the user switches
window, so its width would change with it and move every tab to its right - the opposite of what
a bar for reaching a window at once should do.

### Previewing a window

Resting the pointer on a tab can show a live picture of that window, which is how two windows of
one application are told apart when their icons and the first few characters of their titles are
the same. It is a setting, and it is off until it is asked for: a preview holds a window and a
registration with the desktop compositor, which draws the source window a second time for as long
as the pointer rests. Nobody's bar starts doing that because they updated.

The picture is not taken and drawn by this application. `DwmRegisterThumbnail` asks the compositor
to draw one window inside another, so what appears is the window as it is now, and it costs
nothing to keep current. `UI/PreviewWindow.cs` owns the registration and releases it in the same
call that hides the window: a registration outlives the call that made it and belongs to no window
on its own, so hiding without releasing would leave the compositor drawing for nobody.

**The window's title is drawn under the picture, and the tooltip stands down while it is.** The
two answer different questions - which window this is, and what it is called - and both are worth
having, but a picture above and a tooltip below arriving together are harder to read than either
alone. The picture cannot carry the title itself: a 1920 pixel window drawn 280 wide is at 15 per
cent, which puts its title bar text at about two pixels. So the preview carries both, the way the
Windows taskbar does with its own thumbnails, and `UpdateToolTip` answers with nothing while a
preview is on screen. Every place that recomputes the hovered tab therefore calls `UpdatePreview`
before `UpdateToolTip`, so the tooltip is asked after the old preview has gone rather than before.

The title comes out of the same room above the bar as the picture, so `PreviewWindow.TitleHeight`
is read before the picture is measured and the two are placed as one panel.

**The preview window must never take the foreground.** The bar activates itself when it is
clicked, and the three-step activation depends on that being the bar rather than anything else
this application owns. `WS_EX_NOACTIVATE` and `ShowWithoutActivation` are what keep it out of the
way, and `WS_EX_TOOLWINDOW` keeps it out of Alt+Tab.

`Core/Preview/PreviewPlacement.cs` holds the two decisions that are easy to get wrong and need no
screen to check: `Fit` gives the size, keeping the window's own shape and never enlarging it, and
`Place` centres it over its tab and brings it back onto the screen at either end. `Fit` is handed
the room above the bar as its maximum height, which is why `Place` has nothing to bring down from
the top.

One instance of the window is kept for the life of the bar rather than one per preview: the
pointer crossing a row of tabs would otherwise create and destroy one for each. It is created on
the first preview, so a bar left on the default setting never makes it at all.

A minimized window needs no special case. It was expected to be the one that did - the compositor
draws what is on screen, and a minimized window is not - but Windows keeps enough of one that
`DwmRegisterThumbnail` shows it like any other, which hand testing on Windows settled after the
code had been written the other way round. Nothing anywhere asks whether the source is minimized.

The panel draws the window's icon in the picture area first and lets the compositor draw over it,
so a window it has no picture of still says which application it belongs to. That was written as
the answer for minimized windows and is the fallback for whatever else turns out to have none - a
window that has never been shown, for one. Either way there is no empty box.

The icon is drawn at the size it actually is rather than filled to the area. A window usually
answers `WM_GETICON` with 16 pixels, and stretched across a preview that is a blur; small and
sharp says which application this is, and the title beneath says which window.

The pointer can move onto the panel and read the title there, which is why it sits against the top
of the bar with nothing in between: a gap is desktop, and the bar would clear its hover the moment
the pointer touched it. `MainForm.PointerIsAtPreview` is what keeps the hover while the pointer is
on the panel, in `RecomputeHover`, `OnMouseMove` and `OnMouseLeave`, and
`PreviewWindow.PointerLeft` is what takes the panel down once the pointer has left it without
landing back on the bar.

Touching the bar is not the whole of it. The strip the bar leaves above the tabs, `TopOffset` tall,
belongs to no tab: the panel covers its top row and the tabs start below it, so a couple of pixels
in between are on the bar and on nothing at all. `PointerIsAtPreview` counts those as being at the
panel, or the hover clears there and the preview goes as the user reaches for it. A pointer moving
quickly crosses them within one mouse message and never notices; a slow one lands in them every
time, which is how this was found.

The panel has a tooltip of its own for a title it had to cut short, shown over the title alone.
Over the picture it would cover what the pointer came to look at, and a title already shown in
full has nothing to add.
### Dragging a tab

A left press on a tab does nothing on its own. The window is activated on release, and only if
the pointer is still on the same tab, because the same press may turn out to be a drag. Acting on
the press instead would minimize a window the moment the user started to drag its tab.

The drop position comes from `TabStrip.DropIndex`, a pure function: a tab takes the next slot as
soon as its leading edge passes the middle of it. The refresh keeps running during a drag, so
the dragged tab is tracked by window handle rather than by index, and its position is reapplied
after every layout pass.

### Two menus, shown by hand

The bar does not use the `ContextMenuStrip` property. That property always shows the same menu,
and which menu belongs here depends on where the click landed: a tab has Close, Close others and
Minimize, while the space around the tabs has Settings, Refresh and Exit. The right button is
therefore read in `OnMouseUp`, and the menu shown from there. The tab menu acts on a window
handle rather than an index, so a refresh while it is open cannot move it to another window; the
commands that close one side of the row look the tab's position up when they run, for the same
reason.

### The interface text

Nothing the user reads is written where it is drawn. Every piece of it has a name in
`Core/Localization/StringId.cs` and a line in each table in `Core/Localization/UiStrings.cs`,
and `UiText` reads one language of that table. English is the source language; every other table
is a translation of it.

**A plain table rather than `.resx` and satellite assemblies.** A satellite assembly adds a
folder and a DLL for each language, and this application is distributed as a single executable.
The tables are compiled in with everything else in Core, which also means they can be tested on
any operating system. Two unit tests hold them together: every table answers every name, and no
table holds a name the others do not.

**Adding a language costs one table and one row.** The table goes in `UiStrings`, the row in
`Languages.All`. The settings dialog lists whatever stands in that list, under each language's
own name, so nothing else is edited. `Languages.Canonical` says which row a Windows culture
belongs to: Chinese and Portuguese cannot be answered by the two-letter code alone, and
everything else is matched on it.

**Only English and Japanese have been read by someone who knows them.** The parity test holds
every table to the same set of names; nothing holds a translation to what it ought to say. A
translation that reads wrongly to a native speaker is worth an issue or a pull request.

**The font follows the language.** Chinese, Japanese and Korean share code points, so one font
cannot serve all three: a Japanese font draws Chinese text with Japanese letter shapes, which a
Chinese reader sees as wrong rather than as a missing character. Each language names its family
in `Languages.All`, and `UI/UiFonts.cs` falls back to the font Windows draws its own dialogs in
when the family is not installed, which a stripped-down Windows can be missing.

**A change of language applies at once**, like every other setting here. The bar rebuilds its
menus and its font, and the settings dialog builds itself again from the same code that built it
the first time, so there is no second list of which control holds which piece of text. Two
things wait for the message that changed them to finish being handled: the dialog rebuilds
itself through `BeginInvoke`, because it disposes the box the change came from, and the menus
the bar replaces are kept until it closes, because the menu whose Settings item opened the
dialog is still held by Windows Forms further up the stack.

### Grouping the row by application

`Core/Grouping/TabGrouping.cs` answers two questions that need neither the UI nor the Windows
API: which group a tab belongs to, and what order the row is drawn in. The bar hands it one
group name per tab and gets back the order, so the rule is unit tested rather than inferred from
what the bar looks like.

`Arrange` has to give an arranged row back unchanged. The refresh runs four times a second, so
anything that moved a tab on the second pass would move it again on the third and the row would
never come to rest. A group takes the place of its first window and the windows inside it keep
the order they arrived in, which is what makes that true.

It is `_order` that gets arranged, not `_tabs`. `_order` is the display order that survives the
next refresh, and dragging writes the same move to both lists by index, so arranging one alone
would let the two disagree. Turning grouping off therefore leaves the tabs where grouping put
them: the order they opened in is not recorded anywhere.

**A drag moves one tab inside its group, and the whole group once it passes beyond it.**
`TabGrouping.PlanDrag` decides which, and `TabStrip.MoveRange` applies it to the three lists that
have to agree: `_order`, `_tabs` and the group ids the next drag step reads.

A single tab cannot leave its group, because grouping is worked out again on the next refresh and
there is nowhere to record that it had left: within 250 ms it would be back, and a bar that undoes
what the user just did is worse than one that would not let them do it. A whole group has no such
problem, and the reason is the rule `Arrange` already follows. Arrange orders groups by where each
one's first window sits, so a group whose tabs move together as a block is already the order
Arrange would give back. The move is idempotent, and it stands. `ArrangeAfterAGroupMoveChangesNothing`
in the tests is what holds that: if it ever fails, a dragged group springs back to where it was.

A window that is the only one of its application, or one whose executable could not be read, is a
block of one, so it travels alone.

**A drag that has moved a group keeps moving that group and nothing else.** A group move leaves
the pointer over the group it has just carried across, and reading that as a move inside the group
would pull the held tab to whichever slot the pointer had reached, reordering tabs the user never
took hold of - dragging a group somewhere quietly rearranged its contents. `PlanDrag` is told
whether the drag is already carrying a group and answers with nothing rather than a move inside
one. Reordering inside a group is what a drag that never leaves it is for.

**Anything that crosses a group waits for the pointer to travel as far as the row shifted last
time**, which `TabStrip.MovedFarEnough` decides. This is not a nicety, and it took two attempts.

`DropIndex` reads the pointer alone, so the two arrangements - this group before that one, or
after it - are separated by a single pixel of pointer travel. Worse than a shaking hand: a tab
that has just jumped a group is, from its new place, being asked to jump back, and it does so on
every mouse move without the pointer going anywhere at all. That was seen as a single tab
flickering left and right over a group.

The measure is how far the row shifted, not how many tabs moved. A single tab passing a group of
two shifts the row by two just as a group of two does, and the first attempt at this - which
asked for room only when more than one tab moved, and only ever a single tab's width - left both
of those cases short. Undoing a jump of two tabs now asks for two tabs of travel back, the same
distance that made it. A shift of one slot is the ordinary swap with a neighbour, which needs no
help: the tab itself takes the slot under the pointer, leaving half a tab of room. A tab dragged
inside its own group is not held back either, having the room already.

**The layout is not changed at all.** `TabStrip.Measure` gives every tab one width and one gap,
and `DropIndex`, `ScrollToShow` and the hit testing all read that same step; a wider gap at a
group boundary would mean changing all of them together, and the position a tab is drawn at
could no longer be assumed to be the position it would be dropped at. So a group is marked with
an accent along the top edge of its tabs, carried across the gap between two tabs of one group
so the group reads as a single band, and the rule between two groups is drawn inside that same
gap. If a wider separation is ever wanted, it needs a second measuring function and every reader
of the step moved onto it, which is a change of its own.

A group of one window is not marked. The accent says "these belong together", which a single tab
has nothing to say to, and marking every tab of a row where no two windows share an application
would colour the whole bar and tell the user nothing.

### Which accent a group is given

`TabGrouping.AccentFor` answers with a number from 0 to 7, which is an index into
`BarPalette.Accents` and so into the shade of the palette in use. A group whose accent the user
chose keeps that one. The rest are derived, and the derivation has two parts.

The first is a hash of the group's name, FNV-1a over its lower-cased characters, taken modulo the
palette size. It is written out rather than taken from `string.GetHashCode`, which is randomized
per process on .NET Core and later: an application would be a different colour every time the bar
started, and a different colour again on the other target framework.

The second part is there because a hash cannot avoid a collision. Eight accents are few enough
that two different names agreeing is met rather than unlucky - about one chance in three with
three groups, and certain past eight - and two groups in the same colour is exactly what the
accent is meant to rule out. So the accents chosen by hand are reserved first, and then the groups
left automatic are walked in the order the settings hold them, each keeping the accent its name
gives when that one is still free and taking the next free one when it is not.

The settings order is used because it is the one order available that does not change by itself,
which is what keeps the answer the same on every run. The cost is that adding a group can move the
accent of a group listed after it; choosing an accent by hand is how a user holds one still.

Only the groups the user defined take part in that. A group that is one application is not in the
settings at all, so there is nothing there to hold it apart from anything else, and a row of half
a dozen applications repeats an accent often.

`TabGrouping.AccentsFor` covers what is left, on the row rather than in the settings. Where a
repeat does harm is between neighbours: the band is carried across the gap inside a group, so two
groups side by side in one colour read as a single group, which is the one thing the band is there
to say. Two groups in the same colour with something between them are only two groups in the same
colour. So the row is walked from the front, and where a group's accent matches the group before
it, one of the two moves on. The one that moves is the one whose accent was derived; an accent the
user chose stays where they put it and its neighbour gives way, and when both were chosen both are
left alone. A group of one window is not marked, and an unmarked group breaks the band, so the
group after it has nothing to differ from.

This is the row's own order, so a group can change colour when it is dragged to a new neighbour or
when a window opens beside it. That is what the guarantee costs, and it is paid on the two groups
the user is looking at rather than across the whole bar. Ordering every group by the row instead,
and holding all of them apart that way, would spread the same instability over every colour on the
bar.

### Reading the process behind a window

`WindowService.GetExecutablePath` opens the process with `PROCESS_QUERY_LIMITED_INFORMATION` and
asks `QueryFullProcessImageNameW`. `Process.MainModule.FileName` would be shorter, but it needs
`PROCESS_VM_READ`, which is refused for an elevated process and for one of a different bitness,
and it answers with an exception rather than a result. The limited right is granted in both
cases, so a window owned by an elevated application still lands in the right group even though the
bar cannot fully control it.

A packaged application - Calculator, Settings, Photos - is drawn in an `ApplicationFrameWindow`
owned by `ApplicationFrameHost.exe`. Asked directly, every one of them answers with the same
executable and they would all be shown as one group, so the frame's children are asked instead.

`ProcessInfoCache` remembers the answers, including the failures: the refresh runs four times a
second, and a window this application may not query would otherwise be asked again on every
pass. Nothing expires, because a window cannot change the process that owns it. Entries are
dropped from the same live set the icon cache is pruned against, so a handle Windows later reuses
is looked up again rather than answered from the old entry.

Grouping is matched on the executable's file name rather than its full path, because that is how
people recognise an application; two copies of one program installed in different folders are
the same application to the person looking at the bar. The cost is that two unrelated programs
both called `app.exe` are treated as one.

### Leaving a window off the bar

Two separate lists decide this, and they are kept apart on purpose.

The first is the shell's own window classes - `Shell_TrayWnd`, `Progman`, `WorkerW` and the rest -
which is built into `WindowExclusion` and cannot be shortened by anything the user does. A bar
that listed them would be listing the taskbar under it and the desktop behind it. The class name
is on the window itself, so `WindowService.IsTaskWindow` asks while the windows are being
enumerated.

The second is the user's own list, in `AppSettings.ExcludedApplications`, and it names
executables rather than window classes: people recognise an application by the program it is,
not by a class name they have never seen. Reading the executable behind a window costs a process
query, so it is asked afterwards, in `BarHost.WithoutExcludedApplications`, and only for the
windows that got past the first list. While the list is empty that method returns what it was
given without reading a single process, so a bar nobody has configured costs exactly what it did
before the setting existed. Once something is excluded, `ProcessInfoCache` answers each window
after the first query, so the 250 ms refresh costs a dictionary lookup rather than a process
query.

`ProcessInfoCache` is pruned against the windows that were *offered*, not the ones that were
kept. Pruned against the shorter list, an excluded window would be forgotten and looked up again
four times a second for as long as it stayed open - the one window in the session that is
guaranteed never to be drawn would be the most expensive one on the bar.

The same list of offered windows is what the settings dialog is shown. An application excluded
from the row still has a line in the dialog, ticked, so the choice can be undone; taken from
the row instead, the tick that hid it would have been the last thing the user could do to it.

Matching is on the executable's file name, exactly as grouping matches, and carries the same
cost: two unrelated programs both called `app.exe` are excluded together.

### The order applications are given

A tab used to land wherever its window happened to open. The refresh appended every window it
had not seen before, so the row came out in the order `EnumWindows` answered in. Grouping brings
the windows of one application together but says nothing about which application comes first, and
dragging is lost when the application exits.

`AppSettings.ApplicationPriority` is the user's answer: executable names, in the order they should
appear. **Position in the list is the rank**, which makes it the one list of names that
normalization does not sort - sorting it would throw the setting away. An executable the list does
not name ranks last, which is where a new window already went. `Core/Ordering/AppPriority.cs`
holds the arithmetic, and being strings and no window handles it is unit tested on any platform.

**The order decides where a tab is inserted, not where it is held.** The row is rebuilt four times
a second, so putting it back into priority order on every pass would undo a drag within 250 ms -
the same reason this document gives above for not letting a single tab leave its group.
`MainForm.SetWindows` therefore asks `AppPriority.InsertionIndex` where each newly seen window
goes, in front of the first tab that ranks below it, and the whole row is put in order at two
moments only: when the bar starts, and when the user changes the list. `BarHost.PriorityChanged`
is what tells
that change apart from every other settings change, so that changing the colours does not pull a
dragged tab back.

**One list settles both levels.** The sort runs before grouping, and `TabGrouping.Arrange` puts a
group where its first window sits, so bringing the highest-ranked window to the front carries its
whole group with it. The windows inside a group come out in the list's order for the same reason.

`AppPriority.Sort` is an insertion sort rather than `List.Sort`, because it has to be stable.
Every application the list does not name is of equal rank, so an unstable sort would shuffle the
tabs of everything the user never mentioned. A row is tens of tabs at the most and this runs twice
a session, so the cost of the simpler algorithm is not worth measuring.

**Nothing is read while the list is empty.** The executable behind a window costs a process query,
so the branch that appends is the one the bar has always had, and a bar nobody has ordered reads
no process here at all - the same bargain grouping and exclusion both make. Once a list is set,
`ProcessInfoCache` answers each window after the first query.

### Telling the user a new version exists

A release attaches an installer, a portable ZIP and the bare executable, and none of the three
comes with a package manager entry, so nothing would ever tell the user that a newer release
exists. The bar reads the version number of the newest release from GitHub and says so. **It does
no more than that.** It downloads nothing and replaces nothing.

That limit is the design, not a stage on the way to something else. The executable is not
code-signed, so there is little for a downloaded replacement to be checked against, and a
self-replacement that failed would leave the user with an application that will not start.
Telling the user costs neither. The installer (#21) is one reason the file it writes goes to
`%LOCALAPPDATA%\Programs` rather than `Program Files`: what the user installed without
elevation, the user can replace without elevation.

**The version is read from `api.github.com/repos/.../releases/latest`**, with
`DataContractJsonSerializer` and a contract naming the one field that is used. That is the tool
the settings file already uses, and no NuGet package for JSON is taken: the application is
distributed as a single executable. Only `tag_name` is named, so a change elsewhere in the
response cannot break the read. The alternative considered was reading the `Location` header of
the redirect from `github.com/.../releases/latest`, which needs no parser at all; the documented
endpoint was preferred, at the cost of an unauthenticated limit of 60 requests an hour per
address, which one check a day does not approach.

**The address handed to the shell is a constant.** `UpdateService.LatestReleaseUrl` is built from
the owner and repository names in that file and never from anything the response contained.
`Process.Start` opens whatever it is given, and a URL taken from a network answer is a URL chosen
by whatever answered.

**The check waits ten seconds after the bar appears.** At logon the network is frequently not up
when the first window is drawn, and a check that ran immediately would fail for a reason that has
nothing to do with whether a release exists. It rides the 250 ms timer that already runs, so no
second timer is introduced.

**Nothing is reported unless the user asked.** The automatic check is silent when it fails and
silent when there is nothing newer, for the reason `SettingsStore.Load` gives for never raising a
dialog: the bar starts at logon where nobody is watching. `Check for updates...` in the menu
always answers, because a person pressed it. One path serves both, and a flag says which.

**A release is announced once.** `LastNoticedRelease` in the settings holds what the user was last
told, compared as a version rather than as a string so that `v0.4.0` and `0.4.0` are not two
different pieces of news. Without it the notice would return at every logon until the user
updated, which is how a reminder becomes a nuisance.

**The time of the last check is written only when GitHub answered.** A machine that was offline at
logon should try again on the next start rather than wait another day.

**`AppSettings.CheckForUpdates` is `bool?` and not `bool`.** `DataContractJsonSerializer` does not
run the constructor, so a settings file written before the setting existed leaves the property
unset; a plain `bool` would arrive as `false` and turn the check off for exactly the people who
already had the application, while a new installation got it. Null means "not chosen" and
`Normalized` reads it as on; a `false` written into the file by hand is still honoured.

**The menu entry sets its own text as it opens.** `BuildMenu` is called twice, once for the bar
and once for the tray, so two live items exist for every entry and a field could only point at one
of them. The `Opening` handler is added in `BuildMenu` too, so both copies get it from one place.

**The Start menu entry reads the folder, not a remembered answer.** It is added by the same
`Opening` handler, because the shortcut can be made or deleted by hand while the menu is closed.
`Services/StartMenuShortcut.cs` writes the `.lnk` through `IShellLinkW` and `IPersistFile`, declared
in `NativeMethods.cs`, into the current user's Programs folder, and `Core/StartMenu/StartMenuEntry.cs`
names the places it can be: directly in that folder, or in the folder of the same name that
installers up to v0.11.0 made. Both count as "already there", so a second shortcut is never made
beside the installer's. The installer puts its own shortcut in the first place, and removes the
old folder when it installs over one (#141).

**The menu remembers across runs, the notice does not.** `LastNoticedRelease` is read at startup
and, when it names a release newer than this build, the menu says so before any check has run. The
check runs at most once a day, so a bar started again the same day runs none; without this the
menu would fall back to "Check for updates..." while a newer release sat in the settings file. The
notification is still shown once per release. A check that comes back up to date clears the value,
so a stale entry cannot survive an answer that contradicts it.

**The time is stored as a string.** `DataContractJsonSerializer` writes a `DateTime` as
`/Date(1757246400000+0900)/`, which carries a time zone and can be neither read nor typed by a
person. The settings file is meant to be editable by hand.

Everything decidable without a network or a window lives in `Core/Update/`: reading a version out
of a tag, comparing two of them, and deciding whether a check is due. `Services/UpdateService.cs`
makes the request and answers with one of three outcomes. `BarHost` owns the thread the answer
comes back on, and everything the user sees. The answer is left in a field for the next timer
tick rather than posted to a window, because the application owns no window of its own and the
bars it does own can be taken away by a monitor being unplugged while the request is in flight.

### Who owns what, and how a leak is caught

The bar is open for as long as the user is logged in, so anything it fails to release stays lost
for the whole session. Ownership is therefore written down rather than assumed.

| Object | Owner | Released |
|---|---|---|
| Window icons | `_iconCache` in `BarHost` | when the window closes, when the icon is refreshed, and in `BarHost.ReleaseResources` |
| The application menu, the `NotifyIcon`, the timer | `BarHost` | `BarHost.ReleaseResources` |
| The tray icon handle from `ExtractIconExW` | `BarHost` | `DestroyIcon` in `BarHost.ReleaseResources` |
| Event hooks from `SetWinEventHook` | `_hooks` in `BarHost` | `UnhookWinEvent` in `BarHost.ReleaseResources` |
| Hot keys from `RegisterHotKey`, and the window they belong to | `_hotkeys` in `BarHost` | `TabHotkeys.Dispose`, from `BarHost.ReleaseResources` |
| The bars themselves | `_bars` in `BarHost` | `CloseForHost` when a monitor goes, and in `BarHost.ReleaseResources` |
| `Font`, `ToolTip`, the tab menu, the preview window | each `MainForm` | `MainForm.ReleaseResources` |
| The AppBar registration | each `MainForm` | `UnregisterAppBar` in `MainForm.ReleaseResources` |
| The process handle from `OpenProcess` | `WindowService.GetExecutablePath` | `CloseHandle` in that method's `finally` |
| `Pen`, `SolidBrush`, `GraphicsPath` while painting | the `using` statement around them | end of the statement |
| The `HttpClient` and the response of an update check | the `using` statements in `UpdateService.FetchLatestTag` | end of the statement |
| The process `Process.Start` hands back when a release page is opened | the `using` statement in `BarHost.OpenReleasePage` | end of the statement |
| Controls in `SettingsForm` | the `Controls` collection they are added to | the form's own `Dispose` |

A bar's `ReleaseResources` runs from two places and does its work only once: `OnFormClosing`, so
the desktop gets its space back the moment the bar is closed, and `Dispose(bool)`, so nothing is
left registered when the form is disposed without having been closed. An AppBar registration
that outlives its bar reserves a strip of desktop that nothing gives back, which is why a
monitor being unplugged goes through the same path as the application closing. It runs before the base
`Dispose`, because removing the AppBar registration needs a window handle that still exists.

Three analyzer rules guard this, raised to warnings in `.editorconfig` and therefore build
failures: `CA1001` for a type that holds a disposable field without being disposable itself,
`CA2000` for an object created and then dropped, and `CA2213` for a field `Dispose` never
releases. `EnableNETAnalyzers` in `Directory.Build.props` is what brings them to the `net48`
target, which the SDK would otherwise leave unanalysed.

Where a Windows Forms container owns a field — a control in a `Controls` collection, an item in
a menu — the field carries a `SuppressMessage` naming that owner. `CA2213` cannot see ownership
of that kind and would otherwise ask for a second release, which is one more thing to keep in
step. `CA2000` is given `dispose_ownership_transfer_at_method_call` for the same reason: without
it, every control added to a collection reads as an object dropped without being disposed.

The analyzers read the source, not a running program, so they cannot see a collection that grows
without limit. That needs a person:

1. Start the bar and open Task Manager, Details tab.
2. Add the Memory, Handles, USER objects and GDI objects columns, and find
   `WindowsSimpleTaskTabBar.exe`.
3. Open and close windows, change the bar height, drag tabs and open the menus, for at least 30
   minutes.
4. All four numbers should move up and down and settle. A number that only ever rises is the
   symptom to report.

### Refresh strategy

`SetWinEventHook` reports window creation, destruction, show, hide, title change, and foreground
change. The callback only sets a dirty flag; a 250 ms timer performs the actual refresh so that
bursts of events collapse into a single update. A full refresh also runs every two seconds as a
safety net in case an event is missed.

### The application icon

`src/WindowsSimpleTaskTabBar/Properties/app.ico` is a rounded square of blue with tabs stacked on
it, each one stepped down and to the right of the one behind, the way overlapping windows sit on a
screen. The blue fills the frame and is the one the rest of the interface uses. The tab in front is filled
white, as the active tab is on the bar; the ones behind it carry the pale shade of an inactive tab,
and each is partly hidden by the one in front of it.

Each tab keeps a blue outline of its own. Against the blue behind it, that outline shows only where
two tabs overlap, which is what it is for: without it, two pale tabs run into each other and the
stack reads as one shape.

Every shape inside the square is a straight line on whole pixels, so nothing there is ever blended.
That is what keeps the icon sharp at 16 pixels, which is the size the taskbar and the notification
area ask for. An icon exported from a vector drawing lands its edges between pixels, and the
renderer then spreads each one across two columns, which is what makes a small icon look soft. The
four corners of the square are the only part-transparent pixels in it: 20 of 256 at 16x16.

Three tabs at 16 and 20 pixels would leave two pixels of each tab behind showing, which reads as a
blue smudge rather than as a stack, so those two sizes carry two tabs and the other three carry
three. Nobody sees two sizes at once, and legibility at the size actually being looked at wins.

`tools/make-app-icon.py` draws it, and is the only copy of that design; the `.ico` is an output.
Run it by hand after changing the script, with `python3 tools/make-app-icon.py`. It writes the
icon in place, needs the standard library alone, and no part of the build calls it. The
proportions are held per size in its `GEOMETRY` table rather than scaled from one drawing, because
an outline one pixel wide at 16x16 has to stay one pixel rather than becoming two thirds of one.

In that table, `start` is the blue left above and to the left of the stack, and
`size - (start + (count - 1) * step + side)` is the blue below and to the right of it. The two are
kept equal, so the stack sits in the middle of the square. Both also have to clear the corner,
which cuts 0.293 of the radius in from each edge at the point it is deepest; a tab that crossed it
would hang outside the square. The script prints none of this, so check the drawing after changing
any of them.

The five sizes are 16, 20, 24, 32 and 48, all stored uncompressed, which every reader of an icon
understands. They come to about 19 KB inside an executable the READMEs keep under 250 KB, so a
size added here is paid for there. `BarHost.LoadSmallApplicationIcon` reads the 16-pixel entry
back out of the executable for the tray, so this file is the only copy of the image.
