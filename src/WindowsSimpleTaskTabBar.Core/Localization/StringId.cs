namespace WindowsSimpleTaskTabBar.Core.Localization;

/// <summary>
/// Every piece of text the user reads, named rather than written where it is drawn.
/// </summary>
/// <remarks>
/// An enumeration rather than string keys, so a name that does not exist fails the build instead
/// of appearing on the bar as a key. <c>UiStrings</c> holds one table per language, and a unit
/// test checks that every table answers every name here.
///
/// The window titles of other applications are not in this list. They come from the application
/// that owns the window and are shown as they are.
/// </remarks>
public enum StringId
{
    // The menu shown by the tray icon and by the bar itself.
    MenuSettings,
    MenuRefresh,
    MenuExit,

    // Putting the application in the Start menu from the tray menu, for a copy that was not
    // installed. One entry does both jobs, as the update entry does: it adds the shortcut while
    // there is none and removes it once there is.
    MenuAddToStartMenu,
    MenuRemoveFromStartMenu,
    StartMenuFailed,

    // Looking for a newer release. One menu entry does both jobs: it asks when nothing is known
    // yet, and opens the release page once a newer version has been found.
    MenuCheckForUpdates,
    MenuUpdateAvailable,
    UpdateCheckFailed,
    UpdateAvailableAsk,
    UpdateUpToDate,
    UpdateNotice,

    // The menu shown on a single tab.
    TabMenuClose,
    TabMenuCloseOthers,
    TabMenuCloseLeft,
    TabMenuCloseRight,
    TabMenuMinimize,
    TabMenuExclude,

    /// <summary>Drawn on the bar while no window is open.</summary>
    BarNoWindows,

    // The settings dialog.
    SettingsTitle,
    SettingsChangesApply,
    SettingsClose,

    HeightGroup,
    HeightStandard,
    HeightCompact,

    EdgeGroup,
    EdgeFollowTaskbar,
    EdgeBottom,
    EdgeTop,
    EdgeNote,
    EdgeAlwaysOnTop,

    MonitorGroup,
    MonitorEvery,
    MonitorPrimaryOnly,
    MonitorNote,

    ColourGroup,
    ColourFollowWindows,
    ColourLight,
    ColourDark,
    ColourNote,

    LanguageGroup,
    LanguageAutomatic,

    GroupsGroup,
    GroupsEnable,
    GroupsNote,
    GroupsCaption,
    GroupsApplicationsCaption,
    GroupsNew,
    GroupsRemove,
    GroupsName,
    GroupsColour,
    GroupsDefaultName,

    ExclusionsGroup,
    ExclusionsNote,
    ExclusionsCaption,
    ExclusionsAddCaption,
    ExclusionsAdd,

    PriorityGroup,
    PriorityNote,
    PriorityCaption,
    PriorityUp,
    PriorityDown,
    PriorityRemove,
    PriorityAddCaption,
    PriorityAdd,

    PreviewGroup,
    PreviewEnable,
    PreviewNote,

    ShortcutsGroup,
    ShortcutsOff,
    ShortcutsTaken,

    UpdatesGroup,
    UpdatesEnable,
    UpdatesNote,

    // The colours a tab group can be marked with, as named in the settings dialog.
    AccentAutomatic,
    AccentBlue,
    AccentRed,
    AccentYellow,
    AccentGreen,
    AccentPink,
    AccentPurple,
    AccentTeal,
    AccentGrey,
}
