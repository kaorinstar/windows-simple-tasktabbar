using System.Windows.Forms;
using WindowsSimpleTaskTabBar.Core.Shortcuts;
using WindowsSimpleTaskTabBar.Interop;

namespace WindowsSimpleTaskTabBar.Services;

/// <summary>
/// Holds the keyboard shortcuts that switch to a numbered tab, and reports each press.
/// </summary>
/// <remarks>
/// A hot key belongs to a window, and there is one set of shortcuts for the whole application, so
/// they belong to a window of their own rather than to a bar: a bar comes and goes with its
/// monitor, and the shortcuts would go with it. The window is message-only, so it is never shown
/// and never listed anywhere.
///
/// A window rather than the thread, because a message posted to the thread is dropped while a
/// modal loop - a message box, a menu - is running, and a message to a window is not.
/// </remarks>
internal sealed class TabHotkeys : NativeWindow, IDisposable
{
    /// <summary>The parent that makes a window message-only.</summary>
    private static readonly IntPtr HwndMessage = new IntPtr(-3);

    private readonly Action<int> _pressed;
    private readonly List<int> _registered = new();

    /// <param name="pressed">Called with the tab number, from 1, when its shortcut is pressed.</param>
    public TabHotkeys(Action<int> pressed)
    {
        _pressed = pressed;
        CreateHandle(new CreateParams { Parent = HwndMessage });
    }

    /// <summary>
    /// Releases whatever is held and takes the combinations of <paramref name="keys"/> instead.
    /// </summary>
    /// <returns>
    /// The names of the combinations that could not be taken, because another application holds
    /// them. The others are registered and work.
    /// </returns>
    public List<string> Register(TabShortcutKeys keys)
    {
        UnregisterAll();

        var failed = new List<string>();
        foreach (HotkeyCombination combination in TabShortcuts.Combinations(keys))
        {
            // The tab number is the identifier, which keeps it inside the range an application
            // may use (0x0000 to 0xBFFF) and makes WM_HOTKEY carry the number itself.
            if (NativeMethods.RegisterHotKey(Handle, combination.Number,
                    (uint)combination.Modifiers, (uint)combination.VirtualKey))
                _registered.Add(combination.Number);
            else
                failed.Add(combination.Name);
        }

        return failed;
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == NativeMethods.WM_HOTKEY)
        {
            _pressed((int)m.WParam);
            return;
        }

        base.WndProc(ref m);
    }

    private void UnregisterAll()
    {
        foreach (int id in _registered)
            NativeMethods.UnregisterHotKey(Handle, id);
        _registered.Clear();
    }

    /// <summary>
    /// Gives every combination back to the other applications, as the bar exits rather than
    /// whenever Windows clears up after the process.
    /// </summary>
    public void Dispose()
    {
        if (Handle == IntPtr.Zero) return;

        UnregisterAll();
        DestroyHandle();
    }
}
