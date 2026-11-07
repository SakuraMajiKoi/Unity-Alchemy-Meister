"""Correct source identities/frame count confusion using retained876metadata."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save891';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
proofs=['Tools/Artifacts/Save876/VerifiedA/storyAudit/restore-story876-audit.json','Tools/Artifacts/Frontend576/CodexLoad890StoryConstructionA/execution.json','Tools/Artifacts/Save888/VerifiedA/execution.json']
with (OUT/'test-intent-A.json').open('x',encoding='utf-8') as f:json.dump(dict(
    cause='890Unity hook confused two saved execution frames with preparation.Sources,which additionally contains CALLBACK_LOAD;it also treated callback as the root. Metadata876alreadyrecords allthree. Refusal before private construction prevented a partial frame or replacement.',
    correction='Shared metadata-only profile authenticates allthree identities and rawmode/day/cutoff/root. Actual saved66headless initializer now exercises the same profile before Unity. No source/hash weakening or ordinaryframe grant.',
    evidence=[dict(path=p,sha256=sha(ROOT/p)) for p in proofs],
    reachability='Same original66probe,then exact hidden-rendered Title/page6row6/66;candidate frame0 and caller/source/input/resource retirement. Shared runtime regression888reused by unchanged identities except added source-profile demand.',
    limits='No resumed storyframe/input/adoption/native/fullgraph/2s/C3acceptance;four875userlaunchersremain unchanged.'),f,indent=2)
for kind in ('Build','Verify'):
    body=(ROOT/f'Tools/Automation/{kind}-Save890.py').read_text(encoding='utf-8').replace('Save890','Save891').replace('BUILT890','BUILT891').replace('Freeze890','Freeze891').replace('Verify890','Verify891').replace('frozen890','frozen891')
    if kind=='Verify':
        body=body.replace("[('caller','--native-caller736'),('guard','--canonical-guard567')]","[('caller','--native-caller736'),('guard','--canonical-guard567'),('sourceInitialization','--restore-story-initialization879')]")
        body=body.replace('PASS_UNITY_ONLY_DELTA_SOURCE_CHECKS','PASS_ACTUAL_STORY_SOURCE_PROFILE')
    with (ROOT/f'Tools/Automation/{kind}-Save891.py').open('x',encoding='utf-8') as f:f.write(body)
print('Prepared891source-profile correction and authentic66component reachability before Unity.')
