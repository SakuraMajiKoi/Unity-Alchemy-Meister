#nullable enable
using System;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Kamidori.Runtime
{
// Owned byte-backed transport: pinned legacy research modes plus generic runtime.
// No Unity API or VM ownership mutation in native reader/control continuations.
public sealed class Sys4NativeMovieBridgeProbe
{
    public sealed class ControlReply
    {
        public readonly long PlaybackPass;public readonly int Hresult;
        public readonly double Current,Stop,Rate,WorkerMilliseconds;
        internal readonly Sys4MovieControlTiming? Timing;
        public readonly int? AttenuationBefore,AttenuationAfter,AttenuationRestored;
        public readonly int AudioQueryHresult,AudioRestoreHresult;
        public readonly bool AudioAttempted;
        internal ControlReply(long pass,int hr,double current,double stop,double rate,double milliseconds,
            int? before=null,int? after=null,int? restored=null,int audioQueryHr=0,int audioRestoreHr=0,bool attempted=false,Sys4MovieControlTiming? timing=null)
        {PlaybackPass=pass;Hresult=hr;Current=current;Stop=stop;Rate=rate;WorkerMilliseconds=milliseconds;Timing=timing;
            AttenuationBefore=before;AttenuationAfter=after;AttenuationRestored=restored;AudioQueryHresult=audioQueryHr;AudioRestoreHresult=audioRestoreHr;AudioAttempted=attempted;}
    }
    private readonly object gate=new object();
    private readonly Process process;
    private readonly Sys4PreparedMovieFrames.Identity key;
    private readonly Task readerTask;
    private readonly Task<string> stderr;
    private byte[]? first,latest,firstRendered;
    private readonly byte[][]? observedFrames;
    private readonly long[]? observedSequences,observedTicks;
    private int observedCount;
    private long observedPass;
    private long firstTicks,latestTicks,latestSequence=-1;
    private int phase,clockQueries,runCalls;
    private double current,stop;
    private double firstRenderedWallMilliseconds;
    public double FirstRenderedWallMilliseconds {get{lock(gate)return firstRenderedWallMilliseconds;}}
    private bool retiring,retired,started;
    private Exception? failure;
    private readonly bool controls;
    private readonly bool inlineControlContinuations;
    private long playbackPass=1,nextRequest;
    private bool passChangePending;
    private bool nativeSegmentProtocol;
    private long firstSegment,latestSegment;
    private readonly Dictionary<long,TaskCompletionSource<ControlReply>> requests=new();
    public long PlaybackPass {get{lock(gate)return playbackPass;}}
    internal long LatestNativeSegmentEpoch {get{lock(gate)return latestSegment;}}
    public const string KnownOrdinaryFixtureSha256="426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11";
    private Sys4NativeMovieBridgeProbe(string executable,Sys4PreparedMovieFrames.Identity identity,byte[] bytes,bool controls,bool runtime=false,bool systemClock=false,int observeFrames=0)
    {
        key=identity;this.controls=controls;inlineControlContinuations=runtime;
        if(observeFrames!=0){observedFrames=new byte[observeFrames][];observedSequences=new long[observeFrames];observedTicks=new long[observeFrames];}
        var mode=runtime?(systemClock?"--bridge-runtime-system":"--bridge-runtime"):controls?"--bridge-controls":"--bridge";
        var info=new ProcessStartInfo {FileName=executable,Arguments=$"{mode} {key.Width} {key.Height} {key.SurfaceGeneration}",UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true};
        process=Kamidori.Scripting.Sys4OwnedProcessStart.Start(info)??throw new InvalidOperationException("Native bridge did not start.");
        stderr=process.StandardError.ReadToEndAsync();
        // Pipe reads are blocking for the worker lifetime. A dedicated reader
        // must not consume the thread-pool slots needed by parallel preparation
        // and control completions (Unity Mono otherwise starves those tasks).
        readerTask=Task.Factory.StartNew(ReadLoop,CancellationToken.None,TaskCreationOptions.LongRunning,TaskScheduler.Default);
        try
        {
            using var writer=new BinaryWriter(process.StandardInput.BaseStream,System.Text.Encoding.UTF8,true);
            writer.Write(bytes.Length);writer.Write(bytes);writer.Flush();
        }
        catch
        {
            if(!process.HasExited)process.Kill();process.WaitForExit(5000);process.Dispose();throw;
        }
    }
    public static Task<Sys4NativeMovieBridgeProbe> PrepareAsync(string executable,Sys4PreparedMovieFrames.Identity key,byte[] source,CancellationToken cancellation,bool controls=false)
    {
        return PrepareCore(executable,key,source,cancellation,controls,false,false);
    }
    public static Task<Sys4NativeMovieBridgeProbe> PrepareRuntimeAsync(string executable,
        Sys4PreparedMovieFrames.Identity key,byte[] source,CancellationToken cancellation,bool systemClock=false)
        => PrepareCore(executable,key,source,cancellation,true,true,systemClock);
    //Bounded diagnostic observer retains already immutable reader packets.
    //Normal transport has no history allocation/copy or cadence change.
    internal static Task<Sys4NativeMovieBridgeProbe> PrepareObservedAsync(string executable,
        Sys4PreparedMovieFrames.Identity key,byte[] source,CancellationToken cancellation,bool runtime,int maximumFrames)
    {
        if(maximumFrames<=0||maximumFrames>32||key.PayloadSha256!=KnownOrdinaryFixtureSha256)
            throw new ArgumentException("Explicit bounded approved ordinary rendered-frame observation required.");
        return PrepareCore(executable,key,source,cancellation,true,runtime,false,maximumFrames);
    }
    private static Task<Sys4NativeMovieBridgeProbe> PrepareCore(string executable,
        Sys4PreparedMovieFrames.Identity key,byte[] source,CancellationToken cancellation,
        bool controls,bool runtime,bool systemClock,int observeFrames=0)
    {
        cancellation.ThrowIfCancellationRequested();var bytes=(byte[])source.Clone();
        return Task.Run(async ()=>
        {
            using(var hash=SHA256.Create())
                if(BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-",string.Empty)!=key.PayloadSha256||(!runtime&&key.PayloadSha256!=KnownOrdinaryFixtureSha256)||key.SurfaceGeneration<=0)
                    throw new InvalidOperationException("Native research bridge requires approved source and positive generation.");
            cancellation.ThrowIfCancellationRequested();
            var value=new Sys4NativeMovieBridgeProbe(executable,key,bytes,controls,runtime,systemClock,observeFrames);
            try
            {
                var watch=Stopwatch.StartNew();
                while(watch.ElapsedMilliseconds<10000)
                {
                    cancellation.ThrowIfCancellationRequested();
                    lock(value.gate){value.ThrowFailure();if(value.first!=null)return value;}
                    await Task.Delay(1,cancellation).ConfigureAwait(false);
                }
                throw new TimeoutException("Native bridge preparation timed out.");
            }
            catch{await value.RetireAsync().ConfigureAwait(false);throw;}
        });
    }
    private void ReadLoop()
    {
        try
        {
            using var input=new BinaryReader(process.StandardOutput.BaseStream);
            var magic=input.ReadUInt32();var splitTiming=controls&&magic==0x35424D4Bu;var segments=controls&&(magic==0x34424D4Bu||splitTiming);
            var wallTime=controls&&(magic==0x33424D4Bu||splitTiming||segments&&inlineControlContinuations);
            if(!wallTime&&!segments&&magic!=(controls?0x32424D4Bu:0x31424D4Bu))throw new InvalidDataException("Native research protocol differs.");
            lock(gate)nativeSegmentProtocol=segments;
            while(true)
            {
                var kind=input.ReadUInt32();var generation=input.ReadInt64();
                if(generation!=key.SurfaceGeneration)throw new InvalidDataException("Native frame generation differs.");
                if(kind==1||kind==2)
                {
                    var pass=controls?input.ReadInt64():1;
                    var segment=segments?input.ReadInt64():0;
                    if(segment<0)throw new InvalidDataException("Native segment epoch invalid.");
                    var sequence=input.ReadInt64();var ticks=input.ReadInt64();
                    var wall=wallTime?input.ReadDouble():0;
                    if(double.IsNaN(wall)||double.IsInfinity(wall)||wall<0)throw new InvalidDataException("Native callback wall time invalid.");
                    var length=input.ReadInt32();
                    if(length!=checked(key.Width*key.Height*4))throw new InvalidDataException("Native frame length differs.");
                    var pixels=input.ReadBytes(length);if(pixels.Length!=length)throw new EndOfStreamException();
                    lock(gate)
                    {
                        if(pass<playbackPass)continue;
                        if(pass!=playbackPass)throw new InvalidDataException("Unexpected native playback pass.");
                        if(kind==1){if(first!=null||sequence!=0)throw new InvalidDataException("Duplicate native readiness.");first=pixels;firstTicks=ticks;firstSegment=segment;}
                        else
                        {
                            if(first==null||sequence!=latestSequence+1||latestSequence>=0&&
                                (segment<latestSegment||segment==latestSegment&&ticks<latestTicks))throw new InvalidDataException("Native callback order differs.");
                            if(sequence==0&&pass==1&&segment==firstSegment)for(var i=0;i<pixels.Length;i++)if(pixels[i]!=first[i])throw new InvalidDataException("First native callback differs from preroll.");
                            if(sequence==0){firstRendered=pixels;firstRenderedWallMilliseconds=wall;}
                            latest=pixels;latestSequence=sequence;latestTicks=ticks;latestSegment=segment;
                            if(observedFrames!=null)
                            {
                                if(observedPass!=pass){Array.Clear(observedFrames,0,observedFrames.Length);observedPass=pass;observedCount=0;}
                                if(observedCount==observedFrames.Length)throw new InvalidDataException("Native rendered observation exceeds explicit frame budget.");
                                observedFrames[observedCount]=pixels;observedSequences![observedCount]=sequence;observedTicks![observedCount]=ticks;observedCount++;
                            }
                        }
                    }
                }
                else if(kind==3)
                {
                    var pass=controls?input.ReadInt64():1;
                    var p=input.ReadInt32();var c=input.ReadDouble();var s=input.ReadDouble();var q=input.ReadInt32();
                    lock(gate){if(pass==playbackPass){phase=p;current=c;stop=s;clockQueries=q;}}
                }
                else if((kind==5||kind==6)&&controls)
                {
                    var id=input.ReadInt64();var pass=input.ReadInt64();var command=input.ReadInt32();var hr=input.ReadInt32();
                    var currentHr=input.ReadInt32();var stopHr=input.ReadInt32();var rateHr=input.ReadInt32();
                    var c=input.ReadDouble();var s=input.ReadDouble();var r=input.ReadDouble();var milliseconds=input.ReadDouble();
                    var timing=Sys4MovieControlTiming.Read(input,splitTiming);
                    int? before=null,after=null,restored=null;var audioQueryHr=0;var audioRestoreHr=0;var attempted=false;
                    if(kind==6){audioQueryHr=input.ReadInt32();audioRestoreHr=input.ReadInt32();before=input.ReadInt32();after=input.ReadInt32();restored=input.ReadInt32();attempted=input.ReadInt32()!=0;}
                    if(kind==6&&!attempted&&(command==8||audioQueryHr==unchecked((int)0x80004001))){before=after=restored=null;}
                    TaskCompletionSource<ControlReply> completion;
                    Exception? completionError=null;var canceled=false;
                    lock(gate)
                    {
                        if(!requests.TryGetValue(id,out completion!))throw new InvalidDataException("Unexpected native control reply.");
                        requests.Remove(id);if(command==5||command==7)passChangePending=false;
                        if(retiring)canceled=true;
                        else if(pass!=playbackPass)completionError=new InvalidOperationException("Native control reply belongs to old playback pass.");
                        else if(currentHr<0||stopHr<0||rateHr<0)completionError=new InvalidOperationException("Native completed query failed.");
                        else
                        {
                            // Correlated completed queries supersede old-pass
                            // position snapshots before a reset lease is reused.
                            if(command is not (12 or 13 or 14)){current=c;stop=s;}
                            else if(command==14)stop=s;
                        }
                    }
                    // Runtime backend-only chains continue on this owned reader
                    // without a thread-pool/frame hop. Never invoke under gate.
                    if(canceled)completion.TrySetCanceled();
                    else if(completionError!=null)completion.TrySetException(completionError);
                    else completion.TrySetResult(new ControlReply(pass,hr,c,s,r,milliseconds,before,after,restored,audioQueryHr,audioRestoreHr,attempted,timing));
                }
                else if(kind==4){var calls=input.ReadInt32();lock(gate){runCalls=calls;retired=true;requests.Clear();}break;}
                else throw new InvalidDataException("Unknown native record.");
            }
        }
        catch(Exception error)
        {
            TaskCompletionSource<ControlReply>[] pending;
            lock(gate){failure=error;pending=new TaskCompletionSource<ControlReply>[requests.Count];requests.Values.CopyTo(pending,0);requests.Clear();}
            foreach(var request in pending)request.TrySetException(error);
        }
    }
    private void ThrowFailure(){if(failure!=null)throw new InvalidOperationException("Native bridge failed.",failure);}
    public (int Phase,double Current,double Stop,int ClockQueries,long Callbacks,int RunCalls) Snapshot()
    {lock(gate){ThrowFailure();return (phase,current,stop,clockQueries,latestSequence+1,runCalls);}}
    public bool CopyPreroll(Sys4PreparedMovieFrames.Identity currentKey,byte[] output,out long ticks)=>Copy(currentKey,output,true,out _,out ticks);
    public bool CopyLatest(Sys4PreparedMovieFrames.Identity currentKey,byte[] output,out long sequence,out long ticks)=>Copy(currentKey,output,false,out sequence,out ticks);
    public bool CopyPlaybackPass(Sys4PreparedMovieFrames.Identity currentKey,long pass,byte[] output,bool preroll,out long sequence,out long ticks)
    {
        lock(gate){sequence=-1;ticks=0;if(pass!=playbackPass)return false;return Copy(currentKey,output,preroll,out sequence,out ticks);}
    }
    public bool CopyFirstRenderedPass(Sys4PreparedMovieFrames.Identity currentKey,long pass,byte[] output)
    {
        lock(gate){if(!key.Equals(currentKey))throw new InvalidOperationException("Native first callback source is stale.");
            if(output.Length!=checked(key.Width*key.Height*4))throw new ArgumentException("Native first callback length differs.");
            ThrowFailure();if(retiring||pass!=playbackPass||firstRendered==null)return false;Buffer.BlockCopy(firstRendered,0,output,0,output.Length);return true;}
    }
    internal bool CopyObservedRenderedPass(Sys4PreparedMovieFrames.Identity currentKey,long pass,int index,byte[] output,out long sequence,out long ticks)
    {
        lock(gate)
        {
            sequence=-1;ticks=0;ThrowFailure();
            if(!key.Equals(currentKey)||output.Length!=checked(key.Width*key.Height*4))throw new ArgumentException("Observed native source/buffer differs.");
            if(observedFrames==null||retiring||pass!=playbackPass||pass!=observedPass||index<0||index>=observedCount)return false;
            Buffer.BlockCopy(observedFrames[index],0,output,0,output.Length);sequence=observedSequences![index];ticks=observedTicks![index];return true;
        }
    }
    // Research commands: Query0,Rate2,Start3,Stop4,EOFRestart5,PrepareReposition7,
    // stopped/muted attenuation experiment8 and attenuation query9.
    // Kind7 adds preparation Stop/Seek/Pause and is not native opcode 0x245.
    public Task<ControlReply> ControlAsync(Sys4PreparedMovieFrames.Identity currentKey,int kind,int operand=0)
        =>ControlCore(currentKey,kind,operand,null);

    internal Task<ControlReply> SeekNativeSecondsAsync(Sys4PreparedMovieFrames.Identity currentKey,double seconds)
    {
        if(double.IsNaN(seconds)||double.IsInfinity(seconds))
            throw new NotSupportedException("Nonfinite native seek requires separate backend recovery.");
        return ControlCore(currentKey,12,0,seconds);
    }
    internal Task<ControlReply> RunNativeAsync(Sys4PreparedMovieFrames.Identity currentKey,int flags)
        =>ControlCore(currentKey,13,flags,null);
    internal bool SupportsNativeSegmentControls {get{lock(gate){ThrowFailure();return nativeSegmentProtocol;}}}
    internal async Task<double> QueryNativeStopSecondsAsync(Sys4PreparedMovieFrames.Identity currentKey)
        =>(await ControlCore(currentKey,14,0,null).ConfigureAwait(false)).Stop;

    private Task<ControlReply> ControlCore(Sys4PreparedMovieFrames.Identity currentKey,int kind,int operand,double? seconds)
    {
        lock(gate)
        {
            ThrowFailure();
            if(!controls||!key.Equals(currentKey)||retiring||passChangePending||requests.Count>=64)throw new InvalidOperationException("Native control owner is stale, unavailable or changing pass.");
            if(kind!=0&&kind!=2&&kind!=3&&kind!=4&&kind!=5&&kind!=7&&kind!=8&&kind!=9&&kind!=11&&kind!=12&&kind!=13&&kind!=14)throw new ArgumentOutOfRangeException(nameof(kind));
            if((kind==12)!=seconds.HasValue)throw new ArgumentException("Native double seek payload differs from command.");
            if(kind is >=12 and <=14&&!nativeSegmentProtocol)throw new NotSupportedException("Native commands require KMB4 segment-aware backend.");
            if(kind==3&&(first==null||started))throw new InvalidOperationException("Native pass is unprepared or already started.");
            if(kind==13&&first==null)throw new InvalidOperationException("Native graph Run requires retained preparation.");
            if(kind==5&&phase!=4)throw new InvalidOperationException("Native EOF restart requires completed pass.");
            var id=++nextRequest;var completion=new TaskCompletionSource<ControlReply>(inlineControlContinuations?
                TaskCreationOptions.None:TaskCreationOptions.RunContinuationsAsynchronously);requests.Add(id,completion);
            if(kind==5||kind==7){playbackPass=checked(playbackPass+1);first=null;latest=null;firstRendered=null;firstRenderedWallMilliseconds=0;latestSequence=-1;firstTicks=latestTicks=0;firstSegment=latestSegment=0;passChangePending=true;started=kind==5;}
            if(kind==3||kind==13)started=true;
            try{using var writer=new BinaryWriter(process.StandardInput.BaseStream,System.Text.Encoding.UTF8,true);
                writer.Write((byte)3);writer.Write(kind);writer.Write(operand);writer.Write(key.SurfaceGeneration);writer.Write(id);
                if(seconds.HasValue)writer.Write(seconds.Value);writer.Flush();}
            catch(Exception error){failure=error;requests.Remove(id);completion.TrySetException(error);}
            return completion.Task;
        }
    }
    private bool Copy(Sys4PreparedMovieFrames.Identity currentKey,byte[] output,bool preroll,out long sequence,out long ticks)
    {
        lock(gate)
        {
            if(!key.Equals(currentKey))throw new InvalidOperationException("Native movie source/surface generation is stale.");
            if(output.Length!=checked(key.Width*key.Height*4))throw new ArgumentException("Native target length differs.");
            ThrowFailure();sequence=preroll?-1:latestSequence;ticks=preroll?firstTicks:latestTicks;
            var pixels=preroll?first:latest;if(retiring||pixels==null)return false;
            Buffer.BlockCopy(pixels,0,output,0,output.Length);return true;
        }
    }
    public void Start(Sys4PreparedMovieFrames.Identity currentKey)
    {
        if(controls){_ = ControlAsync(currentKey,3);return;}
        lock(gate)
        {
            if(!key.Equals(currentKey)||retiring||first==null||started)throw new InvalidOperationException("Native start owner is stale, unprepared or already started.");
            ThrowFailure();process.StandardInput.BaseStream.WriteByte(1);process.StandardInput.BaseStream.Flush();started=true;
        }
    }
    // Correlated completed Run, including negative HRESULT. No host mutation
    // from this continuation. Legacy KMB1 has no completed reply ABI.
    public async Task<int> StartCompletedAsync(Sys4PreparedMovieFrames.Identity currentKey,int flags)
    {
        if(!controls)throw new InvalidOperationException("Completed Run requires KMB2 control replies.");
        var reply=await ControlAsync(currentKey,3,flags).ConfigureAwait(false);
        return reply.Hresult;
    }
    public Task RetireAsync()
    {
        TaskCompletionSource<ControlReply>[] pending;
        lock(gate)
        {
            if(retiring)throw new InvalidOperationException("Native retirement already requested.");retiring=true;
            pending=new TaskCompletionSource<ControlReply>[requests.Count];requests.Values.CopyTo(pending,0);
        }
        foreach(var request in pending)request.TrySetCanceled();
        return Task.Run(async ()=>
        {
            try
            {
                if(!process.HasExited){process.StandardInput.BaseStream.WriteByte(2);process.StandardInput.BaseStream.Flush();}
                process.StandardInput.Close();
                var deadline=Stopwatch.StartNew();
                while(!process.HasExited)
                {
                    if(deadline.ElapsedMilliseconds>=10000){process.Kill();throw new TimeoutException("Owned native bridge retirement timed out.");}
                    await Task.Delay(1).ConfigureAwait(false);
                }
                await readerTask.ConfigureAwait(false);var error=await stderr.ConfigureAwait(false);
                lock(gate){if(failure!=null)throw new InvalidOperationException("Native retirement failed: "+error,failure);if(!retired||process.ExitCode!=0)throw new InvalidOperationException("Native retirement failed: "+error);first=null;latest=null;firstRendered=null;}
            }
            finally{lock(gate){first=null;latest=null;firstRendered=null;if(observedFrames!=null)Array.Clear(observedFrames,0,observedFrames.Length);observedCount=0;}process.Dispose();}
        });
    }
}
}
