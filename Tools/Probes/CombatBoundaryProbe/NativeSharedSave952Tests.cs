using System.Buffers.Binary;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Field=Kamidori.Scripting.Sys4NativeSharedField952;
using Packet=Kamidori.Scripting.Sys4NativeSharedPacket952;
using ReadText=Kamidori.Scripting.Sys4NativeReadTextPacket952;

// Shared SAVE.DAT/BAK and RT.DAT/BAK. Reports hold counts, sizes and hashes
// only: no address, script ID, flag list or text of a genuine file.
internal static partial class NativeSharedSave952Tests
{
    private const int Budget=64*1024*1024;
    internal static readonly string[] Corpora={"Ported Game/Saves/NativeImport710/InputsA/SAVE","Original Save Games/神採りアルケミーマイスター/SAVE"};
    internal static string Sha(ReadOnlySpan<byte> b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    internal static byte[] Read(string path)
    {using var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);var b=new byte[f.Length];f.ReadExactly(b);return b;}
    private static uint U(ReadOnlySpan<byte> b,int at)=>Sys4NativeSaveContainer710.U(b,at);
    internal static Packet SharedOf(byte[] file)=>Packet.FromDocument(Sys4NativeSaveContainer710.Read(file,Budget),file.AsSpan(8,0x100));
    internal static Sys4NativeSaveEncoder947.Keys KeysOf(byte[] file)=>new(U(file,0x130),(ushort)U(file,0x134));
    internal static ReadText ReadTextOf(byte[] file)=>ReadText.FromFile(file,file.AsSpan(8,0x100));
    internal static KeyValuePair<uint,int>[] Integers(byte[] file)=>Sys4NativeSharedVariables710.Read(Raw(file)).Integers.ToArray();
    internal static KeyValuePair<uint,byte[]>[] Strings(byte[] file)=>Sys4NativeSharedVariables710.Read(Raw(file)).Strings.Select(p=>new KeyValuePair<uint,byte[]>(p.Key,p.Value.ToArray())).ToArray();
    private static Sys4NativeShared710 Raw(byte[] file)=>Sys4NativeShared710.Read(Sys4NativeSaveContainer710.Read(file,Budget),file.AsSpan(8,0x100));

    internal sealed class Checks
    {
        internal int Count;internal readonly List<string> Failures=new();
        internal void Check(bool ok,string id){Count++;if(!ok)Failures.Add(id);}
        internal void Refuses(Action action,Field field,string id)
        {
            string got="nothing";try{action();}catch(Sys4NativeSharedRefusal952 e){got=e.Field.ToString();}catch(Exception e){got=e.GetType().Name+" "+e.Message;}
            Check(got==field.ToString(),id+": expected "+field+", got "+got);
        }
        internal void Throws<T>(Action action,string id)where T:Exception
        {string got="nothing";try{action();}catch(T){got="";}catch(Exception e){got=e.GetType().Name+" "+e.Message;}Check(got=="",id+": got "+got);}
        internal void Finish(string name,string output,object report)
        {
            File.WriteAllText(Path.Combine(output,name+".json"),JsonSerializer.Serialize(new{status=Failures.Count==0?"PASS":"FAIL",checks=Count,failures=Failures,report},new JsonSerializerOptions{WriteIndented=true}));
            Console.WriteLine((Failures.Count==0?"PASS":"FAIL")+"952 "+name+" checks="+Count+" failures="+Failures.Count);
            if(Failures.Count!=0)throw new InvalidDataException("Shared952 "+name+":\n"+string.Join("\n",Failures));
        }
    }

    internal static void RoundTrip(string root,string output)
    {
        var c=new Checks();var rows=new List<object>();var before=new Dictionary<string,string>();
        foreach(string dir in Corpora)
        {
            foreach(string name in new[]{"SAVE.DAT","SAVE.BAK"})
            {
                string path=Path.Combine(root,dir,name),id=dir[..3]+" "+name;byte[] file=Read(path);before[path]=Sha(file);
                var document=Sys4NativeSaveContainer710.Read(file,Budget);var header=Sys4NativeSaveHeader947.FromDocument(document);var clock=Stopwatch.StartNew();
                var packet=SharedOf(file);double decode=clock.Elapsed.TotalMilliseconds;clock.Restart();var payload=packet.EncodePayload();double payloadMs=clock.Elapsed.TotalMilliseconds;clock.Restart();
                var again=packet.Encode(header,KeysOf(file));double all=clock.Elapsed.TotalMilliseconds;
                c.Check(payload.AsSpan().SequenceEqual(document.Payload.Span),id+": payload equal");c.Check(again.AsSpan().SequenceEqual(file),id+": file equal byte for byte");
                // The live form: other key, fixed key-hash order. Same content for the existing readers.
                var live=Packet.FromLive(packet.Catalog,new Sys4NativeCatalogKey952(0xffef,0xffd9,257),Integers(file),Strings(file));
                clock.Restart();var liveFile=live.Encode(header,Sys4NativeSaveEncoder947.Keys.FromNativeDraws(1,2,3));double liveMs=clock.Elapsed.TotalMilliseconds;
                c.Check(SameContent(Raw(file),Raw(liveFile)),id+": live form reads back as the same content");
                c.Check(Sys4NativeSharedStartup767.Prepare(liveFile,null,file.AsSpan(8,0x100),Budget,Budget,Budget).IntegerCount==packet.IntegerCount,id+": existing startup reader accepts the live form");
                int ambiguous=0;foreach(var s in Strings(file)){var text=Decode(s.Value);if(!Sys4NativeSaveText948.TryEncode(text,out var bytes,out _)||!bytes.AsSpan().SequenceEqual(s.Value))ambiguous++;}
                rows.Add(new{id,sha256=before[path],bytes=file.Length,payload=payload.Length,integers=packet.IntegerCount,strings=packet.StringCount,stringsWithoutUniqueBytes=ambiguous,
                    catalogBase=packet.Catalog.Base.Length,catalogExtended=packet.Catalog.Extended.Length,flags=Used(packet.Catalog),decodeMs=Math.Round(decode,1),payloadMs=Math.Round(payloadMs,1),encodeMs=Math.Round(all,1),liveEncodeMs=Math.Round(liveMs,1),liveBytes=liveFile.Length});
            }
            foreach(string name in new[]{"RT.DAT","RT.BAK"})
            {
                string path=Path.Combine(root,dir,name),id=dir[..3]+" "+name;byte[] file=Read(path);before[path]=Sha(file);
                var packet=ReadTextOf(file);c.Check(packet.Encode(U(file,4),file.AsSpan(8,0x100)).AsSpan().SequenceEqual(file),id+": file equal byte for byte");
                var raw=Sys4NativeReadTextFile710.Read(file,file.AsSpan(8,0x100));
                var db=Sys4NativeReadTextDb.CreateFreshNativeCandidate710(raw);var liveFile=ReadText.FromLive(db.CopyRecords952()).Encode(U(file,4),file.AsSpan(8,0x100));
                c.Check(SameMarks(raw,Sys4NativeReadTextFile710.Read(liveFile,file.AsSpan(8,0x100))),id+": live database writes the same marks");
                c.Check(packet.Intact==null&&ReadTextOf(liveFile).Intact==true,id+": no statement about a genuine file, a live file is intact");
                var random=new Random(952);int found=0;for(int n=0;n<200;n++){var bad=(byte[])liveFile.Clone();bad[random.Next(0x114+packet.Count*12,bad.Length)]^=(byte)(1<<random.Next(8));if(ReadTextOf(bad).Intact==false)found++;}
                c.Check(found==200,id+": every changed bit in the marks is seen, "+found+" of 200");
                rows.Add(new{id,sha256=before[path],bytes=file.Length,records=packet.Count,words=raw.Records.Sum(r=>r.Count),marks=raw.Records.Sum(r=>Enumerable.Range(0,r.Count).Count(n=>r.Flag(n)==1))});
            }
        }
        c.Check(before.Values.Distinct().Count()==8,"eight distinct genuine files: "+before.Values.Distinct().Count());
        Synthetic(c);
        foreach(var p in before)c.Check(Sha(Read(p.Key))==p.Value,"source unchanged");
        c.Finish("shared952-roundtrip",output,rows);
    }
    private static string Decode(byte[] b)=>Sys4TextEncoding.ShiftJis.GetString(b);
    private static int Used(Sys4NativeSharedCatalog952 c){int n=0;foreach(uint f in c.Base)if(f!=0)n++;foreach(uint f in c.Extended)if(f!=0)n++;return n;}
    internal static bool SameContent(Sys4NativeShared710 a,Sys4NativeShared710 b)
    {
        var x=Sys4NativeSharedVariables710.Read(a);var y=Sys4NativeSharedVariables710.Read(b);
        var u=Sys4NativeCatalogProgress710.Read(a).Updates;var v=Sys4NativeCatalogProgress710.Read(b).Updates;
        return x.Integers.Count==y.Integers.Count&&x.Integers.All(p=>y.Integers.TryGetValue(p.Key,out int q)&&q==p.Value)&&
            x.Strings.Count==y.Strings.Count&&x.Strings.All(p=>y.Strings.TryGetValue(p.Key,out var q)&&q.Span.SequenceEqual(p.Value.Span))&&
            a.Selectors.Span.SequenceEqual(b.Selectors.Span)&&a.Catalog.Length==b.Catalog.Length&&a.Extended.Length==b.Extended.Length&&u.Length==v.Length&&u.Zip(v).All(p=>p.First.ResourceId==p.Second.ResourceId&&p.First.Flags==p.Second.Flags);
    }
    internal static bool SameContent(byte[] a,byte[] b)=>SameContent(Raw(a),Raw(b));
    internal static bool SameMarks(Sys4NativeReadTextFile710 a,Sys4NativeReadTextFile710 b)
    {
        var y=b.Records.ToDictionary(r=>r.ScriptId,r=>r.Flags);
        return a.Records.Length==b.Records.Length&&a.Records.All(r=>y.TryGetValue(r.ScriptId,out var f)&&f.Span.SequenceEqual(r.Flags.Span));
    }

    internal static readonly ushort[] Time={2026,12,2,22,1,2,3,4};
    internal static byte[] Identity(){var b=new byte[0x100];Encoding.ASCII.GetBytes("TEST952").CopyTo(b,0);return b;}
    internal static KeyValuePair<uint,T> P<T>(uint a,T v)=>new(a,v);
    // Everything that does not vary in the four genuine files of each kind.
    private static void Synthetic(Checks c)
    {
        var id=Identity();var header=new Sys4NativeSaveHeader947(0x01020304,id,Time,0xfffffffe);var keys=Sys4NativeSaveEncoder947.Keys.FromNativeDraws(0x7fff,0,0x7ffe);
        var key=new Sys4NativeCatalogKey952(0x8003,0xfff1,65537);var selectors=new uint[256];
        Sys4NativeSharedCatalog952 Catalog(uint[] b,uint[] e,params(int At,uint Count)[] parts){var s=new uint[256];foreach(var p in parts)s[p.At]=p.Count;return new(b,e,s);}
        byte[] Write(Packet p)=>p.Encode(header,keys);
        void Same(Packet p,string name)
        {
            byte[] file=Write(p);var d=Sys4NativeSaveContainer710.Read(file,Budget);var back=Packet.FromDocument(d,id);
            c.Check(back.Encode(Sys4NativeSaveHeader947.FromDocument(d),keys).AsSpan().SequenceEqual(file),name+": stable round trip");
            c.Check(back.IntegerCount==p.IntegerCount&&back.StringCount==p.StringCount&&back.Catalog.Base.SequenceEqual(p.Catalog.Base)&&back.Catalog.Extended.SequenceEqual(p.Catalog.Extended)&&back.Catalog.Selectors.SequenceEqual(p.Catalog.Selectors),name+": content");
        }
        var none=Array.Empty<KeyValuePair<uint,int>>();var noText=Array.Empty<KeyValuePair<uint,byte[]>>();
        Same(Packet.FromLive(Catalog(new uint[]{0},Array.Empty<uint>()),key,none,noText),"empty maps, no append catalog");
        Same(Packet.FromLive(Catalog(new uint[]{0,1,0xffff,0x10000,0x40000000},new uint[]{7,0,9},(0,1u),(200,0u),(255,2u)),key,new[]{P(uint.MaxValue,int.MinValue),P(0u,-1),P(0x80000000u,int.MaxValue)},
            new[]{P(0xabcdef01u,new byte[]{0x81,0x40,0xff}),P(2u,Array.Empty<byte>())}),"extreme addresses, values, flags and append slots");
        for(int n=0;n<5;n++)Same(Packet.FromLive(Catalog(new uint[]{3},Array.Empty<uint>()),key,none,new[]{P(1u,new byte[]{1,2,3,4,5}.Take(n).ToArray())}),"string block rounding "+n);
        var mapped=Sys4NativeCatalogProgress710.Read(Raw(Write(Packet.FromLive(Catalog(new uint[]{0,5},new uint[]{6,0,8},(1,1u),(3,2u)),key,none,noText)))).Updates;
        c.Check(mapped.Select(u=>(u.ResourceId,u.Flags)).SequenceEqual(new[]{(1u,5u),(0x01000000u,6u),(0x03000001u,8u)}),"existing reader maps flags to base and append resources");
        var order=Sys4NativeSharedVariables710.Read(Raw(Write(Packet.FromLive(Catalog(new uint[]{0},Array.Empty<uint>()),key,new[]{P(9u,1),P(3u,2)},noText)))).Integers.Keys;
        c.Check(order.SequenceEqual(new[]{3u,9u}),"live content is written in the fixed key-hash order");
        var many=Enumerable.Range(0,5000).Select(n=>P((uint)n*7919u,n)).ToArray();byte[] Many(KeyValuePair<uint,int>[] x)=>Write(Packet.FromLive(Catalog(new uint[]{0},Array.Empty<uint>()),key,x,noText));
        c.Check(Many(many).AsSpan().SequenceEqual(Many(many.Reverse().ToArray())),"the file does not depend on the order of the live map");

        c.Refuses(()=>new Sys4NativeCatalogKey952(0x8003,0x8003,65537),Field.CatalogKey,"equal primes");c.Refuses(()=>new Sys4NativeCatalogKey952(0x8001,0xfff1,65537),Field.CatalogKey,"composite");
        c.Refuses(()=>new Sys4NativeCatalogKey952(0x8003,0xfff1,2),Field.CatalogKey,"exponent without inverse");c.Refuses(()=>new Sys4NativeCatalogKey952(5,7,5),Field.CatalogKey,"small primes");
        c.Refuses(()=>Catalog(new uint[]{1},new uint[]{1,2},(0,1u)),Field.CatalogLayout,"append lengths too short");
        c.Refuses(()=>Write(Packet.FromLive(Catalog(new uint[]{uint.MaxValue},Array.Empty<uint>()),key,none,noText)),Field.CatalogFlags,"flag above modulus");
        c.Refuses(()=>Write(Packet.FromLive(Catalog(new uint[]{0},Array.Empty<uint>()),key,new[]{P(1u,1),P(1u,2)},noText)),Field.Integers,"duplicate integer");
        c.Refuses(()=>Write(Packet.FromLive(Catalog(new uint[]{0},Array.Empty<uint>()),key,none,new[]{P(1u,new byte[]{1}),P(1u,new byte[]{2})})),Field.Strings,"duplicate string");
        c.Refuses(()=>Write(Packet.FromLive(Catalog(new uint[]{0},Array.Empty<uint>()),key,none,new[]{P(1u,new byte[]{1,0})})),Field.Strings,"terminator inside a string");
        // Damage inside a valid container.
        var good=Packet.FromLive(Catalog(new uint[]{4},Array.Empty<uint>()),key,new[]{P(1u,1),P(2u,2)},new[]{P(1u,new byte[]{1})}).EncodePayload();
        byte[] Patched(int at,byte value){var p=(byte[])good.Clone();p[at]=value;return Sys4NativeSaveEncoder947.EncodeContainer(p,header,keys,default);}
        const int Entries=4+12+4;c.Refuses(()=>SharedOf(Patched(Entries+16+10,7)),Field.Framing,"key residue differs");
        c.Throws<InvalidDataException>(()=>SharedOf(Patched(Entries,5)),"foreign key type");c.Throws<InvalidDataException>(()=>SharedOf(Patched(Entries+1,(byte)'A')),"uppercase key");
        c.Refuses(()=>SharedOf(Patched(good.Length-1,1)),Field.Framing,"allocation tail");c.Refuses(()=>SharedOf(Patched(4,1)),Field.CatalogKey,"altered exponent");
        c.Refuses(()=>SharedOf(Patched(15,0xff)),Field.CatalogFlags,"stored value above modulus");
        c.Refuses(()=>SharedOf(Write(Packet.FromLive(Catalog(new uint[]{0},Array.Empty<uint>()),key,none,noText)).Append((byte)0).ToArray()),Field.Framing,"bytes after the container");

        ReadText Text(params(uint Script,uint[] Flags)[] r)=>ReadText.FromLive(r.Select(x=>new ReadText.Record(x.Script,x.Flags,0)).ToArray());
        foreach(var (t,name) in new[]{(Text(),"no records"),(Text((uint.MaxValue,Array.Empty<uint>()),(0,new uint[]{1}),(5,new uint[]{0,1,0})),"empty array and extreme script")})
        {
            byte[] file=t.Encode(0x01020304,id);var back=ReadTextOf(file);c.Check(back.Encode(0x01020304,id).AsSpan().SequenceEqual(file)&&back.Count==t.Count,"read-text "+name);
        }
        byte[] rt=Text((1,new uint[]{1,0})).Encode(1,id);byte[] Bad(int at,byte v){var b=(byte[])rt.Clone();b[at]=v;return b;}
        c.Refuses(()=>Text((1,new uint[]{2})).Encode(1,id),Field.ReadTextFlags,"mark 2");c.Refuses(()=>Text((1,new uint[]{1}),(1,new uint[]{1})).Encode(1,id),Field.ReadTextFlags,"duplicate script");
        c.Refuses(()=>ReadTextOf(rt.Append((byte)0).ToArray()),Field.Framing,"bytes after the flags");c.Refuses(()=>ReadTextOf(Bad(0x100,1)),Field.Framing,"identity padding");
        c.Throws<InvalidDataException>(()=>ReadTextOf(Bad(0x108,2)),"other read-text version");c.Throws<InvalidDataException>(()=>ReadTextOf(rt[..^1]),"cut-off flags");c.Throws<InvalidDataException>(()=>ReadTextOf(Bad(0,0)),"other magic");

        Packet Full(uint[] flags,uint[] ints,uint[] texts)=>Packet.FromLive(Catalog(flags,Array.Empty<uint>()),key,ints.Select(a=>P(a,1)).ToArray(),texts.Select(a=>P(a,new byte[]{1})).ToArray());
        var old=Full(new uint[]{0,3},new uint[]{1,2},new uint[]{7});Packet.RequireKeeps(old,Full(new uint[]{4,9},new uint[]{1,2,3},new uint[]{7,8}));c.Check(true,"growth accepted");
        c.Refuses(()=>Packet.RequireKeeps(old,Full(new uint[]{0,3},new uint[]{1},new uint[]{7})),Field.Integers,"lost integer");c.Refuses(()=>Packet.RequireKeeps(old,Full(new uint[]{0,3},new uint[]{1,2},new uint[]{8})),Field.Strings,"lost string");
        c.Refuses(()=>Packet.RequireKeeps(old,Full(new uint[]{3,0},new uint[]{1,2},new uint[]{7})),Field.CatalogFlags,"lost flag");c.Refuses(()=>Packet.RequireKeeps(old,Full(new uint[]{0,3,0},new uint[]{1,2},new uint[]{7})),Field.CatalogLayout,"other catalog size");
        ReadText.RequireKeeps(Text((1,new uint[]{0,1})),Text((1,new uint[]{1,1,0}),(2,new uint[]{0})));
        c.Refuses(()=>ReadText.RequireKeeps(Text((1,new uint[]{0,1})),Text((1,new uint[]{1,0}))),Field.ReadTextFlags,"lost mark");c.Refuses(()=>ReadText.RequireKeeps(Text((1,new uint[]{0,1})),Text()),Field.ReadTextFlags,"lost script");
    }
}
