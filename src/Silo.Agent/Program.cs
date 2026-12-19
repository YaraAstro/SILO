using System.Diagnostics;
using System.Runtime.InteropServices;
using Silo.Contracts;
using Silo.Windows;

namespace Silo.Agent;

internal static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        if (args is not (["--study"] or ["--study", "--slow"])) return 2;
        var status = new Channel(Request.Status);
        using var instance = status.Claim(out bool first);
        if (!first) return 0;
        using var lifetime = new CancellationTokenSource();
        using var tray = new Tray();
        _ = status.ListenAsync(async token =>
        {
            if (args.Length == 2)
            {
                Console.WriteLine("PENDING");
                try { await Task.Delay(4500, token); }
                catch (OperationCanceledException) when (token.IsCancellationRequested)
                {
                    Console.WriteLine("CANCELLED");
                    throw;
                }
            }
        }, lifetime.Token);
        Application.Run();
        lifetime.Cancel();
        return 0;
    }
}

// Invisible top-level window receives Explorer broadcasts and session end messages.
internal sealed class Tray : NativeWindow, IDisposable
{
    private const int Callback = 0x8001;
    private readonly int taskbarCreated = RegisterWindowMessage("TaskbarCreated");
    private readonly System.Windows.Forms.Timer retry = new() { Interval = 1000 };
    private IconData icon;

    public Tray()
    {
        CreateHandle(new CreateParams { Caption = "SILO Study tray", ExStyle = 0x80 });
        InitializeIcon();
    }

    private void ShowMenu()
    {
        var menu = CreatePopupMenu();
        if (menu == 0) return;
        try
        {
            const int disabled = 1, separator = 0x800, returnCommand = 0x100, rightButton = 2;
            AppendMenu(menu, 0, 1, "Open SILO");
            AppendMenu(menu, disabled, 2, "Sync now");
            AppendMenu(menu, disabled, 0, "Sync unavailable in this preview");
            AppendMenu(menu, separator, 0, "");
            AppendMenu(menu, 0, 3, "Exit background app");
            var point = Cursor.Position;
            SetForegroundWindow(Handle);
            int action = TrackPopupMenu(menu, returnCommand | rightButton, point.X, point.Y, 0, Handle, 0);
            if (action == 1) Open();
            const uint yesNoQuestionDefaultNo = 0x04 | 0x20 | 0x100;
            if (action == 3 && MessageBoxW(Handle, "Exiting pauses collection until the background app starts again. " +
                "Collection is already off in this preview.\n\nExit the background app?", "SILO",
                yesNoQuestionDefaultNo) == 6)
                Application.ExitThread();
        }
        finally { DestroyMenu(menu); }
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern int MessageBoxW(nint owner, string text, string title, uint flags);
    [DllImport("user32.dll")] private static extern nint CreatePopupMenu();
    [DllImport("user32.dll")] private static extern bool DestroyMenu(nint menu);
    [DllImport("user32.dll")] private static extern bool SetForegroundWindow(nint window);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool AppendMenu(nint menu, int flags, nuint id, string text);
    [DllImport("user32.dll")]
    private static extern int TrackPopupMenu(nint menu, int flags, int x, int y, int reserved, nint owner, nint rect);
    private void InitializeIcon()
    {
        icon = new IconData
        {
            Size = Marshal.SizeOf<IconData>(), Window = Handle, Id = 1, Flags = 7,
            Message = Callback, Icon = SystemIcons.Application.Handle, Tip = "SILO · Study laptop"
        };
        retry.Tick += (_, _) => Restore();
        Restore();
    }

    private void Restore()
    {
        retry.Enabled = !Shell_NotifyIcon(0, ref icon) && !Shell_NotifyIcon(1, ref icon);
        if (!retry.Enabled) Console.WriteLine("TRAY");
    }

    private async void Open()
    {
        try
        {
            await Task.Run(() =>
            {
                using var child = Process.Start(new ProcessStartInfo(
                    Path.Combine(AppContext.BaseDirectory, "Silo.Desktop.exe"), "--study") { UseShellExecute = false });
            });
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or IOException)
        {
            MessageBoxW(Handle, "Could not start the dashboard. Check the SILO installation.", "SILO", 0x10);
        }
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == taskbarCreated && taskbarCreated != 0) Restore();
        else if (m.Msg == Callback)
        {
            if (m.LParam == 0x203)
            {
                // Give the shortcut process the same foreground handoff as the popup menu.
                SetForegroundWindow(Handle);
                Open();
            }
            if (m.LParam == 0x205) ShowMenu();
        }
        else if (m.Msg == 0x11) m.Result = 1; // WM_QUERYENDSESSION
        else if (m.Msg == 0x16 && m.WParam != 0) Application.ExitThread();
        else base.WndProc(ref m);
    }

    public void Dispose()
    {
        retry.Dispose();
        Shell_NotifyIcon(2, ref icon);
        DestroyHandle();
    }

    // NOTIFYICONDATAW, x64 layout. Unused balloon and GUID fields are zeroed.
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Size = 976)]
    private struct IconData
    {
        public int Size;
        public nint Window;
        public int Id, Flags, Message;
        public nint Icon;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Tip;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern bool Shell_NotifyIcon(int command, ref IconData data);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int RegisterWindowMessage(string name);
}
