#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Kamidori.Scripting
{
// Voices (968). The first buffer of a voice costs about 0.1 s here, because the codec is a process of its own; the original decodes
// it inside the play command. So the codec calls of a whole voice are recorded on a worker, ahead of its command where it is
// foreseen, and the live decoder replays them through the ordinary checked ReplayCodec: every call and its input is compared, and a
// call that was not recorded (a looped voice starts again) goes on with a new worker that repeats the calls so far. A load may begin
// as soon as the first buffer is recorded; the rest follows much faster than it is heard. Calls, results and bytes are those of an
// unprepared voice. Nothing is started, stopped or skipped here.
internal sealed partial class Sys4NativeOggPreparedStreams
{
    internal const int VoiceWork968=2;internal const long KeptVoiceBytes968=48L<<20; // host bounds
    private const int LongestRecording968=4*240; // quarters of half a second; the rest of a longer voice is decoded live
    private sealed class Kept968{internal readonly TaskCompletionSource<Transcript?> Ready=new TaskCompletionSource<Transcript?>(TaskCreationOptions.RunContinuationsAsynchronously);internal Task Work=null!;internal long Used,Bytes;}
    private readonly Dictionary<int,Kept968> kept968=new Dictionary<int,Kept968>();private readonly HashSet<int> refused968=new HashSet<int>();
    private readonly List<int> wanted968=new List<int>();private int running968;private long uses968;private readonly List<Task> loose968=new List<Task>();
    private Func<int,Sys4NativePcmResource>? readVoice968;private Sys4NativeDirectSoundBank? voiceBank968;
    internal int Direct968{get;private set;}internal int Replayed968{get;private set;}internal int Unforeseen968{get;private set;}internal int Waits968{get;private set;}internal double WaitWorst968{get;private set;}
    internal long VoiceBytes968{get{lock(gate)return kept968.Values.Sum(k=>k.Bytes);}}
    internal bool VoicesIdle968{get{lock(gate)return running968==0&&wanted968.Count==0;}}
    internal void AttachVoices968(Func<int,Sys4NativePcmResource> read,Sys4NativeDirectSoundBank bank){readVoice968=read;voiceBank968=bank;}

    // The voices that can follow now, the next one first. It replaces what an earlier call still had to do.
    // now: the voice that a command is about to load (0: none). If it was not foreseen it starts before the others, not beside two of them.
    internal void WantVoices968(IEnumerable<int> ids,int now=0)
    {
        lock(gate)
        {
            if(disposed)return;wanted968.Clear();
            if(now!=0&&!kept968.ContainsKey(now)&&!refused968.Contains(now)&&readVoice968!=null){Keep968(now);Unforeseen968++;}
            foreach(int id in ids)
                if(kept968.TryGetValue(id,out var known))known.Used=++uses968;else if(!refused968.Contains(id)&&!wanted968.Contains(id))wanted968.Add(id);
            while(running968<VoiceWork968&&wanted968.Count>0)Keep968(wanted968[0]);
        }
    }
    // Under the gate.
    private Kept968 Keep968(int id)
    {
        var kept=new Kept968{Used=++uses968};wanted968.Remove(id);running968++;kept968.Add(id,kept);kept.Work=Sys4WorkerStart972.Run(()=>RecordVoice968(id,kept));return kept;
    }
    private void RecordVoice968(int id,Kept968 kept)
    {
        Transcript? made=null;Sys4NativeOggCodecWorker? worker=null;
        try
        {
            var resource=readVoice968!(id);if(IsWave964(resource))return; // a replacement from a mod has its own fast decoder
            Interlocked.Increment(ref DiagnosticRecords);worker=fresh();made=new Transcript{Worker=worker,InitialPrecision=worker.ReadKnownPrecision(),Name=resource.LogicalId,Kept=true};
            PlayVoice968(resource,new RecordingCodec(made),voiceBank968!,()=>kept.Ready.TrySetResult(made),null,()=>{lock(gate)return disposed;});
        }
        catch(Exception e)
        {
            // Before the first buffer: the live command decides the outcome with its ordinary code. Later: it goes on with its own worker.
            Sys4HostNotice964.Write("VOICE968_AHEAD_DISCARDED id="+id+" reason="+e.GetType().Name+": "+e.Message);
        }
        finally
        {
            made?.Complete968();
            try{worker?.Discard();if(made!=null)made.Worker=null!;}
            finally
            {
                bool usable=!kept.Ready.TrySetResult(null);
                lock(gate)
                {
                    running968--;if(!usable){refused968.Add(id);kept968.Remove(id);}else kept.Bytes=made!.Bytes968;
                    long bytes=kept968.Values.Sum(k=>k.Bytes);
                    foreach(var old in kept968.Where(k=>k.Key!=id&&k.Value.Bytes>0).OrderBy(k=>k.Value.Used).ToArray())
                    {if(bytes<=KeptVoiceBytes968)break;bytes-=old.Value.Bytes;kept968.Remove(old.Key);}
                    if(!disposed&&wanted968.Count>0&&running968<VoiceWork968)Keep968(wanted968[0]);
                }
            }
        }
    }
    // A voice from its load to its end on a buffer in memory: the start on the game thread's precision, the rest on that of the sound worker.
    internal static void PlayVoice968(Sys4NativePcmResource resource,ISys4NativeOggDecodeCodec codec,Sys4NativeDirectSoundBank bank,Action? started,Action<byte[]>? heard,Func<bool>? stop)
    {
        var cursor=new Sys4NativeResourceCursor(resource.CopyFresh(),0,()=>{});if(cursor.ReadKnownHeader()!=0x5367674fu)throw new NotSupportedException("Prepared voice is not an OggS resource.");
        bool refilling=false;var decoder=Sys4NativeOggSoundFactory.CreateOggDecoder(codec,()=>resource.Length,bank,null,()=>refilling);
        if(!(decoder.Initialize(cursor) is Sys4NativeOggPcmFormat format))throw new NotSupportedException("Prepared voice initialization failed.");
        int bytes=unchecked((int)((format.AverageBytesPerSecond&0x3fffffffu)<<1));var owner=new MemoryPlayback(bytes);var playback=new Sys4NativeSoundBufferPlayback(owner,bytes);
        owner.Stream=new Sys4NativeSoundStreamRefill(owner,decoder,playback,format.Bits);
        if(playback.Start(0)!=1)throw new NotSupportedException("Prepared voice start failed.");
        started?.Invoke();heard?.Invoke(owner.Buffer);refilling=true;
        for(int quarter=0;playback.Playing2460!=0&&quarter<LongestRecording968&&stop?.Invoke()!=true;quarter++){owner.Stream.Refill(quarter%4);heard?.Invoke(owner.Buffer);}
    }
    // The codec of a voice that is loaded now. It waits only for the first buffer, which takes no longer than decoding it here.
    internal ISys4NativeOggDecodeCodec CreateVoice968(int id)
    {
        Kept968? kept;
        lock(gate)
        {
            if(disposed)throw new ObjectDisposedException(nameof(Sys4NativeOggPreparedStreams));
            if(!kept968.TryGetValue(id,out kept)&&readVoice968!=null&&!refused968.Contains(id)){kept=Keep968(id);Unforeseen968++;}
            if(kept!=null)kept.Used=++uses968;
        }
        if(kept!=null)
        {
            if(!kept.Ready.Task.IsCompleted)
            {
                long began=System.Diagnostics.Stopwatch.GetTimestamp();bool ready=kept.Ready.Task.Wait(60000);Waits968++;
                WaitWorst968=Math.Max(WaitWorst968,(System.Diagnostics.Stopwatch.GetTimestamp()-began)*1000.0/System.Diagnostics.Stopwatch.Frequency);
                if(!ready)throw new TimeoutException("Voice "+id+" was not decoded.");
            }
            if(kept.Ready.Task.Result is {} made){Replayed968++;return new ReplayCodec(this,new List<Transcript>{made});}
        }
        Direct968++;return fresh();
    }
    // Ending a codec process takes some milliseconds, so the one of a replaced voice ends on a worker. Its failure stays one at retirement.
    internal void Retire968(IDisposable codec)
    {
        lock(gate)if(!disposed){loose968.RemoveAll(t=>t.Status==TaskStatus.RanToCompletion);loose968.Add(Sys4WorkerStart972.Run(codec.Dispose));return;}
        codec.Dispose();
    }
    private void RetireKept968()
    {
        Task[] work;lock(gate){wanted968.Clear();work=kept968.Values.Select(k=>k.Work).Concat(loose968).ToArray();}
        if(!Task.WaitAll(work,retirementDeadlineMilliseconds))throw new TimeoutException("Prepared voice retirement deadline.");
        lock(gate)kept968.Clear();
    }
}
}
