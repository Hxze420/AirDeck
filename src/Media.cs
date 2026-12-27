using System;
using System.Threading;
using Windows.Foundation;
using Windows.Media.Control;

// Was gerade abgespielt wird, wie es auch Windows selbst anzeigt.
static class Media
{
    static GlobalSystemMediaTransportControlsSessionManager mgr;

    static T Wait<T>(IAsyncOperation<T> op)
    {
        for (int i = 0; i < 100 && op.Status == AsyncStatus.Started; i++) Thread.Sleep(10);
        return op.Status == AsyncStatus.Completed ? op.GetResults() : default(T);
    }

    public static void Read(out string title, out string artist, out bool playing)
    {
        title = ""; artist = ""; playing = false;
        if (mgr == null) mgr = Wait(GlobalSystemMediaTransportControlsSessionManager.RequestAsync());
        if (mgr == null) return;
        var s = mgr.GetCurrentSession();
        if (s == null) return;
        playing = s.GetPlaybackInfo().PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;
        var p = Wait(s.TryGetMediaPropertiesAsync());
        if (p == null) return;
        title = p.Title ?? ""; artist = p.Artist ?? "";
    }
}
