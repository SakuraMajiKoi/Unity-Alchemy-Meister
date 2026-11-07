using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class RestoreMusic784Tests
{
    private sealed class Backend:ISys4NativeBgmFadeBackend
    {
        internal int Calls;
        public int ReadStoredBaseVolume(){Calls++;return 7100;}
        public void SetBaseAndPhysicalVolume(int v){Calls++;}public void StoreBaseVolume(int v){Calls++;}
        public void ApplyPhysicalVolume(int v){Calls++;}public void Start(int id,int mode){Calls++;}
        public bool IsPlaying(){Calls++;return false;}public void Stop(){Calls++;}
    }
    internal static void Run(string root,string output,bool control785=false,bool state786=false,bool source787=false)
    {
        Directory.CreateDirectory(output);int checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Restore784: "+why);}
        void Refuse(Action a,string why){bool refused=false;try{a();}catch(InvalidOperationException){refused=true;}Check(refused,why);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        // Selection is the genuine lowest-complexity representative computed
        // by783, not a coverage assertion based on this file's slot number.
        using var corpus=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/Save783/HeadlessB/corpus783/restore-corpus783.json")));
        string fixture=corpus.RootElement.GetProperty("firstRanked").GetProperty("Fixture").GetString()!;
        string path=Path.Combine(root,fixture),iniPath=Path.Combine(Directory.GetParent(Path.GetDirectoryName(path)!)!.FullName,"SYS4REG.INI");
        byte[] dat=File.ReadAllBytes(path),ini=File.ReadAllBytes(iniPath);
        int? Arity(uint op)=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null;
        var prep=Sys4NativeLoadPreparation733.Prepare(vfs,dat,ini,Arity,64*1024*1024,64*1024*1024);var vm=prep.Candidate;
        Refuse(()=>vm.BindNativeRestoreMusic784(null!,null!),"no Sound/caller permit");
        var backend=new Backend();var flags=new Sys4TransitionState();var fade=new Sys4NativeBgmFade(backend){DesiredTrack=36,LoopMode=1};
        var manager=new Sys4NativeBgmFadeManager(fade,flags);manager.StartAuthored(4321,99,()=>0xfffffff0);
        var snapshot=manager.CaptureForCandidate730();int callerCalls=backend.Calls,clockCalls=0,savedTrack=vm.AudioState.BgmSoundId;
        string worker=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe"),codec=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/x86/ogg_codec_candidate382.dll");
        using(var sound=new Sys4CanonicalSoundHost(vfs,vfs.Resolve("SYS4INI.BIN").ReadAllBytes(),worker,"e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b",codec,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,prep.SoundInput,vm.AudioState.NativeSavedSeManager729))
        using(var graphics=vm.CreateNativeSaveDevelopmentGraphics722(Sys4CanonicalDeviceStack.QueryParameters(),0))
        {
            prep.PrepareStoredSound738(sound,graphics);
            vm.BindObservedLoadCaller750(snapshot,sound.Music,()=>{clockCalls++;throw new InvalidOperationException("B7 cannot query a clock");});
            // The admitted saved identity differs deliberately from the
            // synthetic caller36; compare against the immutable numbered input.
            vm.AudioState.NativeBgm!.DesiredTrack=savedTrack^1;
            Refuse(()=>vm.BindNativeRestoreMusic784(snapshot,sound),"mutated candidate saved-track identity");
            vm.AudioState.NativeBgm.DesiredTrack=savedTrack; // Test-owned intervention only.
            if(control785)
            {
                Refuse(()=>vm.BindNativeRestoreVoiceReset785(1),"active voice needs a reconstructed owner");
                Refuse(()=>vm.BindNativeRestoreVoiceReset785(0),"physical Sound receiver cannot be classified as null");
                Check(vm.VoiceTextPlaybackState.IsCanonicalSoundReceiver786(sound.PcmSound),"voice reset uses the exact real private Sound receiver");
            }
            vm.BindNativeRestoreMusic784(snapshot,sound);
            Refuse(()=>vm.BindNativeRestoreMusic784(snapshot,sound),"duplicate permit");
            var first=prep.RunAdmittedPrefix(sound,graphics,32,4096);
            Check(first.ByteOffset==228&&first.Executed==12&&first.Stop==Sys4NativeInitializationStop718.UnadmittedAudio,"unchanged default path stops before B7");
            var next=vm.RunNativeRestoreMusic784(32,4096);
            Check(next.Executed>0&&next.ByteOffset>228&&vm.AudioState.BgmPlayRequestCount==1,"private canonical B7 advances actual callback");
            Check(vm.AudioState.BgmSoundId==savedTrack&&vm.AudioState.BgmLoopMode==1&&(vm.NativeHostFlagsA5198&0x200u)==0,"saved music identity, forced loop and prior fade completion");
            Check(backend.Calls==callerCalls&&clockCalls==0,"neither live source backend nor irrelevant clock queried");
            Check(vm.NativeSaveCandidateIncomplete712&&vm.FrameCount==0&&!vm.TryReadNativeRestoreHostFlags719(0x200,out _),"scoped capability never grants general knownness/adoption");
            Refuse(()=>vm.StepFrame(),"normal candidate execution remains blocked");
            Refuse(()=>vm.BindNativeRestoreMusic784(snapshot,sound),"cannot rebind after execution");
            if(control785)
            {
                var continued=vm.RunNativeRestoreControl785(128,4096);
                Check(continued.Executed>0&&continued.ByteOffset>240,"actual saved callback conditional/control and owned audio advance");
                Check(backend.Calls==callerCalls&&clockCalls==0&&vm.FrameCount==0&&vm.NativeSaveCandidateIncomplete712,"control continuation preserves isolation/clock/frame guards");
                Refuse(()=>vm.StepFrame(),"normal candidate after control remains blocked");
                File.WriteAllText(Path.Combine(output,"restore-control785.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_CONTROL_ONLY",checks,fixture,continued.Executed,continued.ByteOffset,continued.Opcode,stop=continued.Stop.ToString(),
                    scope="Authentic Map Mode save/callback/private physical Sound, typed real private voice receiver, SYNTHETIC nondefault music caller observation. Canonical guarded restoration-only A0/8C/1CF/1BC/B6. No full session/L1, actual caller or L2 gameplay/adoption/native preservation/Unity/performance acceptance."},new JsonSerializerOptions{WriteIndented=true}));
                Console.WriteLine($"PASS785 actual callback now {continued.ByteOffset}/0x{continued.Opcode:X}/{continued.Stop}; L1/L2 remain open.");
            }
            if(state786)
            {
                var state=vm.RunNativeRestoreState786(256,4096);
                Check(state.Executed>=2&&state.ByteOffset>792&&vm.NativeInterfaceModeWriteCount>0,"authored history flag and current layout selection execute");
                Check(vm.VoiceTextPlaybackState.ResetCount==1&&vm.VoiceTextPlaybackState.Channel12CleanupRequestCount==1&&vm.VoiceTextPlaybackState.Channel12CleanupCount==1,"real voice receiver branch stops private channel12 once");
                Refuse(()=>vm.StepFrame(),"full session still incomplete after state restoration");
                File.WriteAllText(Path.Combine(output,"restore-state786.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_STATE_ONLY",checks,fixture,state.Executed,state.ByteOffset,state.Opcode,stop=state.Stop.ToString(),
                    scope="Real selected Map Mode save/callback/private Sound receiver, synthetic music caller observation; no full canonical session, actual Title caller, ordinary execution/adoption/Unity/native fidelity/performance acceptance."},new JsonSerializerOptions{WriteIndented=true}));
                Console.WriteLine($"PASS786 actual callback now {state.ByteOffset}/0x{state.Opcode:X}/{state.Stop}; typed voice receiver preserved.");
            }
            if(source787)
            {
                var timing=new Sys4NativeTimingHost();
                try
                {
                    Check(timing.Ready.Wait(5000),"owned real Timing host readiness");
                    var packet=prep.CompleteCallback787(timing);
                    var data=vm.CaptureNativeDataClock773();
                    Check(vm.NativeRestoreCallbackReturned787&&!vm.NativeSavedCallbackStaged717&&
                        vm.PendingNativeLoad713!.CurrentPhase==Sys4NativeLoadSequence713.Phase.InitializingFrame&&
                        vm.NativeSavedResumeByte717(0)==Sys4Header.Size,"authored callback return activates saved SYSTEM4 source entry");
                    Check(data.Epoch.HasValue&&data.Reader.HasValue&&data.Accumulated==data.Reader&&!data.Faulted,"real owned raw-clock Data completion publishes saved reader then fresh epoch");
                    Refuse(()=>prep.CompleteCallback787(timing),"callback return cannot execute twice");
                    Refuse(()=>vm.StepFrame(),"saved source still cannot enter ordinary execution");
                    var entry=vm.RunNativeRestoreState786(64,4096);
                    File.WriteAllText(Path.Combine(output,"restore-source787.json"),JsonSerializer.Serialize(new{status="PASS_CALLBACK_RETURN_SOURCE_ENTRY_ONLY",checks,fixture,entry.Executed,entry.ByteOffset,entry.Opcode,stop=entry.Stop.ToString(),
                        data=new{data.Reader,data.Accumulated,epochKnown=data.Epoch.HasValue,data.Faulted},journalObservations=packet.Journal.Count,
                        scope="Genuine Map Mode saved frame + executed authored callback return, pinned source closure/no VFS reread, saved SYSTEM4 entry and real owned raw WinMM Data completion. Music caller snapshot remains synthetic; full session/L1, source AE completion, actual caller/L2 gameplay/adoption/Unity/performance remain unaccepted."},new JsonSerializerOptions{WriteIndented=true}));
                    Console.WriteLine($"PASS787 authored return -> saved SYSTEM4 entry; next {entry.ByteOffset}/0x{entry.Opcode:X}/{entry.Stop}; Data clock uses real owned WinMM.");
                }
                finally{Check(timing.RetireAsync().Wait(5000),"owned Timing host retirement");}
            }
            File.WriteAllText(Path.Combine(output,"restore-music784.json"),JsonSerializer.Serialize(new{status="PASS_B7_RESTORATION_ONLY",checks,fixture,savedTrack,
                before=new{first.Executed,first.ByteOffset,first.Opcode,stop=first.Stop.ToString()},after=new{next.Executed,next.ByteOffset,next.Opcode,stop=next.Stop.ToString()},
                scope="Authentic ranked Map Mode save and callback/private muted Sound/graphics. Explicit nondefault SYNTHETIC caller snapshot tests narrow restoration opcode continuation, not actual Title load caller/native preservation, coherent full session/L1, gameplay/L2, Unity, audible parity or performance."},new JsonSerializerOptions{WriteIndented=true}));
            Console.WriteLine($"PASS784 B7 actual callback advanced to {next.ByteOffset}/0x{next.Opcode:X}/{next.Stop}; no L1/L2 claim.");
        }
        Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(dat)&&File.ReadAllBytes(iniPath).AsSpan().SequenceEqual(ini),"immutable originals after retirement");
    }
}
