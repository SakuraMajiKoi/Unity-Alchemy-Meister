"""C020 selected music preparation completion; keep old failure cause unknown."""
from pathlib import Path
import hashlib,json,uuid
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated'/('CodexMusicReady550Integration-'+uuid.uuid4().hex);out.mkdir();changes={}
def edit(name,old,new):
    p=r/name;b=p.read_bytes();s=b.decode('utf-8');nl='\r\n' if '\r\n' in s else '\n';old=old.replace('\n',nl);new=new.replace('\n',nl);assert s.count(old)==1,(name,old[:70])
    if name not in changes:
        target=out/'before'/name;target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(b);changes[name]=hashlib.sha256(b).hexdigest()
    p.write_bytes(s.replace(old,new).encode('utf-8'))
streams='Ported Game/Assets/Scripts/Sys4NativeOggPreparedStreams.cs'
edit(streams,'''    internal void Prepare(Sys4NativePcmResource resource, Sys4NativeDirectSoundBank bank, int mode)
    {''','''    internal void Prepare(Sys4NativePcmResource resource, Sys4NativeDirectSoundBank bank, int mode)
        => _ = PrepareWithCompletion(resource, bank, mode);

    // Completion of this exact prepared source, not a wait for unrelated pending sources.
    // Same task remains owned by preparing and retains its original replay/retirement semantics.
    internal Task PrepareWithCompletion(Sys4NativePcmResource resource, Sys4NativeDirectSoundBank bank, int mode)
    {''')
edit(streams,'            preparing.Add(Task.Run(() => Record(copy, bank, mode)));','''            var task = Task.Run(() => Record(copy, bank, mode));
            preparing.Add(task); return task;''')
sound='Ported Game/Assets/Editor/CanonicalSessionSound.cs'
edit(sound,'    internal bool PrepareMusic(int soundId,int loopMode){var resource=Pcm.ResolveForPreparation(soundId);if(resource==null)return false;Streams.Prepare(resource,Bank,loopMode);return true;}',
'''    internal bool PrepareMusic(int soundId,int loopMode)=>PrepareMusic(soundId,loopMode,out _);
    internal bool PrepareMusic(int soundId,int loopMode,out System.Threading.Tasks.Task? completion)
    {
        completion=null;var resource=Pcm.ResolveForPreparation(soundId);if(resource==null)return false;
        completion=Streams.PrepareWithCompletion(resource,Bank,loopMode);return true;
    }''')
editor='Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs'
edit(editor,'        public bool soundLoadTrace;public List<CanonicalSessionSound.LoadSample> soundLoads=new();',
'''        public bool soundLoadTrace;public List<CanonicalSessionSound.LoadSample> soundLoads=new();
        public bool battleMusicInitiallyReady,battleMusicReady;public double battleMusicWaitMs;''')
edit(editor,'if(sound!=null&&session!.Core.Vm.TryGetGlobalInteger(0x4FDC4,out var battleBgm)){report.battleBgm=battleBgm;if(sound.PrepareMusic(battleBgm,1))report.preparedMusic++;}',
'''if(sound!=null&&session!.Core.Vm.TryGetGlobalInteger(0x4FDC4,out var battleBgm)){
                    report.battleBgm=battleBgm;
                    if(sound.PrepareMusic(battleBgm,1,out var ready)){
                        report.preparedMusic++;Require(ready!=null,"selected battle music has an exact preparation completion");
                        report.battleMusicInitiallyReady=ready!.IsCompleted;var musicWait=Stopwatch.StartNew();
                        // Existing owned Sound preparation deadline, not an authored sleep or fabricated clock observation.
                        if(!ready.Wait(60000))throw new TimeoutException("Owned selected battle music preparation deadline");
                        ready.GetAwaiter().GetResult();report.battleMusicWaitMs=musicWait.Elapsed.TotalMilliseconds;report.battleMusicReady=true;
                    }}''')
with (out/'result.json').open('x',encoding='utf-8') as f:json.dump(dict(status='SOURCE_APPLIED_NOT_TESTED',scope='Return exact preparation completion while retaining old void API behavior/task ownership. BTL starting hook joins only its selected BGM at the existing loading boundary. Replay/fallback, source selection, native Sound/VM calls and clocks unchanged.',sources=[dict(path=p,beforeSha256=h,afterSha256=hashlib.sha256((r/p).read_bytes()).hexdigest()) for p,h in changes.items()],limits='Not established548cause/fix. BattlePreparation elapsed already includes starting hook, so battleMovieMs can now include this sound wait; dedicated battleMusicWaitMs separates it. Normal codec/media equality and actual Unity readiness/timing still need proof.'),f,indent=2)
print(out.relative_to(r))
