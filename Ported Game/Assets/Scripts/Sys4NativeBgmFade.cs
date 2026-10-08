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
