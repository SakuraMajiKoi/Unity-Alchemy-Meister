#nullable enable
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace Kamidori.Scripting
{

public sealed class Sys4FormatException : Exception
{
    public Sys4FormatException(string message) : base(message) { }
}

public readonly struct Sys4Table
{
    public uint Length { get; }
    public uint WordOffset { get; }
    public int ByteOffset { get; }
    public int ByteEnd { get; }

    public Sys4Table(uint length, uint wordOffset, int headerLength, int fileLength)
    {
        Length = length;
        WordOffset = wordOffset;
        var byteOffset = checked((long)headerLength + (long)wordOffset * 4);
        var byteEnd = checked(byteOffset + (long)length * 4);
        if (byteOffset < headerLength || byteEnd > fileLength)
            throw new Sys4FormatException($"SYS4 table outside file: offset=0x{byteOffset:X}, length={length}.");
        ByteOffset = (int)byteOffset;
        ByteEnd = (int)byteEnd;
    }
}

public sealed class Sys4Header
{
    public const int Size = 0x3C;
    public string Signature { get; }
    public int EngineVersion { get; }
    public uint LocalInteger1 { get; }
    public uint LocalFloats { get; }
    public uint LocalStrings1 { get; }
    public uint LocalInteger2 { get; }
    public uint UnknownData { get; }
    public uint LocalStrings2 { get; }
    public uint SubHeaderLength { get; }
    public IReadOnlyList<Sys4Table> Tables { get; }

    private Sys4Header(string signature, int engineVersion, uint[] fields, IReadOnlyList<Sys4Table> tables)
    {
        Signature = signature;
        EngineVersion = engineVersion;
        LocalInteger1 = fields[0];
        LocalFloats = fields[1];
        LocalStrings1 = fields[2];
        LocalInteger2 = fields[3];
        UnknownData = fields[4];
        LocalStrings2 = fields[5];
        SubHeaderLength = fields[6];
        Tables = tables;
    }

    public static Sys4Header Parse(byte[] data)
    {
        if (data.Length < Size)
            throw new Sys4FormatException($"SYS4 header truncated: {data.Length}/{Size} bytes.");
        if (data[0] != (byte)'S' || data[1] != (byte)'Y' || data[2] != (byte)'S' || data[3] != (byte)'4')
            throw new Sys4FormatException("Expected ASCII SYS4 signature.");

        var signature = Encoding.ASCII.GetString(data, 0, 8);
        var engineVersion = 0;
        for (var i = 4; i < 8 && data[i] is >= (byte)'0' and <= (byte)'9'; i++)
            engineVersion = checked(engineVersion * 10 + data[i] - (byte)'0');

        var fields = new uint[13];
        for (var i = 0; i < fields.Length; i++)
            fields[i] = ReadU32(data, 8 + i * 4);
        if (fields[6] != 0x1C)
            throw new Sys4FormatException($"Unexpected SYS4 sub-header length: 0x{fields[6]:X}.");

        var tables = new[]
        {
            new Sys4Table(fields[7], fields[8], Size, data.Length),
            new Sys4Table(fields[9], fields[10], Size, data.Length),
            new Sys4Table(fields[11], fields[12], Size, data.Length)
        };
        return new Sys4Header(signature, engineVersion, fields, tables);
    }

    internal static uint ReadU32(byte[] data, int offset)
    {
        if (offset < 0 || offset + 4 > data.Length)
            throw new Sys4FormatException($"Unexpected end of SYS4 data at 0x{offset:X}.");
        return (uint)(data[offset] | data[offset + 1] << 8 | data[offset + 2] << 16 | data[offset + 3] << 24); // 964: no span; a start reads 2.5 million of these
    }
}

public readonly struct Sys4Argument
{
    public uint Type { get; }
    public uint RawValue { get; }

    public Sys4Argument(uint type, uint rawValue)
    {
        Type = type;
        RawValue = rawValue;
    }
}

public sealed class Sys4Instruction
{
    private readonly Sys4Argument[] _arguments;
    public int ByteOffset { get; }
    public uint WordOffset => (uint)((ByteOffset - Sys4Header.Size) / 4);
    public uint Opcode { get; }
    public string Label { get; }
    public IReadOnlyList<Sys4Argument> Arguments => _view ??= Array.AsReadOnly(_arguments); // 964: made when asked; most instructions are never asked
    private IReadOnlyList<Sys4Argument>? _view;
    internal int ArgumentCount => _arguments.Length;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal Sys4Argument Argument(int index) => _arguments[index];

    public Sys4Instruction(int byteOffset, uint opcode, string label, IReadOnlyList<Sys4Argument> arguments)
    {
        ByteOffset = byteOffset;
        Opcode = opcode;
        Label = label;
        _arguments=new Sys4Argument[arguments.Count];
        for(var index=0;index<_arguments.Length;index++)_arguments[index]=arguments[index];
    }
    // 964: for the parser, which hands over its own new array.
    internal Sys4Instruction(int byteOffset, in Sys4OpcodeDefinition definition, Sys4Argument[] owned)
    {
        ByteOffset = byteOffset;
        Opcode = definition.Opcode;
        Label = definition.Label;
        _arguments = owned;
    }
}

public sealed class Sys4DataArray
{
    public uint WordOffset { get; }
    public int ByteOffset { get; }
    public IReadOnlyList<int> Values { get; }

    public Sys4DataArray(uint wordOffset, int byteOffset, int[] values)
    {
        WordOffset = wordOffset;
        ByteOffset = byteOffset;
        Values = Array.AsReadOnly((int[])values.Clone());
    }
}

public sealed class Sys4Script
{
    private readonly Dictionary<int,Sys4Instruction> _instructionIndex;
    private readonly Sys4Instruction?[]? _wordIndex;
    internal Sys4IntegerProgram? IntegerProgram { get; }
    public Sys4Header Header { get; }
    public IReadOnlyList<Sys4Instruction> Instructions { get; }
    internal IReadOnlyDictionary<int,Sys4Instruction> InstructionIndex { get; }
    public int InstructionDataEnd { get; }
    public IReadOnlyDictionary<uint, Sys4DataArray> DataArrays { get; }
    public IReadOnlyDictionary<uint, string> DataStrings { get; }
    // Footer table 1 (header 0x24/0x28): loader 0040E6B0 binds it to context
    // 57FF4 (length) / 57FF8 (pointer); values are the script's 0x71 block word offsets.
    public IReadOnlyList<int> BlockTable { get; }
    // The other two native footer tables, retained from the same immutable
    // parse for context capture. Old synthetic constructors leave them unknown.
    internal IReadOnlyList<int> CodeTable944 { get; }
    internal IReadOnlyList<int> ReturnTable944 { get; }
    internal bool FooterTablesKnown944 { get; }

    public Sys4Script(Sys4Header header, IReadOnlyList<Sys4Instruction> instructions, int instructionDataEnd,
        IReadOnlyDictionary<uint, Sys4DataArray>? dataArrays = null,
        IReadOnlyDictionary<uint, string>? dataStrings = null,
        IReadOnlyList<int>? blockTable = null,
        IReadOnlyList<int>? codeTable944 = null,IReadOnlyList<int>? returnTable944 = null)
    {
        Header = header;
        BlockTable = blockTable == null ? Array.Empty<int>() : Array.AsReadOnly(new List<int>(blockTable).ToArray());
        CodeTable944=codeTable944==null?Array.Empty<int>():Array.AsReadOnly(new List<int>(codeTable944).ToArray());
        ReturnTable944=returnTable944==null?Array.Empty<int>():Array.AsReadOnly(new List<int>(returnTable944).ToArray());
        FooterTablesKnown944=blockTable!=null&&codeTable944!=null&&returnTable944!=null;
        if(FooterTablesKnown944&&(BlockTable.Count!=header.Tables[0].Length||CodeTable944.Count!=header.Tables[1].Length||ReturnTable944.Count!=header.Tables[2].Length))
            throw new ArgumentException("Native footer snapshots must match the parsed header extents.");
        var frozenInstructions=new Sys4Instruction[instructions.Count];
        var instructionIndex=new Dictionary<int,Sys4Instruction>(instructions.Count);
        for(var index=0;index<instructions.Count;index++)
        {
            var instruction=instructions[index];
            frozenInstructions[index]=instruction;
            // Preserve the VM's previous last-offset-wins indexing contract.
            instructionIndex[instruction.ByteOffset]=instruction;
        }
        Instructions=Array.AsReadOnly(frozenInstructions);
        InstructionIndex=new ReadOnlyDictionary<int,Sys4Instruction>(instructionIndex);
        _instructionIndex=instructionIndex;
        // Immutable address projection. Allocate only for a reasonably dense,
        // aligned document; arbitrary synthetic offsets retain dictionary path.
        var largest=0;var aligned=true;
        foreach(var offset in instructionIndex.Keys)
        {if(offset<0||(offset&3)!=0)aligned=false;largest=Math.Max(largest,offset);}
        var words=(long)largest/4+1;
        if(aligned&&words<=Math.Max(16L,instructionIndex.Count*16L))
        {
            _wordIndex=new Sys4Instruction?[checked((int)words)];
            foreach(var pair in instructionIndex)_wordIndex[pair.Key/4]=pair.Value;
            IntegerProgram=new Sys4IntegerProgram(frozenInstructions,_wordIndex.Length);
        }
        InstructionDataEnd = instructionDataEnd;
        DataArrays = new ReadOnlyDictionary<uint, Sys4DataArray>(
            dataArrays == null
                ? new Dictionary<uint, Sys4DataArray>()
                : new Dictionary<uint, Sys4DataArray>(dataArrays));
        DataStrings = new ReadOnlyDictionary<uint, string>(
            dataStrings == null
                ? new Dictionary<uint, string>()
                : new Dictionary<uint, string>(dataStrings));
    }


    public bool TryGetDataArray(uint wordOffset, out Sys4DataArray array) =>
        DataArrays.TryGetValue(wordOffset, out array!);
    public bool TryGetDataString(uint wordOffset, out string value) =>
        DataStrings.TryGetValue(wordOffset, out value!);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool TryGetInstruction(int offset,out Sys4Instruction instruction)
    {
        if(_wordIndex==null)return _instructionIndex.TryGetValue(offset,out instruction!);
        instruction=null!;
        if((offset&3)!=0||(uint)(offset>>2)>=(uint)_wordIndex.Length)return false;
        instruction=_wordIndex[offset>>2]!;return instruction!=null;
    }
}

public static class Sys4ScriptParser
{
    public static Sys4Script Parse(byte[] data)
    {
        var header = Sys4Header.Parse(data);
        var instructionEnd = Math.Min(header.Tables[0].ByteOffset,
            Math.Min(header.Tables[1].ByteOffset, header.Tables[2].ByteOffset));
        var footerEnd = instructionEnd;
        var position = Sys4Header.Size;
        var instructions = new List<Sys4Instruction>(2048);
        var dataArrays = new Dictionary<uint, Sys4DataArray>();
        var dataStrings = new Dictionary<uint, string>();

        while (position < instructionEnd)
        {
            var instructionOffset = position;
            var opcode = Sys4Header.ReadU32(data, position);
            position += 4;
            if (opcode == 0)
                throw new Sys4FormatException($"Zero opcode at 0x{instructionOffset:X}.");
            if (!Sys4StartupOpcodeCatalog.TryGet(opcode, out var definition))
                throw new Sys4FormatException($"Unknown startup opcode 0x{opcode:X} at 0x{instructionOffset:X}.");

            var arguments = definition.ArgumentCount == 0 ? Array.Empty<Sys4Argument>() : new Sys4Argument[definition.ArgumentCount];
            for (var index = 0; index < arguments.Length; index++)
            {
                var type = Sys4Header.ReadU32(data, position);
                var rawValue = Sys4Header.ReadU32(data, position + 4);
                position += 8;
                ValidateArgumentType(type, instructionOffset, index);
                arguments[index] = new Sys4Argument(type, rawValue);

                if (type == 2)
                {
                    var stringOffset = CheckedDataOffset(rawValue, data.Length, "string");
                    var stringEnd = Array.IndexOf(data, (byte)0xFF, stringOffset);
                    if (stringEnd < 0)
                        throw new Sys4FormatException($"Unterminated SYS4 string at 0x{stringOffset:X}.");
                    if (!dataStrings.ContainsKey(rawValue))
                    {
                        var decoded = new byte[stringEnd - stringOffset];
                        for (var byteIndex = 0; byteIndex < decoded.Length; byteIndex++)
                            decoded[byteIndex] = (byte)(data[stringOffset + byteIndex] ^ 0xFF);
                        dataStrings.Add(rawValue, Sys4TextEncoding.ShiftJis.GetString(decoded));
                    }
                    instructionEnd = Math.Min(instructionEnd, stringOffset);
                }
                else if (opcode == 0x64 && index == 1)
                {
                    var arrayOffset = CheckedDataOffset(rawValue, data.Length, "array");
                    var length = Sys4Header.ReadU32(data, arrayOffset);
                    var arrayEnd = (long)arrayOffset + 4L + (long)length * 4;
                    if (length > int.MaxValue || arrayEnd > footerEnd)
                        throw new Sys4FormatException($"SYS4 array outside file at 0x{arrayOffset:X}.");
                    var values = new int[(int)length];
                    for (var valueIndex = 0; valueIndex < values.Length; valueIndex++)
                        values[valueIndex] = unchecked((int)Sys4Header.ReadU32(data, arrayOffset + 4 + valueIndex * 4));
                    if (!dataArrays.ContainsKey(rawValue))
                        dataArrays.Add(rawValue, new Sys4DataArray(rawValue, arrayOffset, values));
                    instructionEnd = Math.Min(instructionEnd, arrayOffset);
                }
            }

            if (position > instructionEnd)
                throw new Sys4FormatException($"Instruction at 0x{instructionOffset:X} overlaps data footer.");
            instructions.Add(new Sys4Instruction(instructionOffset, definition, arguments));
        }

        if (position != instructionEnd)
            throw new Sys4FormatException($"Instruction stream ended at 0x{position:X}, expected 0x{instructionEnd:X}.");
        var blockTable = new int[header.Tables[0].Length];
        for (var index = 0; index < blockTable.Length; index++)
            blockTable[index] = unchecked((int)Sys4Header.ReadU32(data, header.Tables[0].ByteOffset + index * 4));
        int[] Footer944(int table)
        {
            var values=new int[header.Tables[table].Length];
            for(var index=0;index<values.Length;index++)values[index]=unchecked((int)Sys4Header.ReadU32(data,header.Tables[table].ByteOffset+index*4));
            return values;
        }
        return new Sys4Script(header, instructions, instructionEnd, dataArrays, dataStrings, blockTable,Footer944(1),Footer944(2));
    }

    private static int CheckedDataOffset(uint wordOffset, int fileLength, string kind)
    {
        var offset = checked((long)Sys4Header.Size + (long)wordOffset * 4);
        if (offset < Sys4Header.Size || offset >= fileLength)
            throw new Sys4FormatException($"SYS4 {kind} offset outside file: 0x{offset:X}.");
        return (int)offset;
    }

    private static void ValidateArgumentType(uint type, int instructionOffset, int argumentIndex)
    {
        if (type <= 0xE || type is 0x8003 or 0x8005 or 0x8009 or 0x800B)
            return;
        throw new Sys4FormatException(
            $"Unknown argument type 0x{type:X} at instruction 0x{instructionOffset:X}, argument {argumentIndex}.");
    }
}

public readonly struct Sys4OpcodeDefinition
{
    public uint Opcode { get; }
    public string Label { get; }
    public int ArgumentCount { get; }

    public Sys4OpcodeDefinition(uint opcode, string label, int argumentCount)
    {
        Opcode = opcode;
        Label = label;
        ArgumentCount = argumentCount;
    }
}

// Curated interface facts for opcodes present in verified Kamidori GAMESTART.BIN and SC0000.BIN.
// Labels remain numeric unless behavior is independently understood.
internal static class Sys4StartupOpcodeCatalog
{
    // 964: the table below, looked up once per opcode.
    private static readonly Sys4OpcodeDefinition[] known964 = Known964();
    private static Sys4OpcodeDefinition[] Known964()
    {
        var all = new Sys4OpcodeDefinition[0x400];
        for (uint opcode = 0; opcode < all.Length; opcode++) if (Find(opcode, out var one)) all[opcode] = one;
        return all;
    }
    public static bool TryGet(uint opcode, out Sys4OpcodeDefinition definition)
    {
        if (opcode >= (uint)known964.Length) return Find(opcode, out definition);
        definition = known964[opcode]; return definition.Label != null;
    }
    private static bool Find(uint opcode, out Sys4OpcodeDefinition definition)
    {
        var argumentCount = opcode switch
        {
            // Effective SYSTEM4/TITLE framing, independently matched against
            // native dispatch/catalog and Readable listings in startup324/333.
            // Parsing these commands does not enable unrecovered VM semantics.
            0x6 => 2, 0x79 => 3, 0x10B => 2, 0x10C => 2, 0x130 => 1,
            0x20F => 3, 0x210 => 1, 0x211 => 1,
            0x1B1 => 1, 0x1B4 => 0, 0x1C1 => 3, 0x212 => 2, 0x213 => 3,
            0x248 => 1, 0x25A => 1, 0x2BC => 11, 0x2DB => 1,
            // Scenario-script framing (fixed u32 tag/value pairs;native wrappers 422ED0/422F60/421C60/42B230/41B070/421940),
            // from coordination responses codex-response-dc2b799e/e726868b/c525d2f0/01908dad/4abbbeba/ff12d0d1 and re-checked
            // against every effective SCINIT event-table scenario (ScenarioInventory518). Workers stay unrecovered:execution fails closed.
            0x24F => 10, 0x250 => 10, 0x234 => 5, 0x227 => 6, 0x27 => 4, 0x22E => 6,
            // codex-response-10467389/f9c1c632/63a0be47 (wrappers 417560/42A9F0/41F980),re-checked by whole-corpus parse (ScenarioInventory520).
            0xFA => 0, 0x147 => 6, 0x137 => 1,
            0x241 => 5, // codex-response-8ee96e51 (handler 422610;CALLBACK_LOAD@0x5DC tags 12/12/12/0/9),parse-only.
            // Resource109 (SC0000) literal call-script closure framing, native catalog arity matched
            // against all 64 identical-SHA Readable listings (Audit-NativeScenarioClosure504).
            0x32 => 10, 0x19E => 2, 0x1A0 => 9, 0x1A1 => 2, 0x1AB => 2, 0x1AC => 3, 0x1AE => 3, 0x1AF => 3,
            0x1BD => 1, 0x1C8 => 2, 0x1D1 => 5, 0x1D4 => 4, 0x233 => 5,
            0x1 => 0, 0x2 => 0, 0x3 => 1, 0x5 => 0, 0x8 => 1, 0x9 => 0, 0x21 => 2, 0x22 => 2, 0x24 => 2, 0x25 => 3, 0x28 => 4,
            0x50 => 3, 0x51 => 3, 0x52 => 3, 0x53 => 3, 0x54 => 3, 0x55 => 2,
            0x56 => 3, 0x57 => 3, 0x58 => 3, 0x59 => 3, 0x5A => 3, 0x5B => 3, 0x5C => 3,
            0x5D => 3, 0x5E => 3, 0x5F => 3, 0x60 => 2, 0x61 => 3, 0x63 => 2, 0x64 => 2,
            0x6C => 2, 0x6E => 2, 0x6F => 1, 0x70 => 5, 0x71 => 1, 0x72 => 1, 0x75 => 1,
            0x76 => 1, 0x77 => 1, 0x78 => 1, 0x7A => 3, 0x7B => 2, 0x7C => 0,
            0x7F => 1, 0x80 => 1, 0x82 => 5, 0x83 => 3, 0x85 => 0, 0x86 => 1, 0x87 => 0, 0x88 => 1, 0x8B => 1, 0x8C => 1, 0x8F => 1, 0x90 => 7,
            0x93 => 0, 0x94 => 0, 0x97 => 5, 0xA0 => 3, 0xA1 => 0, 0xA2 => 2, 0xA3 => 2, 0xAE => 0,
            0xB4 => 2, 0xB5 => 1, 0xB6 => 1, 0xB7 => 1, 0xB8 => 0, 0xB9 => 1, 0xBA => 1, 0xBF => 1,
            0xC0 => 1, 0xC2 => 2, 0xC4 => 1, 0xC5 => 2, 0xC6 => 2, 0xC7 => 2,
            0xC8 => 1, 0xCC => 2, 0xCD => 0, 0xD0 => 1,
            0xD3 => 0, 0xD4 => 4, 0xD5 => 1, 0xD6 => 6, 0xD9 => 0,
            0xFB => 2, 0xFE => 1, 0xFF => 0, 0x100 => 0, 0x101 => 0, 0x106 => 1, 0x107 => 2, 0x108 => 1, 0x109 => 2, 0x10A => 2, 0x10D => 1,
            0x12C => 5, 0x12E => 8, 0x12F => 4, 0x131 => 1, 0x132 => 1, 0x133 => 2, 0x134 => 3,
            0x135 => 2, 0x136 => 2, 0x13A => 6, 0x13F => 3, 0x140 => 4, 0x141 => 1, 0x142 => 1, 0x143 => 0,
            0x191 => 2, 0x192 => 2, 0x193 => 3, 0x194 => 3, 0x195 => 3, 0x196 => 3, 0x197 => 1, 0x198 => 3, 0x199 => 0, 0x19A => 1, 0x19B => 0,
            0x19C => 0, 0x19D => 2, 0x1A2 => 1, 0x1A3 => 1, 0x1A4 => 2, 0x1A5 => 1, 0x1A6 => 2,
            0x1A7 => 1, 0x1A8 => 0, 0x1A9 => 1, 0x1AA => 1, 0x1AD => 0, 0x1B0 => 3, 0x1B2 => 1, 0x1B3 => 0,
            0x1B5 => 1, 0x1B6 => 1, 0x1B7 => 1, 0x1B8 => 2, 0x1B9 => 2, 0x1BA => 2, 0x1BB => 1, 0x1BC => 0,
            0x1BE => 2, 0x1BF => 0, 0x1C4 => 1, 0x1C7 => 1, 0x1CA => 1, 0x1CB => 1, 0x1CC => 1,
            0x1CE => 1, 0x1CF => 1, 0x1D0 => 3, 0x1D2 => 2, 0x1D3 => 5, 0x1D5 => 0,
            0x1F4 => 0, 0x1F5 => 0, 0x1F6 => 0, 0x1F7 => 2, 0x1F8 => 4,
            0x1F9 => 3, 0x1FA => 1, 0x1FB => 8, 0x1FD => 4, 0x1FE => 5, 0x1FF => 4,
            0x202 => 5, 0x203 => 4, 0x204 => 4, 0x205 => 6, 0x207 => 8, 0x208 => 3, 0x20A => 1, 0x20B => 7, 0x20C => 0,
            0x20D => 1, 0x20E => 0, 0x214 => 2, 0x215 => 2, 0x216 => 2,
            0x217 => 4, 0x218 => 4, 0x219 => 4, 0x21A => 4, 0x21B => 1,
            0x21C => 0, 0x21D => 2, 0x21E => 6, 0x21F => 7, 0x220 => 6,
            0x222 => 2, 0x223 => 8, 0x224 => 0, 0x228 => 5, 0x229 => 5, 0x22A => 3, 0x22C => 3, 0x22D => 5, 0x22F => 5,
            0x230 => 1, 0x231 => 4, 0x232 => 4, 0x235 => 5, 0x236 => 4, 0x238 => 1, 0x239 => 6, 0x23B => 7, 0x23C => 0, 0x23D => 0, 0x23F => 2,
            0x23A => 2, 0x242 => 2, 0x243 => 0, 0x246 => 2, 0x249 => 3, 0x24E => 1, 0x251 => 12, 0x258 => 2, 0x259 => 0,
            0x24B => 2, 0x24C => 2,
            0x2BD => 1, 0x2BF => 3, 0x2C0 => 3, 0x2C5 => 2, 0x2C6 => 2, 0x2C7 => 4, 0x2C8 => 4,
            0x2CA => 1, 0x2CB => 1, 0x2D4 => 3, 0x2D6 => 2, 0x2D8 => 3, 0x2DA => 8,
            0x2DC => 1, 0x2DD => 2, 0x2DE => 2,
            _ => -1
        };
        if (argumentCount < 0)
        {
            definition = default;
            return false;
        }
        definition = new Sys4OpcodeDefinition(opcode, Label(opcode), argumentCount);
        return true;
    }

    private static string Label(uint opcode) => opcode switch
    {
        0x1 => "terminate-engine", 0x2 => "exit", 0x3 => "call-script", 0x5 => "ret", 0x9 => "exit-script-context",
        0x22 => "transition-from-color", 0x24 => "transition-to-color", 0x25 => "transition-between-images",
        0x28 => "striped-image-transition",
        0x50 => "add", 0x51 => "sub", 0x52 => "mul", 0x53 => "div", 0x54 => "mod",
        0x55 => "mov", 0x56 => "and", 0x57 => "or", 0x58 => "sar", 0x59 => "shl",
        0x5A => "eq", 0x5B => "ne", 0x5C => "lt", 0x5D => "lte", 0x5E => "gr", 0x5F => "gre",
        0x60 => "random-modulo", 0x61 => "index-int-pointer", 0x63 => "copy-int-pointer", 0x64 => "copy-local-array",
        0x6C => "zero-integer-block", 0x6E => "show-text",
        0x6F => "end-text-line", 0x70 => "define-adv-text-layout", 0x72 => "wait-for-input", 0x7A => "set-channel-fields",
        0x80 => "set-interface-mode", 0x87 => "apply-configured-cursor", 0x8C => "jmp", 0x8F => "jmp-alt",
        0xA0 => "jcc", 0xA1 => "reset-named-branches", 0xA2 => "store-named-branch",
        0xA3 => "take-named-branch", 0xD0 => "read-system-clock", 0xD3 => "reset-timed-branches", 0xD4 => "build-timed-branches", 0xD5 => "wait-timed-branches", 0xD6 => "build-spaced-timed-branches", 0x12F => "sort-indices-by-pair-key", 0x192 => "set-string", 0x194 => "string-equals", 0x195 => "string-not-equals", 0x196 => "display-furigana", 0x198 => "configure-pointer-surface", 0x19B => "reset-message-control", 0x1A2 => "store-current-data-int", 0x1A3 => "restore-current-data-int", 0x1A6 => "measure-text-half-bytes",
        0x106 => "write-native-field-898", 0x107 => "set-native-input-binding", 0x141 => "set-message-window-alpha", 0x142 => "set-native-field-a51c4",
        0x143 => "flush-module-handles",
        0x1A7 => "comment", 0x1A8 => "set-entry-progress",
        0x1A9 => "store-current-data-string", 0x1AA => "restore-current-data-string",
        0x1B0 => "native-unknown-1b0", 0x1B8 => "read-auto-message-time", 0x1B9 => "set-auto-message-time", 0x1BA => "set-sound-enable-bank",
        0x1BB => "set-tb", 0x1BC => "reset-voice-text-playback", 0x1BD => "play-voice-looping", 0x1C4 => "query-voice-playing", 0x1BE => "query-sound-channel-playing", 0x1BF => "update-voice-playback-activity",
        0x1CE => "toggle-message-control", 0x1CF => "set-voice-activity-source",
        0x1D2 => "set-display-slot",
        0x23C => "sample-clock",
        0x23A => "query-surface-movie-status", 0x246 => "set-movie-playback-rate",
        0x2C0 => "schedule-indexed-voice", 0x2BF => "schedule-channel-restart",
        0x1FF => "set-entity-translation",
        0x2C5 => "string-byte-length", 0x2C6 => "string-multibyte-length",
        0x2C7 => "string-op-2c7", 0x2C8 => "string-substring-multibyte",
        0x24B => "derive-field-texture-mask", 0x24C => "set-field-texture-color-key",
        0x2CA => "query-media-position-ms", 0x2CB => "set-native-field-4bd4",
        0x2D4 => "float-fmod", 0x2D6 => "integer-to-float",
        0x2D8 => "fill-integer-block", 0x2DC => "font-count", 0x2DD => "font-name",
        0x2DE => "query-font-index",
        0x228 => "query-scene-world-vector",
        0xC8 => "sleep", 0xCC => "register-timer-callback", 0xCD => "dispatch-timer-callback",
        0xB4 => "play-sound-effect", 0xB5 => "restart-sound-channel", 0xB6 => "stop-sound-channel",
        0xB7 => "play-bgm-looping", 0xB9 => "play-bgm-once", 0xBA => "restart-sound-channel-looping",
        0xB8 => "reset-bgm", 0xBF => "play-bgm",
        0xC0 => "get-current-bgm", 0xC2 => "fade-bgm-volume", 0xC4 => "play-voice",
        0xC5 => "get-sound-volume-bank", 0xC6 => "set-sound-volume-bank",
        0xC7 => "get-sound-enable-bank",
        0xFB => "register-input-callback", 0xFE => "set-input-action-count", 0xFF => "begin-input-dispatch",
        0x100 => "dispatch-input-callback", 0x101 => "flush-input",
        0x108 => "get-mouse-buttons", 0x109 => "get-cursor-position", 0x10A => "set-cursor-position",
        0x10D => "consume-mouse-wheel-delta",
        0x1F4 => "begin-atomic-update", 0x1F5 => "end-atomic-update", 0x1F6 => "reset-render-batch",
        0x1F7 => "invalidate-layers", 0x1F8 => "create-texture", 0x1F9 => "load-texture",
        0x1FA => "release-texture", 0x1FB => "draw-texture-layer",
        0x202 => "set-layer-secondary-property", 0x203 => "set-layer-primary-property",
        0x204 => "draw-string", 0x205 => "draw-string-styled", 0x222 => "field-present-range",
        0x208 => "query-texture-metrics",
        0x207 => "field-blit", 0x20B => "field-fill-rectangle", 0x229 => "field-view-setup",
        0x22A => "field-vector-normalized", 0x22C => "field-vector-direct", 0x232 => "field-color-range",
        0x214 => "swap-or-move-entity", 0x215 => "read-active-entity-scalar",
        0x216 => "read-native-scalar-table",
        0x217 => "write-entity-primary-vector", 0x219 => "write-entity-secondary-vector",
        0x218 => "read-entity-primary-vector", 0x21A => "read-entity-secondary-vector",
        0x1FD => "set-entity-scale-percent", 0x1FE => "set-entity-axis-angle",
        0x20C => "present-renderer", 0x20D => "set-render-target", 0x20E => "clear-render-target",
        0x23D => "release-transient-textures",
        0x230 => "submit-field-command-230", 0x231 => "submit-field-command-231",
        0x23B => "draw-field-digits",
        0x249 => "load-field-texture",
        0x251 => "submit-field-command-251",
        0x2DA => "set-field-command-slot-2da",
        0x258 => "set-native-slot-flags", 0x259 => "reset-native-slot-flags",
        0x131 => "get-message-window-alpha", 0x135 => "bit-set", 0x136 => "bit-clear",
        0x132 => "reset-integer-queue", 0x133 => "enqueue-integer", 0x134 => "dequeue-integer",
        0x13F => "bit-test", 0x140 => "host-metadata-lookup",
        _ => $"op_{opcode:X}"
    };
}
}
