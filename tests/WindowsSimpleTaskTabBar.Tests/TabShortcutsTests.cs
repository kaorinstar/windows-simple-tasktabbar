using System.Linq;
using WindowsSimpleTaskTabBar.Core.Layout;
using WindowsSimpleTaskTabBar.Core.Settings;
using WindowsSimpleTaskTabBar.Core.Shortcuts;
using Xunit;

namespace WindowsSimpleTaskTabBar.Tests;

public class TabShortcutsTests
{
    private const int VkF12 = 0x7B;

    public static TheoryData<TabShortcutKeys> KeySets()
    {
        var data = new TheoryData<TabShortcutKeys>();
        foreach (TabShortcutKeys keys in TabShortcuts.Choices)
            if (keys != TabShortcutKeys.Off) data.Add(keys);
        return data;
    }

    [Fact]
    public void OffIsTheFirstChoice()
    {
        // The drop-down lists the choices in this order, and Off is the default.
        Assert.Equal(TabShortcutKeys.Off, TabShortcuts.Choices[0]);
    }

    [Fact]
    public void OffRegistersNothing()
    {
        Assert.Empty(TabShortcuts.Combinations(TabShortcutKeys.Off));
    }

    [Fact]
    public void AnUnknownKeySetRegistersNothing()
    {
        Assert.Empty(TabShortcuts.Combinations((TabShortcutKeys)99));
    }

    [Theory]
    [MemberData(nameof(KeySets))]
    public void EveryKeySetCoversTheFirstNineTabs(TabShortcutKeys keys)
    {
        var combinations = TabShortcuts.Combinations(keys);

        Assert.Equal(TabShortcuts.Count, combinations.Count);
        Assert.Equal(Enumerable.Range(1, 9), combinations.Select(c => c.Number));
    }

    [Theory]
    [MemberData(nameof(KeySets))]
    public void NoKeySetTakesF12OrTheWindowsKey(TabShortcutKeys keys)
    {
        // F12 is reserved for the debugger, and the Windows key for the system (RegisterHotKey).
        foreach (HotkeyCombination combination in TabShortcuts.Combinations(keys))
        {
            Assert.NotEqual(VkF12, combination.VirtualKey);
            Assert.Equal(HotkeyModifiers.None, combination.Modifiers & HotkeyModifiers.Windows);
        }
    }

    [Theory]
    [MemberData(nameof(KeySets))]
    public void EveryKeySetHoldsBackTheAutoRepeat(TabShortcutKeys keys)
    {
        // A held key would otherwise toggle the window between the front and minimized.
        foreach (HotkeyCombination combination in TabShortcuts.Combinations(keys))
            Assert.Equal(HotkeyModifiers.NoRepeat, combination.Modifiers & HotkeyModifiers.NoRepeat);
    }

    [Theory]
    [MemberData(nameof(KeySets))]
    public void NoKeySetUsesControlAltWithADigit(TabShortcutKeys keys)
    {
        // AltGr is Ctrl+Alt to Windows, so Ctrl+Alt+digit would stop AltGr typing a character.
        const HotkeyModifiers controlAlt = HotkeyModifiers.Control | HotkeyModifiers.Alt;
        foreach (HotkeyCombination combination in TabShortcuts.Combinations(keys))
        {
            bool digit = combination.VirtualKey >= '1' && combination.VirtualKey <= '9';
            Assert.False(digit && (combination.Modifiers & controlAlt) == controlAlt);
        }
    }

    [Fact]
    public void ControlFunctionKeysAreCtrlF1ToF9()
    {
        var combinations = TabShortcuts.Combinations(TabShortcutKeys.ControlFunction);

        Assert.Equal(0x70, combinations[0].VirtualKey);   // F1
        Assert.Equal(0x78, combinations[8].VirtualKey);   // F9
        Assert.Equal(HotkeyModifiers.Control | HotkeyModifiers.NoRepeat, combinations[0].Modifiers);
        Assert.Equal("Ctrl+F1", combinations[0].Name);
        Assert.Equal("Ctrl+F9", combinations[8].Name);
    }

    [Fact]
    public void AltDigitsAreTheNumberRowRatherThanTheKeypad()
    {
        // Alt with a keypad digit types a character by its code, so the keypad is left alone.
        var combinations = TabShortcuts.Combinations(TabShortcutKeys.AltDigit);

        Assert.Equal('1', combinations[0].VirtualKey);
        Assert.Equal('9', combinations[8].VirtualKey);
        Assert.Equal("Alt+1", combinations[0].Name);
    }

    [Fact]
    public void ControlAltFunctionKeysAreNamed()
    {
        var combinations = TabShortcuts.Combinations(TabShortcutKeys.ControlAltFunction);

        Assert.Equal("Ctrl+Alt+F3", combinations[2].Name);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(8, 9)]
    [InlineData(9, 0)]
    [InlineData(40, 0)]
    [InlineData(-1, 0)]
    public void ATabIsNumberedByItsPosition(int index, int number)
    {
        Assert.Equal(number, TabShortcuts.NumberAt(TabShortcutKeys.ControlFunction, index));
    }

    [Fact]
    public void NoTabIsNumberedWhileShortcutsAreOff()
    {
        Assert.Equal(0, TabShortcuts.NumberAt(TabShortcutKeys.Off, 0));
    }

    [Fact]
    public void ANumberSelectsTheTabAtThatPosition()
    {
        Assert.Equal(0, TabShortcuts.IndexFor(1));
        Assert.Equal(8, TabShortcuts.IndexFor(9));
        Assert.Equal(-1, TabShortcuts.IndexFor(0));
        Assert.Equal(-1, TabShortcuts.IndexFor(10));
    }

    [Theory]
    [MemberData(nameof(KeySets))]
    public void EveryKeySetDescribesItsRange(TabShortcutKeys keys)
    {
        string description = TabShortcuts.Describe(keys);

        Assert.StartsWith(TabShortcuts.Combinations(keys)[0].Name, description);
        Assert.EndsWith(TabShortcuts.Combinations(keys)[8].Name.Split('+').Last(), description);
    }

    [Fact]
    public void ANumberedTabIsAllowedTheRoomForItsNumber()
    {
        BarMetrics metrics = BarMetrics.For(AppSettings.HeightInPixels(BarHeightMode.Standard), 1f);

        Assert.True(metrics.ShortcutNumberWidth > 0);
        Assert.Equal(metrics.TabMinWidth + metrics.ShortcutNumberWidth + metrics.SmallGap,
            metrics.TabMinWidthWithShortcut);
    }
}
