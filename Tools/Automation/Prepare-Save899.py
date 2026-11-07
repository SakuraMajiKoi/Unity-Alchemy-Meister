"""Consolidate pinned story/liveguard/manual-origin and regression correction."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save899';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
with (OUT/'test-intent-A.json').open('x',encoding='utf-8') as f:json.dump(dict(
    reason='898owned guarded story GameSession passed;Map batch stopped before Map gameplay at obsolete !Supported(1)assertion. Update the expectation for the separately hash-pinned supported story route,retain unknownmode0/5 refusals. Export ownedfirstprobe costs via observedFirst855,including failures;897/898missing firstcosts remain unknown and ledgered.',
    changed='Fresh explicit manual-user originalstory command admission and separate pre-frame session preparation using existing ordinary unregistered scenario services. Agent defaults remain guarded;userorigin requires complete manualflags and refuses alltest/report/quiet/batch/mixed modes. Noactiveguard/cachetoggle. Client/movie/outcome allow only preparedguard or that separateuserorigin;normal flags stilldefaultfalse. No userlauncher until exactguardedUnityandalloldprofiles pass.',
    evidence=[dict(path=p,sha256=sha(ROOT/p)) for p in ['Tools/Artifacts/Save898/VerifiedA/failure.json','Tools/Artifacts/Save898/VerifiedA/storyOwned/story897-owned.json','Tools/Artifacts/Save898/BudgetA/execution.json']],
    rationale='Shared client/source/movie/outcome origin changes and newadmission safety:run pureuserpolicy,ownedstory,privatecontinuation and fullapplicable shared regression batch on fresh899once. Then actualguardedTitle/adoption/normalUnityand oldfourprofiles on exactUnity899build. Agent neverlaunchesuserorigin orreads its output.',
    limits='Normaluserstory pixels/audio/physicalentry remain futuremandatorytest;fullnative/corpus/persistence/writing/2s/C3open. Originalfiles immutable andunsupportedslots refused.'),f,indent=2)
for kind in ('Build','Verify'):
    body=(ROOT/f'Tools/Automation/{kind}-Save898.py').read_text(encoding='utf-8').replace('Save898','Save899').replace('BUILT898','BUILT899').replace('frozen898','frozen899').replace('Frozen898','Frozen899')
    if kind=='Verify':body=body.replace('    for name,mode in [',"    for name,mode in [('userPolicy','--user-story-policy899'),",1)
    with (ROOT/f'Tools/Automation/{kind}-Save899.py').open('x',encoding='utf-8') as f:f.write(body)
print('Prepared899consolidatedstory origin/costexport/source-supportedMapassertion/full17stagebatch;agentsguarded.')
