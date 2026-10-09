"""One-shot scoped mapping oracle publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))
def pin(path):
    return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())

manifest = art / 'NativeMapping419Acceptance.json'
assert not manifest.exists(), 'Fresh one-shot manifest required'
identity_path = art / 'NativeMapping419Compared/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_SCOPED_MAPPING_INVERSE_ORACLE'
build = read(root / identity['build']['path'])
for ref in identity['protected'] + identity['fixtures'] + identity['provenance'] + [identity['binary'],identity['build'],identity['runner']] + build['sourcePins'] + build['publicSources'] + build['generatedIncludes'] + build['audits'] + build['acceptances'] + build['responseFiles']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports=[]
for repeat in range(2):
    path=identity_path.parent/f'repeat-{repeat}.json'
    report=read(path)
    assert report==identity['reports'][repeat]['result']
    assert report['mappingCases']==540 and report['memoPreflightCases']==1056
    assert report['shortBlockCases']==520 and report['longBlockCases']==20
    assert report['comparedBytes']==9393648 and report['auditedInstructions']==461
    reports.append(pin(path))
audit_path=root/'Tools/Artifacts/CombatC3Animated/NativeMapping418ReviewedAudit/audit.json'
audit=read(audit_path)
assert audit['status']=='PASS_STATIC_MAPPING_AUDIT' and audit['instructionCount']==461
assert len(audit['directCalls'])==8 and len(audit['indirectCalls'])==3 and len(audit['registryReads'])==3 and len(audit['cookieReads'])==1
sources=[root/p for p in [
    'Tools/Automation/Generate-NativeMapping419Headers.py','Tools/Automation/Build-NativeMapping419.ps1',
    'Tools/Automation/Test-NativeMapping419.ps1','Tools/Native/CodecOverlapOracle/mapping_inverse_fixture.h',
    'Tools/Native/CodecOverlapOracle/public_mapping_inverse_fixture.c','Tools/Native/CodecOverlapOracle/codec_mapping_oracle.cpp',
    'Doc/NativeCodecMappingPackets.md']]
manifest.write_text(json.dumps(dict(status=identity['status'],scope=identity['scope'],reports=reports,
    regressions=[pin(identity_path),identity['build'],identity['binary']],static=[pin(audit_path)]+audit['evidence'],
    sources=[pin(p) for p in sources],fixtures=identity['fixtures'],provenance=identity['provenance'],
    protected=identity['protected'],dependencies=build['acceptances'],
    retainedFailures=[pin(art/'NativeMapping419Build/result.json'),pin(art/'NativeMapping419PublicationRejected/result.json')],productionFactoryInstalled=False,
    limitations=['Public-owned setup/graphs, not native constructors/live initialization',
                 'Complete owned packets only; unsafe truncated mapping inputs excluded',
                 'No synthesis overlap/whole-stream PCM/audio/persistence/Unity/performance/production/C3']),indent=2)+'\n')
path=root/'Doc/ProjectProgress.metadata.json';metadata=read(path)
metadata['boundaries'].append(dict(id='Native mapping inverse owned-packet composition oracle',
    manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete461-instruction mapping audit; guarded public-owned graph domain',
                oracle='540packets twice; 1056memo preflights; full output/state/cursor/arena/coupling/MDCT/window',
                managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),
    blockers='Native setup/synthesis overlap/full PCM/live audio/persistence/Unity/C3 remain open.'))
path.write_text(json.dumps(metadata,indent=2)+'\n')
path=root/'Doc/Plan.md';text=path.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:'
assert text.count(marker)==1 and 'Progress419:' not in text
note=('Progress419: mapping inverse composition PASS540complete owned packets twice/1056floor memo preflights/'
      '520short+20long blocks/9393648compared bytes per repeat. Native floor/residue/coupling/MDCT/window/'
      'cursor/fullnormalized block+arena match public1.0 under24/53; guarded public-owned backend/registries. '
      'Failed first build identity publication retained; only fresh corrected exact binary executed. '
      'Native setup/synthesis overlap/full PCM/live audio/Unity/production remain open; factory off/C3 open. '
      'Evidence:Tools/Artifacts/CombatC3Animated/NativeMapping419Acceptance.json; Doc/NativeCodecMappingPackets.md. '
      'Next native synthesis entry/owned whole-stream composition.\n\n')
path.write_text(text.replace(marker,note+marker,1),encoding='utf-8')
print('PASS: mapping419 scoped evidence published; C3 remains open.')
