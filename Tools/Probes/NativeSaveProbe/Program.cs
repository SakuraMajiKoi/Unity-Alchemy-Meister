using System.Buffers.Binary;

// Read-only structural probe for native SYS4 save containers. Never emits strings or payload dumps.
bool inspectType3Banks = args.Length == 2 && args[0] == "--type3-banks";
bool inspectType3Context = args.Length == 2 && args[0] == "--type3-context";
bool inspectSystem4Target = args.Length == 2 && args[0] == "--system4-target";
bool inspectCallbackBranch = args.Length == 2 && args[0] == "--callback-branch";
if (args.Length != 1 && !inspectType3Banks && !inspectType3Context && !inspectSystem4Target && !inspectCallbackBranch)
{
    Console.Error.WriteLine("usage: NativeSaveProbe [--type3-banks|--type3-context|--system4-target|--callback-branch] <S4SD save file>");
    return 2;
}

byte[] file = File.ReadAllBytes(args[^1]);
if (file.Length < 0x138)
    throw new InvalidDataException("File is shorter than the native 0x138-byte header.");
if (!file.AsSpan(0, 4).SequenceEqual(new byte[] { 0x53, 0x34, 0x53, 0x44 }))
    throw new InvalidDataException("Container is not S4SD; payload schema differs.");

uint encodedWordCount = U32(file, 0x124);
uint saveType = U32(file, 0x11c);
uint saveSubtype = U32(file, 0x120);
uint encodedCrcA = U32(file, 0x128);
uint encodedCrcB = U32(file, 0x12c);
uint divisionXor = U32(file, 0x130);
uint divisionBase = U32(file, 0x134);
int encodedBytes = checked((int)encodedWordCount * 4);
long encodedEnd = 0x138L + encodedBytes;
// Native FUN_004309c0 reads only the declared encoded words. Slot files may
// carry an opaque trailer; it is neither decoded nor interpreted here.
if ((encodedWordCount & 1) != 0 || encodedEnd > file.Length)
    throw new InvalidDataException("Encoded word count exceeds the file payload.");

ReadOnlySpan<byte> encoded = file.AsSpan(0x138, encodedBytes);
if (CrcMsb(encoded) != encodedCrcA || CrcLsb(encoded) != encodedCrcB)
    throw new InvalidDataException("Encoded payload CRC mismatch.");

byte[] divided = DecodeDivisionPairs(encoded, divisionXor, divisionBase);
if (divided.Length < 12)
    throw new InvalidDataException("Decoded transport block is shorter than its compression header.");

uint compressedBytes = U32(divided, 0);
uint outputBytes = U32(divided, 4);
uint sourceBytes = U32(divided, 8);
if (sourceBytes > divided.Length - 12)
    throw new InvalidDataException("Compression source length exceeds the transport block.");

byte[] unpacked = sourceBytes == compressedBytes
    ? divided.AsSpan(12, checked((int)compressedBytes)).ToArray()
    : DecodeLzss(divided.AsSpan(12, checked((int)sourceBytes)), checked((int)outputBytes));

if (unpacked.Length != outputBytes || unpacked.Length < 8 || (unpacked.Length & 3) != 0)
    throw new InvalidDataException("Unpacked payload length is invalid.");
uint payloadCrcA = U32(unpacked, 0);
uint payloadCrcB = U32(unpacked, 4);
ReadOnlySpan<byte> payload = unpacked.AsSpan(8);
if (CrcMsb(payload) != payloadCrcA || CrcLsb(payload) != payloadCrcB)
    throw new InvalidDataException("Unpacked payload CRC mismatch.");
string schema = "schema=UNASSESSED";
if (saveType == 3)
{
    if (payload.Length < 4)
        throw new InvalidDataException("Type-3 payload has no object count.");
    uint objectCount = U32(payload, 0);
    ulong prefixBytes = (ulong)objectCount * 0x414UL + 0x5718UL;
    schema = prefixBytes + 24 <= (ulong)payload.Length
        ? $"schema=TYPE3 object_count={objectCount} prefix_bytes={prefixBytes} bounds=PASS"
        : $"schema=TYPE3 object_count={objectCount} prefix_bytes={prefixBytes} bounds=FAIL";
}
Console.WriteLine($"PASS type={saveType} subtype={saveSubtype} encoded_words={encodedWordCount} trailing_bytes={file.Length - encodedEnd} transport_bytes={divided.Length} compression_header={compressedBytes},{outputBytes},{sourceBytes} payload_bytes={payload.Length} encoded_crc=PASS payload_crc=PASS {schema}");
if (inspectType3Context)
{
    if (saveType != 3 || !schema.EndsWith("bounds=PASS", StringComparison.Ordinal))
        throw new InvalidDataException("Type-3 context offsets require a bounded slot payload.");
    // FUN_0040FAA0 copies payload prefix to engine +0x8E110; FUN_0040F0C0
    // reads context-zero script and code-table indices at these engine offsets.
    uint context0ScriptId = U32(payload, 0x93418 - 0x8e110);
    int context0ReturnIndex = unchecked((int)U32(payload, 0x93820 - 0x8e110));
    int context0CodeIndex = unchecked((int)U32(payload, 0x93824 - 0x8e110));
    Console.WriteLine($"TYPE3_CONTEXT context0_script_id={context0ScriptId} context0_return_index={context0ReturnIndex} context0_code_index={context0CodeIndex}");
}
if (inspectSystem4Target)
{
    if (saveType != 3 || !schema.EndsWith("bounds=PASS", StringComparison.Ordinal))
        throw new InvalidDataException("SYSTEM4 target requires a bounded type-3 slot payload.");
    // Writer FUN_0040D1E0 stores decoded integer values in save bank 0.
    // Loader FUN_0040FAA0 re-encodes them with a fresh runtime key; reader
    // FUN_004198D0 decodes that encoding. Read only SYSTEM4's script-ID cell.
    const uint targetIndex = 0x4f6;
    uint objectCount = U32(payload, 0);
    ulong bankCountOffset = (ulong)objectCount * 0x414UL + 0x5718UL;
    uint bankCount = U32(payload, checked((int)bankCountOffset));
    if (bankCount <= targetIndex)
        throw new InvalidDataException("SYSTEM4 target is outside saved integer bank 0.");
    ulong wordOffset = bankCountOffset + 24UL + targetIndex * 4UL;
    if (wordOffset + 4 > (ulong)payload.Length)
        throw new InvalidDataException("SYSTEM4 target word exceeds payload bounds.");
    int context0CodeIndex = unchecked((int)U32(payload, 0x93824 - 0x8e110));
    Console.WriteLine($"SYSTEM4_TARGET code_index={context0CodeIndex} index=0x{targetIndex:X} value=0x{U32(payload, checked((int)wordOffset)):X}");
}
if (inspectCallbackBranch)
{
    if (saveType != 3 || !schema.EndsWith("bounds=PASS", StringComparison.Ordinal))
        throw new InvalidDataException("CALLBACK_LOAD branch requires a bounded type-3 slot payload.");
    uint objectCount = U32(payload, 0);
    ulong bankCountOffset = (ulong)objectCount * 0x414UL + 0x5718UL;
    uint bankCount = U32(payload, checked((int)bankCountOffset));
    if (bankCount == 0)
        throw new InvalidDataException("CALLBACK_LOAD global zero is outside saved integer bank 0.");
    int context0CodeIndex = unchecked((int)U32(payload, 0x93824 - 0x8e110));
    Console.WriteLine($"CALLBACK_BRANCH global0={U32(payload, checked((int)(bankCountOffset + 24UL)))} code_index={context0CodeIndex}");
}
if (inspectType3Banks)
{
    if (saveType != 3 || !schema.EndsWith("bounds=PASS", StringComparison.Ordinal))
        throw new InvalidDataException("Type-3 bank offsets require a bounded type-3 slot payload.");
    uint objectCount = U32(payload, 0);
    ulong cursor = (ulong)objectCount * 0x414UL + 0x5718UL;
    uint[] counts = new uint[6];
    for (int index = 0; index < counts.Length; index++)
        counts[index] = U32(payload, checked((int)(cursor + (ulong)index * 4)));
    cursor += 24;
    ulong firstBank = cursor;
    cursor += (ulong)counts[0] * 4;
    ulong secondBank = cursor;
    cursor += (ulong)counts[1] * 4;
    if (cursor + 4 > (ulong)payload.Length)
        throw new InvalidDataException("Type-3 string-block length is out of bounds.");
    uint stringBlockWords = U32(payload, checked((int)cursor));
    ulong stringBlock = cursor + 4;
    cursor += 4 + (ulong)stringBlockWords * 4;
    if (cursor > (ulong)payload.Length)
        throw new InvalidDataException("Type-3 string block is out of bounds.");
    ulong fourthBank = cursor;
    cursor += (ulong)counts[3] * 4;
    ulong fifthBank = cursor;
    cursor += (ulong)counts[4] * 4;
    ulong sixthBank = cursor;
    cursor += (ulong)counts[5] * 4;
    if (cursor + 8 > (ulong)payload.Length)
        throw new InvalidDataException("Type-3 record header is out of bounds.");
    uint recordWidthWords = U32(payload, checked((int)cursor));
    uint recordCount = U32(payload, checked((int)cursor + 4));
    // FUN_0040D1E0 allocates the complete type-3 payload in words.
    ulong writerWords = (ulong)objectCount * 0x105UL + 0x53EAUL +
                        counts.Aggregate(0UL, (sum, count) => sum + count) +
                        stringBlockWords + 0x2F1UL + (ulong)recordCount * 0x2E8UL;
    ulong writerPayloadBytes = writerWords * 4 - 8;
    Console.WriteLine($"TYPE3_BANKS counts={string.Join(',', counts)} offsets={firstBank},{secondBank},{stringBlock},{fourthBank},{fifthBank},{sixthBank} string_words={stringBlockWords} record_offset={cursor} record_width_words={recordWidthWords} record_count={recordCount} writer_payload_bytes={writerPayloadBytes} payload_bytes={payload.Length} writer_exact={(writerPayloadBytes == (ulong)payload.Length ? "PASS" : "FAIL")}");
}
return 0;

static uint U32(ReadOnlySpan<byte> bytes, int offset) =>
    BinaryPrimitives.ReadUInt32LittleEndian(bytes.Slice(offset, 4));

static byte[] DecodeDivisionPairs(ReadOnlySpan<byte> encoded, uint xor, uint divisorState)
{
    byte[] output = new byte[encoded.Length / 2];
    for (int source = 0, target = 0; source < encoded.Length; source += 8, target += 4)
    {
        uint high = U32(encoded, source);
        uint low = U32(encoded, source + 4);
        uint divisor = divisorState & 0xffff;
        if (divisor == 0 || high % divisor != 0 || low % divisor != 0)
            throw new InvalidDataException($"Division transport validation failed at pair {source / 8}.");
        ulong quotient = (ulong)(high / divisor) * 0x10000UL + low / divisor;
        uint value = unchecked((uint)quotient) ^ xor;
        BinaryPrimitives.WriteUInt32LittleEndian(output.AsSpan(target, 4), value);
        xor = unchecked(xor + 0x0b0b0b0b);
        divisorState = unchecked(divisorState + 0x0b02);
    }
    return output;
}

static byte[] DecodeLzss(ReadOnlySpan<byte> source, int expectedLength)
{
    byte[] ring = new byte[0x1000];
    byte[] output = new byte[expectedLength];
    int ringCursor = 0xfee, sourceCursor = 0, outputCursor = 0;
    uint flags = 0;
    while (sourceCursor < source.Length && outputCursor < output.Length)
    {
        flags >>= 1;
        if ((flags & 0x100) == 0)
            flags = (uint)(source[sourceCursor++] | 0xff00);
        if ((flags & 1) != 0)
        {
            if (sourceCursor >= source.Length) break;
            byte value = source[sourceCursor++];
            output[outputCursor++] = value;
            ring[ringCursor] = value;
            ringCursor = (ringCursor + 1) & 0xfff;
        }
        else
        {
            if (sourceCursor + 1 >= source.Length) break;
            int first = source[sourceCursor++];
            int second = source[sourceCursor++];
            int readCursor = first | ((second & 0xf0) << 4);
            int count = (second & 0x0f) + 3;
            for (int i = 0; i < count && outputCursor < output.Length; i++)
            {
                byte value = ring[(readCursor + i) & 0xfff];
                output[outputCursor++] = value;
                ring[ringCursor] = value;
                ringCursor = (ringCursor + 1) & 0xfff;
            }
        }
    }
    if (sourceCursor != source.Length || outputCursor != output.Length)
        throw new InvalidDataException($"LZSS ended at source {sourceCursor}/{source.Length}, output {outputCursor}/{output.Length}.");
    return output;
}

static uint CrcMsb(ReadOnlySpan<byte> bytes)
{
    uint crc = uint.MaxValue;
    foreach (byte value in bytes)
    {
        crc ^= (uint)value << 24;
        for (int bit = 0; bit < 8; bit++)
            crc = (crc & 0x80000000) != 0 ? (crc << 1) ^ 0x04c11db7 : crc << 1;
    }
    return ~crc;
}

static uint CrcLsb(ReadOnlySpan<byte> bytes)
{
    uint crc = uint.MaxValue;
    foreach (byte value in bytes)
    {
        crc ^= value;
        for (int bit = 0; bit < 8; bit++)
            crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xedb88320 : crc >> 1;
    }
    return ~crc;
}
