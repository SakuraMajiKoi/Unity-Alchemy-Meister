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
    // Read only one numeric setting from the S4IC trailer. Other values may
    // contain CP932 text and are skipped without decoding or publication.
    internal static int? ReadStartupInteger(byte[] data,string wantedKey)
    {
        if(data.Length<16||Encoding.ASCII.GetString(data,0,4)!="S4IC")
            throw new InvalidDataException("Startup settings require an S4IC catalog.");
        var triple=FindCompressionTriple(data);
        var blob=Lzss.Decompress(data.AsSpan(triple+12,checked((int)ReadU32(data,triple+8))),
            checked((int)ReadU32(data,triple)));
        return ReadStartupIntegerBlob(blob,wantedKey);
    }
    internal static int? ReadStartupIntegerBlob(byte[] blob,string wantedKey)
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
        int? result=null;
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
                if(result.HasValue)throw new InvalidDataException("Duplicate requested SYS4 startup setting.");
                var value=Encoding.ASCII.GetString(blob,cursor,end-cursor);
                if(!int.TryParse(value,System.Globalization.NumberStyles.AllowLeadingSign,
                    System.Globalization.CultureInfo.InvariantCulture,out var numeric))
                    throw new InvalidDataException("SYS4 startup setting is not an integer.");
                result=numeric;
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

        var triple = FindCompressionTriple(data);
        var expandedLength = checked((int)ReadU32(data, triple));
        var compressedLength = checked((int)ReadU32(data, triple + 8));
        var blob = Lzss.Decompress(data.AsSpan(triple + 12, compressedLength), expandedLength);
        return ParseBlob(blob);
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

internal static class Lzss
{
    public static byte[] Decompress(ReadOnlySpan<byte> input, int expectedLength)
    {
        const int windowSize = 4096;
        const int maxMatch = 18;
        var output = new byte[expectedLength];
        var window = new byte[windowSize];
        var windowCursor = windowSize - maxMatch;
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
                window[windowCursor] = value;
                windowCursor = (windowCursor + 1) % windowSize;
                continue;
            }
            if (inputCursor + 1 >= input.Length)
                break;
            var first = input[inputCursor++];
            var second = input[inputCursor++];
            var position = first | ((second & 0xF0) << 4);
            var length = (second & 0x0F) + 3;
            for (var i = 0; i < length && outputCursor < output.Length; i++)
            {
                var value = window[(position + i) % windowSize];
                output[outputCursor++] = value;
                window[windowCursor] = value;
                windowCursor = (windowCursor + 1) % windowSize;
            }
        }
        if (outputCursor != output.Length)
            throw new InvalidDataException($"LZSS output short: {outputCursor}/{output.Length}.");
        return output;
    }
}
}
