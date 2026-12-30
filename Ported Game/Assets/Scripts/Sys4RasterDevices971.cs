#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{
// 971: the thread that makes and ends the owned devices, and one device in reserve for the next load.
// Making a device, giving it the pictures of every load and ending the old one held the picture still. The device has always been created
// for use by several threads, with a hidden window of its own; that window now belongs to this thread, which answers its messages.
// A reserve is begun when the player is asked whether to load. It is a new device like any other: nothing of a running session is in it. It
// only gets source pictures, each under the hash of its file, its colour key and its tile size, which together decide every byte.
// The candidate takes it if its parameters are the same, and a picture only where all of these agree; it makes everything else itself.
// Bounds: one reserve, at most 256 MB of pictures (as many bytes again in video memory), ended after 60 s without use.
internal static partial class Sys4RasterDevices971
{
    internal const long PictureBound=256L<<20;internal const int StepBytes=2<<20,DeadlineMilliseconds=15000;internal static int IdleMilliseconds=60000; // host bounds; the second one is static for its test only
    internal const ulong FirstNativeKey=1UL<<48; // above every key of a session (Sys4HostKeyCursor)
    internal static bool DiagnosticOff971;internal static int Taken,Missed,Made,Ended,Failures;internal static long PictureBytes;internal static double MakeMilliseconds,TakeMilliseconds,EndMilliseconds; // diagnostics
    internal readonly struct Picture:IEquatable<Picture>
    {
        internal readonly int Resource,Edge;internal readonly uint PackedKey; // Edge 0: undivided, one tile of the picture's own size
        internal Picture(int resource,uint packedKey,int edge){Resource=resource;PackedKey=packedKey;Edge=edge;}
        public bool Equals(Picture other)=>Resource==other.Resource&&PackedKey==other.PackedKey&&Edge==other.Edge;
        public override bool Equals(object? other)=>other is Picture p&&Equals(p);public override int GetHashCode()=>unchecked((Resource*397^(int)PackedKey)*397^Edge);
    }
    // One created device. Only one thread uses it at a time: this one until the reserve is taken, then its session's thread.
    internal sealed class Device
    {
        internal IntPtr Context;internal int Result,Stage;
        private readonly Dictionary<(string Sha,uint Key,int Edge,int Width,int Height),Stack<ulong>> pictures=new();private readonly HashSet<Picture> known=new();
        internal bool First(Picture picture)=>known.Add(picture);
        internal void Add(Sys4NativeImageRgba image,uint key,int edge,ulong native)
        {var id=(image.SourceSha256,key,edge,image.Width,image.Height);if(!pictures.TryGetValue(id,out var same))pictures.Add(id,same=new Stack<ulong>());same.Push(native);} // two resources with the same file
        // Each picture once: two sources of a session never share a texture.
        internal bool Take(Sys4NativeImageRgba image,uint key,int edge,out ulong native)
        {native=0;if(!pictures.TryGetValue((image.SourceSha256,key,edge,image.Width,image.Height),out var same)||same.Count==0)return false;native=same.Pop();return true;}
        internal IEnumerable<(ulong Native,long Bytes)> Left974(){foreach(var p in pictures)foreach(var native in p.Value)yield return(native,4L*p.Key.Width*p.Key.Height);} // in the device, not taken by its session
    }
    private sealed class Reserve
    {
        internal readonly Sys4NativeDeviceParameters Parameters;internal readonly int Kind,Vertex;internal readonly object Origin;internal readonly Func<Picture[]> Plan;internal readonly Device Device=new();
        internal readonly ManualResetEventSlim Done=new();internal volatile bool Hurry,Cancelled;internal long Used; // Hurry: only the device, no further picture
        internal Reserve(Sys4NativeDeviceParameters parameters,int kind,int vertex,object origin,Func<Picture[]> plan){Parameters=parameters;Kind=kind;Vertex=vertex;Origin=origin;Plan=plan;Touch();}
        internal void Touch()=>Used=System.Diagnostics.Stopwatch.GetTimestamp();
        internal bool Idle=>(System.Diagnostics.Stopwatch.GetTimestamp()-Used)/(double)System.Diagnostics.Stopwatch.Frequency*1000>=IdleMilliseconds;
        internal bool Same(Sys4NativeDeviceParameters parameters,int kind,int vertex)=>Kind==kind&&Vertex==vertex&&Parameters.Equals(parameters); // 13 words
    }
    private static readonly object gate=new();private static readonly Queue<Action> jobs=new();private static readonly AutoResetEvent work=new(false);
    private static Thread? thread;private static int alive;private static Reserve? reserve;
    [ThreadStatic] private static int handover;
    [DllImport("user32.dll",ExactSpelling=true)] private static extern int PeekMessageW(byte[] message,IntPtr window,uint first,uint last,uint remove);
    [DllImport("user32.dll",ExactSpelling=true)] private static extern IntPtr DispatchMessageW(byte[] message);
    private static void Run()
    {
        var message=new byte[64];
        while(true)
        {
            Action? job=null;lock(gate)if(jobs.Count!=0)job=jobs.Dequeue();
            if(job!=null){try{job();}catch(Exception e){Failure("device-job",e);}continue;}
            // Windows of living devices answer their messages, as they did on the main thread.
            if(alive==0){work.WaitOne();continue;}
            if(!work.WaitOne(20)){for(int n=0;n<64&&PeekMessageW(message,IntPtr.Zero,0,0,1)!=0;n++)DispatchMessageW(message);DropIdle();}
        }
    }
    private static void Post(Action job)
    {
        lock(gate)
        {
            jobs.Enqueue(job);
            if(thread==null){thread=new Thread(Run){IsBackground=true,Name="Raster devices"};thread.Start();}
        }
        work.Set();
    }
    private static void Failure(string part,Exception e){Interlocked.Increment(ref Failures);Sys4HostNotice964.Write("DEVICE971_FAILED part="+part+" reason="+e.GetBaseException().Message);}
    private static void Make(Device device,Sys4NativeDeviceParameters parameters,int kind,int vertex)
    {device.Context=Sys4PreparedTargetRaster.CreateNative971(parameters,kind,vertex,out device.Result,out device.Stage);if(device.Context!=IntPtr.Zero){alive++;Made++;}}
    private static void End(Device device){if(device.Context==IntPtr.Zero)return;var context=device.Context;device.Context=IntPtr.Zero;var watch=System.Diagnostics.Stopwatch.StartNew();try{Sys4PreparedTargetRaster.DestroyNative971(context);}finally{alive--;Ended++;EndMilliseconds=watch.Elapsed.TotalMilliseconds;}}
    // Session's thread. The device of a canonical stack: the reserve, or one made now while this thread waits.
    internal static Device Take(Sys4NativeDeviceParameters parameters,int kind,int vertex)
    {
        var watch=System.Diagnostics.Stopwatch.StartNew();Reserve? ready;lock(gate){ready=reserve;reserve=null;}
        if(ready!=null)
        {
            ready.Hurry=true;if(thread is {} raised)try{raised.Priority=System.Threading.ThreadPriority.Normal;}catch(ThreadStateException){}
            if(ready.Same(parameters,kind,vertex)&&ready.Done.Wait(DeadlineMilliseconds)&&ready.Device.Context!=IntPtr.Zero){Taken++;TakeMilliseconds=watch.Elapsed.TotalMilliseconds;return ready.Device;}
            ready.Cancelled=true;Post(()=>End(ready.Device));
        }
        Missed++;var device=new Device();using var done=new ManualResetEventSlim();
        Post(()=>{try{Make(device,parameters,kind,vertex);}finally{done.Set();}});
        done.Wait();TakeMilliseconds=watch.Elapsed.TotalMilliseconds;return device; // as before, the caller waits as long as the system takes
    }
    // Owner thread, when a load was asked for. Costs time only if it is not used. plan reads immutable scripts or a finished list, on the device thread;
    // the same origin gives the same plan.
    internal static void Prepare(Sys4NativeDeviceParameters parameters,int kind,int vertex,IReadOnlyVfs vfs,object origin,Func<Picture[]> plan)
    {
        if(DiagnosticOff971||vfs is not IReadOnlyVfsConcurrentReads953{ConcurrentReads953:true})return;
        Reserve next;
        lock(gate)
        {
            if(reserve is {} known){if(known.Same(parameters,kind,vertex)&&ReferenceEquals(known.Origin,origin)){known.Touch();return;}known.Cancelled=true;jobs.Enqueue(()=>End(known.Device));}
            reserve=next=new Reserve(parameters,kind,vertex,origin,plan);
        }
        Post(()=>Fill(next,vfs));
    }
    private static void Fill(Reserve r,IReadOnlyVfs vfs)
    {
        var watch=System.Diagnostics.Stopwatch.StartNew();var prior=Thread.CurrentThread.Priority;
        try
        {
            if(r.Cancelled)return;if(!r.Hurry)Thread.CurrentThread.Priority=System.Threading.ThreadPriority.BelowNormal;
            Make(r.Device,r.Parameters,r.Kind,r.Vertex);if(r.Device.Context==IntPtr.Zero)return; // the load makes its own and reports its own error
            long bytes=0,sent=0;ulong native=FirstNativeKey;
            foreach(var p in r.Hurry||r.Cancelled?Array.Empty<Picture>():r.Plan())
            {
                if(r.Hurry||r.Cancelled)break;if(!r.Device.First(p))continue;
                Sys4NativeImageRgba image;try{image=Sys4NativeImageRgba.DecodeKept963(vfs.ResolveNumeric(p.Resource),32);}
                catch(Exception e)when(e is not OutOfMemoryException){continue;} // the load asks for it again and reports it
                int edge=p.Edge==0?Math.Max(image.Width,image.Height):p.Edge;
                if(bytes+image.Pixels.Length>PictureBound)continue;
                var pixels=p.PackedKey==0?image.Pixels:image.WithColorKey(p.PackedKey);
                if(!Sys4PreparedTargetRaster.PrepareNative971(r.Device.Context,native,image.Width,image.Height,edge,pixels))break;
                r.Device.Add(image,p.PackedKey,edge,native++);bytes+=pixels.Length;
                // In small steps: a long transfer would hold up a frame of the running session.
                if(bytes-sent>=StepBytes){sent=bytes;Sys4PreparedTargetRaster.PreloadNative971(r.Device.Context);if(!r.Hurry)Thread.Sleep(1);}
            }
            Sys4PreparedTargetRaster.PreloadNative971(r.Device.Context);PictureBytes=bytes;
        }
        finally{Thread.CurrentThread.Priority=prior;MakeMilliseconds=watch.Elapsed.TotalMilliseconds;r.Touch();r.Done.Set();}
    }
    private static void DropIdle(){Reserve? old=null;lock(gate)if(reserve is {} r&&r.Done.IsSet&&r.Idle){old=r;reserve=null;}if(old!=null)End(old.Device);}
    // While one session replaces another, its old device ends beside the rest of its retirement. In one piece behind the first frames of the new
    // session it held one of them up (158 ms seen), so its pictures go first, in small steps (974), and nobody waits for it before the next
    // retirement. Every other end is waited for at once, and the reserve ends with it, so that no device is left at the end of the process.
    internal readonly struct HandoverScope:IDisposable
    {
        public void Dispose()
        {
            handover--;
        }
    }
    internal static HandoverScope Handover(){JoinEnding974();handover++;return default;}
    private static void Join(ManualResetEventSlim done){if(!done.Wait(DeadlineMilliseconds))throw new TimeoutException("Owned device retirement deadline.");}
    internal static void Retire(IntPtr context,Device? owner=null,IReadOnlyCollection<(ulong Native,long Bytes)>? pictures=null)
    {
        var device=new Device{Context=context};var done=new ManualResetEventSlim();void Last(){try{End(device);}finally{done.Set();}}
        if(handover>0){EndInSteps974(device,owner,pictures,Last);lock(gate)ending974.Add(done);return;}
        Reserve? old;lock(gate){old=reserve;reserve=null;}
        if(old!=null){old.Cancelled=true;Post(()=>End(old.Device));}
        Post(Last);JoinEnding974();Join(done);
    }
    internal static bool Waiting{get{lock(gate)return reserve!=null;}}
}
}
