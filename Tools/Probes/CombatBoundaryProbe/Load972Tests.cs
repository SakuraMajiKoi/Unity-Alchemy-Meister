#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 972: what a load keeps, reads ahead or begins earlier gives the same answers as the original call sequence, and other bytes are never answered
// from what is kept. Each expected value comes from the original form: the uncached expansion, the plain instruction scan, a direct read.
internal static class Load972Tests
{
    private static int checks;private static readonly List<string> failures=new();
    private static void Check(bool ok,string why){checks++;if(!ok){failures.Add(why);Console.WriteLine("FAIL "+why);}}
    private const int Words=16*1024*1024;
    private static bool Until(Func<bool> done){var w=Stopwatch.StartNew();while(!done()){if(w.ElapsedMilliseconds>8000)return false;Thread.Sleep(2);}return true;}
    internal static void Run(string root,string output,string part)
    {
        LegacyGameVfs Vfs(string mods)=>LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,mods),Path.Combine(output,"remaster"));
        var vfs=Vfs("nomods");var closure=(Dictionary<int,Sys4ResolvedScript>)typeof(Sys4CanonicalLoadAhead965).GetMethod("Closure",BindingFlags.NonPublic|BindingFlags.Static)!.Invoke(null,new object[]{vfs,Words})!;
        Console.WriteLine("closure scripts="+closure.Count);Check(closure.Count>200,"the closure of a load");
        if(part!="sources"){Index(vfs);Plans(vfs,closure);}
        if(part!="repeated"){Sources(vfs,Vfs,closure,output);}
        if(part is ""or"early"){Music();Fonts();}
        Console.WriteLine($"LOAD972 part={(part==""?"all":part)} checks={checks} failures={failures.Count}");
        if(failures.Count!=0)throw new InvalidDataException($"load972: {failures.Count} of {checks} checks failed");Console.WriteLine("PASS load972");
    }
    private static void Index(IReadOnlyVfs vfs)
    {
        byte[] ini=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();
        static string Rows(Sys4Index i)=>string.Join("|",i.Archives)+"#"+string.Join("|",i.Entries.Select(e=>e.Name+","+e.ArchiveIndex+","+e.Offset+","+e.Length));
        string Values(byte[] b)=>Rows(Sys4IndexReader.Read(b))+"#"+Convert.ToHexString(Sys4IndexReader.ReadStartupBlob(b)).GetHashCode()+"#"+Sys4IndexReader.ReadStartupInteger(b,"SCREEN_WIDTH")+"#"+Sys4IndexReader.ReadNativeMusic(b).GetType().Name;
        Sys4IndexReader.DiagnosticOriginal972=true;string expected=Values(ini);long before=Sys4IndexReader.Expansions972;Values(ini);long original=Sys4IndexReader.Expansions972-before;Sys4IndexReader.DiagnosticOriginal972=false;
        Check(original==4,"the original form expands at every question: "+original);
        Sys4IndexReader.Forget972();before=Sys4IndexReader.Expansions972;
        for(int n=0;n<3;n++)Check(Values((byte[])ini.Clone())==expected,"kept catalogue, round "+n);
        Check(Sys4IndexReader.Expansions972-before==1,"the same bytes are expanded once: "+(Sys4IndexReader.Expansions972-before));
        // One other byte, everywhere a change can matter: header, sizes, first and last compressed byte. Never the kept answer.
        int changed=0,refused=0;
        foreach(int at in new[]{4,16,300,ini.Length/2,ini.Length-1})
        {
            var other=(byte[])ini.Clone();other[at]^=1;string Ask(){try{return Rows(Sys4IndexReader.Read(other));}catch(Exception e){return "refused "+e.GetType().Name+" "+e.Message;}}
            Sys4IndexReader.DiagnosticOriginal972=true;string want=Ask();Sys4IndexReader.DiagnosticOriginal972=false;before=Sys4IndexReader.Expansions972;
            string first=Ask(),second=Ask();Check(first==want&&second==want,"changed byte "+at+" is answered from its own bytes");
            if(want.StartsWith("refused",StringComparison.Ordinal))refused++;else{changed++;Check(Sys4IndexReader.Expansions972-before==1,"changed byte "+at+" is expanded anew");}
        }
        Console.WriteLine("index other files="+changed+" refused="+refused);
        // The caller's array is not the key: it may change afterwards.
        var mine=(byte[])ini.Clone();Sys4IndexReader.Forget972();Sys4IndexReader.Read(mine);Array.Clear(mine,0,mine.Length);bool threw=false;
        try{Sys4IndexReader.Read(mine);}catch(InvalidDataException){threw=true;}Check(threw,"an array that was cleared after its use is refused");
        before=Sys4IndexReader.Expansions972;Check(Values(ini)==expected&&Sys4IndexReader.Expansions972==before,"and the kept catalogue is unharmed");
    }
    private static void Plans(IReadOnlyVfs vfs,Dictionary<int,Sys4ResolvedScript> closure)
    {
        int lists=0,extents=0,shared=0;
        foreach(var (id,s) in closure)
        {
            var facts=Sys4ScriptSources953.Plan968(s.Script);
            if(!facts.LiteralWrites.SequenceEqual(s.Script.Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0)))lists++;
            if(!facts.FontCommands.SequenceEqual(s.Script.Instructions.Where(i=>i.Opcode is 0x75 or 0x2bd or 0x2db or 0x1a5)))lists++;
            if(id==0)continue;
            byte[] bytes=vfs.ResolveNumeric(id).ReadAllBytes();var source=Sys4ScriptSources953.Auxiliary(id,s.LogicalId,bytes,Words);
            var plain=Sys4NativeLocalBanks714.Create(bytes,source.Boundaries,Words);var a=source.CreateLocals();var b=source.CreateLocals();
            if(a.NativeBankAndShadowWords!=plain.NativeBankAndShadowWords||Enumerable.Range(0,6).Any(n=>a.Count(n)!=plain.Count(n))||!a.Floats.SequenceEqual(plain.Floats)||!a.Strings.SequenceEqual(plain.Strings))extents++;
            if(a.Floats.Count!=0){a.Floats[0]=7f;if(b.Floats[0]!=0f)shared++;}
        }
        Check(lists==0,"kept instruction lists that differ from the scan: "+lists);Check(extents==0,"local banks that differ from a fresh measurement: "+extents);Check(shared==0,"two frames share a local bank: "+shared);
        // The cells of authored call tables, against the plain comparison with every base.
        var random=new Random(972);int wrong=0;
        for(int round=0;round<200;round++)
        {
            var bases=Enumerable.Range(0,random.Next(0,40)).Select(_=>random.Next(6) switch{0=>uint.MaxValue-(uint)random.Next(0,9000),1=>(uint)random.Next(0,9000),_=>0x3D0000u+(uint)random.Next(0,60000)}).ToHashSet();
            var fast=new Sys4CanonicalScriptClosure.CallTables972(bases);bool Plain(uint cell){foreach(var b in bases)if(cell>=b&&cell<unchecked(b+4096))return true;return false;}
            var cells=bases.SelectMany(b=>new[]{unchecked(b-1),b,unchecked(b+4095),unchecked(b+4096)}).Concat(Enumerable.Range(0,300).Select(_=>0x3CF000u+(uint)random.Next(0,70000))).Append(0u).Append(uint.MaxValue);
            foreach(uint c in cells)if(fast.Holds(c)!=Plain(c))wrong++;
        }
        Check(wrong==0,"cells of call tables: "+wrong);
        // The transition music, as it was planned from every instruction.
        var ids=Sys4CanonicalTownTransition673.PlanTransitionMusic851(closure);Check(ids.Length>1&&ids.SequenceEqual(ids.OrderBy(x=>x)),"transition music: "+ids.Length);
    }
    private static void Sources(IReadOnlyVfs vfs,Func<string,LegacyGameVfs> open,Dictionary<int,Sys4ResolvedScript> closure,string output)
    {
        string Name(IReadOnlyVfs v,int id)=>((IReadOnlyVfsResourceCatalog)v).GetNumericLogicalId(id);
        string Of(Sys4NativeLoadPreparation733.SourceIdentity i)=>i.Id+"/"+i.LogicalId+"/"+i.Sha256;
        string Direct(IReadOnlyVfs v,int id)=>Of(new Sys4NativeLoadPreparation733.SourceIdentity(unchecked((uint)id),Name(v,id),v.ResolveNumeric(id).ReadAllBytes()));
        Sys4LoadSources972.Remember(closure.Keys);var ids=closure.Keys.Where(id=>id!=0).ToArray();
        // Every listed file: the same identity and the same interned script as a direct read.
        // The owner only counts here, so on a busy machine it could claim every file before a helper runs: wait for the first one.
        int other=0,none=0;using var began=new ManualResetEventSlim();Sys4LoadSources972.DiagnosticBefore972=_=>began.Set();
        try{using(var ahead=Sys4LoadSources972.Begin(vfs,id=>id==0,Words))
        {
            Check(ahead!=null,"reading begins");Check(began.Wait(10000),"no helper began to read within 10 s");foreach(int id in ids){var got=ahead!.Take(id);if(got==null){none++;continue;}
                if(Of(got.Identity)!=Direct(vfs,id)||got.Name!=Name(vfs,id)||got.Length!=vfs.ResolveNumeric(id).Length||!ReferenceEquals(got.Prepared.Resolved.Script,closure[id].Script))other++;}
            Check(other==0,"files that differ from a direct read: "+other);Console.WriteLine("sources taken="+Sys4LoadSources972.LastTaken+" read by the owner="+none);
            Check(Sys4LoadSources972.LastTaken+none==ids.Length&&Sys4LoadSources972.LastTaken>0,"every file is taken once or left to the owner");
            Check(ahead!.Take(0)==null&&ahead.Take(int.MaxValue)==null,"a source the load holds, or one that is not listed, is the owner's");
        }}finally{Sys4LoadSources972.DiagnosticBefore972=null;}
        // The list names what to read, never what it holds: a mod that replaces a script since then is read, and so is its removal.
        int target=ids.First(id=>Name(vfs,id)=="TOWN.BIN"),donor=ids.First(id=>Name(vfs,id)=="SHOP.BIN");
        Directory.CreateDirectory(Path.Combine(output,"mod/x"));string file=Path.Combine(output,"mod/x/TOWN.BIN");
        foreach(string where in new[]{"mod/x/TOWN.BIN","mod/TOWN.BIN"})File.WriteAllBytes(Path.Combine(output,where),vfs.ResolveNumeric(donor).ReadAllBytes());
        var modded=open("mod");Check(Direct(modded,target)!=Direct(vfs,target),"the mod replaces the script (test setup)");
        Sys4LoadSources972.Source? One(IReadOnlyVfs v,int id){using var a=Sys4LoadSources972.Begin(v,x=>x!=id,Words);Check(Until(()=>((System.Collections.IDictionary)a!.GetType().GetField("slots",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(a)!).Values.Cast<object>().All(s=>((ManualResetEventSlim)s.GetType().GetField("Done",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(s)!).IsSet)),"helper is done");return a!.Take(id);}
        Check(One(modded,target) is {} m&&Of(m.Identity)==Direct(modded,target),"a mod's file is read, not the remembered one");
        Check(One(vfs,target) is {} o&&Of(o.Identity)==Direct(vfs,target),"without the mod the original is read again");
        // A helper that cannot read leaves the file, and its error, to the owner.
        Sys4LoadSources972.DiagnosticBefore972=id=>{if(id==target)throw new IOException("test");};
        Check(One(vfs,target)==null&&Sys4LoadSources972.LastMissed==1,"a failed helper read is the owner's");Sys4LoadSources972.DiagnosticBefore972=null;
        // The end of a load ends the reading: what is not begun is not read.
        int begun=0;using var gate=new ManualResetEventSlim();Sys4LoadSources972.DiagnosticBefore972=_=>{Interlocked.Increment(ref begun);gate.Wait(8000);};
        var stopped=Sys4LoadSources972.Begin(vfs,id=>id==0,Words)!;Check(Until(()=>Volatile.Read(ref begun)==3),"three helpers read");stopped.Dispose();gate.Set();Thread.Sleep(100);
        Check(Volatile.Read(ref begun)==3,"after the end no further file is begun: "+begun);Sys4LoadSources972.DiagnosticBefore972=null;
        Sys4LoadSources972.DiagnosticOff972=true;Check(Sys4LoadSources972.Begin(vfs,_=>false,Words)==null,"switched off");Sys4LoadSources972.DiagnosticOff972=false;
        Sys4LoadSources972.Forget();Check(Sys4LoadSources972.Begin(vfs,_=>false,Words)==null,"no list, no helper");
    }
    private static void Music()
    {
        // Started twice, as a load does now: what the restored music start took in between is replaced, the rest is the first copy.
        var made=new List<(int Id,Task Copy)>();var taken=new HashSet<Task>();
        var loops=new Sys4CanonicalLoopMusicPreparation((int id,int mode,out Task? c)=>{c=null;if(id==9)return false;c=new Task(()=>{});c.RunSynchronously();made.Add((id,c));return true;},t=>!taken.Contains(t),1000);
        var first=loops.Start(new[]{3,5,9,7});Check(made.Count==3&&first.Count==3,"three eligible copies");taken.Add(made[1].Copy);
        var second=loops.Start(new[]{3,5,9,7});loops.JoinAll(second);
        Check(made.Count==4&&made[3].Id==5&&second.SequenceEqual(new[]{first[0],made[3].Copy,first[2]}),"only the copy that was taken is made again, in the same order");
    }
    private static void Fonts()
    {
        static byte[] Raw(int height){var raw=new byte[60];BitConverter.TryWriteBytes(raw.AsSpan(0),height);raw[23]=128;System.Text.Encoding.ASCII.GetBytes("MS Gothic").CopyTo(raw,28);return raw;}
        var fonts=Enumerable.Range(10,30).Select(h=>Raw(-h)).ToArray();
        string[] Ask(){var f=Sys4GdiFontFacts953.Current!;return fonts.Select(r=>{var font=f.Get(r);var o=f.Query(font,0x93fa,6,true);return Convert.ToHexString(font.Metrics)+Convert.ToHexString(o.Bitmap)+o.ExtentX+","+o.ExtentY;}).ToArray();}
        Sys4GdiFontFacts953.Forget();Sys4GdiFontFacts953.CheckAhead972();Sys4GdiFontFacts953.EarlyUsed972=0;
        string[] expected;using(Sys4GdiFontFacts953.Begin(true))expected=Ask();Check(Sys4GdiFontFacts953.EarlyUsed972==0,"without a store nothing is checked ahead");
        (string[] Got,long Checked,long Outlines) Load(bool all){using(Sys4GdiFontFacts953.Begin(all)){var f=Sys4GdiFontFacts953.Current!;long outlines=f.OutlineQueries,before=f.FontChecks;var got=Ask();return (got,f.FontChecks-before,f.OutlineQueries-outlines);}}
        Sys4GdiFontFacts953.CheckAhead972();Sys4GdiFontFacts953.CheckAhead972();var early=Load(true);
        Check(Sys4GdiFontFacts953.EarlyUsed972==1&&early.Got.SequenceEqual(expected),"the load takes the check that began with its command, with the same answers");
        Check(early.Checked==fonts.Length&&early.Outlines==0,"each font was checked once and no glyph asked again: "+early.Checked+"/"+early.Outlines);
        var plain=Load(true);Check(Sys4GdiFontFacts953.EarlyUsed972==1&&plain.Checked==fonts.Length&&plain.Got.SequenceEqual(expected),"the next load without one checks all fonts itself");
        // Another thread does not take it while it is fresh.
        Sys4GdiFontFacts953.CheckAhead972();bool foreign=false;var t=new Thread(()=>{using(Sys4GdiFontFacts953.Begin())foreign=Sys4GdiFontFacts953.Current!.FontCount!=0;});t.Start();t.Join();
        Check(!foreign,"another thread gets a store of its own, and what it leaves does not displace the load's");
        // Left behind by a refused save: every font is checked again.
        Thread.Sleep(2100);var late=Load(true);Check(Sys4GdiFontFacts953.EarlyUsed972==1&&late.Got.SequenceEqual(expected)&&late.Checked>=fonts.Length&&late.Outlines==0,"an old check is not trusted: "+late.Checked+"/"+late.Outlines);
        // A small scope after a refused save uses the store like an earlier one.
        Sys4GdiFontFacts953.CheckAhead972();var small=Load(false);Check(small.Got.SequenceEqual(expected)&&small.Checked>=fonts.Length&&small.Outlines==0&&Sys4GdiFontFacts953.EarlyUsed972==1,"another kind of scope checks its fonts itself: checked="+small.Checked+" outlines="+small.Outlines+" same="+small.Got.SequenceEqual(expected)+" early="+Sys4GdiFontFacts953.EarlyUsed972);
        // A face that disappeared or changed between two loads is found by the early check as by the ordinary one: a changed sample discards the answers.
        var idle=(Sys4GdiFontFacts953)typeof(Sys4GdiFontFacts953).GetField("idle",BindingFlags.NonPublic|BindingFlags.Static)!.GetValue(null)!;
        using(Sys4GdiFontFacts953.Begin(true))idle.Get(fonts[4]).Head[0]^=1;
        Sys4GdiFontFacts953.CheckAhead972();var after=Load(true);Check(Sys4GdiFontFacts953.EarlyUsed972==2&&after.Got.SequenceEqual(expected)&&after.Outlines==1,"a changed font loses its kept answers: "+after.Outlines);
        Sys4GdiFontFacts953.Forget();
    }
}
