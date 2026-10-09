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

manifest = art / 'NativeStream423Acceptance.json'
assert not manifest.exists(), 'Fresh one-shot manifest required'
identity_path = art / 'NativeStream423GranuleModelCompared/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_SCOPED_WHOLE_FLOAT_PCM_ORACLE'
build = read(root / identity['build']['path'])
for ref in identity['protected'] + identity['fixtures'] + identity['provenance'] + [identity['binary'],identity['build'],identity['runner']] + build['sourcePins'] + build['publicSources'] + build['generatedIncludes'] + build['audits'] + build['acceptances'] + build['responseFiles']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports=[]
for repeat in range(2):
    path=identity_path.parent/f'repeat-{repeat}.json'
    report=read(path)
    assert report==identity['reports'][repeat]['result']
    assert report['synthesisCases']==540 and report['memoPreflightCases']==1056
    assert report['streams']==8 and report['frames']==84224 and report['drainCalls']==1064
    assert report['pendingRejects']==report['readRejects']==532 and report['comparedBytes']==74902016
    assert len(report['pcmHashes'])==len(report['streamRows'])==8
    for i,row in enumerate(report['streamRows']):
        assert row['precision']==(24 if i%2==0 else 53)
        assert row['fixtureArgument']==2+i//2 and row['pcmSha256']==report['pcmHashes'][i]
        assert row['frames']==(16384 if i<4 else 4672) and row['finalGranule']==(16384 if i<4 else 4096)
        assert row['channels']==(2 if i<4 else 1)
    reports.append(pin(path))
audit_path=root/'Tools/Artifacts/CombatC3Animated/NativePcm422CompleteAudit/audit.json'
audit=read(audit_path)
assert audit['status']=='PASS_STATIC_NATIVE_PCM_ACCESS_AUDIT' and audit['instructionCount']==56
assert audit['directCalls']==audit['indirectCalls']==[] and len(audit['spans'])==2
sources=[root/p for p in [
    'Tools/Automation/Generate-NativeStream423Headers.py','Tools/Automation/Build-NativeStream423.ps1',
    'Tools/Automation/Test-NativeStream423.ps1','Tools/Native/CodecOverlapOracle/public_synthesis_fixture.c',
    'Tools/Automation/Audit-NativePcm422.py','Tools/Native/CodecOverlapOracle/codec_stream_oracle.cpp',
    'Doc/NativeCodecWholePcm.md']]
manifest.write_text(json.dumps(dict(status=identity['status'],scope=identity['scope'],reports=reports,
    regressions=[pin(identity_path),identity['build'],identity['binary']],static=[pin(audit_path)]+audit['evidence'],
    sources=[pin(p) for p in sources],fixtures=identity['fixtures'],provenance=identity['provenance'],
    protected=identity['protected'],dependencies=build['acceptances'],
    retainedFailures=[pin(art/name) for name in ['NativePcm422InProgressRejected/result.json','NativePcm422StaticRejected/result.json','NativePcm422WhitelistRejected/result.json','NativeStream423Compared/result.json','NativeStream423Compared/failed-oracle423.cpp']],productionFactoryInstalled=False,
    limitations=['Public-owned setup/graphs, not native constructors/live initialization',
                 'Whole owned float streams only; fresh packet scratch arenas and labelled initial pcmret markers',
                 'No final integer PCM/native setup/live audio/persistence/Unity/performance/production/C3']),indent=2)+'\n')
path=root/'Doc/ProjectProgress.metadata.json';metadata=read(path)
metadata['boundaries'].append(dict(id='Native complete owned float PCM composition oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete422 PCM access audit56instructions; reused386/419/421 native composition',oracle='8streams/84224frames/540packets twice;74902016bytes each; independent granule/count model',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Native setup/precision/final integer PCM/live audio/persistence/Unity/C3 open.'))
path.write_text(json.dumps(metadata,indent=2)+'\n')
path=root/'Doc/Plan.md';text=path.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:'
assert text.count(marker)==1 and 'Progress423:' not in text
note=('Progress423: full owned float PCM via native packet/mapping/overlap/retrieval/read PASS8streams/'
      '84224frames/540packets/1064drains twice;532pending+532overread rejects/74902016compared bytes each. '
      'Independent integer granule/count model; silence4672frames versus final4096 preserved after falsifying '
      'universal final-granule length assertion.42256instruction exact access audit; invalid in-progress '
      'launch/container/whitelist failures retained. Public-owned setup/initial DSP, explicit24/53 and fresh '
      'scratch arenas only. Native setup/precision/final integer PCM/live audio/Unity/production remain open; '
      'factory off/C3 open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStream423Acceptance.json; '
      'Doc/NativeCodecWholePcm.md. Next final native integer PCM/context dispatch.\n\n')
path.write_text(text.replace(marker,note+marker,1),encoding='utf-8')
print('PASS: stream423 scoped evidence published; C3 remains open.')
