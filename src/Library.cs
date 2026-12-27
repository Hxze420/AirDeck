using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using Microsoft.Win32;

class App { public string Id, Name, Process, File, Args; }
class Game { public string Id, Name, Dir, Launch, Exe; }

// Findet installierte Programme (Startmenü) und Spiele (Steam, Epic).
static class Library
{
    public static Dictionary<string, App> Apps = new Dictionary<string, App>();
    public static List<Game> Games = new List<Game>();
    static readonly Regex Skip = new Regex("uninstall|deinstall|readme|release notes|website|manual|handbuch|documentation|license", RegexOptions.IgnoreCase);
    static readonly HashSet<string> NoGame = new HashSet<string> { "228980", "431960", "250820" }; // Redistributables, Wallpaper Engine, SteamVR

    public static void Scan()
    {
        var t = new Thread(delegate()
        {
            try { Apps = ScanApps(); } catch (Exception e) { Log.Write("Programme: " + e.Message); }
        });
        t.SetApartmentState(ApartmentState.STA);
        t.Start();
        t.Join();
        ScanGames();
    }

    static Dictionary<string, App> ScanApps()
    {
        var found = new Dictionary<string, App>();
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        foreach (var root in new[] { Environment.SpecialFolder.CommonPrograms, Environment.SpecialFolder.Programs })
        {
            string[] files;
            try { files = Directory.GetFiles(Environment.GetFolderPath(root), "*.lnk", SearchOption.AllDirectories); }
            catch { continue; }
            foreach (var f in files)
            {
                string name = Path.GetFileNameWithoutExtension(f);
                if (Skip.IsMatch(name) || names.Contains(name)) continue;
                try
                {
                    dynamic lnk = shell.CreateShortcut(f);
                    string target = (string)lnk.TargetPath, args = (string)lnk.Arguments;
                    if (!target.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) continue;
                    var m = Regex.Match(args ?? "", "--processStart\\s+\"?([^\"\\s]+)\\.exe", RegexOptions.IgnoreCase);
                    var a = new App { Id = "lnk:" + f, Name = name, File = f, Process = m.Success ? m.Groups[1].Value : Path.GetFileNameWithoutExtension(target) };
                    found[a.Id] = a;
                    names.Add(name);
                }
                catch { }
            }
        }
        dynamic sh = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application"));
        foreach (dynamic item in sh.NameSpace("shell:AppsFolder").Items())
        {
            string name = (string)item.Name, path = (string)item.Path;
            if (string.IsNullOrEmpty(name) || names.Contains(name) || Skip.IsMatch(name) || path.Contains("://") || path.Contains("\"")) continue;
            string proc = path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? Path.GetFileNameWithoutExtension(path) : "";
            var a = new App { Id = "app:" + path, Name = name, File = "explorer.exe", Args = "shell:AppsFolder\\" + path, Process = proc };
            found[a.Id] = a;
            names.Add(name);
        }
        return found;
    }

    public static void ScanGames()
    {
        var list = new List<Game>();
        try { Steam(list); } catch (Exception e) { Log.Write("Steam: " + e.Message); }
        try { Epic(list); } catch (Exception e) { Log.Write("Epic: " + e.Message); }
        list.Sort(delegate(Game a, Game b) { return string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase); });
        Games = list;
    }

    static string Vdf(string text, string key)
    {
        var m = Regex.Match(text, "\"" + key + "\"\\s+\"([^\"]*)\"", RegexOptions.IgnoreCase);
        return m.Success ? m.Groups[1].Value.Replace("\\\\", "\\") : "";
    }

    static void Steam(List<Game> list)
    {
        string root = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", null) as string;
        if (root == null) return;
        root = root.Replace('/', '\\');
        var libs = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { root };
        string vdf = Path.Combine(root, @"steamapps\libraryfolders.vdf");
        if (File.Exists(vdf))
            foreach (Match m in Regex.Matches(File.ReadAllText(vdf), "\"path\"\\s+\"([^\"]*)\""))
                libs.Add(m.Groups[1].Value.Replace("\\\\", "\\"));
        foreach (var lib in libs)
        {
            string apps = Path.Combine(lib, "steamapps");
            if (!Directory.Exists(apps)) continue;
            foreach (var f in Directory.GetFiles(apps, "appmanifest_*.acf"))
            {
                string t = File.ReadAllText(f), id = Vdf(t, "appid"), dir = Vdf(t, "installdir");
                if (id == "" || dir == "" || NoGame.Contains(id)) continue;
                list.Add(new Game { Id = "steam:" + id, Name = Vdf(t, "name"), Dir = Path.Combine(apps, "common", dir) + "\\", Launch = "steam://rungameid/" + id });
            }
        }
    }

    static void Epic(List<Game> list)
    {
        string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), @"Epic\EpicGamesLauncher\Data\Manifests");
        if (!Directory.Exists(dir)) return;
        var js = new JavaScriptSerializer();
        foreach (var f in Directory.GetFiles(dir, "*.item"))
        {
            var d = js.DeserializeObject(File.ReadAllText(f)) as Dictionary<string, object>;
            string app = J.S(d, "AppName"), loc = J.S(d, "InstallLocation").Replace('/', '\\').TrimEnd('\\');
            if (app == "" || loc == "" || app.StartsWith("UE_")) continue;
            string key = Uri.EscapeDataString(J.S(d, "CatalogNamespace") + ":" + J.S(d, "CatalogItemId") + ":" + app);
            list.Add(new Game { Id = "epic:" + app, Name = J.S(d, "DisplayName"), Dir = loc + "\\", Launch = "com.epicgames.launcher://apps/" + key + "?action=launch&silent=true", Exe = J.S(d, "LaunchExecutable") });
        }
    }
}
