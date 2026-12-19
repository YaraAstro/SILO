using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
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
            var version = CheckStorage();
            long storageMs = timer.ElapsedMilliseconds;
            var app = new Application();
            var window = new Window
            {
                Title = "SILO | Phase 0",
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Content = new TextBlock
                {
                    Margin = new Thickness(32),
                    FontSize = 18,
                    Text = $"Fictional sample · Pencil · 3 min\nSQLite {version} · reopened and verified"
                }
            };
            window.ContentRendered += (_, _) =>
            {
                if (args is ["--probe"])
                {
                    long wpfMs = timer.ElapsedMilliseconds - storageMs;
                    var scale = VisualTreeHelper.GetDpi(window).DpiScaleX * 100;
                    Console.WriteLine($"READY SQLite={version} scale={scale:F0}% storageMs={storageMs} wpfMs={wpfMs}");
                    Console.Out.Flush();
                }
            };
            return app.Run(window);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.GetType().Name);
            return 1;
        }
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
