using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeBgmFadeManagerTests
{
    private sealed class Backend : ISys4NativeBgmFadeBackend
    {
        internal int Base=10000,Physical=10000,Applies,Stops;
        public int ReadStoredBaseVolume()=>Base;
        public void SetBaseAndPhysicalVolume(int volume){Base=Physical=volume;}
        public void StoreBaseVolume(int volume)=>Base=volume;
        public void ApplyPhysicalVolume(int volume){Physical=volume;Applies++;}
        public void Start(int soundId,int loopMode){}
        public bool IsPlaying()=>true;
        public void Stop()=>Stops++;
    }
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string name)
        {checks++;if(!value)throw new InvalidOperationException("Native BGM fade manager: "+name);}
        foreach(var duration in new[]{-1000,-10,-1,0,1,9,10,999,1000,1001,10000,int.MaxValue,int.MinValue})
        foreach(var skip in new[]{false,true})
        {
            var flags=new Sys4TransitionState();if(skip)flags.SetNativeControlFlag(0x08000000);
            var backend=new Backend();var fade=new Sys4NativeBgmFade(backend);var manager=new Sys4NativeBgmFadeManager(fade,flags);
            var samples=0;manager.StartAuthored(5000,duration,()=>{samples++;return uint.MaxValue-5;});
            var scaled=duration<1000?duration/10:duration/100;
            Check(samples==(skip?0:1)&&fade.Step==(skip?duration:duration<1000?10:1),
                "skip has no scheduled clock sample, native raw/scaled step split");
            if(!skip)
                Check(manager.Duration==(scaled==0?1:scaled)&&manager.Origin==uint.MaxValue-5&&
                    (flags.NativeControlFlags&0x200)!=0,"native zero-duration normalization and scheduled200 ownership");
            else Check((flags.NativeControlFlags&0x200)==0&&backend.Applies==1,
                "skip forces one advance100 without creating scheduled fade flag");
        }
        foreach(var voiceFlag in new[]{false,true})
        foreach(var ended in new[]{false,true})
        foreach(var target in new[]{0,1})
        foreach(var activeFade in new[]{false,true})
        foreach(var voiceMode in new[]{0,1,2})
        {
            var flags=new Sys4TransitionState();if(voiceFlag)flags.SetNativeControlFlag(0x4000);
            if(activeFade)flags.SetNativeControlFlag(0x200);
            var backend=new Backend();var fade=new Sys4NativeBgmFade(backend);var manager=new Sys4NativeBgmFadeManager(fade,flags);
            var queries=0;var samples=0;
            var started=manager.TryBeginVoiceRestoration(()=>{queries++;return ended;},target,voiceMode,()=>{samples++;return 100;});
            var expected=voiceFlag&&ended&&target!=0&&!activeFade&&(voiceMode&1)==0;
            Check(started==expected&&queries==(voiceFlag?1:0)&&samples==(expected?1:0),
                "actual voice completion query order and all native4000/200/72094/72098 guards");
            if(expected)Check((flags.NativeControlFlags&0x4000)==0&&(flags.NativeControlFlags&0x200)!=0&&
                fade.TargetFactor==10000&&fade.Step==1&&manager.Duration==10,"restoration arms native10ms step1 envelope");
        }
        {
            var flags=new Sys4TransitionState();var backend=new Backend();var fade=new Sys4NativeBgmFade(backend);
            var manager=new Sys4NativeBgmFadeManager(fade,flags);uint now=uint.MaxValue-5;
            manager.StartAuthored(0,1000,()=>now);
            now=4;
            Check(!manager.Advance(()=>now)&&backend.Applies==0&&fade.Progress==0,"wrapped exact10ms periodic equality does not fire");
            now=5;
            Check(manager.Advance(()=>now)&&fade.Progress==1&&backend.Physical==9900,"strict11ms periodic query advances one native fade tick");
            now=unchecked(uint.MaxValue-5+1001u);
            Check(manager.Advance(()=>now)&&fade.Progress==100&&backend.Physical==0&&backend.Stops==1&&
                (flags.NativeControlFlags&0x200)==0,"elapsed native ticks complete zero target and clear200 after stop");
            Check(!manager.Advance(()=>throw new Exception("no clock when inactive")),"inactive manager never samples clock");
        }
        {
            var flags=new Sys4TransitionState();flags.SetNativeControlFlag(0x08000200);
            var backend=new Backend();var fade=new Sys4NativeBgmFade(backend);
            var manager=new Sys4NativeBgmFadeManager(fade,flags);
            manager.StartAuthored(5000,1,()=>throw new Exception("skip does not sample clock"));
            Check((flags.NativeControlFlags&0x200)!=0&&backend.Applies==1,
                "skip-forced completion preserves already-set200 until reached periodic manager handles it");
        }
        File.WriteAllText(Path.Combine(output,"native-bgm-fade-manager-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,
            nativeEvidence="BgmFadeOwnerContract/0041E550,NativeFlaggedFlush143/00411A40@0041206C..004120EC",
            scope="raw-duration scaling/skip path, strict periodic timer/wrap,4000 actual voice-ended query order and restoration guards",
            remaining="actual audio backend/journal and Unity mixer/session activation"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
