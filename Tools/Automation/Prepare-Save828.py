"""Bind exact canonical framebuffer publication and share selected first-frame verification with the Unity Title route."""
from pathlib import Path
import json,uuid,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save828';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save827.py').read_text().replace('Save827','Save828').replace('BUILT827','BUILT828').replace('frozen827','frozen828')
    with (ROOT/f'Tools/Automation/{name}-Save828.py').open('x',encoding='utf-8') as f:f.write(s)
for name in ('Sys4CanonicalSession.NativeRestoreWitness828.cs','Sys4CanonicalRestoreProbe828.cs'):
    with (ROOT/'Ported Game/Assets/Scripts'/f'{name}.meta').open('x') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
(OUT/'intent-A.json').write_text(json.dumps(dict(changes=['Reuse canonical capture-before-Present/commit-after-success publisher on first private native framebuffer; exact owned1024x576RGBA, no desktop/synthesis',
    'Shared bounded first-frame probe for headless and actual Title/Town route; preserves all waits/render gates, public candidate guard and independent observed caller',
    'Per-complete-private-frame timing retained (every >16.67ms); session retires witness before native movie/device release'],
    native='No runtime render-enable change:827both saves present through authored range/force paths with automatic gate off.826Drew-only test was incomplete, not a proved missing native render-state restoration.',
    evidence='827firstMap/Town private Present1;13.8346ms/11.3359ms maximum measured completed passes; actual Unity and witness costs still separate',
    acceptance='Selected first-frame construction/continuation integration; no ordinary action, Title adoption, native/whole-corpus/persistence/2s/33ms/C3 grant',
    tests='Frozen selectedMap/Town common-probe+framebuffer checks, then exact actual Unity Title/Town source/owner/framebuffer/caller/retirement and relevant shared normal regressions'),indent=2)+'\n')
failure=OUT/'patch-validation-failure-A.json'
failure.write_text(json.dumps(dict(status='FAIL_PATCH_VALIDATION',raw='apply_patch verification failed: invalid patch: multiple operations target RestoreFrame824Tests.cs',
    cause='Delete/add of the same path in one patch is refused before mutation',correction='Applied distinct production updates; retained old probe and added new shared-probe828 test class/changed call. No source reset or evidence overwrite.'),indent=2)+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save828 patch validation',build='working-source828',subsystem='workflow',classification='Atomic patch rejection before mutation',
    normalized_signature='apply_patch duplicate target RestoreFrame824Tests.cs',raw_signature='invalid patch: multiple operations target same file',
    evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(failure.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared828 first native framebuffer witness/shared actual-Unity probe; no active replacement/writes.')
