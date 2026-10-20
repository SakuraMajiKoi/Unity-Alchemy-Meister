using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
// 662: native 0xC6/0x1BA sound-setting dispatch on the shared Sound owner (synthetic owners; no device).
internal static class SoundSettings662Tests
{
    private sealed class Pcm:ISys4NativePcmSound
    {
        internal readonly List<string> Calls=new();internal Sys4NativeSoundBankProtocol? Protocol;
        public int Query(int channel)=>0;
        public int ReadChannelBaseVolume(int channel)=>Protocol!.ReadBaseVolume(channel);
        public void StoreChannelBaseVolume(int channel,int volume)=>Protocol!.StoreBaseVolume(channel,volume);
        public int SetChannelVolume(int channel,int volume){Calls.Add("set"+channel+"="+volume);return Protocol!.SetBaseAndPhysicalVolume(channel,volume);}
        public int ApplyChannelVolume(int channel,int volume)=>throw new InvalidOperationException();
        public int LoadChannel(int channel,object catalog,object resolvedSource)=>throw new InvalidOperationException();
        public int StartChannel(int channel,int mode)=>throw new InvalidOperationException();
        public int StopChannel(int channel){Calls.Add("stop"+channel);return 1;}
    }
    private sealed class Bgm:ISys4NativeBgmFadeBackend
    {
        internal readonly List<string> Calls=new();internal int Stored=10000;
        public int ReadStoredBaseVolume()=>Stored;
        public void SetBaseAndPhysicalVolume(int volume){Calls.Add("vol"+volume);Stored=volume;}
        public void StoreBaseVolume(int volume)=>Stored=volume;
        public void ApplyPhysicalVolume(int volume)=>Calls.Add("apply"+volume);
        public void Start(int soundId,int loopMode)=>Calls.Add("start"+soundId+"/"+loopMode);
        public bool IsPlaying()=>true;
        public void Stop()=>Calls.Add("stop");
    }
    internal static void Run(string output)
    {
        var checks=0;void Check(bool value,string why){checks++;if(!value)throw new Exception("SoundSettings662: "+why);}
        bool Refused(Action a){try{a();return false;}catch(NotSupportedException){return true;}}
        var applied=new List<(int Channel,int Volume)>();
        var protocol=new Sys4NativeSoundBankProtocol((c,s)=>{},(c,m)=>{},(c,v)=>{applied.Add((c,v));return 1;});
        var pcm=new Pcm{Protocol=protocol};var se=new Sys4NativeSeManager();se.Bind(new object(),pcm,null);
        var voice=new Sys4VoiceTextPlaybackState();var movies=0;uint flags=0;
        var bgm=new Bgm();var music=new Sys4NativeMusicBackends(bgm,2);
        var audio=new Sys4AudioState();audio.AttachNativeBgmBackend(music,new Sys4TransitionState(),()=>0u);
        var fade=audio.NativeBgm!;fade.DesiredTrack=5;fade.LoopMode=1;
        var settings=new Sys4NativeSoundSettings(protocol,pcm,se,voice,()=>movies,()=>flags,2,music,()=>audio.NativeBgm);
        audio.AttachNativeSoundSettings(settings);
        // Bank2: +72080 then 0048B2F0(i,v) for i=0..9 (each applies physically through 0048ACD0).
        Check(audio.TrySetNativeVolumeBank(2,5000),"bank2 accepted");
        Check(pcm.Calls.SequenceEqual(Enumerable.Range(0,10).Select(i=>"set"+i+"=5000"))&&settings.SeVolume72080==5000,"SE volume sets channels0..9 in order");
        Check(applied.Select(a=>a.Channel).SequenceEqual(Enumerable.Range(0,10))&&applied.All(a=>a.Volume==5000),"SE volume applies physically");
        pcm.Calls.Clear();applied.Clear();
        Check(audio.TrySetNativeVolumeBank(3,7500)&&pcm.Calls.SequenceEqual(new[]{"set12=7500"})&&settings.VoiceVolume72084==7500,"voice volume sets channel12");
        applied.Clear();
        // Bank0: 0048B2B0 stores +530, reapplies 0..12 ascending with each base volume.
        Check(audio.TrySetNativeVolumeBank(0,2500)&&protocol.Master530==2500,"master stored at Sound+530");
        Check(applied.Select(a=>a.Channel).SequenceEqual(Enumerable.Range(0,13)),"master reapplies all 13 channels ascending");
        Check(applied.Take(10).All(a=>a.Volume==5000)&&applied[10].Volume==10000&&applied[11].Volume==10000&&applied[12].Volume==7500,"master reapplies each stored base volume");
        Check(audio.TryGetNativeVolumeBank(0,out var stored0)&&stored0==2500,"query returns stored bank0");
        // Enables.
        pcm.Calls.Clear();
        Check(audio.TrySetNativeEnableBank(2,1)&&pcm.Calls.Count==0&&se.Enabled414==1,"SE enable when enabled is unchanged");
        Check(audio.TrySetNativeEnableBank(2,0)&&pcm.Calls.SequenceEqual(Enumerable.Range(0,10).Select(i=>"stop"+i))&&se.Enabled414==0,"SE disable stops channels0..9 then clears +414");
        pcm.Calls.Clear();
        Check(audio.TrySetNativeEnableBank(2,7)&&pcm.Calls.Count==0&&se.Enabled414==1,"SE re-enable sets +414=1 without stops");
        Check(voice.NativeField14914==0&&audio.TrySetNativeEnableBank(3,1)&&voice.NativeField14914==1&&pcm.Calls.Count==0,"voice enable from canonical 0 sets +14914");
        Check(audio.TrySetNativeEnableBank(3,0)&&voice.NativeField14914==0&&pcm.Calls.Count==0,"voice disable with unbound +14908 does not stop channel12");
        Check(audio.TrySetNativeEnableBank(1,1),"music enable with non-negative selector returns unchanged");
        Check(audio.TryGetNativeEnableBank(1,out var musicOn)&&musicOn==1,"0xC7 music query maps stored selector>=0 to 1");
        // Music Off/On: 004083C0 on the music base (selector -3 reaches the shared null backend 0057E35C).
        Check(bgm.Calls.Count==0,"music untouched so far");
        movies=1;Check(Refused(()=>audio.TrySetNativeEnableBank(1,0))&&music.Selector408==2&&settings.StoredMusic==2&&bgm.Calls.Count==0,"music disable with a current movie refuses before any change");movies=0;
        Check(audio.TrySetNativeEnableBank(1,0)&&bgm.Calls.SequenceEqual(new[]{"stop"}),"music disable stops PCM (00469DC0) and starts only the null backend");
        Check(music.Selector408==-1&&settings.StoredMusic==-1&&fade.DesiredTrack==5&&fade.LoopMode==1&&fade.SourceFactor==10000&&fade.TargetFactor==10000&&fade.Control410==0,"music disable restores desired track, selector-3, 0046A1F0 factors");
        Check(audio.TryGetNativeEnableBank(1,out var off)&&off==0&&audio.TryGetNativeStoredMusic(out var storedOff)&&storedOff==-1,"0xC7 music query and stored selector report off");
        bgm.Calls.Clear();Check(audio.TrySetNativeEnableBank(1,0)&&bgm.Calls.Count==0,"music disable when disabled returns unchanged");
        Check(audio.TrySetNativeVolumeBank(1,3000)&&bgm.Calls.SequenceEqual(new[]{"vol3000"})&&music.Null.Field538==3000,"music volume while off reaches PCM (paired [+440+4*sel]) and null +538 (00469DF0)");
        bgm.Calls.Clear();fade.Play(9,1);Check(bgm.Calls.Count==0&&fade.DesiredTrack==9,"music play while off reaches only the null backend");
        Check(audio.TrySetNativeEnableBank(1,1)&&bgm.Calls.SequenceEqual(new[]{"start9/1"})&&music.Selector408==2&&settings.StoredMusic==2,"music enable restarts the retained desired track on PCM");
        bgm.Calls.Clear();Check(audio.TrySetNativeVolumeBank(1,4000)&&bgm.Calls.SequenceEqual(new[]{"vol4000"})&&music.Null.Field538==4000,"music volume while on sets null then PCM");
        bgm.Calls.Clear();fade.Stop();bgm.Calls.Clear();
        Check(audio.TrySetNativeEnableBank(1,0)&&bgm.Calls.SequenceEqual(new[]{"stop"})&&fade.DesiredTrack==0,"music disable with no desired track: PCM stop, then 0046A1F0 stops the null backend");
        Check(audio.TrySetNativeEnableBank(1,1)&&bgm.Calls.SequenceEqual(new[]{"stop","stop"}),"music enable with no desired track stops PCM without starting");
        Check(Refused(()=>audio.TrySetNativeEnableBank(4,1)),"movie enable fails closed");
        // Movie propagation is not attached: any current movie or dependent-movie flag refuses.
        movies=1;Check(Refused(()=>audio.TrySetNativeVolumeBank(2,1)),"current movie refuses");movies=0;
        flags=0x2000;Check(Refused(()=>audio.TrySetNativeVolumeBank(0,1)),"dependent movie flag refuses");flags=0;
        Check(settings.StoredWrites.Select(w=>w.Key).SequenceEqual(new[]{"sound_Volume2","sound_Volume3","sound_Volume0","sound_SE","sound_SE","sound_Voice","sound_Voice","sound_Music","sound_Volume1","sound_Music","sound_Volume1","sound_Music","sound_Music","sound_Volume2","sound_Volume0"}),"stored writes in native order, memory only");
        // 663B: canonical sessions bind the music base through the clock journal (BoundBgm). The 00469DF0 paired write
        // must reach PCM through that wrapper too (663A user test: volume set while music was off was lost).
        {
            var bgmJ=new Bgm();var musicJ=new Sys4NativeMusicBackends(bgmJ,2);var record=WorkspaceHostClockJournal.Record(0,0,()=>100,_=>{});
            var bound=record.Clock.BindBgm(()=>0,musicJ);var audioJ=new Sys4AudioState();audioJ.AttachNativeBgmBackend(bound,new Sys4TransitionState(),()=>0u);
            var fadeJ=audioJ.NativeBgm!;fadeJ.DesiredTrack=14;fadeJ.LoopMode=1;
            audioJ.AttachNativeSoundSettings(new Sys4NativeSoundSettings(protocol,pcm,se,voice,()=>0,()=>0,2,musicJ,()=>audioJ.NativeBgm));
            Check(audioJ.TrySetNativeEnableBank(1,0)&&musicJ.Selector408==-1&&bgmJ.Calls.SequenceEqual(new[]{"stop"}),"journal-bound music disable");
            Check(audioJ.TryGetNativeVolumeBank(1,out var offFirst)&&offFirst==10000,"0xC5 bank1 while off answers the stored volume captured before the first Music Off, not the null backend");
            bgmJ.Calls.Clear();
            Check(audioJ.TrySetNativeVolumeBank(1,2500)&&bgmJ.Calls.SequenceEqual(new[]{"vol2500"})&&musicJ.Null.Field538==2500,"journal-bound music volume while off reaches PCM and null");
            Check(audioJ.TryGetNativeVolumeBank(1,out var offShown)&&offShown==2500,"journal-bound volume query while off shows the new value");
            bgmJ.Calls.Clear();
            Check(audioJ.TrySetNativeEnableBank(1,1)&&bgmJ.Calls.SequenceEqual(new[]{"start14/1"})&&audioJ.TryGetNativeVolumeBank(1,out var onShown)&&onShown==2500&&bgmJ.Stored==2500,"journal-bound re-enable plays at the volume set while off");
            // A wrapper around a backend without selection (title/legacy, fallback) records no paired write.
            var plainLive=new Bgm();var record2=WorkspaceHostClockJournal.Record(0,0,()=>100,_=>{});var bound2=record2.Clock.BindBgm(()=>0,plainLive);
            var audio2=new Sys4AudioState();audio2.AttachNativeBgmBackend(bound2,new Sys4TransitionState(),()=>0u);
            Check(!((ISys4NativePairedMusicVolume)bound2).HasPairedVolume&&audio2.TrySetNativeVolumeBank(1,4000)&&plainLive.Calls.SequenceEqual(new[]{"vol4000"}),"non-selecting backend keeps the single current write");
        }
        // Without settings (legacy/title VM), banks only store.
        var plain=new Sys4AudioState();Check(plain.TrySetNativeVolumeBank(2,1)&&plain.TrySetNativeEnableBank(1,0),"unattached audio state unchanged");
        File.WriteAllText(Path.Combine(output,"sound-settings662.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Synthetic owners: 0xC6/0x1BA native dispatch order on Sound protocol, SE manager, voice fields and the music base selector (PCM/null backend). No device, audible output, movie propagation or Unity integration."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS "+checks+" sound-setting checks");
    }
}
