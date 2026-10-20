using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class AudioStall554Tests
{
    private const double ObservedOutlierMs=1372.5894; //553Ffailed active pass, not a native constant.
    private const string WorkerSha="E09309C56D34C91C454FAE988559CE840792CE21934446E330CF24AE98D74F0B";
    private sealed class Memory : ISys4NativeSoundBufferPlayback,ISys4NativeSoundStreamBuffer
    {
        internal readonly byte[] Buffer;internal Sys4NativeSoundStreamRefill Stream=null!;internal ISys4NativeSoundStreamDecoder Decoder=null!;
        internal Memory(int count){Buffer=new byte[count];}
        public int StopBuffer()=>0;public int SetPositionZero()=>0;public int PlayLoopingBuffer()=>0;public int RestoreBuffer()=>0;public int Restore()=>0;
        public void RewindDecoder()=>Decoder.Rewind();public int Refill(int n,Sys4NativeSoundBufferPlayback p)=>Stream.Refill(n);
        public void ReportFailure(int h)=>throw new InvalidOperationException("Memory buffer failure "+h);
        public int Lock(int at,int count,out Sys4NativeSoundBufferLock regions){regions=new Sys4NativeSoundBufferLock(Buffer,at,count,0);return 0;}
        public int Unlock(Sys4NativeSoundBufferLock regions)=>0;
    }
    private sealed record Sample(string Operation,double WallMs,double ManagedProcessCpuMs,long Exchanges,double ExchangeMs,string OperationCounts,int Gc0);
    private static Sample Measure(string operation,Action action)
    {
        var beforeCount=Sys4NativeOggCodecWorker.ExchangeCount;var ticks=Sys4NativeOggCodecWorker.ExchangeTicks;var counts=(long[])Sys4NativeOggCodecWorker.OperationCount.Clone();
        var cpu=Process.GetCurrentProcess().TotalProcessorTime;var gc=GC.CollectionCount(0);var time=Stopwatch.StartNew();action();time.Stop();
        return new Sample(operation,time.Elapsed.TotalMilliseconds,(Process.GetCurrentProcess().TotalProcessorTime-cpu).TotalMilliseconds,Sys4NativeOggCodecWorker.ExchangeCount-beforeCount,
            (Sys4NativeOggCodecWorker.ExchangeTicks-ticks)*1000.0/Stopwatch.Frequency,string.Join(";",Enumerable.Range(0,64).Where(n=>Sys4NativeOggCodecWorker.OperationCount[n]!=counts[n]).Select(n=>n+":"+(Sys4NativeOggCodecWorker.OperationCount[n]-counts[n]))),GC.CollectionCount(0)-gc);
    }
    internal static void Run(string root,string output,bool heartbeat)
    {
        Directory.CreateDirectory(output);var all=Stopwatch.StartNew();var samples=new List<Sample>();var diagnostics=new List<string>();
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var settings=vfs.ReadAllBytes("SYS4INI.BIN");var artifacts=Path.Combine(root,"Tools/Artifacts/CombatC3Animated");
        var worker=Path.Combine(artifacts,"OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe");var dll=Path.Combine(artifacts,"ManagedOgg384Final/x86/ogg_codec_candidate382.dll");
        var sourceHashes=new List<object>();
        if(!heartbeat){
            var catalog=new Sys4NativeVfsPcmCatalog(vfs);var table=new Sys4NativePcmInitialMusicTables(Sys4IndexReader.ReadNativeMusic(settings).PcmBackendWords);var temporary=0;
            var resource=(Sys4NativePcmResource)catalog.Resolve(null,table.ReadFlatWord(14-2),ref temporary); //last BGM before failed pass: authored music14.
            if(resource.LogicalId!="BGM014.OGG")throw new InvalidOperationException("Expected exact failed-prefix music identity");
            sourceHashes.Add(new{resource.SourceId,resource.LogicalId,sha256=Convert.ToHexString(SHA256.HashData(resource.SharedBytes)).ToLowerInvariant()});
            foreach(var bits in new[]{24,53}){
                var protocol=new Sys4NativeSoundBankProtocol((_,_)=>{},(_,_)=>{},(_,_)=>0);
                using var bank=new Sys4NativeDirectSoundBank(protocol,_=>{}){DiagnosticMute=true,MainThreadPrecision=bits==24?Sys4NativePcmPrecision.Single24:Sys4NativePcmPrecision.Double53};
                var codec=Sys4NativeOggCodecWorker.Start(worker,WorkerSha,dll,bits,diagnostics.Add);
                var decoder=Sys4NativeOggSoundFactory.CreateOggDecoder(codec,()=>resource.Length,bank);
                try{
                    var cursor=new Sys4NativeResourceCursor(resource.CopyFresh(),0,()=>{});if(cursor.ReadKnownHeader()!=0x5367674fu)throw new InvalidOperationException("Not OggS");
                    var format=decoder.Initialize(cursor) as Sys4NativeOggPcmFormat??throw new InvalidOperationException("No PCM format");
                    var ringBytes=unchecked((int)((format.AverageBytesPerSecond&0x3fffffffu)<<1));var memory=new Memory(ringBytes){Decoder=(ISys4NativeSoundStreamDecoder)decoder};
                    var playback=new Sys4NativeSoundBufferPlayback(memory,ringBytes);memory.Stream=new Sys4NativeSoundStreamRefill(memory,decoder,playback,format.Bits);
                    samples.Add(Measure("memory"+bits+":StartLoop1",()=>{if(playback.Start(1)!=1)throw new InvalidOperationException("Start failure");}));
                    for(var n=0;n<48;n++){if(all.Elapsed.TotalSeconds>90)throw new TimeoutException("Owned memory fixture90second deadline");var slot=n%4;samples.Add(Measure("memory"+bits+":refill"+n,()=>memory.Stream.Refill(slot)));}
                    sourceHashes.Add(new{bits,ringBytes,finalBufferSha256=Convert.ToHexString(SHA256.HashData(memory.Buffer)).ToLowerInvariant()});
                }finally{decoder.Destroy();}
            }
        }else{
            using var sound=new NativeStartupSound(vfs,settings,worker,WorkerSha,dll);
            if(sound.BootResult!=1||!sound.Bank.DiagnosticMute)throw new InvalidOperationException("Owned Sound mute/boot not proven");
            samples.Add(Measure("muted:StartBgm14",()=>sound.Pcm.Start(14,1)));
            for(var n=0;n<600;n++){
                if(all.Elapsed.TotalSeconds>45)throw new TimeoutException("Owned heartbeat45second deadline");
                var play=n%8==0;samples.Add(Measure("heartbeat"+n,()=>{sound.Pcm.IsPlaying();if(play){if(sound.Se.Load(2,13380)!=1||sound.Se.Start(2,0)!=1)throw new InvalidOperationException("SE020 load/start failure");}}));
                if(sound.Bank.WorkerFailure!=null)throw new InvalidOperationException("Sound worker failed",sound.Bank.WorkerFailure);
                Thread.Sleep(16); //fixture notification opportunity, not authored pacing or a native timing oracle.
            }
        }
        var result=new{status="COMPLETED_FOCUSED_PROFILE",fixture=heartbeat?"muted-Sound-SE-heartbeat":"in-memory-BGM014-refills",seconds=all.Elapsed.TotalSeconds,samples=samples.Count,maxMeasuredOperationMs=samples.Max(x=>x.WallMs),operationsAtOrAbove33=samples.Count(x=>x.WallMs>=33),operationsAtOrAboveObservedOutlier=samples.Count(x=>x.WallMs>=ObservedOutlierMs),sourceHashes,diagnostics,samplesDetail=samples,
            scope="Bounded ordinary BGM014/SE020 compatibility fixture; no game route/state/render/input or protected content. Memory case selects24/53precision with real owned codec and in-memory playback; not native thread-affinity proof. Heartbeat uses actual diagnostically muted owned Sound/notification worker. Codec counters are global and CPU is managed-process aggregate, not main-thread CPU. A slow refill/heartbeat is not by itself reproduction or causal proof of553Factive-frame failure; nonreproduction does not establish harmlessness."};
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"COMPLETED {result.fixture}: {samples.Count} samples, max {result.maxMeasuredOperationMs:F3} ms, >=observed {result.operationsAtOrAboveObservedOutlier}");
    }
}
