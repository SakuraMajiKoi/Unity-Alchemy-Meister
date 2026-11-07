using System.Text;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class SoundPreference923Tests
{
    internal static void Run(string root,string output)
    {
        const int Budget=64*1024*1024;int checks=0;
        void Check(bool value,string why){checks++;if(!value)throw new InvalidDataException("Preferences923: "+why);}
        void Refuse(Action action,string why)
        {try{action();}catch(Exception e)when(e is InvalidOperationException or NotSupportedException or InvalidDataException or ArgumentOutOfRangeException){checks++;return;}throw new InvalidDataException("Expected refusal: "+why);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var authored=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();
        string fixture=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA");
        byte[] ini=File.ReadAllBytes(Path.Combine(fixture,"SYS4REG.INI")),dat=File.ReadAllBytes(Path.Combine(fixture,"SAVE/SAVE32.DAT"));
        var original=Sys4NativeSoundInput724.Read(Sys4NativeSettings710.Read(ini));
        int Read(Sys4NativeSoundInput724 source,string key)=>source.TryRead(key,out int value)?value:throw new InvalidDataException("Missing original preference");
        string worker=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe"),codec=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/x86/ogg_codec_candidate382.dll");
        const string WorkerSha="e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b";
        Sys4Vm Attach(Sys4CanonicalSoundHost sound,Sys4NativeSoundInput724 input)
        {
            var vm=new Sys4Vm();var clock=WorkspaceHostClockJournal.Record(0,0,()=>17u,_=>{}).Clock;
            new Sys4CanonicalSession.SoundSeam{Music=sound.Music,Se=sound.Se,Protocol=sound.Protocol,Pcm=sound.PcmSound,MusicSelector=sound.Config.Music,VoiceEnabled414=sound.Config.VoiceEnabled414,StoredInput739=input}.Attach(vm,clock,()=>0,()=>0);
            return vm;
        }
        using var sound=new Sys4CanonicalSoundHost(vfs,authored,worker,WorkerSha,codec,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,original);
        var caller=Attach(sound,original);
        for(int bank=0;bank<5;bank++)
            Check(caller.AudioState.TryGetNativeVolumeBank(bank,out int value)&&value==Read(original,"Volume"+bank),"C5 returns original stored value, including negative sentinel, bank "+bank);
        Check(caller.AudioState.TrySetNativeVolumeBank(0,2500)&&caller.AudioState.TrySetNativeVolumeBank(0,0),"native current master writes");
        var snapshot=caller.AudioState.CaptureNativeSoundPreferences923(Budget);
        var effective=snapshot.Apply(original);
        Check(Read(effective,"Volume0")==0&&Read(original,"Volume0")==6100,"last native write wins; immutable input unchanged");
        foreach(string key in new[]{"Sound","Music","SE","Voice","Movie","Volume1","Volume2","Volume3","Volume4","MusicFadeOnVoicePlaying","MusicFadeOnVoicePlayingVolume","UseDirectSound","UseDirectSoundEmuration","DirectSoundCooperativeLevel"})
            Check(Read(effective,key)==Read(original,key),"other global key retained: "+key);
        caller.AudioState.RequireNativeSoundPreferencesUnchanged923(snapshot);checks++;
        Refuse(()=>caller.AudioState.CaptureNativeSoundPreferences923(0),"host budget before allocation");
        Refuse(()=>caller.AudioState.CaptureNativeSoundPreferences923(-1),"negative budget");
        Refuse(()=>new Sys4AudioState().RequireNativeSoundPreferencesUnchanged923(snapshot),"foreign owner");
        Sys4NativeLoadSoundCoherence739.Require(caller,sound,original);checks++;
        int? Arity(uint op)=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null;
        var stale=Sys4NativeLoadPreparation733.Prepare(vfs,dat,ini,Arity,Budget,Budget);
        Refuse(()=>Sys4NativeLoadSoundCoherence739.RequirePrepared740(caller,sound,stale),"stale INI must not replace current native preferences");
        var prepared=Sys4NativeLoadPreparation733.Prepare(vfs,dat,ini,Arity,Budget,Budget,snapshot);
        Sys4NativeLoadSoundCoherence739.RequirePrepared740(caller,sound,prepared);checks++;
        Check(Read(prepared.SoundInput,"Volume0")==0&&Read(prepared.Candidate.TextState.Configuration720.SoundInput724!,"Volume0")==0,"physical plan and canonical configuration use same current value");
        Check(prepared.Candidate.FrameCount==0&&prepared.Candidate.NativeInitializationInstructions718==0&&!prepared.StoredSoundAttempted738,"prepared without devices or candidate execution");
        // A fresh reconstructed owner has no new C6 writes. Its immutable
        // effective startup input must nevertheless survive the next load.
        using var nextSound=new Sys4CanonicalSoundHost(vfs,authored,worker,WorkerSha,codec,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,effective);
        var next=Attach(nextSound,effective);
        Check(nextSound.Protocol.Master530==0&&next.AudioState.TryGetNativeVolumeBank(0,out int query)&&query==0,"fresh physical and C5 owners agree");
        var second=next.AudioState.CaptureNativeSoundPreferences923(Budget).Apply(original);
        Check(Read(second,"Volume0")==0,"second load keeps current preference without new native writes");
        Check(next.AudioState.TrySetNativeVolumeBank(2,2500),"subsequent category write");
        second=next.AudioState.CaptureNativeSoundPreferences923(Budget).Apply(original);
        Check(Read(second,"Volume0")==0&&Read(second,"Volume2")==2500,"inherited and subsequent preferences compose");
        Check(caller.AudioState.TrySetNativeVolumeBank(0,2500),"intervening actual owner write");
        Refuse(()=>caller.AudioState.RequireNativeSoundPreferencesUnchanged923(snapshot),"changed caller cannot be accepted");
        Check(Read(snapshot.Apply(original),"Volume0")==0,"snapshot never aliases mutable writes");
        Check(File.ReadAllBytes(Path.Combine(fixture,"SYS4REG.INI")).AsSpan().SequenceEqual(ini)&&File.ReadAllBytes(Path.Combine(fixture,"SAVE/SAVE32.DAT")).AsSpan().SequenceEqual(dat),"immutable original bytes");
        File.WriteAllText(Path.Combine(output,"sound-preferences923.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_CURRENT_GLOBAL_PREFERENCES",checks,scope="Hidden diagnostic-muted physical owners, actual native C6 dispatch, original32 read-only preparation, C5 stored queries, copy/budget/owner/change refusal and two-generation effective settings. Synthetic caller/clock; no normal frames, native precedence acceptance, saving, process restart or Unity claim."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS preferences923: "+checks+" checks");
    }
}
