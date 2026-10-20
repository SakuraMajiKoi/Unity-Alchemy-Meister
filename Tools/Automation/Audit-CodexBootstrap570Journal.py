"""Independent read-only shape/ordering audit of owned policy1 journal exports.

No replay, native calls or reconstructed game state; reports ordinal/purpose
metadata only. Schema comes from the frozen source accompanying the run.
"""
from pathlib import Path
import collections,hashlib,json,re,struct,sys
r=Path.cwd();run=(r/sys.argv[1]).resolve();out=(r/sys.argv[2]).resolve()
assert run.is_relative_to(r) and out.is_relative_to(r)
out.mkdir()
source=run/'Sources/Ported Game/Assets/Scripts/WorkspaceHostClockJournal.cs'
s=source.read_text(encoding='utf-8-sig')
names=[x.strip() for x in re.search(r'enum Purpose : byte\s*\{([^}]+)\}',s).group(1).split(',')]
assert 'private const byte PolicyVersion=1;' in s and names[12]=='FlaggedInput'
p=run/'live-clock-journal570.bin';raw=p.read_bytes()
assert len(raw)>=21
version,activation,host,origin,count=struct.unpack_from('<BiIQi',raw)
assert version==1 and activation>=0 and 0<=count<=4_000_000
at=21;previous=activation;hist=collections.Counter();rows=[]
for _ in range(count):
    index,purpose,value=struct.unpack_from('<iBI',raw,at);at+=9
    assert index>=previous and 0<=purpose<len(names);previous=index
    repetitions=1
    if names[purpose]=='FlaggedInput':repetitions,=struct.unpack_from('<I',raw,at);at+=4
    assert repetitions>0
    rows.append((index,names[purpose],value));hist[names[purpose]]+=1
assert at==len(raw)
for n,(index,name,value) in enumerate(rows):
    if name in ('BgmStart','SoundQueryChannel'):
        expected='BgmStartLoop' if name=='BgmStart' else 'SoundQueryResult'
        assert n+1<len(rows) and rows[n+1][0]==index and rows[n+1][1]==expected
    if name in ('BgmStartLoop','SoundQueryResult'):
        expected='BgmStart' if name=='BgmStartLoop' else 'SoundQueryChannel'
        assert n>0 and rows[n-1][0]==index and rows[n-1][1]==expected
    if name in ('ShortSleepCompletion','BgmPlaying','VoiceEnded'):assert value<=1
    if name=='RawMouseHeld':assert value<=3
    if name in ('ConsumeInput','BgmStop','SuppressMouseEvent','ModalSleep'):assert value==0
    if name=='ShortSleep':assert value<10
    if name=='CompletionTail':assert 1<=value<=4
    if name=='TimedBranchSleep':assert value<50
def pin(path):return dict(path=path.relative_to(r).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest())
result=dict(status='PASS_SCOPED_SHAPE_ORDER',scope='Independent Python byte walk of owned serialized policy1 observation shape, monotonic input ordinals, exact file consumption, audio pairs and bounded-purpose domains. No replay/native/gameplay/save acceptance. Maximum observed ordinal is not independently a recorded-input count.',activationInput=activation,maximumObservedInput=previous,observations=count,bytes=len(raw),hostOrigin=host,virtualOrigin=origin,purposes=dict(sorted(hist.items())),pins=[pin(source),pin(p),pin(Path(__file__).resolve())])
with (out/'audit.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2);f.write('\n')
print(json.dumps({k:result[k] for k in ['status','maximumObservedInput','observations','bytes']}))
