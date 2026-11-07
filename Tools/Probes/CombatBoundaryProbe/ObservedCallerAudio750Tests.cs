using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class ObservedCallerAudio750Tests
{
    private sealed class Backend:ISys4NativeBgmFadeBackend
    {
        internal int Calls;
        public int ReadStoredBaseVolume(){Calls++;return 7100;}
        public void SetBaseAndPhysicalVolume(int v){Calls++;}
        public void StoreBaseVolume(int v){Calls++;}
        public void ApplyPhysicalVolume(int v){Calls++;}
        public void Start(int id,int mode){Calls++;}
        public bool IsPlaying(){Calls++;return false;}
        public void Stop(){Calls++;}
    }
    internal static void Run(string root,string output)
    {
        int checks=0,cases=0;
        void Check(bool b,string why){checks++;if(!b)throw new InvalidDataException("Observed750: "+why);}
        void Refuse(Action a,string why){try{a();}catch(Exception e)when(e is InvalidOperationException or ArgumentException or NotSupportedException){checks++;return;}throw new InvalidDataException("Expected refusal: "+why);}
        static bool Timer(Sys4NativeDeadlineTimer.Snapshot730 a,Sys4NativeDeadlineTimer.Snapshot730 b)=>a.Origin==b.Origin&&a.Duration==b.Duration&&a.NextTick==b.NextTick&&a.Elapsed==b.Elapsed&&a.Lateness==b.Lateness&&a.Disabled==b.Disabled;
        static bool Fade(Sys4NativeBgmFade.Snapshot727 a,Sys4NativeBgmFade.Snapshot727 b)=>a.SourceFactor==b.SourceFactor&&a.TargetFactor==b.TargetFactor&&a.Progress==b.Progress&&a.Step==b.Step&&a.LoopMode==b.LoopMode&&a.Control410==b.Control410&&a.LastAppliedPhysicalVolume==b.LastAppliedPhysicalVolume;
        Sys4NativeBgmFadeManager.Snapshot730? observed=null;Backend? source=null;
        // Synthetic signed/wrapping inputs are test cases, never native defaults.
        foreach(uint origin in new[]{0u,uint.MaxValue-5,0x80000000u})
        foreach(int duration in new[]{int.MinValue,-1,0,99,1000,int.MaxValue})
        foreach(int target in new[]{int.MinValue,4321,int.MaxValue})
        foreach(uint bits in new[]{0u,0x200u,0x4000u,0x4200u,0x08000000u,0x08004200u})
        {
            cases++;source=new Backend();var sourceFlags=new Sys4TransitionState();sourceFlags.SetNativeControlFlags(bits|8u);
            var fade=new Sys4NativeBgmFade(source){DesiredTrack=36,LoopMode=1};var manager=new Sys4NativeBgmFadeManager(fade,sourceFlags);
            manager.StartAuthored(target,duration,()=>origin);manager.Advance(()=>unchecked(origin+11));
            observed=manager.CaptureForCandidate730();int calls=source.Calls;
            var flags=new Sys4TransitionState();flags.SetNativeControlFlags(8u|Sys4NativeBgmFadeManager.CandidateControlMask730);
            var privateBackend=new Backend();
            var bound=Sys4NativeBgmFadeManager.CreateObservedBinding750(observed,privateBackend,flags,77);
            var snapshot=bound.Manager.CaptureForCandidate730();
            Check(Fade(observed.Fade,snapshot.Fade)&&Timer(observed.Timer,snapshot.Timer),"every observed fade/timer field retained");
            Check(snapshot.Fade.DesiredTrack==77&&ReferenceEquals(snapshot.Fade.SourceBackend,privateBackend),"saved identity overrides observed track, private backend only");
            Check(flags.NativeControlFlags==(8u|observed.ControlFlags),"existing flag owner retains unrelated bits and replaces only music mask");
            Check(source.Calls==calls&&privateBackend.Calls==0,"capture/binding invokes neither backend");
            Check(Sys4NativeLoadBoundary737.Equal(observed,manager.CaptureForCandidate730()),"source snapshot unchanged");
            Refuse(()=>Sys4NativeBgmFadeManager.CreateObservedBinding750(observed,source,flags,77),"source backend alias");
            Check(flags.NativeControlFlags==(8u|observed.ControlFlags)&&source.Calls==calls,"alias refusal atomic");
            flags.ClearNativeControlFlag(0x200);
            Check(bound.Manager.CaptureForCandidate730().ControlFlags==(observed.ControlFlags&~0x200u),"manager uses existing flags rather than parallel owner");
        }
        var input=observed!;var caller=source!;
        Refuse(()=>Sys4NativeBgmFadeManager.CreateObservedBinding750(null!,new Backend(),new(),1),"null observation");
        Refuse(()=>Sys4NativeBgmFadeManager.CreateObservedBinding750(input,null!,new(),1),"null backend");
        Refuse(()=>Sys4NativeBgmFadeManager.CreateObservedBinding750(input,new Backend(),null!,1),"null flags");
        Refuse(()=>new Sys4Vm().BindObservedLoadCaller750(input,new Backend(),()=>throw new Exception()),"ordinary VM");
        const int Budget=64*1024*1024;
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        string fixture=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA");
        byte[] dat=File.ReadAllBytes(Path.Combine(fixture,"SAVE/SAVE05.DAT")),ini=File.ReadAllBytes(Path.Combine(fixture,"SYS4REG.INI"));
        int? Arity(uint op)=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null;
        var prep=Sys4NativeLoadPreparation733.Prepare(vfs,dat,ini,Arity,Budget,Budget);var vm=prep.Candidate;
        var audio=vm.AudioState;var flagsOwner=vm.TransitionState;var se=audio.NativeSavedSeManager729;int saved=audio.BgmSoundId,clockCalls=0;
        uint Clock(){clockCalls++;throw new NotSupportedException("Unproved source clock is not dispatched.");}
        Refuse(()=>vm.BindObservedLoadCaller750(input,new Backend(),Clock),"before stored Sound setup");
        string worker=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe"),codec=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/x86/ogg_codec_candidate382.dll");
        using(var sound=new Sys4CanonicalSoundHost(vfs,vfs.Resolve("SYS4INI.BIN").ReadAllBytes(),worker,"e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b",codec,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,prep.SoundInput,se))
        using(var graphics=vm.CreateNativeSaveDevelopmentGraphics722(Sys4CanonicalDeviceStack.QueryParameters(),0))
        {
            var stored=prep.PrepareStoredSound738(sound,graphics);int master=sound.Protocol.Master530,music=sound.Protocol.ReadBaseVolume(11),calls=caller.Calls;
            Exception? foreign=null;var thread=new Thread(()=>{try{vm.BindObservedLoadCaller750(input,sound.Music,Clock);}catch(Exception e){foreign=e;}});thread.Start();thread.Join();
            Check(foreign is InvalidOperationException&&!audio.ObservedLoadCallerBound750&&clockCalls==0,"foreign thread refuses without partial publication");
            Refuse(()=>vm.BindObservedLoadCaller750(input,caller,Clock),"caller backend reuse");
            Refuse(()=>vm.BindObservedLoadCaller750(null!,sound.Music,Clock),"null packet");
            Refuse(()=>vm.BindObservedLoadCaller750(input,sound.Music,null!),"null clock");
            Check(audio.NativeBgm==null&&!audio.ObservedLoadCallerBound750&&caller.Calls==calls,"preflight failures leave graph and caller untouched");
            vm.BindObservedLoadCaller750(input,sound.Music,Clock);var result=audio.CaptureNativeLoadCaller737();
            Check(ReferenceEquals(audio,vm.AudioState)&&ReferenceEquals(flagsOwner,vm.TransitionState)&&ReferenceEquals(se,sound.Se)&&ReferenceEquals(se,audio.NativeSavedSeManager729),"canonical audio/flags/SE owners unchanged");
            Check(audio.ObservedLoadCallerBound750&&result.Fade.DesiredTrack==saved&&audio.BgmSoundId==saved&&Fade(input.Fade,result.Fade)&&Timer(input.Timer,result.Timer),"actual candidate preserves saved identity and observed fields");
            Check(audio.BgmFadeProgress==input.Fade.Progress&&audio.BgmFadeStep==input.Fade.Step&&audio.BgmLoopMode==input.Fade.LoopMode,"canonical mirrors consistent");
            Check(!vm.TryReadNativeRestoreHostFlags719(0x200,out _)&&!vm.TryReadNativeRestoreHostFlags719(0x4000,out _),"observation grants no native-knownness");
            Refuse(()=>vm.BindObservedLoadCaller750(input,sound.Music,Clock),"repeat attachment");
            Refuse(()=>vm.StepFrame(),"normal frame still blocked");
            Check(Sys4NativeLoadBoundary737.Equal(result,audio.CaptureNativeLoadCaller737()),"refusals preserve bound graph");
            var prefix=prep.RunAdmittedPrefix(sound,graphics,32,4096);
            Check(prefix.Executed==12&&prefix.Opcode==0xb7&&prefix.ByteOffset==228&&prefix.Stop==Sys4NativeInitializationStop718.UnadmittedAudio,"real callback prefix still refuses B7");
            Check(clockCalls==0&&caller.Calls==calls&&audio.BgmPlayRequestCount==0&&vm.FrameCount==0&&vm.NativeSaveCandidateIncomplete712,"no clock/playback/source calls/normal frames/adoption");
            Check(sound.Protocol.Master530==master&&sound.Protocol.ReadBaseVolume(11)==music&&stored.Settings.StoredWrites.Count==0,"binding/prefix changes no stored gain or INI writes");
            Refuse(()=>vm.BindObservedLoadCaller750(input,sound.Music,Clock),"after prefix");
            Refuse(()=>vm.StepFrame(),"normal frame after prefix");
        }
        Check(File.ReadAllBytes(Path.Combine(fixture,"SAVE/SAVE05.DAT")).AsSpan().SequenceEqual(dat)&&File.ReadAllBytes(Path.Combine(fixture,"SYS4REG.INI")).AsSpan().SequenceEqual(ini),"original fixtures immutable");
        File.WriteAllText(Path.Combine(output,"observed750.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,cases,scope="Observed same-owner binding only; saved music identity, all snapshot fields, zero capture/bind effects, alias/thread/freshness guards, actual muted private Sound and twelve-instruction callback prefix/B7 refusal. No native preservation/clock/backend cloning/adoption/resumed gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS observed750: {checks} checks/{cases} synthetic graph cases; actual private callback prefix retains B7 guard.");
    }
}
