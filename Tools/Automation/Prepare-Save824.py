"""Private complete-frame verification through the same canonical interpreter/owner, never public activation."""
from pathlib import Path
import json,uuid,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save824';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save823.py').read_text().replace('Save823','Save824').replace('BUILT823','BUILT824').replace('frozen823','frozen824')
    if name=='Verify':
        old="[('preloads797','--restore-preloads797'),('town811','--restore-town811')]"
        assert old in s;s=s.replace(old,"[('frame824','--restore-frame824'),('townFrame824','--restore-town-frame824')]")
    with (ROOT/f'Tools/Automation/{name}-Save824.py').open('x',encoding='utf-8') as f:f.write(s)
for name in ('Sys4Vm.NativeRestoreFrame824.cs','Sys4CanonicalSession.NativeRestoreFrame824.cs'):
    with (ROOT/'Ported Game/Assets/Scripts'/f'{name}.meta').open('x') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
(OUT/'intent-A.json').write_text(json.dumps(dict(changes=['Copy observed caller interactive-message host policy; never infer a saved field/default',
    'Factor unchanged StepFrame interpreter body; public incomplete-candidate refusal remains unconditional',
    'One private owning-thread/VM/session/Sound/clock/input/source/image/font/direct/ADV/movie-frame permit after selected zero-resource source graph/caller completion',
    'Existing canonical GameSessionOwner receives exact private interpreter entry; same frame/budget/manager presentation gates'],
    safety='No Title/session replacement, writers, root/modal playback grant, legacy VM transplant, synthetic clock/pacing or partial-frame publication. Invalid/faulted/retired permits refuse.',
    tests='Genuine Map/Town first bounded private frame/draw plus existing construction assertions; actual Unity integration required after pass',
    reuse='823exact selected source/font/image checks;822exact unsupported guard/callback/source/quarantine profiles; full ordinary shared-owner regression required at integration boundary',
    limits='No ordinary interaction/whole-corpus/native/persistence/2s/33ms/C3 acceptance; first concrete runtime failure retained and addressed'),indent=2)+'\n')
failure=OUT/'source-lookup-failure-A.json'
failure.write_text(json.dumps(dict(status='FAIL_READ_ONLY_LOOKUP',command='rg on guessed Sys4Vm.NativeSave712.cs',exit=2,
    actual='Ported Game/Assets/Scripts/Sys4Vm.NativeSaveCandidate712.cs',cause='Guessed suffix before path discovery; no runtime/file mutation',
    correction='rg --files located the actual source; inspected it once. Future unknown filenames must be discovered first.'),indent=2)+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save824 read-only candidate source discovery',build='working-source824',subsystem='workflow',classification='Read-only lookup failure',
    normalized_signature='Guessed Sys4Vm.NativeSave712.cs absent',raw_signature='rg OS error2; actual Sys4Vm.NativeSaveCandidate712.cs discovered',
    evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(failure.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared824 private complete-frame verification; public load/adoption/writes unchanged.')
