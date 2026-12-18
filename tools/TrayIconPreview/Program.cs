// Shows removable-media.svg (pre-rendered to .ico) as a tray icon so it can be
// compared against the real system tray glyphs. Follows the taskbar theme.
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace TrayIconPreview;

internal static class Program
{
    private const int SM_CXSMICON = 49;

    [DllImport("user32.dll")]
    private static extern int GetSystemMetricsForDpi(int nIndex, uint dpi);

    [DllImport("user32.dll")]
    private static extern uint GetDpiForSystem();

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var tray = new NotifyIcon
        {
            Text = "Removable media (icon preview)",
            Icon = LoadThemedIcon(),
            Visible = true,
            ContextMenuStrip = new ContextMenuStrip(),
        };
        tray.ContextMenuStrip.Items.Add("Exit", null, (_, _) => Application.ExitThread());

        SystemEvents.UserPreferenceChanged += (_, e) =>
        {
            if (e.Category == UserPreferenceCategory.General)
            {
                tray.Icon = LoadThemedIcon();
            }
        };

        Application.Run();
        tray.Visible = false;
    }

    private static Icon LoadThemedIcon()
    {
        var light = Registry.GetValue(
            @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
            "SystemUsesLightTheme",
            0) is int v && v != 0;
        var file = Path.Combine(AppContext.BaseDirectory, $"removable-media-{(light ? "light" : "dark")}.ico");
        var size = GetSystemMetricsForDpi(SM_CXSMICON, GetDpiForSystem());
        return new Icon(file, size, size);
    }
}
