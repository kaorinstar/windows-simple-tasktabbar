using System.Collections.Generic;

namespace WindowsSimpleTaskTabBar.Core.Shortcuts;

/// <summary>
/// Which set of keys switches to a numbered tab.
/// </summary>
/// <remarks>
/// A fixed list rather than a key typed by the user, because no combination is free: every one of
/// them is taken away from every other application for as long as the bar runs, and each of these
/// collides with something somebody uses. Which collision a user can live with is theirs to choose,
/// so the choice is offered and nothing is registered until it is made (#122).
/// </remarks>
public enum TabShortcutKeys
{
    /// <summary>
    /// No shortcut and no number on the tabs. Zero, so a settings file written before this
    /// setting existed reads as off.
    /// </summary>
    Off = 0,

    /// <summary>Ctrl+F1 to Ctrl+F9. Word uses some of these, and Chrome uses Ctrl+F4.</summary>
    ControlFunction = 1,

    /// <summary>Ctrl+Alt+F1 to Ctrl+Alt+F9.</summary>
    ControlAltFunction = 2,

    /// <summary>Alt+1 to Alt+9, on the number row.</summary>
    AltDigit = 3,
}

/// <summary>
/// The modifier keys of a hot key, with the values <c>RegisterHotKey</c> takes in its
/// <c>fsModifiers</c> argument.
/// </summary>
[System.Flags]
public enum HotkeyModifiers
{
    None = 0,
    Alt = 0x0001,
    Control = 0x0002,
    Shift = 0x0004,
    Windows = 0x0008,

    /// <summary>One notification per press, however long the key is held.</summary>
    NoRepeat = 0x4000,
}

/// <summary>One combination to register, and the tab number it stands for.</summary>
public sealed class HotkeyCombination
{
    public HotkeyCombination(int number, HotkeyModifiers modifiers, int virtualKey, string name)
    {
        Number = number;
        Modifiers = modifiers;
        VirtualKey = virtualKey;
        Name = name;
    }

    /// <summary>The number drawn on the tab, from 1.</summary>
    public int Number { get; }

    public HotkeyModifiers Modifiers { get; }

    /// <summary>The virtual-key code of the key pressed with the modifiers.</summary>
    public int VirtualKey { get; }

    /// <summary>The combination as a person would write it, for example <c>Ctrl+F1</c>.</summary>
    public string Name { get; }
}

/// <summary>
/// The keyboard shortcuts that switch to a tab by the number drawn on it.
/// This type has no UI and no Windows API dependency, so it can be unit tested on any platform.
/// </summary>
/// <remarks>
/// A number is a position in the row, counted from the left, and it is drawn on the tab so the
/// user can see which window a key reaches before pressing it. Positions shift as windows open
/// and close, which is why the number is drawn rather than remembered.
///
/// The key names are written in English, as Windows' own documentation writes them, rather than
/// translated: they are the letters printed on most keyboards, and a name read from the keyboard
/// layout would follow the layout rather than the language the interface is set to.
/// </remarks>
public static class TabShortcuts
{
    /// <summary>How many tabs a key set reaches. The tenth tab and later carry no number.</summary>
    public const int Count = 9;

    private const int VkF1 = 0x70;

    /// <summary>The choices offered, in the order the settings dialog lists them.</summary>
    public static readonly IReadOnlyList<TabShortcutKeys> Choices = new[]
    {
        TabShortcutKeys.Off,
        TabShortcutKeys.ControlFunction,
        TabShortcutKeys.ControlAltFunction,
        TabShortcutKeys.AltDigit,
    };

    public static bool IsKnown(TabShortcutKeys keys)
    {
        return keys == TabShortcutKeys.Off
               || keys == TabShortcutKeys.ControlFunction
               || keys == TabShortcutKeys.ControlAltFunction
               || keys == TabShortcutKeys.AltDigit;
    }

    /// <summary>
    /// The combinations a key set registers, one per tab number, or none for
    /// <see cref="TabShortcutKeys.Off"/> and for a value this version does not know.
    /// </summary>
    /// <remarks>
    /// Never Ctrl+Alt with a digit: Windows treats AltGr as Ctrl+Alt, so registering that would
    /// stop AltGr typing a character on German, French and similar layouts (VkKeyScanEx: "the
    /// right-hand ALT key is converted internally into CTRL+ALT"). Never F12, which is reserved
    /// for the debugger, and never the Windows key, which is reserved for the system
    /// (RegisterHotKey). Alt+digit uses the number row; Alt with a keypad digit types a character
    /// by its code and is left alone.
    /// </remarks>
    public static IReadOnlyList<HotkeyCombination> Combinations(TabShortcutKeys keys)
    {
        var result = new List<HotkeyCombination>();

        HotkeyModifiers modifiers;
        string prefix;
        bool functionKeys;

        switch (keys)
        {
            case TabShortcutKeys.ControlFunction:
                modifiers = HotkeyModifiers.Control;
                prefix = "Ctrl+";
                functionKeys = true;
                break;
            case TabShortcutKeys.ControlAltFunction:
                modifiers = HotkeyModifiers.Control | HotkeyModifiers.Alt;
                prefix = "Ctrl+Alt+";
                functionKeys = true;
                break;
            case TabShortcutKeys.AltDigit:
                modifiers = HotkeyModifiers.Alt;
                prefix = "Alt+";
                functionKeys = false;
                break;
            default:
                return result;
        }

        for (int number = 1; number <= Count; number++)
        {
            int key = functionKeys ? VkF1 + number - 1 : '0' + number;
            string name = prefix + (functionKeys ? "F" + number : number.ToString());
            result.Add(new HotkeyCombination(number, modifiers | HotkeyModifiers.NoRepeat, key, name));
        }

        return result;
    }

    /// <summary>
    /// The range a key set covers, for the settings dialog, for example <c>Ctrl+F1 - F9</c>.
    /// Empty for <see cref="TabShortcutKeys.Off"/>, which the dialog names in its own language.
    /// </summary>
    public static string Describe(TabShortcutKeys keys)
    {
        IReadOnlyList<HotkeyCombination> combinations = Combinations(keys);
        if (combinations.Count == 0) return string.Empty;

        string last = combinations[combinations.Count - 1].Name;
        return combinations[0].Name + " - " + last.Substring(last.LastIndexOf('+') + 1);
    }

    /// <summary>
    /// The number drawn on the tab at <paramref name="index"/> in the row, or 0 when it carries
    /// none: shortcuts are off, or no key reaches that far.
    /// </summary>
    public static int NumberAt(TabShortcutKeys keys, int index)
    {
        if (keys == TabShortcutKeys.Off || !IsKnown(keys)) return 0;
        return index >= 0 && index < Count ? index + 1 : 0;
    }

    /// <summary>
    /// The position in the row a tab number selects, or -1 for a number no key stands for.
    /// </summary>
    public static int IndexFor(int number)
    {
        return number >= 1 && number <= Count ? number - 1 : -1;
    }
}
