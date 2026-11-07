namespace Kamidori.Scripting
{
internal interface ISys4NativeBgmFadeBackend
{
    int ReadStoredBaseVolume();
    void SetBaseAndPhysicalVolume(int volume);
    void StoreBaseVolume(int volume);
    void ApplyPhysicalVolume(int volume);
    void Start(int soundId,int loopMode);
    bool IsPlaying();
    void Stop();
}
// Native00469F80/0046A0C0. Backend slot18 base and slot1C applied gain are
// distinct. Scheduling remains the native200/636DC manager owner's job.
internal sealed class Sys4NativeBgmFade
{
    private readonly ISys4NativeBgmFadeBackend backend;
    internal int SourceFactor {get;private set;}=10000;
    internal int TargetFactor {get;private set;}=10000;
    internal int Progress {get;private set;}
    internal int Step {get;private set;}
    internal int DesiredTrack {get;set;}
    internal int LoopMode {get;set;}
    internal int Control410 {get;private set;} //00469C00 initializes this field to0.
    internal int LastAppliedPhysicalVolume {get;private set;}
    internal Sys4NativeBgmFade(ISys4NativeBgmFadeBackend backend)
    {this.backend=backend??throw new System.ArgumentNullException(nameof(backend));}
    // Development candidate preparation only. This is a snapshot of this live
    // managed owner, NOT evidence that 1A1 preserves these fields transitively.
    // Backend gain/playback, manager timer, host flags and clock are separate.
    internal sealed class Snapshot727
    {
        internal readonly ISys4NativeBgmFadeBackend SourceBackend;
        internal readonly int SourceFactor,TargetFactor,Progress,Step,DesiredTrack,LoopMode,Control410,LastAppliedPhysicalVolume;
        internal Snapshot727(Sys4NativeBgmFade source)
        {
            SourceBackend=source.backend; // Identity guard only; never invoked or owned by the snapshot.
            SourceFactor=source.SourceFactor;TargetFactor=source.TargetFactor;
            Progress=source.Progress;Step=source.Step;DesiredTrack=source.DesiredTrack;
            LoopMode=source.LoopMode;Control410=source.Control410;
            LastAppliedPhysicalVolume=source.LastAppliedPhysicalVolume;
        }
    }
    internal Snapshot727 CaptureForCandidate727()=>new Snapshot727(this);
    internal static Sys4NativeBgmFade CreateIsolatedCandidate727(Snapshot727 snapshot,ISys4NativeBgmFadeBackend backend)
    {
        if(snapshot==null)throw new System.ArgumentNullException(nameof(snapshot));
        if(object.ReferenceEquals(snapshot.SourceBackend,backend))
            throw new System.InvalidOperationException("Candidate fade requires a backend distinct from the live owner.");
        return new Sys4NativeBgmFade(backend){SourceFactor=snapshot.SourceFactor,TargetFactor=snapshot.TargetFactor,
            Progress=snapshot.Progress,Step=snapshot.Step,DesiredTrack=snapshot.DesiredTrack,
            LoopMode=snapshot.LoopMode,Control410=snapshot.Control410,LastAppliedPhysicalVolume=snapshot.LastAppliedPhysicalVolume};
    }
    // 00469E90: track zero restarts retained track with requested loop mode.
    // Equal nonzero track/loop is the only reuse case. Stop retains factors and
    // progress (418); native clears a different field410 on play/stop.
    internal void Play(int soundId,int loopMode)
    {
        if(soundId!=0&&soundId==DesiredTrack&&loopMode==LoopMode)return;
        ForcePlay(soundId,loopMode);
    }
    //0046A1F0, used by B9: no same-track reuse check. Fade progress418 and
    //step41C are preserved; only source/target factors420/424 and410 reset.
    internal void ForcePlay(int soundId,int loopMode)
    {
        LoopMode=loopMode;
        if(soundId!=0)DesiredTrack=soundId;
        else if(DesiredTrack==0){Stop();return;}
        SourceFactor=TargetFactor=10000;Control410=0;
        backend.Start(DesiredTrack,LoopMode);
    }
    internal void Stop()
    {DesiredTrack=0;Control410=0;backend.Stop();} //00469DC0 clears40C and410 before backend stop.
    internal void ApplyPhysicalVolume(int volume)
    {LastAppliedPhysicalVolume=volume;backend.ApplyPhysicalVolume(volume);}
    private void StartAtZero()
    {
        var stored=backend.ReadStoredBaseVolume();
        backend.SetBaseAndPhysicalVolume(0);
        backend.Start(DesiredTrack,LoopMode);
        backend.StoreBaseVolume(stored);
    }
    internal void Start(int target,int step)
    {
        TargetFactor=target;Step=step;Progress=0;
        if(SourceFactor==0&&DesiredTrack!=0)StartAtZero();
        if(!backend.IsPlaying()&&DesiredTrack!=0)
        {StartAtZero();SourceFactor=0;}
        if(TargetFactor==0)DesiredTrack=0;
    }
    internal bool Advance(int elapsedTicks)
    {
        Progress=unchecked(Progress+unchecked((elapsedTicks+1)*Step));
        if(Progress>99)Progress=100;
        var stored=backend.ReadStoredBaseVolume();
        var factor=unchecked(unchecked((100-Progress)*SourceFactor)+unchecked(TargetFactor*Progress))/100;
        LastAppliedPhysicalVolume=unchecked(stored*factor)/10000;
        ApplyPhysicalVolume(LastAppliedPhysicalVolume);
        if(Progress<100)return true;
        SourceFactor=TargetFactor;
        if(TargetFactor==0)Stop();
        return false;
    }
}
}
