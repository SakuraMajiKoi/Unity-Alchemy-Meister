using System.Text;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class NativeStoredSoundOwner738Tests
{
    internal static void Run(string root,string output)
    {
        const int Budget=64*1024*1024;int checks=0;var samples=new List<object>();
        void Check(bool b,string why){checks++;if(!b)throw new InvalidDataException("Sound738: "+why);}
        void Refuse(Action a,string why){try{a();}catch(Exception e)when(e is InvalidOperationException or ArgumentException or NotSupportedException){checks++;return;}throw new InvalidDataException("Expected refusal: "+why);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        byte[] authored=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();
        byte[] dat=File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE/SAVE05.DAT"));
        int? Arity(uint op)=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null;
        string worker=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe"),codec=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/x86/ogg_codec_candidate382.dll");
        const string WorkerSha="e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b";
        int ordinal=0;
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター","Ported Game/Saves/NativeImport710/InputsA"})
        {
            byte[] ini=File.ReadAllBytes(Path.Combine(root,corpus,"SYS4REG.INI"));var raw=Sys4NativeSettings710.Read(ini);
            // Decimal conversion independent of SoundInput724's hand-written parser.
            int Expected(string key){if(!raw.TryGet(Encoding.ASCII.GetBytes("sound"),Encoding.ASCII.GetBytes(key),out var bytes))throw new InvalidDataException("Missing original input");return int.Parse(Encoding.ASCII.GetString(bytes.Span),System.Globalization.CultureInfo.InvariantCulture);}
            var prep=Sys4NativeLoadPreparation733.Prepare(vfs,dat,ini,Arity,Budget,Budget);var vm=prep.Candidate;
            using var sound=new Sys4CanonicalSoundHost(vfs,authored,worker,WorkerSha,codec,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,prep.SoundInput,vm.AudioState.NativeSavedSeManager729);
            using var graphics=vm.CreateNativeSaveDevelopmentGraphics722(Sys4CanonicalDeviceStack.QueryParameters(),0);
            Refuse(()=>prep.PrepareStoredSound738(sound,null!),"missing private graphics");
            Check(!prep.StoredSoundAttempted738&&!vm.AudioState.NativeSoundSettingsAttached738,"preflight is effect free");
            Exception? foreign=null;var thread=new Thread(()=>{try{prep.PrepareStoredSound738(sound,graphics);}catch(Exception e){foreign=e;}});thread.Start();thread.Join();
            Check(foreign is InvalidOperationException&&!prep.StoredSoundAttempted738,"foreign thread refused before physical gain calls");
            if(ordinal++==2)
            {
                int master=sound.Protocol.Master530,music=sound.Protocol.ReadBaseVolume(11);sound.Protocol.AdoptKnownPendingSeek(0,1);
                Refuse(()=>prep.PrepareStoredSound738(sound,graphics),"pending channel work prevents fresh startup");
                Check(prep.StoredSoundAttempted738&&prep.StoredSound738==null&&!vm.AudioState.NativeSoundSettingsAttached738&&!vm.AudioState.NativeSoundPlayingAttached,"failed setup consumes attempt and publishes no audio binding");
                Check(sound.Protocol.Master530==master&&sound.Protocol.ReadBaseVolume(11)==music,"rejected startup changes no physical gain owner");
                Refuse(()=>prep.PrepareStoredSound738(sound,graphics),"partial attempt cannot retry");
                Refuse(()=>prep.RunAdmittedPrefix(sound,graphics,32,4096),"failed stored sound cannot escape via legacy prefix");
                Check(!prep.PrefixAttempted&&!vm.NativeSavedSeReloadAttempted729,"failed setup leaves callback and SE reload unexecuted");
                sound.Protocol.AdoptKnownPendingSeek(0,0);continue;
            }
            var owner=prep.PrepareStoredSound738(sound,graphics);
            Check(ReferenceEquals(owner,prep.StoredSound738)&&ReferenceEquals(owner.Sound,sound)&&ReferenceEquals(sound.Se,vm.AudioState.NativeSavedSeManager729),"one candidate AudioState/SE/Sound/settings graph");
            Check(vm.AudioState.NativeSoundSettingsAttached738&&vm.AudioState.NativeSoundPlayingAttached&&vm.AudioState.NativeBgm==null,"physical settings/query bound without guessed fade or backend attachment");
            Check(sound.Protocol.Master530==Expected("Volume0")&&sound.Protocol.ReadBaseVolume(11)==Expected("Volume1")&&sound.Protocol.ReadBaseVolume(12)==Expected("Volume3"),"original master/music/voice gains applied to real private Sound");
            for(int channel=0;channel<10;channel++)Check(sound.Protocol.ReadBaseVolume(channel)==Expected("Volume2"),"all ten SE base gains applied");
            Check(sound.Se.Enabled414==(Expected("SE")!=0?1:0)&&vm.VoiceTextPlaybackState.NativeField14914==(Expected("Voice")!=0?1:0),"original category enables");
            Check(owner.Settings.StoredWrites.Count==0&&owner.Settings.StoredMusicVolume==Expected("Volume1")&&owner.Settings.MovieVolume72088==null,"startup uses no C6 configuration writes and retains skipped movie-volume unknownness");
            Refuse(()=>prep.PrepareStoredSound738(sound,graphics),"repeat setting application");
            Check(!vm.TryReadNativeRestoreHostFlags719(0x200,out _)&&!vm.TryReadNativeRestoreHostFlags719(0x2000,out _),"private boot does not invent native fade/movie flag knowledge");
            var prefix=prep.RunAdmittedPrefix(sound,graphics,32,4096);
            Check(prefix.Executed==12&&prefix.Opcode==0xb7&&prefix.ByteOffset==228&&prefix.Stop==Sys4NativeInitializationStop718.UnadmittedAudio,"same stored-gain owner runs actual prefix and retains B7 refusal");
            Check(vm.FrameCount==0&&vm.AudioState.BgmPlayRequestCount==0&&vm.AudioState.NativeBgm==null&&vm.NativeSaveCandidateIncomplete712,"no music/voice/normal frames/adoption");
            Refuse(()=>vm.StepFrame(),"normal candidate execution still blocked");
            int masterBefore=sound.Protocol.Master530;
            Refuse(()=>owner.Settings.SetVolume(0,1234),"postboot movie/host propagation remains unadmitted");
            Check(sound.Protocol.Master530==masterBefore&&owner.Settings.StoredWrites.Count==1,"postboot refuses physical propagation;native stored-write-before-guard ordering retained");
            samples.Add(new{corpus,master=sound.Protocol.Master530,music=sound.Protocol.ReadBaseVolume(11),voice=sound.Protocol.ReadBaseVolume(12),prefix=prefix.Executed,muted=sound.Bank.DiagnosticMute});
            Check(File.ReadAllBytes(Path.Combine(root,corpus,"SYS4REG.INI")).AsSpan().SequenceEqual(ini),"immutable original input");
        }
        File.WriteAllText(Path.Combine(output,"sound-owner738.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,samples,scope="Two original stored-input profiles applied to real muted private Sound in same733candidate graph;one failed setup consumed/refused. Explicit private no-movie boot only;native load-preservation/B7/full config/movie/clock/adoption/gameplay remain unadmitted."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS sound-owner738: {checks} checks; original-gain private Sound/prefix plus consumed failure; B7 still refused.");
    }
}
