#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Kamidori.Runtime;
using Kamidori.Scripting;
// 971: the text preparation of a load that asks each question once makes the same glyph packets, ids, profiles and counters as the one that
// asks for every text and node, for a whole restored save and for texts that a node refuses. Counts, ids and hashes only; no text is printed.
internal static class Texts971Tests
{
    private const BindingFlags Any=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;private static int checks;private static readonly List<string> failures=new();
    private static void Check(bool ok,string why){checks++;if(!ok){failures.Add(why);Console.WriteLine("FAIL "+why);}}
    private static object? Field(object owner,string name)=>owner.GetType().GetField(name,Any)!.GetValue(owner);
    internal static void Run(string root,string output,string slots)
    {
        ThreadPool.GetMaxThreads(out int workers,out int io);ThreadPool.SetMinThreads(Math.Min(256,workers),Math.Min(256,io));
        Steps();
        foreach(int slot in slots.Split(',').Select(int.Parse))
        {
            Dictionary<string,string>? expected=null;
            foreach(bool original in new[]{true,false,false})
            {
                var prior=Sys4NativeAdvText.DiagnosticOriginal971;Sys4NativeAdvText.DiagnosticOriginal971=original;
                try
                {
                    MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot+(original?"o":expected!.Count.ToString()+Guid.NewGuid().ToString("N")[..4])),slot,(client,_)=>
                    {
                        var s=client.Session;var state=State(s);Special(s,original,state);
                        if(expected==null){expected=state;Check(state.Count>20,"values compared: "+state.Count);Console.WriteLine("SAVE "+slot+" "+string.Join(" ",state.Take(12).Select(x=>x.Key+"="+x.Value)));return;}
                        foreach(var key in expected.Keys.Union(state.Keys))Check(expected.TryGetValue(key,out var a)&&state.TryGetValue(key,out var b)&&a==b,"save "+slot+" "+key+": "+expected.GetValueOrDefault(key)+" / "+state.GetValueOrDefault(key));
                    });
                }
                finally{Sys4NativeAdvText.DiagnosticOriginal971=prior;}
            }
        }
        Console.WriteLine((failures.Count==0?"PASS":"FAIL")+" TEXTS971 checks="+checks+" failures="+failures.Count);if(failures.Count!=0)throw new InvalidDataException(failures[0]);
    }
    private static string Hash(IEnumerable<string> lines)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",lines))))[..24];
    // Every value of a packet, array contents included.
    private static readonly FieldInfo[] packetFields=typeof(Sys4PreparedNativeDirectGlyph).GetFields(Any);
    private static string Value(object? v)=>v switch{null=>"-",byte[] b=>Convert.ToHexString(SHA256.HashData(b)),Array a=>string.Join(",",a.Cast<object?>().Select(Value)),_ when v.GetType().IsPrimitive||v is string||v.GetType().IsEnum=>v.ToString()!,_=>v.GetType().Name};
    private static string Packet(Sys4PreparedNativeDirectGlyph p)=>string.Join("|",packetFields.Select(f=>f.Name+"="+Value(f.GetValue(p))));
    private static Dictionary<string,string> State(Sys4CanonicalSession s)
    {
        var d=new Dictionary<string,string>();var adv=s.Adv!;var text=s.Core.Vm.NativeAdvText!;var shared=(Sys4PreparedNativeDirectTextState)Field(text,"shared")!;
        void Ids(string name)=>d[name]=Hash(((Sys4PreparedPacketIds953)Field(text,"packetIds")!).Select(p=>p.Key.Node+":"+p.Key.Character+"="+p.Value));
        Ids("ids");d["idCount"]=text.PreparedPacketCount.ToString();d["packets"]=shared.PacketCount.ToString();
        d["packetValues"]=Hash(Enumerable.Range(1,shared.PacketCount).Select(n=>Packet(shared.Packet(n))));
        foreach(var name in new[]{"PartyShows","PartyRuby","PartyRefused","PartyRubyRefused","PartyPackets"})d[name]=adv.GetType().GetProperty(name,Any)?.GetValue(adv)?.ToString()??adv.GetType().GetField(name,Any)?.GetValue(adv)?.ToString()??"none";
        d["PartyNodes"]=string.Join(",",adv.PartyNodes);d["PartyReasons"]=string.Join(",",adv.PartyReasons.Select(r=>r.Key+"="+r.Value));
        foreach(var name in new[]{"rubyGlyphs","rubyStrings"})d[name]=((System.Collections.IDictionary)Field(text,name)!).Count+":"+Hash(((System.Collections.IDictionary)Field(text,name)!).Keys.Cast<object>().Select(k=>k.ToString()!));
        foreach(var name in new[]{"BatchTextCalls940","CoveredTextCalls940","DistinctTokenVisits940","CoveredTexts953","GlyphBatchCount935","GlyphBatchQueries935","GlyphBatchHits935"})d["count."+name]=typeof(Sys4NativeAdvText).GetProperty(name,Any)!.GetValue(text)!.ToString()!;
        // The direct profiles: which packets each one selected, and the vocabulary key of each.
        var direct=s.GetType().GetFields(Any).Select(f=>f.GetValue(s)).Concat(s.GetType().GetProperties(Any).Where(p=>p.PropertyType==typeof(Sys4CanonicalDirectText)&&p.GetIndexParameters().Length==0).Select(p=>p.GetValue(s))).OfType<Sys4CanonicalDirectText>().First();
        // 972: the strings of a story ahead may be open in slices, at another profile in every load. Every extension closes them first; so does this look.
        typeof(Sys4CanonicalDirectText).GetMethod("Finish972",Any)!.Invoke(direct,null);
        var profiles=((System.Collections.IEnumerable)Field(direct,"profileList")!).Cast<Sys4PreparedNativeDirectText>().ToArray();d["profiles"]=profiles.Length.ToString();
        d["profileKeys"]=Hash((IEnumerable<string>)Field(direct,"profileKeys953")!);
        var seen=new Dictionary<object,string>(ReferenceEqualityComparer.Instance);
        string Selected(object map){if(!seen.TryGetValue(map,out var known))seen.Add(map,known=Hash(((IEnumerable<KeyValuePair<uint,int>>)map).OrderBy(p=>p.Key).Select(p=>p.Key+"="+p.Value)));return known;}
        d["profileValues"]=Hash(profiles.Select(p=>Selected(Field(p,"selectedPackets")!)+string.Join("|",new[]{"requested","aspect","effect","familyIndex","referenceAdvance","rawHeight","weight","face","baselineAscent","fontNode"}.Select(n=>Value(Field(p,n))))));
        d["selections"]=seen.Count.ToString();return d;
    }
    // On the restored session: texts of every kind at every node; what a node refuses must be refused at the same place with the same result.
    private static void Special(Sys4CanonicalSession s,bool original,Dictionary<string,string> d)
    {
        var text=s.Core.Vm.NativeAdvText!;var shared=(Sys4PreparedNativeDirectTextState)Field(text,"shared")!;var nodes=s.Adv!.PartyNodes.Append(((Sys4PreparedNativeFontSession)Field(text,"font")!).CurrentNode).Distinct().ToArray();
        string Rare(int from,int count)=>new(Enumerable.Range(from,count).Select(n=>(char)n).ToArray());int fallback=0;
        var texts=new[]{"","M"," ","\u3000","MM M","~|{}",Rare(0x3041,40),Rare(0x4E00,3)+"\u3000"+Rare(0x4E00,3),"A\u0001B","\u007f",Rare(0x0391,17)+"\tX",Rare(0xFF71,20),Rare(0x0410,30),"AB"};
        text.ReopenAtLoadBoundary();
        try
        {
            var refused=new List<string>();
            for(int half=0;half<2;half++) // the batch is closed and opened again, as between two frames
            {
                var alike=text.BeginNodes971(nodes);using var open=text.BeginGlyphBatch935();
                for(int t=0;t<texts.Length;t++)
                {
                    if(alike.Prepare(texts[t]))continue;fallback++;
                    foreach(int n in nodes)try{text.PrepareText(n,texts[t]);}catch(NotSupportedException e){refused.Add(half+":"+t+":"+n+":"+e.Message);}
                }
            }
            d["special.refused"]=refused.Count+":"+Hash(refused);Check(refused.Count>0,"a refused text was asked");Check(original?fallback==2*texts.Length:fallback==6,"texts left to the original way: "+fallback);
        }
        finally{text.Seal();}
        d["special.ids"]=Hash(((Sys4PreparedPacketIds953)Field(text,"packetIds")!).Select(p=>p.Key.Node+":"+p.Key.Character+"="+p.Value));d["special.packets"]=shared.PacketCount.ToString();
        d["special.values"]=Hash(Enumerable.Range(1,shared.PacketCount).Select(n=>Packet(shared.Packet(n))));
        var closed=text.BeginNodes971(nodes);bool sealedOwner=closed.Prepare("M");Check(!sealedOwner,"nothing is prepared without a batch or after sealing");
    }
    private static void Steps()
    {
        Sys4CanonicalPartyText.Steps971 Of(params string[] ui){var plan=new Sys4CanonicalPartyText.Plan();foreach(var x in ui)plan.UiStrings.Add(x);return plan.Steps;}
        Check(Of("A","B").Plain&&Of("A","B").Ui.Length==2,"plain texts");Check(!Of("A","\u0001").Plain,"a control character leaves the plan to the original loop");Check(!Of("\u007f").Plain,"and so does 7F");
        var one=new Sys4CanonicalPartyText.Plan();Check(ReferenceEquals(one.Steps,one.Steps),"decided once per plan");
    }
}
