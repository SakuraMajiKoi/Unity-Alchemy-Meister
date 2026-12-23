#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Kamidori.Scripting;
// 961: the class keys of the prepared font graph after a complete load, its
// restored font region included. C# 9 only: the same file runs under the
// player's Mono runtime. Numeric output; no text or glyph leaves this test.
internal static class FontGraphKeys961Tests
{
    private const BindingFlags Any=BindingFlags.Instance|BindingFlags.NonPublic;
    private static T Field<T>(object owner,string name)=>(T)(owner.GetType().GetField(name,Any)?.GetValue(owner)??owner.GetType().GetProperty(name,Any)?.GetValue(owner)??throw new InvalidDataException("Graph961 field "+name)); // 963: the tables became one shared object
    // String.GetHashCode of the .NET Framework and of Unity's Mono: characters
    // after the first zero character do not count.
    internal static int FrameworkHash(string text)
    {
        unchecked
        {
            int a=5381,b=a;
            for(int n=0;n<text.Length&&text[n]!=0;n+=2){a=(a<<5)+a^text[n];if(n+1>=text.Length||text[n+1]==0)break;b=(b<<5)+b^text[n+1];}
            return a+b*1566083941;
        }
    }
    private static string Text(IEnumerable<byte> bytes)=>Convert.ToBase64String(bytes.ToArray());
    private static string Layout(Sys4PreparedNativeFontLayout x)=>Text(Enumerable.Range(0,356).Select(x.ReadByte));
    private static string Input(Sys4PreparedNativeFontLayout x)=>Text(Enumerable.Range(0,240).Concat(Enumerable.Range(316,4)).Concat(Enumerable.Range(336,20)).Select(x.ReadByte));
    private static string Gdi(Sys4PreparedNativeFontRebuild x)=>Text(Enumerable.Range(0,444).Select(x.ReadByte));
    private static string History(Sys4PreparedNativeFontFamilyHistory x)=>string.Join(",",Enumerable.Range(0,x.PrimaryCount).Select(n=>Text(x.CopyPrimary(n))))+"/"+string.Join(",",Enumerable.Range(0,x.RotatedCount).Select(n=>Text(x.CopyRotated(n))));
    // Everything a graph publishes: each node in order and each edge.
    internal static string Digest(Sys4PreparedNativeFontGraph graph)
    {
        using var stream=new MemoryStream();using(var w=new BinaryWriter(stream,Encoding.UTF8,true))
        {
            for(int n=0;n<graph.Count;n++)
            {
                var x=graph.Node(n);w.Write(Layout(x.Layout));w.Write(Gdi(x.Gdi));w.Write(History(x.History));w.Write(History(x.PrimaryHistory));w.Write(x.Face);
                w.Write(x.Size);w.Write(x.Weight);w.Write(x.Aspect);w.Write(x.CatalogIndex);w.Write(x.CatalogPitch);foreach(bool known in x.CopyRecordKnownness())w.Write(known);
            }
            var edges=Field<Dictionary<Sys4NativeFontTransitionKey,int>>(graph,"edges");w.Write(edges.Count);
            foreach(var e in edges.OrderBy(e=>e.Key.From).ThenBy(e=>e.Key.Kind).ThenBy(e=>e.Key.Size).ThenBy(e=>e.Key.Weight).ThenBy(e=>e.Key.Aspect).ThenBy(e=>e.Key.Face,StringComparer.Ordinal))
            {w.Write(e.Key.From);w.Write(e.Key.Kind);w.Write(e.Key.Size);w.Write(e.Key.Weight);w.Write(e.Key.Aspect);w.Write(e.Key.Face);w.Write(e.Value);}
            w.Write(graph.NativeCallCount);w.Write(graph.CanonicalMergeCount);w.Write(graph.MemoHits);
        }
        using var sha=SHA256.Create();return BitConverter.ToString(sha.ComputeHash(stream.ToArray())).Replace("-","").ToLowerInvariant();
    }
    internal static int Check(Sys4PreparedNativeFontGraph graph)
    {
        var failures=new List<string>();int checks=0;
        void Require(bool ok,string why){checks++;if(!ok)failures.Add(why);}
        var classes=Field<Dictionary<string,int>>(graph,"classes");
        int zero=classes.Keys.Count(k=>k.IndexOf('\0')>=0),crowd=classes.Keys.GroupBy(FrameworkHash).Max(g=>g.Count());
        Console.WriteLine("GRAPH961 nodes="+graph.Count+" edges="+Field<Dictionary<Sys4NativeFontTransitionKey,int>>(graph,"edges").Count+" keys="+classes.Count+" keysWithZero="+zero+" largestHashGroup="+crowd+" digest="+Digest(graph));
        Require(zero==0,"keys hold no zero character: "+zero);
        Require(crowd<=8,"keys spread over the framework string hash, largest group "+crowd);
        // The class number and the complete content determine each other.
        void Same(string what,IEnumerable<(string Content,int Class)> pairs)
        {
            var byContent=new Dictionary<string,int>(StringComparer.Ordinal);var byClass=new Dictionary<int,string>();
            foreach(var (content,id) in pairs)
            {
                Require(!byContent.TryGetValue(content,out int c)||c==id,what+": equal bytes have two classes");
                Require(!byClass.TryGetValue(id,out var t)||string.Equals(t,content,StringComparison.Ordinal),what+": different bytes share a class");
                byContent[content]=id;byClass[id]=content;
            }
            Require(byContent.Count>1,what+": more than one content seen");
        }
        var layouts=Field<Dictionary<object,(int Input,int All)>>(graph,"layoutClasses");var objects=Field<Dictionary<object,int>>(graph,"objectClasses");
        Same("layout",layouts.Select(p=>(Layout((Sys4PreparedNativeFontLayout)p.Key),p.Value.All)));
        Same("transition input",layouts.Select(p=>(Input((Sys4PreparedNativeFontLayout)p.Key),p.Value.Input)));
        Same("gdi",objects.Where(p=>p.Key is Sys4PreparedNativeFontRebuild).Select(p=>(Gdi((Sys4PreparedNativeFontRebuild)p.Key),p.Value)));
        Same("history",objects.Where(p=>p.Key is Sys4PreparedNativeFontFamilyHistory).Select(p=>(History((Sys4PreparedNativeFontFamilyHistory)p.Key),p.Value)));
        foreach(var why in failures.GroupBy(f=>f))Console.WriteLine("GRAPH961 FAIL "+why.Count()+"x "+why.Key);
        Console.WriteLine("GRAPH961 checks="+checks+" failures="+failures.Count);return failures.Count;
    }
}
