"""Prepare genuine selected mode images and use ordinary ADV font starts, preserving full font graph."""
from pathlib import Path
import json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save823';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save822.py').read_text().replace('Save822','Save823').replace('BUILT822','BUILT823').replace('frozen822','frozen823')
    if name=='Verify':
        old="[('refusal798','--restore-preload-refusal798'),('preloads797','--restore-preloads797'),('town811','--restore-town811'),('calls791','--restore-calls791'),('source787','--restore-source787'),('guard','--canonical-guard567')]"
        assert old in s;s=s.replace(old,"[('preloads797','--restore-preloads797'),('town811','--restore-town811')]")
        s=s.replace("import hashlib,json,os,subprocess,traceback,runpy","import hashlib,json,os,subprocess,traceback,runpy,time")
        s=s.replace("p=subprocess.run(cmd,cwd=ROOT,capture_output=True,timeout=180)","start=time.perf_counter();p=subprocess.run(cmd,cwd=ROOT,capture_output=True,timeout=180)")
        s=s.replace("dict(stage=name,exit=p.returncode,command=cmd)","dict(stage=name,exit=p.returncode,command=cmd,seconds=time.perf_counter()-start)")
    with (ROOT/f'Tools/Automation/{name}-Save823.py').open('x',encoding='utf-8') as f:f.write(s)
(OUT/'intent-A.json').write_text(json.dumps(dict(changes=['Use exactly ordinary sized font starts for GSMES/SC0000 ADV packets, not all3192possible font states; font graph/direct profiles remain intact',
    'Prepare existing Town/Map/Shop/Arena/Workshop image recipes in the same private canonical loader',
    'Use shared canonical fresh ADV ownership/7207C setup before source initialization'],
    tests='Affected opted-in genuine Map/Town source/owner/config/image routes; reuse frozen822 exact missing/rejected guard, callback/source/quarantine checks because those profiles do not opt into the changed helper',
    prerequisites='Frozen822selectedMap/Town source sequences+47checks each passed; no normal frames or adoption',
    limits='Actual Unity integration required; selected normal-frame readiness/input/outcome not yet granted; all writers remain disabled'),indent=2)+'\n')
print('Prepared823 affected selected-route tests; reuse822unchanged guard/callback profiles.')
