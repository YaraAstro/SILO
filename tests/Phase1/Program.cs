using System.Diagnostics;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Security.AccessControl;
using Silo.Contracts;
using Silo.Windows;

internal static partial class Program
{
    const string Agent = "Silo.Agent", Desktop = "Silo.Desktop";
    static readonly List<Process> Children = [];
    static readonly TimeSpan Limit = TimeSpan.FromSeconds(12);
    static readonly Channel Status = new(Request.Status);

    static void Check(bool ok, string label)
    {
        if (!ok) throw new InvalidOperationException(label);
    }

    static Process Start(string name, string args = "")
    {
        var path = Path.GetFullPath($"artifacts/shell/Release/net10.0-windows/{name}.exe");
        var process = Process.Start(new ProcessStartInfo(path, args)
            { UseShellExecute = false, RedirectStandardOutput = true })!;
        Children.Add(process);
        return process;
    }

    static int Count(string name)
    {
        var processes = Process.GetProcessesByName(name);
        foreach (var p in processes) p.Dispose();
        return processes.Length;
    }

    static async Task Expect(Process p, string expected)
    {
        var line = await p.StandardOutput.ReadLineAsync().WaitAsync(Limit);
        Check(line == expected, $"Expected {expected}, got {line ?? "EOF"}");
    }

    static async Task Exit(Process p, int code = 0)
    {
        await p.WaitForExitAsync().WaitAsync(Limit);
        Check(p.ExitCode == code, $"unexpected exit {p.ExitCode}");
    }

    static async Task Cycle(bool study, Process? agent = null)
    {
        var watch = Stopwatch.StartNew();
        var p = Start(Desktop, study ? "--study" : "");
        await Expect(p, study ? "READY My day" : "READY Welcome");
        long launch = watch.ElapsedMilliseconds;
        if (study) await Expect(agent!, "PENDING");
        watch.Restart();
        Check(p.CloseMainWindow(), "close request");
        await Exit(p);
        var close = watch.Elapsed;
        if (study) await Expect(agent!, "CANCELLED");
        int agents = Count(Agent), windows = Count(Desktop);
        Console.WriteLine($"{(study ? "Study" : "Welcome")} render={launch} close={close.TotalMilliseconds:F1} ms agent={agents} desktop={windows}");
        Check(agents == (study ? 1 : 0) && windows == 0 && agent?.HasExited != true, "process count");
        Check(close <= TimeSpan.FromSeconds(1), "close deadline");
    }

    static async Task Reject(byte[] bytes)
    {
        using var timeout = new CancellationTokenSource(Limit);
        using var client = new NamedPipeClientStream(".", Status.Name, PipeDirection.InOut, PipeOptions.Asynchronous);
        await client.ConnectAsync(timeout.Token);
        await client.WriteAsync(bytes, timeout.Token);
        byte[] answer = new byte[1];
        Check(await client.ReadAsync(answer, timeout.Token) == 1 && answer[0] == (byte)Reply.Rejected, "invalid request");
    }

    static async Task Access()
    {
        // A separate instance below uses the same factory with a different allowed principal.
        var name = $"Silo.test.{Guid.NewGuid():N}";
        using var server = Channel.Create(name, new SecurityIdentifier(WellKnownSidType.NullSid, null));
        var rules = server.GetAccessControl().GetAccessRules(true, false, typeof(SecurityIdentifier));
        var network = new SecurityIdentifier(WellKnownSidType.NetworkSid, null);
        Check(rules.OfType<PipeAccessRule>().Any(rule => rule.AccessControlType == AccessControlType.Deny &&
            rule.IdentityReference.Equals(network) && rule.PipeAccessRights.HasFlag(PipeAccessRights.ReadWrite)),
            "network ACL");
        Console.WriteLine("Network SID read/write deny verified on Windows pipe");
        using var client = new NamedPipeClientStream(".", name);
        try { client.Connect(1000); throw new InvalidOperationException("ACL bypass"); }
        catch (UnauthorizedAccessException) { Console.WriteLine("Different allowed SID: access denied"); }
        await Reject([255]);
        await Reject([(byte)Request.Activate]);
        await Reject([(byte)Request.Status, 0]);
        await Reject([(byte)Request.Status, .. new byte[255]]);
        Check(await Status.SendAsync(default), "valid status");
        Console.WriteLine("Unknown, wrong endpoint, 2 and 256 bytes rejected; status accepted");
    }

    static async Task Run()
    {
        Check(Count(Agent) == 0 && Count(Desktop) == 0, "Exit existing SILO apps before testing");
        await Exit(Start(Agent), 2);
        await Cycle(false);
        var race = Enumerable.Range(0, 4).Select(_ => Start(Agent, "--study")).ToArray();
        var starts = await Task.WhenAll(race.Select(p => p.StandardOutput.ReadLineAsync().WaitAsync(Limit)));
        Check(starts.Count(s => s == "TRAY") == 1, "single tray");
        await Task.WhenAll(race.Where((_, i) => starts[i] == null).Select(p => Exit(p)));
        var agent = race.Single(p => !p.HasExited);
        Check(Count(Agent) == 1 && agent.MainWindowHandle == 0, "quiet startup");
        var tray = FindWindow(null, "SILO Study tray");
        Check(tray != 0, "tray window");
        await Access();
        RejectAnonymous(Status);
        var icon = new IconData { Size = 976, Window = tray, Id = 1 };
        Check(Shell_NotifyIcon(2, ref icon), "remove fixture tray icon");
        SendMessage(tray, RegisterWindowMessage("TaskbarCreated"), 0, 0);
        await Expect(agent, "TRAY");
        Console.WriteLine("4 starts -> 1 hidden agent, simulated Explorer broadcast handled");

        var cold = Enumerable.Range(0, 4).Select(_ => Start(Desktop, "--study")).ToArray();
        var renders = await Task.WhenAll(cold.Select(p => p.StandardOutput.ReadLineAsync().WaitAsync(Limit)));
        Check(renders.Count(s => s == "READY My day") == 1, "single cold dashboard");
        await Task.WhenAll(cold.Where((_, i) => renders[i] == null).Select(p => Exit(p)));
        var primary = cold.Single(p => !p.HasExited);
        Console.WriteLine("4 simultaneous cold launches rendered one dashboard");
        RejectAnonymous(new Channel(Request.Activate));
        var window = primary.MainWindowHandle;
        Check(window != 0, "dashboard handle");
        Console.WriteLine($"Dashboard foreground before minimize: {GetForegroundWindow() == window}");
        ShowWindow(window, 6);
        var duplicates = Enumerable.Range(0, 4).Select(_ => Start(Desktop, "--study")).ToArray();
        await Task.WhenAll(duplicates.Select(p => Exit(p)));
        Check(!IsIconic(window) && Count(Desktop) == 1, "shortcut restore");
        Console.WriteLine($"Dashboard foreground before minimize: {GetForegroundWindow() == window}");
        ShowWindow(window, 6);
        var shortcut = LaunchShortcut("Dashboard");
        await Exit(shortcut);
        Check(!IsIconic(window) && Count(Desktop) == 1, "shortcut");
        Console.WriteLine($"Dashboard foreground before minimize: {GetForegroundWindow() == window}");
        ShowWindow(window, 6);
        SendMessage(tray, 0x8001, 1, 0x203);
        await Task.Delay(750);
        Console.WriteLine($"Tray restored={!IsIconic(window)}, foreground={GetForegroundWindow() == window}, desktops={Count(Desktop)}");
        await WaitFor(() => !IsIconic(window) && GetForegroundWindow() == window && Count(Desktop) == 1 ? window : 0,
            "tray activation of the original dashboard");
        primary.Refresh();
        Check(window == primary.MainWindowHandle && GetForegroundWindow() == window, "same foreground window");
        Console.WriteLine($"4 duplicate launches, .lnk and tray callback restored original HWND, foreground={GetForegroundWindow() == window}");
        await End(agent, tray, unchecked((int)0x80000000), primary);

        agent = Start(Agent, "--study --slow");
        await Expect(agent, "TRAY");
        for (int i = 0; i < 10; i++) await Cycle(true, agent);
        var pending = Start(Desktop, "--study");
        await Expect(pending, "READY My day");
        await Expect(agent, "PENDING");
        await End(agent, FindWindow(null, "SILO Study tray"), 0, pending);
        await Cycle(false);
        await TestMenu();
    }

    static async Task TestMenu()
    {
        var startup = LaunchShortcut("Startup");
        using var wait = new CancellationTokenSource(Limit);
        while (FindWindow(null, "SILO Study tray") == 0) await Task.Delay(50, wait.Token);
        Check(Count(Agent) == 1 && startup.MainWindowHandle == 0 && Count(Desktop) == 0, "startup shortcut");
        await MenuChecks(startup, FindWindow(null, "SILO Study tray"));
        Console.WriteLine("Staged startup shortcut opened one quiet agent");
    }

    static Process LaunchShortcut(string role)
    {
        var path = Path.GetFullPath($"artifacts/shell/Release/net10.0-windows/SILO Study {role}.lnk");
        var process = Process.Start(new ProcessStartInfo(path) { UseShellExecute = true })!;
        Children.Add(process);
        return process;
    }

    [StructLayout(LayoutKind.Sequential, Size = 976)]
    struct IconData { public int Size; public nint Window; public int Id; }
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    static extern bool Shell_NotifyIcon(int command, ref IconData data);

    static async Task End(Process agent, nint tray, int flags, Process desktop)
    {
        var dashboard = desktop.MainWindowHandle;
        GetWindowThreadProcessId(tray, out int pid);
        Check(pid == agent.Id && dashboard != 0, "session fixture windows");
        foreach (var window in new[] { tray, dashboard })
        {
            Check(SendMessage(window, 0x11, 0, flags) != 0, "session query");
            SendMessage(window, 0x16, 0, flags);
            Check(SendMessage(window, 0x11, 0, flags) != 0, "session cancellation");
        }
        var watch = Stopwatch.StartNew();
        SendMessage(dashboard, 0x16, 1, flags);
        SendMessage(tray, 0x16, 1, flags);
        await Task.WhenAll(Exit(desktop), Exit(agent));
        Console.WriteLine($"Simulated {(flags == 0 ? "shutdown" : "logoff")} both exited in {watch.ElapsedMilliseconds} ms");
    }

    static async Task<int> Main(string[] args)
    {
        try
        {
            if (args is ["--menu"])
            {
                Check(Count(Agent) == 0 && Count(Desktop) == 0, "Exit existing SILO apps before testing");
                await TestMenu();
            }
            else await Run();
            return 0;
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e is InvalidOperationException ? e.Message : e.GetType().Name);
            return 1;
        }
        finally
        {
            foreach (var p in Children)
            {
                if (!p.HasExited) p.Kill();
                p.Dispose();
            }
        }
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern nint FindWindow(string? type, string title);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int RegisterWindowMessage(string name);
    [DllImport("user32.dll")] static extern nint SendMessage(nint window, int message, nint w, nint l);
    [DllImport("user32.dll")] static extern bool ShowWindow(nint window, int command);
    [DllImport("user32.dll")] static extern bool IsIconic(nint window);
    [DllImport("user32.dll")] static extern nint GetForegroundWindow();
}
