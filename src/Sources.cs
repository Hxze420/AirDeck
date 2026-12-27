using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Windows.Forms;

// Was man streamen kann: Fenster, Bildschirme und Kameras, dazu kleine Vorschaubilder.
class Source { public string Key, Name, Title, File; public int Pid, Nr; public bool Game; public IntPtr H; public Rectangle R; }

static class Sources
{
    delegate bool EnumProc(IntPtr h, IntPtr l);
    [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc p, IntPtr l);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsHungAppWindow(IntPtr h);
    [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h, uint cmd);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] static extern IntPtr GetStyle(IntPtr h, int i);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll")] static extern bool PrintWindow(IntPtr h, IntPtr dc, uint flags);
    [StructLayout(LayoutKind.Sequential)] struct RECT { public int l, t, r, b; }
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int a, out int v, int size);

    static readonly HashSet<string> skip = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Discord", "DiscordPTB", "DiscordCanary", "TextInputHost", "ShellExperienceHost", "SearchHost", "StartMenuExperienceHost", "LockApp", "AirDeck", "RazerAppEngine", "NVIDIA Overlay" };

    public static List<Source> Windows()
    {
        var l = new List<Source>();
        int game = Watcher.Now.GamePid;
        EnumWindows(delegate(IntPtr h, IntPtr x)
        {
            int cloaked; uint pid;
            if (!IsWindowVisible(h) || GetWindow(h, 4) != IntPtr.Zero || ((long)GetStyle(h, -20) & 0x80) != 0) return true; // Hilfsfenster
            if (DwmGetWindowAttribute(h, 14, out cloaked, 4) == 0 && cloaked != 0) return true;
            var sb = new StringBuilder(300);
            GetWindowText(h, sb, 300);
            string title = sb.ToString().Trim();
            GetWindowThreadProcessId(h, out pid);
            string file = Native.PathOf((int)pid), proc = Path.GetFileNameWithoutExtension(file);
            if (title == "" || title == "Program Manager" || title == "NVIDIA GeForce Overlay" || skip.Contains(proc)) return true;
            var s = new Source { Key = "w" + h.ToInt64(), H = h, Pid = (int)pid, Title = title, Name = proc == "" ? title : proc, File = file, Game = pid == game };
            try { string n = System.Diagnostics.FileVersionInfo.GetVersionInfo(file).FileDescription; if (!string.IsNullOrWhiteSpace(n)) s.Name = n.Trim(); } catch { }
            if (s.Game && Watcher.Now.GameName != "") s.Name = Watcher.Now.GameName;
            l.Add(s);
            return true;
        }, IntPtr.Zero);
        l.Sort(delegate(Source a, Source b)
        {
            if (a.Game != b.Game) return a.Game ? -1 : 1;
            int c = string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase);
            return c != 0 ? c : a.H.ToInt64().CompareTo(b.H.ToInt64());
        });
        return l;
    }

    // Gleiche Reihenfolge wie in Discord: nach der Nummer, die Windows dem Bildschirm gibt.
    public static List<Source> Screens()
    {
        var all = new List<Screen>(Screen.AllScreens);
        all.Sort(delegate(Screen a, Screen b) { return a.DeviceName.Length != b.DeviceName.Length ? a.DeviceName.Length - b.DeviceName.Length : string.CompareOrdinal(a.DeviceName, b.DeviceName); });
        var l = new List<Source>();
        foreach (var s in all) l.Add(new Source { Key = "s" + (l.Count + 1), Nr = l.Count + 1, Name = Lang.T("Bildschirm ") + (l.Count + 1), Title = "", R = s.Bounds });
        return l;
    }

    // ---- Kameras und Aufnahmekarten (DirectShow) ----
    [ComImport, Guid("62BE5D10-60EB-11d0-BD3B-00A0C911CE86")] class DevEnum { }
    [ComImport, Guid("29840822-5B84-11D0-BD3B-00A0C911CE86"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ICreateDevEnum { [PreserveSig] int CreateClassEnumerator(ref Guid type, out IEnumMoniker e, int flags); }
    [ComImport, Guid("55272A00-42CB-11CE-8135-00AA004BB851"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IPropertyBag { [PreserveSig] int Read([MarshalAs(UnmanagedType.LPWStr)] string name, ref object value, IntPtr log); }

    public static List<Source> Devices()
    {
        var l = new List<Source>();
        try
        {
            var video = new Guid("860BB310-5D01-11d0-BD3B-00A0C911CE86");
            var bag = typeof(IPropertyBag).GUID;
            IEnumMoniker e;
            if (((ICreateDevEnum)new DevEnum()).CreateClassEnumerator(ref video, out e, 0) != 0 || e == null) return l;
            var m = new IMoniker[1];
            while (e.Next(1, m, IntPtr.Zero) == 0)
            {
                object o, v = null;
                m[0].BindToStorage(null, null, ref bag, out o);
                if (((IPropertyBag)o).Read("FriendlyName", ref v, IntPtr.Zero) == 0 && v is string) l.Add(new Source { Key = "d" + (l.Count + 1), Name = (string)v, Title = (string)v });
            }
        }
        catch (Exception e) { Log.Write("Kameras: " + e.Message); }
        return l;
    }

    // ---- Vorschaubilder ----
    public static Blob Picture(Source s)
    {
        Rectangle r = s.R;
        if (s.H != IntPtr.Zero)
        {
            RECT w;
            if (IsIconic(s.H) || IsHungAppWindow(s.H) || !GetWindowRect(s.H, out w)) return null;
            r = Rectangle.FromLTRB(w.l, w.t, w.r, w.b);
        }
        if (r.Width < 40 || r.Height < 40) return null;
        try
        {
            using (var full = new Bitmap(r.Width, r.Height, PixelFormat.Format32bppRgb))
            {
                using (var g = Graphics.FromImage(full))
                    if (s.H == IntPtr.Zero) g.CopyFromScreen(r.Location, Point.Empty, r.Size);
                    else { IntPtr dc = g.GetHdc(); bool ok = PrintWindow(s.H, dc, 2); g.ReleaseHdc(dc); if (!ok) return null; }
                double k = Math.Min(1, Math.Min(480.0 / r.Width, 300.0 / r.Height));
                using (var small = new Bitmap(Math.Max(1, (int)(r.Width * k)), Math.Max(1, (int)(r.Height * k)), PixelFormat.Format24bppRgb))
                {
                    using (var g = Graphics.FromImage(small)) { g.InterpolationMode = InterpolationMode.HighQualityBilinear; g.DrawImage(full, 0, 0, small.Width, small.Height); }
                    using (var o = new MemoryStream()) { small.Save(o, ImageFormat.Jpeg); return new Blob { Data = o.ToArray(), Type = "image/jpeg" }; }
                }
            }
        }
        catch (Exception e) { Log.Write("Vorschau: " + e.Message); return null; }
    }
}
