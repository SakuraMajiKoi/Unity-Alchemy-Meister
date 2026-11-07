"""Batch893ordinary guarded dialogue input on the unchanged892runtime."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save893';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
proof=ROOT/'Tools/Artifacts/Save892/VerifiedA/execution.json';d=json.loads(proof.read_text());assert d['status']=='PASS_GUARDED_STORY_FRAME_AND_SHARED_REGRESSIONS' and len(d['stages'])==14
with (OUT/'test-intent-A.json').open('x',encoding='utf-8') as f:json.dump(dict(reason='892guarded private firstframe and full14-stage applicable shared regressions pass.893changes only probe code,not runtime. Continue ordinary native dialogue input/nextwait on the same private candidate,using source-derived noncontrol click point and owned event pair. No direct action masks/gameplay writes.',reused=dict(path=proof.relative_to(ROOT).as_posix(),sha256=sha(proof)),scope='Guarded private source/resource/firstPresent/one dialogue click,not actualTitle/Unity/adoption/native/normalpixels/user/2s/C3 acceptance.'),f,indent=2)
for kind in ('Build','Verify'):
    body=(ROOT/f'Tools/Automation/{kind}-Save891.py').read_text(encoding='utf-8').replace('Save891','Save893').replace('BUILT891','BUILT893').replace('frozen891','frozen893')
    if kind=='Build':
        lines=body.splitlines();lines=["    create('intent.json',dict(scope='Frozen893test-only dialogue acknowledgement delta;runtime89214-stage proof reused. No test execution or adoption acceptance from build.',sources=pins))" if "    create('intent.json',dict(scope=" in s else s for s in lines];body='\n'.join(lines)+'\n'
    else:
        a=body.index('    for name,mode in [');b=body.index(':\n',a)
        body=body[:a]+"    for name,mode in [('storyAction','--restore-story-action893'),('guard','--canonical-guard567')]"+body[b:]
        body=body.replace('PASS_ACTUAL_STORY_SOURCE_PROFILE','PASS_PRIVATE_GUARDED_STORY_ACTION')
        lines=body.splitlines();lines=["(OUT/'intent.json').write_text(json.dumps(dict(assemblySha256=identity,sourcesStable=True,reason='893test-only ordinary guarded story dialogue input. Reuse unchanged892runtime/full14-stage shared proof;no native/actualTitle/Unity/adoption/user/2s/C3 acceptance.'),indent=2))" if s.startswith("(OUT/'intent.json')") else s for s in lines];body='\n'.join(lines)+'\n'
    with (ROOT/f'Tools/Automation/{kind}-Save893.py').open('x',encoding='utf-8') as f:f.write(body)
print('Prepared893ordinary guarded story acknowledgement;runtime unchanged;allframecosts retained.')
