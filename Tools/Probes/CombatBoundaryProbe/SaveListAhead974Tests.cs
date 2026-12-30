using System.Buffers.Binary;
using System.Reflection;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

// 974: what the Save/Load list prepares ahead gives the answers of the list itself. Counts, hashes and offsets only.
// 1. The faster container: every imported save, synthetic streams and damaged ones, against the plain version of 973 below.
// 2. Inspections: same facts, same refusals, nothing used of a file that has changed, the load's kept documents stay.
// 3. The list beside a helper that opens the same files: no row looks empty. 4. Decoded pictures. 5. The names of the menu methods.
internal static class SaveListAhead974Tests
{
    private const int Budget=64*1024*1024;
    private static int checks,failures;
    private static void Expect(bool ok,string what){checks++;if(!ok){failures++;Console.WriteLine("FAILED "+what);}}
    // The container of 973, step by step as recovered.
    private static byte[] PlainExpand(byte[] source,int length)
    {
        var ring=new byte[0x1000];var known=new bool[0x1000];for(int n=0;n<0xfee;n++)known[n]=true;
        var output=new byte[length];int input=0,at=0,cursor=0xfee;uint flags=0;
        while(input<source.Length&&at<length)
        {
            flags>>=1;if((flags&0x100)==0)flags=(uint)(source[input++]|0xff00);
            if((flags&1)!=0)
            {
                if(input>=source.Length)throw new InvalidDataException("Truncated native literal.");
                byte value=source[input++];output[at++]=value;ring[cursor]=value;known[cursor]=true;cursor=(cursor+1)&0xfff;
            }
            else
            {
                if(source.Length-input<2)throw new InvalidDataException("Truncated native match.");
                int first=source[input++],second=source[input++],read=first|((second&0xf0)<<4),count=(second&15)+3;
                if(count>length-at)throw new InvalidDataException("Native match exceeds output extent.");
                for(int n=0;n<count;n++)
                {
                    int index=(read+n)&0xfff;if(!known[index])throw new InvalidDataException("Native match needs unproved initial dictionary bytes.");
                    byte value=ring[index];output[at++]=value;ring[cursor]=value;known[cursor]=true;cursor=(cursor+1)&0xfff;
                }
            }
        }
        if(input!=source.Length||at!=length)throw new InvalidDataException("Native decompression did not consume exact extents.");
        return output;
    }
    private static (uint Msb,uint Lsb) PlainCrc(ReadOnlySpan<byte> bytes)
    {
        uint a=uint.MaxValue,b=uint.MaxValue;
        foreach(byte v in bytes){a^=(uint)v<<24;b^=v;for(int n=0;n<8;n++){a=(a&0x80000000)!=0?(a<<1)^0x04c11db7:a<<1;b=(b&1)!=0?(b>>1)^0xedb88320:b>>1;}}
        return(~a,~b);
    }
    private static uint U(byte[] b,int at)=>BinaryPrimitives.ReadUInt32LittleEndian(b.AsSpan(at,4));
    private static byte[] PlainPayload(byte[] file)
    {
        const int header=0x138;int size=checked((int)U(file,0x124)*4);uint xor=U(file,0x130),state=U(file,0x134);var transport=new byte[size/2];
        for(int s=0,t=0;s<size;s+=8,t+=4)
        {
            uint divisor=state&0xffff,high=U(file,header+s),low=U(file,header+s+4);if(divisor==0||high%divisor!=0||low%divisor!=0)throw new InvalidDataException("Native pair division is invalid.");
            BinaryPrimitives.WriteUInt32LittleEndian(transport.AsSpan(t,4),unchecked((high/divisor)*0x10000+low/divisor)^xor);xor=unchecked(xor+0x0b0b0b0b);state=unchecked(state+0xb02);
        }
        var block=transport.AsSpan(12,(int)U(transport,8)).ToArray();return (U(transport,8)==U(transport,0)?block:PlainExpand(block,(int)U(transport,4))).AsSpan(8).ToArray();
    }
    private static string Outcome(Func<byte[]> work){try{return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(work()));}catch(Exception e)when(e is InvalidDataException){return e.Message;}}
    private static void Container(string saves)
    {
        var random=new Random(974);var seen=new HashSet<string>();
        for(int n=0;n<6000;n++)
        {
            // Mostly matches into the start of the ring, few literals; the length sometimes fits and sometimes does not.
            var stream=new byte[random.Next(1,90)];random.NextBytes(stream);if(n%3!=0)for(int k=0;k<stream.Length;k+=17)stream[k]=(byte)(random.Next(256)|random.Next(256));
            if(n%2==0)for(int k=2;k<stream.Length;k+=2)stream[k]&=0x1f;
            int most=0;for(int k=0;k<stream.Length;k++)most+=9;int length=random.Next(1,most+2);
            for(int tries=0;tries<2;tries++)
            {
                string old=Outcome(()=>PlainExpand(stream,length));seen.Add(old.Length==64?"bytes":old);string now=Outcome(()=>Sys4NativeSaveContainer710.Expand(stream,length));
                Expect(old==now,"stream "+n+" length "+length+": "+old+" / "+now);
                if(n%60!=0)break;for(length=1;length<most&&Outcome(()=>PlainExpand(stream,length)).Length!=64;length++){} // a length that fits, if there is one
            }
        }
        Expect(seen.Count==6,"every outcome occurred: "+string.Join(" | ",seen));
        for(int length=0;length<70;length++){var b=new byte[length];random.NextBytes(b);Sys4NativeSaveContainer710.Checksums963(b,out uint msb,out uint lsb);Expect(PlainCrc(b)==(msb,lsb),"checksums of "+length);}
        int files=0;foreach(string path in Directory.GetFiles(saves,"SAVE*.DAT").OrderBy(p=>p,StringComparer.Ordinal).Where((_,n)=>n%9==0))
        {
            var file=File.ReadAllBytes(path);files++;Expect(Sys4NativeSaveContainer710.Read(file,Budget).Payload.Span.SequenceEqual(PlainPayload(file)),"payload of "+Path.GetFileName(path));
        }
        var sample=File.ReadAllBytes(Path.Combine(saves,"SAVE05.DAT"));var messages=new HashSet<string>();
        for(int n=0;n<60;n++){var bad=(byte[])sample.Clone();bad[n%3==0?random.Next(0x124,0x138):random.Next(0x138,bad.Length)]^=(byte)(1<<random.Next(8));try{Sys4NativeSaveContainer710.Read(bad,Budget);messages.Add("read");}catch(InvalidDataException e){messages.Add(e.Message);}}
        Expect(!messages.Contains("read"),"a damaged save was read");Expect(messages.Count>1,"refusals: "+string.Join(" | ",messages));
        Console.WriteLine("CONTAINER974 files="+files+" refusals="+messages.Count);
    }
    private static void Inspections(string root,string folder,string saves,LegacyGameVfs vfs)
    {
        Directory.CreateDirectory(folder);var ini=File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI"));
        foreach(int slot in new[]{1,5,32})foreach(string end in new[]{".DAT",".STH"})File.Copy(Path.Combine(saves,"SAVE"+slot.ToString("00")+end),Path.Combine(folder,"SAVE"+slot.ToString("00")+end));
        var bad=File.ReadAllBytes(Path.Combine(folder,"SAVE05.DAT"));bad[^400000]^=1;File.WriteAllBytes(Path.Combine(folder,"SAVE07.DAT"),bad);
        byte[]? Read(int slot){string p=Path.Combine(folder,"SAVE"+slot.ToString("00")+".DAT");return File.Exists(p)?File.ReadAllBytes(p):null;}
        var ahead=new Sys4SaveListAhead974(folder,vfs,ini,Read,true);
        void Settle(int slot){ahead.Want(slot);var clock=System.Diagnostics.Stopwatch.StartNew();var flags=BindingFlags.Instance|BindingFlags.NonPublic;var done=(Dictionary<int,Sys4CanonicalLoadAdmission946>)typeof(Sys4SaveListAhead974).GetField("inspected",flags)!.GetValue(ahead)!;var refused=(HashSet<int>)typeof(Sys4SaveListAhead974).GetField("refused",flags)!.GetValue(ahead)!;
            while(clock.ElapsedMilliseconds<20000&&!done.ContainsKey(slot)&&!refused.Contains(slot))Thread.Sleep(2);}
        string Facts(Sys4CanonicalLoadAdmission946 a)=>a.Slot+" "+a.Mode+" "+a.Day+" "+a.DatSha+" "+a.IniSha;
        // The documents that a load keeps: a look at other rows must not push them out.
        var keptFile=File.ReadAllBytes(Path.Combine(saves,"SAVE.DAT"));Sys4NativeSaveContainer710.ReadKept966(keptFile,Budget);
        foreach(int slot in new[]{1,5,32})
        {
            Settle(slot);var file=Read(slot)!;var plain=Facts(Sys4CanonicalLoadAdmission946.Inspect(vfs,slot,file,ini,null,Sys4NativeSaveContainer710.Read(file,Budget)));
            int hits=Sys4NativeSaveContainer710.KeptHits966;Sys4NativeSaveContainer710.ReadKept966(keptFile,Budget);Expect(Sys4NativeSaveContainer710.KeptHits966==hits+1,"the kept shared document after slot "+slot);
            var taken=ahead.Take(slot,file);Expect(taken!=null&&Facts(taken)==plain,"facts of slot "+slot);
            hits=Sys4NativeSaveContainer710.KeptHits966;Sys4NativeSaveContainer710.ReadKept966(file,Budget);Expect(Sys4NativeSaveContainer710.KeptHits966==hits+1,"the pressed document is kept for the load "+slot);
        }
        Expect(ahead.Used==3&&ahead.Inspected==3,"used "+ahead.Used+" inspected "+ahead.Inspected);
        Expect(ahead.Take(9,Read(1)!)==null,"a row that nobody inspected");
        // Another file under the same number, as after a save: with the notice of the writer and without it.
        File.Copy(Path.Combine(folder,"SAVE01.DAT"),Path.Combine(folder,"SAVE05.DAT"),true);Expect(ahead.Take(5,Read(5)!)==null,"a replaced file was taken");
        Settle(5);var after=ahead.Take(5,Read(5)!);Expect(after!=null&&after.DatSha==Facts(ahead.Take(1,Read(1)!)!).Split(' ')[3],"the new file of the slot");
        Settle(32);ahead.Drop(32);Expect(ahead.Take(32,Read(32)!)==null,"a dropped slot was taken");
        for(int n=0;n<12;n++){ahead.Drop(32);ahead.Want(32);if(n%3==1)Thread.Sleep(n);if(n%3==2)ahead.Drop(32);if(ahead.Take(32,Read(32)!) is {} raced)Expect(raced.DatSha==Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Read(32)!)).ToLowerInvariant(),"race "+n);checks++;}
        Settle(7);Expect(ahead.Take(7,Read(7)!)==null,"a damaged save was admitted");string? why=null;try{Sys4CanonicalLoadAdmission946.Inspect(vfs,7,Read(7)!,ini,ahead.Sources());}catch(InvalidDataException e){why=e.Message;}
        Expect(why!=null,"the press reports the refusal itself");Settle(8);Expect(ahead.Take(8,Read(1)!)==null,"a missing file");
        // The garbage of one pressed row: 973 also made four machines for the scene names (41 MB in the player.s runtime, 10 here).
        var once=Read(1)!;ahead.Sources();long before=GC.GetAllocatedBytesForCurrentThread();Sys4CanonicalLoadAdmission946.Inspect(vfs,1,once,ini,ahead.Sources(),Sys4NativeSaveContainer710.Read(once,Budget));long own=GC.GetAllocatedBytesForCurrentThread()-before;
        before=GC.GetAllocatedBytesForCurrentThread();Sys4CanonicalLoadAdmission946.Inspect(vfs,1,once,ini,null,Sys4NativeSaveContainer710.Read(once,Budget));long old=GC.GetAllocatedBytesForCurrentThread()-before;Expect(own<12*1024*1024&&old-own>8*1024*1024,"garbage "+own/1024+" KB, before "+old/1024+" KB");
        // The list beside helpers that open all files again and again.
        var listing=new Sys4NativeSaveMetadataListing734(folder,Sys4NativeGameAdmission711.FromIndex(vfs.Resolve("SYS4INI.BIN").ReadAllBytes()));bool stop=false;
        var helpers=Enumerable.Range(0,3).Select(_=>new Thread(()=>{while(!Volatile.Read(ref stop))ahead.OpenAll(()=>Volatile.Read(ref stop));})).ToArray();foreach(var t in helpers)t.Start();
        int empty=0,rounds=0;for(;rounds<400;rounds++){foreach(int slot in new[]{1,5,32})if(listing.ReadSlotStatus(slot)!=0)empty++;if(listing.ReadSlotStatus(9)!=1)empty++;}
        Volatile.Write(ref stop,true);foreach(var t in helpers)t.Join();Expect(empty==0,"rows that looked wrong beside the helpers: "+empty);
        // Pictures: made ahead for the page, the same pixels, by the hash of the file only.
        ahead.PreparePage(0,()=>false);var sth=File.ReadAllBytes(Path.Combine(folder,"SAVE01.STH"));int hitsBefore=ahead.PictureHits;
        Expect(ahead.Picture(Sys4NativeSaveThumbnail735.Sha(sth),sth).AsSpan().SequenceEqual(Sys4NativeSaveThumbnail955.Decode(sth))&&ahead.PictureHits==hitsBefore+1,"the picture made ahead");
        sth[1000]^=0x55;Expect(ahead.Picture(Sys4NativeSaveThumbnail735.Sha(sth),sth).AsSpan().SequenceEqual(Sys4NativeSaveThumbnail955.Decode(sth))&&ahead.PictureHits==hitsBefore+1,"the picture of a changed file");
        for(int n=0;n<50;n++){sth[2000]=(byte)n;ahead.Picture(Sys4NativeSaveThumbnail735.Sha(sth),sth);}
        int held=((Dictionary<string,byte[]>)typeof(Sys4SaveListAhead974).GetField("rgba",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(ahead)!).Count;Expect(held==20,"pictures held: "+held);
        var filtered=new Sys4SaveListAhead974(folder,vfs,ini,Read,false);filtered.PreparePage(0,()=>false);held=((Dictionary<string,byte[]>)typeof(Sys4SaveListAhead974).GetField("rgba",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(filtered)!).Count;Expect(held==0,"the scene filter lets no picture be decoded ahead: "+held);
        Console.WriteLine("LIST974 garbageKB="+own/1024+"/"+old/1024+" rounds="+rounds+" waitedMs="+ahead.WaitedMilliseconds.ToString("F1"));
    }
    private static void Names()
    {
        const BindingFlags all=BindingFlags.Static|BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly;var assembly=typeof(Sys4MenuCodeWarm974).Assembly;int named=0;
        HashSet<string> Read(Type list){var r=new HashSet<string>();foreach(string table in new[]{"Runtime","Scripting"})foreach(string row in ((string)list.GetField(table,all)!.GetRawConstantValue()!).Split(';',StringSplitOptions.RemoveEmptyEntries))foreach(string m in row[(row.IndexOf(':')+1)..].Split(','))Expect(r.Add("Kamidori."+table+"."+row[..row.IndexOf(':')]+":"+m),"named twice "+row+" "+m);return r;}
        var others=Read(typeof(Sys4LoadCodeWarm966));others.UnionWith(Read(typeof(Sys4PlayCodeWarm971)));
        foreach(string name in Read(typeof(Sys4MenuCodeWarm974)))
        {
            named++;Expect(!others.Contains(name),"already in another list: "+name);int at=name.LastIndexOf(':');var type=assembly.GetType(name[..at],false);string method=name[(at+1)..];Expect(type!=null,"type "+name);if(type==null)continue;
            var made=type.GetMethods(all).Cast<MethodBase>().Concat(type.GetConstructors(all)).Select(m=>m.Name).Concat(type.GetNestedTypes(BindingFlags.NonPublic).Where(t=>t.Name.StartsWith('<')).SelectMany(t=>t.GetMethods(all).Select(m=>m.Name).Append(t.Name))).ToHashSet();
            Expect(made.Contains(method)||made.Any(m=>m.StartsWith("<"+method+">",StringComparison.Ordinal)),"method "+name);
        }
        Sys4MenuCodeWarm974.Run();int first=Sys4MenuCodeWarm974.Methods;Expect(named>90&&first>=named&&Sys4MenuCodeWarm974.Missing==0,"compiled "+first+" for "+named+", missing types "+Sys4MenuCodeWarm974.Missing);
        Console.WriteLine("MENUCODE974 names="+named+" compiled="+first);
    }
    internal static void Run(string root,string output)
    {
        string saves=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE");var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        Names();Container(saves);Inspections(root,Path.Combine(output,"list974"),saves,vfs);
        Console.WriteLine("SAVELIST974 checks="+checks+" failures="+failures);if(failures!=0)throw new InvalidOperationException(failures+" failures");
    }
}
