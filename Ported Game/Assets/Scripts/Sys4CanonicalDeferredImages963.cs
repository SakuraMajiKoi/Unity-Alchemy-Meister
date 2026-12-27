#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace Kamidori.Scripting
{
// 963: the pictures of the New Game route (scenario, map, units, battle, menus,
// Town and Workshop: over 3000 files, 2 GB of pixels) in a session that starts at
// the Title. The Title and its Load menu show none of them, and a loaded save
// gets a session of its own. The setup plans still run completely, in the same
// order, with the same admission and the same physical keys, but record each
// picture instead of decoding it. It is prepared at the latest at the authored
// 0x1F9/0x249 that asks for it, immediately before that command executes, as in
// a restored session (957). From the start of GAMESTART on, one worker decodes
// the list ahead and the pictures are adopted in small steps while the script
// waits. Preparation only fills the loader's cache: no script value, order or
// pixel depends on when it happens. An unreadable file is reported by the command
// that asks for it. Opt-in (DeferImages963); without it nothing here exists.
internal sealed class Sys4CanonicalDeferredImages963
{
    // Host bounds, not native constants: time per pass, images per batch, and batches decoded ahead.
    internal const double IdleBudgetMilliseconds=2;
    internal const int BatchImages=8,Batches=2;
    private sealed class Planned
    {
        internal readonly int Resource;internal readonly uint Key;internal readonly bool Divided;internal readonly ulong Physical;
        internal readonly Lazy<(Sys4NativeImageRgba Image,byte[] Pixels)> Decoded; // one decode, on whichever thread asks first
        internal readonly int Index;internal bool Adopted;internal volatile bool Kept964;
        internal Planned(Sys4CanonicalDeferredImages963 owner,int index,int resource,uint key,bool divided,ulong physical)
        {
            Index=index;Resource=resource;Key=key;Divided=divided;Physical=physical;
            Decoded=new Lazy<(Sys4NativeImageRgba,byte[])>(()=>
            {
                var made=owner.images.Decode963(Resource,Key,owner.buffers);if(!Kept964)return made;
                // It may wait for a long time: an array of its own size, and the shared one goes back.
                var own=new byte[checked(made.Image.Width*made.Image.Height*4)];Buffer.BlockCopy(made.Pixels,0,own,0,own.Length);owner.buffers.Return(made.Pixels);
                return (made.Image,own); // of the image, only size and file hash are used below
            },LazyThreadSafetyMode.ExecutionAndPublication);
        }
    }
    private readonly Sys4PreparedNativeImagePreparation images;private readonly Sys4ImageBuffers963 buffers=new Sys4ImageBuffers963();
    private readonly Dictionary<(int,uint,bool),Planned> pending=new Dictionary<(int,uint,bool),Planned>();
    private readonly List<Planned?> order=new List<Planned?>();private int next;
    private readonly Queue<(Task Work,Planned[] Items)> batches=new Queue<(Task,Planned[])>();private Planned[]? front;private int at;
    private Sys4Script? newGame;private bool ahead;private volatile bool stopped;
    internal bool Planning{get;set;}
    internal int PlannedCount=>order.Count;internal int PendingCount=>pending.Count;internal bool AheadStarted=>ahead;
    internal int OnDemand{get;private set;}internal double OnDemandWorstMilliseconds{get;private set;}internal int Adopted{get;private set;}internal double AdoptedWorstMilliseconds{get;private set;}
    internal Sys4CanonicalDeferredImages963(Sys4PreparedNativeImagePreparation images){this.images=images??throw new ArgumentNullException(nameof(images));}
    internal bool Has(int id,uint key,bool divided)=>pending.ContainsKey((id,key,divided));
    internal Sys4NativeImageRgba Plan(int id,uint key,bool divided,ulong physical)
    {
        var planned=new Planned(this,order.Count,id,key,divided,physical);
        pending.Add((id,key,divided),planned);order.Add(planned);return Sys4NativeImageRgba.Deferred963;
    }
    // Decodes the listed ordinary pictures at once, on workers; Finish adopts them. For what the Title's own menus use.
    internal Action Begin(IEnumerable<int> ids)
    {
        var chosen=ids.Distinct().Select(id=>pending.TryGetValue((id,0u,false),out var p)?p:null).Where(p=>p!=null).Select(p=>p!).ToArray();
        foreach(var p in chosen)Task.Run(()=>{try{_=p.Decoded.Value;}catch(Exception){}}); // Finish reports the same error
        return ()=>{foreach(var p in chosen)if(!p.Adopted)Adopt(p);};
    }
    // Without a start script a restored session prepares each picture at its command only, but for the few large ones below.
    internal void Attach(Sys4Vm vm,Sys4Script? gameStart)
    {
        newGame=gameStart;
        // Raised once per instruction, before it executes. Reading the two operands changes nothing.
        vm.ManagedInstruction+=(script,i)=>
        {
            if(i.Opcode is 0x1F9 or 0x249&&i.ArgumentCount==3&&pending.Count!=0)
                Demand(vm.ReadReplayOperand698(i.Argument(0)),Sys4NativeImagePreparation701.PackKey(vm.ReadReplayOperand698(i.Argument(2))),i.Opcode==0x249);
            else if(!ahead&&newGame!=null&&ReferenceEquals(script,newGame))ahead=true;
        };
    }
    internal void Demand(int id,uint key,bool divided)
    {
        if(!pending.TryGetValue((id,key,divided),out var planned))return;
        long began=System.Diagnostics.Stopwatch.GetTimestamp();
        try{Adopt(planned);}catch(Exception e)when(e is not OutOfMemoryException){throw new InvalidOperationException("Picture of a script command cannot be prepared: resource="+id+": "+e.Message,e);}
        OnDemand++;OnDemandWorstMilliseconds=Math.Max(OnDemandWorstMilliseconds,Milliseconds(began));
    }
    private static double Milliseconds(long began)=>(System.Diagnostics.Stopwatch.GetTimestamp()-began)*1000.0/System.Diagnostics.Stopwatch.Frequency;
    private void Adopt(Planned p)
    {
        var (image,pixels)=p.Decoded.Value; // waits when the worker is just decoding it; throws the read or decode error
        images.Adopt963(p.Resource,p.Key,p.Divided,p.Physical,image,pixels);
        p.Adopted=true;pending.Remove((p.Resource,p.Key,p.Divided));buffers.Return(pixels);
        order[p.Index]=null;
    }
    // After a VM pass that left the script waiting, but not for a movie or an authored animation.
    internal void AfterPass(Sys4VmTrace trace)
    {
        if(newGame==null&&trace.StopOpcode==0xC8&&trace.ActiveScriptName=="FIELD.BIN")LargeAhead964();
        if(!ahead||stopped||pending.Count==0)return;
        if(trace.StopOpcode==0xC8?trace.FrameExecutedInstructionCount>0:trace.StopReason==Sys4VmStopReason.Waiting&&trace.StopOpcode is not (0 or 0x20F or 0x21C))Idle();
    }
    internal void Idle()
    {
        long began=System.Diagnostics.Stopwatch.GetTimestamp();
        while(true)
        {
            while(batches.Count<Batches&&Schedule()){}
            if(front==null||at==front.Length){front=null;if(batches.Count==0)return;front=batches.Peek().Items;at=0;}
            var p=front[at];
            if(!p.Adopted)
            {
                if(p.Decoded.IsValueCreated)
                {
                    long one=System.Diagnostics.Stopwatch.GetTimestamp();Adopt(p);Adopted++;AdoptedWorstMilliseconds=Math.Max(AdoptedWorstMilliseconds,Milliseconds(one));
                }
                else if(!batches.Peek().Work.IsCompleted)return; // An undecodable one stays pending for its command.
            }
            if(++at==front.Length)batches.Dequeue();
            if(Milliseconds(began)>=IdleBudgetMilliseconds)return;
        }
    }
    private bool Schedule()
    {
        var items=new List<Planned>();
        for(;next<order.Count&&items.Count<BatchImages;next++)if(order[next] is {} p)items.Add(p);
        if(items.Count==0)return false;
        batches.Enqueue((Task.Run(()=>{foreach(var p in items){if(stopped)return;try{_=p.Decoded.Value;}catch(Exception e)when(e is not OutOfMemoryException){}}}),items.ToArray()));
        return true;
    }
    // 964: a few battle frame sheets have two to three million pixels; one of them alone needs most of a 33 ms frame at its
    // command. In a restored session one worker decodes these from the first Field pass on, on no frame's time. Their command
    // takes the finished pixels and does the upload. If the worker is still at that very picture, the command waits for the
    // rest of this one decode, never longer than if it had decoded it itself. An unreadable file is reported there too.
    internal const long LargePixels964=2000000; // host bound, not a native constant
    private static readonly int[] None964=Array.Empty<int>();
    private Task? large964;private int largeReady964;internal int LargeReady964=>largeReady964;internal bool LargeDone964=>large964?.IsCompleted==true;
    // Ordinary pictures that the same battle script names as literals; set by the owner before the first Field pass.
    internal IReadOnlyCollection<int> BattleLiterals964{get;set;}=None964;
    internal void LargeAhead964()
    {
        if(large964!=null||stopped)return;
        var literals=new HashSet<int>(BattleLiterals964);
        var sheets=order.Where(p=>p!=null&&(p.Divided||literals.Contains(p.Resource))).Select(p=>p!).ToArray();
        large964=Task.Run(()=>
        {
            foreach(var p in sheets)
            {
                if(stopped)return;
                if(p.Adopted||p.Decoded.IsValueCreated)continue;
                try{if(!literals.Contains(p.Resource)&&!images.HasPixels964(p.Resource,LargePixels964))continue;p.Kept964=true;_=p.Decoded.Value;Interlocked.Increment(ref largeReady964);}
                catch(Exception e)when(e is not OutOfMemoryException){}
            }
        });
    }
    // 964: the pictures of a place that the scripts have just chosen, on one worker. Their commands take the finished pixels as
    // above. A new choice forgets what the former one left unused; that is then decoded at its command as before.
    private Task? place964;private int placeNumber964;private Planned[] placed964=Array.Empty<Planned>();
    // 972: units names pictures of which only the ordinary form is wanted (the party menu); the map loads the divided one itself.
    internal int PlaceAhead964(IReadOnlyCollection<int> ids,IReadOnlyCollection<int>? units=null)
    {
        if(stopped)return 0;
        bool Wanted(Planned p)=>ids.Contains(p.Resource)||units!=null&&!p.Divided&&p.Key==0&&units.Contains(p.Resource);
        int number=Interlocked.Increment(ref placeNumber964);
        foreach(var p in placed964)
            if(!p.Adopted&&p.Decoded.IsValueCreated&&!Wanted(p))
                pending[(p.Resource,p.Key,p.Divided)]=order[p.Index]=new Planned(this,p.Index,p.Resource,p.Key,p.Divided,p.Physical);
        var chosen=placed964=order.Where(p=>p!=null&&Wanted(p)).Select(p=>p!).ToArray();
        if(chosen.Length==0)return 0;
        var before=place964;
        place964=Task.Run(()=>
        {
            if(before!=null)Task.WaitAny(before); // one worker; it stops after the picture in work
            foreach(var p in chosen)
            {
                if(stopped||Volatile.Read(ref placeNumber964)!=number)return;
                if(p.Adopted||p.Decoded.IsValueCreated)continue;
                try{p.Kept964=true;_=p.Decoded.Value;}catch(Exception e)when(e is not OutOfMemoryException){}
            }
        });
        return chosen.Length;
    }
    // At most the picture in work is finished; then no worker of this session runs any more.
    internal void Stop()
    {
        stopped=true;foreach(var batch in batches){Task.WaitAny(batch.Work);_=batch.Work.Exception;}
        batches.Clear();front=null;if(large964 is {} large){Task.WaitAny(large);_=large.Exception;}if(place964 is {} place){Task.WaitAny(place);_=place.Exception;}
    }
}
// 963: arrays that one owner uses again for the next picture instead of leaving them to the collector. Lengths are powers of two.
internal sealed class Sys4ImageBuffers963
{
    internal const long MaximumBytes=48L<<20; // host bound of unused arrays
    private sealed class Kept971{internal readonly Stack<byte[]> Arrays=new Stack<byte[]>();internal long Used;}
    private readonly Dictionary<int,Kept971> free=new Dictionary<int,Kept971>();private long held,uses;
    internal long HeldBytes971{get{lock(free)return held;}}internal long NewBytes971{get;private set;} // diagnostics
    // At least length bytes, with the contents of the former use; every caller overwrites the part it uses.
    // 971: a free array of up to four times the length serves as well.
    internal byte[] Rent(int length)
    {
        int size=4096;while(size<length)size=checked(size*2);length=size;
        lock(free)
        {
            for(int fit=length,n=0;n<3&&fit>0;n++,fit*=2)
                if(free.TryGetValue(fit,out var kept)&&kept.Arrays.Count!=0){held-=fit;kept.Used=++uses;return kept.Arrays.Pop();}
            NewBytes971+=length;
        }
        return new byte[length];
    }
    internal void Return(byte[] array)
    {
        lock(free)
        {
            if((array.Length&(array.Length-1))!=0||array.Length>MaximumBytes)return; // Rent gives powers of two only
            if(!free.TryGetValue(array.Length,out var mine))free.Add(array.Length,mine=new Kept971());
            mine.Used=++uses;
            // 971: when full, the length not used for the longest time makes room, so that the lengths in use stay.
            while(held+array.Length>MaximumBytes)
            {
                int oldest=0;foreach(var p in free)if(p.Value.Arrays.Count!=0&&(oldest==0||p.Value.Used<free[oldest].Used))oldest=p.Key;
                free[oldest].Arrays.Pop();held-=oldest;
            }
            mine.Arrays.Push(array);held+=array.Length;
        }
    }
}
internal sealed partial class Sys4PreparedNativeImagePreparation
{
    internal Sys4CanonicalDeferredImages963? Deferred963{get;private set;}
    internal Sys4CanonicalDeferredImages963 EnableDeferral963(){Deferred963??=new Sys4CanonicalDeferredImages963(this);loader.Deferred963=Deferred963;return Deferred963;}
    // The two halves of Prepare: any thread; then the owning thread with the owner, key and exclusion checks.
    internal (Sys4NativeImageRgba Image,byte[] Pixels) Decode963(int sourceId,uint packedKey,Sys4ImageBuffers963 buffers)
    {
        if(ExcludedPixelSource693?.Invoke(sourceId)==true)throw new InvalidOperationException("Quarantined collection source refused before pixel VFS resolution/decode: resource="+sourceId);
        var image=Sys4NativeImageRgba.Decode(vfs.ResolveNumeric(sourceId).ReadAllBytes(),nativeDisplayBits,buffers);
        if(packedKey!=0)Sys4NativeImageRgba.ApplyColorKey963(image.Pixels,checked(image.Width*image.Height*4),packedKey); // this array belongs to this variant alone
        return (image,image.Pixels);
    }
    // The size in the file's own header; reads its first bytes only.
    internal bool HasPixels964(int sourceId,long pixels)
    {
        var entry=vfs.ResolveNumeric(sourceId);var head=new byte[Math.Min(4096,entry.Length)];int read=0;
        using(var file=new System.IO.FileStream(entry.SourcePath,System.IO.FileMode.Open,System.IO.FileAccess.Read,System.IO.FileShare.Read))
        {file.Position=entry.Offset;for(int n;read<head.Length&&(n=file.Read(head,read,head.Length-read))>0;)read+=n;}
        return Kamidori.Legacy.LegacyImageMetadata.TryRead(new ReadOnlySpan<byte>(head,0,read),out var size)&&(long)size.Width*size.Height>=pixels;
    }
    internal void Adopt963(int sourceId,uint packedKey,bool divided,ulong physicalKey,Sys4NativeImageRgba image,byte[] pixels)
    {
        loader.RequirePreparationHost(host);host.RequireInactivePreparation(raster);if(raster.HasPreparedSource(physicalKey))throw new InvalidOperationException("Image preparation requires fresh physical source key.");
        if(ExcludedPixelSource693?.Invoke(sourceId)==true)throw new InvalidOperationException("Quarantined collection source refused before adoption: resource="+sourceId);
        var edge=divided?division:Math.Max(image.Width,image.Height);raster.PrepareSource(physicalKey,image.Width,image.Height,edge,pixels,checked(image.Width*image.Height*4));
        loader.PrepareImage(sourceId,packedKey,divided,image.Width,image.Height,image.SourceSha256,host.PrepareSourcePayload(physicalKey,raster.PreparedSource(physicalKey),edge));
    }
}
}
