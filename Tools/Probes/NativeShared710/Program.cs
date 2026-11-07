using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Numerics;
using Kamidori.Scripting;

const int Budget = 64 * 1024 * 1024;
if (args.Length != 1) throw new ArgumentException("Expected output artifact root.");
string outputRoot = Path.GetFullPath(args[0]);
Directory.CreateDirectory(outputRoot);
string workspace = Path.GetFullPath(".");
string[][] roots =
[
    ["snapshot", Path.Combine(workspace, "Ported Game/Saves/NativeImport710/InputsA/SAVE")],
    ["original", Path.Combine(workspace, "Original Save Games/神採りアルケミーマイスター/SAVE")]
];
var results = new List<object>();
int assertions = 0;
void Check(bool ok, string name) { if (!ok) throw new InvalidDataException("Check failed: " + name); assertions++; }
void Refuse(Action action, string name)
{
    try { action(); }
    catch (InvalidDataException) { assertions++; return; }
    throw new InvalidDataException("Expected refusal: " + name);
}
string Hash(ReadOnlySpan<byte> bytes) => Convert.ToHexString(SHA256.HashData(bytes));
string ExpectedKey(byte tag, uint address) => ((char)tag).ToString() + address.ToString("x8", System.Globalization.CultureInfo.InvariantCulture);

foreach (var pair in roots)
{
    string label = pair[0], root = pair[1];
    byte[] data = File.ReadAllBytes(Path.Combine(root, "SAVE.DAT"));
    byte[] backup = File.ReadAllBytes(Path.Combine(root, "SAVE.BAK"));
    var dataDoc = Sys4NativeSaveContainer710.Read(data, Budget);
    var backupDoc = Sys4NativeSaveContainer710.Read(backup, Budget);
    // Identity comparison is limited to the documented0x100-byte header field and
    // establishes corpus consistency only; it is not game admission.
    var identity = dataDoc.Header.Slice(8, 0x100);
    Check(backupDoc.Header.Slice(8, 0x100).Span.SequenceEqual(identity.Span), label + " header consistency");
    var shared = Sys4NativeShared710.Read(dataDoc, identity.Span);
    var backupShared = Sys4NativeShared710.Read(backupDoc, identity.Span);
    var projected = Sys4NativeSharedVariables710.Read(shared);
    var projectedBackup = Sys4NativeSharedVariables710.Read(backupShared);
    Check(projected.Integers.Count == shared.Integers.Length, label + " integer count");
    Check(projected.Strings.Count == shared.Strings.Length, label + " string count");
    Check(projectedBackup.Integers.Count == backupShared.Integers.Length, label + " backup integer count");
    Check(projectedBackup.Strings.Count == backupShared.Strings.Length, label + " backup string count");
    foreach (var pairToCheck in new[]{(shared,projected),(backupShared,projectedBackup)})
    {
        foreach (var entry in pairToCheck.Item1.Integers)
        {
            uint address = ParseExpected(entry.Key.Span, 3);
            Check(pairToCheck.Item2.Integers.TryGetValue(address, out int value) && value == unchecked((int)entry.Value), label + " integer projection");
        }
        foreach (var entry in pairToCheck.Item1.Strings)
        {
            uint address = ParseExpected(entry.Key.Span, 5);
            Check(pairToCheck.Item2.Strings.TryGetValue(address, out var value) && value.Span.SequenceEqual(entry.Value.Span), label + " string projection");
        }
    }
    foreach(var item in new[]{shared,backupShared})
    {
        var decoded=Sys4NativeCatalogProgress710.Read(item);var expected=new List<(uint Resource,uint Flags)>();
        uint[] Words(ReadOnlyMemory<byte> bytes)=>Enumerable.Range(0,bytes.Length/4).Select(i=>BinaryPrimitives.ReadUInt32LittleEndian(bytes.Span.Slice(i*4,4))).ToArray();
        var selectors=Words(item.Selectors);var starts=new long[257];for(int i=0;i<256;i++)starts[i+1]=starts[i]+selectors[i];
        void Oracle(uint[] words,bool extended)
        {
            for(int i=2;i<words.Length;i++)if(words[i]!=0)
            {
                uint id=(uint)(i-2);
                if(extended){int ns=Enumerable.Range(0,256).First(n=>starts[n]<=i-2&&i-2<starts[n+1]);id=((uint)ns<<24)|((uint)(i-2-starts[ns])&0xffffff);}
                uint modulus=words[1],exponent=words[0]^0x87912345;
                uint flags=exponent==0?1:(uint)BigInteger.ModPow(words[i],exponent,modulus);
                expected.Add((id,flags));
            }
        }
        Oracle(Words(item.Catalog),false);Oracle(Words(item.Extended),true);
        Check(decoded.Updates.Select(u=>(u.ResourceId,u.Flags)).SequenceEqual(expected),"all native catalog updates match independent BigInteger oracle");
    }
    results.Add(new
    {
        corpus = label,
        saveDatSha256 = Hash(data),
        saveBakSha256 = Hash(backup),
        datIntegers = shared.Integers.Length,
        datStrings = shared.Strings.Length,
        bakIntegers = backupShared.Integers.Length,
        bakStrings = backupShared.Strings.Length
    });
}

// Synthetic projection input uses legal raw shared payloads with independently
// constructed keys. No native CRC framing is needed for direct shared parsing.
byte[] syntheticIdentity = new byte[0x100]; syntheticIdentity[0] = 65;
var syntheticIntegers = new Dictionary<string, uint>
{
    [ExpectedKey(3, 0)] = 0x80000000,
    [ExpectedKey(3, uint.MaxValue)] = uint.MaxValue,
    [ExpectedKey(3, 0x12345678)] = 0xFFFFFFFF
};
var syntheticStrings = new Dictionary<string, byte[]>
{
    [ExpectedKey(5, 0)] = [0x80, 0xFF],
    [ExpectedKey(5, 1)] = [],
    [ExpectedKey(5, uint.MaxValue)] = [0xFE, 0x81]
};
var synthetic = ParsePayload(Payload(syntheticIntegers, syntheticStrings), syntheticIdentity);
var values = Sys4NativeSharedVariables710.Read(synthetic);
foreach (var item in syntheticIntegers)
{
    uint address = uint.Parse(item.Key.AsSpan(1), System.Globalization.NumberStyles.HexNumber);
    Check(values.Integers[address] == unchecked((int)item.Value), "synthetic signed DWORD");
}
foreach (var item in syntheticStrings)
{
    uint address = uint.Parse(item.Key.AsSpan(1), System.Globalization.NumberStyles.HexNumber);
    Check(values.Strings[address].Span.SequenceEqual(item.Value), "synthetic opaque string bytes");
}
Check(values.Integers.ContainsKey(0) && values.Strings.ContainsKey(0), "same address across types");
Check(values.Integers[uint.MaxValue] == -1 && values.Strings[uint.MaxValue].Length == 2, "uint max address");

RejectKey([3, (byte)'0', (byte)'0', (byte)'0', (byte)'0', (byte)'0', (byte)'0', (byte)'0'], 3, syntheticIdentity, "short key");
byte[] Key(byte tag,string digits)=>new[]{tag}.Concat(Encoding.ASCII.GetBytes(digits)).ToArray();
RejectKey(Key(6,"00000000"), 3, syntheticIdentity, "wrong tag");
RejectKey(Key(3,"0000000G"), 3, syntheticIdentity, "nonhex address");
RejectKey(Key(3,"0000000A"), 3, syntheticIdentity, "uppercase hex");
RejectKey(Key(5,"00000000"), 3, syntheticIdentity, "wrong integer tag");
RejectKey(Key(3,"00000000"), 5, syntheticIdentity, "wrong string tag");

foreach(uint modulus in new[]{1u,2u,257u,65537u,uint.MaxValue})
foreach(uint exponent in new[]{0u,1u,2u,31u,0x80000000u,uint.MaxValue})
foreach(uint input in new[]{0u,1u,2u,0x80000000u,uint.MaxValue})
    Check(Sys4NativeCatalogProgress710.Power(input,exponent,modulus)==(exponent==0?1u:(uint)BigInteger.ModPow(input,exponent,modulus)),"native32-bit power versus BigInteger");
Refuse(()=>Sys4NativeCatalogProgress710.Power(1,0,0),"native always-squared zero modulus");
var lengths=new uint[256];lengths[0]=1;lengths[3]=2;
var catalog=Sys4NativeCatalogProgress710.Read(CatalogFixture(new uint[]{3^0x87912345u,257,2,0,3},new uint[]{5^0x87912345u,251,4,0,5},lengths));
Check(catalog.Updates.Select(x=>x.ResourceId).SequenceEqual(new uint[]{0,2,0,0x03000001}),"catalog base then append order, zero omission, namespace/local split and overlapping updates");
Check(Sys4NativeCatalogProgress710.Read(CatalogFixture(new uint[]{0,1,0},new uint[]{0,0,0},new uint[256])).Updates.Length==0,"zero flags preserve existing catalog without touching invalid unused key");
Refuse(()=>Sys4NativeCatalogProgress710.Read(CatalogFixture(new uint[]{0,1},new uint[]{0,1,1},new uint[256])),"selector coverage refusal");
lengths[0]=uint.MaxValue;Refuse(()=>Sys4NativeCatalogProgress710.Read(CatalogFixture(new uint[]{0,1},new uint[]{0,1,1},lengths)),"negative selector refusal");
Refuse(()=>Sys4NativeCatalogProgress710.Read(CatalogFixture(new uint[]{1},Array.Empty<uint>(),new uint[256])),"catalog header truncation");

var report = new
{
    status = "PASS_SCOPED",
    assertions,
    corpora = results,
    synthetic = new { integerEntries = syntheticIntegers.Count, stringEntries = syntheticStrings.Count },
    scope = "Shared-variable key/address/raw-value projection and ordered native catalog flag updates versus BigInteger oracle. Corpus identity consistency only, not game/source admission. No field strings or values emitted, catalog baseline/adoption, runtime application or acceptance claim."
};
File.WriteAllText(Path.Combine(outputRoot, "result.json"), JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"PASS_SCOPED assertions={assertions} corpora={results.Count}");

uint ParseExpected(ReadOnlySpan<byte> key, byte tag)
{
    string expected = ExpectedKey(tag, Convert.ToUInt32(System.Text.Encoding.ASCII.GetString(key.Slice(1)), 16));
    Check(key.Length == 9 && key[0] == tag && key.SequenceEqual(System.Text.Encoding.ASCII.GetBytes(expected)), "native formatted key mapping");
    return uint.Parse(expected.AsSpan(1),System.Globalization.NumberStyles.HexNumber,System.Globalization.CultureInfo.InvariantCulture);
}

void RejectKey(byte[] bad, byte type, byte[] id, string name)
{
    var ints = type == 3 ? new Dictionary<string, uint> { [System.Text.Encoding.ASCII.GetString(bad)] = 1 } : new Dictionary<string, uint>();
    var strs = type == 5 ? new Dictionary<string, byte[]> { [System.Text.Encoding.ASCII.GetString(bad)] = [1] } : new Dictionary<string, byte[]>();
    var doc = ParsePayload(Payload(ints, strs), id);
    Refuse(() => Sys4NativeSharedVariables710.Read(doc), name);
}

Sys4NativeShared710 ParsePayload(byte[] payload, byte[] id)
{
    byte[] header = new byte[0x124]; id.CopyTo(header, 8);
    byte[] expanded = new byte[payload.Length + 8]; payload.CopyTo(expanded, 8);
    return Sys4NativeShared710.Read(new Sys4NativeSaveContainer710.Document(header, expanded, [], 3, 20), id);
}

byte[] Payload(Dictionary<string, uint> integers, Dictionary<string, byte[]> strings)
{
    using var stream = new MemoryStream(); using var writer = new BinaryWriter(stream);
    void Word(uint value) => writer.Write(value);
    Word(0); // catalog words
    Word((uint)integers.Count);
    foreach (var item in integers)
    {
        var key = Encoding.ASCII.GetBytes(item.Key);
        if (key.Length > 11) throw new InvalidDataException("Synthetic key is too long.");
        writer.Write(key); writer.Write(new byte[12 - key.Length]); Word(item.Value);
    }
    using var blob = new MemoryStream();
    foreach (var item in strings)
    {
        blob.Write(Encoding.ASCII.GetBytes(item.Key)); blob.WriteByte(0);
        blob.Write(item.Value); blob.WriteByte(0);
    }
    byte[] bytes = blob.ToArray(); while ((bytes.Length & 3) != 0) bytes = [.. bytes, 0];
    Word((uint)strings.Count); Word((uint)(bytes.Length / 4)); writer.Write(bytes);
    writer.Write(new byte[0x100 * 4]); Word(0); Word(0);
    return stream.ToArray();
}

Sys4NativeShared710 CatalogFixture(uint[] catalog,uint[] extended,uint[] selectors)
{
    using var stream=new MemoryStream();using var writer=new BinaryWriter(stream);
    writer.Write((uint)catalog.Length);foreach(var word in catalog)writer.Write(word);
    writer.Write(0u);writer.Write(0u);writer.Write(0u);
    foreach(var word in selectors)writer.Write(word);
    writer.Write((uint)extended.Length);foreach(var word in extended)writer.Write(word);writer.Write(0u);
    return ParsePayload(stream.ToArray(),syntheticIdentity);
}
