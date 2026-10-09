"""Publish static native initialization separately from owned host observation."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'


def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


def pin(path):
    return dict(path=path.relative_to(root).as_posix(), sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())


prior = read(art / 'NativeTrig393Acceptance.json')
for ref in prior['protected']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
audit_path = art / 'NativeCoefficient394ZeroFillAudit/audit.json'
audit = read(audit_path)
assert audit['status'] == 'PASS_STATIC_CRT_SSE_INITIALIZATION'
assert audit['importIdentity']['name'] == 'IsProcessorFeaturePresent'
assert audit['initializer']['featureIndex'] == 10 and audit['initializer']['instructions'] == 5
assert audit['initialImageFlag']['value'] == 0 and 'zero-filled' in audit['initialImageFlag']['provenance']
assert len(audit['initializationTable']['entries']) == 7
for ref in audit['evidence']:
    assert pin(root / ref['path'])['sha256'] == ref['sha256']
identity_path = art / 'OwnedSseFeature394/identity.json'
identity = read(identity_path)
assert identity['status'] == 'PASS_OWNED_WINDOWS_FEATURE_OBSERVATION'
assert pin(root / identity['source']['path'])['sha256'] == identity['source']['sha256']
assert len(identity['builds']) == 2 and len(identity['reports']) == 4
reports = []
for build in identity['builds']:
    assert pin(root / build['path'])['sha256'] == build['sha256']
    for repeat in range(2):
        path = art / f'OwnedSseFeature394/{build["architecture"]}/repeat-{repeat}.json'
        report = read(path)
        assert report['status'] == 'PASS_OWNED_WINDOWS_FEATURE_OBSERVATION'
        assert report['featureIndex'] == 10 and report['rawBool'] == 1
        assert report['processBits'] == (32 if build['architecture'] == 'x86' else 64)
        reports.append(pin(path))
scope = ('Static native CRT initializer55E2EA queries Kernel32!IsProcessorFeaturePresent(10), stores rawBOOL5CE844 '
         'and returns0. cinit→initTermE table574448..574464 includes initializer cell574454. Initial zero has '
         'PE loader virtual-tail provenance, not raw file bytes. Fresh owned x86/x64 API observations twice '
         'each return1 on this host; no original initializer/process/global observation or execution. '
         'Protected files unchanged. Canonical startup, actual context/later writers/coefficients/full PCM/audio/'
         'persistence/Unity/production/C3 remain open.')
sources = [root / path for path in [
    'Tools/Native/CodecOverlapOracle/owned_sse_feature_probe.cpp', 'Tools/Automation/Test-OwnedSseFeature394.ps1',
    'Tools/Automation/Audit-NativeCrtSse394.py', 'Tools/Automation/Export-NativeInstructionWindow394.ps1',
    'Tools/Automation/GhidraScripts/DumpNativeInstructionWindow.java', 'Doc/NativeCodecCrtContext.md']]
failure = art / 'NativeCoefficient394RawFlagRejected/result.json'
assert read(failure)['status'] == 'FAIL_RAW_FLAG_STORAGE_ASSUMPTION'
manifest = art / 'NativeCrtContext394Acceptance.json'
assert not manifest.exists(), 'One-shot publisher requires fresh manifest'
manifest.write_text(json.dumps(dict(status='PASS_SCOPED_STATIC_CRT_AND_OWNED_HOST_API', scope=scope,
    reports=reports, regressions=[pin(identity_path)], static=[pin(audit_path)] + audit['evidence'],
    sources=[pin(path) for path in sources], protected=prior['protected'],
    retainedFailures=prior['retainedFailures'] + [pin(failure)], productionFactoryInstalled=False,
    limitations=['Owned host API result is not original live flag observation',
        'Static initializer membership does not prove canonical startup execution or absence of later writes',
        'No coefficient construction/full synthesis/PCM/physical audio/persistence/Unity/C3 acceptance']),
    indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/ProjectProgress.metadata.json'
metadata = read(path)
metadata['boundaries'].append(dict(id='Native CRT SSE initialization and owned host feature observation',
    manifest=manifest.relative_to(root).as_posix(), sha256=pin(manifest)['sha256'].lower(), scope=scope,
    stages=dict(native='static5-instruction initializer/import/cinit-table and PE zero-fill provenance',
                oracle='fresh owned x86/x64 Windows API observation twice each, rawBOOL1 on this host',
                managed='not exercised; native host probe only', unity='not exercised',
                production='not integrated', acceptance='open'),
    blockers='Canonical context ownership, actual precision lifecycle/full coefficients/synthesis/PCM/audio/persistence/Unity/C3 remain open.'))
path.write_text(json.dumps(metadata, indent=2) + '\n', encoding='utf-8')
path = root / 'Doc/Plan.md'
text = path.read_text(encoding='utf-8-sig')
marker = 'Remaining gates, in dependency order:'
assert text.count(marker) == 1 and 'Progress394:' not in text
note = ('Progress394: recovered CRT SSE initializer55E2EA from sole knownflagstore; PE IAT574164 is '
        'Kernel32!IsProcessorFeaturePresent(10), rawBOOL stored5CE844, callbackreturns0. cinit/initTermE '
        'walk574448..574464 includes574454→initializer. Initial0 comes from PEzero-filled virtualtail, '
        'not raw file bytes; wrongrawstorageassertion retained/corrected. Fresh hidden x86/x64 ownedAPI '
        'queries twiceeach return1 on this host, exactbuild/source/ABI/protected identities PASS. No original '
        'initializer/game/global execution or live capture; dynamicwriters/canonicalcontext adoption still '
        'unproved. Initial sync decode, worker decode and rewind initialization contexts must remain distinct '
        'in caches and versioned producer state. No full coefficients/PCM/audio/persistence/Unity/production/C3 '
        'acceptance. Next complete coefficient construction in recovered explicit profiles, then real decoder/'
        'resource/audio startup integration. Evidence:Tools/Artifacts/CombatC3Animated/NativeCrtContext394Acceptance.json; '
        'Doc/NativeCodecCrtContext.md.\n\n')
path.write_text(text.replace(marker, note + marker, 1), encoding='utf-8')
print('PASS: static CRT394 and owned host observations published separately; C3 remains open.')
