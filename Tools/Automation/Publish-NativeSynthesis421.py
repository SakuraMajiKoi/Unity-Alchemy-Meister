"""One-shot scoped packet synthesis oracle publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))
def pin(path):
    return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())

manifest = art / 'NativeSynthesis421Acceptance.json'
assert not manifest.exists(), 'Fresh one-shot manifest required'
identity_path = art / 'NativeSynthesis421Compared/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_SCOPED_PACKET_SYNTHESIS_ORACLE'
build = read(root / identity['build']['path'])
for ref in identity['protected'] + identity['fixtures'] + identity['provenance'] + [identity['binary'],identity['build'],identity['runner']] + build['sourcePins'] + build['publicSources'] + build['generatedIncludes'] + build['audits'] + build['acceptances'] + build['responseFiles']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports=[]
for repeat in range(2):
    path=identity_path.parent/f'repeat-{repeat}.json'
    report=read(path)
    assert report==identity['reports'][repeat]['result']
    assert report['synthesisCases']==1080 and report['memoPreflightCases']==1056
    assert report['shortBlockCases']==1040 and report['longBlockCases']==40
    assert report['readInitCases']==1620 and report['rejectedCases']==32
    assert report['comparedBytes']==3417760 and report['auditedInstructions']==146
    reports.append(pin(path))
audit_path=root/'Tools/Artifacts/CombatC3Animated/NativeSynthesis420Audit/audit.json'
audit=read(audit_path)
assert audit['status']=='PASS_STATIC_SYNTHESIS_ENTRY_AUDIT' and audit['instructionCount']==146
assert len(audit['directCalls'])==8 and len(audit['indirectCalls'])==1 and len(audit['registryReads'])==1
sources=[root/p for p in [
    'Tools/Automation/Generate-NativeSynthesis421Headers.py','Tools/Automation/Build-NativeSynthesis421.ps1',
    'Tools/Automation/Test-NativeSynthesis421.ps1','Tools/Native/CodecOverlapOracle/public_synthesis_fixture.c',
    'Tools/Automation/Audit-NativeSynthesis420.py','Tools/Native/CodecOverlapOracle/codec_synthesis_oracle.cpp',
    'Doc/NativeCodecPacketSynthesis.md']]
manifest.write_text(json.dumps(dict(status=identity['status'],scope=identity['scope'],reports=reports,
    regressions=[pin(identity_path),identity['build'],identity['binary']],static=[pin(audit_path)]+audit['evidence'],
    sources=[pin(p) for p in sources],fixtures=identity['fixtures'],provenance=identity['provenance'],
    protected=identity['protected'],dependencies=build['acceptances'],
    retainedFailures=[pin(art/'NativeSynthesis421Build/result.json'),pin(art/'NativeSynthesis421Build/failed-oracle421.cpp')],productionFactoryInstalled=False,
    limitations=['Public-owned setup/graphs, not native constructors/live initialization',
                 'Complete owned packets plus early type rejects; mode/window EOF not exercised',
                 'No synthesis overlap/whole-stream PCM/audio/persistence/Unity/performance/production/C3']),indent=2)+'\n')
path=root/'Doc/ProjectProgress.metadata.json';metadata=read(path)
metadata['boundaries'].append(dict(id='Native packet synthesis owned-packet oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete146-instruction packet entry/readinit audit',oracle='1080synthesis/1620readinit/32rejection cases twice; guarded arena and full mapping',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),blockers='Native setup/whole-stream overlap PCM/live audio/persistence/Unity/C3 open.'))
path.write_text(json.dumps(metadata,indent=2)+'\n')
path=root/'Doc/Plan.md';text=path.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:'
assert text.count(marker)==1 and 'Progress421:' not in text
note=('Progress421: complete synthesis entry/readinit420 audit146instructions/8direct/1registry+indirect. '
      'Owned421 PASS1080synthesis/1620readinit/32earlyreject cases twice/3417760bytes per repeat; '
      'actual Ogg metadata, guarded mode/map/backend, empty+seeded arena retirement and exact native8192byte '
      'PCM allocation. Full packet mapping composition matches public1.0 under24/53; native setup and '
      'whole-stream overlap/PCM/live audio/Unity remain open. Failed void-pointer snapshot compilation retained; '
      'only corrected fresh binary tested. Factory off/C3 open. Evidence:Tools/Artifacts/CombatC3Animated/'
      'NativeSynthesis421Acceptance.json; Doc/NativeCodecPacketSynthesis.md. Next whole owned stream '
      'packet+overlap composition.\n\n')
path.write_text(text.replace(marker,note+marker,1),encoding='utf-8')
print('PASS: synthesis421 scoped evidence published; C3 remains open.')
