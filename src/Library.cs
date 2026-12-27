using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using Microsoft.Win32;

class App { public string Id, Name, Process, File, Args; }
// Dir = Ordner, aus dem das Spiel läuft. Main = Prozesse des Spiels selbst, wenn aus dem Ordner auch ein Client läuft oder es keinen festen Ordner gibt.
// Ohne Launch lässt sich ein Spiel nur erkennen, nicht starten.
class Game
{
    public string Id, Name, Dir, Launch, Args;
    public string[] Main = new string[0];
    // 2 = das Spiel selbst, 1 = etwas aus seinem Ordner, 0 = gehört nicht dazu
    public int Match(string process, string path)
    {
        if (Array.Exists(Main, delegate(string m) { return m.Equals(process, StringComparison.OrdinalIgnoreCase); })) return 2;
        if (string.IsNullOrEmpty(Dir) || !path.StartsWith(Dir, StringComparison.OrdinalIgnoreCase)) return 0;
        return Main.Length == 0 ? 2 : 1;
    }
}

// Findet installierte Programme (Startmenü) und Spiele (Steam, Epic, Riot, Roblox, Battle.net, Ubisoft, EA, Rockstar, GOG, Minecraft).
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
        try { Installed(list); } catch (Exception e) { Log.Write("Spiele: " + e.Message); }
        try { Gog(list); } catch (Exception e) { Log.Write("GOG: " + e.Message); }
        try { Roblox(list); } catch (Exception e) { Log.Write("Roblox: " + e.Message); }
        Minecraft(list);
        list.Sort(delegate(Game a, Game b) { return string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase); });
        Games = list;
    }

    // Dasselbe Spiel kann zusätzlich über Steam oder Epic installiert sein, dann gilt der erste Fund.
    static void Add(List<Game> list, Game g)
    {
        if (!string.IsNullOrEmpty(g.Dir) && list.Exists(delegate(Game x) { return g.Dir.Equals(x.Dir, StringComparison.OrdinalIgnoreCase); })) return;
        list.Add(g);
    }

    static string Text(RegistryKey k, string name) { return (k.GetValue(name) as string ?? "").Trim(); }
    static string Exe(string s)
    {
        var m = Regex.Match(s, "^\\s*\"?([^\"]+?\\.exe)", RegexOptions.IgnoreCase);
        return m.Success && File.Exists(m.Groups[1].Value) ? m.Groups[1].Value.Replace('/', '\\') : "";
    }

    // Spiele mit eigenem Launcher stehen in der Liste der installierten Programme.
    static void Installed(List<Game> list)
    {
        const string path = @"Microsoft\Windows\CurrentVersion\Uninstall";
        foreach (var root in new[] { Registry.CurrentUser.OpenSubKey(@"Software\" + path), Registry.LocalMachine.OpenSubKey(@"SOFTWARE\" + path), Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\" + path) })
        {
            if (root == null) continue;
            using (root)
                foreach (var id in root.GetSubKeyNames())
                    try { using (var k = root.OpenSubKey(id)) if (k != null) FromEntry(list, id, k); }
                    catch (System.Security.SecurityException) { }
        }
    }

    static void FromEntry(List<Game> list, string id, RegistryKey k)
    {
        string name = Text(k, "DisplayName"), dir = Text(k, "InstallLocation").Trim('"').Replace('/', '\\').TrimEnd('\\'), un = Text(k, "UninstallString"), icon = Exe(Text(k, "DisplayIcon"));
        if (name == "" || dir == "" || id.StartsWith("Steam App ") || !Directory.Exists(dir)) return;
        var g = new Game { Name = name, Dir = dir + "\\", Launch = icon };
        Match m = Regex.Match(un, @"--uninstall-product=([\w.-]+)\s+--uninstall-patchline=([\w.-]+)");
        if (id.StartsWith("Riot Game "))
        {
            if (!m.Success || m.Groups[1].Value.Equals("Riot_Client", StringComparison.OrdinalIgnoreCase)) return;
            string product = m.Groups[1].Value;
            g.Id = "riot:" + product + "." + m.Groups[2].Value;
            g.Launch = Exe(un);
            g.Args = "--launch-product=" + product + " --launch-patchline=" + m.Groups[2].Value;
            if (product == "league_of_legends") g.Main = new[] { "League of Legends" };
            if (product == "valorant") g.Main = new[] { "VALORANT-Win64-Shipping" };
        }
        else if ((m = Regex.Match(un, @"Blizzard Uninstaller\.exe.*--uid=([\w.-]+)", RegexOptions.IgnoreCase)).Success)
        {
            if (m.Groups[1].Value.Equals("battle.net", StringComparison.OrdinalIgnoreCase)) return;
            g.Id = "bnet:" + m.Groups[1].Value;
        }
        else if ((m = Regex.Match(id, @"^Uplay Install (\d+)$")).Success)
        {
            g.Id = "ubi:" + m.Groups[1].Value;
            g.Launch = "uplay://launch/" + m.Groups[1].Value + "/0";
        }
        else if ((m = Regex.Match(un, @"\s-uninstall=([\w.-]+)")).Success && Text(k, "Publisher").StartsWith("Rockstar Games"))
        {
            g.Id = "rockstar:" + m.Groups[1].Value;
            string play = Path.Combine(dir, "PlayGTAV.exe");
            if (File.Exists(play)) g.Launch = play;
        }
        else if (Regex.IsMatch(un, @"EAInstaller|__Installer\\Cleanup\.exe", RegexOptions.IgnoreCase)) g.Id = "ea:" + id;
        else return;
        Add(list, g);
    }

    static void Gog(List<Game> list)
    {
        using (var root = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\GOG.com\Games"))
        {
            if (root == null) return;
            foreach (var id in root.GetSubKeyNames())
                using (var k = root.OpenSubKey(id))
                {
                    string dir = Text(k, "path").TrimEnd('\\'), exe = Exe(Text(k, "exe")), name = Text(k, "gameName");
                    if (dir == "" || exe == "" || name == "" || Text(k, "dependsOn") != "") continue; // Erweiterungen haben kein eigenes Programm
                    Add(list, new Game { Id = "gog:" + id, Name = name, Dir = dir + "\\", Launch = exe });
                }
        }
    }

    // Der Ordner von Roblox wechselt mit jeder Version und enthält auch Studio. Deshalb zählt der Name des Prozesses.
    static void Roblox(List<Game> list)
    {
        using (var k = Registry.ClassesRoot.OpenSubKey(@"roblox-player\shell\open\command"))
        {
            string exe = k == null ? "" : Exe(Text(k, ""));
            if (exe != "") Add(list, new Game { Id = "roblox:player", Name = "Roblox", Launch = exe, Main = new[] { "RobloxPlayerBeta" } });
        }
    }

    static void Minecraft(List<Game> list)
    {
        foreach (var a in Apps.Values)
        {
            if (a.Id.StartsWith("app:Microsoft.MinecraftUWP_")) Add(list, new Game { Id = "mc:windows", Name = a.Name, Launch = a.File, Args = a.Args, Main = new[] { "Minecraft.Windows" } });
            // Die Java-Ausgabe läuft mit dem Java, das der Launcher mitbringt.
            else if (a.Id.StartsWith("app:Microsoft.4297127D64EC6_"))
                Add(list, new Game { Id = "mc:java", Name = "Minecraft: Java Edition", Launch = a.File, Args = a.Args, Dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Packages\Microsoft.4297127D64EC6_8wekyb3d8bbwe\LocalCache\Local\runtime\") });
        }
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
            list.Add(new Game { Id = "epic:" + app, Name = J.S(d, "DisplayName"), Dir = loc + "\\", Launch = "com.epicgames.launcher://apps/" + key + "?action=launch&silent=true" });
        }
    }
}
