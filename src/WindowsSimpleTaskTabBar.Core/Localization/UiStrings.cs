namespace WindowsSimpleTaskTabBar.Core.Localization;

/// <summary>
/// What every piece of interface text says, in each language.
/// </summary>
/// <remarks>
/// A plain table rather than the .NET resource system. Satellite assemblies add a folder and a
/// DLL for every language, and the application is distributed as a single executable, so the
/// tables are compiled in with the rest of the source. Standing in Core also means they can be
/// tested on any operating system.
///
/// English is the source language. A key missing from a translation falls back to the English
/// text rather than showing the user nothing; a unit test checks that no key is missing, so the
/// fallback is a safety net rather than a way of leaving one out.
/// </remarks>
public static class UiStrings
{
    private static readonly Dictionary<StringId, string> EnglishText = new()
    {
        { StringId.MenuSettings, "Settings..." },
        { StringId.MenuRefresh, "Refresh" },
        { StringId.MenuExit, "Exit" },

        { StringId.MenuAddToStartMenu, "Add to Start menu" },
        { StringId.MenuRemoveFromStartMenu, "Remove from Start menu" },
        { StringId.StartMenuFailed, "Could not change the Start menu entry." },

        { StringId.MenuCheckForUpdates, "Check for updates..." },
        { StringId.MenuUpdateAvailable, "Update available: {0}..." },
        { StringId.UpdateCheckFailed, "Could not reach GitHub to check for a new version." },
        { StringId.UpdateAvailableAsk, "{0} is available. Open the release page?" },
        { StringId.UpdateUpToDate, "This is the newest version ({0})." },
        { StringId.UpdateNotice, "{0} is available. Click here to open the release page." },

        { StringId.TabMenuClose, "Close" },
        { StringId.TabMenuCloseOthers, "Close other tabs" },
        { StringId.TabMenuCloseLeft, "Close tabs to the left" },
        { StringId.TabMenuCloseRight, "Close tabs to the right" },
        { StringId.TabMenuMinimize, "Minimize" },
        { StringId.TabMenuExclude, "Exclude this application" },

        { StringId.BarNoWindows, "No windows to show" },

        { StringId.SettingsTitle, "{0} settings" },
        { StringId.SettingsChangesApply, "Changes apply straight away." },
        { StringId.SettingsClose, "Close" },

        { StringId.HeightGroup, "Bar height" },
        { StringId.HeightStandard, "Standard ({0} px)" },
        { StringId.HeightCompact, "Compact ({0} px) - gives the height back to your windows" },

        { StringId.EdgeGroup, "Bar position" },
        { StringId.EdgeFollowTaskbar, "Follow the taskbar" },
        { StringId.EdgeBottom, "Bottom of the screen" },
        { StringId.EdgeTop, "Top of the screen" },
        { StringId.EdgeAlwaysOnTop, "Always on top" },
        {
            StringId.EdgeNote,
            "Following the taskbar puts the bar at the top of the screen when the taskbar is there."
            + " A taskbar down the left or the right side leaves the bar at the bottom."
        },

        { StringId.MonitorGroup, "Displays" },
        { StringId.MonitorEvery, "Show a bar on all displays" },
        { StringId.MonitorPrimaryOnly, "Main display only" },
        {
            StringId.MonitorNote,
            "A bar on all displays lists the windows of the display it is on, so each window has a"
            + " bar beside it. The main display alone leaves one bar, listing every window"
            + " wherever it is."
        },

        { StringId.ColourGroup, "Colours" },
        { StringId.ColourFollowWindows, "Follow Windows" },
        { StringId.ColourLight, "Light" },
        { StringId.ColourDark, "Dark" },
        {
            StringId.ColourNote,
            "Light and Dark stay as you set them when Windows changes its own setting."
        },

        { StringId.LanguageGroup, "Language" },
        { StringId.LanguageAutomatic, "Automatic (follow Windows)" },

        { StringId.GroupsGroup, "Tab groups" },
        { StringId.GroupsEnable, "Group tabs by application" },
        {
            StringId.GroupsNote,
            "Windows of one application sit together and share a colour."
            + " Dragging a tab past another group moves its whole group."
        },
        { StringId.GroupsCaption, "Groups:" },
        { StringId.GroupsApplicationsCaption, "Applications in the selected group:" },
        { StringId.GroupsNew, "New group" },
        { StringId.GroupsRemove, "Remove" },
        { StringId.GroupsName, "Name:" },
        { StringId.GroupsColour, "Colour:" },
        { StringId.GroupsDefaultName, "Group {0}" },

        { StringId.ExclusionsGroup, "Excluded applications" },
        {
            StringId.ExclusionsNote,
            "A ticked application keeps its windows off the bar. Nothing is closed: the windows"
            + " stay open and only their tabs go. Right-clicking a tab does the same for its"
            + " application."
        },
        { StringId.ExclusionsCaption, "Applications:" },
        { StringId.ExclusionsAddCaption, "Add by name:" },
        { StringId.ExclusionsAdd, "Add" },

        { StringId.PriorityGroup, "Tab order" },
        {
            StringId.PriorityNote,
            "The application at the top of the list gets its tabs nearest the left end. An"
            + " application the list does not name gets its tabs at the right end. Changing the list"
            + " reorders the row at once, and a tab can still be dragged anywhere afterwards."
        },
        { StringId.PriorityCaption, "Order:" },
        { StringId.PriorityUp, "Up" },
        { StringId.PriorityDown, "Down" },
        { StringId.PriorityRemove, "Remove" },
        { StringId.PriorityAddCaption, "Add an application:" },
        { StringId.PriorityAdd, "Add" },

        { StringId.PreviewGroup, "Window preview" },
        { StringId.PreviewEnable, "Show the window when the pointer rests on a tab" },
        {
            StringId.PreviewNote,
            "Useful when several windows of one application look alike. A minimized window has"
            + " no picture to show and keeps its title instead."
        },

        { StringId.ShortcutsGroup, "Keyboard shortcuts for tabs" },
        { StringId.ShortcutsOff, "Off" },
        { StringId.ShortcutsTaken, "These shortcuts are already used by another application: {0}" },
        { StringId.UpdatesGroup, "Updates" },
        { StringId.UpdatesEnable, "Look for a new version when the bar starts" },
        {
            StringId.UpdatesNote,
            "At most once a day, the version number of the newest release is read from"
            + " github.com. Nothing about you is sent, and nothing is downloaded or installed: if"
            + " there is a newer one, the notification area says so and the menu opens its page"
            + " for you."
        },

        { StringId.AccentAutomatic, "Automatic" },
        { StringId.AccentBlue, "Blue" },
        { StringId.AccentRed, "Red" },
        { StringId.AccentYellow, "Yellow" },
        { StringId.AccentGreen, "Green" },
        { StringId.AccentPink, "Pink" },
        { StringId.AccentPurple, "Purple" },
        { StringId.AccentTeal, "Teal" },
        { StringId.AccentGrey, "Grey" },
    };

    private static readonly Dictionary<StringId, string> JapaneseText = new()
    {
        { StringId.MenuSettings, "設定..." },
        { StringId.MenuRefresh, "更新" },
        { StringId.MenuExit, "終了" },

        { StringId.MenuAddToStartMenu, "スタート メニューに追加" },
        { StringId.MenuRemoveFromStartMenu, "スタート メニューから削除" },
        { StringId.StartMenuFailed, "スタート メニューの項目を変更できませんでした。" },

        { StringId.MenuCheckForUpdates, "更新を確認..." },
        { StringId.MenuUpdateAvailable, "新しい版があります: {0}..." },
        { StringId.UpdateCheckFailed, "GitHub に接続できず、新しい版を確認できませんでした。" },
        { StringId.UpdateAvailableAsk, "{0} が公開されています。リリースページを開きますか。" },
        { StringId.UpdateUpToDate, "お使いの版が最新です ({0})。" },
        { StringId.UpdateNotice, "{0} が公開されています。ここをクリックするとリリースページを開きます。" },

        { StringId.TabMenuClose, "閉じる" },
        { StringId.TabMenuCloseOthers, "他のタブを閉じる" },
        { StringId.TabMenuCloseLeft, "左側のタブを閉じる" },
        { StringId.TabMenuCloseRight, "右側のタブを閉じる" },
        { StringId.TabMenuMinimize, "最小化" },
        { StringId.TabMenuExclude, "このアプリを除外" },

        { StringId.BarNoWindows, "表示するウィンドウがありません" },

        { StringId.SettingsTitle, "{0} の設定" },
        { StringId.SettingsChangesApply, "変更はすぐに反映されます。" },
        { StringId.SettingsClose, "閉じる" },

        { StringId.HeightGroup, "バーの高さ" },
        { StringId.HeightStandard, "標準 ({0} px)" },
        { StringId.HeightCompact, "コンパクト ({0} px) - その分だけウィンドウを広く使えます" },

        { StringId.EdgeGroup, "バーの位置" },
        { StringId.EdgeFollowTaskbar, "タスクバーに合わせる" },
        { StringId.EdgeBottom, "画面の下" },
        { StringId.EdgeTop, "画面の上" },
        { StringId.EdgeAlwaysOnTop, "常に手前に表示" },
        {
            StringId.EdgeNote,
            "タスクバーに合わせると、タスクバーが画面の上にあるときはバーも上に表示されます。"
            + "タスクバーが左右にあるときは、バーは画面の下に表示されます。"
        },

        { StringId.MonitorGroup, "ディスプレイ" },
        { StringId.MonitorEvery, "すべてのディスプレイに表示する" },
        { StringId.MonitorPrimaryOnly, "メイン ディスプレイのみ" },
        {
            StringId.MonitorNote,
            "すべてのディスプレイに表示すると、それぞれのバーにはそのディスプレイ上のウィンドウだけが並びます。"
            + "メイン ディスプレイのみのときは、1つのバーにすべてのウィンドウが並びます。"
        },

        { StringId.ColourGroup, "配色" },
        { StringId.ColourFollowWindows, "Windows に合わせる" },
        { StringId.ColourLight, "ライト" },
        { StringId.ColourDark, "ダーク" },
        {
            StringId.ColourNote,
            "ライトとダークは、Windows 側の設定が変わってもそのままです。"
        },

        { StringId.LanguageGroup, "言語" },
        { StringId.LanguageAutomatic, "自動 (Windows に合わせる)" },

        { StringId.GroupsGroup, "タブのグループ" },
        { StringId.GroupsEnable, "アプリごとにタブをまとめる" },
        {
            StringId.GroupsNote,
            "同じアプリのウィンドウが隣り合って並び、同じ色が付きます。"
            + "タブを別のグループの外までドラッグすると、そのグループ全体が移動します。"
        },
        { StringId.GroupsCaption, "グループ:" },
        { StringId.GroupsApplicationsCaption, "選択したグループのアプリ:" },
        { StringId.GroupsNew, "新しいグループ" },
        { StringId.GroupsRemove, "削除" },
        { StringId.GroupsName, "名前:" },
        { StringId.GroupsColour, "色:" },
        { StringId.GroupsDefaultName, "グループ {0}" },

        { StringId.ExclusionsGroup, "除外するアプリ" },
        { StringId.ExclusionsNote, "チェックを付けたアプリのウィンドウはバーに出ません。ウィンドウは閉じられず、タブだけがなくなります。タブを右クリックしても同じことができます。" },
        { StringId.ExclusionsCaption, "アプリ:" },
        { StringId.ExclusionsAddCaption, "名前を入力して追加:" },
        { StringId.ExclusionsAdd, "追加" },

        { StringId.PriorityGroup, "タブの並び順" },
        { StringId.PriorityNote, "一覧の上にあるアプリほど、タブがバーの左側に並びます。一覧にないアプリのタブは右端に付きます。一覧を変えるとすぐに並べ替わり、そのあともタブをドラッグして動かせます。" },
        { StringId.PriorityCaption, "並び順:" },
        { StringId.PriorityUp, "上へ" },
        { StringId.PriorityDown, "下へ" },
        { StringId.PriorityRemove, "削除" },
        { StringId.PriorityAddCaption, "アプリを追加:" },
        { StringId.PriorityAdd, "追加" },

        { StringId.PreviewGroup, "ウィンドウのプレビュー" },
        { StringId.PreviewEnable, "タブにポインターを重ねたときにウィンドウを表示する" },
        {
            StringId.PreviewNote,
            "同じアプリのウィンドウが複数あるときに役立ちます。"
            + "最小化したウィンドウには表示できる画面がないため、題名だけを表示します。"
        },

        { StringId.ShortcutsGroup, "タブのキーボード ショートカット" },
        { StringId.ShortcutsOff, "オフ" },
        { StringId.ShortcutsTaken, "次のショートカットはほかのアプリが使っているため、使えません: {0}" },
        { StringId.UpdatesGroup, "更新の確認" },
        { StringId.UpdatesEnable, "起動時に新しい版があるか確認する" },
        {
            StringId.UpdatesNote,
            "1日1回まで、github.com から最新の版番号だけを読み取ります。利用者の情報は送信せず、ダウンロードや導入も行いません。"
            + "新しい版があれば通知領域でお知らせし、メニューからリリースページを開けます。"
        },

        { StringId.AccentAutomatic, "自動" },
        { StringId.AccentBlue, "青" },
        { StringId.AccentRed, "赤" },
        { StringId.AccentYellow, "黄" },
        { StringId.AccentGreen, "緑" },
        { StringId.AccentPink, "ピンク" },
        { StringId.AccentPurple, "紫" },
        { StringId.AccentTeal, "青緑" },
        { StringId.AccentGrey, "グレー" },
    };

    /// <summary>Simplified Chinese, a translation of the English table above.</summary>
    private static readonly Dictionary<StringId, string> SimplifiedChineseText = new()
    {
        { StringId.MenuSettings, "设置..." },
        { StringId.MenuRefresh, "刷新" },
        { StringId.MenuExit, "退出" },

        { StringId.MenuAddToStartMenu, "添加到开始菜单" },
        { StringId.MenuRemoveFromStartMenu, "从开始菜单中移除" },
        { StringId.StartMenuFailed, "无法更改开始菜单项。" },

        { StringId.MenuCheckForUpdates, "检查更新..." },
        { StringId.MenuUpdateAvailable, "有新版本：{0}..." },
        { StringId.UpdateCheckFailed, "无法连接 GitHub，未能检查新版本。" },
        { StringId.UpdateAvailableAsk, "{0} 已发布。要打开发布页面吗？" },
        { StringId.UpdateUpToDate, "这已是最新版本（{0}）。" },
        { StringId.UpdateNotice, "{0} 已发布。点击此处打开发布页面。" },

        { StringId.TabMenuClose, "关闭" },
        { StringId.TabMenuCloseOthers, "关闭其他标签页" },
        { StringId.TabMenuCloseLeft, "关闭左侧标签页" },
        { StringId.TabMenuCloseRight, "关闭右侧标签页" },
        { StringId.TabMenuMinimize, "最小化" },
        { StringId.TabMenuExclude, "排除此应用" },

        { StringId.BarNoWindows, "没有可显示的窗口" },

        { StringId.SettingsTitle, "{0} 设置" },
        { StringId.SettingsChangesApply, "更改会立即生效。" },
        { StringId.SettingsClose, "关闭" },

        { StringId.HeightGroup, "标签栏高度" },
        { StringId.HeightStandard, "标准 ({0} px)" },
        { StringId.HeightCompact, "紧凑 ({0} px) - 把这部分高度还给窗口" },

        { StringId.EdgeGroup, "标签栏位置" },
        { StringId.EdgeFollowTaskbar, "跟随任务栏" },
        { StringId.EdgeBottom, "屏幕底部" },
        { StringId.EdgeTop, "屏幕顶部" },
        { StringId.EdgeAlwaysOnTop, "置于顶层" },
        {
            StringId.EdgeNote,
            "跟随任务栏时，任务栏移到屏幕顶部，标签栏也会移到顶部。"
            + "任务栏位于左侧或右侧时，标签栏保持在屏幕底部。"
        },

        { StringId.MonitorGroup, "显示器" },
        { StringId.MonitorEvery, "在所有显示器上显示标签栏" },
        { StringId.MonitorPrimaryOnly, "仅主显示器" },
        {
            StringId.MonitorNote,
            "在所有显示器上显示时，每个标签栏只列出该显示器上的窗口。"
            + "仅主显示器时，唯一的标签栏会列出所有窗口。"
        },

        { StringId.ColourGroup, "颜色" },
        { StringId.ColourFollowWindows, "跟随 Windows" },
        { StringId.ColourLight, "浅色" },
        { StringId.ColourDark, "深色" },
        { StringId.ColourNote, "选择浅色或深色后，Windows 改变自身设置时也保持不变。" },

        { StringId.LanguageGroup, "语言" },
        { StringId.LanguageAutomatic, "自动 (跟随 Windows)" },

        { StringId.GroupsGroup, "标签页分组" },
        { StringId.GroupsEnable, "按应用分组标签页" },
        { StringId.GroupsNote, "同一个应用的窗口相邻排列，并标上同一种颜色。把标签页拖到另一个分组之外时，整个分组一起移动。" },
        { StringId.GroupsCaption, "分组:" },
        { StringId.GroupsApplicationsCaption, "所选分组中的应用:" },
        { StringId.GroupsNew, "新建分组" },
        { StringId.GroupsRemove, "删除" },
        { StringId.GroupsName, "名称:" },
        { StringId.GroupsColour, "颜色:" },
        { StringId.GroupsDefaultName, "分组 {0}" },

        { StringId.ExclusionsGroup, "排除的应用" },
        { StringId.ExclusionsNote, "勾选的应用不会在栏上显示窗口。窗口不会被关闭，只是不再显示标签页。在标签页上单击右键也能排除对应的应用。" },
        { StringId.ExclusionsCaption, "应用:" },
        { StringId.ExclusionsAddCaption, "按名称添加:" },
        { StringId.ExclusionsAdd, "添加" },

        { StringId.PriorityGroup, "标签页顺序" },
        { StringId.PriorityNote, "列表中越靠上的应用，其标签页越靠近左端。列表未列出的应用，其标签页排在右端。修改列表会立即重新排列，之后仍可拖动标签页。" },
        { StringId.PriorityCaption, "顺序:" },
        { StringId.PriorityUp, "上移" },
        { StringId.PriorityDown, "下移" },
        { StringId.PriorityRemove, "删除" },
        { StringId.PriorityAddCaption, "添加应用:" },
        { StringId.PriorityAdd, "添加" },

        { StringId.PreviewGroup, "窗口预览" },
        { StringId.PreviewEnable, "指针停在标签页上时显示窗口" },
        { StringId.PreviewNote, "同一个应用有多个外观相似的窗口时很有用。最小化的窗口没有可显示的画面，改为显示标题。" },

        { StringId.ShortcutsGroup, "标签页键盘快捷方式" },
        { StringId.ShortcutsOff, "关" },
        { StringId.ShortcutsTaken, "以下快捷方式已被其他应用使用：{0}" },
        { StringId.UpdatesGroup, "更新" },
        { StringId.UpdatesEnable, "启动时检查是否有新版本" },
        {
            StringId.UpdatesNote,
            "每天最多一次，从 github.com 读取最新的版本号。不会发送您的任何信息，也不会下载或安装任何内容：如果有更新，通知区域会提示，菜单可为您打开对应页面。"
        },

        { StringId.AccentAutomatic, "自动" },
        { StringId.AccentBlue, "蓝色" },
        { StringId.AccentRed, "红色" },
        { StringId.AccentYellow, "黄色" },
        { StringId.AccentGreen, "绿色" },
        { StringId.AccentPink, "粉色" },
        { StringId.AccentPurple, "紫色" },
        { StringId.AccentTeal, "青色" },
        { StringId.AccentGrey, "灰色" },
    };

    /// <summary>Traditional Chinese, a translation of the English table above.</summary>
    private static readonly Dictionary<StringId, string> TraditionalChineseText = new()
    {
        { StringId.MenuSettings, "設定..." },
        { StringId.MenuRefresh, "重新整理" },
        { StringId.MenuExit, "結束" },

        { StringId.MenuAddToStartMenu, "新增至開始功能表" },
        { StringId.MenuRemoveFromStartMenu, "從開始功能表移除" },
        { StringId.StartMenuFailed, "無法變更開始功能表項目。" },

        { StringId.MenuCheckForUpdates, "檢查更新..." },
        { StringId.MenuUpdateAvailable, "有新版本：{0}..." },
        { StringId.UpdateCheckFailed, "無法連線 GitHub，未能檢查新版本。" },
        { StringId.UpdateAvailableAsk, "{0} 已發布。要開啟發布頁面嗎？" },
        { StringId.UpdateUpToDate, "這已是最新版本（{0}）。" },
        { StringId.UpdateNotice, "{0} 已發布。點選這裡開啟發布頁面。" },

        { StringId.TabMenuClose, "關閉" },
        { StringId.TabMenuCloseOthers, "關閉其他索引標籤" },
        { StringId.TabMenuCloseLeft, "關閉左側索引標籤" },
        { StringId.TabMenuCloseRight, "關閉右側索引標籤" },
        { StringId.TabMenuMinimize, "最小化" },
        { StringId.TabMenuExclude, "排除此應用程式" },

        { StringId.BarNoWindows, "沒有可顯示的視窗" },

        { StringId.SettingsTitle, "{0} 設定" },
        { StringId.SettingsChangesApply, "變更會立即生效。" },
        { StringId.SettingsClose, "關閉" },

        { StringId.HeightGroup, "索引標籤列高度" },
        { StringId.HeightStandard, "標準 ({0} px)" },
        { StringId.HeightCompact, "精簡 ({0} px) - 把這部分高度還給視窗" },

        { StringId.EdgeGroup, "索引標籤列位置" },
        { StringId.EdgeFollowTaskbar, "跟隨工作列" },
        { StringId.EdgeBottom, "螢幕下方" },
        { StringId.EdgeTop, "螢幕上方" },
        { StringId.EdgeAlwaysOnTop, "最上層顯示" },
        {
            StringId.EdgeNote,
            "跟隨工作列時，工作列移到螢幕上方，索引標籤列也會移到上方。"
            + "工作列位於左側或右側時，索引標籤列維持在螢幕下方。"
        },

        { StringId.MonitorGroup, "顯示器" },
        { StringId.MonitorEvery, "在所有顯示器上顯示索引標籤列" },
        { StringId.MonitorPrimaryOnly, "僅主顯示器" },
        {
            StringId.MonitorNote,
            "在所有顯示器上顯示時，每個索引標籤列只列出該顯示器上的視窗。"
            + "僅主顯示器時，唯一的索引標籤列會列出所有視窗。"
        },

        { StringId.ColourGroup, "色彩" },
        { StringId.ColourFollowWindows, "跟隨 Windows" },
        { StringId.ColourLight, "淺色" },
        { StringId.ColourDark, "深色" },
        { StringId.ColourNote, "選擇淺色或深色後，Windows 變更本身設定時也維持不變。" },

        { StringId.LanguageGroup, "語言" },
        { StringId.LanguageAutomatic, "自動 (跟隨 Windows)" },

        { StringId.GroupsGroup, "索引標籤群組" },
        { StringId.GroupsEnable, "依應用程式將索引標籤分組" },
        { StringId.GroupsNote, "同一個應用程式的視窗會相鄰排列，並標上同一種色彩。把索引標籤拖到另一個群組之外時，整個群組會一起移動。" },
        { StringId.GroupsCaption, "群組:" },
        { StringId.GroupsApplicationsCaption, "所選群組中的應用程式:" },
        { StringId.GroupsNew, "新增群組" },
        { StringId.GroupsRemove, "移除" },
        { StringId.GroupsName, "名稱:" },
        { StringId.GroupsColour, "色彩:" },
        { StringId.GroupsDefaultName, "群組 {0}" },

        { StringId.ExclusionsGroup, "排除的應用程式" },
        { StringId.ExclusionsNote, "勾選的應用程式不會在列上顯示視窗。視窗不會被關閉，只是不再顯示索引標籤。在索引標籤上按一下右鍵也能排除對應的應用程式。" },
        { StringId.ExclusionsCaption, "應用程式:" },
        { StringId.ExclusionsAddCaption, "依名稱新增:" },
        { StringId.ExclusionsAdd, "新增" },

        { StringId.PriorityGroup, "索引標籤順序" },
        { StringId.PriorityNote, "列表中越靠上的應用程式，其索引標籤越靠近左端。列表未列出的應用程式，其索引標籤排在右端。修改列表會立即重新排列，之後仍可拖曳索引標籤。" },
        { StringId.PriorityCaption, "順序:" },
        { StringId.PriorityUp, "上移" },
        { StringId.PriorityDown, "下移" },
        { StringId.PriorityRemove, "移除" },
        { StringId.PriorityAddCaption, "新增應用程式:" },
        { StringId.PriorityAdd, "新增" },

        { StringId.PreviewGroup, "視窗預覽" },
        { StringId.PreviewEnable, "指標停在索引標籤上時顯示視窗" },
        { StringId.PreviewNote, "同一個應用程式有多個外觀相似的視窗時很有用。最小化的視窗沒有可顯示的畫面，改為顯示標題。" },

        { StringId.ShortcutsGroup, "索引標籤鍵盤快速鍵" },
        { StringId.ShortcutsOff, "關閉" },
        { StringId.ShortcutsTaken, "下列快速鍵已由其他應用程式使用：{0}" },
        { StringId.UpdatesGroup, "更新" },
        { StringId.UpdatesEnable, "啟動時檢查是否有新版本" },
        {
            StringId.UpdatesNote,
            "每天最多一次，從 github.com 讀取最新的版本號。不會傳送您的任何資訊，也不會下載或安裝任何內容：如果有更新，通知區域會提示，選單可為您開啟對應頁面。"
        },

        { StringId.AccentAutomatic, "自動" },
        { StringId.AccentBlue, "藍色" },
        { StringId.AccentRed, "紅色" },
        { StringId.AccentYellow, "黃色" },
        { StringId.AccentGreen, "綠色" },
        { StringId.AccentPink, "粉紅色" },
        { StringId.AccentPurple, "紫色" },
        { StringId.AccentTeal, "藍綠色" },
        { StringId.AccentGrey, "灰色" },
    };

    /// <summary>Russian, a translation of the English table above.</summary>
    private static readonly Dictionary<StringId, string> RussianText = new()
    {
        { StringId.MenuSettings, "Параметры..." },
        { StringId.MenuRefresh, "Обновить" },
        { StringId.MenuExit, "Выход" },

        { StringId.MenuAddToStartMenu, "Добавить в меню «Пуск»" },
        { StringId.MenuRemoveFromStartMenu, "Удалить из меню «Пуск»" },
        { StringId.StartMenuFailed, "Не удалось изменить ярлык в меню «Пуск»." },

        { StringId.MenuCheckForUpdates, "Проверить наличие обновлений..." },
        { StringId.MenuUpdateAvailable, "Доступно обновление: {0}..." },
        { StringId.UpdateCheckFailed, "Не удалось связаться с GitHub и проверить новую версию." },
        { StringId.UpdateAvailableAsk, "Доступна версия {0}. Открыть страницу выпуска?" },
        { StringId.UpdateUpToDate, "Это самая новая версия ({0})." },
        {
            StringId.UpdateNotice,
            "Доступна версия {0}. Нажмите здесь, чтобы открыть страницу выпуска."
        },

        { StringId.TabMenuClose, "Закрыть" },
        { StringId.TabMenuCloseOthers, "Закрыть другие вкладки" },
        { StringId.TabMenuCloseLeft, "Закрыть вкладки слева" },
        { StringId.TabMenuCloseRight, "Закрыть вкладки справа" },
        { StringId.TabMenuMinimize, "Свернуть" },
        { StringId.TabMenuExclude, "Исключить это приложение" },

        { StringId.BarNoWindows, "Нет окон для показа" },

        { StringId.SettingsTitle, "Параметры {0}" },
        { StringId.SettingsChangesApply, "Изменения применяются сразу." },
        { StringId.SettingsClose, "Закрыть" },

        { StringId.HeightGroup, "Высота панели" },
        { StringId.HeightStandard, "Обычная ({0} px)" },
        { StringId.HeightCompact, "Компактная ({0} px) - возвращает высоту вашим окнам" },

        { StringId.EdgeGroup, "Положение панели" },
        { StringId.EdgeFollowTaskbar, "Как у панели задач" },
        { StringId.EdgeBottom, "Внизу экрана" },
        { StringId.EdgeTop, "Вверху экрана" },
        { StringId.EdgeAlwaysOnTop, "Поверх остальных окон" },
        {
            StringId.EdgeNote,
            "Если панель задач находится вверху экрана, панель вкладок тоже переходит вверх."
            + " Когда панель задач расположена слева или справа, панель вкладок остаётся внизу."
        },

        { StringId.MonitorGroup, "Дисплеи" },
        { StringId.MonitorEvery, "Показывать панель на всех дисплеях" },
        { StringId.MonitorPrimaryOnly, "Только основной дисплей" },
        {
            StringId.MonitorNote,
            "На каждом дисплее панель показывает только окна этого дисплея."
            + " Если выбран только основной дисплей, единственная панель показывает все окна."
        },

        { StringId.ColourGroup, "Цвета" },
        { StringId.ColourFollowWindows, "Как в Windows" },
        { StringId.ColourLight, "Светлые" },
        { StringId.ColourDark, "Тёмные" },
        {
            StringId.ColourNote,
            "Светлые и тёмные остаются такими, как вы их выбрали, даже когда Windows меняет свою"
            + " настройку."
        },

        { StringId.LanguageGroup, "Язык" },
        { StringId.LanguageAutomatic, "Автоматически (как в Windows)" },

        { StringId.GroupsGroup, "Группы вкладок" },
        { StringId.GroupsEnable, "Группировать вкладки по приложению" },
        {
            StringId.GroupsNote,
            "Окна одного приложения стоят рядом и отмечены общим цветом. Если перетащить вкладку"
            + " за соседнюю группу, переместится вся её группа."
        },
        { StringId.GroupsCaption, "Группы:" },
        { StringId.GroupsApplicationsCaption, "Приложения в выбранной группе:" },
        { StringId.GroupsNew, "Создать группу" },
        { StringId.GroupsRemove, "Удалить" },
        { StringId.GroupsName, "Имя:" },
        { StringId.GroupsColour, "Цвет:" },
        { StringId.GroupsDefaultName, "Группа {0}" },

        { StringId.ExclusionsGroup, "Исключённые приложения" },
        {
            StringId.ExclusionsNote,
            "Окна отмеченного приложения не показываются на панели. Ничего не закрывается: окна"
            + " остаются открытыми, исчезают только их вкладки. Щелчок правой кнопкой по вкладке"
            + " делает то же самое."
        },
        { StringId.ExclusionsCaption, "Приложения:" },
        { StringId.ExclusionsAddCaption, "Добавить по имени:" },
        { StringId.ExclusionsAdd, "Добавить" },

        { StringId.PriorityGroup, "Порядок вкладок" },
        {
            StringId.PriorityNote,
            "Чем выше приложение в списке, тем левее его вкладки. Приложение, которого нет в"
            + " списке, получает вкладки у правого края. Изменение списка сразу переставляет ряд, и"
            + " после этого вкладку по-прежнему можно перетащить."
        },
        { StringId.PriorityCaption, "Порядок:" },
        { StringId.PriorityUp, "Вверх" },
        { StringId.PriorityDown, "Вниз" },
        { StringId.PriorityRemove, "Удалить" },
        { StringId.PriorityAddCaption, "Добавить приложение:" },
        { StringId.PriorityAdd, "Добавить" },

        { StringId.PreviewGroup, "Предпросмотр окна" },
        { StringId.PreviewEnable, "Показывать окно, когда указатель задерживается на вкладке" },
        {
            StringId.PreviewNote,
            "Помогает, когда несколько окон одного приложения выглядят одинаково. У свёрнутого"
            + " окна нет изображения, поэтому показывается его заголовок."
        },

        { StringId.ShortcutsGroup, "Сочетания клавиш для вкладок" },
        { StringId.ShortcutsOff, "Откл." },
        { StringId.ShortcutsTaken, "Эти сочетания клавиш уже используются другим приложением: {0}" },
        { StringId.UpdatesGroup, "Обновления" },
        { StringId.UpdatesEnable, "Проверять новую версию при запуске панели" },
        {
            StringId.UpdatesNote,
            "Не чаще одного раза в день с github.com считывается только номер последней версии."
            + " Никакие ваши данные не отправляются, ничего не загружается и не устанавливается:"
            + " если версия новее, об этом сообщит область уведомлений, а меню откроет её"
            + " страницу."
        },

        { StringId.AccentAutomatic, "Автоматически" },
        { StringId.AccentBlue, "Синий" },
        { StringId.AccentRed, "Красный" },
        { StringId.AccentYellow, "Жёлтый" },
        { StringId.AccentGreen, "Зелёный" },
        { StringId.AccentPink, "Розовый" },
        { StringId.AccentPurple, "Фиолетовый" },
        { StringId.AccentTeal, "Бирюзовый" },
        { StringId.AccentGrey, "Серый" },
    };

    /// <summary>German, a translation of the English table above.</summary>
    private static readonly Dictionary<StringId, string> GermanText = new()
    {
        { StringId.MenuSettings, "Einstellungen..." },
        { StringId.MenuRefresh, "Aktualisieren" },
        { StringId.MenuExit, "Beenden" },

        { StringId.MenuAddToStartMenu, "Zum Startmenü hinzufügen" },
        { StringId.MenuRemoveFromStartMenu, "Aus Startmenü entfernen" },
        { StringId.StartMenuFailed, "Der Eintrag im Startmenü konnte nicht geändert werden." },

        { StringId.MenuCheckForUpdates, "Nach Updates suchen..." },
        { StringId.MenuUpdateAvailable, "Update verfügbar: {0}..." },
        {
            StringId.UpdateCheckFailed,
            "GitHub war nicht erreichbar, die Suche nach einer neuen Version ist"
            + " fehlgeschlagen."
        },
        { StringId.UpdateAvailableAsk, "{0} ist verfügbar. Die Release-Seite öffnen?" },
        { StringId.UpdateUpToDate, "Dies ist die neueste Version ({0})." },
        {
            StringId.UpdateNotice,
            "{0} ist verfügbar. Hier klicken, um die Release-Seite zu öffnen."
        },

        { StringId.TabMenuClose, "Schließen" },
        { StringId.TabMenuCloseOthers, "Andere Tabs schließen" },
        { StringId.TabMenuCloseLeft, "Tabs links schließen" },
        { StringId.TabMenuCloseRight, "Tabs rechts schließen" },
        { StringId.TabMenuMinimize, "Minimieren" },
        { StringId.TabMenuExclude, "Diese Anwendung ausschließen" },

        { StringId.BarNoWindows, "Keine Fenster vorhanden" },

        { StringId.SettingsTitle, "{0}-Einstellungen" },
        { StringId.SettingsChangesApply, "Änderungen gelten sofort." },
        { StringId.SettingsClose, "Schließen" },

        { StringId.HeightGroup, "Höhe der Leiste" },
        { StringId.HeightStandard, "Standard ({0} px)" },
        { StringId.HeightCompact, "Kompakt ({0} px) - gibt die Höhe an Ihre Fenster zurück" },

        { StringId.EdgeGroup, "Position der Leiste" },
        { StringId.EdgeFollowTaskbar, "Taskleiste folgen" },
        { StringId.EdgeBottom, "Unterer Bildschirmrand" },
        { StringId.EdgeTop, "Oberer Bildschirmrand" },
        { StringId.EdgeAlwaysOnTop, "Immer im Vordergrund" },
        {
            StringId.EdgeNote,
            "Liegt die Taskleiste am oberen Bildschirmrand, wandert die Leiste mit nach oben."
            + " Bei einer Taskleiste am linken oder rechten Rand bleibt die Leiste unten."
        },

        { StringId.MonitorGroup, "Bildschirme" },
        { StringId.MonitorEvery, "Leiste auf allen Bildschirmen anzeigen" },
        { StringId.MonitorPrimaryOnly, "Nur Hauptbildschirm" },
        {
            StringId.MonitorNote,
            "Auf jedem Bildschirm zeigt die Leiste nur die Fenster dieses Bildschirms."
            + " Bei \u201eNur Hauptbildschirm\u201c zeigt die eine Leiste alle Fenster."
        },

        { StringId.ColourGroup, "Farben" },
        { StringId.ColourFollowWindows, "Systemstandard" },
        { StringId.ColourLight, "Hell" },
        { StringId.ColourDark, "Dunkel" },
        {
            StringId.ColourNote,
            "Hell und Dunkel bleiben so, wie Sie sie eingestellt haben, auch wenn Windows seine"
            + " eigene Einstellung ändert."
        },

        { StringId.LanguageGroup, "Sprache" },
        { StringId.LanguageAutomatic, "Automatisch (Systemsprache)" },

        { StringId.GroupsGroup, "Tabgruppen" },
        { StringId.GroupsEnable, "Tabs nach Anwendung gruppieren" },
        {
            StringId.GroupsNote,
            "Fenster einer Anwendung stehen nebeneinander und teilen sich eine Farbe. Wird ein"
            + " Tab über eine andere Gruppe hinaus gezogen, wandert die ganze Gruppe mit."
        },
        { StringId.GroupsCaption, "Gruppen:" },
        { StringId.GroupsApplicationsCaption, "Anwendungen in der gewählten Gruppe:" },
        { StringId.GroupsNew, "Neue Gruppe" },
        { StringId.GroupsRemove, "Entfernen" },
        { StringId.GroupsName, "Name:" },
        { StringId.GroupsColour, "Farbe:" },
        { StringId.GroupsDefaultName, "Gruppe {0}" },

        { StringId.ExclusionsGroup, "Ausgeschlossene Anwendungen" },
        {
            StringId.ExclusionsNote,
            "Fenster einer angehakten Anwendung erscheinen nicht auf der Leiste. Nichts wird"
            + " geschlossen: die Fenster bleiben offen, nur ihre Tabs verschwinden. Ein Rechtsklick"
            + " auf einen Tab bewirkt dasselbe."
        },
        { StringId.ExclusionsCaption, "Anwendungen:" },
        { StringId.ExclusionsAddCaption, "Nach Namen hinzufügen:" },
        { StringId.ExclusionsAdd, "Hinzufügen" },

        { StringId.PriorityGroup, "Reihenfolge der Registerkarten" },
        {
            StringId.PriorityNote,
            "Je weiter oben eine Anwendung in der Liste steht, desto weiter links liegen ihre"
            + " Registerkarten. Eine Anwendung, die nicht in der Liste steht, bekommt ihre"
            + " Registerkarten am rechten Ende. Eine Änderung der Liste ordnet die Reihe sofort neu;"
            + " danach lässt sich eine Registerkarte weiterhin verschieben."
        },
        { StringId.PriorityCaption, "Reihenfolge:" },
        { StringId.PriorityUp, "Nach oben" },
        { StringId.PriorityDown, "Nach unten" },
        { StringId.PriorityRemove, "Entfernen" },
        { StringId.PriorityAddCaption, "Anwendung hinzufügen:" },
        { StringId.PriorityAdd, "Hinzufügen" },

        { StringId.PreviewGroup, "Fenstervorschau" },
        { StringId.PreviewEnable, "Das Fenster anzeigen, wenn der Zeiger auf einer Registerkarte ruht" },
        {
            StringId.PreviewNote,
            "Hilfreich, wenn mehrere Fenster einer Anwendung gleich aussehen. Ein minimiertes"
            + " Fenster hat kein Bild und zeigt stattdessen seinen Titel."
        },

        { StringId.ShortcutsGroup, "Tastenkombinationen für Registerkarten" },
        { StringId.ShortcutsOff, "Aus" },
        { StringId.ShortcutsTaken, "Diese Tastenkombinationen werden bereits von einer anderen Anwendung verwendet: {0}" },
        { StringId.UpdatesGroup, "Updates" },
        { StringId.UpdatesEnable, "Beim Start der Leiste nach einer neuen Version suchen" },
        {
            StringId.UpdatesNote,
            "Höchstens einmal am Tag wird von github.com nur die Nummer der neuesten Version"
            + " gelesen. Es wird nichts über Sie gesendet und nichts heruntergeladen oder"
            + " installiert: Gibt es eine neuere, meldet es der Infobereich, und das Menü öffnet"
            + " die zugehörige Seite."
        },

        { StringId.AccentAutomatic, "Automatisch" },
        { StringId.AccentBlue, "Blau" },
        { StringId.AccentRed, "Rot" },
        { StringId.AccentYellow, "Gelb" },
        { StringId.AccentGreen, "Grün" },
        { StringId.AccentPink, "Rosa" },
        { StringId.AccentPurple, "Violett" },
        { StringId.AccentTeal, "Türkis" },
        { StringId.AccentGrey, "Grau" },
    };

    /// <summary>French, a translation of the English table above.</summary>
    private static readonly Dictionary<StringId, string> FrenchText = new()
    {
        { StringId.MenuSettings, "Paramètres..." },
        { StringId.MenuRefresh, "Actualiser" },
        { StringId.MenuExit, "Quitter" },

        { StringId.MenuAddToStartMenu, "Ajouter au menu Démarrer" },
        { StringId.MenuRemoveFromStartMenu, "Supprimer du menu Démarrer" },
        { StringId.StartMenuFailed, "Impossible de modifier l'entrée du menu Démarrer." },

        { StringId.MenuCheckForUpdates, "Rechercher des mises à jour..." },
        { StringId.MenuUpdateAvailable, "Mise à jour disponible : {0}..." },
        {
            StringId.UpdateCheckFailed,
            "Impossible de contacter GitHub pour rechercher une nouvelle version."
        },
        { StringId.UpdateAvailableAsk, "{0} est disponible. Ouvrir la page de la version ?" },
        { StringId.UpdateUpToDate, "Il s'agit de la version la plus récente ({0})." },
        {
            StringId.UpdateNotice,
            "{0} est disponible. Cliquez ici pour ouvrir la page de la version."
        },

        { StringId.TabMenuClose, "Fermer" },
        { StringId.TabMenuCloseOthers, "Fermer les autres onglets" },
        { StringId.TabMenuCloseLeft, "Fermer les onglets à gauche" },
        { StringId.TabMenuCloseRight, "Fermer les onglets à droite" },
        { StringId.TabMenuMinimize, "Réduire" },
        { StringId.TabMenuExclude, "Exclure cette application" },

        { StringId.BarNoWindows, "Aucune fenêtre à afficher" },

        { StringId.SettingsTitle, "Paramètres de {0}" },
        { StringId.SettingsChangesApply, "Les modifications s'appliquent immédiatement." },
        { StringId.SettingsClose, "Fermer" },

        { StringId.HeightGroup, "Hauteur de la barre" },
        { StringId.HeightStandard, "Standard ({0} px)" },
        { StringId.HeightCompact, "Compacte ({0} px) - rend la hauteur à vos fenêtres" },

        { StringId.EdgeGroup, "Position de la barre" },
        { StringId.EdgeFollowTaskbar, "Suivre la barre des tâches" },
        { StringId.EdgeBottom, "En bas de l'écran" },
        { StringId.EdgeTop, "En haut de l'écran" },
        { StringId.EdgeAlwaysOnTop, "Toujours visible" },
        {
            StringId.EdgeNote,
            "Si la barre des tâches est en haut de l'écran, la barre monte avec elle."
            + " Avec une barre des tâches à gauche ou à droite, la barre reste en bas."
        },

        { StringId.MonitorGroup, "Écrans" },
        { StringId.MonitorEvery, "Afficher la barre sur tous les écrans" },
        { StringId.MonitorPrimaryOnly, "Écran principal uniquement" },
        {
            StringId.MonitorNote,
            "Sur chaque écran, la barre ne liste que les fenêtres de cet écran."
            + " Avec l'écran principal uniquement, la seule barre liste toutes les fenêtres."
        },

        { StringId.ColourGroup, "Couleurs" },
        { StringId.ColourFollowWindows, "Utiliser le thème Windows" },
        { StringId.ColourLight, "Clair" },
        { StringId.ColourDark, "Sombre" },
        {
            StringId.ColourNote,
            "Clair et Sombre restent tels que vous les avez choisis, même quand Windows change"
            + " son propre réglage."
        },

        { StringId.LanguageGroup, "Langue" },
        { StringId.LanguageAutomatic, "Automatique (suivre Windows)" },

        { StringId.GroupsGroup, "Groupes d'onglets" },
        { StringId.GroupsEnable, "Grouper les onglets par application" },
        {
            StringId.GroupsNote,
            "Les fenêtres d'une même application sont côte à côte et portent une même couleur."
            + " Faire glisser un onglet au-delà d'un autre groupe déplace tout son groupe."
        },
        { StringId.GroupsCaption, "Groupes :" },
        { StringId.GroupsApplicationsCaption, "Applications du groupe sélectionné :" },
        { StringId.GroupsNew, "Nouveau groupe" },
        { StringId.GroupsRemove, "Supprimer" },
        { StringId.GroupsName, "Nom :" },
        { StringId.GroupsColour, "Couleur :" },
        { StringId.GroupsDefaultName, "Groupe {0}" },

        { StringId.ExclusionsGroup, "Applications exclues" },
        {
            StringId.ExclusionsNote,
            "Les fenêtres d'une application cochée n'apparaissent pas sur la barre. Rien n'est"
            + " fermé : les fenêtres restent ouvertes, seuls leurs onglets disparaissent. Un clic"
            + " droit sur un onglet fait de même."
        },
        { StringId.ExclusionsCaption, "Applications :" },
        { StringId.ExclusionsAddCaption, "Ajouter par nom :" },
        { StringId.ExclusionsAdd, "Ajouter" },

        { StringId.PriorityGroup, "Ordre des onglets" },
        {
            StringId.PriorityNote,
            "Plus une application est haut dans la liste, plus ses onglets sont à gauche. Une"
            + " application absente de la liste place ses onglets à droite. Modifier la liste"
            + " réorganise la rangée aussitôt ; ensuite, un onglet peut toujours être déplacé."
        },
        { StringId.PriorityCaption, "Ordre :" },
        { StringId.PriorityUp, "Monter" },
        { StringId.PriorityDown, "Descendre" },
        { StringId.PriorityRemove, "Supprimer" },
        { StringId.PriorityAddCaption, "Ajouter une application :" },
        { StringId.PriorityAdd, "Ajouter" },

        { StringId.PreviewGroup, "Aperçu de la fenêtre" },
        { StringId.PreviewEnable, "Afficher la fenêtre lorsque le pointeur s'arrête sur un onglet" },
        {
            StringId.PreviewNote,
            "Utile lorsque plusieurs fenêtres d'une même application se ressemblent. Une fenêtre"
            + " réduite n'a pas d'image à montrer et affiche son titre à la place."
        },

        { StringId.ShortcutsGroup, "Raccourcis clavier des onglets" },
        { StringId.ShortcutsOff, "Désactivé" },
        { StringId.ShortcutsTaken, "Ces raccourcis clavier sont déjà utilisés par une autre application : {0}" },
        { StringId.UpdatesGroup, "Mises à jour" },
        { StringId.UpdatesEnable, "Rechercher une nouvelle version au démarrage de la barre" },
        {
            StringId.UpdatesNote,
            "Une fois par jour au plus, seul le numéro de la dernière version est lu sur"
            + " github.com. Rien vous concernant n'est envoyé, et rien n'est téléchargé ni"
            + " installé : s'il en existe une plus récente, la zone de notification le signale et"
            + " le menu en ouvre la page."
        },

        { StringId.AccentAutomatic, "Automatique" },
        { StringId.AccentBlue, "Bleu" },
        { StringId.AccentRed, "Rouge" },
        { StringId.AccentYellow, "Jaune" },
        { StringId.AccentGreen, "Vert" },
        { StringId.AccentPink, "Rose" },
        { StringId.AccentPurple, "Violet" },
        { StringId.AccentTeal, "Turquoise" },
        { StringId.AccentGrey, "Gris" },
    };

    /// <summary>Spanish, a translation of the English table above.</summary>
    private static readonly Dictionary<StringId, string> SpanishText = new()
    {
        { StringId.MenuSettings, "Configuración..." },
        { StringId.MenuRefresh, "Actualizar" },
        { StringId.MenuExit, "Salir" },

        { StringId.MenuAddToStartMenu, "Agregar al menú Inicio" },
        { StringId.MenuRemoveFromStartMenu, "Quitar del menú Inicio" },
        { StringId.StartMenuFailed, "No se pudo cambiar la entrada del menú Inicio." },

        { StringId.MenuCheckForUpdates, "Buscar actualizaciones..." },
        { StringId.MenuUpdateAvailable, "Actualización disponible: {0}..." },
        {
            StringId.UpdateCheckFailed,
            "No se pudo conectar con GitHub para buscar una versión nueva."
        },
        { StringId.UpdateAvailableAsk, "{0} está disponible. ¿Abrir la página de la versión?" },
        { StringId.UpdateUpToDate, "Esta es la versión más reciente ({0})." },
        {
            StringId.UpdateNotice,
            "{0} está disponible. Haga clic aquí para abrir la página de la versión."
        },

        { StringId.TabMenuClose, "Cerrar" },
        { StringId.TabMenuCloseOthers, "Cerrar las demás pestañas" },
        { StringId.TabMenuCloseLeft, "Cerrar las pestañas de la izquierda" },
        { StringId.TabMenuCloseRight, "Cerrar las pestañas de la derecha" },
        { StringId.TabMenuMinimize, "Minimizar" },
        { StringId.TabMenuExclude, "Excluir esta aplicación" },

        { StringId.BarNoWindows, "No hay ventanas que mostrar" },

        { StringId.SettingsTitle, "Configuración de {0}" },
        { StringId.SettingsChangesApply, "Los cambios se aplican al instante." },
        { StringId.SettingsClose, "Cerrar" },

        { StringId.HeightGroup, "Altura de la barra" },
        { StringId.HeightStandard, "Estándar ({0} px)" },
        { StringId.HeightCompact, "Compacta ({0} px) - devuelve esa altura a tus ventanas" },

        { StringId.EdgeGroup, "Posición de la barra" },
        { StringId.EdgeFollowTaskbar, "Seguir a la barra de tareas" },
        { StringId.EdgeBottom, "Parte inferior de la pantalla" },
        { StringId.EdgeTop, "Parte superior de la pantalla" },
        { StringId.EdgeAlwaysOnTop, "Siempre visible" },
        {
            StringId.EdgeNote,
            "Si la barra de tareas está en la parte superior de la pantalla, la barra sube con ella."
            + " Con la barra de tareas a la izquierda o a la derecha, la barra se queda abajo."
        },

        { StringId.MonitorGroup, "Pantallas" },
        { StringId.MonitorEvery, "Mostrar la barra en todas las pantallas" },
        { StringId.MonitorPrimaryOnly, "Solo la pantalla principal" },
        {
            StringId.MonitorNote,
            "En cada pantalla, la barra muestra solo las ventanas de esa pantalla."
            + " Con solo la pantalla principal, la única barra muestra todas las ventanas."
        },

        { StringId.ColourGroup, "Colores" },
        { StringId.ColourFollowWindows, "Seguir a Windows" },
        { StringId.ColourLight, "Claro" },
        { StringId.ColourDark, "Oscuro" },
        {
            StringId.ColourNote,
            "Claro y Oscuro se mantienen como los elijas, aunque Windows cambie su propia opción."
        },

        { StringId.LanguageGroup, "Idioma" },
        { StringId.LanguageAutomatic, "Automático (seguir a Windows)" },

        { StringId.GroupsGroup, "Grupos de pestañas" },
        { StringId.GroupsEnable, "Agrupar las pestañas por aplicación" },
        {
            StringId.GroupsNote,
            "Las ventanas de una misma aplicación quedan juntas y llevan un mismo color. Al"
            + " arrastrar una pestaña más allá de otro grupo se mueve el grupo entero."
        },
        { StringId.GroupsCaption, "Grupos:" },
        { StringId.GroupsApplicationsCaption, "Aplicaciones del grupo seleccionado:" },
        { StringId.GroupsNew, "Nuevo grupo" },
        { StringId.GroupsRemove, "Quitar" },
        { StringId.GroupsName, "Nombre:" },
        { StringId.GroupsColour, "Color:" },
        { StringId.GroupsDefaultName, "Grupo {0}" },

        { StringId.ExclusionsGroup, "Aplicaciones excluidas" },
        {
            StringId.ExclusionsNote,
            "Las ventanas de una aplicación marcada no aparecen en la barra. No se cierra nada: las"
            + " ventanas siguen abiertas y solo desaparecen sus pestañas. Hacer clic con el botón"
            + " derecho en una pestaña hace lo mismo."
        },
        { StringId.ExclusionsCaption, "Aplicaciones:" },
        { StringId.ExclusionsAddCaption, "Agregar por nombre:" },
        { StringId.ExclusionsAdd, "Agregar" },

        { StringId.PriorityGroup, "Orden de las pestañas" },
        {
            StringId.PriorityNote,
            "Cuanto más arriba está una aplicación en la lista, más a la izquierda quedan sus"
            + " pestañas. Una aplicación que no está en la lista coloca sus pestañas al final. Al"
            + " cambiar la lista, la fila se reordena de inmediato; después se puede arrastrar una"
            + " pestaña donde se quiera."
        },
        { StringId.PriorityCaption, "Orden:" },
        { StringId.PriorityUp, "Subir" },
        { StringId.PriorityDown, "Bajar" },
        { StringId.PriorityRemove, "Quitar" },
        { StringId.PriorityAddCaption, "Agregar una aplicación:" },
        { StringId.PriorityAdd, "Agregar" },

        { StringId.PreviewGroup, "Vista previa de la ventana" },
        { StringId.PreviewEnable, "Mostrar la ventana cuando el puntero se detiene en una pestaña" },
        {
            StringId.PreviewNote,
            "Útil cuando varias ventanas de una misma aplicación se parecen. Una ventana"
            + " minimizada no tiene imagen que mostrar y muestra su título en su lugar."
        },

        { StringId.ShortcutsGroup, "Métodos abreviados de teclado para pestañas" },
        { StringId.ShortcutsOff, "Desactivado" },
        { StringId.ShortcutsTaken, "Otra aplicación ya usa estos métodos abreviados de teclado: {0}" },
        { StringId.UpdatesGroup, "Actualizaciones" },
        { StringId.UpdatesEnable, "Buscar una versión nueva al iniciar la barra" },
        {
            StringId.UpdatesNote,
            "Como máximo una vez al día se lee de github.com solo el número de la versión más"
            + " reciente. No se envía nada sobre usted ni se descarga o instala nada: si hay una"
            + " más nueva, el área de notificación lo indica y el menú abre su página."
        },

        { StringId.AccentAutomatic, "Automático" },
        { StringId.AccentBlue, "Azul" },
        { StringId.AccentRed, "Rojo" },
        { StringId.AccentYellow, "Amarillo" },
        { StringId.AccentGreen, "Verde" },
        { StringId.AccentPink, "Rosa" },
        { StringId.AccentPurple, "Morado" },
        { StringId.AccentTeal, "Verde azulado" },
        { StringId.AccentGrey, "Gris" },
    };

    /// <summary>Portuguese (Brazil), a translation of the English table above.</summary>
    private static readonly Dictionary<StringId, string> PortugueseText = new()
    {
        { StringId.MenuSettings, "Configurações..." },
        { StringId.MenuRefresh, "Atualizar" },
        { StringId.MenuExit, "Sair" },

        { StringId.MenuAddToStartMenu, "Adicionar ao menu Iniciar" },
        { StringId.MenuRemoveFromStartMenu, "Remover do menu Iniciar" },
        { StringId.StartMenuFailed, "Não foi possível alterar o item do menu Iniciar." },

        { StringId.MenuCheckForUpdates, "Verificar atualizações..." },
        { StringId.MenuUpdateAvailable, "Atualização disponível: {0}..." },
        {
            StringId.UpdateCheckFailed,
            "Não foi possível acessar o GitHub para procurar uma versão nova."
        },
        { StringId.UpdateAvailableAsk, "{0} está disponível. Abrir a página da versão?" },
        { StringId.UpdateUpToDate, "Esta é a versão mais recente ({0})." },
        {
            StringId.UpdateNotice,
            "{0} está disponível. Clique aqui para abrir a página da versão."
        },

        { StringId.TabMenuClose, "Fechar" },
        { StringId.TabMenuCloseOthers, "Fechar as outras guias" },
        { StringId.TabMenuCloseLeft, "Fechar as guias à esquerda" },
        { StringId.TabMenuCloseRight, "Fechar as guias à direita" },
        { StringId.TabMenuMinimize, "Minimizar" },
        { StringId.TabMenuExclude, "Excluir este aplicativo" },

        { StringId.BarNoWindows, "Nenhuma janela para mostrar" },

        { StringId.SettingsTitle, "Configurações do {0}" },
        { StringId.SettingsChangesApply, "As alterações são aplicadas na hora." },
        { StringId.SettingsClose, "Fechar" },

        { StringId.HeightGroup, "Altura da barra" },
        { StringId.HeightStandard, "Padrão ({0} px)" },
        { StringId.HeightCompact, "Compacta ({0} px) - devolve essa altura às suas janelas" },

        { StringId.EdgeGroup, "Posição da barra" },
        { StringId.EdgeFollowTaskbar, "Seguir a barra de tarefas" },
        { StringId.EdgeBottom, "Parte inferior da tela" },
        { StringId.EdgeTop, "Parte superior da tela" },
        { StringId.EdgeAlwaysOnTop, "Sempre visível" },
        {
            StringId.EdgeNote,
            "Se a barra de tarefas estiver na parte superior da tela, a barra sobe junto."
            + " Com a barra de tarefas à esquerda ou à direita, a barra fica na parte inferior."
        },

        { StringId.MonitorGroup, "Monitores" },
        { StringId.MonitorEvery, "Mostrar a barra em todos os monitores" },
        { StringId.MonitorPrimaryOnly, "Somente o monitor principal" },
        {
            StringId.MonitorNote,
            "Em cada monitor, a barra mostra apenas as janelas daquele monitor."
            + " Com somente o monitor principal, a única barra mostra todas as janelas."
        },

        { StringId.ColourGroup, "Cores" },
        { StringId.ColourFollowWindows, "Seguir o Windows" },
        { StringId.ColourLight, "Claro" },
        { StringId.ColourDark, "Escuro" },
        {
            StringId.ColourNote,
            "Claro e Escuro continuam como você escolheu, mesmo quando o Windows muda a própria"
            + " configuração."
        },

        { StringId.LanguageGroup, "Idioma" },
        { StringId.LanguageAutomatic, "Automático (seguir o Windows)" },

        { StringId.GroupsGroup, "Grupos de guias" },
        { StringId.GroupsEnable, "Agrupar as guias por aplicativo" },
        {
            StringId.GroupsNote,
            "As janelas de um mesmo aplicativo ficam juntas e levam uma mesma cor. Arrastar uma"
            + " guia para além de outro grupo move o grupo inteiro."
        },
        { StringId.GroupsCaption, "Grupos:" },
        { StringId.GroupsApplicationsCaption, "Aplicativos do grupo selecionado:" },
        { StringId.GroupsNew, "Novo grupo" },
        { StringId.GroupsRemove, "Remover" },
        { StringId.GroupsName, "Nome:" },
        { StringId.GroupsColour, "Cor:" },
        { StringId.GroupsDefaultName, "Grupo {0}" },

        { StringId.ExclusionsGroup, "Aplicativos excluídos" },
        {
            StringId.ExclusionsNote,
            "As janelas de um aplicativo marcado não aparecem na barra. Nada é fechado: as janelas"
            + " continuam abertas e apenas as guias somem. Clicar com o botão direito em uma guia faz o"
            + " mesmo."
        },
        { StringId.ExclusionsCaption, "Aplicativos:" },
        { StringId.ExclusionsAddCaption, "Adicionar pelo nome:" },
        { StringId.ExclusionsAdd, "Adicionar" },

        { StringId.PriorityGroup, "Ordem das guias" },
        {
            StringId.PriorityNote,
            "Quanto mais acima um aplicativo estiver na lista, mais à esquerda ficam suas guias."
            + " Um aplicativo fora da lista coloca suas guias à direita. Alterar a lista reordena a"
            + " fila na hora; depois disso, uma guia ainda pode ser arrastada."
        },
        { StringId.PriorityCaption, "Ordem:" },
        { StringId.PriorityUp, "Para cima" },
        { StringId.PriorityDown, "Para baixo" },
        { StringId.PriorityRemove, "Remover" },
        { StringId.PriorityAddCaption, "Adicionar um aplicativo:" },
        { StringId.PriorityAdd, "Adicionar" },

        { StringId.PreviewGroup, "Visualização da janela" },
        { StringId.PreviewEnable, "Mostrar a janela quando o ponteiro parar sobre uma guia" },
        {
            StringId.PreviewNote,
            "Útil quando várias janelas de um mesmo aplicativo se parecem. Uma janela minimizada"
            + " não tem imagem para mostrar e exibe o título no lugar."
        },

        { StringId.ShortcutsGroup, "Atalhos de teclado das guias" },
        { StringId.ShortcutsOff, "Desativado" },
        { StringId.ShortcutsTaken, "Estes atalhos de teclado já estão sendo usados por outro aplicativo: {0}" },
        { StringId.UpdatesGroup, "Atualizações" },
        { StringId.UpdatesEnable, "Procurar uma versão nova quando a barra iniciar" },
        {
            StringId.UpdatesNote,
            "No máximo uma vez por dia, apenas o número da versão mais recente é lido do"
            + " github.com. Nada sobre você é enviado e nada é baixado ou instalado: se houver uma"
            + " versão mais nova, a área de notificação avisa e o menu abre a página dela."
        },

        { StringId.AccentAutomatic, "Automático" },
        { StringId.AccentBlue, "Azul" },
        { StringId.AccentRed, "Vermelho" },
        { StringId.AccentYellow, "Amarelo" },
        { StringId.AccentGreen, "Verde" },
        { StringId.AccentPink, "Rosa" },
        { StringId.AccentPurple, "Roxo" },
        { StringId.AccentTeal, "Verde-azulado" },
        { StringId.AccentGrey, "Cinza" },
    };

    /// <summary>Korean, a translation of the English table above.</summary>
    private static readonly Dictionary<StringId, string> KoreanText = new()
    {
        { StringId.MenuSettings, "설정..." },
        { StringId.MenuRefresh, "새로 고침" },
        { StringId.MenuExit, "끝내기" },

        { StringId.MenuAddToStartMenu, "시작 메뉴에 추가" },
        { StringId.MenuRemoveFromStartMenu, "시작 메뉴에서 제거" },
        { StringId.StartMenuFailed, "시작 메뉴 항목을 변경할 수 없습니다." },

        { StringId.MenuCheckForUpdates, "업데이트 확인..." },
        { StringId.MenuUpdateAvailable, "새 버전 있음: {0}..." },
        { StringId.UpdateCheckFailed, "GitHub에 연결하지 못해 새 버전을 확인할 수 없습니다." },
        { StringId.UpdateAvailableAsk, "{0}이(가) 나왔습니다. 릴리스 페이지를 여시겠습니까?" },
        { StringId.UpdateUpToDate, "현재 최신 버전입니다({0})." },
        { StringId.UpdateNotice, "{0}이(가) 나왔습니다. 여기를 클릭하면 릴리스 페이지가 열립니다." },

        { StringId.TabMenuClose, "닫기" },
        { StringId.TabMenuCloseOthers, "다른 탭 닫기" },
        { StringId.TabMenuCloseLeft, "왼쪽 탭 닫기" },
        { StringId.TabMenuCloseRight, "오른쪽 탭 닫기" },
        { StringId.TabMenuMinimize, "최소화" },
        { StringId.TabMenuExclude, "이 앱 제외" },

        { StringId.BarNoWindows, "표시할 창이 없습니다" },

        { StringId.SettingsTitle, "{0} 설정" },
        { StringId.SettingsChangesApply, "변경 내용은 바로 적용됩니다." },
        { StringId.SettingsClose, "닫기" },

        { StringId.HeightGroup, "표시줄 높이" },
        { StringId.HeightStandard, "표준 ({0} px)" },
        { StringId.HeightCompact, "좁게 ({0} px) - 그만큼 창을 넓게 사용합니다" },

        { StringId.EdgeGroup, "표시줄 위치" },
        { StringId.EdgeFollowTaskbar, "작업 표시줄 따라가기" },
        { StringId.EdgeBottom, "화면 아래쪽" },
        { StringId.EdgeTop, "화면 위쪽" },
        { StringId.EdgeAlwaysOnTop, "항상 위" },
        {
            StringId.EdgeNote,
            "작업 표시줄이 화면 위쪽에 있으면 표시줄도 위쪽으로 이동합니다."
            + "작업 표시줄이 왼쪽이나 오른쪽에 있으면 표시줄은 화면 아래쪽에 유지됩니다."
        },

        { StringId.MonitorGroup, "디스플레이" },
        { StringId.MonitorEvery, "모든 디스플레이에 표시" },
        { StringId.MonitorPrimaryOnly, "주 디스플레이만" },
        {
            StringId.MonitorNote,
            "모든 디스플레이에 표시하면 각 표시줄에는 해당 디스플레이의 창만 나열됩니다."
            + "주 디스플레이만 사용하면 하나의 표시줄에 모든 창이 나열됩니다."
        },

        { StringId.ColourGroup, "색" },
        { StringId.ColourFollowWindows, "시스템 설정 사용" },
        { StringId.ColourLight, "밝게" },
        { StringId.ColourDark, "어둡게" },
        { StringId.ColourNote, "밝게와 어둡게는 Windows 설정이 바뀌어도 그대로 유지됩니다." },

        { StringId.LanguageGroup, "언어" },
        { StringId.LanguageAutomatic, "자동 (시스템 설정 사용)" },

        { StringId.GroupsGroup, "탭 그룹" },
        { StringId.GroupsEnable, "앱별로 탭 묶기" },
        { StringId.GroupsNote, "같은 앱의 창이 나란히 놓이고 같은 색이 표시됩니다. 탭을 다른 그룹 밖으로 끌면 그룹 전체가 이동합니다." },
        { StringId.GroupsCaption, "그룹:" },
        { StringId.GroupsApplicationsCaption, "선택한 그룹의 앱:" },
        { StringId.GroupsNew, "새 그룹" },
        { StringId.GroupsRemove, "제거" },
        { StringId.GroupsName, "이름:" },
        { StringId.GroupsColour, "색:" },
        { StringId.GroupsDefaultName, "그룹 {0}" },

        { StringId.ExclusionsGroup, "제외한 앱" },
        { StringId.ExclusionsNote, "체크한 앱의 창은 표시줄에 표시되지 않습니다. 창은 닫히지 않고 탭만 사라집니다. 탭을 마우스 오른쪽 버튼으로 클릭해도 같은 동작을 합니다." },
        { StringId.ExclusionsCaption, "앱:" },
        { StringId.ExclusionsAddCaption, "이름을 입력해 추가:" },
        { StringId.ExclusionsAdd, "추가" },

        { StringId.PriorityGroup, "탭 순서" },
        { StringId.PriorityNote, "목록에서 위에 있는 앱일수록 탭이 왼쪽에 놓입니다. 목록에 없는 앱의 탭은 오른쪽 끝에 붙습니다. 목록을 바꾸면 바로 다시 정렬되고, 그 뒤에도 탭을 끌어 옮길 수 있습니다." },
        { StringId.PriorityCaption, "순서:" },
        { StringId.PriorityUp, "위로" },
        { StringId.PriorityDown, "아래로" },
        { StringId.PriorityRemove, "제거" },
        { StringId.PriorityAddCaption, "앱 추가:" },
        { StringId.PriorityAdd, "추가" },

        { StringId.PreviewGroup, "창 미리 보기" },
        { StringId.PreviewEnable, "포인터를 탭에 올려 두면 창을 표시" },
        {
            StringId.PreviewNote,
            "같은 앱의 창이 여러 개이고 비슷해 보일 때 유용합니다."
            + " 최소화된 창은 보여 줄 화면이 없어 제목을 대신 표시합니다."
        },

        { StringId.ShortcutsGroup, "탭 바로 가기 키" },
        { StringId.ShortcutsOff, "끔" },
        { StringId.ShortcutsTaken, "다음 바로 가기 키는 다른 앱에서 이미 사용 중입니다: {0}" },
        { StringId.UpdatesGroup, "업데이트" },
        { StringId.UpdatesEnable, "표시줄을 시작할 때 새 버전 확인" },
        {
            StringId.UpdatesNote,
            "하루에 한 번까지 github.com에서 최신 버전 번호만 읽습니다. 사용자에 대한 정보는 보내지 않으며, 내려받거나 설치하지도 않습니다. 새"
            + " 버전이 있으면 알림 영역에 표시되고 메뉴에서 해당 페이지를 열 수 있습니다."
        },

        { StringId.AccentAutomatic, "자동" },
        { StringId.AccentBlue, "파랑" },
        { StringId.AccentRed, "빨강" },
        { StringId.AccentYellow, "노랑" },
        { StringId.AccentGreen, "초록" },
        { StringId.AccentPink, "분홍" },
        { StringId.AccentPurple, "보라" },
        { StringId.AccentTeal, "청록" },
        { StringId.AccentGrey, "회색" },
    };

    /// <summary>Polish, a translation of the English table above.</summary>
    private static readonly Dictionary<StringId, string> PolishText = new()
    {
        { StringId.MenuSettings, "Ustawienia..." },
        { StringId.MenuRefresh, "Odśwież" },
        { StringId.MenuExit, "Zakończ" },

        { StringId.MenuAddToStartMenu, "Dodaj do menu Start" },
        { StringId.MenuRemoveFromStartMenu, "Usuń z menu Start" },
        { StringId.StartMenuFailed, "Nie można zmienić wpisu w menu Start." },

        { StringId.MenuCheckForUpdates, "Sprawdź aktualizacje..." },
        { StringId.MenuUpdateAvailable, "Dostępna aktualizacja: {0}..." },
        {
            StringId.UpdateCheckFailed,
            "Nie udało się połączyć z GitHub, aby sprawdzić nową wersję."
        },
        { StringId.UpdateAvailableAsk, "Wersja {0} jest dostępna. Otworzyć stronę wydania?" },
        { StringId.UpdateUpToDate, "To jest najnowsza wersja ({0})." },
        {
            StringId.UpdateNotice,
            "Wersja {0} jest dostępna. Kliknij tutaj, aby otworzyć stronę wydania."
        },

        { StringId.TabMenuClose, "Zamknij" },
        { StringId.TabMenuCloseOthers, "Zamknij inne karty" },
        { StringId.TabMenuCloseLeft, "Zamknij karty po lewej" },
        { StringId.TabMenuCloseRight, "Zamknij karty po prawej" },
        { StringId.TabMenuMinimize, "Minimalizuj" },
        { StringId.TabMenuExclude, "Wyklucz tę aplikację" },

        { StringId.BarNoWindows, "Brak okien do pokazania" },

        { StringId.SettingsTitle, "Ustawienia {0}" },
        { StringId.SettingsChangesApply, "Zmiany działają od razu." },
        { StringId.SettingsClose, "Zamknij" },

        { StringId.HeightGroup, "Wysokość paska" },
        { StringId.HeightStandard, "Standardowa ({0} px)" },
        { StringId.HeightCompact, "Kompaktowa ({0} px) - oddaje tę wysokość Twoim oknom" },

        { StringId.EdgeGroup, "Położenie paska" },
        { StringId.EdgeFollowTaskbar, "Jak pasek zadań" },
        { StringId.EdgeBottom, "U dołu ekranu" },
        { StringId.EdgeTop, "U góry ekranu" },
        { StringId.EdgeAlwaysOnTop, "Zawsze na wierzchu" },
        {
            StringId.EdgeNote,
            "Gdy pasek zadań znajduje się u góry ekranu, pasek kart przenosi się razem z nim."
            + " Przy pasku zadań po lewej lub prawej stronie pasek kart pozostaje u dołu."
        },

        { StringId.MonitorGroup, "Ekrany" },
        { StringId.MonitorEvery, "Pokaż pasek na wszystkich ekranach" },
        { StringId.MonitorPrimaryOnly, "Tylko ekran główny" },
        {
            StringId.MonitorNote,
            "Na każdym ekranie pasek pokazuje tylko okna z tego ekranu."
            + " Przy ustawieniu \u201eTylko ekran główny\u201d jeden pasek pokazuje wszystkie okna."
        },

        { StringId.ColourGroup, "Kolory" },
        { StringId.ColourFollowWindows, "Jak w systemie Windows" },
        { StringId.ColourLight, "Jasne" },
        { StringId.ColourDark, "Ciemne" },
        {
            StringId.ColourNote,
            "Jasne i ciemne pozostają takie, jak je ustawisz, nawet gdy Windows zmieni własne"
            + " ustawienie."
        },

        { StringId.LanguageGroup, "Język" },
        { StringId.LanguageAutomatic, "Automatycznie (jak w systemie Windows)" },

        { StringId.GroupsGroup, "Grupy kart" },
        { StringId.GroupsEnable, "Grupuj karty według aplikacji" },
        {
            StringId.GroupsNote,
            "Okna jednej aplikacji stoją obok siebie i mają wspólny kolor. Przeciągnięcie karty"
            + " poza sąsiednią grupę przenosi całą jej grupę."
        },
        { StringId.GroupsCaption, "Grupy:" },
        { StringId.GroupsApplicationsCaption, "Aplikacje w wybranej grupie:" },
        { StringId.GroupsNew, "Nowa grupa" },
        { StringId.GroupsRemove, "Usuń" },
        { StringId.GroupsName, "Nazwa:" },
        { StringId.GroupsColour, "Kolor:" },
        { StringId.GroupsDefaultName, "Grupa {0}" },

        { StringId.ExclusionsGroup, "Wykluczone aplikacje" },
        {
            StringId.ExclusionsNote,
            "Okna zaznaczonej aplikacji nie pojawiają się na pasku. Nic nie jest zamykane: okna"
            + " pozostają otwarte, znikają tylko ich karty. Kliknięcie karty prawym przyciskiem robi"
            + " to samo."
        },
        { StringId.ExclusionsCaption, "Aplikacje:" },
        { StringId.ExclusionsAddCaption, "Dodaj według nazwy:" },
        { StringId.ExclusionsAdd, "Dodaj" },

        { StringId.PriorityGroup, "Kolejność kart" },
        {
            StringId.PriorityNote,
            "Im wyżej aplikacja znajduje się na liście, tym bardziej po lewej stronie są jej"
            + " karty. Aplikacja spoza listy umieszcza swoje karty na prawym końcu. Zmiana listy od"
            + " razu porządkuje rząd, a kartę nadal można przeciągnąć."
        },
        { StringId.PriorityCaption, "Kolejność:" },
        { StringId.PriorityUp, "W górę" },
        { StringId.PriorityDown, "W dół" },
        { StringId.PriorityRemove, "Usuń" },
        { StringId.PriorityAddCaption, "Dodaj aplikację:" },
        { StringId.PriorityAdd, "Dodaj" },

        { StringId.PreviewGroup, "Podgląd okna" },
        { StringId.PreviewEnable, "Pokaż okno, gdy wskaźnik zatrzyma się na karcie" },
        {
            StringId.PreviewNote,
            "Przydatne, gdy kilka okien tej samej aplikacji wygląda podobnie. Zminimalizowane"
            + " okno nie ma obrazu do pokazania i wyświetla swój tytuł."
        },

        { StringId.ShortcutsGroup, "Skróty klawiaturowe kart" },
        { StringId.ShortcutsOff, "Wyłączone" },
        { StringId.ShortcutsTaken, "Te skróty klawiaturowe są już używane przez inną aplikację: {0}" },
        { StringId.UpdatesGroup, "Aktualizacje" },
        { StringId.UpdatesEnable, "Sprawdzaj nową wersję przy uruchamianiu paska" },
        {
            StringId.UpdatesNote,
            "Najwyżej raz dziennie z github.com odczytywany jest tylko numer najnowszej wersji."
            + " Nic o Tobie nie jest wysyłane i nic nie jest pobierane ani instalowane: jeśli jest"
            + " nowsza wersja, obszar powiadomień o tym informuje, a menu otwiera jej stronę."
        },

        { StringId.AccentAutomatic, "Automatycznie" },
        { StringId.AccentBlue, "Niebieski" },
        { StringId.AccentRed, "Czerwony" },
        { StringId.AccentYellow, "Żółty" },
        { StringId.AccentGreen, "Zielony" },
        { StringId.AccentPink, "Różowy" },
        { StringId.AccentPurple, "Fioletowy" },
        { StringId.AccentTeal, "Turkusowy" },
        { StringId.AccentGrey, "Szary" },
    };

    /// <summary>Italian, a translation of the English table above.</summary>
    private static readonly Dictionary<StringId, string> ItalianText = new()
    {
        { StringId.MenuSettings, "Impostazioni..." },
        { StringId.MenuRefresh, "Aggiorna" },
        { StringId.MenuExit, "Esci" },

        { StringId.MenuAddToStartMenu, "Aggiungi al menu Start" },
        { StringId.MenuRemoveFromStartMenu, "Rimuovi dal menu Start" },
        { StringId.StartMenuFailed, "Impossibile modificare la voce del menu Start." },

        { StringId.MenuCheckForUpdates, "Cerca aggiornamenti..." },
        { StringId.MenuUpdateAvailable, "Aggiornamento disponibile: {0}..." },
        {
            StringId.UpdateCheckFailed,
            "Non è stato possibile contattare GitHub per cercare una nuova versione."
        },
        { StringId.UpdateAvailableAsk, "{0} è disponibile. Aprire la pagina della versione?" },
        { StringId.UpdateUpToDate, "Questa è la versione più recente ({0})." },
        {
            StringId.UpdateNotice,
            "{0} è disponibile. Fare clic qui per aprire la pagina della versione."
        },

        { StringId.TabMenuClose, "Chiudi" },
        { StringId.TabMenuCloseOthers, "Chiudi le altre schede" },
        { StringId.TabMenuCloseLeft, "Chiudi le schede a sinistra" },
        { StringId.TabMenuCloseRight, "Chiudi le schede a destra" },
        { StringId.TabMenuMinimize, "Riduci a icona" },
        { StringId.TabMenuExclude, "Escludi questa applicazione" },

        { StringId.BarNoWindows, "Nessuna finestra da mostrare" },

        { StringId.SettingsTitle, "Impostazioni di {0}" },
        { StringId.SettingsChangesApply, "Le modifiche vengono applicate subito." },
        { StringId.SettingsClose, "Chiudi" },

        { StringId.HeightGroup, "Altezza della barra" },
        { StringId.HeightStandard, "Standard ({0} px)" },
        {
            StringId.HeightCompact,
            "Compatta ({0} px) - restituisce quell'altezza alle tue finestre"
        },

        { StringId.EdgeGroup, "Posizione della barra" },
        { StringId.EdgeFollowTaskbar, "Segui la barra delle applicazioni" },
        { StringId.EdgeBottom, "Parte inferiore dello schermo" },
        { StringId.EdgeTop, "Parte superiore dello schermo" },
        { StringId.EdgeAlwaysOnTop, "Sempre in primo piano" },
        {
            StringId.EdgeNote,
            "Se la barra delle applicazioni si trova in alto, la barra si sposta in alto con essa."
            + " Con la barra delle applicazioni a sinistra o a destra, la barra resta in basso."
        },

        { StringId.MonitorGroup, "Schermi" },
        { StringId.MonitorEvery, "Mostra la barra su tutti gli schermi" },
        { StringId.MonitorPrimaryOnly, "Solo schermo principale" },
        {
            StringId.MonitorNote,
            "Su ogni schermo la barra elenca solo le finestre di quello schermo."
            + " Con solo lo schermo principale, l'unica barra elenca tutte le finestre."
        },

        { StringId.ColourGroup, "Colori" },
        { StringId.ColourFollowWindows, "Segui Windows" },
        { StringId.ColourLight, "Chiaro" },
        { StringId.ColourDark, "Scuro" },
        {
            StringId.ColourNote,
            "Chiaro e Scuro restano come li hai impostati, anche quando Windows cambia la"
            + " propria impostazione."
        },

        { StringId.LanguageGroup, "Lingua" },
        { StringId.LanguageAutomatic, "Automatica (segui Windows)" },

        { StringId.GroupsGroup, "Gruppi di schede" },
        { StringId.GroupsEnable, "Raggruppa le schede per applicazione" },
        {
            StringId.GroupsNote,
            "Le finestre di una stessa applicazione stanno vicine e portano uno stesso colore."
            + " Trascinando una scheda oltre un altro gruppo si sposta l'intero gruppo."
        },
        { StringId.GroupsCaption, "Gruppi:" },
        { StringId.GroupsApplicationsCaption, "Applicazioni del gruppo selezionato:" },
        { StringId.GroupsNew, "Nuovo gruppo" },
        { StringId.GroupsRemove, "Rimuovi" },
        { StringId.GroupsName, "Nome:" },
        { StringId.GroupsColour, "Colore:" },
        { StringId.GroupsDefaultName, "Gruppo {0}" },

        { StringId.ExclusionsGroup, "Applicazioni escluse" },
        {
            StringId.ExclusionsNote,
            "Le finestre di un'applicazione spuntata non compaiono sulla barra. Non viene chiuso"
            + " nulla: le finestre restano aperte e spariscono solo le loro schede. Un clic destro su"
            + " una scheda fa lo stesso."
        },
        { StringId.ExclusionsCaption, "Applicazioni:" },
        { StringId.ExclusionsAddCaption, "Aggiungi per nome:" },
        { StringId.ExclusionsAdd, "Aggiungi" },

        { StringId.PriorityGroup, "Ordine delle schede" },
        {
            StringId.PriorityNote,
            "Più in alto è un'applicazione nell'elenco, più a sinistra stanno le sue schede."
            + " Un'applicazione non presente nell'elenco mette le sue schede all'estremità destra."
            + " Modificando l'elenco la fila si riordina subito; in seguito una scheda può ancora"
            + " essere trascinata."
        },
        { StringId.PriorityCaption, "Ordine:" },
        { StringId.PriorityUp, "Su" },
        { StringId.PriorityDown, "Giù" },
        { StringId.PriorityRemove, "Rimuovi" },
        { StringId.PriorityAddCaption, "Aggiungi un'applicazione:" },
        { StringId.PriorityAdd, "Aggiungi" },

        { StringId.PreviewGroup, "Anteprima della finestra" },
        { StringId.PreviewEnable, "Mostra la finestra quando il puntatore si ferma su una scheda" },
        {
            StringId.PreviewNote,
            "Utile quando più finestre della stessa applicazione si somigliano. Una finestra"
            + " ridotta a icona non ha un'immagine da mostrare e mostra il suo titolo."
        },

        { StringId.ShortcutsGroup, "Tasti di scelta rapida per le schede" },
        { StringId.ShortcutsOff, "Disattivato" },
        { StringId.ShortcutsTaken, "Questi tasti di scelta rapida sono già usati da un'altra applicazione: {0}" },
        { StringId.UpdatesGroup, "Aggiornamenti" },
        { StringId.UpdatesEnable, "Cercare una nuova versione all'avvio della barra" },
        {
            StringId.UpdatesNote,
            "Al massimo una volta al giorno viene letto da github.com solo il numero della"
            + " versione più recente. Non viene inviato nulla su di te e non viene scaricato né"
            + " installato nulla: se ne esiste una più recente, l'area di notifica lo segnala e il"
            + " menu ne apre la pagina."
        },

        { StringId.AccentAutomatic, "Automatico" },
        { StringId.AccentBlue, "Blu" },
        { StringId.AccentRed, "Rosso" },
        { StringId.AccentYellow, "Giallo" },
        { StringId.AccentGreen, "Verde" },
        { StringId.AccentPink, "Rosa" },
        { StringId.AccentPurple, "Viola" },
        { StringId.AccentTeal, "Turchese" },
        { StringId.AccentGrey, "Grigio" },
    };

    /// <summary>One table per language, keyed by language code.</summary>
    private static readonly Dictionary<string, Dictionary<StringId, string>> Tables =
        new Dictionary<string, Dictionary<StringId, string>>(StringComparer.OrdinalIgnoreCase)
        {
            { Languages.English, EnglishText },
            { "ja", JapaneseText },
            { "zh-CN", SimplifiedChineseText },
            { "zh-TW", TraditionalChineseText },
            { "ru", RussianText },
            { "de", GermanText },
            { "fr", FrenchText },
            { "es", SpanishText },
            { "pt-BR", PortugueseText },
            { "ko", KoreanText },
            { "pl", PolishText },
            { "it", ItalianText },
        };

    /// <summary>
    /// The colours a tab group can be marked with, in the order
    /// <c>BarPalette.Accents</c> holds them.
    /// </summary>
    private static readonly StringId[] Accents =
    {
        StringId.AccentBlue, StringId.AccentRed, StringId.AccentYellow, StringId.AccentGreen,
        StringId.AccentPink, StringId.AccentPurple, StringId.AccentTeal, StringId.AccentGrey,
    };

    /// <summary>Whether a language has a table of its own.</summary>
    public static bool HasTable(string language)
    {
        return !string.IsNullOrEmpty(language) && Tables.ContainsKey(language);
    }

    /// <summary>The whole table for a language, for the test that compares them.</summary>
    public static IReadOnlyDictionary<StringId, string> Table(string language)
    {
        Dictionary<StringId, string> table;
        return language != null && Tables.TryGetValue(language, out table) ? table : EnglishText;
    }

    /// <summary>
    /// What one piece of text says in one language, falling back to English.
    /// </summary>
    public static string Get(string language, StringId id)
    {
        string text;
        if (Table(language).TryGetValue(id, out text)) return text;
        if (EnglishText.TryGetValue(id, out text)) return text;

        // Only reachable if a name is added to StringId and left out of every table, which the
        // key-parity test catches. The name is shown rather than nothing, so it can be traced.
        return id.ToString();
    }

    /// <summary>
    /// What one accent colour is called, or an empty string when the number is not one.
    /// </summary>
    public static string AccentName(string language, int accent)
    {
        return accent >= 0 && accent < Accents.Length
            ? Get(language, Accents[accent])
            : string.Empty;
    }
}
