#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 963: what one process keeps between loads never answers for something else.
// Synthetic files and numbers; no protected image is resolved or decoded.
internal static class LoadCaches963Tests
{
    private static int checks;private static readonly List<string> failures=new();
    private static void Check(bool ok,string why){checks++;if(!ok)failures.Add(why);}
    private static byte[] Bitmap(int width,int height,int seed)
    {
        int stride=(width*3+3)&~3;var b=new byte[54+stride*height];b[0]=(byte)'B';b[1]=(byte)'M';BitConverter.GetBytes(b.Length).CopyTo(b,2);b[10]=54;b[14]=40;
        BitConverter.GetBytes(width).CopyTo(b,18);BitConverter.GetBytes(height).CopyTo(b,22);b[26]=1;b[28]=24;var r=new Random(seed);for(int n=54;n<b.Length;n++)b[n]=(byte)r.Next(256);return b;
    }
    private static string Show(VfsEntry e)=>e.LogicalId+"|"+e.SourceKind+"|"+e.SourcePath+"|"+e.Offset+"|"+e.Length+"|"+e.SourceFileStamp;
    internal static void Files(string root,string output)
    {
        string mods=Path.Combine(output,"mods963"),remaster=Path.Combine(output,"remaster963"),game=Path.Combine(root,"Ported Game/Original Game");Directory.CreateDirectory(mods);Directory.CreateDirectory(Path.Combine(mods,"SUB"));
        var vfs=LegacyGameVfs.WithBuiltInAppends(game,mods,remaster);int count=vfs.ArchiveEntryCount;
        // Overrides under the exact name, another case, in a folder, and names that a listing must not answer.
        var picked=new[]{3,700,2900,7001}.Select(vfs.GetNumericLogicalId).ToArray();
        File.WriteAllBytes(Path.Combine(mods,picked[0]),new byte[]{1});File.WriteAllBytes(Path.Combine(mods,picked[1].ToLowerInvariant()),new byte[]{1,2});File.WriteAllBytes(Path.Combine(mods,"SUB",picked[2]),new byte[]{1,2,3});
        File.WriteAllBytes(Path.Combine(mods,"A B.BIN"),new byte[]{4});File.WriteAllBytes(Path.Combine(mods,"LONGNAME963.LONGER"),new byte[]{5});Directory.CreateDirectory(Path.Combine(mods,"FOLDER963.BIN"));
        var names=picked.Concat(picked.Select(p=>p.ToLowerInvariant())).Concat(new[]{"SUB/"+picked[2],"sub/"+picked[2],"A B.BIN","A B.BI","LONGNAME963.LONGER","LONGNA~1.LON","FOLDER963.BIN","NONE963.BIN","NONE963/X.BIN","\u795e963.BIN","SYSTEM4.BIN","SYS4INI.BIN"}).ToArray();
        string One(Func<VfsEntry> ask){try{return Show(ask());}catch(Exception e){return e.GetType().Name;}}
        string Name(string n)=>One(()=>vfs.TryResolve(n,out var e)?e:throw new KeyNotFoundException());
        var plain=Enumerable.Range(0,count).Select(id=>One(()=>vfs.ResolveNumeric(id))).ToArray();var plainNames=names.Select(Name).ToArray();
        using(vfs.KeepFileStamps953()!)
        {
            int bad=0;for(int id=0;id<count;id++)if(One(()=>vfs.ResolveNumeric(id))!=plain[id])bad++;Check(bad==0,"ids that resolve differently inside a stamp scope: "+bad);
            for(int n=0;n<names.Length;n++)Check(Name(names[n])==plainNames[n],"name "+n+" resolves differently: "+plainNames[n]+" / "+Name(names[n]));
        }
        Check(plain.Count(p=>p.StartsWith(picked[0]+"|Mod"))==1&&plainNames[1].Contains("|Mod|"),"the overrides are really used");
        File.WriteAllBytes(Path.Combine(mods,picked[3]),new byte[]{9});Check(Name(picked[3]).Contains("|Mod|"),"a new override is seen after the scope");
        using(vfs.KeepFileStamps953()!)Check(Name(picked[3]).Contains("|Mod|"),"and in the next scope");
        // Bytes and pixels follow the file, not the name.
        Sys4NativeImageRgba.ForgetKept963();VfsEntry.ForgetShared963();string file=Path.Combine(mods,"IMAGE963.BMP");
        string Pixels(Sys4NativeImageRgba i)=>i.Width+"x"+i.Height+":"+i.SourceSha256+":"+Convert.ToBase64String(i.Pixels);
        for(int n=0;n<4;n++)
        {
            // 0 and 1: another time only, 2: another size, 3: the first content again.
            var data=Bitmap(n==2?9:8,5,n==3?0:n);File.WriteAllBytes(file,data);File.SetLastWriteTimeUtc(file,new DateTime(2026,1,1,0,0,n,DateTimeKind.Utc));
            for(int again=0;again<2;again++)
            {
                Check(Pixels(Sys4NativeImageRgba.DecodeKept963(vfs.Resolve("IMAGE963.BMP"),32))==Pixels(Sys4NativeImageRgba.Decode(data,32)),"pixels of version "+n);
                Check(vfs.Resolve("IMAGE963.BMP").ReadSharedBytes963().SequenceEqual(data),"bytes of version "+n);
            }
        }
        var one=vfs.Resolve("IMAGE963.BMP");Check(ReferenceEquals(Sys4NativeImageRgba.DecodeKept963(one,32),Sys4NativeImageRgba.DecodeKept963(vfs.Resolve("IMAGE963.BMP"),32)),"an unchanged file is decoded once");
        Sys4NativeImageRgba.ForgetKept963();VfsEntry.ForgetShared963();
    }
    private static Sys4GdiFontFacts953 Idle()
    {
        // The store waits for its helpers when the next scope begins; an empty scope does that.
        using(Sys4GdiFontFacts953.Begin(true)){}
        return (Sys4GdiFontFacts953)typeof(Sys4GdiFontFacts953).GetField("idle",BindingFlags.Static|BindingFlags.NonPublic)!.GetValue(null)!;
    }
    internal static void Graphs(string root,string output)
    {
        string Load(int slot,string name,Action<Sys4PreparedNativeFontGraph>? grow=null)
        {
            string digest="";LoadCost953Tests.Load(root,Path.Combine(output,name),slot,0,null,s=>{var g=s.Fonts!.Session.Graph;digest=FontGraphKeys961Tests.Digest(g)+":"+s.Fonts.ClosureNodes+":"+s.Fonts.ClosureMerges+":"+string.Join(",",s.Fonts.SizedNodes)+":"+string.Join(",",s.Fonts.RestoreTextNodes820);grow?.Invoke(g);});return digest;
        }
        Sys4PreparedNativeFontGraph.ForgetKept963();Sys4GdiFontFacts953.Forget();
        Sys4PreparedNativeFontGraph.DiagnosticOriginal963=true;string original=Load(32,"g0");Sys4PreparedNativeFontGraph.DiagnosticOriginal963=false;
        long hits=Sys4PreparedNativeFontGraph.KeptHits963;Check(hits==0&&Sys4PreparedNativeFontGraph.KeptBuilds963==0,"diagnostic loads keep nothing");
        Check(Load(32,"g1")==original,"graph built while stages are kept");Check(Sys4PreparedNativeFontGraph.KeptBuilds963==2,"two stages were kept");
        // A session that grows its graph works on its own copy.
        string larger="";
        Check(Load(5,"g2",g=>
        {
            int count=g.Count;g.BeginExtension();var n=g.Node(count-1);g.PrepareCanonicalTransition(count-1,1,n.Size==31?33:31,n.Weight,n.Aspect,n.Face);g.Seal();larger=FontGraphKeys961Tests.Digest(g);Check(g.Count==count+1,"the session's graph grew");
        })==original,"graph taken from kept stages");
        Check(Sys4PreparedNativeFontGraph.KeptHits963==hits+2,"both stages were taken");Check(!original.StartsWith(larger),"growth changes the digest");
        Check(Load(106,"g3")==original,"kept stages are untouched by that growth");
        // A font that answers differently from what was kept ends the kept stages.
        var facts=Idle();var raw=((System.Collections.IEnumerable)typeof(Sys4GdiFontFacts953).GetField("fonts",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(facts)!.GetType().GetProperty("Values")!.GetValue(typeof(Sys4GdiFontFacts953).GetField("fonts",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(facts))!).Cast<Sys4GdiFontFacts953.Font>().ToArray();
        long discarded=facts.FontsDiscarded,built=Sys4PreparedNativeFontGraph.KeptBuilds963;raw[raw.Length/2].Metrics[3]^=1;hits=Sys4PreparedNativeFontGraph.KeptHits963;
        Check(Load(5,"g4")==original,"graph after a changed font");Check(facts.FontsDiscarded==discarded+1,"the changed font was discarded: "+(facts.FontsDiscarded-discarded));
        Check(Sys4PreparedNativeFontGraph.KeptHits963==hits&&Sys4PreparedNativeFontGraph.KeptBuilds963==built+2,"no kept stage survived the changed font");
        // The same for one sample that differs only after the load.
        facts=Idle();raw[1].Sample[0]^=1;long generation=facts.Generation;using(Sys4GdiFontFacts953.Begin(true))Check(facts.Settled()!=generation,"a changed sample ends the generation");
        Check(Sys4GdiFontFacts953.LateFailures963==0,"no helper failed");
    }
    internal static void Run(string root,string output)
    {
        Files(root,output);Graphs(root,output);
        foreach(var f in failures)Console.WriteLine("FAILED963 "+f);Console.WriteLine("CACHES963 checks="+checks+" failures="+failures.Count);
        if(failures.Count!=0)throw new InvalidDataException("Load caches963: "+failures.Count+" failures");Console.WriteLine("PASS load-caches963");
    }
}
