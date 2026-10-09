"""One-shot scoped whole float PCM oracle publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))
def pin(path):
    return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())

manifest = art / 'NativeIntegerStream428Acceptance.json'
assert not manifest.exists(), 'Fresh one-shot manifest required'
identity_path = art / 'NativeIntegerStream428Compared/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_SCOPED_WHOLE_INTEGER_PCM_ORACLE'
build = read(root / identity['build']['path'])
for ref in identity['protected'] + identity['fixtures'] + identity['provenance'] + [identity['binary'],identity['build'],identity['runner']] + build['sourcePins'] + build['publicSources'] + build['generatedIncludes'] + build['audits'] + build['acceptances'] + build['responseFiles']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports=[]
for repeat in range(2):
    path=identity_path.parent/f'repeat-{repeat}.json'
    report=read(path)
    assert report==identity['reports'][repeat]['result']
    assert report['synthesisCases']==1080 and report['memoPreflightCases']==2112
    assert report['streams']==16 and report['frames']==168448 and report['drainCalls']==2128
    assert report['pendingRejects']==report['readRejects']==1064 and report['comparedBytes']==149804032
    assert report['integerPublications']==1064 and report['integerComparedBytes']==11842176
    assert len(report['pcmHashes'])==len(report['streamRows'])==16
    for i,row in enumerate(report['streamRows']):
        assert row['precision']==(24 if i%2==0 else 53) and row['fixtureRawFlag']==(i%4)//2
        assert row['fixtureArgument']==2+i//4 and row['pcmSha256']==report['pcmHashes'][i]
        assert row['frames']==(16384 if i<8 else 4672) and row['finalGranule']==(16384 if i<8 else 4096)
        assert row['channels']==(2 if i<8 else 1)
        if i%4>=2: assert row['pcmSha256']==report['streamRows'][i-2]['pcmSha256']
    reports.append(pin(path))
audit_path=root/'Tools/Artifacts/CombatC3Animated/NativePcmOwner426Audit/audit.json'
audit=read(audit_path)
assert audit['status']=='PASS_STATIC_NATIVE_PCM_OWNER_AUDIT' and audit['instructionCount']==209
sources=[root/p for p in ['Tools/Automation/Generate-NativeIntegerStream428Headers.py','Tools/Automation/Build-NativeIntegerStream428.ps1',
    'Tools/Automation/Test-NativeIntegerStream428.ps1','Tools/Native/CodecOverlapOracle/codec_integer_stream_oracle.cpp','Doc/NativeCodecIntegerStreams.md']]
manifest.write_text(json.dumps(dict(status=identity['status'],scope=identity['scope'],reports=reports,
    regressions=[pin(identity_path),identity['build'],identity['binary']],static=[pin(audit_path)]+audit['evidence'],
    sources=[pin(p) for p in sources],fixtures=identity['fixtures'],provenance=identity['provenance'],
    protected=identity['protected'],dependencies=build['acceptances'],
    retainedFailures=[pin(art/'NativeIntegerStream428PublicationRejected/result.json'),pin(art/'NativeIntegerStream428PublicationRejected/failed-publisher428.py')],productionFactoryInstalled=False,
    limitations=['Public-owned setup/graphs, not native constructors/live initialization',
                 'Whole prepared integer output only; fresh arenas and explicit profiles/dispatch fixtures',
                 'No native setup/live audio/source lifecycle/persistence/Unity/performance/production/C3']),indent=2)+'\n')
path=root/'Doc/ProjectProgress.metadata.json';metadata=read(path)
metadata['boundaries'].append(dict(id='Native complete owned integer PCM composition oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='reused full423 packet/float and426/427 PCM-owner audits',oracle='16streams/168448frames/1080packets/1064native integer publications twice',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Native constructors/setup/live precision/source lifecycle/audio/persistence/Unity/C3 open.'))
path.write_text(json.dumps(metadata,indent=2)+'\n')
path=root/'Doc/Plan.md';text=path.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:'
assert text.count(marker)==1 and 'Progress428:' not in text
note=('Progress428: full owned integer PCM native packet/mapping/overlap->prepared427owner PASS16streams/168448frames/'
      '1080packets/1064integer publications twice;149804032float+11842176integer owner/output bytes per run. Whole S16'
      'matches public1.0 decode plus independent conversion/clipping/state model; both raw flag branches match,24/53'
      'profile differences retained. Owned384 fixtures/public setup/fresh arenas only. Native constructors/setup/live '
      'context/source loading/rewind/audio/persistence/Unity remain open; factory off/C3 open. Evidence:Tools/Artifacts/'
      'CombatC3Animated/NativeIntegerStream428Acceptance.json; Doc/NativeCodecIntegerStreams.md. Next native header/setup'
      'initialization and decoder allocation/retirement ownership.\n\n')
path.write_text(text.replace(marker,note+marker,1),encoding='utf-8')
print('PASS: integer stream428 scoped evidence published; C3 remains open.')
