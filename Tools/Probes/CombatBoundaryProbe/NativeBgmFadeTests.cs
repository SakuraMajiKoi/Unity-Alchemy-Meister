using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeBgmFadeTests
{
    private sealed class Backend : ISys4NativeBgmFadeBackend
    {
        internal int Base=7500,Physical=7500;internal bool Playing=true,StartSucceeds=true;
        internal readonly List<string> Calls=new();
        public int ReadStoredBaseVolume(){Calls.Add("read-base");return Base;}
        public void SetBaseAndPhysicalVolume(int volume){Calls.Add($"set-base:{volume}");Base=Physical=volume;}
        public void StoreBaseVolume(int volume){Calls.Add($"store-base:{volume}");Base=volume;}
        public void ApplyPhysicalVolume(int volume){Calls.Add($"physical:{volume}");Physical=volume;}
        public void Start(int soundId,int loopMode){Calls.Add($"start:{soundId}:{loopMode}");Playing=StartSucceeds;}
        public bool IsPlaying(){Calls.Add("playing");return Playing;}
        public void Stop(){Calls.Add("stop");Playing=false;}
    }
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string name)
        {checks++;if(!value)throw new InvalidOperationException("Native BGM fade: "+name);}
        foreach(var target in new[]{0,1,5000,10000,-1,int.MinValue,int.MaxValue})
        foreach(var step in new[]{0,1,10,-1,int.MinValue,int.MaxValue})
        foreach(var ticks in new[]{-1,0,1,9,99,100,int.MinValue,int.MaxValue})
        foreach(var baseVolume in new[]{0,1,5000,10000,-1,int.MinValue,int.MaxValue})
        {
            var backend=new Backend{Base=baseVolume};var fade=new Sys4NativeBgmFade(backend);fade.Start(target,step);
            // Native IMUL/ADD32 oracle: long intermediates reduced to signed32
            // before each division, never widened interpolation or float gain.
            static int Wrap(long value)=>unchecked((int)(uint)(value&0xFFFFFFFFL));
            var progress=Wrap(Wrap((long)ticks+1)*(long)step);if(progress>99)progress=100;
            var numerator=Wrap(Wrap((100L-progress)*10000L)+(long)Wrap((long)target*progress));
            var factor=numerator/100;
            var physical=Wrap((long)baseVolume*factor)/10000;
            var active=fade.Advance(ticks);
            Check(fade.Progress==progress&&fade.LastAppliedPhysicalVolume==physical&&active==(progress<100),
                "signed wrap, two-stage truncation, +1 tick and signed upper clamp");
            Check(backend.Base==baseVolume&&backend.Physical==physical&&
                fade.SourceFactor==(progress>=100?target:10000),"physical fade never overwrites stored base");
            Check(backend.Calls.Last()==(progress>=100&&target==0?"stop":$"physical:{physical}"),
                "completion target0 stops only after final physical gain");
        }
        {
            var backend=new Backend();var fade=new Sys4NativeBgmFade(backend){DesiredTrack=29,LoopMode=1};
            fade.Start(5000,1);backend.Calls.Clear();
            Check(fade.Advance(0)&&fade.Progress==1&&backend.Physical==7462&&backend.Base==7500,
                "first native tick interpolates1 percent and preserves base");
            Check(fade.Advance(98)==false&&fade.SourceFactor==5000&&backend.Physical==3750,
                "native99 subsequent ticks finish exact factor5000");
            fade.Start(10000,1);fade.Advance(0);
            Check(backend.Physical==3787&&fade.SourceFactor==5000,"voice restoration begins from completed duck factor");
        }
        {
            var backend=new Backend();var fade=new Sys4NativeBgmFade(backend){DesiredTrack=29,LoopMode=1};
            fade.Start(0,100);Check(fade.DesiredTrack==0&&backend.Playing,"fade start0 clears desired track while backend still plays");
            fade.Advance(0);Check(!backend.Playing&&fade.SourceFactor==0,"fade completion0 stops backend");
            fade.DesiredTrack=29;backend.Calls.Clear();fade.Start(10000,1);
            Check(backend.Calls.SequenceEqual(new[]{"read-base","set-base:0","start:29:1","store-base:7500","playing"})&&
                backend.Base==7500&&backend.Physical==0,"restart at zero applies physical0 but restores stored base via separate slot24");
        }
        foreach(var succeeds in new[]{false,true})
        {
            var backend=new Backend{Playing=false,StartSucceeds=succeeds};
            var fade=new Sys4NativeBgmFade(backend){DesiredTrack=29,LoopMode=1};fade.Start(10000,1);
            Check(backend.Calls.SequenceEqual(new[]{"playing","read-base","set-base:0","start:29:1","store-base:7500"})&&
                fade.SourceFactor==0&&backend.Base==7500,"absent-playing branch starts at zero regardless of start outcome");
        }
        {
            var backend=new Backend();var fade=new Sys4NativeBgmFade(backend);
            fade.Start(0,100);fade.Advance(0);fade.DesiredTrack=29;fade.LoopMode=1;
            backend.StartSucceeds=false;backend.Calls.Clear();fade.Start(10000,1);
            Check(backend.Calls.SequenceEqual(new[]{"read-base","set-base:0","start:29:1","store-base:7500","playing",
                "read-base","set-base:0","start:29:1","store-base:7500"})&&backend.Base==7500&&backend.Physical==0,
                "failed source0 restart preserves both native ordered attempts without coalescing");
        }
        {
            var backend=new Backend();var fade=new Sys4NativeBgmFade(backend);
            fade.Play(29,1);Check(fade.DesiredTrack==29&&fade.LoopMode==1&&backend.Calls.Last()=="start:29:1","direct play publishes track/loop");
            var calls=backend.Calls.Count;fade.Play(29,1);Check(backend.Calls.Count==calls,"same nonzero track and loop reuse");
            fade.Start(5000,1);fade.Advance(3);backend.Calls.Clear();fade.Play(0,0);
            Check(fade.DesiredTrack==29&&fade.LoopMode==0&&fade.SourceFactor==10000&&fade.TargetFactor==10000&&
                fade.Progress==4&&backend.Calls.SequenceEqual(new[]{"start:29:0"}),"zero restarts retained track and resets factors while preserving progress418");
            backend.Calls.Clear();fade.Play(29,1);Check(backend.Calls.SequenceEqual(new[]{"start:29:1"}),"changed loop restarts same track");
            fade.Start(0,100);fade.Advance(0);
            Check(fade.Progress==100&&fade.DesiredTrack==0&&fade.SourceFactor==0,"native stop retains completed progress418");
            backend.Calls.Clear();fade.Play(0,-1);
            Check(fade.DesiredTrack==0&&fade.LoopMode==-1&&fade.SourceFactor==0&&fade.TargetFactor==0&&
                backend.Calls.SequenceEqual(new[]{"stop"}),"zero with no retained track stops without resetting factors");
        }
        File.WriteAllText(Path.Combine(output,"native-bgm-fade-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,audibleComparisonPerformed=false,
            nativeEvidence="BgmFadeStart/00469F80,BgmVolumeDetails/0046A0C0,BgmFullBackendTables",
            scope="native factor/base/applied-gain state, wrapped arithmetic, ordered zero-onset/base restore/stop and duck restoration start",
            remaining="native200 deadline manager, actual PCM backend request/completion journal, Unity mixer and voice restoration/session integration"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
