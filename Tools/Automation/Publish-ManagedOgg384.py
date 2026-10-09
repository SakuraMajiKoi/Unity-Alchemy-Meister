"""Publish scoped non-silent candidate binding and explicit context evidence."""
from pathlib import Path
import hashlib
import json
root=Path.cwd()
art=root/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
prior=read(art/'ManagedOgg382Acceptance.json')
for ref in prior['protected']:assert pin(root/ref['path'])['sha256']==ref['sha256']
reports=[]
for repeat in range(2):
    for name,count in [('candidate-ogg382-tests.json',90),('candidate-signal384-tests.json',34)]:
        p=art/f'ManagedOgg384Final/repeat-{repeat}'/name
        result=read(p)
        assert result['status'].startswith('PASS_SCOPED') and result['checks']==count
        if count==34:
            assert all(r['encodedBytes']==17695 and all(q['bytes']==65536 and q['blocks']==128 for q in r['passes']) for r in result['rows'])
        reports.append(pin(p))
identity=art/'ManagedOgg384Final/identity.json'
obj=read(identity)
assert obj['status']=='PASS_SCOPED_MANAGED_REAL_CODEC_CANDIDATE'
assert all(r['checks']==90 and r['signalChecks']==34 for r in obj['reports'])
for key in ['binary','assembly']:assert pin(root/obj[key]['path'])['sha256']==obj[key]['sha256']
assert pin(root/'Tools/Native/OggCodecBridge/ogg_codec_bridge.cpp')['sha256']==obj['sourceSha256']
assert pin(root/'Tools/Native/OggCodecBridge/ogg_codec_bridge.def')['sha256']==obj['exportsSha256']
sources=list(dict.fromkeys(root/ref['path'] for ref in prior['sources']))
sources += [root/'Tools/Native/OggCodecBridge/owned_signal_fixture.h',root/'Tools/Automation/Test-ManagedOggSignal384.ps1']
static=prior['static'][:]
for folder in ['NativeAudioFpu383','NativeAudioFpu383Startup','NativeAudioFpu383Cinit']:
    static += [pin(p) for p in sorted((art/folder).glob('*')) if p.suffix in ['.txt','.json']]
diagnosis=art/'ManagedOgg384SplitContext/context-diagnosis.json'
assert read(diagnosis)['status']=='PASS_SCOPED_CONTEXT_DIAGNOSIS'
reports.append(pin(diagnosis))
failures=prior['retainedFailures']+[pin(art/'ManagedOgg384Signal/repeat-0.stderr.log')]
scope=('Owned stereo non-silent public1.0 x86 codec binding:90 lifecycle/safety and34 signal checks twice PASS. '
    '17695-byte encoded fixture uses five4096 input reads;128 output blocks/65536 PCM bytes per pass. '
    'Four separate init/decode24/53 contexts match direct public C codec plus x87/SSE2 hardware conversion byte-exactly. '
    'Initial all-decode-precision oracle assumption retained:53-init/24-decode changes one byte. '
    'Reference failure retires allocated sync state, restores caller CW, publishes no PCM. '
    'Final identity prose mistakenly says32 signal checks; reports/numeric identity prove34, publisher corrects scope without overwriting history. '
    'No original full synthesis/PCM equivalence, physical audio, new Unity, persistence, production or C3 acceptance.')
manifest=art/'ManagedOgg384Acceptance.json'
assert not manifest.exists()
manifest.write_text(json.dumps(dict(status='PASS_SCOPED_NON_SILENT_CODEC_BINDING',scope=scope,
    reports=reports,regressions=[pin(identity)],sources=[pin(p) for p in sources],static=static,
    protected=prior['protected'],retainedFailures=failures,productionFactoryInstalled=False,
    limitations=['Public C reference independently exercises binding/conversion, not independent native synthesis',
        'Native FPU startup/control/worker evidence is static; decoder-call contexts still unobserved',
        'Explicit context switch after rewind is owned fixture policy, not a native schedule',
        'No physical audio, candidate Unity, full persistence, production or C3 acceptance']),indent=2)+'\n',encoding='utf-8')
p=root/'Doc/ProjectProgress.metadata.json';meta=read(p)
for boundary in meta['boundaries']:
    if boundary['manifest'].endswith('ManagedOgg382Acceptance.json'):
        boundary['manifest']=manifest.relative_to(root).as_posix();boundary['sha256']=pin(manifest)['sha256'].lower()
        boundary['scope']+=' Reviewed384 refresh:90 candidate checks twice after context/reference changes; earlier full64 remains historical and separate.'
        boundary['stages']['managed']='90 real x86 candidate checks twice refreshed384; earlier separate full64 regressions historical'
meta['boundaries'].append(dict(id='Non-silent stereo genuine codec binding and explicit precision contexts',
    manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=scope,
    stages=dict(native='scoped old codec contracts plus static CRT precision/math/worker383',
        oracle='direct public C codec and hardware quantization; corrected split contexts; native synthesis unknown',
        managed='34 signal and90 lifecycle checks twice',unity='not exercised for candidate',production='not integrated',acceptance='open'),
    blockers='Original synthesis/compiler/CRT/PCM/math and decoder-call contexts, VFS/physical audio/persistence/canonical Unity/C3 comparison remain open.'))
p.write_text(json.dumps(meta,indent=2)+'\n',encoding='utf-8')
p=root/'Doc/Plan.md';s=p.read_text(encoding='utf-8-sig');assert 'Progress384:' not in s
note=('Progress383/Progress384: static CRT/control/math/worker evidence reconfirms distinct startup/main/worker contexts; '
    'actual decoder-call context still unobserved. Candidate supports explicit per-call-owner24/53 selection. '
    'Owned stereo non-silent binding34 and refreshed lifecycle90 checks twice PASS. Five input reads,128 blocks/65536 PCM bytes; '
    'four init/decode contexts byte-match direct public C/hardware conversion. Initial reference used wrong init context; '
    'corrected split53-init/24-decode changes one byte; failure retained. C3 open. No original PCM, physical audio, Unity, '
    'persistence or production acceptance. Next audit smallest allocation-free native math boundary completely before '
    'any isolated original-code oracle; no game entrypoint/AppData/process execution authorized by partial listings. '
    'Evidence: Tools/Artifacts/CombatC3Animated/ManagedOgg384Acceptance.json.\n\n')
p.write_text(s.replace('Remaining gates, in dependency order:',note+'Remaining gates, in dependency order:',1),encoding='utf-8')
print('PASS: scoped stereo/context384 evidence published; C3 remains open.')
