"""One-shot scoped residue oracle publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))
def pin(path):
    return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())

manifest = art / 'NativeResidue417Acceptance.json'
assert not manifest.exists(), 'Fresh one-shot manifest required'
identity_path = art / 'NativeResidue417Compared/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_SCOPED_RESIDUE_INVERSE_ORACLE'
build = read(root / identity['build']['path'])
for ref in identity['protected'] + identity['fixtures'] + identity['provenance'] + [identity['binary'],identity['build'],identity['runner']] + build['sourcePins'] + build['publicSources'] + build['generatedIncludes'] + build['audits'] + build['acceptances'] + build['responseFiles']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
reports=[]
for repeat in range(2):
    path=identity_path.parent/f'repeat-{repeat}.json'
    report=read(path)
    assert report==identity['reports'][repeat]['result']
    assert report['type0Cases']==report['type1Cases']==report['type2Cases']==22680
    assert report['silentCasesPerType']==9720 and report['floorPrefixCases']==1056
    assert report['audioPackets']==540 and report['comparedBytes']==1191553248
    assert report['auditedInstructions']==383
    reports.append(pin(path))
audit_path=root/build['residueAudit']['path']
audit=read(audit_path)
assert audit['status']=='PASS_STATIC_RESIDUE_INVERSE_AUDIT' and audit['instructionCount']==383
assert len(audit['calls'])==9 and len(audit['embeddedCallbacks'])==2 and len(audit['indirectCalls'])==1 and len(audit['reads'])==1
sources=[root/p for p in [
    'Tools/Automation/Generate-NativeResidue417Headers.py','Tools/Automation/Build-NativeResidue417.ps1',
    'Tools/Automation/Test-NativeResidue417.ps1','Tools/Native/CodecOverlapOracle/residue_inverse_fixture.h',
    'Tools/Native/CodecOverlapOracle/public_residue_inverse_fixture.c','Tools/Native/CodecOverlapOracle/codec_residue_oracle.cpp',
    'Doc/NativeCodecResiduePackets.md']]
manifest.write_text(json.dumps(dict(status=identity['status'],scope=identity['scope'],reports=reports,
    regressions=[pin(identity_path),identity['build'],identity['binary']],static=[pin(audit_path)]+audit['evidence'],
    sources=[pin(p) for p in sources],fixtures=identity['fixtures'],provenance=identity['provenance'],
    protected=identity['protected'],dependencies=build['acceptances'],
    retainedFailures=[pin(art/'NativeResidue416StaticRejected/result.json')],productionFactoryInstalled=False,
    limitations=['Public-owned setup/graphs, not native constructors/live initialization',
                 'Explicit type/flag/channel fixtures, not full mapping/coupling or native PCM',
                 'No physical audio/persistence/Unity/performance/production/C3']),indent=2)+'\n')
path=root/'Doc/ProjectProgress.metadata.json';metadata=read(path)
metadata['boundaries'].append(dict(id='Native residue inverse owned-packet oracle',
    manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete383-instruction inverse audit; public-owned guarded graph domain',
                oracle='22680cases/backend twice; silent/EOF/compaction/arena/state/output and floor prefix',
                managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),
    blockers='Mapping/native setup/full PCM/live audio/persistence/Unity/C3 remain open.'))
path.write_text(json.dumps(metadata,indent=2)+'\n')
path=root/'Doc/Plan.md';text=path.read_text(encoding='utf-8-sig');marker='Remaining gates, in dependency order:'
assert text.count(marker)==1 and 'Progress417:' not in text
note=('Progress417: native residue inverse PASS22680cases/backend twice,9720silent cases/type,1056floor prefixes '
      'and1191553248compared bytes/repeat. Complete guarded public-owned class/map/stagebook/value graphs, '
      'normalized output/cursor/compaction/arena and explicit24/53; EOF partial writes and type2 silent allocation '
      'retained. Explicit backend/flag/channel variants are fixtures, not native mapping parity. No native setup/'
      'whole PCM/live audio/Unity/shipping integration; factory off/C3 open. Evidence:Tools/Artifacts/'
      'CombatC3Animated/NativeResidue417Acceptance.json; Doc/NativeCodecResiduePackets.md. Next mapping '
      'inverse composition/coupling with pinned leaves.\n\n')
path.write_text(text.replace(marker,note+marker,1),encoding='utf-8')
print('PASS: residue417 scoped evidence published; C3 remains open.')
