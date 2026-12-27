using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

// Holt das Symbol einer Website einmal direkt von der Seite und speichert es als PNG.
static class Sites
{
    const int Max = 192;
    static readonly string dir = Path.Combine(Config.Dir, "icons");
    static readonly Dictionary<string, object> locks = new Dictionary<string, object>();
    static readonly Dictionary<string, DateTime> failed = new Dictionary<string, DateTime>();

    class Page { public byte[] Data; public Uri Url; }
    class Link { public Uri Url; public int Size; }

    public static Blob For(string address)
    {
        Uri u;
        if (!Uri.TryCreate(address, UriKind.Absolute, out u) || u.Scheme != "http" && u.Scheme != "https") return null;
        string host = u.Authority.ToLowerInvariant(), file = Path.Combine(dir, Regex.Replace(host, "[^a-z0-9.-]", "_") + ".png");
        object gate;
        lock (locks) if (!locks.TryGetValue(host, out gate)) locks[host] = gate = new object();
        lock (gate)
        {
            if (File.Exists(file)) return new Blob { Data = File.ReadAllBytes(file), Type = "image/png" };
            lock (failed) { DateTime t; if (failed.TryGetValue(host, out t) && (DateTime.UtcNow - t).TotalMinutes < 10) return null; }
            byte[] png = null;
            try { png = Find(new Uri(u.Scheme + "://" + u.Authority + "/")); } catch (Exception e) { Log.Write("Symbol " + host + ": " + e.Message); }
            if (png == null) { lock (failed) failed[host] = DateTime.UtcNow; return null; }
            Directory.CreateDirectory(dir);
            File.WriteAllBytes(file, png);
            return new Blob { Data = png, Type = "image/png" };
        }
    }

    // Nimmt das größte Symbol, das sich öffnen lässt. Nur die Startseite wird abgefragt, nie die volle Adresse der Taste.
    static byte[] Find(Uri root)
    {
        var links = new List<Link>();
        var end = DateTime.UtcNow.AddSeconds(20);
        // Die Startseite von Netflix antwortet nur echten Browsern, das Symbol liegt aber offen.
        if (Base(root.Host) == "netflix.com") links.Add(new Link { Url = new Uri("https://assets.nflxext.com/us/ffe/siteui/common/icons/nficon2016.png"), Size = 180 });
        else try
        {
            var p = Get(root, 3 << 20);
            // Führt die Startseite zu einer fremden Anmeldung, gehören deren Symbole nicht zu dieser Seite.
            if (Base(p.Url.Host) == Base(root.Host) && !p.Url.Host.StartsWith("accounts.")) links = Links(p);
        }
        catch (Exception) { }
        links.Add(new Link { Url = new Uri(root, "/apple-touch-icon.png"), Size = 100 });
        links.Add(new Link { Url = new Uri(root, "/favicon.ico"), Size = 40 });
        links.Sort(delegate(Link a, Link b) { return b.Size.CompareTo(a.Size); });
        Bitmap best = null;
        int tries = 0;
        foreach (var l in links)
        {
            if (best != null && best.Width >= 64 || ++tries > 6 || DateTime.UtcNow > end) break;
            try
            {
                var b = Decode(Get(l.Url, 1 << 20).Data);
                if (b != null && (best == null || b.Width > best.Width)) best = b;
            }
            catch (Exception) { }
        }
        if (best == null || best.Width < 16) return null;
        using (var m = new MemoryStream()) { best.Save(m, ImageFormat.Png); return m.ToArray(); }
    }

    static string Base(string host) { var p = host.Split('.'); return p.Length < 2 ? host : p[p.Length - 2] + "." + p[p.Length - 1]; }

    static List<Link> Links(Page p)
    {
        var r = new List<Link>();
        foreach (Match m in Regex.Matches(Encoding.UTF8.GetString(p.Data), "<link\\b[^>]*>", RegexOptions.IgnoreCase))
        {
            string rel = Attr(m.Value, "rel").ToLowerInvariant(), href = WebUtility.HtmlDecode(Attr(m.Value, "href"));
            bool apple = rel.StartsWith("apple-touch-icon");
            if (href == "" || !apple && rel != "icon" && rel != "shortcut icon" || href.Split('?')[0].EndsWith(".svg", StringComparison.OrdinalIgnoreCase)) continue;
            Uri u;
            if (!Uri.TryCreate(p.Url, href, out u) || u.Scheme != "http" && u.Scheme != "https") continue;
            var s = Regex.Match(Attr(m.Value, "sizes"), "^(\\d{1,4})x");
            r.Add(new Link { Url = u, Size = s.Success ? int.Parse(s.Groups[1].Value) : apple ? 180 : 48 });
        }
        return r;
    }

    static string Attr(string tag, string name)
    {
        var m = Regex.Match(tag, "\\s" + name + "\\s*=\\s*(?:\"([^\"]*)\"|'([^']*)'|([^\\s>]+))", RegexOptions.IgnoreCase);
        return (m.Groups[1].Value + m.Groups[2].Value + m.Groups[3].Value).Trim();
    }

    static Page Get(Uri u, int limit)
    {
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        var q = (HttpWebRequest)WebRequest.Create(u);
        q.Timeout = q.ReadWriteTimeout = 8000;
        q.CookieContainer = new CookieContainer(); // nur für Weiterleitungen, wird nicht gespeichert
        q.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
        q.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/143.0 Safari/537.36";
        using (var a = (HttpWebResponse)q.GetResponse())
        using (var s = a.GetResponseStream())
        using (var m = new MemoryStream())
        {
            var b = new byte[16384];
            var end = DateTime.UtcNow.AddSeconds(10);
            for (int n; m.Length < limit && DateTime.UtcNow < end && (n = s.Read(b, 0, b.Length)) > 0; ) m.Write(b, 0, n);
            return new Page { Data = m.ToArray(), Url = a.ResponseUri };
        }
    }

    internal static Bitmap Decode(byte[] d)
    {
        if (d.Length > 22 && d[0] == 0 && d[1] == 0 && d[2] == 1 && d[3] == 0) // ICO: das größte Bild darin
        {
            int count = BitConverter.ToUInt16(d, 4), at = -1, size = 0, best = 0;
            for (int i = 0; i < count && 22 + 16 * i <= d.Length; i++)
            {
                int w = d[6 + 16 * i] == 0 ? 256 : d[6 + 16 * i];
                if (w >= best) { best = w; size = BitConverter.ToInt32(d, 14 + 16 * i); at = BitConverter.ToInt32(d, 18 + 16 * i); }
            }
            if (at < 0 || size < 8 || at > d.Length - size) return null;
            if (d[at] != 0x89) using (var m = new MemoryStream(d)) using (var i = new Icon(m, best, best)) using (var b = i.ToBitmap()) return Fit(b);
            var png = new byte[size];
            Array.Copy(d, at, png, 0, size);
            d = png;
        }
        using (var m = new MemoryStream(d)) using (var i = Image.FromStream(m)) return i.Width > 2048 || i.Height > 2048 ? null : Fit(i);
    }

    static Bitmap Fit(Image i)
    {
        int side = Math.Max(i.Width, i.Height), n = Math.Min(Max, side);
        float w = (float)i.Width * n / side, h = (float)i.Height * n / side;
        var b = new Bitmap(n, n, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(b)) { g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.PixelOffsetMode = PixelOffsetMode.HighQuality; g.DrawImage(i, (n - w) / 2, (n - h) / 2, w, h); }
        return b;
    }
}
