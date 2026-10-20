"""Join owned slow-frame metadata to recorded sleep requests, without replay."""
from pathlib import Path
import hashlib,json,re,struct,sys
r=Path.cwd();run=(r/sys.argv[1]).resolve();out=(r/sys.argv[2]).resolve()
assert run.is_relative_to(r) and out.is_relative_to(r);out.mkdir()
source=run/'Sources/Ported Game/Assets/Scripts/WorkspaceHostClockJournal.cs'
names=[x.strip() for x in re.search(r'enum Purpose : byte\s*\{([^}]+)\}',source.read_text(encoding='utf-8-sig')).group(1).split(',')]
raw=(run/'live-clock-journal570.bin').read_bytes();version,activation,host,origin,count=struct.unpack_from('<BiIQi',raw);assert version==1
report=json.loads((run/'canonical-session533.json').read_text())
assert report['instructionBudgetChunks']==0 and report['gameSessionInputOrdinal']==report['passes']
hard=[f for f in report['slowFrames'] if not f['loading'] and min(f['ms'],f.get('maxGapMs') or f['ms'])>=report['hardGateMs']]
selected={f['pass']:dict(frame=f,sleepRequests=[],musicStarts=[],soundQueries=0) for f in hard}
at=21
for _ in range(count):
    index,purpose,value=struct.unpack_from('<iBI',raw,at);at+=9;name=names[purpose]
    if name=='FlaggedInput':at+=4
    if index not in selected:continue
    row=selected[index]
    if name in ('ShortSleep','CompletionTail','ModalSleep','TimedBranchSleep'):row['sleepRequests'].append(dict(purpose=name,milliseconds=value))
    if name=='BgmStart':row['musicStarts'].append(value)
    if name=='SoundQueryChannel':row['soundQueries']+=1
assert at==len(raw)
result=dict(status='RECORDED_INTERVAL_METADATA_NOT_ACCEPTANCE',scope='Exact pass/input join supported by equal inputOrdinal/passes and zero budget chunks. Requested sleep durations are not measured sleep wall time. Historical sleepTicks instrumentation is absent from shared timing host; preserve failed raw frame gates, do not silently subtract requests or reclassify runs accepted. BGM IDs are opaque metadata; counters alone do not prove causation.',rows=list(selected.values()))
with (out/'analysis.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2);f.write('\n')
print(json.dumps([dict(passNumber=x['frame']['pass'],sleepRequests=x['sleepRequests'],musicStarts=x['musicStarts']) for x in selected.values()]))
