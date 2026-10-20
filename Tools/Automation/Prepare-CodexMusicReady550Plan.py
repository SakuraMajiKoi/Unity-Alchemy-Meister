"""Frozen compact route reaches new readiness join and missing actual schedule values."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())
assert read(a/'CodexMusicReady550A/execution.json')['status']=='PASS'
assert read(a/'CodexMusicReady550A/Result/result.json')['checks']==11
assert read(a/'CodexMusicCompile550B/identity.json')['status']=='PASS'
old=read(r/'Tools/Artifacts/Workflow/Plans/codex-c020-sound-load-549c.json')
sources=[r/x['path'] for x in old['source_pins'] if not x['path'].endswith('CodexSoundCompile549B/identity.json')]
sources.append(a/'CodexMusicCompile550B/identity.json')
plan=dict(milestone='550-C020-selected-music-ready-compact',changed=[
 'Prepared Ogg owner exposes exact source Task while old void API delegates to the same task/retained list. Replay/fallback/bytes/retirement unchanged.',
 'Editor Sound exposes selected music Task; existing BTL loading starting hook joins only that task with existing60second owned Sound deadline. Adds initiallyReady/ready/waitMs evidence; no new VM/native wait or clock sample.',
 '550 run is authored TITLEConfig11 compact route, first use of548 exact-input/pre-dispatch schedule diagnostics on this profile. SoundLoadTrace retained for source/readiness identity; no mode skip, event threshold or duration adjustment.'],
 invariants=old['invariants'],
 reusableEvidence=['550A11controlled exact-source completion/legacy API/independent pending task checks; no native/media success proof.550B actualUnityrelease compilePASS20.35seconds, new runtime/editor code compiled before route.',
 '549source-identified animated route passed26.2388ms,69loads,19ready at BGM32load.54886.5473ms failure retained; incomplete selected preparation is a source contract gap, not established548cause. No unchanged diagnostic replay.',
 '546compact timing remains DIFFERENT atdim/cards andcounter/hit2 under actual60Hz. Old reports lack actualparsed hash/schedule locals.550 reaches new observations and readiness contract, so one compact run answers a missing gate rather than retesting unchanged behavior.',
 '54849observer and5499metadata checks reuse within unchanged observer/getter conditions. Existing media transcript comparison runs in driver completion; no full legacy broad chain until corrected integration boundary. Native/player/state/persistence/manual gates remain.'],
 source_pins=[pin(p) for p in sources],stages=[dict(name='unity-compact-selected-music-ready',command=['C:/Program Files/PowerShell/7/pwsh.exe','-NoProfile','-NonInteractive','-File','Tools/Automation/Test-UnityCanonicalSession533.ps1','-ArtifactDirectory','Tools/Artifacts/CombatC3Animated/CodexBattleOff550C','-Profile','battleoff','-ReleaseCode','-BattleCapture','-SoundLoadTrace'],
 reason='One corrected-source compact integration validates selected BGM completion before first live load and captures previously missing exact parsed compact schedule/local values. Actual runtime/frame/native timing cannot be inferred from task fixtures or549animated profile.548failure stays open regardless of result; no threshold widening or544Fextra ticks.',
 reaches='Same authored TITLEConfigitem11->FIELD keyboard route->BTLcompact->REWARD->FIELD. BTL first instruction runs selected music preparation/join in existing loading hook; report recordsready/waitMs and native media equivalence. BTLcompact14030D3/14034D4/140ACD5 points correlate actual locals1001/1002/101D/101E with capture samples.',timeoutSeconds=3100)],stopOnFailure=True)
p=r/'Tools/Artifacts/Workflow/Plans/codex-c020-music-ready-550c.json'
with p.open('x',encoding='utf-8') as f:json.dump(plan,f,indent=2);f.write('\n')
print(p.relative_to(r))
