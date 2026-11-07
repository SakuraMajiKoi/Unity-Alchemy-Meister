using System.Text;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;

internal static class NativeSoundStartup725Tests
{
    private sealed class ExistingChannel:ISys4NativeSoundBankChannel
    {
        public int Playing2460=>throw new Exception("No physical query permitted");
        public int Start(int mode)=>throw new Exception();public int Stop()=>throw new Exception();public int Resume()=>throw new Exception();
        public void SeekTime(int ms)=>throw new Exception();public int Refill(int n)=>throw new Exception();
    }
    private sealed class Pcm:ISys4NativePcmSound
    {
        internal Sys4NativeSoundBankProtocol Protocol=null!;
        public int Query(int c)=>0;
        public int ReadChannelBaseVolume(int c)=>Protocol.ReadBaseVolume(c);
        public void StoreChannelBaseVolume(int c,int v)=>Protocol.StoreBaseVolume(c,v);
        public int SetChannelVolume(int c,int v)=>Protocol.SetBaseAndPhysicalVolume(c,v);
        public int ApplyChannelVolume(int c,int v)=>throw new InvalidOperationException();
        public int LoadChannel(int c,object catalog,object source)=>throw new InvalidOperationException();
        public int StartChannel(int c,int mode)=>throw new InvalidOperationException();
        public int StopChannel(int c)=>throw new InvalidOperationException();
    }
    private sealed class Music:ISys4NativeBgmFadeBackend
    {
        internal readonly List<string> Log;internal int Stored=10000;
        internal Music(List<string> log){Log=log;}
        public int ReadStoredBaseVolume()=>Stored;
        public void SetBaseAndPhysicalVolume(int v){Stored=v;Log.Add("music:"+v);}
        public void StoreBaseVolume(int v)=>Stored=v;
        public void ApplyPhysicalVolume(int v)=>throw new InvalidOperationException();
        public void Start(int id,int mode)=>throw new InvalidOperationException();
        public bool IsPlaying()=>false;
        public void Stop()=>throw new InvalidOperationException();
    }
    private static readonly string[] Required={"Sound","Music","SE","Voice","Volume0","Volume1","Volume2","Volume3","Volume4"};
    private static Sys4NativeStartupSoundConfig Input(int[] values,string? omit=null)
    {
        string text="[sound]\n"+string.Join("",Required.Select((key,n)=>key==omit?"":key+"="+values[n].ToString(System.Globalization.CultureInfo.InvariantCulture)+"\n"));
        return Sys4NativeStartupSoundConfig.FromCompleteStoredInput725(Sys4NativeSoundInput724.Read(Sys4NativeSettings710.Read(Encoding.ASCII.GetBytes(text))));
    }
    internal static void Run(string root,string output,bool storedBoot726=false)
    {
        Directory.CreateDirectory(output);int checks=0,cases=0;var physical=new List<object>();
        void Check(bool yes,string why){if(!yes)throw new InvalidDataException("Startup725: "+why);checks++;}
        void Refuse(Action a,string why){try{a();}catch(Exception e)when(e is InvalidOperationException or NotSupportedException){checks++;return;}throw new InvalidDataException("Expected refusal: "+why);}
        int[] seed={1,2,1,1,6100,7100,10000,10000,-1};
        foreach(string key in Required)Refuse(()=>Input(seed,key),"missing required field before host effects");
        foreach(int mask in Enumerable.Range(0,32))
        {
            int[] values=(int[])seed.Clone();for(int n=0;n<5;n++)values[n+4]=(mask&(1<<n))==0?-1:1000+n*1300;
            values[2]=mask%3==0?0:-2;values[3]=mask%2==0?0:2;
            var profile=Input(values);var log=new List<string>();Sys4NativeSoundBankProtocol protocol=null!;
            protocol=new Sys4NativeSoundBankProtocol((c,s)=>throw new Exception("invalid"),(c,m)=>throw new Exception("unavailable"),(c,v)=>{log.Add("gain:"+c+":"+v+":"+protocol.Master530);return 1;});
            var pcm=new Pcm{Protocol=protocol};var music=new Music(log);var backends=new Sys4NativeMusicBackends(music,2);var se=new Sys4NativeSeManager();var voice=new Sys4VoiceTextPlaybackState();
            var settings=new Sys4NativeSoundSettings(protocol,pcm,se,voice,()=>0,()=>0,2,backends,()=>null);
            Array.Fill(profile.Volume,int.MaxValue); //legacy public array cannot alter stored snapshot
            settings.ApplyStoredStartup725(profile);
            var expected=new List<string>();int master=values[4]>=0?values[4]:10000;
            if(values[4]>=0)for(int c=0;c<13;c++)expected.Add("gain:"+c+":10000:"+master);
            if(values[5]>=0)expected.Add("music:"+values[5]);
            if(values[6]>=0)for(int c=0;c<10;c++)expected.Add("gain:"+c+":"+values[6]+":"+master);
            if(values[7]>=0)expected.Add("gain:12:"+values[7]+":"+master);
            Check(log.SequenceEqual(expected),"independent ordered master/music/SE/voice equation");
            Check(protocol.Master530==master&&settings.StoredWrites.Count==0,"startup is no C6configuration write");
            Check(settings.StoredMusicVolume==values[5]&&backends.Null.Field538==(values[5]>=0?values[5]:0)&&music.Stored==(values[5]>=0?values[5]:10000),"raw stored bank1 and paired/current gains distinct");
            Check(se.Enabled414==(values[2]!=0?1:0)&&voice.NativeField14914==(values[3]!=0?1:0),"enable normalized before gains");
            Check(settings.SeVolume72080==(values[6]>=0?(int?)values[6]:null)&&settings.VoiceVolume72084==(values[7]>=0?(int?)values[7]:null)&&settings.MovieVolume72088==(values[8]>=0?(int?)values[8]:null),"negative categories preserve unknown and nonnegative categories publish same owner");
            int prior=log.Count;Refuse(()=>settings.ApplyStoredStartup725(profile),"duplicate startup refused");Check(log.Count==prior,"duplicate has no partial effects");cases++;
        }
        {
            var log=new List<string>();var protocol=new Sys4NativeSoundBankProtocol((c,s)=>{},(c,m)=>{},(c,v)=>{log.Add("unexpected");return 1;});var pcm=new Pcm{Protocol=protocol};var music=new Sys4NativeMusicBackends(new Music(log),2);var se=new Sys4NativeSeManager();var voice=new Sys4VoiceTextPlaybackState();int movies=1;
            var settings=new Sys4NativeSoundSettings(protocol,pcm,se,voice,()=>movies,()=>0,2,music,()=>null);Refuse(()=>settings.ApplyStoredStartup725(Input(seed)),"movie propagation unavailable before effects");Check(log.Count==0&&settings.StoredWrites.Count==0&&settings.StoredMusicVolume==null,"movie refusal atomic");
            movies=0;foreach(int sound in new[]{0,2}){int[] unsupported=(int[])seed.Clone();unsupported[0]=sound;Refuse(()=>settings.ApplyStoredStartup725(Input(unsupported)),"unsupported boot profile refused");}
            foreach(int selector in new[]{-1,0,1,3}){int[] unsupported=(int[])seed.Clone();unsupported[1]=selector;Refuse(()=>settings.ApplyStoredStartup725(Input(unsupported)),"unsupported selector refused");}
            Check(log.Count==0,"unsupported profiles do not touch owners");settings.SetVolume(4,7);Refuse(()=>settings.ApplyStoredStartup725(Input(seed)),"cannot overwrite an active settings owner");
        }
        {
            int effects=0;var protocol=new Sys4NativeSoundBankProtocol((c,s)=>{},(c,m)=>{},(c,v)=>{effects++;return 1;});var pcm=new Pcm{Protocol=protocol};var music=new Sys4NativeMusicBackends(new Music(new List<string>()),2);Sys4NativeBgmFade? fade=null;
            var settings=new Sys4NativeSoundSettings(protocol,pcm,new Sys4NativeSeManager(),new Sys4VoiceTextPlaybackState(),()=>0,()=>0,2,music,()=>fade);
            for(int c=0;c<13;c++)
            {
                protocol.AdoptKnownChannel(c,new ExistingChannel());Refuse(()=>settings.ApplyStoredStartup725(Input(seed)),"existing channel refused before playback query/effect");protocol.AdoptKnownChannel(c,null);
                protocol.AdoptKnownPendingSeek(c,1);Refuse(()=>settings.ApplyStoredStartup725(Input(seed)),"pending channel work refused");protocol.AdoptKnownPendingSeek(c,0);
            }
            fade=new Sys4NativeBgmFade(music);Refuse(()=>settings.ApplyStoredStartup725(Input(seed)),"already attached facade refused");Check(effects==0&&settings.StoredMusicVolume==null,"new wrapper cannot reset existing graph");
        }
        {
            int count=0;var protocol=new Sys4NativeSoundBankProtocol((c,s)=>{},(c,m)=>{},(c,v)=>{if(++count==3)throw new InvalidOperationException("owned synthetic apply fault");return 1;});var pcm=new Pcm{Protocol=protocol};var music=new Sys4NativeMusicBackends(new Music(new List<string>()),2);
            var settings=new Sys4NativeSoundSettings(protocol,pcm,new Sys4NativeSeManager(),new Sys4VoiceTextPlaybackState(),()=>0,()=>0,2,music,()=>null);
            Refuse(()=>settings.ApplyStoredStartup725(Input(seed)),"host failure surfaces");Refuse(()=>settings.ApplyStoredStartup725(Input(seed)),"failed startup cannot be retried as fresh");Check(count==3,"no repeated partial host effects");
        }
        //Real shared Sound owners, hidden window, diagnostic mute. Explicit
        //known first-run boot profile; original preferences/merge/fade/VM-load
        //integration remain unproved. Only nonprotected numeric music IDs.
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));byte[] authored=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();
        string worker=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe"),codec=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/x86/ogg_codec_candidate382.dll");
        const string WorkerSha="e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b";
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        {
            string iniPath=Path.Combine(root,corpus,"SYS4REG.INI");byte[] ini=File.ReadAllBytes(iniPath);var input=Sys4NativeSoundInput724.Read(Sys4NativeSettings710.Read(ini));var profile=Sys4NativeStartupSoundConfig.FromCompleteStoredInput725(input);
            string path=Directory.EnumerateFiles(Path.Combine(root,corpus,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(p=>p,StringComparer.Ordinal).First();byte[] file=File.ReadAllBytes(path);var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(file,64*1024*1024));
            using(var sound=new Sys4CanonicalSoundHost(vfs,authored,worker,WorkerSha,codec,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,storedBoot726?input:null))
            {
                Check(sound.Config.Music==profile.Music&&sound.Bank.DiagnosticMute&&sound.BootResult==1,"explicit existing first-run PCM boot matches supplied selector, not original preference proof");
                if(storedBoot726)
                {
                    var preferences=Sys4NativeSoundPreferences.FromCompleteStoredInput726(input);var actual=sound.BootPreferences726;
                    Check(sound.StoredBootInput726&&actual.Sound==preferences.Sound&&actual.UseDirectSound==preferences.UseDirectSound&&actual.UseDirectSoundEmuration==preferences.UseDirectSoundEmuration&&actual.CooperativeLevel==preferences.CooperativeLevel,"actual canonical boot consumes supplied original preference tuple");
                }
                else Check(!sound.StoredBootInput726,"legacy first-run boot remains distinct");
                var audio=new Sys4AudioState();
                var voice=new Sys4VoiceTextPlaybackState();var settings=new Sys4NativeSoundSettings(sound.Protocol,sound.PcmSound,sound.Se,voice,()=>0,()=>0,profile.Music,sound.Music as Sys4NativeMusicBackends,()=>audio.NativeBgm);
                settings.ApplyStoredStartup725(profile);
                audio.RestoreNativeSavedMusicTrack724(slot.MusicTrack724);audio.AttachNativeBgmBackend(sound.Music,new Sys4TransitionState(),()=>throw new Exception("No clock sample admitted"));
                Check(sound.Protocol.Master530==profile.StoredVolume725(0)&&sound.Protocol.ReadBaseVolume(11)==profile.StoredVolume725(1)&&sound.Music.ReadStoredBaseVolume()==profile.StoredVolume725(1),"actual Sound master/channel11/stored music gains from originalINI input");
                Check(settings.StoredWrites.Count==0&&settings.SeVolume72080==profile.StoredVolume725(2)&&settings.VoiceVolume72084==profile.StoredVolume725(3)&&settings.MovieVolume72088==null,"same category/settings owners; no config writes or invented negative-bank4 state");
                Check(sound.PrepareMusic(slot.MusicTrack724,1,out var complete)&&complete!=null&&complete.Wait(60000)&&complete.IsCompletedSuccessfully,"selected saved music first buffer prepared before immediate start");
                audio.PlayNativeBgmLoop724(0);Check(sound.Protocol.ReadKnownChannel(11)!=null&&audio.BgmSoundId==slot.MusicTrack724&&audio.BgmBackendStartCount==1,"actual muted PCM starts retained saved track on same native owner");
                Check(sound.Bank.WorkerFailure==null&&sound.Bank.DiagnosticMute,"physical audio worker healthy/muted");
                physical.Add(new{corpus,track=slot.MusicTrack724,master=sound.Protocol.Master530,music=sound.Protocol.ReadBaseVolume(11),settingsWrites=settings.StoredWrites.Count,diagnosticMute=true,storedBoot726});
            }
            Check(File.ReadAllBytes(iniPath).AsSpan().SequenceEqual(ini)&&File.ReadAllBytes(path).AsSpan().SequenceEqual(file),"original inputs unchanged after sound retirement");
        }
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_PHYSICAL_MUTED",checks,cases,physical,scope=storedBoot726?"Same-owner muted PCM starts with explicit complete original boot preferences and725gains;music configuration still known first-run selector matches observed input. No missing-key/default merge/full config/host200/fade/load callback/adoption/Unity/rendered2s acceptance.":"Explicit complete stored-input projection/native startup gain order and same-owner muted PCM starts; first-run boot only, no original preferences/merge/host200/fade/load callback/session adoption/Unity/rendered2s acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS stored-sound725: {checks} checks/{cases} gain masks; two muted physical saved-track starts with original input gains; full callback remains refused.");
    }
}
