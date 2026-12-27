using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32;

// Holt die echten Programmsymbole, so wie Windows sie anzeigt.
static class Icons
{
    [ComImport, Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IFactory { [PreserveSig] int GetImage(SZ size, int flags, out IntPtr bitmap); }
    [StructLayout(LayoutKind.Sequential)] struct SZ { public int w, h; }
    [StructLayout(LayoutKind.Sequential)]
    struct Info { public int size, w, h; public short planes, bits; public int comp, len, x, y, used, imp; public int c0, c1, c2; }
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    static extern int SHCreateItemFromParsingName(string path, IntPtr ctx, ref Guid iid, [MarshalAs(UnmanagedType.Interface)] out IFactory item);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr h);
    [DllImport("gdi32.dll")] static extern int GetDIBits(IntPtr dc, IntPtr bmp, uint start, uint lines, IntPtr bits, ref Info info, uint usage);
    [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr h);
    [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr h, IntPtr dc);

    const int N = 128;
    static readonly Dictionary<string, byte[]> cache = new Dictionary<string, byte[]>();

    public static Blob For(App a)
    {
        lock (cache)
        {
            byte[] b;
            if (cache.TryGetValue(a.Id, out b)) return Wrap(b);
            try { b = Load(string.IsNullOrEmpty(a.Args) ? a.File : a.Args); } catch (Exception e) { Log.Write("Symbol " + a.Name + ": " + e.Message); }
            cache[a.Id] = b;
            return Wrap(b);
        }
    }

    public static Blob ForFile(string file) { return For(new App { Id = "file:" + file, Name = file, File = file }); }

    // Steam legt für jedes installierte Spiel ein Symbol ab. Fehlt es, und bei Epic, zählt das Symbol der Spieldatei.
    public static Blob For(Game g)
    {
        lock (cache)
        {
            byte[] b;
            if (cache.TryGetValue(g.Id, out b)) return Wrap(b);
            try { b = SteamIcon(g) ?? Load(GameFile(g)); } catch (Exception e) { Log.Write("Symbol " + g.Name + ": " + e.Message); }
            if (b != null) cache[g.Id] = b; // sonst später nochmal: ein neues Spiel hat sein Symbol erst nach dem Installieren
            return Wrap(b);
        }
    }

    static byte[] SteamIcon(Game g)
    {
        if (!g.Id.StartsWith("steam:")) return null;
        foreach (var view in new[] { RegistryView.Registry64, RegistryView.Registry32 })
            using (var root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
            using (var k = root.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Steam App " + g.Id.Substring(6)))
            {
                string file = k == null ? null : k.GetValue("DisplayIcon") as string;
                if (string.IsNullOrEmpty(file) || !file.EndsWith(".ico", StringComparison.OrdinalIgnoreCase) || !File.Exists(file)) continue;
                try
                {
                    using (var i = Sites.Decode(File.ReadAllBytes(file)))
                    using (var m = new MemoryStream()) { if (i == null) continue; i.Save(m, ImageFormat.Png); return m.ToArray(); }
                }
                catch (Exception e) { Log.Write("Symbol " + g.Name + ": " + e.Message); }
            }
        return null;
    }

    // Die Startdatei laut Epic, sonst die größte EXE im Ordner des Spiels
    static string GameFile(Game g)
    {
        if (!string.IsNullOrEmpty(g.Exe)) { string f = Path.Combine(g.Dir, g.Exe.Replace('/', '\\')); if (File.Exists(f)) return f; }
        FileInfo best = null;
        if (Directory.Exists(g.Dir)) foreach (var f in new DirectoryInfo(g.Dir).GetFiles("*.exe")) if (best == null || f.Length > best.Length) best = f;
        return best == null ? null : best.FullName;
    }

    static Blob Wrap(byte[] b) { return b == null ? null : new Blob { Data = b, Type = "image/png" }; }

    static byte[] Load(string path)
    {
        if (string.IsNullOrEmpty(path)) return null;
        Guid iid = typeof(IFactory).GUID;
        IFactory f; IntPtr h;
        if (SHCreateItemFromParsingName(path, IntPtr.Zero, ref iid, out f) != 0) return null;
        if (f.GetImage(new SZ { w = N, h = N }, 4, out h) != 0) return null;
        IntPtr dc = GetDC(IntPtr.Zero);
        try
        {
            using (var bmp = new Bitmap(N, N, PixelFormat.Format32bppPArgb))
            {
                var d = bmp.LockBits(new Rectangle(0, 0, N, N), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
                var i = new Info { size = 40, w = N, h = -N, planes = 1, bits = 32 };
                int lines = GetDIBits(dc, h, 0, N, d.Scan0, ref i, 0);
                bmp.UnlockBits(d);
                if (lines == 0) return null;
                using (var m = new MemoryStream()) { bmp.Save(m, ImageFormat.Png); return m.ToArray(); }
            }
        }
        finally { ReleaseDC(IntPtr.Zero, dc); DeleteObject(h); }
    }
}
