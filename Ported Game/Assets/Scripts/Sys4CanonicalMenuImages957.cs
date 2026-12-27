#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
// Menu images of a restored session. The engine reads an image when 0x1F9 runs,
// that is, when the menu opens (0x47E4F0 behind 0x1F9; no script loads them
// earlier). A restored session therefore only classifies them. An image is
// prepared at the latest at the authored command that asks for it, immediately
// before that command executes. The files are read while the rest of the session
// is prepared, and that reading ends before the load does: no file is read during
// play. A worker decodes the read images ahead of their use, and they are adopted
// within a small time budget while an authored idle sleep runs, so that opening a
// menu normally finds its images ready. 962: the two full menu sheets, by far the
// largest images at the head of the list, are adopted by the load itself. Preparation
// only fills the loader's cache: no script value, order or pixel depends on it.
// Admission is exactly the variant set the setup-time plans would have prepared:
// those resource ids, ordinary (undivided), key -1/-2. Everything else, and every
// protected collection picture, keeps the loader's refusal.
internal sealed class Sys4CanonicalMenuImages957
{
    internal sealed class MenuPlan
    {
        internal readonly SortedSet<int> Resources=new();
        internal readonly List<int> Order=new(); // the order in which a worker decodes them ahead of use
        internal int[] Sheets=Array.Empty<int>(); // 962: adopted by the load, before the first frame
        internal readonly SortedSet<int> AppendUnprepared=new();
        internal readonly SortedDictionary<string,int> PerPlan=new();
    }
    // 967: cache only the immutable classification result. A single entry bounds
    // retained closure identities while reusing the exact closure matcher.
    private sealed class PlanMemory957
    {
        private readonly int[] resources,order,sheets,appendUnprepared;
        private readonly KeyValuePair<string,int>[] perPlan;
        internal PlanMemory957(MenuPlan plan)
        {
            resources=plan.Resources.ToArray();order=plan.Order.ToArray();sheets=(int[])plan.Sheets.Clone();
            appendUnprepared=plan.AppendUnprepared.ToArray();perPlan=plan.PerPlan.ToArray();
        }
        internal MenuPlan Create()
        {
            var plan=new MenuPlan();foreach(var id in resources)plan.Resources.Add(id);
            plan.Order.AddRange(order);plan.Sheets=(int[])sheets.Clone();
            foreach(var id in appendUnprepared)plan.AppendUnprepared.Add(id);
            foreach(var item in perPlan)plan.PerPlan.Add(item.Key,item.Value);
            return plan;
        }
    }
    private sealed class PlanCacheEntry957
    {
        private readonly (int Key,int Id,string Name,WeakReference<Sys4Script> Script)[] closure;
        private readonly (Sys4CanonicalMapImages.FactKind Kind,int Site,int Resource,bool Divided,uint Key)[] facts;private readonly PlanMemory957 plan;
        internal PlanCacheEntry957(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,(Sys4CanonicalMapImages.FactKind Kind,int Site,int Resource,bool Divided,uint Key)[] inputs,MenuPlan value)
        {
            closure=scripts.Select(p=>(p.Key,p.Value.NumericId,p.Value.LogicalId,new WeakReference<Sys4Script>(p.Value.Script))).ToArray();
            facts=((Sys4CanonicalMapImages.FactKind Kind,int Site,int Resource,bool Divided,uint Key)[])inputs.Clone();plan=new PlanMemory957(value);
        }
        internal bool Matches(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,(Sys4CanonicalMapImages.FactKind Kind,int Site,int Resource,bool Divided,uint Key)[] inputs)
        {
            if(!facts.AsSpan().SequenceEqual(inputs)||scripts.Count!=closure.Length)return false;
            int n=0;foreach(var p in scripts)
            {
                var known=closure[n++];
                if(known.Key!=p.Key||known.Id!=p.Value.NumericId||!string.Equals(known.Name,p.Value.LogicalId,StringComparison.Ordinal)||
                    !known.Script.TryGetTarget(out var original)||!ReferenceEquals(original,p.Value.Script))return false;
            }
            return true;
        }
        internal MenuPlan Create()=>plan.Create();
    }
    private static readonly object PlanCacheGate957=new();private static PlanCacheEntry957? planCache957;
    private static long planCacheHits957,planCacheMisses957;
    internal static long PlanCacheHits957{get{lock(PlanCacheGate957)return planCacheHits957;}}
    internal static long PlanCacheMisses957{get{lock(PlanCacheGate957)return planCacheMisses957;}}
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Canonical menu images: "+why);}
    internal static MenuPlan Plan(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,IEnumerable<Sys4CanonicalMapImages.Fact> mapFacts)
    {
        if(scripts.Count>4096||mapFacts is not (Sys4CanonicalMapImages.Fact[] or List<Sys4CanonicalMapImages.Fact>))
            return PlanUncached957(scripts,mapFacts); // keep arbitrary/lazy input enumeration exactly on the original path
        var facts=mapFacts is Sys4CanonicalMapImages.Fact[] array?(Sys4CanonicalMapImages.Fact[])array.Clone():((List<Sys4CanonicalMapImages.Fact>)mapFacts).ToArray();
        if(facts.Length>4096)return PlanUncached957(scripts,facts);
        var input=FactKey957(facts);
        lock(PlanCacheGate957)
        {
            if(planCache957!=null&&planCache957.Matches(scripts,input)){planCacheHits957++;return planCache957.Create();}
            planCacheMisses957++;
        }
        var made=PlanUncached957(scripts,facts);
        if(made.Order.Count<=16384&&made.AppendUnprepared.Count<=8192)
            lock(PlanCacheGate957)planCache957=new PlanCacheEntry957(scripts,input,made);
        return made;
    }
    private static (Sys4CanonicalMapImages.FactKind Kind,int Site,int Resource,bool Divided,uint Key)[] FactKey957(IEnumerable<Sys4CanonicalMapImages.Fact> facts)
        =>facts.Select(f=>(f.Kind,f.Site,f.Resource,f.Divided,f.Key)).ToArray();
    internal static MenuPlan PlanUncached957(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,IEnumerable<Sys4CanonicalMapImages.Fact> mapFacts)
    {
        var plan=new MenuPlan();
        void Add(string name,IEnumerable<int> ids){int before=plan.Resources.Count;foreach(int id in ids)if(plan.Resources.Add(id))plan.Order.Add(id);plan.PerPlan[name]=plan.Resources.Count-before;}
        var party=Sys4CanonicalPartyImages.PlanInteractive(scripts,mapFacts);var info=Sys4CanonicalInfoImages.Plan(scripts);
        plan.AppendUnprepared.UnionWith(party.AppendUnprepared);plan.AppendUnprepared.UnionWith(info.AppendUnprepared);
        plan.Sheets=new[]{Sys4CanonicalConfigImages.Plan(scripts),info.Candidates[0].Resource};Add("sheets",plan.Sheets);
        Add("party",party.Candidates.Select(x=>x.Resource));Add("info",info.Candidates.Select(x=>x.Resource));
        Sys4Script Named(string name){var hit=scripts.Values.Where(s=>s.LogicalId==name).ToArray();Require(hit.Length==1,"prepared closure holds "+name);return hit[0].Script;}
        void Match(Sys4Script s,string name,int offset,uint opcode,params (uint Type,uint Value)[] args)
            =>Require(s.TryGetInstruction(offset,out var i)&&i.Opcode==opcode&&i.ArgumentCount==args.Length&&args.Select((a,n)=>i.Argument(n).Type==a.Type&&i.Argument(n).RawValue==a.Value).All(x=>x),"image contract "+name+"@"+offset.ToString("X"));
        // SELSTAGE: preview of the stage under the pointer, G140D4C[stage] -> L363D -> slot66, key -1. (Its Town preview belongs to the Map plan.)
        var stage=Named("SELSTAGE.BIN");
        Match(stage,"SELSTAGE",0x4CFC,0x61,(12,2),(3,0x140D4C),(12,1));Match(stage,"SELSTAGE",0x4D18,0x55,(9,0x363D),(12,2));
        Match(stage,"SELSTAGE",0x4DBC,0x51,(9,0x363E),(0,0),(0,1));Match(stage,"SELSTAGE",0x4DD8,0x1F9,(9,0x363D),(0,66),(9,0x363E));
        // DRAWBUILD: a placed piece of furniture, G2DBCB8[item], key -1. ARRANGE can place any owned item; 872 prepares the saved placements only.
        var build=Named("DRAWBUILD.BIN");
        Match(build,"DRAWBUILD",0x8E4,0x61,(12,0),(3,0x2DBCB8),(9,0xD));Match(build,"DRAWBUILD",0x91C,0x51,(9,0x30),(0,0),(0,1));Match(build,"DRAWBUILD",0x938,0x1F9,(12,0),(9,0x2E),(9,0x30));
        // STATUS (Field unit status): unit column5, copied from the same master columns as every other portrait column, slot193, key -1.
        var status=Named("STATUS.BIN");
        Match(status,"STATUS",0x2804,0x12C,(12,4),(3,0x538C4),(9,0x409),(0,15),(0,5));Match(status,"STATUS",0x2830,0x51,(9,0x818),(0,0),(0,1));Match(status,"STATUS",0x284C,0x1F9,(12,4),(0,193),(9,0x818));
        // RECEIPT (contract delivery from the Workshop): one literal sheet, slot64, key -1.
        var receipt=Named("RECEIPT.BIN");
        Require(receipt.Instructions.Count(i=>i.Opcode is 0x1F9 or 0x249)==1,"RECEIPT authors one image load");
        Match(receipt,"RECEIPT",0x730,0x51,(9,0xF),(0,0),(0,1));
        Require(receipt.TryGetInstruction(0x74C,out var sheet)&&sheet.Opcode==0x1F9&&sheet.ArgumentCount==3&&sheet.Argument(0).Type==0&&sheet.Argument(1).Type==0&&sheet.Argument(1).RawValue==64&&sheet.Argument(2).Type==9&&sheet.Argument(2).RawValue==0xF,"image contract RECEIPT@74C");
        Add("receipt",new[]{unchecked((int)sheet!.Argument(0).RawValue)});
        // READICON (unit icons of the stage list, ORGANIZE and the Field map): unit column G[FD42D], slot G[FD437], key -1. The column cell is a
        // general work cell, so each caller's own last write before the call decides which columns of the unit tables are needed.
        var icon=Named("READICON.BIN");
        Require(icon.Instructions.Count(i=>i.Opcode is 0x1F9 or 0x249)==1,"READICON authors one image load");
        Match(icon,"READICON",0x58,0x12C,(12,0),(3,0x2D3018),(12,1),(0,17),(3,0xFD42D));Match(icon,"READICON",0xBC,0x12C,(12,0),(3,0x2D3018),(12,1),(0,17),(3,0xFD42D));
        Match(icon,"READICON",0x108,0x12C,(12,0),(3,0x2B10BC),(3,0x2A9B8B),(0,17),(3,0xFD42D));
        Match(icon,"READICON",0x194,0x51,(9,2),(0,0),(0,1));Match(icon,"READICON",0x1B0,0x1F9,(9,0),(3,0xFD437),(9,2));
        var iconColumns=IconColumns(scripts,scripts.Values.Single(s=>s.LogicalId=="READICON.BIN").NumericId);
        var stages=new List<int>();var furniture=new List<int>();var units=new List<int>();var icons=new List<int>();
        foreach(var source in scripts.Values.OrderBy(x=>x.NumericId))foreach(var i in source.Script.Instructions)
        {
            if(!(i.Opcode is (>=0x50 and <=0x5F) or 0x135 or 0x136)||i.ArgumentCount<2||i.Argument(0).Type!=3)continue;
            var cell=i.Argument(0).RawValue;
            // SELSTAGE walks 1000 stages, the item tables hold 2000 items; the next indexed table starts there in both cases.
            long column=cell>=0x2B10BC&&cell<0x2B570C?(cell-0x2B10BC)%17:cell>=0x2D3018&&cell<0x2DB4E8?(cell-0x2D3018)%17:-1;
            var target=cell>=0x140D4C&&cell<0x140D4C+1000?stages:cell>=0x2DBCB8&&cell<0x2DBCB8+2000?furniture:column==5?units:iconColumns.Contains(column)?icons:null;
            if(target==null)continue;
            Require(i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(1).Type==0,"nonliteral image writer at "+source.NumericId+"@"+i.ByteOffset.ToString("X"));
            var id=unchecked((int)i.Argument(1).RawValue);if(id<=0)continue;
            if(Sys4CanonicalScriptClosure.AppendUnmounted(id,scripts)){plan.AppendUnprepared.Add(id);continue;}
            target.Add(id);
        }
        Add("stage-preview",stages);Add("furniture",furniture);Add("unit-status",units);Add("unit-icon",icons);
        return plan;
    }
    // Every literal call of READICON must be preceded, in the same straight piece of script (no other call or return between), by a literal column.
    private static HashSet<long> IconColumns(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,int readIcon)
    {
        var columns=new HashSet<long>();
        foreach(var source in scripts.Values.OrderBy(x=>x.NumericId))
        {
            var code=source.Script.Instructions;
            for(int n=0;n<code.Count;n++)
            {
                if(code[n].Opcode!=3||code[n].ArgumentCount!=1||code[n].Argument(0).Type!=0||unchecked((int)code[n].Argument(0).RawValue)!=readIcon)continue;
                int k=n-1;while(k>=0&&code[k].Opcode is not (2 or 3)&&!(code[k].ArgumentCount>0&&code[k].Argument(0).Type==3&&code[k].Argument(0).RawValue==0xFD42D))k--;
                Require(k>=0&&code[k].Opcode==0x55&&code[k].ArgumentCount==2&&code[k].Argument(1).Type==0&&code[k].Argument(1).RawValue<17,"READICON column at "+source.NumericId+"@"+code[n].ByteOffset.ToString("X"));
                columns.Add(code[k].Argument(1).RawValue);
            }
        }
        Require(columns.Count>0,"READICON has no caller");return columns;
    }
    // Adoption stops for this pass once the budget is spent; one image is the unit.
    internal const double IdleBudgetMilliseconds=2;
    // Decoded but not yet adopted: at most two batches of this many images.
    internal const int BatchImages=8;
    internal const long BatchPixels971=1000000; // host bound: a batch takes no further image from here on, so few large arrays live at once
    internal const int Readers961=4; // host bound for the file readers of one load
    private readonly Sys4PreparedCachedImageLoader loader;private readonly Sys4PreparedNativeImagePreparation images;private readonly Sys4HostKeyCursor keys;
    private readonly HashSet<int> admitted;private readonly Queue<int> waiting;
    private readonly ConcurrentDictionary<int,byte[]> files=new();private readonly Task reading;private volatile bool stopped;
    internal double ReadWaitMilliseconds{get;private set;}internal long ReadBytes{get;private set;}internal int ReadFiles{get;private set;}
    private readonly Queue<Task<List<Sys4PreparedNativeImagePreparation.DecodedImage957>>> decoding=new();
    private readonly Queue<Sys4PreparedNativeImagePreparation.DecodedImage957> decoded=new();
    private readonly Task<List<Sys4PreparedNativeImagePreparation.DecodedImage957>> sheets962;
    // 971: the look-ahead decodes some 1800 images within the first seconds of play. With new arrays for each that was 430 MB, and the
    // collections it caused stopped single updates for 20 to 45 ms. The arrays are used again after the upload, until the list is done.
    private Sys4ImageBuffers963? buffers971=new Sys4ImageBuffers963();
    // 962 measurement only: the frame journal shows them per pass. All sessions; numbers of the main thread.
    internal static long DiagnosticAdopted962{get;private set;}internal static long DiagnosticTicks962{get;private set;}
    internal static (long Ticks,int Resource,int Width,int Height) DiagnosticWorst962; // the journal clears it
    internal MenuPlan Classified{get;}
    internal int AdmittedCount=>admitted.Count;
    internal int OnDemand{get;private set;}internal double OnDemandMilliseconds{get;private set;}internal double OnDemandWorstMilliseconds{get;private set;}
    internal int Adopted{get;private set;}internal double AdoptedMilliseconds{get;private set;}internal double AdoptedWorstMilliseconds{get;private set;}
    internal bool AheadEnabled=true;internal bool AheadComplete{get;private set;}
    internal bool Admits(int id)=>admitted.Contains(id);
    private Sys4CanonicalMenuImages957(Sys4Vm vm,IReadOnlyVfs vfs,Sys4PreparedCachedImageLoader loader,Sys4PreparedNativeImagePreparation images,Sys4HostKeyCursor keys,MenuPlan plan)
    {
        this.loader=loader;this.images=images;this.keys=keys;Classified=plan;admitted=new HashSet<int>(plan.Resources);
        // 962: read and decoded by a worker of their own while the load goes on; FinishReading adopts them.
        var sheets=plan.Sheets.Distinct().Where(id=>admitted.Contains(id)&&!loader.HasVariant(id,0,false)&&!images.Excluded957(id)).ToArray();
        waiting=new Queue<int>(plan.Order.Where(id=>admitted.Contains(id)&&!sheets.Contains(id)));
        var wanted=waiting.Where(id=>!loader.HasVariant(id,0,false)&&!images.Excluded957(id)).ToArray();
        // An unreadable or refused file is not reported here: the authored command, if it ever
        // asks for that image, repeats the read and raises the real error.
        // 961: up to four readers share the list when the source declares concurrent reads; with one
        // reader the load waited for it at the end. The set of files read does not depend on their number.
        int next=-1,readers=vfs is IReadOnlyVfsConcurrentReads953 {ConcurrentReads953:true}?Math.Min(Readers961,Sys4ImageReadAhead953.Workers):1;
        void Read()
        {
            for(int at;!stopped&&(at=System.Threading.Interlocked.Increment(ref next))<wanted.Length;)
                try{files[wanted[at]]=vfs.ResolveNumeric(wanted[at]).ReadSharedBytes963();}
                catch(OutOfMemoryException){stopped=true;throw;} // the load fails: the other readers stop too
                catch(Exception){}
        }
        reading=Task.WhenAll(Enumerable.Range(0,readers).Select(_=>Task.Run(Read)));
        sheets962=Task.Run(()=>Decode962(sheets,id=>vfs.ResolveNumeric(id).ReadSharedBytes963()));
    }
    // Called once by the load, before the first instruction runs.
    internal void FinishReading()
    {
        var watch=System.Diagnostics.Stopwatch.StartNew();reading.GetAwaiter().GetResult();
        ReadWaitMilliseconds=watch.Elapsed.TotalMilliseconds;ReadFiles=files.Count;ReadBytes=files.Values.Sum(x=>(long)x.Length);
        var sheets=sheets962.GetAwaiter().GetResult();foreach(var image in sheets)if(!loader.HasVariant(image.Resource,0,false))Adopt(image);
        sheets.Clear(); // the finished task lives as long as the session; its pixels (14 MB) must not
    }
    // Called when the session ends, also by a load that fails between Attach and FinishReading: at most the file
    // or image in work is finished, then no worker of this session runs any more. Never throws, so that a load's own error stays visible.
    internal void Stop()
    {
        stopped=true;AheadEnabled=false;Task.WaitAny(reading);_=reading.Exception;Task.WaitAny(sheets962);_=sheets962.Exception;
        while(decoding.Count>0){var batch=decoding.Dequeue();Task.WaitAny(batch);_=batch.Exception;}
        decoded.Clear();waiting.Clear();files.Clear();buffers971=null;
    }
    internal static Sys4CanonicalMenuImages957 Attach(Sys4Vm vm,IReadOnlyVfs vfs,IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,IEnumerable<Sys4CanonicalMapImages.Fact> mapFacts,Sys4PreparedCachedImageLoader loader,Sys4PreparedNativeImagePreparation images,Sys4HostKeyCursor keys)
    {
        var owner=new Sys4CanonicalMenuImages957(vm,vfs,loader,images,keys,Plan(scripts,mapFacts));
        // Raised once per instruction, before it executes. Reading the two operands changes nothing.
        vm.ManagedInstruction+=(script,i)=>
        {
            if(i.Opcode==0x1F9&&i.ArgumentCount==3)owner.Demand(vm.ReadReplayOperand698(i.Argument(0)),Sys4NativeImagePreparation701.PackKey(vm.ReadReplayOperand698(i.Argument(2))));
        };
        return owner;
    }
    internal void Demand(int id,uint key)
    {
        if(key!=0||!admitted.Contains(id)||loader.HasVariant(id,0,false))return;
        var watch=System.Diagnostics.Stopwatch.StartNew();files.TryRemove(id,out var read);images.Prepare(id,0,false,keys.Next(),read);
        OnDemand++;double ms=watch.Elapsed.TotalMilliseconds;OnDemandMilliseconds+=ms;OnDemandWorstMilliseconds=Math.Max(OnDemandWorstMilliseconds,ms);
    }
    // 962: called by the session owner after each VM pass. A pass that ends at the authored sleep C8 has started
    // that sleep, which runs on its own thread; so the adoption fills it instead of coming before it.
    // 972: pictures that a click can ask for next go to the front. Their command prepares them itself if it comes first.
    internal void First972(IReadOnlyCollection<int> ids)
    {
        var first=ids.Where(waiting.Contains).Distinct().ToArray();if(first.Length==0)return;
        var rest=waiting.Where(id=>!first.Contains(id)).ToArray();waiting.Clear();foreach(int id in first)waiting.Enqueue(id);foreach(int id in rest)waiting.Enqueue(id);
    }
    internal void AfterPass962(Sys4VmTrace trace){if(trace.StopOpcode==0xC8&&trace.FrameExecutedInstructionCount>0)Idle();}
    private void Adopt(Sys4PreparedNativeImagePreparation.DecodedImage957 image)
    {
        long began=System.Diagnostics.Stopwatch.GetTimestamp();images.Adopt957(image,keys.Next());long ticks=System.Diagnostics.Stopwatch.GetTimestamp()-began;
        buffers971?.Return(image.Pixels); // the upload has copied them
        Adopted++;double ms=ticks*1000.0/System.Diagnostics.Stopwatch.Frequency;AdoptedMilliseconds+=ms;AdoptedWorstMilliseconds=Math.Max(AdoptedWorstMilliseconds,ms);
        DiagnosticAdopted962++;DiagnosticTicks962+=ticks;if(ticks>DiagnosticWorst962.Ticks)DiagnosticWorst962=(ticks,image.Resource,image.Width,image.Height);
    }
    private void Idle()
    {
        if(!AheadEnabled||AheadComplete)return;
        var watch=System.Diagnostics.Stopwatch.StartNew();
        while(decoding.Count<2&&waiting.Count>0)Schedule();
        while(true)
        {
            if(decoded.Count==0)
            {
                if(decoding.Count==0){AheadComplete=waiting.Count==0;if(AheadComplete){files.Clear();buffers971=null;}return;}
                if(!decoding.Peek().IsCompleted)return;
                var batch=decoding.Dequeue();
                // An undecodable image is not reported here either.
                if(batch.Status==TaskStatus.RanToCompletion)foreach(var image in batch.Result)decoded.Enqueue(image);
                else _=batch.Exception;
                continue;
            }
            var next=decoded.Dequeue();files.TryRemove(next.Resource,out _);
            if(!loader.HasVariant(next.Resource,0,false))Adopt(next);
            if(watch.Elapsed.TotalMilliseconds>=IdleBudgetMilliseconds)return;
        }
    }
    private void Schedule()
    {
        var ids=new List<int>();long pixels=0;
        while(waiting.Count>0&&ids.Count<BatchImages&&pixels<BatchPixels971)
        {
            int id=waiting.Dequeue();if(loader.HasVariant(id,0,false)||images.Excluded957(id)||!files.TryGetValue(id,out var read))continue;
            ids.Add(id);if(Kamidori.Legacy.LegacyImageMetadata.TryRead(read,out var size))pixels+=(long)size.Width*size.Height;
        }
        if(ids.Count==0)return;
        decoding.Enqueue(Task.Run(()=>Decode962(ids,id=>files.TryGetValue(id,out var read)?read:null)));
    }
    private List<Sys4PreparedNativeImagePreparation.DecodedImage957> Decode962(IEnumerable<int> ids,Func<int,byte[]?> file)
    {
        var result=new List<Sys4PreparedNativeImagePreparation.DecodedImage957>();var buffers=buffers971;
        // Whatever a damaged file makes the decoder throw (a cut-off one throws ArgumentException), only its own image is left out.
        foreach(int id in ids)if(stopped)break;else try{if(file(id) is {} read)result.Add(images.Decode957(id,0,read,buffers));}catch(Exception e)when(e is not OutOfMemoryException){}
        return result;
    }
}
internal sealed partial class Sys4PreparedNativeImagePreparation
{
    internal sealed class DecodedImage957
    {
        internal readonly int Resource,Width,Height;internal readonly uint Key;internal readonly string Sha256;internal readonly byte[] Pixels;
        internal DecodedImage957(int resource,uint key,Sys4NativeImageRgba image,byte[] pixels){Resource=resource;Key=key;Width=image.Width;Height=image.Height;Sha256=image.SourceSha256;Pixels=pixels;}
    }
    internal bool Excluded957(int sourceId)=>ExcludedPixelSource693?.Invoke(sourceId)==true;
    // The decode/key half of Prepare: no physical, loader or script owner is touched, so it may run on a worker.
    internal DecodedImage957 Decode957(int sourceId,uint packedKey,byte[]? read=null,Sys4ImageBuffers963? buffers=null)
    {
        var image=Sys4NativeImageRgba.Decode(read??vfs.ResolveNumeric(sourceId).ReadAllBytes(),nativeDisplayBits,buffers);
        // 971: a reused array may be longer than the image, and it belongs to this variant alone.
        if(buffers!=null&&packedKey!=0){Sys4NativeImageRgba.ApplyColorKey963(image.Pixels,checked(image.Width*image.Height*4),packedKey);return new DecodedImage957(sourceId,packedKey,image,image.Pixels);}
        return new DecodedImage957(sourceId,packedKey,image,packedKey==0?image.Pixels:image.WithColorKey(packedKey)); // key 0: as Prepare, without a second copy
    }
    // The physical half of Prepare, with the same owner, key and exclusion checks.
    internal void Adopt957(DecodedImage957 image,ulong physicalKey)
    {
        loader.RequirePreparationHost(host);host.RequireInactivePreparation(raster);if(raster.HasPreparedSource(physicalKey))throw new InvalidOperationException("Image preparation requires fresh physical source key.");
        if(Excluded957(image.Resource))throw new InvalidOperationException("Quarantined collection source refused before adoption: resource="+image.Resource);
        var edge=Math.Max(image.Width,image.Height);raster.PrepareSource(physicalKey,image.Width,image.Height,edge,image.Pixels,checked(image.Width*image.Height*4));
        loader.PrepareImage(image.Resource,image.Key,false,image.Width,image.Height,image.Sha256,host.PrepareSourcePayload(physicalKey,raster.PreparedSource(physicalKey),edge));
    }
}
internal sealed partial class Sys4CanonicalSession
{
    internal Sys4CanonicalMenuImages957? MenuImages957{get;private set;}
}
}
