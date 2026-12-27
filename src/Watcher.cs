using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading;

class Snapshot
{
    public HashSet<string> Names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    public string Front = "", GameName = "", Layout = "", Why = "", Title = "", Artist = "";
    public int GamePid, Cpu, Ram, Gpu = -1, GpuTemp = -1, Mic = -1;
    public bool Playing;
}

// Beobachtet, was am PC läuft, und wählt das passende Layout.
static class Watcher
{
    public static volatile Snapshot Now = new Snapshot();
    static readonly Dictionary<string, string> paths = new Dictionary<string, string>();
    static volatile int gpu = -1, gpuTemp = -1;
    static Process smi;

    public static void Start()
    {
        StartGpu();
        Run(delegate { Tick(); }, 1500);
        Run(delegate { Library.ScanGames(); }, 300000);
    }

    static void Run(Action a, int ms)
    {
        var t = new Thread(delegate()
        {
            while (true)
            {
                try { a(); } catch (Exception e) { Log.Write("Beobachten: " + e.Message); }
                Thread.Sleep(ms);
            }
        });
        t.IsBackground = true;
        t.Start();
    }

    static void StartGpu()
    {
        try
        {
            smi = new Process();
            smi.StartInfo = new ProcessStartInfo("nvidia-smi", "--query-gpu=utilization.gpu,temperature.gpu --format=csv,noheader,nounits -l 2") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true };
            smi.OutputDataReceived += delegate(object s, DataReceivedEventArgs e)
            {
                var m = Regex.Match(e.Data ?? "", @"^\s*(\d+)\s*,\s*(\d+)");
                if (m.Success) { gpu = int.Parse(m.Groups[1].Value); gpuTemp = int.Parse(m.Groups[2].Value); }
            };
            smi.Start();
            Job.Bind(smi.Handle);
            smi.BeginOutputReadLine();
        }
        catch { smi = null; } // keine NVIDIA-Karte
    }

    public static void Stop() { try { if (smi != null) smi.Kill(); } catch { } }

    static void Tick()
    {
        var n = new Snapshot();
        int front = Native.ForegroundPid();
        var windows = Native.PidsWithWindow();
        var extra = new HashSet<string>(Config.Strings("extraGames"), StringComparer.OrdinalIgnoreCase);
        var seen = new HashSet<string>();
        string launch = null, args = null;
        int best = 0; // 2 = das Spiel selbst, 1 = sein Client
        foreach (var p in Process.GetProcesses())
        {
            using (p)
            {
                n.Names.Add(p.ProcessName);
                if (p.Id == front) n.Front = p.ProcessName;
                if (best == 2 || !windows.Contains(p.Id)) continue;
                string key = p.Id + ":" + p.ProcessName, path;
                seen.Add(key);
                if (!paths.TryGetValue(key, out path)) paths[key] = path = Native.PathOf(p.Id);
                foreach (var g in Library.Games)
                {
                    int m = g.Match(p.ProcessName, path);
                    if (m > best) { best = m; n.GamePid = p.Id; n.GameName = g.Name; launch = g.Launch; args = g.Args; }
                }
                if (best == 0 && extra.Contains(p.ProcessName)) { best = 2; n.GamePid = p.Id; n.GameName = p.ProcessName; launch = path; args = null; }
            }
        }
        if (n.GamePid == 0) foreach (var k in new List<string>(paths.Keys)) if (!seen.Contains(k)) paths.Remove(k);
        if (!string.IsNullOrEmpty(launch)) Config.RememberGame(n.GameName, launch, args ?? "");

        n.Cpu = Native.Cpu(); n.Ram = Native.Ram(); n.Gpu = gpu; n.GpuTemp = gpuTemp;
        try { n.Mic = Audio.Muted(1); } catch { }
        try { Media.Read(out n.Title, out n.Artist, out n.Playing); } catch { }
        Config.Decide(n);
        Now = n;
    }
}
