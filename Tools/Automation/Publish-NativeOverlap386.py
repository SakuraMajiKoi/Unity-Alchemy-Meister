"""Publish isolated original overlap arithmetic, never full codec acceptance."""
from pathlib import Path
import hashlib,json
root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
prior=read(art/'ManagedOgg384Acceptance.json')
for ref in prior['protected']:assert pin(root/ref['path'])['sha256']==ref['sha256']
audit=art/'NativeOverlap385RawComplete/audit.json';a=read(audit)
assert a['status']=='PASS_SCOPED_STATIC_LEAF_AUDIT' and a['instructionCount']==576 and a['rawByteCoverage']==1593
guards=art/'NativeOverlap385OutputGuards/result.json';assert read(guards)['status']=='PASS_SCOPED_OUTPUT_GUARDS' and read(guards)['checks']==4
identity=art/'NativeOverlap386ComparedTimestamp/identity.json';obj=read(identity)
assert obj['status']=='PASS_SCOPED_ORIGINAL_OVERLAP_ORACLE'
assert pin(root/obj['binary']['path'])['sha256']==obj['binary']['sha256']
assert pin(root/'Tools/Native/CodecOverlapOracle/codec_overlap_oracle.cpp')['sha256']==obj['sourceSha256']
reports=[pin(guards)]
for repeat in range(2):
    p=art/f'NativeOverlap386ComparedTimestamp/repeat-{repeat}.json';r=read(p)
    assert r['status']=='PASS_SCOPED_ORIGINAL_OVERLAP_ORACLE' and r['cases']==864 and r['comparedBytes']==14473728 and r['leafSha256']==a['leafSha256']
    reports.append(pin(p))
static=[pin(audit)]+a['evidence']
sources=[root/p for p in ['Tools/Native/CodecOverlapOracle/codec_overlap_oracle.cpp','Tools/Automation/Audit-NativeOverlap385.py','Tools/Automation/Build-NativeOverlap386.ps1','Tools/Automation/Test-NativeOverlap386.ps1','Doc/NativeCodecOracleIsolation.md']]
build=read(root/obj['build']['path']);static+=build['publicSources']
failures=prior['retainedFailures']+[pin(art/'NativeOverlap385RawAudit/audit-failure.json'),pin(art/'NativeOverlap386Build/x86/build.stdout.log'),pin(art/'NativeOverlap386IdentityGuardFailure/result.json')]
scope=('Only fully audited allocation-free original00547C40 overlap leaf executes:1593 pinned bytes,576 instructions, '
    'raw-file Capstone and complete Ghidra control/memory audit.864 bounded synthetic native32 cases twice PASS; '
    '14473728 raw DSP/output bytes per repeat match public1.0 candidate, unchanged input/block/info/setup and canaries, '
    'explicit24/53 nearest x87 contexts and complete x87/SSE restoration. Original PE/entrypoint/imports/globals/audio/'
    'window/AppData/save locations never accessed or started. No original bytes in tracked code. '
    'Full native synthesis/stream PCM/compiler/CRT/thread/persistence/Unity/production/C3 remain unproved.')
manifest=art/'NativeOverlap386Acceptance.json';assert not manifest.exists()
manifest.write_text(json.dumps(dict(status='PASS_SCOPED_ORIGINAL_OVERLAP_ORACLE',scope=scope,reports=reports,
    regressions=[pin(identity),obj['build']],static=static,sources=[pin(p) for p in sources],protected=prior['protected'],
    retainedFailures=failures,productionFactoryInstalled=False,limitations=['One exact allocation-free original function, not whole original codec or runtime',
    'Explicit synthetic native32 buffers/context do not identify original live heap/FPU/thread state',
    'No native streams, physical audio, candidate Unity, producer persistence or C3 acceptance']),indent=2)+'\n',encoding='utf-8')
p=root/'Doc/ProjectProgress.metadata.json';meta=read(p)
meta['boundaries'].append(dict(id='Original allocation-free codec overlap arithmetic oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=scope,
    stages=dict(native='complete576-instruction/1593-byte original leaf and raw-file audit',oracle='original overlap vs public1.0 raw state/float bytes,864 cases twice',
    managed='not exercised; native numeric probe only',unity='not exercised',production='not integrated',acceptance='open'),
    blockers='Remaining original synthesis/MDCT/window/codebook/CRT/compiler and live context/stream PCM/physical audio/persistence/canonical Unity/C3 comparison remain open.'))
p.write_text(json.dumps(meta,indent=2)+'\n',encoding='utf-8')
p=root/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');assert 'Progress386:' not in s
note=('Progress385/Progress386: complete original allocation-free overlap function audited from576 raw/Ghidra instructions '
    'and1593 hash-pinned bytes; synthetic pointer/window bounds independently reviewed. Only this leaf executes in '
    'anonymous RX memory, no original PE/entrypoint/imports/globals/game process/AppData/audio/window/save access. '
    '864 native32 cases twice PASS against public1.0 candidate,14473728 raw DSP/output bytes per repeat, explicit24/53 '
    'contexts/full x87-SSE restoration/canaries/input immutability. Original/protected saves/shipping unchanged. '
    'Static indexed-LEA assumption, public C keyword build failure and timestamp type comparison retained/corrected; '
    'no native execution before completed safety review. C3 open. Next recover/audit remaining pure MDCT/window/math '
    'boundaries and validate genuine native synthesis before physical canonical audio/persistence integration. '
    'Evidence: Tools/Artifacts/CombatC3Animated/NativeOverlap386Acceptance.json; Doc/NativeCodecOracleIsolation.md.\n\n')
p.write_text(s.replace('Remaining gates, in dependency order:',note+'Remaining gates, in dependency order:',1),encoding='utf-8')
print('PASS: isolated original overlap386 evidence published; C3 remains open.')
