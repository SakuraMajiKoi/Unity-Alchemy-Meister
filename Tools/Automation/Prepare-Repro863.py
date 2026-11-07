"""Freeze a focused same-runtime minimap reproduction with intermediate witnesses."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save863'
for kind in ('Build','Verify'):
    old=ROOT/f'Tools/Automation/{kind}-Save862.py';new=ROOT/f'Tools/Automation/{kind}-Save863.py';text=old.read_text().replace('862','863')
    if kind=='Verify':
        a="[('field855','--restore-field855'),('map837','--restore-map837'),('townRegression','--restore-owned832'),('caller','--native-caller736'),('boundary','--native-boundary737'),('normalHost','--canonical-budget562-regression'),('guard','--canonical-guard567')]"
        assert a in text;text=text.replace(a,"[('field855','--restore-field855')]");text=text.replace('PASS_SELECTED_MAP_CORE_AND_AFFECTED_REGRESSIONS','CAPTURED_FIELD_REPRO_DIAGNOSTIC_ONLY')
    with new.open('x',encoding='utf-8',newline='\n') as f:f.write(text)
prior=json.loads((ROOT/'Tools/Artifacts/Frontend576/CodexLoad862A/intent.json').read_text())
allowed={'Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalRestoreField855.cs','Ported Game/Assets/Scripts/Sys4CanonicalRestoreViewDriver834.cs'}
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
changed=[p['path'] for p in prior['sources'] if p['path'].endswith('.cs') and sha(ROOT/p['path'])!=p['sha256']]
assert set(changed)==allowed,changed
with (OUT/'same-production-runtime-A.json').open('x',encoding='utf-8') as f:json.dump(dict(status='UNCHANGED_862_PRODUCTION_VM_RENDERER',changedExistingUnitySources=changed,newHelper='Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalMinimapWitness863.cs',scope='Only diagnostic driver/fixture/capture helper changed; ordinary source,VM,graphics,source release/record erase,input guards and save handlers unchanged from862. No correction yet.'),f,indent=2)
print('Prepared863 focused intermediate-state reproduction;production VM/renderer unchanged from862.')
