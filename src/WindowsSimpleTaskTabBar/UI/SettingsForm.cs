using System.Diagnostics.CodeAnalysis;
using WindowsSimpleTaskTabBar.Core.Grouping;
using WindowsSimpleTaskTabBar.Core.Localization;
using WindowsSimpleTaskTabBar.Core.Settings;
using WindowsSimpleTaskTabBar.Core.Shortcuts;

namespace WindowsSimpleTaskTabBar.UI;

/// <summary>
/// The settings dialog, opened from the tray menu.
/// </summary>
/// <remarks>
/// Built in code rather than with the designer, so the whole layout is visible in one file and
/// there is no generated partial class to keep in step. Sizes come from layout panels rather
/// than fixed coordinates, so the dialog still fits its text at a high DPI.
///
/// Changes apply as soon as they are made, so there is a Close button and no OK or Cancel: the
/// effect shows on the bar behind the dialog while the user is choosing.
/// </remarks>
internal sealed class SettingsForm : Form
{
    /// <summary>
    /// The name shown in the title bar. A product name, so it is not translated.
    /// </summary>
    /// <remarks>
    /// Not called ProductName: <see cref="Control.ProductName"/> already carries that name, and
    /// hiding it fails the build.
    /// </remarks>
    private const string ApplicationName = "WindowsSimpleTaskTabBar";

    private readonly AppSettings _settings;
    private readonly Action _onChanged;
    private readonly Func<List<string>> _runningApplications;
    private readonly Func<UiText> _currentText;

    /// <summary>
    /// The interface text this dialog is drawn in. Asked for again after the language is
    /// changed, so it is not readonly.
    /// </summary>
    private UiText _text;

    /// <summary>
    /// The dialog's font, in the family the language asks for. Nothing else owns it, so
    /// <see cref="Dispose(bool)"/> releases it.
    /// </summary>
    private Font _uiFont;

    private bool _loading;

    // Every control below is added to a Controls collection in BuildControls, and a control is
    // disposed by whatever it was added to. CA2213 cannot see that, so the ownership is stated
    // here.
    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private ComboBox _language;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private ComboBox _shortcuts;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private RadioButton _standard;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private RadioButton _compact;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private RadioButton _followTaskbar;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private RadioButton _edgeBottom;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private RadioButton _edgeTop;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private CheckBox _alwaysOnTop;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private RadioButton _everyMonitor;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private RadioButton _primaryMonitorOnly;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private RadioButton _followWindows;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private RadioButton _light;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private RadioButton _dark;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private CheckBox _groupByApplication;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private CheckBox _showWindowPreview;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private Panel _groupDetail;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private ListBox _groups;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private CheckedListBox _applications;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private TextBox _groupName;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private ComboBox _groupAccent;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private Button _addGroup;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private Button _removeGroup;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private CheckBox _checkForUpdates;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private CheckedListBox _excluded;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private TextBox _excludedName;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private Button _addExcluded;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private ListBox _priority;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private ComboBox _priorityName;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private Button _priorityUp;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private Button _priorityDown;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private Button _priorityRemove;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private Button _addPriority;

    // The group boxes, and the panel they scroll inside. Held so that FitToScreen can measure
    // the one and size the other; nothing else reads them.
    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private TableLayoutPanel _boxes;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed",
        Justification = "Owned by the Controls collection it is added to.")]
    private Panel _scroller;

    /// <param name="settings">The live settings object, edited in place.</param>
    /// <param name="onChanged">Called after every change, to apply and save it.</param>
    /// <param name="runningApplications">
    /// The executables that have a window open, asked for again each time the list is shown
    /// rather than taken once, so a window opened while the dialog is up still appears.
    /// </param>
    /// <param name="currentText">
    /// The interface text as the bar has it. Asked for rather than passed once, because changing
    /// the language here changes what the bar answers, and this dialog draws itself again from
    /// the answer.
    /// </param>
    public SettingsForm(AppSettings settings, Action onChanged,
        Func<List<string>> runningApplications, Func<UiText> currentText)
    {
        _settings = settings;
        _onChanged = onChanged;
        _runningApplications = runningApplications;
        _currentText = currentText;
        _text = currentText();

        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;

        Build();
    }

    /// <summary>
    /// Draws the whole dialog in the current language: the title, the font, and every control.
    /// </summary>
    private void Build()
    {
        Text = _text.Format(StringId.SettingsTitle, ApplicationName);
        ApplyFont();
        BuildControls();
        LoadFromSettings();

        // Last: it measures what the three calls above have built.
        FitToScreen();
    }

    /// <summary>
    /// Stops the dialog growing taller than the screen: the boxes scroll instead, and the note
    /// and the Close button below them stay where they are.
    /// </summary>
    /// <remarks>
    /// The dialog has no size of its own. It is drawn from layout panels and takes whatever
    /// height its contents come to, so that it still fits its text at a high DPI and in a
    /// language whose labels are longer. That works until the contents are taller than the
    /// screen, and then nothing stops it: the Close button goes below the bottom edge, where it
    /// cannot be reached. Every setting added makes that more likely rather than less, so the
    /// answer is a bound rather than a smaller control somewhere.
    ///
    /// The bound is put on the panel holding the boxes, not on the form. Capping the form and
    /// letting it scroll was tried and is wrong twice over: a form that scrolls carries its own
    /// Close button out of sight along with everything else, and <c>AutoScroll</c> on a form
    /// that also sizes itself to its contents leaves it doing neither - it stops measuring the
    /// children it can scroll to, and the dialog comes up as a narrow column with every label
    /// cut off.
    ///
    /// So the panel is the only control here given a size. It starts at the height of the boxes,
    /// which is the dialog as it was; when that puts the form over the screen, the overshoot is
    /// taken off the panel and <c>AutoScroll</c> turns it into a scrollbar. The overshoot is
    /// measured rather than estimated, so nothing here has to know how tall a title bar, a note
    /// or a button is.
    ///
    /// The work area rather than the screen, because it is what is left after the taskbar and
    /// this application's own bar, which is an AppBar and reserves its strip. The primary
    /// monitor, because that is where <see cref="FormStartPosition.CenterScreen"/> puts the
    /// dialog. There is a bar on every monitor now, and each one reserves a strip of its own
    /// monitor, so the work area the dialog is measured against is the one it opens on.
    /// </remarks>
    private void FitToScreen()
    {
        Screen screen = Screen.PrimaryScreen;
        if (screen == null) return;

        // The full height of the boxes: the dialog as it was before it had enough of them to
        // overflow.
        _scroller.Size = _boxes.PreferredSize;

        int cap = screen.WorkingArea.Height;

        // A floor, so that a screen too short for the note and the button as well cannot leave
        // the panel with no height at all.
        int floor = Font.Height * 6;

        // Measured and corrected rather than calculated. Nothing here works out how tall a
        // title bar, a note or a button is: the overshoot is read off the form and taken off
        // the panel, and the next pass settles whatever that moved. The third pass is only ever
        // a stop.
        //
        // Both measurements, because this runs before the dialog is shown. Height is the whole
        // window once the form has sized itself and the default 300 until it has; PreferredSize
        // answers from the layout either way. The larger is the one to trust.
        for (int pass = 0; pass < 3; pass++)
        {
            PerformLayout();

            int overshoot = Math.Max(Height, PreferredSize.Height) - cap;
            if (overshoot <= 0) break;

            int height = Math.Max(floor, _scroller.Height - overshoot);
            if (height == _scroller.Height) break;

            // A vertical scrollbar takes its width out of the panel. Unaccounted for, it would
            // cover the right-hand edge of the widest box and raise a horizontal scrollbar under
            // it, which is two scrollbars for one problem. Added once, on the pass that first
            // makes the panel shorter than the boxes inside it.
            if (_scroller.Height == _boxes.PreferredSize.Height)
                _scroller.Width += SystemInformation.VerticalScrollBarWidth;

            _scroller.Height = height;
        }
    }

    /// <summary>
    /// Gives the dialog the font of the language it is drawn in.
    /// </summary>
    /// <remarks>
    /// The size comes from the font Windows draws its own dialogs in, so the text still follows
    /// the size the user set for Windows; only the family is chosen here.
    ///
    /// A font equal to the one already in use is dropped rather than swapped in. Two fonts are
    /// equal to Windows Forms when their family, size and style match, and the <c>Font</c>
    /// property keeps the object it already has in that case. Handing it a second one and then
    /// disposing the first would leave the dialog drawing with a font that no longer exists,
    /// which is what happens between Japanese and Automatic on a Japanese Windows: both are
    /// Yu Gothic UI.
    /// </remarks>
    private void ApplyFont()
    {
        Font wanted = UiFonts.ForDialog(_text.FontFamily);

        if (_uiFont != null && wanted.Equals(_uiFont))
        {
            wanted.Dispose();
            return;
        }

        Font previous = _uiFont;

        _uiFont = wanted;
        Font = wanted;

        // After the new one is in place: the controls are measured against whatever Font holds.
        previous?.Dispose();
    }

    /// <summary>
    /// Builds the dialog again in the language just chosen.
    /// </summary>
    /// <remarks>
    /// Each label is written where its control is created, so nothing here walks the controls
    /// replacing text: they are thrown away and built again by the same code that built them the
    /// first time. The dialog sizes itself from its contents, so it grows or shrinks to fit the
    /// new language rather than cutting a longer label off.
    /// </remarks>
    private void Rebuild()
    {
        Control previous = Controls.Count > 0 ? Controls[0] : null;
        Controls.Clear();
        previous?.Dispose();

        _text = _currentText();
        Build();

        // Back to the box the language was chosen in, which the rebuild has just replaced.
        _language.Focus();
    }

    /// <summary>
    /// Releases the font this dialog owns. The base call comes first, so no control is being
    /// disposed while the font it was drawn with is going away.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!disposing) return;

        _uiFont?.Dispose();
        _uiFont = null;
    }

    /// <summary>
    /// The width of one list of application names, and the unit the boxes are laid out in.
    /// </summary>
    /// <remarks>
    /// Measured from the longest executable name likely to be listed rather than written in
    /// pixels, so it follows the DPI and the user's text size without this file knowing what
    /// either of them is. Four boxes size a list or wrap a note against it, so it is worked out
    /// in one place rather than four.
    /// </remarks>
    private int ColumnWidth =>
        TextRenderer.MeasureText("chromium-browser.exe", Font).Width + Font.Height * 2;

    /// <summary>
    /// One column of group boxes, laid out top to bottom.
    /// </summary>
    private static FlowLayoutPanel Column()
    {
        return new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Margin = new Padding(0),
        };
    }

    private void BuildControls()
    {
        // Two columns rather than one. Every box in a single column came to more than the height
        // of a screen, which left the dialog scrolling and no way to see all of it at once - a
        // screenshot of the settings could no longer be taken, and neither could a glance.
        //
        // Which box goes in which column is decided by height rather than by subject: the two
        // columns are here to be of a height, and a column left much longer than the other puts
        // the dialog back where it was. So the three boxes about tabs are not kept together -
        // tab order stands on the left, and tab groups on the right. Moving tab order across
        // instead was measured and only swaps which column is too long: it is the tallest box
        // on its side. Bar position stands opposite bar height for the same reason, rather than
        // under it where the subject would put it, and displays follows bar position, which is
        // the other box about where the bar is.
        //
        // Updates is the box that makes up the difference, because it is about nothing else in
        // this dialog and can stand in either column. It was on the right until displays was
        // added there, which made the right column the longer of the two by about the height of
        // a box; moving updates across took roughly half of that off the taller column and put
        // the two back within a box's height of each other.
        // The space between the boxes is tighter than it looks in the code: 8 pixels between
        // one box and the next rather than 12, and a box's own bottom padding the same as its
        // top. Ten boxes at the old spacing came to more than the work area of a 1080p screen
        // once this application's own bar had taken its strip out of it, and FitToScreen put a
        // scrollbar on the dialog, which is the thing the two columns are here to avoid. The
        // spacing is what was given up for it, because it is the only height in this dialog
        // that says nothing.
        FlowLayoutPanel left = Column();
        left.Controls.Add(BuildLanguageAndShortcutsRow());
        left.Controls.Add(BuildHeightGroup());
        left.Controls.Add(BuildColourGroup());
        left.Controls.Add(BuildPriorityGroup());
        left.Controls.Add(BuildPreviewGroup());
        left.Controls.Add(BuildUpdatesGroup());

        FlowLayoutPanel right = Column();
        right.Controls.Add(BuildEdgeGroup());
        right.Controls.Add(BuildMonitorGroup());
        right.Controls.Add(BuildGroupingGroup());
        right.Controls.Add(BuildExclusionsGroup());

        _boxes = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 1,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0),
        };

        // Both columns as wide and as tall as their contents. Without these the table splits
        // itself evenly and the narrow column is given room the wide one needs.
        _boxes.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _boxes.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _boxes.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        _boxes.Controls.Add(left, 0, 0);
        _boxes.Controls.Add(right, 1, 0);

        // The one control in this dialog given a size rather than taking one: FitToScreen
        // measures the boxes and sets it. Scrolling has to happen here rather than on the form,
        // so that the note and the Close button below stay in view, and so that the form keeps
        // sizing itself to its contents as it always has.
        _scroller = new Panel
        {
            AutoScroll = true,
            Margin = new Padding(0),
        };
        _scroller.Controls.Add(_boxes);

        var root = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Fill,
            WrapContents = false,
        };
        root.Controls.Add(_scroller);

        var note = new Label
        {
            Text = _text[StringId.SettingsChangesApply],
            AutoSize = true,
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(14, 0, 12, 8),
        };

        var close = new Button
        {
            Text = _text[StringId.SettingsClose],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Anchor = AnchorStyles.Right,
            Margin = new Padding(12, 0, 12, 12),
            DialogResult = DialogResult.OK,
        };

        root.Controls.Add(note);
        root.Controls.Add(close);

        Controls.Add(root);

        AcceptButton = close;
        CancelButton = close;
    }

    /// <remarks>
    /// A drop-down rather than a row of buttons: the list grows with every language added, and
    /// each language is listed under its own name, so that someone who cannot read the language
    /// the dialog is currently in can still find theirs.
    ///
    /// The choice applies at once, like every other setting here: the bar, its menus and this
    /// dialog are all drawn again in the language just chosen.
    /// </remarks>
    private GroupBox BuildLanguageGroup()
    {
        _language = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(4, 4, 4, 4),
        };

        _language.Items.Add(_text[StringId.LanguageAutomatic]);
        foreach (LanguageInfo language in Languages.All)
            _language.Items.Add(language.NativeName);

        // Wide enough for the longest entry, measured rather than guessed: the entries are in
        // different languages and their lengths are not known here.
        int widest = 0;
        foreach (object item in _language.Items)
            widest = Math.Max(widest, TextRenderer.MeasureText(item.ToString(), Font).Width);

        _language.Width = widest + Font.Height * 3;   // the name, and the arrow after it
        _language.SelectedIndexChanged += (_, __) => OnLanguageChanged();

        var choices = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(8, 4, 8, 4),

            // Docked, so that it starts below the caption. A control added to a group box
            // without this sits in the top left corner of the box, over the caption, and the
            // room the box leaves for the caption shows up as a gap at the bottom instead.
            //
            // A docked panel is given the box's display rectangle, which is a few pixels
            // smaller than the size the box asked for on its behalf. WrapContents is off so
            // that those few pixels come off the padding at the edge rather than sending the
            // last control into a second column.
            Dock = DockStyle.Fill,
            WrapContents = false,
        };
        choices.Controls.Add(_language);

        var box = new GroupBox
        {
            Text = _text[StringId.LanguageGroup],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(12, 8, 12, 4),
        };
        box.Controls.Add(choices);
        return box;
    }

    private GroupBox BuildHeightGroup()
    {
        _standard = new RadioButton
        {
            Text = _text.Format(StringId.HeightStandard,
                AppSettings.HeightInPixels(BarHeightMode.Standard)),
            AutoSize = true,
            Margin = new Padding(4, 4, 4, 2),
        };
        _standard.CheckedChanged += (_, __) => OnHeightChanged();

        _compact = new RadioButton
        {
            Text = _text.Format(StringId.HeightCompact,
                AppSettings.HeightInPixels(BarHeightMode.Compact)),
            AutoSize = true,
            Margin = new Padding(4, 2, 4, 4),
        };
        _compact.CheckedChanged += (_, __) => OnHeightChanged();

        var choices = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(8, 4, 8, 4),

            // Docked, so that it starts below the caption. A control added to a group box
            // without this sits in the top left corner of the box, over the caption, and the
            // room the box leaves for the caption shows up as a gap at the bottom instead.
            //
            // A docked panel is given the box's display rectangle, which is a few pixels
            // smaller than the size the box asked for on its behalf. WrapContents is off so
            // that those few pixels come off the padding at the edge rather than sending the
            // last control into a second column.
            Dock = DockStyle.Fill,
            WrapContents = false,
        };
        choices.Controls.Add(_standard);
        choices.Controls.Add(_compact);

        var box = new GroupBox
        {
            Text = _text[StringId.HeightGroup],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(12, 4, 12, 4),
        };
        box.Controls.Add(choices);
        return box;
    }

    /// <remarks>
    /// Three buttons rather than a tick box for dark: "follow Windows" is not the same choice as
    /// light or dark, and a tick box would have to say so in its label.
    /// </remarks>
    /// <summary>
    /// The window preview and its one checkbox.
    /// </summary>
    /// <remarks>
    /// Laid out like the colour group: a docked panel inside the box, so the contents start
    /// below the caption rather than over it.
    /// </remarks>
    private GroupBox BuildPreviewGroup()
    {
        _showWindowPreview = new CheckBox
        {
            Text = _text[StringId.PreviewEnable],
            AutoSize = true,
            Margin = new Padding(4, 4, 4, 2),
        };
        _showWindowPreview.CheckedChanged += (_, __) => OnPreviewToggled();

        var explanation = new Label
        {
            Text = _text[StringId.PreviewNote],
            AutoSize = true,

            // Wrapped, like every other note. Left to itself this one laid out as a single
            // line, and being the longest sentence in the dialog it decided how wide the whole
            // dialog was: every box sat well short of the right-hand edge with the label
            // running past them, unseen at the bottom.
            MaximumSize = new Size(ColumnWidth * 2, 0),
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(4, 0, 4, 2),
        };

        var content = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(8, 4, 8, 4),
            Dock = DockStyle.Fill,
            WrapContents = false,
        };
        content.Controls.Add(_showWindowPreview);
        content.Controls.Add(explanation);

        var box = new GroupBox
        {
            Text = _text[StringId.PreviewGroup],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(12, 4, 12, 4),
        };
        box.Controls.Add(content);
        return box;
    }

    private GroupBox BuildEdgeGroup()
    {
        _followTaskbar = new RadioButton
        {
            Text = _text[StringId.EdgeFollowTaskbar],
            AutoSize = true,
            Margin = new Padding(4, 4, 4, 2),
        };
        _followTaskbar.CheckedChanged += (_, __) => OnEdgeChanged();

        _edgeBottom = new RadioButton
        {
            Text = _text[StringId.EdgeBottom],
            AutoSize = true,
            Margin = new Padding(4, 2, 4, 2),
        };
        _edgeBottom.CheckedChanged += (_, __) => OnEdgeChanged();

        _edgeTop = new RadioButton
        {
            Text = _text[StringId.EdgeTop],
            AutoSize = true,
            Margin = new Padding(4, 2, 4, 4),
        };
        _edgeTop.CheckedChanged += (_, __) => OnEdgeChanged();

        var explanation = new Label
        {
            Text = _text[StringId.EdgeNote],
            AutoSize = true,

            // Wrapped against the same width as every other note. Without the bound this one
            // lays out as a single line, and a sentence that names the taskbar twice is long
            // enough to decide how wide the whole dialog is.
            MaximumSize = new Size(ColumnWidth * 2, 0),
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(4, 0, 4, 2),
        };

        var choices = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(8, 4, 8, 4),

            // Docked, for the reason given on the box above it.
            Dock = DockStyle.Fill,
            WrapContents = false,
        };
        choices.Controls.Add(_followTaskbar);
        choices.Controls.Add(_edgeBottom);
        // In this group because it is about where the bar sits: in front of the other windows
        // or among them.
        _alwaysOnTop = new CheckBox
        {
            Text = _text[StringId.EdgeAlwaysOnTop],
            AutoSize = true,
            Margin = new Padding(4, 6, 4, 4),
        };
        _alwaysOnTop.CheckedChanged += (_, __) => OnAlwaysOnTopToggled();

        choices.Controls.Add(_edgeTop);
        choices.Controls.Add(explanation);
        choices.Controls.Add(_alwaysOnTop);

        var box = new GroupBox
        {
            Text = _text[StringId.EdgeGroup],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(12, 8, 12, 4),
        };
        box.Controls.Add(choices);
        return box;
    }

    private GroupBox BuildMonitorGroup()
    {
        _everyMonitor = new RadioButton
        {
            Text = _text[StringId.MonitorEvery],
            AutoSize = true,
            Margin = new Padding(4, 4, 4, 2),
        };
        _everyMonitor.CheckedChanged += (_, __) => OnMonitorsChanged();

        _primaryMonitorOnly = new RadioButton
        {
            Text = _text[StringId.MonitorPrimaryOnly],
            AutoSize = true,
            Margin = new Padding(4, 2, 4, 4),
        };
        _primaryMonitorOnly.CheckedChanged += (_, __) => OnMonitorsChanged();

        var explanation = new Label
        {
            Text = _text[StringId.MonitorNote],
            AutoSize = true,

            // Wrapped against the same width as every other note.
            MaximumSize = new Size(ColumnWidth * 2, 0),
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(4, 0, 4, 2),
        };

        var choices = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(8, 4, 8, 4),

            // Docked, for the reason given on the box above it.
            Dock = DockStyle.Fill,
            WrapContents = false,
        };
        choices.Controls.Add(_everyMonitor);
        choices.Controls.Add(_primaryMonitorOnly);
        choices.Controls.Add(explanation);

        var box = new GroupBox
        {
            Text = _text[StringId.MonitorGroup],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(12, 4, 12, 4),
        };
        box.Controls.Add(choices);
        return box;
    }

    private GroupBox BuildColourGroup()
    {
        _followWindows = new RadioButton
        {
            Text = _text[StringId.ColourFollowWindows],
            AutoSize = true,
            Margin = new Padding(4, 4, 4, 2),
        };
        _followWindows.CheckedChanged += (_, __) => OnColoursChanged();

        _light = new RadioButton
        {
            Text = _text[StringId.ColourLight],
            AutoSize = true,
            Margin = new Padding(4, 2, 4, 2),
        };
        _light.CheckedChanged += (_, __) => OnColoursChanged();

        _dark = new RadioButton
        {
            Text = _text[StringId.ColourDark],
            AutoSize = true,
            Margin = new Padding(4, 2, 4, 4),
        };
        _dark.CheckedChanged += (_, __) => OnColoursChanged();

        var explanation = new Label
        {
            Text = _text[StringId.ColourNote],
            AutoSize = true,
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(4, 0, 4, 2),
        };

        var choices = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(8, 4, 8, 4),

            // Docked, so that it starts below the caption. A control added to a group box
            // without this sits in the top left corner of the box, over the caption, and the
            // room the box leaves for the caption shows up as a gap at the bottom instead.
            //
            // A docked panel is given the box's display rectangle, which is a few pixels
            // smaller than the size the box asked for on its behalf. WrapContents is off so
            // that those few pixels come off the padding at the edge rather than sending the
            // last control into a second column.
            Dock = DockStyle.Fill,
            WrapContents = false,
        };
        choices.Controls.Add(_followWindows);
        choices.Controls.Add(_light);
        choices.Controls.Add(_dark);
        choices.Controls.Add(explanation);

        var box = new GroupBox
        {
            Text = _text[StringId.ColourGroup],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(12, 4, 12, 4),
        };
        box.Controls.Add(choices);
        return box;
    }

    /// <remarks>
    /// The list boxes are the one thing here that cannot size itself, so their size is taken
    /// from the font rather than written in pixels. That way it follows the DPI and the user's
    /// text size without this file knowing what either of them is.
    /// </remarks>
    private GroupBox BuildGroupingGroup()
    {
        int row = Font.Height;
        int column = ColumnWidth;

        _groupByApplication = new CheckBox
        {
            Text = _text[StringId.GroupsEnable],
            AutoSize = true,
            Margin = new Padding(4, 4, 4, 2),
        };
        _groupByApplication.CheckedChanged += (_, __) => OnGroupingToggled();

        var explanation = new Label
        {
            Text = _text[StringId.GroupsNote],
            AutoSize = true,
            MaximumSize = new Size(column * 2, 0),
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(22, 0, 4, 6),
        };

        _groups = new ListBox
        {
            Height = row * 5,
            Width = column,
            Margin = new Padding(4, 0, 8, 4),
            IntegralHeight = false,
        };
        _groups.SelectedIndexChanged += (_, __) => OnGroupSelected();

        _applications = new CheckedListBox
        {
            Height = row * 5,
            Width = column,
            Margin = new Padding(0, 0, 4, 4),
            CheckOnClick = true,
            IntegralHeight = false,
        };
        _applications.ItemCheck += OnApplicationChecked;

        var lists = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 2,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(4, 0, 4, 0),
        };
        lists.Controls.Add(Caption(_text[StringId.GroupsCaption]), 0, 0);
        lists.Controls.Add(Caption(_text[StringId.GroupsApplicationsCaption]), 1, 0);
        lists.Controls.Add(_groups, 0, 1);
        lists.Controls.Add(_applications, 1, 1);

        _addGroup = new Button
        {
            Text = _text[StringId.GroupsNew],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(4, 0, 4, 2),
        };
        _addGroup.Click += (_, __) => OnAddGroup();

        _removeGroup = new Button
        {
            Text = _text[StringId.GroupsRemove],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0, 0, 12, 4),
        };
        _removeGroup.Click += (_, __) => OnRemoveGroup();

        _groupName = new TextBox
        {
            Width = TextRenderer.MeasureText("A reasonably long group name", Font).Width,
            Margin = new Padding(0, 2, 12, 4),
        };
        _groupName.Leave += (_, __) => OnGroupNameChanged();

        // Owner drawn, so each entry carries the colour it stands for beside its name. A colour is
        // what the user is choosing, and no wording of it is as clear as the colour itself.
        _groupAccent = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            DrawMode = DrawMode.OwnerDrawFixed,
            ItemHeight = row + 2,
            Margin = new Padding(0, 2, 4, 4),
        };
        _groupAccent.Items.Add(_text[StringId.AccentAutomatic]);
        for (int i = 0; i < AppSettings.AccentCount; i++)
            _groupAccent.Items.Add(_text.AccentName(i));

        int widest = 0;
        foreach (object item in _groupAccent.Items)
            widest = Math.Max(widest, TextRenderer.MeasureText(item.ToString(), Font).Width);

        // The name, the swatch in front of it, and the drop-down arrow after it.
        _groupAccent.Width = widest + row * 4;
        _groupAccent.DrawItem += OnDrawAccent;
        _groupAccent.SelectedIndexChanged += (_, __) => OnAccentChanged();

        var editRow = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(4, 0, 4, 2),
        };
        editRow.Controls.Add(_addGroup);
        editRow.Controls.Add(_removeGroup);
        editRow.Controls.Add(Caption(_text[StringId.GroupsName]));
        editRow.Controls.Add(_groupName);
        editRow.Controls.Add(Caption(_text[StringId.GroupsColour]));
        editRow.Controls.Add(_groupAccent);

        var detailContent = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0),
        };
        detailContent.Controls.Add(lists);
        detailContent.Controls.Add(editRow);

        // Enabled rather than hidden: hiding it would resize the dialog under the pointer every
        // time the box above is ticked.
        _groupDetail = new Panel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0),
        };
        _groupDetail.Controls.Add(detailContent);

        var content = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(8, 4, 8, 4),
            Dock = DockStyle.Fill,    // below the caption; see BuildLanguageGroup
            WrapContents = false,
        };
        content.Controls.Add(_groupByApplication);
        content.Controls.Add(explanation);
        content.Controls.Add(_groupDetail);

        var box = new GroupBox
        {
            Text = _text[StringId.GroupsGroup],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(12, 4, 12, 4),
        };
        box.Controls.Add(content);
        return box;
    }

    /// <summary>
    /// The order the user wants their applications in: one list, moved with buttons, and a box
    /// for naming another one.
    /// </summary>
    /// <remarks>
    /// A plain list with Up and Down rather than a list the user drags. A drag inside a list box
    /// has to be written by hand - there is no such thing to switch on - and it would be a
    /// second way of reordering tabs beside dragging the tabs themselves, which is what the
    /// order is really for. The buttons say what they do and work with the keyboard.
    ///
    /// The box for naming one is a drop-down that can be typed into: the applications with a
    /// window open are offered, because those are the ones the user is looking at, and anything
    /// else can be typed, because an application that is closed cannot be offered.
    /// </remarks>
    private GroupBox BuildPriorityGroup()
    {
        // The same row height and list width as the boxes in the other column, so every list in
        // the dialog is the same size whatever the DPI and the text size are.
        int row = Font.Height;
        int column = ColumnWidth;

        var explanation = new Label
        {
            Text = _text[StringId.PriorityNote],
            AutoSize = true,
            MaximumSize = new Size(column * 2, 0),
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(4, 0, 4, 6),
        };

        _priority = new ListBox
        {
            Height = row * 5,
            Width = column,
            Margin = new Padding(4, 0, 4, 2),
            IntegralHeight = false,
        };
        _priority.SelectedIndexChanged += (_, __) => OnPrioritySelected();

        _priorityUp = new Button
        {
            Text = _text[StringId.PriorityUp],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(4, 0, 4, 2),
        };
        _priorityUp.Click += (_, __) => OnPriorityMoved(-1);

        _priorityDown = new Button
        {
            Text = _text[StringId.PriorityDown],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0, 0, 4, 4),
        };
        _priorityDown.Click += (_, __) => OnPriorityMoved(1);

        _priorityRemove = new Button
        {
            Text = _text[StringId.PriorityRemove],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0, 0, 4, 4),
        };
        _priorityRemove.Click += (_, __) => OnRemovePriority();

        var moveRow = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0),
        };
        moveRow.Controls.Add(_priorityUp);
        moveRow.Controls.Add(_priorityDown);
        moveRow.Controls.Add(_priorityRemove);

        _priorityName = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDown,   // offered, and typed into
            Width = column,
            Margin = new Padding(0, 2, 8, 4),
        };

        // Enter adds the name rather than closing the dialog, which is what the Close button
        // being the accept button would otherwise make it do.
        _priorityName.KeyDown += OnPriorityNameKeyDown;

        _addPriority = new Button
        {
            Text = _text[StringId.PriorityAdd],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0, 0, 4, 4),
        };
        _addPriority.Click += (_, __) => OnAddPriority();

        var addRow = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(4, 0, 4, 2),
        };
        addRow.Controls.Add(Caption(_text[StringId.PriorityAddCaption]));
        addRow.Controls.Add(_priorityName);
        addRow.Controls.Add(_addPriority);

        var content = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(8, 4, 8, 4),
            Dock = DockStyle.Fill,    // below the caption; see BuildLanguageGroup
            WrapContents = false,
        };
        content.Controls.Add(explanation);
        content.Controls.Add(Caption(_text[StringId.PriorityCaption]));
        content.Controls.Add(_priority);
        content.Controls.Add(moveRow);
        content.Controls.Add(addRow);

        var box = new GroupBox
        {
            Text = _text[StringId.PriorityGroup],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(12, 4, 12, 4),
        };
        box.Controls.Add(content);
        return box;
    }

    /// <summary>
    /// The applications the user keeps off the bar: one list, ticked to exclude, and a box for
    /// naming one that is not running.
    /// </summary>
    /// <remarks>
    /// One list rather than a pair of them. What is excluded and what is not are the two halves
    /// of one set of applications, and a tick box says which half something is in more directly
    /// than moving names between two boxes does.
    ///
    /// The box for typing a name is there because a list of what is running cannot offer an
    /// application that is closed. Somebody who has just been interrupted by a program they do
    /// not want on the bar should not have to start it again to exclude it.
    /// </remarks>
    private GroupBox BuildExclusionsGroup()
    {
        // The same row height and column width as the grouping box above, so the lists in the
        // two boxes are the same size whatever the DPI and the text size are.
        int row = Font.Height;
        int column = ColumnWidth;

        var explanation = new Label
        {
            Text = _text[StringId.ExclusionsNote],
            AutoSize = true,
            MaximumSize = new Size(column * 2, 0),
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(4, 0, 4, 6),
        };

        _excluded = new CheckedListBox
        {
            Height = row * 5,
            Width = column * 2,
            Margin = new Padding(4, 0, 4, 2),
            CheckOnClick = true,
            IntegralHeight = false,
        };
        _excluded.ItemCheck += OnExcludedChecked;

        _excludedName = new TextBox
        {
            Width = column,
            Margin = new Padding(0, 2, 8, 4),
        };

        // Enter adds the name rather than closing the dialog, which is what the Close button
        // being the accept button would otherwise make it do.
        _excludedName.KeyDown += OnExcludedNameKeyDown;

        _addExcluded = new Button
        {
            Text = _text[StringId.ExclusionsAdd],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0, 0, 4, 4),
        };
        _addExcluded.Click += (_, __) => OnAddExcluded();

        var addRow = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(4, 0, 4, 2),
        };
        addRow.Controls.Add(Caption(_text[StringId.ExclusionsAddCaption]));
        addRow.Controls.Add(_excludedName);
        addRow.Controls.Add(_addExcluded);

        var content = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(8, 4, 8, 4),
            Dock = DockStyle.Fill,    // below the caption; see BuildLanguageGroup
            WrapContents = false,
        };
        content.Controls.Add(explanation);
        content.Controls.Add(Caption(_text[StringId.ExclusionsCaption]));
        content.Controls.Add(_excluded);
        content.Controls.Add(addRow);

        var box = new GroupBox
        {
            Text = _text[StringId.ExclusionsGroup],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(12, 4, 12, 4),
        };
        box.Controls.Add(content);
        return box;
    }

    /// <remarks>
    /// The application is one file that the user copied into a folder of their own, so there is
    /// nothing else that would tell them a new version exists. The note says what the check does
    /// on the network, because a bar that had never spoken to anything now does.
    /// </remarks>
    /// <summary>
    /// The language box and the tab shortcuts box, side by side.
    /// </summary>
    /// <remarks>
    /// Side by side rather than one above the other, because each holds a single drop-down and
    /// is far narrower than the column. Stacked, the shortcuts box made the left column a box
    /// taller, and the dialog no longer fitted a 1080p screen without a scrollbar, which is what
    /// the two columns are there to prevent (#122). Here it costs width the column already had.
    /// </remarks>
    private FlowLayoutPanel BuildLanguageAndShortcutsRow()
    {
        GroupBox language = BuildLanguageGroup();
        GroupBox shortcuts = BuildShortcutsGroup();

        // The two boxes share the gap between them, and the shortcuts box takes the language
        // box's top margin so the two stand level.
        language.Margin = new Padding(language.Margin.Left, language.Margin.Top, 0, language.Margin.Bottom);
        shortcuts.Margin = new Padding(language.Margin.Left, language.Margin.Top,
            shortcuts.Margin.Right, language.Margin.Bottom);

        var row = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Margin = new Padding(0),
        };
        row.Controls.Add(language);
        row.Controls.Add(shortcuts);
        return row;
    }

    /// <remarks>
    /// A drop-down of fixed key sets rather than a field that captures a key: no combination is
    /// free of other applications, and choosing between a few named ones is a decision a person
    /// can make, where a typed one would need checking against everything it could break (#122).
    /// The key names are not translated; <see cref="TabShortcuts"/> says why.
    /// </remarks>
    private GroupBox BuildShortcutsGroup()
    {
        _shortcuts = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(4, 4, 4, 4),
        };

        foreach (TabShortcutKeys keys in TabShortcuts.Choices)
        {
            _shortcuts.Items.Add(keys == TabShortcutKeys.Off
                ? _text[StringId.ShortcutsOff]
                : TabShortcuts.Describe(keys));
        }

        // Wide enough for the longest entry, measured as the language list is.
        int widest = 0;
        foreach (object item in _shortcuts.Items)
            widest = Math.Max(widest, TextRenderer.MeasureText(item.ToString(), Font).Width);

        _shortcuts.Width = widest + Font.Height * 3;
        _shortcuts.SelectedIndexChanged += (_, __) => OnShortcutsChanged();

        var content = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(8, 4, 8, 4),
            Dock = DockStyle.Fill,    // below the caption; see BuildLanguageGroup
            WrapContents = false,
        };
        content.Controls.Add(_shortcuts);

        var box = new GroupBox
        {
            Text = _text[StringId.ShortcutsGroup],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(12, 4, 12, 4),
        };
        box.Controls.Add(content);
        return box;
    }

    private GroupBox BuildUpdatesGroup()
    {
        _checkForUpdates = new CheckBox
        {
            Text = _text[StringId.UpdatesEnable],
            AutoSize = true,
            Margin = new Padding(4, 4, 4, 2),
        };
        _checkForUpdates.CheckedChanged += (_, __) => OnUpdateCheckToggled();

        // The same width as the boxes with lists in them, so a note is never wider than one.
        int column = ColumnWidth;

        var explanation = new Label
        {
            Text = _text[StringId.UpdatesNote],
            AutoSize = true,
            MaximumSize = new Size(column * 2, 0),
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(22, 0, 4, 6),
        };

        var content = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(8, 4, 8, 4),
            Dock = DockStyle.Fill,    // below the caption; see BuildLanguageGroup
            WrapContents = false,
        };
        content.Controls.Add(_checkForUpdates);
        content.Controls.Add(explanation);

        var box = new GroupBox
        {
            Text = _text[StringId.UpdatesGroup],
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(12, 4, 12, 4),
        };
        box.Controls.Add(content);
        return box;
    }

    private static Label Caption(string text)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(0, 4, 8, 2),
        };
    }

    private void LoadFromSettings()
    {
        // Guarded, so setting the initial state does not count as a user change.
        _loading = true;
        _language.SelectedIndex = LanguageIndex();
        _standard.Checked = _settings.BarHeight == BarHeightMode.Standard;
        _compact.Checked = _settings.BarHeight == BarHeightMode.Compact;
        _followTaskbar.Checked = _settings.BarEdge == BarEdgeMode.FollowTaskbar;
        _edgeBottom.Checked = _settings.BarEdge == BarEdgeMode.Bottom;
        _edgeTop.Checked = _settings.BarEdge == BarEdgeMode.Top;
        _alwaysOnTop.Checked = _settings.AlwaysOnTop != false;
        _everyMonitor.Checked = _settings.Monitors == MonitorMode.EveryMonitor;
        _primaryMonitorOnly.Checked = _settings.Monitors == MonitorMode.PrimaryOnly;
        _followWindows.Checked = _settings.Colours == ColourMode.FollowWindows;
        _light.Checked = _settings.Colours == ColourMode.Light;
        _dark.Checked = _settings.Colours == ColourMode.Dark;
        _groupByApplication.Checked = _settings.GroupByApplication;
        _showWindowPreview.Checked = _settings.ShowWindowPreview;
        _shortcuts.SelectedIndex = Math.Max(0, IndexOf(TabShortcuts.Choices, _settings.TabShortcuts));
        _groupDetail.Enabled = _settings.GroupByApplication;

        // Null means the setting was never chosen, which is on. See AppSettings.
        _checkForUpdates.Checked = _settings.CheckForUpdates != false;
        _loading = false;

        ReloadGroups(_groups.SelectedIndex);
        ReloadPriority(_priority.SelectedIndex);
        ReloadExcluded();
    }

    /// <summary>
    /// Which entry of the language list the settings name. Zero is automatic, which is what an
    /// empty setting and a language that is no longer available both come to.
    /// </summary>
    private int LanguageIndex()
    {
        for (int i = 0; i < Languages.All.Count; i++)
        {
            if (string.Equals(Languages.All[i].Code, _settings.Language,
                    StringComparison.OrdinalIgnoreCase))
                return i + 1;
        }

        return 0;
    }

    private void OnLanguageChanged()
    {
        if (_loading) return;

        string language = _language.SelectedIndex <= 0
            ? Languages.Automatic
            : Languages.All[_language.SelectedIndex - 1].Code;

        if (string.Equals(language, _settings.Language, StringComparison.Ordinal)) return;

        _settings.Language = language;

        // The bar first, so that asking for the text again answers in the new language.
        _onChanged();

        // Rebuilding disposes the box this call came from, so it waits until the change has
        // finished being handled, as the tick in the application list does.
        BeginInvoke(new Action(Rebuild));
    }

    private static int IndexOf(IReadOnlyList<TabShortcutKeys> choices, TabShortcutKeys keys)
    {
        for (int i = 0; i < choices.Count; i++)
            if (choices[i] == keys) return i;
        return -1;
    }

    private void OnShortcutsChanged()
    {
        if (_loading) return;

        TabShortcutKeys keys = TabShortcuts.Choices[Math.Max(0, _shortcuts.SelectedIndex)];
        if (keys == _settings.TabShortcuts) return;

        _settings.TabShortcuts = keys;
        _onChanged();
    }

    private void OnHeightChanged()
    {
        if (_loading) return;

        // CheckedChanged fires twice per click, once for the button being cleared and once for
        // the one being set. Comparing against the stored value keeps this to a single update.
        BarHeightMode mode = _compact.Checked ? BarHeightMode.Compact : BarHeightMode.Standard;
        if (mode == _settings.BarHeight) return;

        _settings.BarHeight = mode;
        _onChanged();
    }

    private void OnEdgeChanged()
    {
        if (_loading) return;

        // As with the height above: CheckedChanged fires for the button being cleared as well as
        // the one being set, so the stored value decides whether anything happened.
        BarEdgeMode mode = _edgeBottom.Checked ? BarEdgeMode.Bottom
            : _edgeTop.Checked ? BarEdgeMode.Top
            : BarEdgeMode.FollowTaskbar;
        if (mode == _settings.BarEdge) return;

        _settings.BarEdge = mode;
        _onChanged();
    }

    private void OnAlwaysOnTopToggled()
    {
        if (_loading) return;

        _settings.AlwaysOnTop = _alwaysOnTop.Checked;
        _onChanged();
    }

    private void OnMonitorsChanged()
    {
        if (_loading) return;

        // As with the edge above: CheckedChanged fires for the button being cleared as well as
        // the one being set, so the stored value decides whether anything happened.
        MonitorMode mode = _primaryMonitorOnly.Checked
            ? MonitorMode.PrimaryOnly
            : MonitorMode.EveryMonitor;
        if (mode == _settings.Monitors) return;

        _settings.Monitors = mode;
        _onChanged();
    }

    private void OnColoursChanged()
    {
        if (_loading) return;

        // As with the height above: CheckedChanged fires for the button being cleared as well as
        // the one being set, so the stored value decides whether anything happened.
        ColourMode mode = _light.Checked ? ColourMode.Light
            : _dark.Checked ? ColourMode.Dark
            : ColourMode.FollowWindows;
        if (mode == _settings.Colours) return;

        _settings.Colours = mode;
        _onChanged();
    }

    // ---------------------------------------------------------------
    // Groups
    // ---------------------------------------------------------------

    /// <summary>
    /// Redraws both lists from the settings and reports the change.
    /// </summary>
    /// <remarks>
    /// Always from the settings rather than from what was just typed. Applying a change
    /// normalizes it - a name that was taken gets a number, an executable claimed twice is left
    /// in the first group - and the lists have to show what was kept, not what was asked for.
    /// </remarks>
    private void Apply(int selection)
    {
        _onChanged();
        ReloadGroups(selection);
    }

    private void ReloadGroups(int selection)
    {
        _loading = true;
        try
        {
            _groups.Items.Clear();
            foreach (AppGroup group in _settings.Groups) _groups.Items.Add(group.Name);

            if (_groups.Items.Count > 0)
            {
                if (selection < 0) selection = 0;
                if (selection >= _groups.Items.Count) selection = _groups.Items.Count - 1;
                _groups.SelectedIndex = selection;
            }
        }
        finally
        {
            _loading = false;
        }

        ReloadApplications();
    }

    /// <summary>
    /// Fills the application list with everything that has a window open, plus anything already
    /// named by a group, ticking the ones in the selected group.
    /// </summary>
    /// <remarks>
    /// An application named by a group but not running is still shown. Dropping it would leave
    /// the user unable to see, let alone undo, a choice they made when it was open.
    ///
    /// The list is emptied and filled again on every change, which sends it back to the top. The
    /// first line the user can see is put back afterwards: a tick halfway down a long list is
    /// followed by another one near it, and a list that jumped to the top each time would have to
    /// be scrolled back before every tick.
    /// </remarks>
    private void ReloadApplications()
    {
        AppGroup selected = SelectedGroup();
        int firstVisible = _applications.TopIndex;
        int highlighted = _applications.SelectedIndex;

        var names = new List<string>(_runningApplications() ?? new List<string>());
        var seen = new HashSet<string>(names, StringComparer.OrdinalIgnoreCase);

        foreach (AppGroup group in _settings.Groups)
        {
            foreach (string executable in group.Executables)
            {
                if (seen.Add(executable)) names.Add(executable);
            }
        }

        names.Sort(StringComparer.OrdinalIgnoreCase);

        _loading = true;
        try
        {
            _applications.Items.Clear();
            foreach (string name in names)
            {
                bool inGroup = selected != null
                               && selected.Executables.Contains(name, StringComparer.OrdinalIgnoreCase);
                _applications.Items.Add(name, inGroup);
            }

            _applications.Enabled = selected != null;
            _removeGroup.Enabled = selected != null;
            _groupName.Enabled = selected != null;
            _groupAccent.Enabled = selected != null;

            _groupName.Text = selected?.Name ?? string.Empty;
            _groupAccent.SelectedIndex = selected == null || selected.Accent < 0
                ? 0
                : selected.Accent + 1;

            // The list can be a line shorter or longer than it was, so both are clamped to what
            // it now holds. Highlighting first, because that scrolls of its own accord and would
            // otherwise undo the line put back below it.
            if (highlighted >= 0 && highlighted < _applications.Items.Count)
                _applications.SelectedIndex = highlighted;

            if (firstVisible > 0 && _applications.Items.Count > 0)
                _applications.TopIndex = Math.Min(firstVisible, _applications.Items.Count - 1);
        }
        finally
        {
            _loading = false;
        }
    }

    private AppGroup SelectedGroup()
    {
        int index = _groups.SelectedIndex;
        return index >= 0 && index < _settings.Groups.Count ? _settings.Groups[index] : null;
    }

    private void OnGroupingToggled()
    {
        if (_loading) return;

        _settings.GroupByApplication = _groupByApplication.Checked;
        _groupDetail.Enabled = _groupByApplication.Checked;
        _onChanged();
    }

    private void OnPreviewToggled()
    {
        if (_loading) return;

        _settings.ShowWindowPreview = _showWindowPreview.Checked;
        _onChanged();
    }

    private void OnUpdateCheckToggled()
    {
        if (_loading) return;

        _settings.CheckForUpdates = _checkForUpdates.Checked;
        _onChanged();
    }

    private void OnGroupSelected()
    {
        if (_loading) return;

        ReloadApplications();
    }

    // ---------------------------------------------------------------
    // Excluded applications
    // ---------------------------------------------------------------

    /// <summary>
    /// Fills the list with everything that has a window open, plus everything already excluded,
    /// ticking the ones that are.
    /// </summary>
    /// <remarks>
    /// The two sources are needed together. An application that is not running would otherwise
    /// have no line to untick, which would leave the user unable to undo the exclusion that
    /// closed it out; and one that is running but not excluded would have no line to tick.
    ///
    /// The line the list was scrolled to is put back afterwards, for the reason
    /// <see cref="ReloadApplications"/> gives: a list that jumped to the top after every tick
    /// would have to be scrolled back before the next one.
    /// </remarks>
    private void ReloadExcluded()
    {
        int firstVisible = _excluded.TopIndex;
        int highlighted = _excluded.SelectedIndex;

        var names = new List<string>(_runningApplications() ?? new List<string>());
        var seen = new HashSet<string>(names, StringComparer.OrdinalIgnoreCase);

        foreach (string name in _settings.ExcludedApplications)
        {
            if (seen.Add(name)) names.Add(name);
        }

        names.Sort(StringComparer.OrdinalIgnoreCase);

        _loading = true;
        try
        {
            _excluded.Items.Clear();
            foreach (string name in names)
            {
                bool excluded = _settings.ExcludedApplications
                    .Contains(name, StringComparer.OrdinalIgnoreCase);
                _excluded.Items.Add(name, excluded);
            }

            // Both clamped to what the list now holds; see ReloadApplications.
            if (highlighted >= 0 && highlighted < _excluded.Items.Count)
                _excluded.SelectedIndex = highlighted;

            if (firstVisible > 0 && _excluded.Items.Count > 0)
                _excluded.TopIndex = Math.Min(firstVisible, _excluded.Items.Count - 1);
        }
        finally
        {
            _loading = false;
        }
    }

    /// <summary>Reports the change and redraws the list from the settings that were kept.</summary>
    private void ApplyExclusions()
    {
        _onChanged();
        ReloadExcluded();
    }

    private void OnExcludedChecked(object sender, ItemCheckEventArgs e)
    {
        if (_loading) return;

        string name = TabGrouping.KeyFor(_excluded.Items[e.Index].ToString());
        if (name.Length == 0) return;

        if (e.NewValue == CheckState.Checked)
        {
            if (!_settings.ExcludedApplications.Contains(name, StringComparer.OrdinalIgnoreCase))
                _settings.ExcludedApplications.Add(name);
        }
        else
        {
            _settings.ExcludedApplications.RemoveAll(
                x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase));
        }

        // ItemCheck runs before the tick is drawn, so the reload has to wait for it to land.
        BeginInvoke(new Action(ApplyExclusions));
    }

    private void OnExcludedNameKeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;

        // Both, so that neither the dialog's accept button nor the beep that follows an
        // unhandled Enter in a text box gets the key.
        e.Handled = true;
        e.SuppressKeyPress = true;

        OnAddExcluded();
    }

    /// <summary>
    /// Excludes the application named in the box, for one that has no window open to tick.
    /// </summary>
    /// <remarks>
    /// A name with no extension is taken as an executable and given <c>.exe</c>. What the bar
    /// matches on is the file name of the executable, so "notepad" on its own would sit in the
    /// list matching nothing, and the user would have no way of telling why.
    /// </remarks>
    private void OnAddExcluded()
    {
        string name = TabGrouping.KeyFor(_excludedName.Text);
        if (name.Length == 0) return;

        if (name.IndexOf('.') < 0) name += ".exe";

        if (!_settings.ExcludedApplications.Contains(name, StringComparer.OrdinalIgnoreCase))
            _settings.ExcludedApplications.Add(name);

        _excludedName.Text = string.Empty;
        ApplyExclusions();
    }

    // ---------------------------------------------------------------
    // The order applications are given
    // ---------------------------------------------------------------

    /// <summary>
    /// Redraws the order from the settings and offers the applications that could join it.
    /// </summary>
    /// <remarks>
    /// From the settings rather than from what was just done, for the reason <see cref="Apply"/>
    /// gives: normalizing can drop a name or refuse a second copy of one, and the list has to
    /// show what was kept.
    /// </remarks>
    private void ReloadPriority(int selection)
    {
        _loading = true;
        try
        {
            _priority.Items.Clear();
            foreach (string name in _settings.ApplicationPriority) _priority.Items.Add(name);

            if (_priority.Items.Count > 0)
            {
                if (selection < 0) selection = 0;
                if (selection >= _priority.Items.Count) selection = _priority.Items.Count - 1;
                _priority.SelectedIndex = selection;
            }

            ReloadPriorityChoices();
        }
        finally
        {
            _loading = false;
        }

        // After the guard is lifted, and by hand: an empty list changes no selection, so nothing
        // would have raised this on its own, and the buttons would be left enabled over nothing.
        OnPrioritySelected();
    }

    /// <summary>
    /// Fills the drop-down with the applications that have a window open and are not in the
    /// order already.
    /// </summary>
    /// <remarks>
    /// Emptying the list empties the text with it, so what the user had typed is put back. They
    /// may be halfway through a name that is not running and cannot be offered, which is what
    /// the box can be typed into for.
    /// </remarks>
    private void ReloadPriorityChoices()
    {
        string typed = _priorityName.Text;

        _priorityName.Items.Clear();
        foreach (string name in _runningApplications() ?? new List<string>())
        {
            if (!_settings.ApplicationPriority.Contains(name, StringComparer.OrdinalIgnoreCase))
                _priorityName.Items.Add(name);
        }

        _priorityName.Text = typed;
    }

    /// <summary>Reports the change and redraws the order from the settings that were kept.</summary>
    private void ApplyPriority(int selection)
    {
        _onChanged();
        ReloadPriority(selection);
    }

    private void OnPrioritySelected()
    {
        int index = _priority.SelectedIndex;

        _priorityUp.Enabled = index > 0;
        _priorityDown.Enabled = index >= 0 && index < _priority.Items.Count - 1;
        _priorityRemove.Enabled = index >= 0;
    }

    /// <summary>Moves the selected application one place up or down the order.</summary>
    /// <remarks>
    /// The selection follows the application rather than staying where it was, so that pressing
    /// the same button again moves the same one. A list that kept the position would move a
    /// different application on every press.
    /// </remarks>
    private void OnPriorityMoved(int step)
    {
        List<string> priority = _settings.ApplicationPriority;

        int from = _priority.SelectedIndex;
        int to = from + step;

        if (from < 0 || from >= priority.Count) return;
        if (to < 0 || to >= priority.Count) return;

        string name = priority[from];
        priority.RemoveAt(from);
        priority.Insert(to, name);

        ApplyPriority(to);
    }

    private void OnRemovePriority()
    {
        int index = _priority.SelectedIndex;
        if (index < 0 || index >= _settings.ApplicationPriority.Count) return;

        _settings.ApplicationPriority.RemoveAt(index);

        // The same position rather than none, so a list being cleared from the middle can be
        // cleared with one button.
        ApplyPriority(index);
    }

    private void OnPriorityNameKeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;

        // Both, so that neither the dialog's accept button nor the beep that follows an
        // unhandled Enter in a combo box gets the key.
        e.Handled = true;
        e.SuppressKeyPress = true;

        OnAddPriority();
    }

    /// <summary>Puts the application named in the box at the end of the order.</summary>
    /// <remarks>
    /// At the end, which is the last of the applications the order names: adding one moves
    /// nothing that is already there, and Up carries it from where the user can see it landing.
    /// An application already in the order is not added twice; it is selected instead, which
    /// says where it already is.
    ///
    /// A name with no extension is taken as an executable and given <c>.exe</c>, for the reason
    /// <see cref="OnAddExcluded"/> gives.
    /// </remarks>
    private void OnAddPriority()
    {
        string name = TabGrouping.KeyFor(_priorityName.Text);
        if (name.Length == 0) return;

        if (name.IndexOf('.') < 0) name += ".exe";

        int at = _settings.ApplicationPriority.FindIndex(
            x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase));

        if (at < 0)
        {
            _settings.ApplicationPriority.Add(name);
            at = _settings.ApplicationPriority.Count - 1;
        }

        _priorityName.Text = string.Empty;
        ApplyPriority(at);
    }

    private void OnAddGroup()
    {
        _settings.Groups.Add(new AppGroup { Name = UnusedName() });

        Apply(_settings.Groups.Count - 1);
        _groupName.Focus();
    }

    private string UnusedName()
    {
        for (int n = 1; ; n++)
        {
            string candidate = _text.Format(StringId.GroupsDefaultName, n);
            bool taken = false;

            foreach (AppGroup group in _settings.Groups)
            {
                if (string.Equals(group.Name, candidate, StringComparison.OrdinalIgnoreCase))
                {
                    taken = true;
                    break;
                }
            }

            if (!taken) return candidate;
        }
    }

    private void OnRemoveGroup()
    {
        int index = _groups.SelectedIndex;
        if (index < 0 || index >= _settings.Groups.Count) return;

        _settings.Groups.RemoveAt(index);
        Apply(index);
    }

    private void OnApplicationChecked(object sender, ItemCheckEventArgs e)
    {
        if (_loading) return;

        AppGroup group = SelectedGroup();
        if (group == null) return;

        string name = TabGrouping.KeyFor(_applications.Items[e.Index].ToString());
        if (name.Length == 0) return;

        if (e.NewValue == CheckState.Checked)
        {
            // Only one group may claim an application, so it leaves whichever group has it.
            foreach (AppGroup other in _settings.Groups)
            {
                if (!ReferenceEquals(other, group))
                    other.Executables.RemoveAll(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase));
            }

            if (!group.Executables.Contains(name, StringComparer.OrdinalIgnoreCase))
                group.Executables.Add(name);
        }
        else
        {
            group.Executables.RemoveAll(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase));
        }

        // ItemCheck runs before the tick is drawn, so the reload has to wait for it to land.
        int selection = _groups.SelectedIndex;
        BeginInvoke(new Action(() => Apply(selection)));
    }

    private void OnGroupNameChanged()
    {
        if (_loading) return;

        AppGroup group = SelectedGroup();
        if (group == null) return;

        string name = _groupName.Text.Trim();
        if (name.Length == 0 || string.Equals(name, group.Name, StringComparison.Ordinal))
        {
            _groupName.Text = group.Name;
            return;
        }

        group.Name = name;
        Apply(_groups.SelectedIndex);
    }

    private void OnAccentChanged()
    {
        if (_loading) return;

        AppGroup group = SelectedGroup();
        if (group == null) return;

        int accent = _groupAccent.SelectedIndex - 1;   // the first entry is Automatic
        if (accent == group.Accent) return;

        group.Accent = accent;
        Apply(_groups.SelectedIndex);
    }

    /// <summary>
    /// Draws one entry of the colour list: a square of the colour, then its name.
    /// </summary>
    /// <remarks>
    /// The square is the light shade of the accent whatever the bar is set to; see
    /// <see cref="AccentPalette"/> for why. The bar draws the dark shade of the same hue when it
    /// is dark, and one name covers both.
    ///
    /// The first entry is Automatic, which stands for no colour and so is drawn without a square.
    /// The space is still left in front of its name, so the names line up.
    /// </remarks>
    private void OnDrawAccent(object sender, DrawItemEventArgs e)
    {
        e.DrawBackground();
        if (e.Index < 0 || e.Index >= _groupAccent.Items.Count) return;

        Font font = e.Font ?? this.Font;
        int size = Math.Max(6, Math.Min(e.Bounds.Height - 4, font.Height));
        var swatch = new Rectangle(
            e.Bounds.Left + 3, e.Bounds.Top + ((e.Bounds.Height - size) / 2), size, size);

        if (e.Index > 0)
        {
            using (var brush = new SolidBrush(AccentPalette.Swatch(e.Index - 1)))
                e.Graphics.FillRectangle(brush, swatch);

            // An outline, so a pale accent is still a square rather than a gap in the row.
            using var pen = new Pen(SystemColors.ControlDark);
            e.Graphics.DrawRectangle(pen, swatch);
        }

        // DrawItem is raised with the ordinary colours even when the box is disabled, which it is
        // until a group is selected, so the grey has to be chosen here.
        Color text = _groupAccent.Enabled ? e.ForeColor : SystemColors.GrayText;
        var name = new Rectangle(
            swatch.Right + 4, e.Bounds.Top,
            Math.Max(0, e.Bounds.Right - swatch.Right - 6), e.Bounds.Height);

        TextRenderer.DrawText(e.Graphics, _groupAccent.Items[e.Index].ToString(), font, name, text,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        e.DrawFocusRectangle();
    }
}
