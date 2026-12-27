using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Threading;
using System.Windows.Forms;

// Sucht im neuesten GitHub-Release nach einer neuen Version. Geladen und installiert wird nur nach einem Ja.
static class Updates
{
    // version.json: { "version": "1.18.0", "sha256": "…", "notes": ["…"], "notes_en": ["…"] }, beides hängt am Release, siehe .github/workflows/release.yml.
    const string Releases = "https://github.com/Hxze420/AirDeck/releases/";
    static string Feed = Releases + "latest/download/";
    const string File1 = "AirDeck-Setup.exe", Prefix = "AirDeck-Update-";
    const int MaxBytes = 60 * 1024 * 1024;
    static int busy;
    static string refused = ""; // „Nein“ gilt bis zum nächsten Start, damit das Öffnen nicht nervt

    public static void Init(string[] args)
    {
        // Nur im Testbetrieb darf die Quelle eine andere sein.
        if (Paths.Test != "") { Feed = ""; foreach (var a in args) if (a.StartsWith("--feed=")) Feed = a.Substring(7); }
        try { foreach (var d in Directory.GetDirectories(Path.GetTempPath(), Prefix + "*")) if (Directory.GetCreationTimeUtc(d) < DateTime.UtcNow.AddHours(-1)) Directory.Delete(d, true); } catch { }
    }

    // Das Setup kommt über die genaue Version: „latest“ zeigt bei GitHub kurz nach einem Release teils noch auf die alte.
    static string SetupUrl(string version) { return (Paths.Test != "" ? Feed : Releases + "download/v" + version + "/") + File1; }

    static byte[] Load(string url, int max)
    {
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        var q = WebRequest.Create(url);
        q.Timeout = 15000;
        var h = q as HttpWebRequest;
        if (h != null) { h.UserAgent = "AirDeck"; h.ReadWriteTimeout = 15000; }
        using (var r = q.GetResponse()) using (var s = r.GetResponseStream()) using (var m = new MemoryStream())
        {
            var b = new byte[65536]; int n;
            while ((n = s.Read(b, 0, b.Length)) > 0) { m.Write(b, 0, n); if (m.Length > max) throw new Bad(Lang.T("Die Datei ist zu groß.")); }
            return m.ToArray();
        }
    }

    // manual: Der Nutzer hat selbst gesucht und bekommt immer eine Antwort.
    public static void Check(Control ui, Func<Form> window, bool manual)
    {
        if (Feed == "" || Interlocked.Exchange(ref busy, 1) == 1) return;
        ThreadPool.QueueUserWorkItem(delegate
        {
            string version = "", sha = "", notes = "", error = "";
            try
            {
                var j = Config.Parse(System.Text.Encoding.UTF8.GetString(Load(Feed + "version.json", 65536)));
                version = new Version(J.S(j, "version")).ToString(); sha = J.S(j, "sha256");
                foreach (var n in J.A(j, Lang.En && J.A(j, "notes_en").Length > 0 ? "notes_en" : "notes")) { string t = n.ToString(); notes += "\n•  " + (t.Length > 160 ? t.Substring(0, 160) + "…" : t); if (notes.Length > 900) break; }
            }
            catch (Exception e) { error = Lang.T("Die Suche nach Updates hat nicht geklappt. Prüf deine Internetverbindung und versuch es später nochmal."); Log.Write("Update-Suche: " + e.Message); }
            bool fresh = error == "" && new Version(version) > new Version(Paths.Version);
            ui.BeginInvoke((Action)delegate
            {
                bool go = false;
                try
                {
                    if (error != "") { if (manual) Say(window(), error, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                    else if (!fresh) { if (manual) Say(window(), Lang.T("Du hast schon die neueste Version (") + Paths.Version + ").", MessageBoxButtons.OK, MessageBoxIcon.Information); }
                    else if (manual || refused != version)
                    {
                        go = Say(window(), Lang.T("Möchtest du das Update ") + version + Lang.T(" herunterladen?") + (notes == "" ? "" : Lang.T("\n\nDas ist neu:") + notes) +
                            Lang.T("\n\nAirDeck installiert es danach gleich und startet kurz neu. Deine Einstellungen bleiben erhalten."), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
                        if (!go) refused = version;
                    }
                }
                finally { if (!go) busy = 0; }
                if (go) ThreadPool.QueueUserWorkItem(delegate { Install(ui, window, version, sha); });
            });
        });
    }

    static void Install(Control ui, Func<Form> window, string version, string sha)
    {
        string error = "";
        try
        {
            var b = Load(SetupUrl(version), MaxBytes);
            string have;
            using (var h = SHA256.Create()) have = BitConverter.ToString(h.ComputeHash(b)).Replace("-", "");
            if (!have.Equals(sha, StringComparison.OrdinalIgnoreCase)) throw new Bad(Lang.T("Das Update wird gerade erst veröffentlicht oder ist unvollständig. Versuch es in ein paar Minuten nochmal."));
            string dir = Path.Combine(Path.GetTempPath(), Prefix + Guid.NewGuid().ToString("N")), exe = Path.Combine(dir, File1), here = Path.GetDirectoryName(Paths.Exe);
            Directory.CreateDirectory(dir);
            File.WriteAllBytes(exe, b);
            // Läuft AirDeck direkt aus einem Ordner, wird es dort ersetzt statt neu installiert.
            bool portable = string.Equals(Paths.Data, here, StringComparison.OrdinalIgnoreCase);
            // Das Setup beendet dieses Programm und startet danach die neue Version.
            using (Process.Start(new ProcessStartInfo(exe, "--silent --update" + (portable ? " \"--here=" + here + "\"" : "") + Paths.TestArg) { UseShellExecute = false, WorkingDirectory = dir })) { }
        }
        catch (Bad e) { error = e.Message; }
        catch (Exception e) { error = Lang.T("Das Update ließ sich nicht laden. Versuch es später nochmal."); Log.Write("Update: " + e); }
        if (error != "") ui.BeginInvoke((Action)delegate { busy = 0; Say(window(), error, MessageBoxButtons.OK, MessageBoxIcon.Warning); });
    }

    static DialogResult Say(Form owner, string text, MessageBoxButtons b, MessageBoxIcon i)
    {
        if (owner != null && !owner.IsDisposed && owner.Visible && owner.WindowState != FormWindowState.Minimized) return MessageBox.Show(owner, text, "AirDeck Update", b, i);
        using (var top = new Form { TopMost = true }) return MessageBox.Show(top, text, "AirDeck Update", b, i); // sonst läge die Frage hinter anderen Fenstern
    }
}
