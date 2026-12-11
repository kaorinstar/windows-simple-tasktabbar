using WindowsSimpleTaskTabBar.Core.Grouping;
using WindowsSimpleTaskTabBar.Core.Localization;
using WindowsSimpleTaskTabBar.Core.Shortcuts;
using WindowsSimpleTaskTabBar.Core.Update;

namespace WindowsSimpleTaskTabBar.Core.Settings;

/// <summary>
/// How tall the bar is drawn.
/// </summary>
public enum BarHeightMode
{
    /// <summary>The original height, with room for a 16 pixel icon and readable text.</summary>
    Standard = 0,

    /// <summary>A shorter bar, for giving the height back to the windows below it.</summary>
    Compact = 1,
}

/// <summary>
/// Which edge of the screen the bar sits on.
/// </summary>
public enum BarEdgeMode
{
    /// <summary>
    /// The edge the Windows taskbar is on, followed as it moves.
    /// </summary>
    /// <remarks>
    /// A taskbar on the left or the right edge leaves the bar at the bottom, because the bar is
    /// a horizontal row of tabs and has no side edge to follow the taskbar onto (#17).
    /// </remarks>
    FollowTaskbar = 0,

    /// <summary>The bottom edge, whichever edge the taskbar is on.</summary>
    Bottom = 1,

    /// <summary>The top edge, whichever edge the taskbar is on.</summary>
    Top = 2,
}

/// <summary>
/// Which monitors carry a bar.
/// </summary>
public enum MonitorMode
{
    /// <summary>
    /// A bar on every monitor, each one listing the windows on its own monitor.
    /// </summary>
    /// <remarks>
    /// Zero, so a settings file written before this setting existed reads as this one. The bar
    /// exists to reach a window that is behind another, and a window on a second monitor was
    /// out of reach of the only bar there was.
    /// </remarks>
    EveryMonitor = 0,

    /// <summary>
    /// One bar, on the primary monitor, listing every window in the session.
    /// </summary>
    /// <remarks>
    /// Every window, wherever it is, rather than the primary monitor's alone: this is the one
    /// bar there is, and a window it left out would have nothing to reach it from.
    /// </remarks>
    PrimaryOnly = 1,
}

/// <summary>
/// Which colours the bar draws with.
/// </summary>
public enum ColourMode
{
    /// <summary>The palette Windows is set to, followed as it changes.</summary>
    FollowWindows = 0,

    /// <summary>The light palette, whatever Windows is set to.</summary>
    Light = 1,

    /// <summary>The dark palette, whatever Windows is set to.</summary>
    Dark = 2,
}

/// <summary>
/// Every user setting, in one place.
/// This type has no UI and no Windows API dependency, so it can be unit tested on any platform.
/// </summary>
/// <remarks>
/// Plain public properties with a parameterless constructor: the settings file is written by
/// serializing this type directly, so it must stay a simple data holder.
/// </remarks>
public class AppSettings
{
    /// <summary>
    /// The schema this instance was written with. Present from the first release so that a later
    /// version can tell an old file apart from a new one instead of guessing.
    /// </summary>
    public const int CurrentSchema = 12;

    /// <summary>How many accents a group can be marked with.</summary>
    public const int AccentCount = 8;

    /// <summary>The most groups the user may define, and the most executables one may hold.</summary>
    private const int MaxGroups = 64;
    private const int MaxExecutablesPerGroup = 256;

    /// <summary>The most applications the user may exclude.</summary>
    private const int MaxExcludedApplications = 256;

    /// <summary>The most applications the user may put in a priority order.</summary>
    private const int MaxPrioritizedApplications = 256;

    public int Schema { get; set; } = CurrentSchema;

    public BarHeightMode BarHeight { get; set; } = BarHeightMode.Standard;

    /// <summary>
    /// Which edge of the screen the bar sits on, and whether it follows the taskbar there.
    /// </summary>
    /// <remarks>
    /// Follows the taskbar by default, and a settings file written before this setting existed
    /// reads as following it too. On the taskbar's usual place at the bottom that is exactly
    /// what the bar did before this setting existed, so an update changes nothing for most
    /// people; someone whose taskbar is at the top gets the bar up there with it, which is what
    /// they would have chosen by hand.
    /// </remarks>
    public BarEdgeMode BarEdge { get; set; } = BarEdgeMode.FollowTaskbar;

    /// <summary>Which monitors carry a bar.</summary>
    /// <remarks>
    /// Every monitor by default, and a settings file written before this setting existed reads
    /// the same way. That does change what someone with two monitors sees after an update: a
    /// bar appears on the second one, and the windows on it move to that bar. It is the point
    /// of the application - a window you cannot see is a window you cannot reach - and the
    /// other choice is one radio button away.
    ///
    /// On a single monitor the two choices are the same bar, so nothing about this setting
    /// shows until a second monitor is plugged in.
    /// </remarks>
    public MonitorMode Monitors { get; set; } = MonitorMode.EveryMonitor;

    /// <summary>
    /// Which palette the bar draws with, and whether it follows Windows.
    /// </summary>
    /// <remarks>
    /// Follows Windows by default, which is what the bar did before this setting existed, so an
    /// update changes nothing for someone who does not open the settings.
    /// </remarks>
    public ColourMode Colours { get; set; } = ColourMode.FollowWindows;

    /// <summary>
    /// Whether windows of one application are brought together in the row and marked as a group.
    /// </summary>
    /// <remarks>
    /// Off by default. Turning it on reorders the tabs the user is looking at, which is not
    /// something to do to somebody who has only updated the application.
    /// </remarks>
    public bool GroupByApplication { get; set; }

    /// <summary>
    /// Whether resting the pointer on a tab shows a live picture of that window.
    /// </summary>
    /// <remarks>
    /// Off by default, and a plain <c>bool</c> rather than a nullable one for that reason: the
    /// serializer does not run the constructor, so a settings file written before this existed
    /// reads as false, which is the answer wanted anyway.
    ///
    /// Off because it is not free. A preview holds a window of its own and a registration with
    /// the desktop compositor, which draws the source window a second time for as long as the
    /// pointer rests. Nobody's bar starts doing that because they updated, and the tooltip still
    /// gives the full title to everyone who leaves this alone.
    /// </remarks>
    public bool ShowWindowPreview { get; set; }

    /// <summary>
    /// Whether the bar stays above ordinary windows, so one dragged over it passes behind it.
    /// </summary>
    /// <remarks>
    /// On by default, so a window dragged over the bar does not hide the tabs from someone who
    /// has never opened the settings. Either way the bar steps aside for a full-screen
    /// application.
    ///
    /// Nullable for the reason given on <see cref="CheckForUpdates"/>: a settings file written
    /// before v0.10.0 has no value for it, and a plain <c>bool</c> would arrive as false. Null
    /// means "not chosen" and <see cref="Normalized"/> turns it on. A file written by v0.10.0,
    /// when this was off by default, holds <c>false</c> whether or not the user chose it; the
    /// two cannot be told apart, so the stored value is kept rather than overriding a choice.
    /// </remarks>
    public bool? AlwaysOnTop { get; set; } = true;

    /// <summary>
    /// Which keys switch to a numbered tab, or <see cref="TabShortcutKeys.Off"/>.
    /// </summary>
    /// <remarks>
    /// Off by default, and a file written before this setting existed reads as off. Every key
    /// set takes its combinations away from every other application while the bar runs, so
    /// nothing is taken until the user has chosen what to give up (#122).
    /// </remarks>
    public TabShortcutKeys TabShortcuts { get; set; } = TabShortcutKeys.Off;

    /// <summary>
    /// Which language the interface is drawn in, as a language code, or
    /// <see cref="Languages.Automatic"/> to take it from Windows.
    /// </summary>
    /// <remarks>
    /// Automatic by default, and a file written before this setting existed reads as automatic
    /// too, so an update leaves the language where the user's Windows puts it.
    /// </remarks>
    public string Language { get; set; } = Languages.Automatic;

    /// <summary>
    /// The groups the user has defined by hand, which override the automatic one group per
    /// application.
    /// </summary>
    public List<AppGroup> Groups { get; set; } = new List<AppGroup>();

    /// <summary>
    /// The executables the user wants nearest the left end of the bar, in lower case and in the
    /// order they should appear, for example <c>code.exe</c> before <c>chrome.exe</c>. Empty
    /// until the user names one.
    /// </summary>
    /// <remarks>
    /// Position in the list is the rank, so this one is not sorted the way
    /// <see cref="ExcludedApplications"/> is: the order is the setting. An executable the list
    /// does not name ranks last, which is where a new window already went before this setting
    /// existed.
    ///
    /// File names rather than paths, for the reason grouping and exclusion both use one, and
    /// with the same cost: two unrelated programs both called <c>app.exe</c> share a rank.
    /// </remarks>
    public List<string> ApplicationPriority { get; set; } = new List<string>();

    /// <summary>
    /// The executables whose windows are kept off the bar, in lower case, for example
    /// <c>notepad.exe</c>. Empty until the user excludes something.
    /// </summary>
    /// <remarks>
    /// The file name rather than the full path, for the reason grouping uses one: that is how
    /// people recognise an application, and a program installed in two folders is one
    /// application to the person looking at the bar. It carries the same cost, that two
    /// unrelated programs both called <c>app.exe</c> are excluded together.
    ///
    /// This is the user's list. The shell's own windows are excluded by class name from a list
    /// built into <c>WindowExclusion</c> that nothing here can shorten.
    /// </remarks>
    public List<string> ExcludedApplications { get; set; } = new List<string>();

    /// <summary>
    /// Whether the bar looks for a newer release when it starts.
    /// </summary>
    /// <remarks>
    /// Nullable, and on when it has not been chosen. <c>DataContractJsonSerializer</c> does not
    /// run the constructor, so a settings file written before this setting existed leaves the
    /// property unset: a plain <c>bool</c> would arrive as false and quietly turn the check off
    /// for exactly the people who already use the application, while a new installation got it.
    /// Null means "not chosen" and <see cref="Normalized"/> turns it on; a <c>false</c> written
    /// into the file by hand is still honoured.
    /// </remarks>
    public bool? CheckForUpdates { get; set; } = true;

    /// <summary>
    /// When the last check reached GitHub, in UTC. Empty until one has.
    /// </summary>
    /// <remarks>
    /// A string rather than a <c>DateTime</c>; <see cref="UpdateCheckSchedule"/> says why.
    /// </remarks>
    public string LastUpdateCheckUtc { get; set; } = string.Empty;

    /// <summary>
    /// The newest release the user has already been told about.
    /// </summary>
    /// <remarks>
    /// Without it the same notice would appear at every logon until the user updated, which is
    /// how a reminder turns into a nuisance. Each release is announced once.
    /// </remarks>
    public string LastNoticedRelease { get; set; } = string.Empty;

    /// <summary>Bar height in logical pixels, before any DPI scaling.</summary>
    public static int HeightInPixels(BarHeightMode mode)
    {
        return mode == BarHeightMode.Compact ? 24 : 34;
    }

    /// <summary>
    /// Returns a copy with every value brought back into range.
    /// A settings file can be edited by hand or written by a different version, so nothing read
    /// from it is trusted.
    /// </summary>
    public AppSettings Normalized()
    {
        return new AppSettings
        {
            Schema = CurrentSchema,
            BarHeight = IsKnown(BarHeight) ? BarHeight : BarHeightMode.Standard,
            BarEdge = IsKnown(BarEdge) ? BarEdge : BarEdgeMode.FollowTaskbar,
            Monitors = IsKnown(Monitors) ? Monitors : MonitorMode.EveryMonitor,
            Colours = IsKnown(Colours) ? Colours : ColourMode.FollowWindows,
            GroupByApplication = GroupByApplication,
            ShowWindowPreview = ShowWindowPreview,
            AlwaysOnTop = AlwaysOnTop ?? true,
            TabShortcuts = Shortcuts.TabShortcuts.IsKnown(TabShortcuts) ? TabShortcuts : TabShortcutKeys.Off,
            Language = Languages.Find(Language)?.Code ?? Languages.Automatic,
            Groups = NormalizedGroups(Groups),
            ApplicationPriority = NormalizedNames(ApplicationPriority, MaxPrioritizedApplications),
            ExcludedApplications = NormalizedExclusions(ExcludedApplications),
            CheckForUpdates = CheckForUpdates ?? true,
            LastUpdateCheckUtc = NormalizedStamp(LastUpdateCheckUtc),
            LastNoticedRelease = NormalizedTag(LastNoticedRelease),
        };
    }

    /// <summary>
    /// Brings this instance's own values into range, rather than returning a copy.
    /// </summary>
    /// <remarks>
    /// The settings object is shared: the bar reads it, the settings dialog edits it, and the
    /// store writes it. Normalizing only on the way out would leave the bar drawing a name or a
    /// grouping that the next start would not read back. Every property is listed here beside
    /// <see cref="Normalized"/>, so the two cannot fall out of step.
    /// </remarks>
    public void Normalize()
    {
        AppSettings tidy = Normalized();

        Schema = tidy.Schema;
        BarHeight = tidy.BarHeight;
        BarEdge = tidy.BarEdge;
        Monitors = tidy.Monitors;
        Colours = tidy.Colours;
        GroupByApplication = tidy.GroupByApplication;
        ShowWindowPreview = tidy.ShowWindowPreview;
        AlwaysOnTop = tidy.AlwaysOnTop;
        TabShortcuts = tidy.TabShortcuts;
        Language = tidy.Language;
        Groups = tidy.Groups;
        ApplicationPriority = tidy.ApplicationPriority;
        ExcludedApplications = tidy.ExcludedApplications;
        CheckForUpdates = tidy.CheckForUpdates;
        LastUpdateCheckUtc = tidy.LastUpdateCheckUtc;
        LastNoticedRelease = tidy.LastNoticedRelease;
    }

    /// <summary>
    /// The time of the last update check, or empty when the file does not hold one this code can
    /// read. A time it cannot read means the next check runs, which is the harmless direction.
    /// </summary>
    private static string NormalizedStamp(string text)
    {
        DateTime parsed = UpdateCheckSchedule.ParseStamp(text);
        return parsed == DateTime.MinValue ? string.Empty : UpdateCheckSchedule.Stamp(parsed);
    }

    /// <summary>
    /// The last announced release, or empty when the file does not hold a version number. This is
    /// also what stops a hand-edited file from putting arbitrary text into a notification.
    /// </summary>
    private static string NormalizedTag(string text)
    {
        return ReleaseVersion.Parse(text) == null ? string.Empty : text.Trim();
    }

    private static bool IsKnown(BarHeightMode mode)
    {
        return mode == BarHeightMode.Standard || mode == BarHeightMode.Compact;
    }

    private static bool IsKnown(BarEdgeMode mode)
    {
        return mode == BarEdgeMode.FollowTaskbar
               || mode == BarEdgeMode.Bottom
               || mode == BarEdgeMode.Top;
    }

    private static bool IsKnown(MonitorMode mode)
    {
        return mode == MonitorMode.EveryMonitor || mode == MonitorMode.PrimaryOnly;
    }

    private static bool IsKnown(ColourMode mode)
    {
        return mode == ColourMode.FollowWindows
               || mode == ColourMode.Light
               || mode == ColourMode.Dark;
    }

    /// <summary>
    /// The groups with every value brought into range: every one named, no two sharing a name,
    /// and no executable in more than one of them.
    /// </summary>
    /// <remarks>
    /// <paramref name="groups"/> can be null even though the property has an initializer.
    /// <c>DataContractJsonSerializer</c> does not run the constructor, so a settings file
    /// written before this setting existed leaves the property unset rather than empty. Every
    /// path into the application goes through here, so nothing downstream has to test for it.
    ///
    /// A group's name identifies it, so two groups may not share one: <c>GroupIdFor</c> would
    /// answer the same name for two sets of applications and draw them as one group.
    /// </remarks>
    private static List<AppGroup> NormalizedGroups(List<AppGroup> groups)
    {
        var result = new List<AppGroup>();
        if (groups == null) return result;

        var takenNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var takenExecutables = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (AppGroup group in groups)
        {
            if (group == null) continue;
            if (result.Count >= MaxGroups) break;

            var executables = new List<string>();
            foreach (string executable in group.Executables ?? new List<string>())
            {
                if (executables.Count >= MaxExecutablesPerGroup) break;

                // The same normalization the bar applies to what it reads from a window, so the
                // two are comparable however the name was typed into the settings file.
                string key = TabGrouping.KeyFor(executable);
                if (key.Length == 0) continue;

                // First group named wins. Without this one executable could sit in two groups,
                // and which one it landed in would depend on the order they happened to be read.
                if (!takenExecutables.Add(key)) continue;

                executables.Add(key);
            }

            // A group with nothing in it is kept. It shows nothing on the bar, but it is what
            // the user is looking at just after creating one, and a group that disappeared
            // between being made and being filled would be hard to make sense of.
            string name = UniqueName(group.Name, executables, takenNames);
            takenNames.Add(name);

            result.Add(new AppGroup
            {
                Name = name,
                Accent = group.Accent >= 0 && group.Accent < AccentCount ? group.Accent : -1,
                Executables = executables,
            });
        }

        return result;
    }

    /// <summary>
    /// The excluded applications with every value brought into range: each one a bare file name
    /// in lower case, none of them empty, and no name listed twice.
    /// </summary>
    /// <remarks>
    /// Sorted, because the list has no meaningful order of its own: the dialog shows it
    /// alongside the applications that are running and sorts the two together, and a settings
    /// file somebody opens to edit reads more easily in order than in the order things happened
    /// to be ticked.
    /// </remarks>
    private static List<string> NormalizedExclusions(List<string> excluded)
    {
        List<string> result = NormalizedNames(excluded, MaxExcludedApplications);
        result.Sort(StringComparer.Ordinal);   // every entry is already lower case
        return result;
    }

    /// <summary>
    /// A list of executable names with every value brought into range: each one a bare file name
    /// in lower case, none of them empty, no name listed twice, and no more than
    /// <paramref name="cap"/> of them. The order they were given in is kept.
    /// </summary>
    /// <remarks>
    /// Kept in order because <see cref="ApplicationPriority"/> is an order: sorting it would
    /// throw the setting away. <see cref="NormalizedExclusions"/> sorts what comes back, because
    /// that list has no order of its own.
    ///
    /// <paramref name="names"/> can be null, for the reason given on <see cref="NormalizedGroups"/>:
    /// a settings file written before a setting existed leaves its property unset rather than
    /// empty.
    /// </remarks>
    private static List<string> NormalizedNames(List<string> names, int cap)
    {
        var result = new List<string>();
        if (names == null) return result;

        var taken = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (string name in names)
        {
            if (result.Count >= cap) break;

            // The same normalization the bar applies to what it reads from a window, so a full
            // path typed into the settings file still matches the window it names.
            string key = TabGrouping.KeyFor(name);
            if (key.Length == 0) continue;
            if (!taken.Add(key)) continue;

            result.Add(key);
        }

        return result;
    }

    /// <summary>
    /// A name for a group that no other group has: the one it was given, or the first
    /// executable without its extension, with a number added if that is taken too.
    /// </summary>
    private static string UniqueName(string name, List<string> executables, HashSet<string> taken)
    {
        string candidate = (name ?? string.Empty).Trim();
        if (candidate.Length == 0 && executables.Count > 0)
        {
            string first = executables[0];
            int dot = first.LastIndexOf('.');
            candidate = dot > 0 ? first.Substring(0, dot) : first;
        }

        if (candidate.Length == 0) candidate = "Group";

        if (!taken.Contains(candidate)) return candidate;

        for (int n = 2; ; n++)
        {
            string numbered = candidate + " (" + n + ")";
            if (!taken.Contains(numbered)) return numbered;
        }
    }
}
