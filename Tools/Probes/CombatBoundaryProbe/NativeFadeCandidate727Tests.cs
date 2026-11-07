using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeFadeCandidate727Tests
{
    private sealed class Backend : ISys4NativeBgmFadeBackend
    {
        internal int Base=7100,Physical=7100;
        internal bool Playing=true;
        internal readonly List<string> Calls=new();
        public int ReadStoredBaseVolume(){Calls.Add("read");return Base;}
        public void SetBaseAndPhysicalVolume(int value){Calls.Add("set:"+value);Base=Physical=value;}
        public void StoreBaseVolume(int value){Calls.Add("store:"+value);Base=value;}
        public void ApplyPhysicalVolume(int value){Calls.Add("gain:"+value);Physical=value;}
        public void Start(int track,int loop){Calls.Add($"start:{track}:{loop}");Playing=true;}
        public bool IsPlaying(){Calls.Add("query");return Playing;}
        public void Stop(){Calls.Add("stop");Playing=false;}
    }
    internal static void Run(string output)
    {
        var checks=0;var cases=0;
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException(name);}
        static bool Equal(Sys4NativeBgmFade a,Sys4NativeBgmFade b)=>
            a.SourceFactor==b.SourceFactor&&a.TargetFactor==b.TargetFactor&&a.Progress==b.Progress&&
            a.Step==b.Step&&a.DesiredTrack==b.DesiredTrack&&a.LoopMode==b.LoopMode&&
            a.Control410==b.Control410&&a.LastAppliedPhysicalVolume==b.LastAppliedPhysicalVolume;
        foreach(var target in new[]{0,5000,10000,-1,int.MinValue,int.MaxValue})
        foreach(var step in new[]{0,1,10,-1,int.MinValue,int.MaxValue})
        foreach(var elapsed in new[]{-1,0,3,99,int.MinValue,int.MaxValue})
        {
            cases++;
            var liveBackend=new Backend();var live=new Sys4NativeBgmFade(liveBackend){DesiredTrack=14,LoopMode=1};
            live.Start(target,step);live.Advance(elapsed);
            liveBackend.Calls.Clear();var snapshot=live.CaptureForCandidate727();
            var candidateBackend=new Backend{Base=liveBackend.Base,Physical=liveBackend.Physical,Playing=liveBackend.Playing};
            var candidate=Sys4NativeBgmFade.CreateIsolatedCandidate727(snapshot,candidateBackend);
            Check(liveBackend.Calls.Count==0&&candidateBackend.Calls.Count==0,"capture/fork must have no backend effects");
            Check(Equal(live,candidate),"all eight fade fields must be copied without normalization");
            var rejected=false;try{Sys4NativeBgmFade.CreateIsolatedCandidate727(snapshot,liveBackend);}catch(InvalidOperationException){rejected=true;}
            Check(rejected&&liveBackend.Calls.Count==0,"live backend reuse must refuse before effects");
            // Both models receive equivalent explicit backend state. The fork
            // does not reconstruct it. Native force restart preserves418/41C.
            live.ForcePlay(4,1);candidate.ForcePlay(4,1);
            Check(Equal(live,candidate)&&liveBackend.Calls.SequenceEqual(candidateBackend.Calls),"native forced restart continuation parity");
            Check(candidate.Progress==snapshot.Progress&&candidate.Step==snapshot.Step,"B7 restart must retain signed progress/step");
            liveBackend.Calls.Clear();candidateBackend.Calls.Clear();
            live.Advance(0);candidate.Advance(0);
            Check(Equal(live,candidate)&&liveBackend.Calls.SequenceEqual(candidateBackend.Calls),"post-restart fade continuation parity");
            var untouched=Sys4NativeBgmFade.CreateIsolatedCandidate727(snapshot,new Backend());
            Check(untouched.Progress==snapshot.Progress&&untouched.DesiredTrack==snapshot.DesiredTrack&&
                untouched.LastAppliedPhysicalVolume==snapshot.LastAppliedPhysicalVolume,"immutable snapshot survives later source/candidate mutations");
            liveBackend.Calls.Clear();candidate.ForcePlay(14,0);
            Check(liveBackend.Calls.Count==0,"candidate operation cannot touch source backend");
        }
        var nullSnapshot=false;try{Sys4NativeBgmFade.CreateIsolatedCandidate727(null!,new Backend());}catch(ArgumentNullException){nullSnapshot=true;}
        Check(nullSnapshot,"null snapshot refusal");
        var fresh=new Sys4NativeBgmFade(new Backend()).CaptureForCandidate727();
        var nullBackend=false;try{Sys4NativeBgmFade.CreateIsolatedCandidate727(fresh,null!);}catch(ArgumentNullException){nullBackend=true;}
        Check(nullBackend,"null backend refusal");
        File.WriteAllText(Path.Combine(output,"native-fade-candidate727.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,cases,scope="isolated managed fade-owner snapshot and native force/advance continuation with explicitly equivalent mock backends",
            integration=false,actualResumedGameplay=false,
            remaining="1A1 transitive preservation/reset; manager timer/clock/flags, backend/config/resource state, candidate verification and adoption"
        },new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS fade-candidate727: {checks} checks/{cases} cases; no physical audio or load admission.");
    }
}
