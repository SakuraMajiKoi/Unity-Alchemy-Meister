using System.Text;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class NativeCallerSound739Tests
{
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool b,string why){checks++;if(!b)throw new InvalidDataException("Caller739: "+why);}
        void Refuse(Action a,string why){try{a();}catch(Exception e)when(e is InvalidOperationException or NotSupportedException){checks++;return;}throw new InvalidDataException("Expected refusal: "+why);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var authored=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();
        string worker=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe"),codec=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/x86/ogg_codec_candidate382.dll");
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        {
            byte[] ini=File.ReadAllBytes(Path.Combine(root,corpus,"SYS4REG.INI"));var input=Sys4NativeSoundInput724.Read(Sys4NativeSettings710.Read(ini));
            int Read(string k)=>input.TryRead(k,out int value)?value:throw new InvalidDataException("Missing original input");
            using var sound=new Sys4CanonicalSoundHost(vfs,authored,worker,"e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b",codec,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,input);
            var vm=new Sys4Vm();var clock=WorkspaceHostClockJournal.Record(0,0,()=>17u,_=>{}).Clock; // Synthetic clock, never native epoch evidence.
            var seam=new Sys4CanonicalSession.SoundSeam{Music=sound.Music,Se=sound.Se,Voice968=sound.Voice968,Protocol=sound.Protocol,Pcm=sound.PcmSound,MusicSelector=sound.Config.Music,VoiceEnabled414=sound.Config.VoiceEnabled414,StoredInput739=input};
            seam.Attach(vm,clock,()=>0,()=>0);
            Sys4NativeLoadSoundCoherence739.Require(vm,sound,input);checks++;
            Check(vm.AudioState.NativeBgm==null&&vm.AudioState.NativeSoundSettingsAttached738&&vm.AudioState.NativeSoundPlayingAttached,"stored setup before facade on same live canonical AudioState");
            vm.AudioState.AttachNativeBgmBackend(sound.Music,vm.TransitionState,()=>17u);
            Sys4NativeLoadSoundCoherence739.Require(vm,sound,input);checks++;
            Check(vm.AudioState.BgmPlayRequestCount==0&&vm.FrameCount==0,"facade attachment makes no playback/frame requests");
            sound.Protocol.SetMasterVolume(Read("Volume0")+1);Refuse(()=>Sys4NativeLoadSoundCoherence739.Require(vm,sound,input),"changed master");sound.Protocol.SetMasterVolume(Read("Volume0"));
            foreach(int channel in Enumerable.Range(0,10).Concat(new[]{11,12}))
            {
                int previous=sound.Protocol.ReadBaseVolume(channel);sound.PcmSound.SetChannelVolume(channel,previous+1);
                Refuse(()=>Sys4NativeLoadSoundCoherence739.Require(vm,sound,input),"changed per-channel base gain");sound.PcmSound.SetChannelVolume(channel,previous);
            }
            var music=(Sys4NativeMusicBackends)sound.Music;int paired=music.Null.ReadStoredBaseVolume();music.Null.SetBaseAndPhysicalVolume(paired+1);
            Refuse(()=>Sys4NativeLoadSoundCoherence739.Require(vm,sound,input),"changed paired backend gain");music.Null.SetBaseAndPhysicalVolume(paired);
            sound.Se.Enabled414=0;Refuse(()=>Sys4NativeLoadSoundCoherence739.Require(vm,sound,input),"changed SE enable");sound.Se.Enabled414=Read("SE")!=0?1:0;
            vm.VoiceTextPlaybackState.NativeField14914=0;Refuse(()=>Sys4NativeLoadSoundCoherence739.Require(vm,sound,input),"changed voice enable");vm.VoiceTextPlaybackState.NativeField14914=Read("Voice")!=0?1:0;
            music.Selector408=-1;Refuse(()=>Sys4NativeLoadSoundCoherence739.Require(vm,sound,input),"changed music selector");music.Selector408=Read("Music");
            Sys4NativeLoadSoundCoherence739.Require(vm,sound,input);checks++;
            Check(sound.Protocol.Master530==Read("Volume0")&&sound.Protocol.ReadBaseVolume(11)==Read("Volume1")&&paired==Read("Volume1"),"original gains preserved after negative admissions");
            // A session started from the Title binds the same voice manager: 0xC4 plays channel 12, 0x1BC stops it.
            Check(vm.VoiceTextPlaybackState.HasNativeVoice968&&!vm.AudioState.QueryChannelPlaying(12)&&sound.Protocol.ReadKnownChannel(12)==null,"voice manager bound, no voice started");
            WaitVoice965Tests.Run(vm,0xC4,0x3A);bool on=vm.VoiceTextPlaybackState.NativeField14914!=0;
            Check(vm.AudioState.QueryChannelPlaying(12)==on&&vm.VoiceTextPlaybackState.NativeField14930==0x3A,"0xC4 plays the voice");
            WaitVoice965Tests.Run(vm,0x1BC);Check(!vm.AudioState.QueryChannelPlaying(12)&&(sound.Protocol.ReadKnownChannel(12)!=null)==on,"0x1BC stops the voice and keeps the player");
            Check(File.ReadAllBytes(Path.Combine(root,corpus,"SYS4REG.INI")).AsSpan().SequenceEqual(ini),"original input immutable");
        }
        string source=File.ReadAllText(Path.Combine(root,"Ported Game/Assets/Scripts/Sys4CanonicalSession.cs"));
        Check(source.Contains("if(s.Sound?.StoredInput739!=null)s.Sound.Attach")&&source.Contains("if(s.Sound?.StoredInput739==null)s.Sound?.Attach"),"explicit stored/default attachment branches remain separate");
        File.WriteAllText(Path.Combine(output,"caller-sound739.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,scope="Both original input canonical SoundSeam boot-before-facade and changed master/all12category/paired/enable/selector refusals. No native preservation, B7/adoption/gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS caller-sound739: {checks} checks; original caller gains and mismatch refusal.");
    }
}
