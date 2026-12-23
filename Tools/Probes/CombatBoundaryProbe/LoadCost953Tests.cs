using System.Diagnostics;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
// 953 private load-cost measurement over genuine non-story saves: the ordinary
// owned restore client with the existing 934 stage observer. Numeric output
// only; no text, image or sound leaves this test.
internal static class LoadCost953Tests
{
    internal static string Fixture(int slot)=>"Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE"+slot.ToString("00")+".DAT";
    internal sealed record Sample(int Slot,int Repeat,double Milliseconds,double CpuMilliseconds,long Allocated,int Gen0,int Gen1,int Gen2,(string Name,double Ms)[] Stages,string? Digest,object? Counts);
    internal static Sample Load(string root,string output,int slot,int repeat,Func<Sys4CanonicalRestoreClient832,string>? digest,Action<Sys4CanonicalSession>? prepared=null)
    {
        Directory.CreateDirectory(output);Sample? result=null;
        RestoreSession788Tests.Run(root,output,true,true,owned832:true,fixture907:Fixture(slot),live946:(prep,packet,music,sound,files,catalog,_)=>
        {
            GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
            object? counts=null;var process=Process.GetCurrentProcess();
            long allocated=GC.GetTotalAllocatedBytes(true);int g0=GC.CollectionCount(0),g1=GC.CollectionCount(1),g2=GC.CollectionCount(2);
            using var images=new Sys4ImagePreparationCosts938();
            double cpu=process.TotalProcessorTime.TotalMilliseconds;var watch=Stopwatch.StartNew();var costs=new Sys4CanonicalLoadCosts934();
            var client=Sys4CanonicalRestoreClient832.Prepare(prep,packet,music,sound,files,catalog,beforeFirst834:prepared,costs934:costs);
            double ms=watch.Elapsed.TotalMilliseconds;process.Refresh();cpu=process.TotalProcessorTime.TotalMilliseconds-cpu;
            allocated=GC.GetTotalAllocatedBytes(true)-allocated;g0=GC.CollectionCount(0)-g0;g1=GC.CollectionCount(1)-g1;g2=GC.CollectionCount(2)-g2;
            Console.WriteLine($"IMAGES953 slot={slot} count={images.Samples.Count} pixels={images.Samples.Sum(x=>(long)x.Width*x.Height)} "+string.Join(" ",images.Samples.SelectMany(x=>x.Stages).GroupBy(x=>x.Stage).Select(g=>g.Key+"="+g.Sum(x=>x.Milliseconds).ToString("F0"))));
            var s=client.Session;var d=s.Direct!;var f=s.Fonts!;var a=s.Adv!;
            counts=new{nodes=f.Graph.Count,f.ClosureNodes,f.ClosureMerges,f.Graph.NativeCallCount,f.Graph.MemoHits,f.ClosureMilliseconds,d.Signatures,d.Packets,d.Profiles,d.Metrics,d.ExtendedNodes,strings=d.Strings.Count,characters=d.Characters.Count,
                d.PlannerMilliseconds,d.PacketsMilliseconds,d.ProfilesMilliseconds,pool=f.Session.Shared.PacketCount,
                extensions=s.RestoreFontSelection838!.Extensions.Select(e=>e.ToString()),a.PartyPackets,partyNodes=a.PartyNodes.Length,a.PartyMilliseconds,a.Text.GlyphBatchHits935,a.Text.GlyphBatchQueries935,
                adv=a.Text.PreparedPacketCount,closure=s.Closure.Count};
            string? hash=digest?.Invoke(client);
            client.Dispose();
            if(!client.Lifetime.Complete)throw new InvalidDataException("Cost953 retirement incomplete.");
            result=new(slot,repeat,ms,cpu,allocated,g0,g1,g2,costs.Stages.Select(x=>(x.Name,x.Milliseconds)).ToArray(),hash,counts);
        });
        return result??throw new InvalidDataException("Cost953 sample missing.");
    }
    internal static void Run(string root,string output,string request)
    {
        // request: slot,slot,...xRepeats
        var parts=request.Split('x');int repeats=int.Parse(parts[1]);var samples=new List<Sample>();
        for(int n=0;n<repeats;n++)foreach(int slot in parts[0].Split(',').Select(int.Parse))
        {
            var s=Load(root,Path.Combine(output,"s"+slot+"-"+n),slot,n,null);samples.Add(s);
            Console.WriteLine($"COST953 slot={s.Slot} repeat={s.Repeat} order={samples.Count} ms={s.Milliseconds:F0} cpu={s.CpuMilliseconds:F0} allocMB={s.Allocated/1048576} gc={s.Gen0}/{s.Gen1}/{s.Gen2} "+string.Join(" ",s.Stages.Where(x=>x.Ms>=10).Select(x=>x.Name+"="+x.Ms.ToString("F0"))));
            Console.WriteLine("COUNTS953 "+JsonSerializer.Serialize(s.Counts));
        }
        File.WriteAllText(Path.Combine(output,"cost953.json"),JsonSerializer.Serialize(samples.Select(s=>new{s.Slot,s.Repeat,s.Milliseconds,s.CpuMilliseconds,s.Allocated,s.Gen0,s.Gen1,s.Gen2,stages=s.Stages.Select(x=>new{x.Name,x.Ms}),s.Counts}),new JsonSerializerOptions{WriteIndented=true}));
    }
    // Field-level digest of the complete restored owner graph. Compare two
    // outputs with compare953.py; "Measured" below lists the only exclusions.
    // Lookup tables and work counters of the font preparation. They hold no
    // prepared result; every result they produce is in the digest.
    internal static readonly string[] Measured=new[]
    {
        "Sys4PreparedNativeFontGraph.preparedMemo","Sys4PreparedNativeFontGraph.contentIndex","Sys4PreparedNativeFontGraph.indexed",
        "Sys4PreparedNativeFontGraph.faceFacts","Sys4PreparedNativeFontGraph.classes","Sys4PreparedNativeFontGraph.layoutClasses","Sys4PreparedNativeFontGraph.objectClasses",
        "Sys4PreparedNativeFontGraph.content953","Sys4PreparedNativeFontGraph.nodeKnown","Sys4PreparedNativeFontGraph.knownMasks","Sys4PreparedNativeFontGraph.knownAfter","Sys4PreparedNativeFontGraph.histories",
        "Sys4PreparedNativeDirectTextState.selections","Sys4PreparedNativeDirectTextState.queryPackets953","Sys4PreparedNativeDirectTextState.grouped953","Sys4PreparedNativeDirectTextState.<PacketIndexVisits>k__BackingField",
        "Sys4CanonicalDirectText.nodeKeys953","Sys4CanonicalDirectText.encodedPanel",
        // Private lookup caches that only the 953 build has; leaving them out keeps both object numberings comparable.
        "Sys4CanonicalDirectText.profileKeys953","Sys4NativeAdvText.<CoveredTexts953>k__BackingField","Sys4NativeAdvText.encodedBytes953","Sys4NativeAdvText.encodedText953",
        // Host hook and transient worker of the image read-ahead (empty between plans).
        "Sys4PreparedCachedImageLoader.Ahead953","Sys4PreparedNativeImagePreparation.ahead953",
        // The probe's own wall-time samples: their number depends on the clock.
        "Sys4CanonicalRestoreClient832.<First>k__BackingField",
    }.Select(n=>"Kamidori.Scripting."+n).Concat(new[]{"LoadAdmission946Tests+CountingVfs.Numbers"}).ToArray(); // the harness's own lookup log
    internal static void State(string root,string output,string request)
    {
        // ...xNp digests the complete prepared state just before the first frame;
        // ...xN digests the state after it. A trailing r first lets a complete
        // load fail just before its first frame, in the same process.
        bool refuse=request.EndsWith('r');request=request.TrimEnd('r');
        bool before=request.EndsWith('p');var parts=request.TrimEnd('p').Split('x');int repeats=int.Parse(parts[1]);
        for(int n=0;n<repeats;n++)foreach(int slot in parts[0].Split(',').Select(int.Parse))
        {
            if(refuse)
            {
                bool failed=false;
                try{Load(root,Path.Combine(output,"r"+slot+"-"+n),slot,n,null,_=>throw new OperationCanceledException("synthetic refusal953"));}
                catch(Exception e){failed=e.ToString().Contains("synthetic refusal953");if(!failed)throw;}
                if(!failed)throw new InvalidDataException("Refusal953 did not refuse.");Console.WriteLine("REFUSED953 slot="+slot);
            }
            string file=Path.Combine(output,"state-"+slot+"-"+n+".json");var watch=Stopwatch.StartNew();long objects=0;string all="";
            void Take(Sys4CanonicalSession session,params object[] owners)
            {
                var digest=new PreparedStateDigest953(Measured);var rows=digest.Compute(owners.Prepend(session).ToArray());objects=digest.Objects;
                all=PreparedPacketDigest940.Compute(session.Fonts!.Session.Shared);
                File.WriteAllText(file,JsonSerializer.Serialize(new{slot,repeat=n,digest.Objects,packets940=all,opaque=digest.Opaque,fields=rows.ToDictionary(r=>r.Key,r=>new{r.Value.Sha256,r.Value.Count})},new JsonSerializerOptions{WriteIndented=true}));
            }
            Load(root,Path.Combine(output,"s"+slot+"-"+n),slot,n,before?null:client=>{Take(client.Session,client.Sound,client.Game);return all;},before?s=>Take(s):null);
            Console.WriteLine($"STATE953 slot={slot} repeat={n} objects={objects} packets940={all} seconds={watch.Elapsed.TotalSeconds:F0}");
        }
    }
    // Reads every prepared immutable texture back from the private device just
    // before the first frame. Only hashes leave the test.
    internal static void Textures(string root,string output,string request)
    {
        const System.Reflection.BindingFlags any=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public;
        foreach(int slot in request.Split(',').Select(int.Parse))
        {
            var rows=new SortedDictionary<string,string>(StringComparer.Ordinal);long bytes=0;
            Load(root,Path.Combine(output,"t"+slot),slot,0,null,session=>
            {
                var loader=session.Cold.Loader!;var raster=session.Raster;
                var images=(System.Collections.IDictionary)loader.GetType().GetField("images",any)!.GetValue(loader)!;
                foreach(System.Collections.DictionaryEntry image in images)
                {
                    var variants=(Dictionary<(uint,bool),Sys4PreparedRecordRasterHost.PreparedSourcePayload>)image.Value!.GetType().GetField("Variants",any)!.GetValue(image.Value)!;
                    foreach(var variant in variants)
                    {
                        var token=variant.Value.Token;var pixels=new byte[checked(token.Width*token.Height*4)];raster.ReadSource(variant.Value.Key,token,pixels);bytes+=pixels.Length;
                        rows.Add(image.Key+"/"+variant.Key.Item1.ToString("x8")+"/"+variant.Key.Item2,variant.Value.Key+":"+token.Width+"x"+token.Height+"/"+token.Edge+":"+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(pixels)));
                    }
                }
            });
            if(rows.Count==0)throw new InvalidDataException("Textures953 found no prepared texture.");
            string text=JsonSerializer.Serialize(rows,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(Path.Combine(output,"textures-"+slot+".json"),text);
            Console.WriteLine($"TEXTURES953 slot={slot} textures={rows.Count} bytes={bytes} sha256={Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(text)))}");
        }
    }
}
