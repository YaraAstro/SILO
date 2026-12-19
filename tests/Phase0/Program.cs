using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

internal static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        try
        {
            var timer = Stopwatch.StartNew();
            bool demo = args.Contains("--demo-parent");
            bool probe = args.Contains("--probe");
            if (args.Any(arg => arg is not ("--demo-parent" or "--probe"))) return 2;
            var version = CheckStorage();
            var parent = demo ? LoadDemoParent() : null;
            long storageMs = timer.ElapsedMilliseconds;
            // This single static window needs no GPU resources or application-level services.
            RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
            var window = new Window
            {
                Title = demo ? "SILO | Local demo parent" : "SILO | Phase 0",
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Content = new TextBlock
                {
                    Margin = new Thickness(32),
                    FontSize = 18,
                    Text = (parent is null ? "" :
                            $"Demo parent · {parent.Name}\n{parent.Email} · Local only\n\n") +
                           $"Fictional sample · Pencil · 3 min\nSQLite {version} · reopened and verified"
                }
            };
            window.ContentRendered += (_, _) =>
            {
                if (probe)
                {
                    long wpfMs = timer.ElapsedMilliseconds - storageMs;
                    var scale = VisualTreeHelper.GetDpi(window).DpiScaleX * 100;
                    Console.WriteLine($"READY SQLite={version} scale={scale:F0}% storageMs={storageMs} wpfMs={wpfMs} demo={demo}");
                    Console.Out.Flush();
                }
            };
            window.ShowDialog();
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.GetType().Name);
            return 1;
        }
    }

    // Display-only fixture. No login state, credentials, device link or role grants.
    private sealed record DemoParent(string Name, string Email);

    static DemoParent LoadDemoParent()
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                  "SiloPhase0");
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, "demo-parent.json");
        var expected = new DemoParent("Rowan Vale", "rowan@parent.example");
        if (!File.Exists(path))
        {
            using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
            using var writer = new Utf8JsonWriter(file);
            writer.WriteStartObject();
            writer.WriteString("Name", expected.Name);
            writer.WriteString("Email", expected.Email);
            writer.WriteEndObject();
        }
        using var input = File.OpenRead(path);
        if (input.Length > 1024) throw new InvalidDataException();
        using var json = JsonDocument.Parse(input);
        var root = json.RootElement;
        if (root.GetProperty("Name").GetString() != expected.Name ||
            root.GetProperty("Email").GetString() != expected.Email)
            throw new InvalidDataException();
        return expected;
    }

    static string CheckStorage()
    {
        var path = Path.Combine(AppContext.BaseDirectory, $"sample-{Guid.NewGuid():N}.db");
        try
        {
            Execute("CREATE TABLE sample(app TEXT, minutes INTEGER);" +
                    "INSERT INTO sample VALUES ('Pencil',3);");
            // Fail via a CHECK constraint on a missing, duplicate or incorrect row.
            Execute("CREATE TEMP TABLE verify(ok INTEGER NOT NULL CHECK(ok=1));" +
                    "INSERT INTO verify SELECT count(*)=1 AND min(app)='Pencil' AND min(minutes)=3 FROM sample;");
            return Marshal.PtrToStringUTF8(sqlite3_libversion())!;
        }
        finally
        {
            File.Delete(path);
        }

        void Execute(string sql)
        {
            int result = sqlite3_open(path, out var db);
            try
            {
                if (result != 0 || sqlite3_exec(db, sql, 0, 0, 0) != 0)
                    throw new InvalidDataException();
            }
            finally
            {
                if (db != 0 && sqlite3_close(db) != 0)
                    throw new IOException();
            }
        }
    }

    [DllImport("winsqlite3.dll")]
    static extern nint sqlite3_libversion();

    [DllImport("winsqlite3.dll")]
    static extern int sqlite3_open([MarshalAs(UnmanagedType.LPUTF8Str)] string path, out nint db);

    [DllImport("winsqlite3.dll")]
    static extern int sqlite3_exec(nint db, [MarshalAs(UnmanagedType.LPUTF8Str)] string sql,
        nint callback, nint context, nint error);

    [DllImport("winsqlite3.dll")]
    static extern int sqlite3_close(nint db);
}
