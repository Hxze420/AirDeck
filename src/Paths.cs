using System;
using System.IO;
using System.Reflection;
using System.Threading;
using Microsoft.Win32;

// Orte und Namen, die Programm und Setup gemeinsam nutzen.
// --test=ORDNER legt alles in einen eigenen Ordner, damit Tests die echte Installation nicht berühren.
static class Paths
{
    public const string Version = "1.15.1";
    public static string Test = "", Name = "Handy-Deck", App, Data, Cache, StartMenu, Desktop;
    public static int Port = 8765;
    public static readonly string Exe = Assembly.GetExecutingAssembly().Location;

    static string In(Environment.SpecialFolder f, string rest) { return Path.Combine(Environment.GetFolderPath(f), rest); }

    public static void Init(string[] args)
    {
        foreach (var a in args)
        {
            if (a.StartsWith("--test=")) { Test = Path.GetFullPath(a.Substring(7)); Name = "Handy-Deck Test"; Port = 8766; }
            if (a.StartsWith("--port=")) int.TryParse(a.Substring(7), out Port);
        }
        bool t = Test != "";
        App = t ? Path.Combine(Test, "app") : In(Environment.SpecialFolder.LocalApplicationData, @"Programs\Handy-Deck");
        Data = t ? Path.Combine(Test, "data") : In(Environment.SpecialFolder.ApplicationData, "Handy-Deck");
        Cache = t ? Path.Combine(Test, "cache") : In(Environment.SpecialFolder.LocalApplicationData, @"Handy-Deck\Fenster");
        StartMenu = t ? Path.Combine(Test, "start") : Environment.GetFolderPath(Environment.SpecialFolder.Programs);
        Desktop = t ? Path.Combine(Test, "desktop") : Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        // Liegt eine config.json neben der EXE, läuft das Programm direkt aus dem Ordner (so arbeitet der Prototyp).
        string here = Path.GetDirectoryName(Exe);
        if (Path.GetFileName(Exe).IndexOf("Setup", StringComparison.OrdinalIgnoreCase) < 0 && File.Exists(Path.Combine(here, "config.json"))) { Data = here; Cache = Path.Combine(here, "fenster"); }
    }

    public static string TestArg { get { return Test == "" ? "" : " \"--test=" + Test + "\""; } }
    public static string UninstallKey { get { return @"Software\Microsoft\Windows\CurrentVersion\Uninstall\" + Name; } }
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

    public static EventWaitHandle Signal(string what) { return new EventWaitHandle(false, EventResetMode.AutoReset, "HandyDeck" + what + Port); }

    public static bool Autostart
    {
        get { using (var k = Registry.CurrentUser.OpenSubKey(RunKey)) return k != null && k.GetValue(Name) != null; }
        set { SetAutostart(value, Exe); }
    }

    public static void SetAutostart(bool on, string exe)
    {
        using (var k = Registry.CurrentUser.CreateSubKey(RunKey))
            if (on) k.SetValue(Name, "\"" + exe + "\" --no-open" + TestArg); else k.DeleteValue(Name, false);
    }

    // Bittet ein laufendes Handy-Deck, sich zu beenden. true, wenn danach keins mehr läuft.
    public static bool Quit()
    {
        using (var q = Signal("Quit")) q.Set();
        for (int i = 0; i < 30; i++)
        {
            bool free;
            using (new Mutex(true, "HandyDeckPrototyp" + Port, out free)) if (free) { using (var q = Signal("Quit")) q.Reset(); return true; }
            Thread.Sleep(100);
        }
        return false;
    }
}
