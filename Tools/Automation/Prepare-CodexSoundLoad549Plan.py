"""One source-identified diagnostic route for the548 sound-loading failure."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())
assert read(a/'CodexSoundLoad549A/execution.json')['status']=='PASS'
assert read(a/'CodexSoundLoad549A/Result/result.json')['checks']==9
assert read(a/'CodexSoundCompile549B/identity.json')['status']=='PASS'
old=read(r/'Tools/Artifacts/Workflow/Plans/codex-c020-movie-timing-548c.json')
plan=dict(milestone='549-C020-identified-sound-load',changed=[
 'Opt-in paired PCM load observer records actual source/channel/return and held preparation task/outcome metadata. Observer absent leaves original protocol/source/audio behavior and ordering unchanged; no readiness/adoption fix.',
 'Editor Sound host stores bounded scalar observations; flag SoundLoadTrace enabled only for this diagnostic. Load exceptions retain an incomplete sample. D3/D4/D5 and exact-input548 diagnostics/helper547C/60Hz546/capture545 policy retained.'],
 invariants=old['invariants'],
 reusableEvidence=['548 actual animated route reached FIELD but FAILED86.5473ms active frame at BTL21C49E8 with soundload69.2009ms and222exchanges, failure59dd9b0bb23a1e4217cfb71a retained. Existing source/frame traces narrow interval to BGM mark but lack actual load resource/transcript pairing, so unchanged evidence cannot resolve its operation/adoption.',
 '549A current runtime build +9metadata checks passed; supplied controlled task failure tests pending/failure counts with no worker/device/audio/native process. These do not prove live Sound identity or timing.',
 '549B actual6000.5.8f1 release compile-only PASS with fresh source/assembly/protected pins. New Editor types compiled before longrun; compiler-only is not gameplay proof.',
 '547 ordinarytransport39checks and548 inputobserver49checks reused within unchanged sources/conditions. Native timing still open; no threshold/golden/profile bypass and no automatic attribution of any later pass to a fix.'],
 source_pins=[pin(r/x['path']) for x in old['source_pins']],
 stages=[dict(name='unity-battle-sound-load-identity',command=['C:/Program Files/PowerShell/7/pwsh.exe','-NoProfile','-NonInteractive','-File','Tools/Automation/Test-UnityCanonicalSession533.ps1','-ArtifactDirectory','Tools/Artifacts/CombatC3Animated/CodexBattleSound549C','-Profile','battle','-ReleaseCode','-BattleCapture','-SoundLoadTrace'],
 reason='One instrumented route after548’s first unlocalized sound-load hard failure. New per-load identity/readiness/adoption observations are necessary to identify source and matching route boundary; no unchanged failure replay or proposed performance fix. Source/audio/clock/game behavior preserved, diagnostic overhead remains scoped.',
 reaches='Same canonical fresh TITLE/FIELD/BTL animated route as548 reaches actual Sys4NativeDirectSoundPcmSound.LoadChannel, including BGM mark3FB0 and later21C49E8. Report soundLoads now pairs actual channel/source/outcome with global pass/phase; traces and exact input preserved.',timeoutSeconds=3100)],stopOnFailure=True)
plan['source_pins'] += [pin(r/'Tools/Automation/Test-UnityCompile549.ps1'),pin(a/'CodexSoundCompile549B/identity.json')]
p=r/'Tools/Artifacts/Workflow/Plans/codex-c020-sound-load-549c.json'
with p.open('x',encoding='utf-8') as f:json.dump(plan,f,indent=2);f.write('\n')
print(p.relative_to(r))
