using System.Text;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class CatalogInput560Tests
{
    private sealed class Api : ISys4FontLinkInputApi
    {
        internal int Opens,Closes,Reads,OpenStatus,EndStatus=259,CloseStatus;
        internal byte[][] Names=Array.Empty<byte[]>();
        public int Open(out IntPtr key){Opens++;key=new IntPtr(560);return OpenStatus;}
        public int Enumerate(IntPtr key,uint index,out byte[] name){Reads++;name=index<Names.Length?Names[index]:Array.Empty<byte>();return index<Names.Length?0:EndStatus;}
        public int Close(IntPtr key){Closes++;return CloseStatus;}
    }
    internal static void Run(string workspace,string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool yes,string name){checks++;if(!yes)throw new InvalidOperationException("CatalogInput560: "+name);}
        byte[] Blob(params byte[][] strings)
        {using var stream=new MemoryStream();using var writer=new BinaryWriter(stream);writer.Write(1u);writer.Write(new byte[256]);writer.Write(0u);writer.Write(0u);writer.Write((uint)strings.Sum(s=>s.Length+1));writer.Write((uint)(strings.Length/2));foreach(var s in strings){writer.Write(s);writer.Write((byte)0);}return stream.ToArray();}
        var blob=Blob(Encoding.ASCII.GetBytes("ValidFontChecker"),new byte[]{0x82,0xa0},Encoding.ASCII.GetBytes("OTHER"),new byte[]{0x81,0x40},Encoding.ASCII.GetBytes("VALIDFONTCHECKER"),new byte[]{0x41});
        var values=Sys4IndexReader.ReadStartupValuesBlob(blob,"validfontchecker");
        Check(values.Count==2&&values[0].SequenceEqual(new byte[]{0x82,0xa0})&&values[1].SequenceEqual(new byte[]{0x41}),"repeated values retain raw authored order and ignore unrelated value");
        values[0][0]=0;Check(Sys4IndexReader.ReadStartupValuesBlob(blob,"VALIDFONTCHECKER")[0][0]==0x82,"returned raw values do not alias immutable blob");
        var duplicate=false;try{Sys4IndexReader.ReadStartupValueBlob(blob,"VALIDFONTCHECKER");}catch(InvalidDataException){duplicate=true;}Check(duplicate,"old single-value reader still rejects repeated requested key");
        Check(Sys4IndexReader.ReadStartupValuesBlob(blob,"Absent").Count==0,"absent multi-value key remains absent");
        foreach(var malformed in new[]{blob[..^1],blob.Concat(new byte[]{0}).ToArray()})
        {var rejected=false;try{Sys4IndexReader.ReadStartupValuesBlob(malformed,"VALIDFONTCHECKER");}catch(InvalidDataException){rejected=true;}Check(rejected,"truncated/surplus trailer rejected");}
        var vfs=new LegacyGameVfs(Path.Combine(workspace,"Ported Game/Original Game"),Path.Combine(workspace,"Ported Game/Mods"),Path.Combine(workspace,"Ported Game/Remaster"));
        var settings=vfs.ReadAllBytes("SYS4INI.BIN");
        using var old=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(workspace,"Tools/Artifacts/CombatC3Animated/NativeStartup351CatalogInputsFinal/catalog-inputs351.json")));
        var expected=old.RootElement.GetProperty("requiredGlyphs").EnumerateArray().Select(v=>v.GetUInt32()).ToArray();
        var fake=new Api{Names=new[]{Encoding.ASCII.GetBytes("Meiryo"),Encoding.ASCII.GetBytes("meiryo"),new byte[]{0x82,0xa0}}};
        var capture=Sys4CanonicalCatalogInputCapture.Capture(settings,fake);var inputs=capture.CreateInputs();
        Check(fake.Opens==1&&fake.Closes==1&&fake.Reads==4,"one owned read-only key and completed enumeration retired once");
        Check(capture.EnumeratedNames==3&&capture.BlockedNames==2&&inputs.Blocked[0].SequenceEqual(Encoding.ASCII.GetBytes("meiryo")),"exact case-sensitive whitelist and provider order");
        Check(inputs.Glyphs.SequenceEqual(expected)&&capture.RequiredGlyphs==expected.Length,"effective compiled raw checker IDs match independent retained351capture");
        fake.Names[2][0]=0;inputs.Blocked[0][0]=0;inputs.Glyphs[0]=0;
        var fresh=capture.CreateInputs();Check(fresh.Blocked[0][0]==(byte)'m'&&fresh.Blocked[1][0]==0x82&&fresh.Glyphs.SequenceEqual(expected),"snapshot detached from provider and every consumer");
        foreach(var failing in new[]{new Api{OpenStatus=2},new Api{EndStatus=234},new Api{Names=new[]{new byte[32]}},new Api{CloseStatus=5}})
        {
            var failed=false;try{Sys4CanonicalCatalogInputCapture.Capture(settings,failing);}catch(NotSupportedException){failed=true;}catch(InvalidOperationException){failed=true;}
            Check(failed&&failing.Closes==(failing.OpenStatus==0?1:0),"unsupported provider failure never becomes empty input and closes owned key");
        }
        var both=new Api{EndStatus=234,CloseStatus=5};var aggregate=false;
        try{Sys4CanonicalCatalogInputCapture.Capture(settings,both);}catch(AggregateException e){aggregate=e.InnerExceptions.Count==2;}
        Check(aggregate&&both.Closes==1,"enumeration and cleanup failures both preserved");
        var actual=Sys4CanonicalCatalogInputCapture.Capture(settings);var actualInputs=actual.CreateInputs();
        Check(actualInputs.Glyphs.SequenceEqual(expected),"actual read-only FontLink provider preserves effective checker input");
        var previous=old.RootElement.GetProperty("blockedHex").EnumerateArray().Select(v=>Convert.FromHexString(v.GetString()!)).ToArray();
        var matches351=previous.Length==actualInputs.Blocked.Length&&previous.Zip(actualInputs.Blocked).All(pair=>pair.First.SequenceEqual(pair.Second));
        File.WriteAllText(Path.Combine(output,"catalog-input560.json"),JsonSerializer.Serialize(new{status="PASS",checks,actualRegistryRead=true,key=Sys4CanonicalCatalogInputCapture.FontLinkPath,registryViewBits=32,enumeratedNames=actual.EnumeratedNames,blockedNames=actual.BlockedNames,requiredGlyphs=actual.RequiredGlyphs,matches351Snapshot=matches351,scope="Repeated S4IC raw checker values, preserved old duplicate guard, detached input snapshots, read-only32-bit FontLink provider ownership/filter/order and explicit unsupported failure rejection. Actual font metadata only, no glyph drawing, installed game preferences, original execution or production bootstrap acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        NativeStartupNumericFacts.RunFontConfiguration(workspace,Path.Combine(output,"legacy-single-value"));NativeDeviceInputTests.Run(vfs,output);
        Console.WriteLine($"PASS {checks} catalog input capture checks");
    }
}
