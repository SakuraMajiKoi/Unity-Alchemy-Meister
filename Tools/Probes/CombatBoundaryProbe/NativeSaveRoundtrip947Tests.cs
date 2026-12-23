using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using Kamidori.Scripting;
using Kamidori.Vfs;
using Primary=Kamidori.Scripting.Sys4NativeSaveResources764.Primary;
using Secondary=Kamidori.Scripting.Sys4NativeSaveResources764.Secondary;
using S=NativeSaveSections947.Section;

// Reads original slots, writes only its own report. Saved text stays opaque.
internal static class NativeSaveRoundtrip947Tests
{
    private const int Budget=64*1024*1024,Body=Sys4NativeSaveContainer710.HeaderBytes;
    private sealed record Row(string Fixture,string Sha256,int PayloadBytes,int Frames,int Records,int MarkerFrames,bool PayloadEqual,string? PayloadDifferences,
        bool ReadBackEqual,string[] WithoutMarker,int StoredBytes,int StoredBytesMine,bool StoredStreamEqual,int SlackBytes,int NonzeroSlackBytes,bool FileEqual,int HistoryBytes,bool MatcherOracleEqual,string? Failure);
    // Mutable builder: the test's only way to vary one field of an immutable packet.
    private sealed class Parts
    {
        internal int Music,Bank5;internal int[] Se,Integers;internal Primary[] P;internal Secondary[] Q;internal Sys4NativeSavePacket947.Frame[] Frames;
        internal uint[] Floats,P3,P4,Copied;internal byte[][] Strings;internal Sys4NativeSavePacket947.Record[] Records;internal uint M1,M2;
        internal Parts(Sys4NativeSavePacket947 x)
        {
            Music=x.MusicTrack;Bank5=x.IgnoredBank5Count;Se=x.SoundEffects.ToArray();Integers=x.Integers.ToArray();P=x.PrimaryResources.ToArray();Q=x.SecondaryResources.ToArray();
            Frames=x.Frames.ToArray();Floats=x.FloatBits.ToArray();P3=x.IntegerPointers.ToArray();P4=x.StringPointers.ToArray();Copied=x.CopiedRecord.ToArray();
            Strings=Enumerable.Range(0,x.StringCount).Select(n=>x.StringBytes(n).ToArray()).ToArray();Records=x.Records.ToArray();M1=x.Manager4ACAC;M2=x.Manager4ACB0;
        }
        internal Sys4NativeSavePacket947 Build(Sys4NativeGameAdmission711? admission)=>new(Music,Se,P,Q,Frames,Integers,Floats,Strings,P3,P4,Bank5,Records,M1,M2,Copied,admission);
    }
    private static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static uint U(ReadOnlySpan<byte> p,int at)=>Sys4NativeSaveContainer710.U(p,at);
    private static void W(Span<byte> p,int at,uint v)=>BinaryPrimitives.WriteUInt32LittleEndian(p.Slice(at,4),v);
    private static Sys4NativeSavePacket947.Frame Frame(Sys4NativeSavePacket947.Frame f,int? parent=null,uint? script=null,int[]? returns=null,int? block=null,int? code=null,bool? marker=null)=>
        new(parent??f.Parent,script??f.ScriptId,returns??f.ReturnIndices.ToArray(),block??f.BlockIndex,code??f.CodeIndex,marker??f.StoppedAtUnmatchedReturn);
    private static byte[] Transport(ReadOnlySpan<byte> file)
    {
        int words=(int)U(file,0x124)/2;var result=new byte[words*4];uint xor=U(file,0x130),divisor=U(file,0x134);
        for(int n=0;n<words;n++){uint d=divisor&0xffff;W(result,n*4,(U(file,Body+n*8)/d<<16)+U(file,Body+n*8+4)/d^xor);xor+=0x0b0b0b0b;divisor+=0xb02;}
        return result;
    }
    private static Sys4NativeSaveSlot710 Read(byte[] file)=>Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(file,Budget));

    // Synthetic source layout: the real S4IC header with other bank lengths.
    private static Sys4NativeGameAdmission711 Layout(byte[] index,params int[] counts)
    {
        var changed=(byte[])index.Clone();
        for(int n=0;n<6;n++){W(changed,0xf0+n*4,(uint)counts[n]);W(changed,0x114+n*4,Math.Max(U(index,0x114+n*4),(uint)counts[n]));}
        return Sys4NativeGameAdmission711.FromIndex(changed);
    }
    private static int[] Counts(Sys4NativeSavePacket947 p)=>Enumerable.Range(0,6).Select(p.BankCount).ToArray();
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);var watch=Stopwatch.StartNew();
        var paths=new[]{"Ported Game/Saves/NativeImport710/InputsA/SAVE","Original Save Games/神採りアルケミーマイスター/SAVE"}
            .SelectMany(d=>Directory.EnumerateFiles(Path.Combine(root,d)).Where(p=>Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",RegexOptions.IgnoreCase)).OrderBy(p=>p,StringComparer.Ordinal)).ToArray();
        byte[] index=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster")).Resolve("SYS4INI.BIN").ReadAllBytes();
        var admission=Sys4NativeGameAdmission711.FromIndex(index);
        var rows=new Row[paths.Length];var census=new ConcurrentDictionary<string,ConcurrentDictionary<uint,byte>>();
        Parallel.For(0,paths.Length,new ParallelOptions{MaxDegreeOfParallelism=4},n=>rows[n]=Slot(root,paths[n],admission,census));
        double corpusSeconds=watch.Elapsed.TotalSeconds;
        int inputsUnchanged=Enumerable.Range(0,paths.Length).Count(n=>Hash(File.ReadAllBytes(paths[n]))==rows[n].Sha256);
        var checks=new List<string>();var failures=new List<string>();
        void Check(bool ok,string id){lock(checks)(ok?checks:failures).Add(id);}
        // Sequential cost of the largest slot, for the caller's frame planning; host .NET only.
        var largest=rows.OrderByDescending(r=>r.PayloadBytes).First();var costSlot=Read(File.ReadAllBytes(Path.Combine(root,largest.Fixture)));
        var costPacket=Sys4NativeSavePacket947.FromSlot(costSlot,admission);var costHeader=Sys4NativeSaveHeader947.FromDocument(costSlot.Container);
        byte[] costPayload=Sys4NativeSaveEncoder947.EncodePayload(costPacket),costExpanded=Expanded(costPayload);
        // Eleven samples each, first discarded as warm-up, old and new matcher interleaved.
        double[][] cost={new double[11],new double[11],new double[11],new double[11]};
        double Time(Action action){long start=Stopwatch.GetTimestamp();action();return Math.Round(Stopwatch.GetElapsedTime(start).TotalMilliseconds,1);}
        for(int n=0;n<11;n++)
        {
            cost[0][n]=Time(()=>NativeSavePlainLzss947.Compress(costExpanded));cost[1][n]=Time(()=>Sys4NativeSaveEncoder947.Compress(costExpanded));
            cost[2][n]=Time(()=>Sys4NativeSaveEncoder947.EncodePayload(costPacket));cost[3][n]=Time(()=>Sys4NativeSaveEncoder947.EncodeContainer(costPayload,costHeader,new(0,1),default));
        }
        object Cost(int n){var x=cost[n].Skip(1).Order().ToArray();return new{median=(x[4]+x[5])/2,min=x[0],max=x[9]};}
        try{Falsify(root,rows,index,admission,Check);Matcher(Check);Concurrent(root,rows,admission,Check);}catch(Exception e){failures.Add("falsification aborted: "+e);}
        Check(rows.Length==331,"corpus has 331 slots, got "+rows.Length);
        foreach(var r in rows)Check(r.Failure==null&&r.PayloadEqual&&r.ReadBackEqual&&r.StoredStreamEqual&&r.MatcherOracleEqual,r.Fixture+": "+(r.Failure??r.PayloadDifferences??"read-back"));
        Check(inputsUnchanged==rows.Length,"input hashes unchanged: "+inputsUnchanged);
        string[] constants=census.Where(x=>x.Value.Count==1).Select(x=>x.Key+"=0x"+x.Value.Keys.Single().ToString("X")).OrderBy(x=>x,StringComparer.Ordinal).ToArray();
        var report=new{status=failures.Count==0?"PASS947_OFFLINE_PACKET_ROUNDTRIP":"FAIL947",slots=rows.Length,payloadEqual=rows.Count(r=>r.PayloadEqual),readBackEqual=rows.Count(r=>r.ReadBackEqual),
            corpus=rows.Length+" files, "+rows.Select(r=>r.Sha256).Distinct().Count()+" distinct",matcherOracleEqual=rows.Count(r=>r.MatcherOracleEqual),slotsWithMarker=rows.Count(r=>r.MarkerFrames>0),markerFrames=rows.Sum(r=>r.MarkerFrames),
            withoutMarkerEqual=rows.Count(r=>r.WithoutMarker.Length==0),withoutMarkerDifferences=rows.Sum(r=>r.WithoutMarker.Length),
            storedStreamEqual=rows.Count(r=>r.StoredStreamEqual),slotsWithNonzeroSlack=rows.Count(r=>r.NonzeroSlackBytes>0),wholeFileEqual=rows.Count(r=>r.FileEqual),
            inputsUnchanged,checks=checks.Count,failures,largestPayloadBytes=costPayload.Length,plainMatcherMs=Cost(0),matcherMs=Cost(1),payloadMs=Cost(2),containerMs=Cost(3),corpusSeconds,totalSeconds=watch.Elapsed.TotalSeconds,constants,
            varying=census.Where(x=>x.Value.Count>1).Select(x=>x.Key+" ("+x.Value.Count+" values)").OrderBy(x=>x,StringComparer.Ordinal).ToArray(),
            scope="Offline format round trip only. No live session source, file writer, save UI, native execution or gameplay acceptance."};
        var options=new JsonSerializerOptions{WriteIndented=true};
        File.WriteAllText(Path.Combine(output,"roundtrip947.json"),JsonSerializer.Serialize(report,options));
        File.WriteAllText(Path.Combine(output,"roundtrip947-slots.json"),JsonSerializer.Serialize(rows,options));
        File.WriteAllLines(Path.Combine(output,"roundtrip947-checks.txt"),checks);
        Console.WriteLine($"{report.status} slots={rows.Length} payload={report.payloadEqual} readback={report.readBackEqual} marker={report.slotsWithMarker} omittedMarkerEqual={report.withoutMarkerEqual} stream={report.storedStreamEqual} oracle={report.matcherOracleEqual} corpus=[{report.corpus}] file={report.wholeFileEqual} inputs={inputsUnchanged} checks={checks.Count} failures={failures.Count} seconds={report.totalSeconds:F1}");
        if(failures.Count!=0)throw new InvalidDataException("Roundtrip947:\n"+string.Join("\n",failures));
    }
    private static Row Slot(string root,string path,Sys4NativeGameAdmission711 admission,ConcurrentDictionary<string,ConcurrentDictionary<uint,byte>> census)
    {
        string fixture=Path.GetRelativePath(root,path).Replace('\\','/');byte[] file=File.ReadAllBytes(path);string sha=Hash(file);
        try
        {
            var slot=Read(file);var original=slot.Container.Payload.ToArray();var packet=Sys4NativeSavePacket947.FromSlot(slot,admission);
            byte[] payload=Sys4NativeSaveEncoder947.EncodePayload(packet);var differences=NativeSaveSections947.Compare(original,payload);
            var header=Sys4NativeSaveHeader947.FromDocument(slot.Container);
            if(U(file,0x134)>0xffff)throw new InvalidDataException("Stored divisor exceeds 16 bits.");
            byte[] mine=Sys4NativeSaveEncoder947.Encode(packet,header,new(U(file,0x130),(ushort)U(file,0x134)),slot.Container.Trailer.Span);
            var again=Read(mine);
            bool readBack=NativeSaveSections947.Compare(original,again.Container.Payload.Span).Count==0&&again.Container.Payload.Span.SequenceEqual(original)&&
                again.Container.Header.Span[..0x11c].SequenceEqual(slot.Container.Header.Span[..0x11c])&&again.Container.Trailer.Span.SequenceEqual(slot.Container.Trailer.Span)&&
                Sys4NativeSaveEncoder947.EncodePayload(Sys4NativeSavePacket947.FromSlot(again,admission)).AsSpan().SequenceEqual(original);
            var without=new Parts(packet);int markers=without.Frames.Count(f=>f.StoppedAtUnmatchedReturn);
            without.Frames=without.Frames.Select(f=>Frame(f,marker:false)).ToArray();
            var omitted=NativeSaveSections947.Compare(original,Sys4NativeSaveEncoder947.EncodePayload(without.Build(admission)))
                .Select(d=>$"{d.Section}.{d.Field} frame {d.Index}: 0x{d.Left:X8} -> 0x{d.Right:X8}").ToArray();
            byte[] ours=Transport(mine),theirs=Transport(file);int stored=(int)U(theirs,8),storedMine=(int)U(ours,8);
            var slack=theirs.AsSpan(12+stored);int nonzero=0;foreach(byte value in slack)if(value!=0)nonzero++;
            Census(packet,header,census);
            return new(fixture,sha,original.Length,packet.Frames.Length,packet.Records.Length,markers,differences.Count==0&&payload.AsSpan().SequenceEqual(original),
                differences.Count==0?null:NativeSaveSections947.Summary(differences),readBack,omitted,stored,storedMine,
                stored==storedMine&&theirs.AsSpan(0,12+stored).SequenceEqual(ours.AsSpan(0,12+stored)),slack.Length,nonzero,mine.AsSpan().SequenceEqual(file),slot.Container.Trailer.Length,Same(Expanded(payload)),null);
        }
        catch(Exception e){return new(fixture,sha,0,0,0,0,false,null,false,Array.Empty<string>(),0,0,false,0,0,false,0,false,e.GetType().Name+": "+e.Message);}
    }
    // Numeric field values only (capped); text is represented by its lengths.
    private static void Census(Sys4NativeSavePacket947 p,Sys4NativeSaveHeader947 h,ConcurrentDictionary<string,ConcurrentDictionary<uint,byte>> census)
    {
        void Add(string field,uint value){var set=census.GetOrAdd(field,_=>new());if(set.Count<1000)set.TryAdd(value,0);}
        Add("header.FormatTag",h.FormatTag);Add("header.PlaySeconds",h.PlaySeconds);Add("header.IdentityBytes",(uint)h.GameIdentity.Length);
        Add("Cutoff",(uint)p.Cutoff);Add("CutoffParent",(uint)p.CutoffParent);Add("MusicTrack",(uint)p.MusicTrack);
        for(int n=0;n<10;n++)Add("SoundEffects["+n+"]",(uint)p.SoundEffects[n]);
        foreach(var r in p.PrimaryResources){Add("Primary.Id",(uint)r.Id);Add("Primary.Flag",(uint)r.Flag);Add("Primary.OpaqueWord",r.OpaqueWord);}
        foreach(var r in p.SecondaryResources){Add("Secondary.Id",(uint)r.Id);Add("Secondary.Parameter",r.Parameter);Add("Secondary.Flag",(uint)r.Flag);Add("Secondary.OpaqueWord3",r.OpaqueWord3);Add("Secondary.OpaqueWord4",r.OpaqueWord4);}
        for(int n=0;n<p.Frames.Length;n++)
        {var f=p.Frames[n];Add("Frame.Parent-minus-index",(uint)(f.Parent-n));Add("Frame.ScriptId",f.ScriptId);Add("Frame.ReturnDepth",(uint)f.ReturnIndices.Length);Add("Frame.BlockIndex",(uint)f.BlockIndex);Add("Frame.CodeIndex",(uint)f.CodeIndex);Add("Frame.UnmatchedMarker",f.StoppedAtUnmatchedReturn?1u:0);}
        for(int bank=0;bank<6;bank++)Add("BankCount["+bank+"]",(uint)p.BankCount(bank));
        foreach(uint v in p.FloatBits)Add("Floats",v);foreach(uint v in p.IntegerPointers)Add("IntegerPointers",v);foreach(uint v in p.StringPointers)Add("StringPointers",v);
        Add("Records.Count",(uint)p.Records.Length);Add("Manager4ACAC",p.Manager4ACAC);Add("Manager4ACB0",p.Manager4ACB0);
        for(int k=0;k<185;k++)Add("CopiedRecord["+k+"]",p.CopiedRecord[k]);
        foreach(var r in p.Records)for(int k=0;k<185;k++)Add("Record.Word["+k+"]",r.Words[k]);
    }
    private static byte[] Expanded(byte[] payload)
    {
        // CRC words come from an independent bitwise calculation.
        var result=new byte[payload.Length+8];payload.CopyTo(result,8);uint m=uint.MaxValue,l=uint.MaxValue;
        foreach(byte v in payload)
        {m^=(uint)v<<24;l^=v;for(int k=0;k<8;k++){m=(m&0x80000000)!=0?(m<<1)^0x04c11db7:m<<1;l=(l&1)!=0?(l>>1)^0xedb88320:l>>1;}}
        W(result,0,~m);W(result,4,~l);return result;
    }
    private static bool Same(byte[] source)=>NativeSavePlainLzss947.Compress(source).AsSpan().SequenceEqual(Sys4NativeSaveEncoder947.Compress(source));
    // Equal-run shortcut against the plain matcher on adversarial and random data.
    private static void Matcher(Action<bool,string> check)
    {
        void Group(string name,IEnumerable<byte[]> cases)
        {int count=0,bad=0;string first="";foreach(var data in cases){count++;if(!Same(data)){bad++;if(first=="")first=" first failing length "+data.Length;}}check(bad==0,$"matcher oracle {name}: {count-bad}/{count} equal{first}");}
        byte[] Join(params byte[][] parts)=>parts.SelectMany(x=>x).ToArray();byte[] Fill(byte value,int count)=>Enumerable.Repeat(value,count).ToArray();
        Group("all lengths 1..80, four fills",from n in Enumerable.Range(1,80) from v in new byte[]{0,1,128,255} select Fill(v,n));
        Group("run lengths 15..22 around separators",from a in Enumerable.Range(15,8) from b in Enumerable.Range(15,8) from v in new byte[]{0,7,255} select Join(Fill(v,a),new byte[]{3},Fill(v,b),new byte[]{3,4},Fill(v,a),Fill((byte)(v^1),b),Fill(v,a)));
        Group("runs crossing the ring edges",from lead in Enumerable.Range(4060,60) from v in new byte[]{0,9} select Join(Enumerable.Range(0,lead).Select(n=>(byte)(n*n>>5)).ToArray(),Fill(v,4096+lead%50),new byte[]{1,2},Fill(v,40)));
        Group("run ends at source end",from lead in Enumerable.Range(0,40) from run in Enumerable.Range(16,8) select Join(Enumerable.Range(0,lead).Select(n=>(byte)n).ToArray(),Fill(0,run)));
        Group("long run then repeat of its edge",from run in new[]{4077,4078,4079,4095,4096,4097,8192,12289} from v in new byte[]{0,200} select Join(new byte[]{1,2,3},Fill(v,run),new byte[]{1,2,3},Fill(v,run),new byte[]{1,2,3}));
        var random=new Random(9472);
        byte[] Runs(int length,int symbols,int longest)
        {var data=new List<byte>();while(data.Count<length)data.AddRange(Fill((byte)(random.Next(symbols)*(symbols<5?85:1)),1+random.Next(longest)));return data.Take(length).ToArray();}
        Group("random runs",Enumerable.Range(0,3000).Select(_=>Runs(1+random.Next(12000),1+random.Next(6),1+random.Next(60))));
        Group("random runs, wide alphabet",Enumerable.Range(0,500).Select(_=>Runs(1+random.Next(12000),256,1+random.Next(300))));
        Group("random bytes, small alphabets",Enumerable.Range(0,500).Select(_=>{int symbols=2+random.Next(255);return Enumerable.Range(0,1+random.Next(9000)).Select(_=>(byte)random.Next(symbols)).ToArray();}));
        Group("self copies",Enumerable.Range(0,500).Select(_=>
        {var data=new List<byte>(Runs(50,4,30));while(data.Count<9000){int back=1+random.Next(Math.Min(data.Count,4200)),count=1+random.Next(80);for(int n=0;n<count;n++)data.Add(data[^back]);if(random.Next(3)==0)data.Add((byte)random.Next(256));}return data.ToArray();}));
    }
    // One immutable packet encoded from two threads at once, and two packets at once.
    private static void Concurrent(string root,Row[] rows,Sys4NativeGameAdmission711 admission,Action<bool,string> check)
    {
        var mutable=new[]{typeof(Sys4NativeSaveEncoder947),typeof(Sys4NativeSavePacket947),typeof(Sys4NativeSaveHeader947),typeof(Sys4NativeSaveContainer710)}
            .SelectMany(t=>t.GetFields(System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public)).Where(f=>!f.IsLiteral&&!f.IsInitOnly).Select(f=>f.Name).ToArray();
        check(mutable.Length==0,"no assignable static field: ["+string.Join(",",mutable)+"]");
        var inputs=new[]{rows[0],rows.OrderByDescending(r=>r.PayloadBytes).First()}.Select(r=>File.ReadAllBytes(Path.Combine(root,r.Fixture))).Select(file=>{var slot=Read(file);
            return (File:file,Packet:Sys4NativeSavePacket947.FromSlot(slot,admission),Header:Sys4NativeSaveHeader947.FromDocument(slot.Container),Keys:new Sys4NativeSaveEncoder947.Keys(U(file,0x130),(ushort)U(file,0x134)),Tail:slot.Container.Trailer.ToArray());}).ToArray();
        for(int round=0;round<4;round++)foreach(var (a,b) in new[]{(0,0),(1,1),(0,1)})
        {
            var made=new byte[2][];Exception? failure=null;using var start=new Barrier(2);
            var threads=new[]{a,b}.Select((which,n)=>new Thread(()=>{try{var x=inputs[which];start.SignalAndWait();made[n]=Sys4NativeSaveEncoder947.Encode(x.Packet,x.Header,x.Keys,x.Tail);}catch(Exception e){failure=e;}})).ToArray();
            foreach(var t in threads)t.Start();foreach(var t in threads)t.Join();
            check(failure==null&&made[0].AsSpan().SequenceEqual(inputs[a].File)&&made[1].AsSpan().SequenceEqual(inputs[b].File),$"concurrent encode round {round} packets {a},{b} {failure?.Message}");
        }
    }
    private static void Falsify(string root,Row[] rows,byte[] index,Sys4NativeGameAdmission711 admission,Action<bool,string> check)
    {
        // Structural extremes plus an even spread over the distinct files.
        var distinct=rows.DistinctBy(x=>x.Sha256).ToArray();
        var chosen=new[]{rows[0],rows.OrderByDescending(x=>x.Records).First(),rows.OrderBy(x=>x.Records).First(),rows.First(x=>x.Frames>2),rows.First(x=>x.MarkerFrames>0),rows.First(x=>x.MarkerFrames==0),rows[^1]}
            .Concat(distinct.Where((_,n)=>n%24==12)).DistinctBy(x=>x.Sha256).Select(x=>(Path:x.Fixture,Slot:Read(File.ReadAllBytes(Path.Combine(root,x.Fixture))))).ToArray();
        check(chosen.Length>=10,"falsification uses "+chosen.Length+" distinct slots");
        Parallel.ForEach(chosen,new ParallelOptions{MaxDegreeOfParallelism=4},x=>FalsifySlot(x.Path,x.Slot,index,admission,check));
        Compression(chosen[0].Slot,check);
    }
    private static void FalsifySlot(string path,Sys4NativeSaveSlot710 slot,byte[] index,Sys4NativeGameAdmission711 admission,Action<bool,string> check)
    {
        {
            string name=path.StartsWith("Original")?"Original/"+Path.GetFileName(path):"InputsA/"+Path.GetFileName(path);byte[] p=slot.Container.Payload.ToArray();
            int counts=slot.BankOffsets[0]-24,text=slot.BankOffsets[2],last=slot.Frames.Length-1,frame=0x5304+last*0x414,record=slot.RecordHeaderOffset+8,manager=record+slot.RecordCount*0xb94;
            int textUsed=0;{var raw=slot.OpaqueStrings.Span;for(int n=0;n<slot.BankCounts[2];n++)textUsed+=raw[textUsed..].IndexOf((byte)0)+1;}
            int letter=slot.OpaqueStrings.Span.IndexOfAnyExcept((byte)0);
            // Byte-level alteration at the edges of every section.
            var edits=new List<(S Section,string What,int At,uint Xor)>{
                (S.Header,"cutoff",0,1),(S.Header,"cutoff parent",4,4),(S.Header,"music",8,0x80000000),(S.SoundEffects,"first",12,1),(S.SoundEffects,"last",48,1),
                (S.PrimaryResources,"first",0x34,1),(S.PrimaryResources,"last",0x4e0,1),(S.SecondaryResources,"first",0x4e4,1),(S.SecondaryResources,"last",0x5300,1),
                (S.Frames,"parent",frame,2),(S.Frames,"script",frame+4,1),(S.Frames,"block",frame+0x40c,1),(S.Frames,"code",frame+0x410,1),(S.Frames,"return count",frame+8,0x10000),
                (S.UnusedReturnWords,"last",frame+0x408,1),(S.Integers,"first",slot.BankOffsets[0],1),(S.Integers,"last",slot.BankOffsets[1]-4,0x80000000),(S.Floats,"first",slot.BankOffsets[1],1),
                (S.StringWords,"count",text-4,1),(S.StringSlack,"last byte",slot.BankOffsets[3]-4,0x01000000),(S.IntegerPointers,"first",slot.BankOffsets[3],1),(S.StringPointers,"first",slot.BankOffsets[4],1),(S.IgnoredBank5,"first",slot.BankOffsets[5],1),
                (S.RecordHeader,"width",slot.RecordHeaderOffset,4),(S.RecordHeader,"count",slot.RecordHeaderOffset+4,1),(S.Records,"ID",record,0x40000000),(S.Records,"first word",record+4,1),(S.Records,"last word",manager-0xb94+4+184*4,1),
                (S.RecordPadding,"first",record+4+740,1),(S.RecordPadding,"last",manager-4,1),(S.Manager,"4ACAC",manager,1),(S.Manager,"4ACB0",manager+4,1),(S.CopiedRecord,"first",manager+8,1),(S.CopiedRecord,"last",manager+8+184*4,1),
                (S.AllocationTail,"first",manager+8+740,1),(S.AllocationTail,"last",p.Length-4,1)};
            for(int n=0;n<6;n++)edits.Add((S.BankCounts,"bank "+n,counts+n*4,1));
            foreach(var e in edits)
            {
                var changed=(byte[])p.Clone();W(changed,e.At,U(changed,e.At)^e.Xor);var d=NativeSaveSections947.Compare(p,changed);
                check(d.Count>0&&d.All(x=>x.Section==e.Section),$"{name} byte edit {e.Section}/{e.What} reported as [{NativeSaveSections947.Summary(d)}]");
            }
            {
                var changed=(byte[])p.Clone();changed[text+letter]^=(byte)(changed[text+letter]==1?2:1);var d=NativeSaveSections947.Compare(p,changed);
                check(d.Count==1&&d[0].Section==S.Strings&&d[0].Left==null&&d[0].Right==null,$"{name} byte edit Strings reported without content [{NativeSaveSections947.Summary(d)}]");
                foreach(int size in new[]{p.Length-4,p.Length+4,0,3})
                {var other=new byte[size];p.AsSpan(0,Math.Min(size,p.Length)).CopyTo(other);var x=NativeSaveSections947.Compare(p,other);check(x.Count==1&&(x[0].Section==S.Extent||size<4),$"{name} payload size {size-p.Length:+0;-0} reported [{NativeSaveSections947.Summary(x)}]");}
            }
            // Value-level alteration through the typed model and encoder.
            var source=Sys4NativeSavePacket947.FromSlot(slot,admission);
            void Value(S section,string what,Action<Parts> edit,params S[] also)
            {
                var parts=new Parts(source);edit(parts);var d=NativeSaveSections947.Compare(p,Sys4NativeSaveEncoder947.EncodePayload(parts.Build(admission)));var seen=d.Select(x=>x.Section).ToHashSet();
                check(seen.SetEquals(also.Append(section)),$"{name} model edit {section}/{what} reported as [{NativeSaveSections947.Summary(d)}]");
            }
            Value(S.Header,"music",x=>x.Music^=1);Value(S.SoundEffects,"channel 9",x=>x.Se[9]--);
            Value(S.PrimaryResources,"row 99",x=>x.P[99]=new(x.P[99].Id,x.P[99].Flag+1,x.P[99].OpaqueWord));
            Value(S.SecondaryResources,"row 999",x=>x.Q[999]=new(x.Q[999].Id,x.Q[999].Parameter,x.Q[999].Flag,x.Q[999].OpaqueWord3,x.Q[999].OpaqueWord4+1));
            Value(S.Frames,"script",x=>x.Frames[last]=Frame(x.Frames[last],script:x.Frames[last].ScriptId+1));Value(S.Frames,"block",x=>x.Frames[0]=Frame(x.Frames[0],block:x.Frames[0].BlockIndex+1));
            Value(S.UnusedReturnWords,"marker",x=>x.Frames[last]=Frame(x.Frames[last],marker:!x.Frames[last].StoppedAtUnmatchedReturn));
            Value(S.Integers,"last",x=>x.Integers[^1]^=int.MinValue);Value(S.Floats,"negative NaN",x=>x.Floats[0]=x.Floats[0]==0xffc00001?0xffc00002:0xffc00001);
            Value(S.IntegerPointers,"cell",x=>x.P3[0]++);Value(S.StringPointers,"cell",x=>x.P4[0]++);
            Value(S.Records,"negative word",x=>{var w=x.Records[^1].Words.ToArray();w[184]^=0x80000000;x.Records[^1]=new(x.Records[^1].Id,w);});
            //The writer allocates0x2E8 words per record but advances0x2E5, so the count also changes the tail length.
            Value(S.Records,"removed",x=>x.Records=x.Records[1..],S.RecordHeader,S.AllocationTail);
            Value(S.Manager,"both",x=>{x.M1++;x.M2--;});Value(S.CopiedRecord,"word 100",x=>x.Copied[100]++);
            {
                var parts=new Parts(source);parts.Integers=parts.Integers[..^1];var made=parts.Build(null);var d=NativeSaveSections947.Compare(p,Sys4NativeSaveEncoder947.EncodePayload(parts.Build(Layout(index,Counts(made)))));
                check(d.Count==1&&d[0].Section==S.BankCounts,$"{name} shorter integer bank reported [{NativeSaveSections947.Summary(d)}]");
            }
            for(int extra=1;extra<=8;extra++) //Every string length residue must reproduce the native word rule and read back.
            {
                var parts=new Parts(source);parts.Strings[^1]=Enumerable.Repeat((byte)'x',extra).ToArray();var made=Sys4NativeSaveEncoder947.EncodePayload(parts.Build(admission));
                var back=Sys4NativeSavePacket947.FromSlot(Read(Sys4NativeSaveEncoder947.EncodeContainer(made,Sys4NativeSaveHeader947.FromDocument(slot.Container),new(0,1),default)),admission);
                check(Sys4NativeSaveEncoder947.EncodePayload(back).AsSpan().SequenceEqual(made)&&back.StringBytes(back.StringCount-1).Length==extra,$"{name} string length +{extra} round trip");
            }
            // Refusals: model construction.
            void Refuse(Sys4NativeSaveSection947 section,string what,Action action)
            {
                string result="accepted";try{action();}catch(Sys4NativeSaveRefusal947 e){result=e.Section.ToString();}catch(Exception e){result=e.GetType().Name;}
                check(result==section.ToString(),$"{name} refuse {section}/{what}: {result}");
            }
            void Bad(Sys4NativeSaveSection947 section,string what,Action<Parts> edit)=>Refuse(section,what,()=>{var x=new Parts(source);edit(x);x.Build(admission);});
            const Sys4NativeSaveSection947 F=Sys4NativeSaveSection947.Frames;
            Bad(Sys4NativeSaveSection947.SoundEffects,"9 channels",x=>x.Se=x.Se[1..]);Bad(Sys4NativeSaveSection947.PrimaryResources,"101 rows",x=>x.P=x.P.Append(default).ToArray());
            Bad(Sys4NativeSaveSection947.SecondaryResources,"999 rows",x=>x.Q=x.Q[1..]);Bad(Sys4NativeSaveSection947.CopiedRecord,"184 words",x=>x.Copied=x.Copied[1..]);
            Bad(Sys4NativeSaveSection947.IgnoredBank5,"negative count",x=>x.Bank5=-1);Bad(F,"no frame",x=>x.Frames=x.Frames[..0]);Bad(F,"absent frame",x=>x.Frames[0]=null!);
            Bad(F,"41 frames",x=>x.Frames=Chain(41));Bad(F,"parent -11 (load callback)",x=>x.Frames[0]=Frame(x.Frames[0],parent:-11));Bad(F,"parent -10 (transfer)",x=>x.Frames[0]=Frame(x.Frames[0],parent:-10));
            Bad(F,"own parent",x=>x.Frames[last]=Frame(x.Frames[last],parent:last));Bad(F,"parent -2",x=>x.Frames[0]=Frame(x.Frames[0],parent:-2));
            Bad(F,"block -2",x=>x.Frames[0]=Frame(x.Frames[0],block:-2));Bad(F,"code -2",x=>x.Frames[0]=Frame(x.Frames[0],code:-2));Bad(F,"cutoff child",x=>x.Frames[last]=Frame(x.Frames[last],code:0));
            Bad(F,"depth 257",x=>x.Frames[0]=Frame(x.Frames[0],returns:new int[257]));Bad(F,"marker at depth 256",x=>x.Frames[0]=Frame(x.Frames[0],returns:new int[256],marker:true));
            Bad(F,"negative return",x=>x.Frames[0]=Frame(x.Frames[0],returns:new[]{-1}));
            Bad(Sys4NativeSaveSection947.Records,"unsorted IDs",x=>(x.Records[0],x.Records[1])=(x.Records[1],x.Records[0]));Bad(Sys4NativeSaveSection947.Records,"duplicate ID",x=>x.Records[1]=x.Records[0]);
            Bad(Sys4NativeSaveSection947.Records,"unsigned order",x=>{x.Records[^1]=new(int.MinValue,x.Records[^1].Words);});Bad(Sys4NativeSaveSection947.Records,"186 words",x=>x.Records[0]=new(x.Records[0].Id,new uint[186]));
            Bad(Sys4NativeSaveSection947.Strings,"embedded terminator",x=>x.Strings[0]=new byte[]{65,0,66});Bad(Sys4NativeSaveSection947.Strings,"absent",x=>x.Strings[0]=null!);
            // Refusals: bytes the framing reader accepts but the native writer cannot make.
            void BadPayload(Sys4NativeSaveSection947 section,string what,params (int At,uint Value)[] words)=>Refuse(section,what,()=>
            {var q=(byte[])p.Clone();foreach(var (at,value) in words)W(q,at,value);Sys4NativeSavePacket947.FromSlot(Read(Sys4NativeSaveEncoder947.EncodeContainer(q,Sys4NativeSaveHeader947.FromDocument(slot.Container),new(0,1),default)));});
            BadPayload(Sys4NativeSaveSection947.Header,"cutoff parent",(4,77));BadPayload(F,"return residue value",(frame+0x408,7));
            BadPayload(Sys4NativeSaveSection947.IgnoredBank5,"content",(slot.BankOffsets[5],1));BadPayload(Sys4NativeSaveSection947.Allocation,"record padding",(manager-4,1));
            BadPayload(Sys4NativeSaveSection947.Allocation,"tail",(p.Length-4,1));BadPayload(Sys4NativeSaveSection947.Strings,"slack",(slot.BankOffsets[3]-4,U(p,slot.BankOffsets[3]-4)|0x01000000));
            BadPayload(Sys4NativeSaveSection947.Records,"unsorted stored IDs",(record,U(p,record+0xb94)),(record+0xb94,U(p,record)));
            // Frame capacity: 40 is accepted and reads back, 41 is refused both as a model and as stored bytes.
            Sys4NativeSavePacket947.Frame[] Chain(int count)=>Enumerable.Range(0,count).Select(n=>new Sys4NativeSavePacket947.Frame(n-1,(uint)n,new[]{n},n,n==count-1?-1:n,n==count-1)).ToArray();
            {
                var parts=new Parts(source){Frames=Chain(40)};var full=Sys4NativeSaveEncoder947.EncodePayload(parts.Build(admission));
                var back=Read(Sys4NativeSaveEncoder947.EncodeContainer(full,Sys4NativeSaveHeader947.FromDocument(slot.Container),new(0,1),default));
                check(back.Frames.Length==40&&Sys4NativeSaveEncoder947.EncodePayload(Sys4NativeSavePacket947.FromSlot(back,admission)).AsSpan().SequenceEqual(full),name+" 40 frames round trip");
                int at=0x5304+40*0x414;var more=new byte[full.Length+0x414];full.AsSpan(0,at).CopyTo(more);full.AsSpan(at-0x414,0x414).CopyTo(more.AsSpan(at));full.AsSpan(at).CopyTo(more.AsSpan(at+0x414));W(more,0,40);
                Refuse(F,"41 stored frames",()=>Sys4NativeSavePacket947.FromSlot(Read(Sys4NativeSaveEncoder947.EncodeContainer(more,Sys4NativeSaveHeader947.FromDocument(slot.Container),new(0,1),default))));
            }
            // Bank admission cannot be skipped, and each bank count is checked.
            Refuse(Sys4NativeSaveSection947.Header,"payload without admission",()=>Sys4NativeSaveEncoder947.EncodePayload(Sys4NativeSavePacket947.FromSlot(slot)));
            var realHeader=Sys4NativeSaveHeader947.FromDocument(slot.Container);
            Refuse(Sys4NativeSaveSection947.Header,"container without admission",()=>Sys4NativeSaveEncoder947.Encode(new Parts(source).Build(null),realHeader,new(0,1),default));
            Refuse(Sys4NativeSaveSection947.GameHeader,"foreign game identity",()=>Sys4NativeSaveEncoder947.Encode(source,new Sys4NativeSaveHeader947(realHeader.FormatTag,new byte[]{65},realHeader.LocalTime,0),new(0,1),default));
            var bankSections=new[]{Sys4NativeSaveSection947.Integers,Sys4NativeSaveSection947.Floats,Sys4NativeSaveSection947.Strings,Sys4NativeSaveSection947.PointerBanks,Sys4NativeSaveSection947.PointerBanks,Sys4NativeSaveSection947.IgnoredBank5};
            for(int bank=0;bank<6;bank++)
            {var other=Counts(source);other[bank]++;var layout=Layout(index,other);Refuse(bankSections[bank],"admission bank "+bank,()=>new Parts(source).Build(layout));}
            // Synthetic nonzero floats and pointers in wider banks: the corpus has one zero cell in each.
            {
                var wide=new Parts(source){Floats=new uint[]{0x3f800000,0x80000000,0x7fc00001,1,0xff800000},P3=new uint[]{0x00401000,0xffffffff,7},P4=new uint[]{0x12345678,0,0x80000000,9},Bank5=3};
                var layout=Layout(index,wide.Integers.Length,5,wide.Strings.Length,3,4,3);byte[] full=Sys4NativeSaveEncoder947.EncodePayload(wide.Build(layout));
                var back=Read(Sys4NativeSaveEncoder947.Encode(wide.Build(layout),realHeader,new(0,1),default));var again=Sys4NativeSavePacket947.FromSlot(back,layout);
                check(back.Container.Payload.Span.SequenceEqual(full)&&again.FloatBits.SequenceEqual(wide.Floats)&&again.IntegerPointers.SequenceEqual(wide.P3)&&again.StringPointers.SequenceEqual(wide.P4)&&again.IgnoredBank5Count==3,name+" synthetic float/pointer banks round trip");
                foreach(var (bank,section,cells) in new[]{(1,S.Floats,5),(3,S.IntegerPointers,3),(4,S.StringPointers,4),(5,S.IgnoredBank5,3)})for(int cell=0;cell<cells;cell++)foreach(uint xor in new uint[]{1,0x80000000})
                {
                    var changed=(byte[])full.Clone();int at=back.BankOffsets[bank]+cell*4;W(changed,at,U(changed,at)^xor);var d=NativeSaveSections947.Compare(full,changed);
                    check(d.Count==1&&d[0].Section==section&&d[0].Index==cell&&(d[0].Left^d[0].Right)==xor,$"{name} synthetic {section}[{cell}]^{xor:X} reported as [{NativeSaveSections947.Summary(d)}]");
                }
                foreach(var (section,edit) in new (S,Action<Parts>)[]{(S.Floats,x=>x.Floats[4]=0),(S.IntegerPointers,x=>x.P3[2]=0),(S.StringPointers,x=>x.P4[3]=0)})
                {var parts=new Parts(again);edit(parts);var d=NativeSaveSections947.Compare(full,Sys4NativeSaveEncoder947.EncodePayload(parts.Build(layout)));check(d.Count==1&&d[0].Section==section,$"{name} synthetic model edit {section} reported as [{NativeSaveSections947.Summary(d)}]");}
            }
            // Refusals: container, header and transform inputs; then existing reader versus truncated/oversized output.
            var header=Sys4NativeSaveHeader947.FromDocument(slot.Container);byte[] identity=header.GameIdentity.ToArray();ushort[] time=header.LocalTime.ToArray();
            const Sys4NativeSaveSection947 G=Sys4NativeSaveSection947.GameHeader,C=Sys4NativeSaveSection947.Container;
            Refuse(G,"empty identity",()=>new Sys4NativeSaveHeader947(0,default,time,0));Refuse(G,"232-byte identity",()=>new Sys4NativeSaveHeader947(0,Enumerable.Repeat((byte)1,232).ToArray(),time,0));
            Refuse(G,"month 13",()=>{var t=(ushort[])time.Clone();t[1]=13;_=new Sys4NativeSaveHeader947(0,identity,t,0);});Refuse(G,"seven time words",()=>new Sys4NativeSaveHeader947(0,identity,time.AsSpan(1),0));
            Refuse(C,"even divisor",()=>new Sys4NativeSaveEncoder947.Keys(0,2));Refuse(C,"default keys",()=>Sys4NativeSaveEncoder947.EncodeContainer(p,header,default,default));
            Refuse(C,"rand 0x8000",()=>Sys4NativeSaveEncoder947.Keys.FromNativeDraws(0,0,0x8000));Refuse(C,"odd payload",()=>Sys4NativeSaveEncoder947.EncodeContainer(p.AsSpan(1),header,new(0,1),default));Refuse(C,"empty payload",()=>Sys4NativeSaveEncoder947.EncodeContainer(default,header,new(0,1),default));
            var keys=Sys4NativeSaveEncoder947.Keys.FromNativeDraws(0x7fff,0x1234,0x7ffe);check(keys.Xor==0x7fff1234&&keys.Divisor==0x7fff,"native key derivation");
            byte[] whole=Sys4NativeSaveEncoder947.EncodeContainer(p,header,keys,default);check(Read(whole).Container.Payload.Span.SequenceEqual(p),name+" native-style keys read back");
            void ReaderRefuses(string what,byte[] file){bool refused=false;try{Read(file);}catch(InvalidDataException){refused=true;}check(refused,name+" existing reader refuses "+what);}
            ReaderRefuses("truncated container",whole[..^1]);{var bad=(byte[])whole.Clone();bad[Body+5]^=1;ReaderRefuses("altered body",bad);}
            foreach(int delta in new[]{-4,4}){var q=new byte[p.Length+delta];p.AsSpan(0,Math.Min(p.Length,q.Length)).CopyTo(q);ReaderRefuses("payload size "+delta,Sys4NativeSaveEncoder947.EncodeContainer(q,header,keys,default));}
            {var q=(byte[])p.Clone();W(q,counts,U(q,counts)+1);ReaderRefuses("bad bank count",Sys4NativeSaveEncoder947.EncodeContainer(q,header,keys,default));}
        }
    }
    // Transport edge cases. Incompressible input needs the unproved raw form and is refused.
    private static void Compression(Sys4NativeSaveSlot710 slot,Action<bool,string> check)
    {
        var any=Sys4NativeSaveHeader947.FromDocument(slot.Container);var random=new Random(947);
        // Matches reach back at most4077 bytes, so a random block repeated at4096 is still incompressible.
        var block=new byte[4096];random.NextBytes(block);
        foreach(var (what,length,raw,make) in new (string,int,bool,Func<int,byte>)[]{("4 bytes",4,true,n=>(byte)n),("40 zeros",40,false,n=>0),("zeros",100000,false,n=>0),("random",65536,true,n=>(byte)random.Next(256)),
            ("period 4096",40000,true,n=>block[n%4096]),("period 4077",40000,false,n=>block[n%4077]),("two symbols",50000,false,n=>(byte)random.Next(2))})
        {
            var data=Enumerable.Range(0,length).Select(make).ToArray();string result;
            try
            {
                byte[] file=Sys4NativeSaveEncoder947.EncodeContainer(data,any,new(0xdeadbeef,0xffff),new byte[]{1,2,3});var doc=Sys4NativeSaveContainer710.Read(file,Budget);
                result=doc.Payload.Span.SequenceEqual(data)&&doc.Trailer.Length==3?"read back":"mismatch";
            }
            catch(Sys4NativeSaveRefusal947 e){result=e.Section+": "+e.Reason;}
            check(result==(raw?"Container: incompressible payload needs the unproved native raw-storage form":"read back"),$"transport {what}: {result}");
        }
    }
}
