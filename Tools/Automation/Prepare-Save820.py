"""Prepare guarded continuation integration, shared ordinary closure and observed text owner."""
from pathlib import Path
import json,uuid,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Tools/Artifacts/Save820';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save819.py').read_text().replace('Save819','Save820').replace('BUILT819','BUILT820').replace('frozen819','frozen820')
    with (ROOT/f'Tools/Automation/{name}-Save820.py').open('x',encoding='utf-8') as f:f.write(s)
with (ROOT/'Ported Game/Assets/Scripts/Sys4CanonicalSession.NativeRestoreText820.cs.meta').open('x') as f:
    f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
intent=dict(changes=['Opt-in canonical continuation closure, same immutable preparation cache and budget; no preloader reattachment',
    'Canonical font possibility closure/direct/ADV preparation before authored source initialization',
    'Independent observed message configuration clone; no first-run substitution on opted-in restore route'],
    tests=['Genuine Map/Town saved-source sequence + cold service/config assertions','Guard-before-source and missing-guard paths retain previous small profile',
    'Shared closure/ADV optional parameters preserve ordinary startup defaults; actual Unity integration required after component checks'],
    deferred=['Normal frame permit, input ownership and full image preparation audit','Session adoption, playable user build, all save writers','Full corpus/native/persistence/performance acceptance'])
(OUT/'intent-A.json').write_text(json.dumps(intent,indent=2)+'\n',encoding='utf-8')
# Retain the read-only lookup mistake; actual path was discovered by rg immediately.
failure=OUT/'source-lookup-failure-A.json'
failure.write_text(json.dumps(dict(status='FAIL_READ_ONLY_LOOKUP',command="rg on guessed FieldDevelopmentFrontend646.Restore790.cs",exit=1,
    actual='Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.Restore790.cs',
    cause='Guessed a source filename before discovery; no runtime or filesystem mutation',correction='rg --files returned the actual path; read it once'),indent=2)+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save820 read-only source discovery',build='working-source820',subsystem='workflow',classification='Read-only lookup failure',
    normalized_signature='Guessed FieldDevelopmentFrontend646.Restore790.cs absent',raw_signature='rg exit1 OS error2; actual Sys4CanonicalFieldDevelopment.Restore790.cs discovered',
    evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(failure.read_bytes()).hexdigest())),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared820 continuation services; normal frames/adoption/writers remain blocked.')
