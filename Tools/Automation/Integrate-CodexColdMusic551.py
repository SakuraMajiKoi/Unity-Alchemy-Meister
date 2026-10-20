"""Preserve before bytes; move literal battle music preparation to held cold clock."""
from pathlib import Path
import hashlib,json,uuid
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated'/('CodexColdMusic551Integration-'+uuid.uuid4().hex);out.mkdir()
changes=[]
def edit(rel,old,new):
    p=r/rel;b=p.read_bytes();s=b.decode('utf-8');nl='\r\n' if '\r\n' in s else '\n'
    old=old.replace('\n',nl);new=new.replace('\n',nl);assert s.count(old)==1,rel
    target=out/rel;target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(b)
    p.write_bytes(s.replace(old,new).encode('utf-8'))
    changes.append(dict(path=rel,before=hashlib.sha256(b).hexdigest(),after=hashlib.sha256(p.read_bytes()).hexdigest()))
edit('Ported Game/Assets/Scripts/Sys4NativeOggPreparedStreams.cs',
    '    // The codec for the next live decoder.',
    '''    // Snapshot of exact owner/task metadata; no claim, wait, fault-result read or reservation.
    internal bool IsPendingOrUnclaimed(Task completion)
    {
        lock(gate)
        {
            if(disposed)return false;
            foreach(var task in preparing)
                if(ReferenceEquals(task,completion))
                    return task.Status==TaskStatus.RanToCompletion ? !task.Result.Claimed : !task.IsCompleted;
            return false;
        }
    }

    // The codec for the next live decoder.''')
edit('Ported Game/Assets/Editor/CanonicalSessionSound.cs',
    '    internal Sys4NativeStartupSoundConfig Config {get;}',
    '''    private readonly Dictionary<(int Id,int Mode),(Sys4NativePcmResource Resource,System.Threading.Tasks.Task Completion)> battleCandidates=new();
    internal bool PrepareBattleMusicCandidate(int soundId,int loopMode)
    {
        var resource=Pcm.ResolveForPreparation(soundId);if(resource==null)return false;
        var completion=Streams.PrepareWithCompletion(resource,Bank,loopMode);
        battleCandidates[(soundId,loopMode)]=(resource,completion);return true;
    }
    internal bool PrepareSelectedBattleMusic(int soundId,int loopMode,out System.Threading.Tasks.Task? completion,out bool reused)
    {
        completion=null;reused=false;var resource=Pcm.ResolveForPreparation(soundId);if(resource==null)return false;
        if(battleCandidates.TryGetValue((soundId,loopMode),out var candidate)&&
            candidate.Resource.SourceId==resource.SourceId&&candidate.Resource.LogicalId==resource.LogicalId&&
            ReferenceEquals(candidate.Resource.SharedBytes,resource.SharedBytes)&&Streams.IsPendingOrUnclaimed(candidate.Completion))
        {completion=candidate.Completion;reused=true;return true;}
        completion=Streams.PrepareWithCompletion(resource,Bank,loopMode);return true;
    }
    internal Sys4NativeStartupSoundConfig Config {get;}''')
edit('Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs',
    '        public bool battleMusicInitiallyReady,battleMusicReady;public double battleMusicWaitMs;',
    '        public bool battleMusicInitiallyReady,battleMusicReady,battleMusicTaskReused;public int[] battleMusicCandidates=Array.Empty<int>();public double battleMusicWaitMs;')
edit('Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs',
    '                    if(sound.PrepareMusic(battleBgm,1,out var ready)){\n                        report.preparedMusic++;Require(ready!=null,"selected battle music has an exact preparation completion");',
    '                    if(sound.PrepareSelectedBattleMusic(battleBgm,1,out var ready,out var reused)){\n                        report.battleMusicTaskReused=reused;if(!reused)report.preparedMusic++;Require(ready!=null,"selected battle music has an exact preparation completion");')
edit('Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs',
    '        report.buildMs=built.Elapsed.TotalMilliseconds;',
    '''        // 551: only literal FIELD writes to the selected BTL music global; no future VM execution,
        // branch/RNG evaluation or assumed domain for FIELD's dynamic ADD alternative. Clock is still held.
        if(battle&&sound!=null){
            report.battleMusicCandidates=Sys4BattleMusicPreparationCandidates.Collect(session.Closure[Sys4CanonicalMapImages.Field].Script);
            foreach(var id in report.battleMusicCandidates)if(sound.PrepareBattleMusicCandidate(id,1))report.preparedMusic++;
        }
        report.buildMs=built.Elapsed.TotalMilliseconds;''')
(out/'result.json').write_text(json.dumps(dict(status='SOURCE_INTEGRATED_NOT_TESTED',changes=changes,scope='Cold literal FIELD candidates only; exact source/mode/byte-reference/owned-task reuse. Pending/unclaimed metadata is a snapshot, not a reservation; codec retains its authoritative claim and byte-by-byte fallback checks. Dynamic selections retain bounded entry preparation; no clock reset or native duration change.'),indent=2)+'\n')
print(out.relative_to(r))
