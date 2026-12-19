using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Silo.Windows;

internal static partial class Program
{
    // Only target windows owned by our fixture. No global input or desktop capture.
    static nint OwnedWindow(Process process, string type)
    {
        nint window = 0;
        while ((window = FindWindowEx(0, window, type, null)) != 0)
        {
            GetWindowThreadProcessId(window, out int pid);
            if (pid == process.Id && IsWindowVisible(window)) return window;
        }
        return 0;
    }

    static async Task<nint> WaitFor(Func<nint> probe, string label)
    {
        var clock = Stopwatch.StartNew();
        while (clock.Elapsed < Limit)
        {
            nint result = probe();
            if (result != 0) return result;
            await Task.Delay(30);
        }
        throw new InvalidOperationException($"Timed out waiting for {label}");
    }

    static async Task SelectMenu(Process agent, nint tray, bool exit)
    {
        GetWindowThreadProcessId(tray, out int pid);
        Check(pid == agent.Id && !agent.HasExited, "fixture tray owner");
        Check(PostMessage(tray, 0x8001, 1, 0x205), "tray right-click callback");
        var popup = await WaitFor(() => OwnedWindow(agent, "#32768"), "tray menu");
        var menu = SendMessage(popup, 0x1E1, 0, 0); // MN_GETHMENU
        Check(menu != 0, "menu handle");
        foreach (var (id, caption) in new[] { (1, "Open SILO"), (2, "Sync now"), (3, "Exit background app") })
        {
            var text = new StringBuilder(80);
            Check(GetMenuString(menu, id, text, text.Capacity, 0) > 0 && text.ToString() == caption, caption);
            Check(((GetMenuState(menu, id, 0) & 3) != 0) == (id == 2), $"disabled state for {caption}");
        }
        // Select the first or last item, then Return in the agent's modal menu loop.
        if ((GetMenuState(menu, exit ? 3 : 1, 0) & 0x80) == 0)
            Check(PostMessage(tray, 0x100, exit ? 0x26 : 0x28, 1), "move selection");
        await WaitFor(() => (GetMenuState(menu, exit ? 3 : 1, 0) & 0x80) != 0 ? 1 : 0, "menu selection");
        Check(PostMessage(tray, 0x100, 13, 1), "select item");
        await WaitFor(() => OwnedWindow(agent, "#32768") == 0 ? 1 : 0, "menu close");
    }

    static async Task MenuChecks(Process agent, nint tray)
    {
        await SelectMenu(agent, tray, false);
        var window = await WaitFor(() => FindWindow(null, "SILO | My day"), "Open SILO");
        GetWindowThreadProcessId(window, out int pid);
        var dashboard = Process.GetProcessById(pid);
        Check(dashboard.MainModule?.FileName == Path.GetFullPath("artifacts/shell/Release/net10.0-windows/Silo.Desktop.exe"),
            "fixture desktop owner");
        Children.Add(dashboard);
        Check(Count(Desktop) == 1, "one desktop via menu");
        ShowWindow(window, 6);
        await SelectMenu(agent, tray, false);
        await WaitFor(() => !IsIconic(window) && GetForegroundWindow() == window && Count(Desktop) == 1 ? window : 0,
            "repeat Open SILO focus");
        Check(dashboard.CloseMainWindow(), "tray dashboard close");
        await Exit(dashboard);
        Console.WriteLine("Open SILO opened and refocused My day, Sync now disabled");
        foreach (bool confirm in new[] { false, true })
        {
            await SelectMenu(agent, tray, true);
            var dialog = await WaitFor(() => OwnedWindow(agent, "#32770"), "exit confirmation");
            Check(FindWindowEx(dialog, 0, "Static", "Exiting pauses collection until the background app starts again. " +
                "Collection is already off in this preview.\n\nExit the background app?") != 0, "pause explanation");
            var button = GetDlgItem(dialog, confirm ? 6 : 7);
            Check(button != 0 && PostMessage(button, 0xF5, 0, 0), "exit confirmation button");
            if (!confirm)
            {
                await WaitFor(() => OwnedWindow(agent, "#32770") == 0 ? 1 : 0, "dismissal");
                Check(!agent.HasExited && await Status.SendAsync(default), "cancel keeps agent running");
            }
        }
        await Exit(agent);
        Check(Count(Agent) == 0, "confirmed exit");
        Console.WriteLine("Exit warning verified, No kept agent responsive, Yes exited");
    }

    static void RejectAnonymous(Channel channel)
    {
        // Windows supplies the anonymous token. Keep this scope synchronous and thread-local.
        using var client = new System.IO.Pipes.NamedPipeClientStream(".", channel.Name);
        Check(ImpersonateAnonymousToken(GetCurrentThread()), "anonymous test token");
        try
        {
            client.Connect(1500);
            throw new InvalidOperationException("anonymous pipe connection accepted");
        }
        catch (UnauthorizedAccessException) { }
        finally
        {
            if (!RevertToSelf()) Environment.FailFast("Unable to restore test identity");
        }
        Console.WriteLine("Anonymous Windows token denied on live pipe");
    }

    [DllImport("kernel32.dll")] static extern nint GetCurrentThread();
    [DllImport("advapi32.dll")] static extern bool ImpersonateAnonymousToken(nint thread);
    [DllImport("advapi32.dll")] static extern bool RevertToSelf();
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern nint FindWindowEx(nint parent, nint after, string type, string? title);
    [DllImport("user32.dll")] static extern int GetWindowThreadProcessId(nint window, out int pid);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(nint window);
    [DllImport("user32.dll")] static extern bool PostMessage(nint window, int message, nint w, nint l);
    [DllImport("user32.dll")] static extern int GetMenuState(nint menu, int id, int flags);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetMenuString(nint menu, int id, StringBuilder text, int size, int flags);
    [DllImport("user32.dll")] static extern nint GetDlgItem(nint dialog, int id);
}
