#nullable enable
using System;
using System.Runtime.InteropServices;

namespace Kamidori.Scripting
{
// Raw RIFF 'fmt ' bytes returned by WavePCM Initialize (0x004903D0). Native passes
// this pointer to DirectSound and reads +8 (average bytes/sec) and +0xE (bits).
internal sealed class Sys4NativeRawWaveFormat
{
    internal byte[] Bytes { get; }
    internal Sys4NativeRawWaveFormat(byte[] bytes)
    {
        Bytes = bytes ?? throw new ArgumentNullException(nameof(bytes));
        if (bytes.Length < 16) throw new NotSupportedException("Native reads beyond a short fmt chunk.");
    }
    internal ushort Tag => BitConverter.ToUInt16(Bytes, 0);
    internal uint AverageBytesPerSecond => BitConverter.ToUInt32(Bytes, 8);
    internal ushort Bits => BitConverter.ToUInt16(Bytes, 14);
}

// WavePCM (vtable 00583268, constructor 004901F0, 0x242C bytes):
// [1]4903D0 Initialize, [2]490600 decode 0x2000 chunks, [3]490260 data(+410),
// [4]490270 length(+2410), [5]4902D0 rewind, [6]490280 duration ms, [7]4902B0
// average bytes/sec, [0]490760→490360 destruction. RIFF parsing is the real
// winmm MMIO code; a custom I/O procedure reads through the acquired native
// resource cursor (native uses the DOS procedure on the same archive handle).
internal sealed class Sys4NativeWavePcm : ISys4NativeSoundOwnedDecoder
{
    private const int ChunkNotFound = 0x109, ReadMessage = 0, SeekMessage = 2, OpenMessage = 3, CloseMessage = 4;
    // mmsystem.h declares MMIOINFO under pshpack1: byte packed on every ABI.
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private struct MmioInfo
    {
        internal uint Flags, IoProcCode; internal IntPtr IoProc; internal uint ErrorReturn; internal IntPtr Task;
        internal int BufferSize; internal IntPtr Buffer, Next, EndRead, EndWrite; internal int BufferOffset, DiskOffset;
        internal uint Info0, Info1, Info2, Reserved1, Reserved2; internal IntPtr Handle;
    }
    [StructLayout(LayoutKind.Sequential)]
    private struct ChunkInfo { internal uint Id, Size, Type, DataOffset, Flags; }
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate IntPtr IoProcedure(IntPtr info, uint message, IntPtr first, IntPtr second);
    [DllImport("winmm.dll")] private static extern IntPtr mmioOpenA(IntPtr fileName, ref MmioInfo info, uint flags);
    [DllImport("winmm.dll")] private static extern uint mmioClose(IntPtr mmio, uint flags);
    [DllImport("winmm.dll")] private static extern uint mmioDescend(IntPtr mmio, ref ChunkInfo chunk, IntPtr parent, uint flags);
    [DllImport("winmm.dll")] private static extern uint mmioDescend(IntPtr mmio, ref ChunkInfo chunk, ref ChunkInfo parent, uint flags);
    [DllImport("winmm.dll")] private static extern uint mmioAscend(IntPtr mmio, ref ChunkInfo chunk, uint flags);
    [DllImport("winmm.dll")] private static extern int mmioRead(IntPtr mmio, byte[] buffer, int count);
    private static readonly int DiskOffsetField = Marshal.OffsetOf(typeof(MmioInfo), "DiskOffset").ToInt32();

    private readonly IoProcedure procedure;
    private readonly IntPtr procedurePointer;
    private readonly Action<string> diagnostic;
    private ISys4NativeResourceHandle? io;
    private IntPtr mmio408;
    private byte[]? format40C;
    private Sys4NativeResourceCursor? resource2428;
    private bool retired;
    internal byte[] Data410 { get; } = new byte[0x2000];
    internal int Length2410 { get; private set; }
    internal int Remaining2414 { get; private set; }
    internal int DataSize2418 { get; private set; }
    internal int Field241C { get; } = -1; // 004901F0; meaning unassessed.
    internal uint EntryOffset2420 { get; private set; }

    internal Sys4NativeWavePcm(Action<string> diagnostic)
    {
        this.diagnostic = diagnostic ?? throw new ArgumentNullException(nameof(diagnostic));
        procedure = Procedure; procedurePointer = Marshal.GetFunctionPointerForDelegate(procedure);
    }

    // Custom MMIO procedure: reads and seeks only while the native cursor is acquired.
    private IntPtr Procedure(IntPtr info, uint message, IntPtr first, IntPtr second)
    {
        try
        {
            switch (message)
            {
                case OpenMessage: case CloseMessage: return IntPtr.Zero;
                case ReadMessage:
                {
                    var handle = io ?? throw new InvalidOperationException("MMIO read without acquired resource.");
                    int count = second.ToInt32(); if (count < 0) return new IntPtr(-1);
                    var bytes = new byte[count];
                    if (!handle.Read(bytes, count, out uint read)) return new IntPtr(-1);
                    if (read != 0) Marshal.Copy(bytes, 0, first, (int)read);
                    Marshal.WriteInt32(info, DiskOffsetField, unchecked(Marshal.ReadInt32(info, DiskOffsetField) + (int)read));
                    return new IntPtr((int)read);
                }
                case SeekMessage:
                {
                    var handle = io ?? throw new InvalidOperationException("MMIO seek without acquired resource.");
                    uint position = handle.Seek(first.ToInt32(), second.ToInt32());
                    Marshal.WriteInt32(info, DiskOffsetField, unchecked((int)position));
                    return new IntPtr(unchecked((int)position));
                }
                default: return new IntPtr(-1);
            }
        }
        catch (NotSupportedException) { return new IntPtr(-1); }
    }

    private void RequireLive() { if (retired) throw new ObjectDisposedException(nameof(Sys4NativeWavePcm)); }

    //004901A0.
    private void Reset()
    {
        format40C = null;
        if (mmio408 != IntPtr.Zero) { mmioClose(mmio408, 0x10); mmio408 = IntPtr.Zero; }
        DataSize2418 = 0; Remaining2414 = 0;
    }

    //004903D0(catalog, resource).
    public object? Initialize(Sys4NativeResourceCursor resource)
    {
        RequireLive();
        Reset();
        resource2428 = resource ?? throw new ArgumentNullException(nameof(resource));
        io = resource.Acquire();
        EntryOffset2420 = io.Seek(0, 1);
        var info = new MmioInfo { IoProc = procedurePointer, DiskOffset = unchecked((int)EntryOffset2420) };
        mmio408 = mmioOpenA(IntPtr.Zero, ref info, 0);
        if (mmio408 == IntPtr.Zero) return Fail("WavePCM:mmioOpen");
        var riff = new ChunkInfo { Type = 0x45564157 }; // 'WAVE'
        if (mmioDescend(mmio408, ref riff, IntPtr.Zero, 0x20) == ChunkNotFound) return Fail("WavePCM:RIFF");
        var chunk = new ChunkInfo { Id = 0x20746d66 }; // 'fmt '
        if (mmioDescend(mmio408, ref chunk, ref riff, 0x10) == ChunkNotFound) return Fail("WavePCM:fmt");
        var format = new byte[chunk.Size];
        if (mmioRead(mmio408, format, format.Length) != format.Length) { format40C = format; return Fail("WavePCM:fmt read"); }
        format40C = format;
        mmioAscend(mmio408, ref chunk, 0);
        chunk = new ChunkInfo { Id = 0x61746164 }; // 'data'
        if (mmioDescend(mmio408, ref chunk, ref riff, 0x10) == ChunkNotFound) return Fail("WavePCM:data");
        Remaining2414 = DataSize2418 = unchecked((int)chunk.Size);
        io = null; resource.Release();
        return new Sys4NativeRawWaveFormat(format);
    }

    // Native logs, then closes (not releases) the resource and returns NULL.
    private object? Fail(string message)
    {
        diagnostic(message);
        io = null; resource2428!.Close();
        return null;
    }

    //00490600.
    public int DecodeNext()
    {
        RequireLive();
        // After the final chunk +408 is NULL; native still calls mmioRead and winmm decides.
        int count = Remaining2414;
        if (count < 0x2001) Remaining2414 = 0;
        else { Remaining2414 = count - 0x2000; count = 0x2000; }
        var cursor = resource2428 ?? throw new NotSupportedException("WavePCM decode without resource.");
        io = cursor.Acquire();
        int read;
        try { read = mmioRead(mmio408, Data410, count); }
        finally { io = null; cursor.Release(); }
        if (read == count)
        {
            Length2410 = count;
            if (Remaining2414 != 0) return 1;
            Reset();
        }
        else { Reset(); Length2410 = 0; }
        return 0;
    }

    public int ReadLength() => Length2410; //00490270.
    public byte[] ReadData() => Data410; //00490260.

    //004902D0.
    public void Rewind()
    {
        RequireLive();
        Reset();
        var cursor = resource2428 ?? throw new NotSupportedException("WavePCM rewind without resource.");
        var handle = cursor.Acquire();
        try { handle.Seek(unchecked((int)EntryOffset2420), 0); }
        finally { cursor.Release(); }
        if (Initialize(cursor) == null) { diagnostic("WavePCM:rewind"); Reset(); }
    }

    internal uint DurationMilliseconds => format40C == null ? 0u : unchecked((uint)DataSize2418 * 1000u) / BitConverter.ToUInt32(format40C, 8); //00490280.
    internal uint AverageBytesPerSecond => format40C == null ? 0u : BitConverter.ToUInt32(format40C, 8); //004902B0.

    //00490760→00490360: reset, close resource, base destruction.
    public void Destroy()
    {
        if (retired) return;
        Reset();
        resource2428?.Close();
        retired = true;
        GC.KeepAlive(procedure);
    }
}
}
