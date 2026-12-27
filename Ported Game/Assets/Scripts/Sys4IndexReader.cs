#nullable enable annotations
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Kamidori.Vfs
{

internal sealed class Sys4Entry
{
    public string Name { get; }
    public int ArchiveIndex { get; }
    public long Offset { get; }
    public int Length { get; }

    public Sys4Entry(string name, int archiveIndex, long offset, int length)
    {
        Name = name;
        ArchiveIndex = archiveIndex;
        Offset = offset;
        Length = length;
    }
}

internal sealed class Sys4Index
{
    public IReadOnlyList<string> Archives { get; }
    public IReadOnlyList<Sys4Entry> Entries { get; }

    public Sys4Index(IReadOnlyList<string> archives, IReadOnlyList<Sys4Entry> entries)
    {
        Archives = archives;
        Entries = entries;
    }
}

internal static class Sys4IndexReader
{
    //00409D50 -> 0046A4B0: catalog is followed by a presence word and two
    //count-prefixed native music vectors. The presence word is tested >0;
    //it is not a native seek length. Never decode unrelated settings here.
    internal static Sys4NativeIndexMusic ReadNativeMusic(byte[] data)
    {
        if(data.Length<16||Encoding.ASCII.GetString(data,0,4)!="S4IC")
            throw new InvalidDataException("Native music tables require an S4IC catalog.");
        return ReadNativeMusicBlob(Expanded972(data).Blob);
    }
    internal static Sys4NativeIndexMusic ReadNativeMusicBlob(byte[] blob)
    {
        int cursor=0;
        int Word()
        {
            if(cursor<0||cursor>blob.Length-4)throw new InvalidDataException("Truncated native music table.");
            var value=unchecked((int)ReadU32(blob,cursor));cursor+=4;return value;
        }
        void Skip(long bytes)
        {
            if(bytes<0||bytes>blob.Length-cursor)throw new InvalidDataException("Truncated native music catalog prefix.");
            cursor+=(int)bytes;
        }
        var archives=Word();
        if(archives<1||archives>256)throw new InvalidDataException("Invalid native music archive count.");
        Skip(archives*256L);
        var entries=unchecked((uint)Word());Skip(entries*80L);
        var start=cursor;var presence=Word();
        uint[] Vector()
        {
            var count=Word();
            if(count<=0)return Array.Empty<uint>(); // Native signed JLE.
            if(count>(blob.Length-cursor)/4)throw new InvalidDataException("Truncated native music words.");
            var values=new uint[count];
            for(var i=0;i<count;i++)values[i]=unchecked((uint)Word());
            return values;
        }
        var first=Array.Empty<uint>();var pcm=Array.Empty<uint>();
        if(presence>0){first=Vector();pcm=Vector();}
        return new Sys4NativeIndexMusic(first,pcm,presence,start,cursor);
    }
    // Read only one numeric setting from the S4IC trailer. Other values may
    // contain CP932 text and are skipped without decoding or publication.
    internal static int? ReadStartupInteger(byte[] data,string wantedKey)
    {
        if(data.Length<16||Encoding.ASCII.GetString(data,0,4)!="S4IC")
            throw new InvalidDataException("Startup settings require an S4IC catalog.");
        return ReadStartupIntegerBlob(Expanded972(data).Blob,wantedKey);
    }
    // For several settings of one file: decompress once, then ReadStartupIntegerBlob. The bytes are shared: never write to them.
    internal static byte[] ReadStartupBlob(byte[] data)
    {
        if(data.Length<16||Encoding.ASCII.GetString(data,0,4)!="S4IC")
            throw new InvalidDataException("Startup settings require an S4IC catalog.");
        return Expanded972(data).Blob;
    }
    internal static int? ReadStartupIntegerBlob(byte[] blob,string wantedKey)
    {
        var raw=ReadStartupValueBlob(blob,wantedKey);
        if(raw==null)return null;
        if(!int.TryParse(Encoding.ASCII.GetString(raw),System.Globalization.NumberStyles.AllowLeadingSign,
            System.Globalization.CultureInfo.InvariantCulture,out var numeric))
            throw new InvalidDataException("SYS4 startup setting is not an integer.");
        return numeric;
    }
    //Metadata only; callers keep unrecognized original values internal.
    internal static byte[]? ReadStartupValue(byte[] data,string wantedKey)
    {
        if(data.Length<16||Encoding.ASCII.GetString(data,0,4)!="S4IC")
            throw new InvalidDataException("Startup settings require an S4IC catalog.");
        return ReadStartupValueBlob(Expanded972(data).Blob,wantedKey);
    }
    internal static byte[]? ReadStartupValueBlob(byte[] blob,string wantedKey)
    {
        var values=ReadStartupValuesBlob(blob,wantedKey,false);
        return values.Count==0?null:values[0];
    }
    // Some native settings (VALIDFONTCHECKER) intentionally repeat. Preserve
    // their raw byte order without weakening duplicate rejection for old readers.
    internal static IReadOnlyList<byte[]> ReadStartupValues(byte[] data,string wantedKey)
    {
        if(data.Length<16||Encoding.ASCII.GetString(data,0,4)!="S4IC")
            throw new InvalidDataException("Startup settings require an S4IC catalog.");
        return ReadStartupValuesBlob(Expanded972(data).Blob,wantedKey,true);
    }
    internal static IReadOnlyList<byte[]> ReadStartupValuesBlob(byte[] blob,string wantedKey)
        =>ReadStartupValuesBlob(blob,wantedKey,true);
    private static List<byte[]> ReadStartupValuesBlob(byte[] blob,string wantedKey,bool allowRepeated)
    {
        int cursor=0;
        uint Word()
        {
            if(cursor<0||cursor>blob.Length-4)throw new InvalidDataException("Truncated SYS4 startup settings.");
            var value=ReadU32(blob,cursor);cursor+=4;return value;
        }
        void Skip(long count)
        {
            if(count<0||count>blob.Length-cursor)throw new InvalidDataException("Truncated SYS4 startup settings.");
            cursor+=(int)count;
        }
        var archives=Word();
        if(archives==0||archives>256)throw new InvalidDataException("Invalid SYS4 archive count.");
        Skip(archives*256L);var entries=Word();Skip(entries*80L);
        var metadata=Word();Skip(metadata);var stringBytes=Word();var count=Word();
        if(stringBytes!=blob.Length-cursor||count>stringBytes/2)
            throw new InvalidDataException("Invalid SYS4 settings trailer bounds.");
        var result=new List<byte[]>();
        int ReadEnd()
        {
            var end=Array.IndexOf(blob,(byte)0,cursor);
            if(end<0)throw new InvalidDataException("Unterminated SYS4 startup setting.");
            return end;
        }
        for(uint index=0;index<count;index++)
        {
            var end=ReadEnd();var key=Encoding.ASCII.GetString(blob,cursor,end-cursor);cursor=end+1;
            end=ReadEnd();
            if(string.Equals(key,wantedKey,StringComparison.OrdinalIgnoreCase))
            {
                if(!allowRepeated&&result.Count!=0)throw new InvalidDataException("Duplicate requested SYS4 startup setting.");
                result.Add(blob.AsSpan(cursor,end-cursor).ToArray());
            }
            cursor=end+1;
        }
        if(cursor!=blob.Length)throw new InvalidDataException("Surplus SYS4 settings trailer bytes.");
        return result;
    }
    public static Sys4Index Read(byte[] data)
    {
        if (data.Length < 16 || Encoding.ASCII.GetString(data, 0, 4) is not ("S4IC" or "S4AC"))
            throw new InvalidDataException("Only compressed SYS4 S4IC/S4AC indexes are supported.");

        var expanded = Expanded972(data);
        return expanded.Index ??= ParseBlob(expanded.Blob);
    }

    // 972: a load asks the same catalogue about eight times (sound, screen size, fonts, message settings, callbacks, sources) and expanded it
    // each time. The last few catalogues stay expanded in this process; the key is the complete input, compared byte by byte with a private
    // copy, so other bytes are always expanded. The expanded bytes and the parsed index are only read. A failure is never kept.
    private sealed class Expansion972
    {
        internal readonly byte[] Input, Blob; internal volatile Sys4Index? Index;
        internal Expansion972(byte[] input, byte[] blob) { Input = input; Blob = blob; }
    }
    private const int Kept972 = 4, LargestInput972 = 4 << 20; // host memory bounds: the installation has one catalogue and three appends
    private static readonly List<Expansion972> kept972 = new();
    internal static bool DiagnosticOriginal972; internal static long Expansions972; // tests
    internal static void Forget972() { lock (kept972) kept972.Clear(); }
    private static Expansion972 Expanded972(byte[] data)
    {
        if (!DiagnosticOriginal972)
            lock (kept972)
                for (var n = 0; n < kept972.Count; n++)
                    if (kept972[n] is var known && known.Input.AsSpan().SequenceEqual(data))
                    {
                        if (n != 0) { kept972.RemoveAt(n); kept972.Insert(0, known); }
                        return known;
                    }
        var triple = FindCompressionTriple(data);
        var expandedLength = checked((int)ReadU32(data, triple));
        var compressedLength = checked((int)ReadU32(data, triple + 8));
        var blob = Lzss.Decompress(data.AsSpan(triple + 12, compressedLength), expandedLength);
        System.Threading.Interlocked.Increment(ref Expansions972);
        if (DiagnosticOriginal972 || data.Length > LargestInput972) return new Expansion972(data, blob);
        var made = new Expansion972((byte[])data.Clone(), blob);
        lock (kept972) { if (kept972.Count == Kept972) kept972.RemoveAt(Kept972 - 1); kept972.Insert(0, made); }
        return made;
    }

    private static int FindCompressionTriple(byte[] data)
    {
        for (var offset = 8; offset + 12 <= data.Length && offset < 0x400; offset += 4)
        {
            var a = ReadU32(data, offset);
            var b = ReadU32(data, offset + 4);
            var c = ReadU32(data, offset + 8);
            var remaining = data.Length - offset - 12;
            if (a == b && a is > 0 and < 0x10000000 && c > 0 && c <= remaining && remaining - c < 0x40)
                return offset;
        }
        throw new InvalidDataException("SYS4 compression header not found.");
    }

    private static Sys4Index ParseBlob(byte[] blob)
    {
        var archiveCount = checked((int)ReadU32(blob, 0));
        if (archiveCount is < 1 or > 256)
            throw new InvalidDataException($"Invalid archive count: {archiveCount}");

        var archives = new List<string>(archiveCount);
        for (var i = 0; i < archiveCount; i++)
            archives.Add(ReadName(blob.AsSpan(4 + i * 0x100, 0x100)));

        var countOffset = 4 + archiveCount * 0x100;
        var entryCount = checked((int)ReadU32(blob, countOffset));
        var entries = new List<Sys4Entry>(entryCount);
        var cursor = countOffset + 4;
        for (var i = 0; i < entryCount; i++, cursor += 0x50)
        {
            if (cursor + 0x50 > blob.Length)
                throw new InvalidDataException($"Truncated SYS4 entry table at {i}/{entryCount}.");
            var name = ReadName(blob.AsSpan(cursor, 0x40));
            var archiveIndex = checked((int)ReadU32(blob, cursor + 0x40));
            var offset = ReadU32(blob, cursor + 0x48);
            var length = checked((int)ReadU32(blob, cursor + 0x4C));
            if (archiveIndex < 0 || archiveIndex >= archives.Count)
                throw new InvalidDataException($"Invalid archive index {archiveIndex} for {name}.");
            entries.Add(new Sys4Entry(name, archiveIndex, offset, length));
        }
        return new Sys4Index(archives, entries);
    }

    private static uint ReadU32(ReadOnlySpan<byte> data, int offset) =>
        BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset, 4));

    private static string ReadName(ReadOnlySpan<byte> bytes)
    {
        var end = bytes.IndexOf((byte)0);
        if (end >= 0)
            bytes = bytes[..end];
        return Encoding.ASCII.GetString(bytes);
    }
}

internal sealed class Sys4NativeIndexMusic
{
    internal IReadOnlyList<uint> FirstBackendWords { get; }
    internal IReadOnlyList<uint> PcmBackendWords { get; }
    internal int PresenceWord { get; }
    internal int StartOffset { get; }
    internal int EndOffset { get; }
    internal Sys4NativeIndexMusic(uint[] first,uint[] pcm,int presence,int start,int end)
    {
        FirstBackendWords=Array.AsReadOnly(first);PcmBackendWords=Array.AsReadOnly(pcm);
        PresenceWord=presence;StartOffset=start;EndOffset=end;
    }
}

internal static class Lzss
{
    public static byte[] Decompress(ReadOnlySpan<byte> input, int expectedLength)
    {
        var output = new byte[expectedLength];
        Decompress(input, output, expectedLength);
        return output;
    }

    // 963: into the first length bytes of the caller's array; its former contents are never read.
    internal static void Decompress(ReadOnlySpan<byte> input, byte[] buffer, int length963)
    {
        const int windowSize = 4096;
        const int maxMatch = 18;
        var output = new Span<byte>(buffer, 0, length963);
        // The 4096-byte window always holds the last output bytes (zero before
        // the first), so matches copy from the output itself.
        const int windowStart = windowSize - maxMatch;
        var inputCursor = 0;
        var outputCursor = 0;
        uint flags = 0;

        while (inputCursor < input.Length && outputCursor < output.Length)
        {
            flags >>= 1;
            if ((flags & 0x100) == 0)
                flags = (uint)(input[inputCursor++] | 0xFF00);
            if ((flags & 1) != 0)
            {
                var value = input[inputCursor++];
                output[outputCursor++] = value;
                continue;
            }
            if (inputCursor + 1 >= input.Length)
                break;
            var first = input[inputCursor++];
            var second = input[inputCursor++];
            var position = first | ((second & 0xF0) << 4);
            var length = (second & 0x0F) + 3;
            var distance = (windowStart + outputCursor - position) & (windowSize - 1);
            if (distance == 0) distance = windowSize;
            var end = Math.Min(outputCursor + length, output.Length);
            for (var source = outputCursor - distance; outputCursor < end; source++)
                output[outputCursor++] = source < 0 ? (byte)0 : output[source];
        }
        if (outputCursor != output.Length)
            throw new InvalidDataException($"LZSS output short: {outputCursor}/{output.Length}.");
    }
}
}
