using System;
using System.Runtime.InteropServices;

// Bindet Hilfsprozesse an dieses Programm: endet es, beendet Windows sie mit.
static class Job
{
    [StructLayout(LayoutKind.Sequential)]
    struct Limits
    {
        public long a, b; public uint flags; public UIntPtr c, d; public uint e; public UIntPtr f; public uint g, h;
        public ulong i1, i2, i3, i4, i5, i6; public UIntPtr j, k, l, m;
    }
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern IntPtr CreateJobObject(IntPtr a, string n);
    [DllImport("kernel32.dll")] static extern bool SetInformationJobObject(IntPtr j, int c, ref Limits l, int len);
    [DllImport("kernel32.dll")] static extern bool AssignProcessToJobObject(IntPtr j, IntPtr p);
    static IntPtr job;

    public static void Bind(IntPtr process)
    {
        if (job == IntPtr.Zero)
        {
            job = CreateJobObject(IntPtr.Zero, null);
            var l = new Limits { flags = 0x2000 };
            SetInformationJobObject(job, 9, ref l, Marshal.SizeOf(typeof(Limits)));
        }
        AssignProcessToJobObject(job, process);
    }
}
