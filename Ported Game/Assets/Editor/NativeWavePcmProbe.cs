#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEngine;

namespace Kamidori.Editor
{
// Scoped Unity-host proof496: managed WavePCM (004903D0/00490600/004902D0/...) on
// every SE*.WAV resource versus (a) real winmm on an independent memory file and
// (b) an independent managed RIFF chunk walk. Sound effects only; no voice/scene
// content, no playback, only hashes retained.
internal static class NativeWavePcmProbe
{
    // mmsystem.h declares MMIOINFO under pshpack1: byte packed on every ABI.
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private struct MmioInfo
    {
        internal uint Flags, IoProcCode; internal IntPtr IoProc; internal uint ErrorReturn; internal IntPtr Task;
        internal int BufferSize; internal IntPtr Buffer, Next, EndRead, EndWrite; internal int BufferOffset, DiskOffset;
        internal uint Info0, Info1, Info2, Reserved1, Reserved2; internal IntPtr Handle;
    }
    [StructLayout(LayoutKind.Sequential)] private struct ChunkInfo { internal uint Id, Size, Type, DataOffset, Flags; }
    [DllImport("winmm.dll")] private static extern IntPtr mmioOpenA(IntPtr fileName, ref MmioInfo info, uint flags);
    [DllImport("winmm.dll")] private static extern uint mmioClose(IntPtr mmio, uint flags);
    [DllImport("winmm.dll")] private static extern uint mmioDescend(IntPtr mmio, ref ChunkInfo chunk, IntPtr parent, uint flags);
    [DllImport("winmm.dll")] private static extern uint mmioDescend(IntPtr mmio, ref ChunkInfo chunk, ref ChunkInfo parent, uint flags);
    [DllImport("winmm.dll")] private static extern uint mmioAscend(IntPtr mmio, ref ChunkInfo chunk, uint flags);
    [DllImport("winmm.dll")] private static extern int mmioRead(IntPtr mmio, byte[] buffer, int count);

    [Serializable] private sealed class Row { public string name = "", sha256 = "", fmtSha256 = "", dataSha256 = ""; public int dataBytes, chunks; }
    [Serializable] private sealed class Result
    {
        public string status = "PASS_SCOPED_UNITY_NATIVE_WAVEPCM";
        public int checks, resources, totalDataBytes, totalChunks;
        public Row[] rows = new Row[0];
        public string editorVersion = Application.unityVersion;
        public string scope = "Unity editor Mono:managed WavePCM via real winmm custom I/O procedure on every SE*.WAV resource equals real winmm native-handle oracle and independent managed chunk walk;native0x2000 chunking,final status0 with data,rewind replay,single resource close. Hashes only;no playback,voices or scene content.";
    }
    private static string Hash(byte[] data) { using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(data)).Replace("-", string.Empty); }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] private static extern IntPtr CreateFileW(string name, uint access, uint share, IntPtr security, uint disposition, uint flags, IntPtr template);
    [DllImport("kernel32.dll")] private static extern bool SetFilePointerEx(IntPtr handle, long distance, IntPtr newPosition, uint method);
    [DllImport("kernel32.dll")] private static extern bool CloseHandle(IntPtr handle);
    // Native 004903D0 I/O mode: real winmm DOS procedure on a read-only handle of
    // the entry's source file positioned at the entry offset (adwInfo[0]=handle).
    private static (byte[] Format, byte[] Data) Winmm(VfsEntry entry)
    {
        var handle = CreateFileW(entry.SourcePath, 0x80000000, 1, IntPtr.Zero, 3, 0, IntPtr.Zero); // GENERIC_READ, FILE_SHARE_READ, OPEN_EXISTING.
        if (handle == new IntPtr(-1)) throw new Exception("oracle CreateFile");
        try
        {
            if (!SetFilePointerEx(handle, entry.Offset, IntPtr.Zero, 0)) throw new Exception("oracle seek");
            var info = new MmioInfo { Info0 = unchecked((uint)handle.ToInt64()) };
            var mmio = mmioOpenA(IntPtr.Zero, ref info, 0);
            if (mmio == IntPtr.Zero) throw new Exception("oracle mmioOpen");
            try
            {
                var riff = new ChunkInfo { Type = 0x45564157 };
                if (mmioDescend(mmio, ref riff, IntPtr.Zero, 0x20) != 0) throw new Exception("oracle RIFF");
                var fmt = new ChunkInfo { Id = 0x20746d66 };
                if (mmioDescend(mmio, ref fmt, ref riff, 0x10) != 0) throw new Exception("oracle fmt");
                var format = new byte[fmt.Size]; if (mmioRead(mmio, format, format.Length) != format.Length) throw new Exception("oracle fmt read");
                mmioAscend(mmio, ref fmt, 0);
                var data = new ChunkInfo { Id = 0x61746164 };
                if (mmioDescend(mmio, ref data, ref riff, 0x10) != 0) throw new Exception("oracle data");
                var payload = new byte[data.Size]; if (mmioRead(mmio, payload, payload.Length) != payload.Length) throw new Exception("oracle data read");
                return (format, payload);
            }
            finally { mmioClose(mmio, 0x10); }
        }
        finally { CloseHandle(handle); }
    }

    // Independent managed walk of top-level RIFF/WAVE subchunks (even padding).
    private static (byte[] Format, byte[] Data) Walk(byte[] b)
    {
        if (BitConverter.ToUInt32(b, 0) != 0x46464952 || BitConverter.ToUInt32(b, 8) != 0x45564157) throw new Exception("walk RIFF");
        long end = Math.Min(b.Length, 8L + BitConverter.ToUInt32(b, 4)); byte[]? format = null, data = null; long p = 12;
        while (p + 8 <= end && (format == null || data == null))
        {
            uint id = BitConverter.ToUInt32(b, (int)p), size = BitConverter.ToUInt32(b, (int)p + 4);
            if (id == 0x20746d66 && format == null) format = b.Skip((int)p + 8).Take((int)size).ToArray();
            else if (id == 0x61746164 && format != null && data == null) data = b.Skip((int)p + 8).Take((int)size).ToArray();
            p += 8 + ((size + 1) & ~1u);
        }
        return (format ?? throw new Exception("walk fmt"), data ?? throw new Exception("walk data"));
    }

    private static List<(int Status, byte[] Data)> Decode(Sys4NativeWavePcm wave)
    {
        var chunks = new List<(int, byte[])>();
        for (;;)
        {
            int status = wave.DecodeNext(); chunks.Add((status, wave.ReadData().Take(wave.ReadLength()).ToArray()));
            if (status == 0) return chunks;
            if (chunks.Count > 100000) throw new Exception("unbounded WavePCM");
        }
    }

    public static void Run()
    {
        var args = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(args, "-waveArtifacts"); if (index < 0 || index + 1 >= args.Length) throw new ArgumentException("-waveArtifacts required.");
        string output = args[index + 1], root = Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
        var result = new Result(); var rows = new List<Row>();
        void Check(bool value, string why) { result.checks++; if (!value) throw new Exception("WavePCM Unity contract:" + why); }
        var vfs = new LegacyGameVfs(Path.Combine(root, "Ported Game/Original Game"), Path.Combine(root, "Ported Game/Mods"), Path.Combine(root, "Ported Game/Remaster"));
        var index4 = Sys4IndexReader.Read(vfs.ReadAllBytes("SYS4INI.BIN"));
        for (int id = 0; id < index4.Entries.Count; id++)
        {
            var name = index4.Entries[id].Name;
            if (!name.StartsWith("SE", StringComparison.OrdinalIgnoreCase) || !name.EndsWith(".WAV", StringComparison.OrdinalIgnoreCase)) continue;
            var entry = vfs.ResolveNumeric(id); var bytes = entry.ReadAllBytes();
            var oracle = Winmm(entry); var walk = Walk(bytes);
            Check(oracle.Format.SequenceEqual(walk.Format) && oracle.Data.SequenceEqual(walk.Data), "winmm native-handle oracle equals independent chunk walk " + name);
            var diagnostics = new List<string>(); var resource = new Sys4NativePcmResource(id, name, bytes);
            var cursor = new Sys4NativeResourceCursor(resource, 0, () => diagnostics.Add("invalid close"));
            var wave = new Sys4NativeWavePcm(diagnostics.Add);
            var format = wave.Initialize(cursor) as Sys4NativeRawWaveFormat ?? throw new Exception("WavePCM format " + name);
            Check(format.Bytes.SequenceEqual(oracle.Format) && wave.DataSize2418 == oracle.Data.Length && wave.Remaining2414 == oracle.Data.Length && cursor.Active42C == 0, "Initialize fmt/data size and released cursor " + name);
            Check(wave.AverageBytesPerSecond == BitConverter.ToUInt32(oracle.Format, 8) && wave.DurationMilliseconds == unchecked((uint)oracle.Data.Length * 1000u) / BitConverter.ToUInt32(oracle.Format, 8), "native getters " + name);
            var first = Decode(wave);
            var expectedChunks = Math.Max(1, (oracle.Data.Length + 0x1FFF) / 0x2000);
            Check(first.Count == expectedChunks && first.Take(first.Count - 1).All(c => c.Status == 1 && c.Data.Length == 0x2000) && first[first.Count - 1].Status == 0, "native0x2000 chunking with final status0 " + name);
            Check(first.SelectMany(c => c.Data).SequenceEqual(oracle.Data) && wave.AverageBytesPerSecond == 0 && wave.DataSize2418 == 0, "decoded bytes equal oracle;final chunk resets fmt " + name);
            int afterEof = wave.DecodeNext();
            Check(afterEof == 0 && wave.ReadLength() == 0 && cursor.Active42C == 0, "post-EOF decode on closed MMIO returns0 with length0 " + name);
            wave.Rewind();
            var second = Decode(wave);
            Check(second.Count == first.Count && second.SelectMany(c => c.Data).SequenceEqual(oracle.Data) && cursor.Active42C == 0, "rewind replays identical stream " + name);
            wave.Destroy();
            Check(!cursor.HandlePresent && resource.Closes == 1 && diagnostics.Count == 0, "destruction closes resource once " + name);
            rows.Add(new Row { name = name, sha256 = Hash(bytes), fmtSha256 = Hash(oracle.Format), dataSha256 = Hash(oracle.Data), dataBytes = oracle.Data.Length, chunks = first.Count });
            result.resources++; result.totalDataBytes += oracle.Data.Length; result.totalChunks += first.Count;
        }
        Check(result.resources > 0 && rows.Any(r => r.name.Equals("SE020.WAV", StringComparison.OrdinalIgnoreCase)), "SE corpus includes authentic startup SE020");
        result.rows = rows.ToArray();
        Directory.CreateDirectory(output); File.WriteAllText(Path.Combine(output, "unity-wavepcm496.json"), JsonUtility.ToJson(result, true));
        Debug.Log("PASS native WavePCM Unity host:" + result.resources + " resources," + result.checks + " checks");
    }
}
}
