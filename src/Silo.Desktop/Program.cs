using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using Silo.Contracts;
using Silo.Windows;

namespace Silo.Desktop;

internal static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        bool study = args is ["--study"];
        if (!study && args.Length != 0) return 2;
        var activation = new Channel(Request.Activate);
        using var instance = activation.Claim(out bool first);
        if (!first) return activation.SendAsync(default).GetAwaiter().GetResult() ? 0 : 1;

        RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
        using var lifetime = new CancellationTokenSource();
        var stop = lifetime.Token;
        var view = new Dashboard(study);
        var window = new Window
        {
            Title = study ? "SILO | My day" : "SILO | Welcome",
            Content = view, Width = 530, Height = 390, MinWidth = 365, MinHeight = 300,
            Background = Brushes.White, WindowStartupLocation = WindowStartupLocation.CenterScreen
        };
        window.SourceInitialized += (_, _) =>
        {
            var source = HwndSource.FromHwnd(new WindowInteropHelper(window).Handle);
            source.AddHook(SessionMessage);
        };
        nint SessionMessage(nint hwnd, int message, nint wParam, nint lParam, ref bool handled)
        {
            // A session query may be cancelled. Only close on a confirmed WM_ENDSESSION.
            if (message == 0x16 && wParam != 0)
            {
                lifetime.Cancel();
                window.Dispatcher.InvokeAsync(window.Close);
            }
            return 0;
        }
        window.Closing += (_, _) => lifetime.Cancel();
        window.ContentRendered += async (_, _) =>
        {
            Console.WriteLine(study ? "READY My day" : "READY Welcome");
            if (!study) return;
            bool running = await Task.Run(() => new Channel(Request.Status).SendAsync(stop));
            if (!stop.IsCancellationRequested) view.ShowStatus(running);
        };
        _ = activation.ListenAsync(token => window.Dispatcher.InvokeAsync(() =>
        {
            if (window.WindowState == WindowState.Minimized) window.WindowState = WindowState.Normal;
            window.Activate();
        }, System.Windows.Threading.DispatcherPriority.Normal, token).Task, stop);
        window.ShowDialog();
        return 0;
    }
}

internal sealed class Dashboard : ScrollViewer
{
    private readonly TextBlock status = new();

    internal Dashboard(bool study)
    {
        var stack = new StackPanel { Margin = new Thickness(34, 27, 34, 24) };
        Content = stack;
        void Line(string text, double size = 15, bool bold = false)
        {
            stack.Children.Add(new TextBlock
            {
                Text = text, FontSize = size, FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal,
                Foreground = bold ? Brushes.Teal : Brushes.DarkSlateGray,
                TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 12)
            });
        }
        Line(study ? "SILO    /    STUDY LAPTOP    ·    TEST PROFILE" : "SILO    /    FAMILY SCREEN TIME", 13, true);
        Line(study ? "My day" : "Welcome to SILO", 32, true);
        if (study)
        {
            Line("No report yet", 20);
            Line("Collection is off. No schedule or upload is available in this preview.");
            status.Text = "Checking the background app…";
            status.FontSize = 15;
            stack.Children.Add(status);
            Line("\nClosing this window leaves the background app running. Exiting from the tray pauses collection.");
        }
        else
        {
            Line("See how your family spends time on this PC and plan reminders together. SILO won’t block apps or internet access.");
            Line("No activity is collected. Automatic startup is off.");
            var actions = new WrapPanel();
            foreach (string label in new[] { "Create parent account", "Sign in as parent" })
                actions.Children.Add(new Button { Content = label, IsEnabled = false, FontSize = 15,
                    Padding = new Thickness(14, 9, 14, 9), Margin = new Thickness(0, 0, 10, 12) });
            stack.Children.Add(actions);
            Line("Account setup and sign-in are unavailable in this preview.", 14);
        }
    }

    internal void ShowStatus(bool running) =>
        status.Text = running ? "Background app running" : "Background app unavailable";
}
