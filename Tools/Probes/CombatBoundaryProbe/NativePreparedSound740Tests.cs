using System.Text;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class NativePreparedSound740Tests
{
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool b,string why){checks++;if(!b)throw new InvalidDataException("Prepared740: "+why);}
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
            var seam=new Sys4CanonicalSession.SoundSeam{Music=sound.Music,Se=sound.Se,Protocol=sound.Protocol,Pcm=sound.PcmSound,MusicSelector=sound.Config.Music,VoiceEnabled414=sound.Config.VoiceEnabled414,StoredInput739=input};
            seam.Attach(vm,clock,()=>0,()=>0);
            Sys4NativeLoadSoundCoherence739.Require(vm,sound,input);checks++;
            const int Budget=64*1024*1024;
            var dat=File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE/SAVE05.DAT"));
            int? Arity(uint op)=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null;
            var prepared=Sys4NativeLoadPreparation733.Prepare(vfs,dat,ini,Arity,Budget,Budget);
            Sys4NativeLoadSoundCoherence739.RequirePrepared740(vm,sound,prepared);checks++;
            Refuse(()=>Sys4NativeLoadSoundCoherence739.RequirePrepared740(prepared.Candidate,sound,prepared),"caller cannot be candidate");
            foreach(string changedKey in new[]{"Volume0","Volume1","Volume2","Volume3","Music","SE","Voice"})
            {
                // Synthetic INI preserves all known Sound keys, replacing one
                // value. Never write the original or claim this is native data.
                string[] keys={"Sound","Music","SE","Voice","Movie","Volume0","Volume1","Volume2","Volume3","Volume4","MusicFadeOnVoicePlaying","MusicFadeOnVoicePlayingVolume","UseDirectSound","UseDirectSoundEmuration","DirectSoundCooperativeLevel"};
                var text=new StringBuilder("[sound]\r\n");
                foreach(string key in keys)if(input.TryRead(key,out int value))
                    text.Append(key).Append('=').Append(key==changedKey?(key=="SE"||key=="Voice"?0:value+1):value).Append("\r\n");
                var changed=Sys4NativeLoadPreparation733.Prepare(vfs,dat,Encoding.ASCII.GetBytes(text.ToString()),Arity,Budget,Budget);
                int master=sound.Protocol.Master530;long frames=vm.FrameCount;
                Refuse(()=>Sys4NativeLoadSoundCoherence739.RequirePrepared740(vm,sound,changed),"different privately parsed input "+changedKey);
                Check(!changed.StoredSoundAttempted738&&!changed.PrefixAttempted&&changed.Candidate.NativeInitializationInstructions718==0&&
                    sound.Protocol.Master530==master&&vm.FrameCount==frames,"mismatch before candidate setup/execution or caller mutation");
            }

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
            Check(File.ReadAllBytes(Path.Combine(root,corpus,"SYS4REG.INI")).AsSpan().SequenceEqual(ini),"original input immutable");
        }
        string source=File.ReadAllText(Path.Combine(root,"Ported Game/Assets/Scripts/Sys4CanonicalSession.cs"));
        Check(source.Contains("if(s.Sound?.StoredInput739!=null)s.Sound.Attach")&&source.Contains("if(s.Sound?.StoredInput739==null)s.Sound?.Attach"),"explicit stored/default attachment branches remain separate");
        File.WriteAllText(Path.Combine(output,"prepared-sound740.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,scope="Both original caller profiles and actual private preparations, seven different parsed settings each refused before private devices; retained caller SoundSeam and changed gain/enable/selector checks. No native preservation, B7/adoption/gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS prepared-sound740: {checks} checks; original caller gains and mismatch refusal.");
    }
}
