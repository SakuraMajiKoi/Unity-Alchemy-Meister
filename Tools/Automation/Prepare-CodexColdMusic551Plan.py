"""One corrected compact integration: cold readiness versus retained550 timing failure."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())
assert read(a/'CodexColdMusic551A/execution.json')['status']=='PASS'
assert read(a/'CodexColdMusic551A/Result/result.json')['checks']==12
assert read(a/'CodexColdMusicCompile551B/identity.json')['status']=='PASS'
assert read(a/'CodexColdMusic551Supplemental/result.json')['status']=='PASS'
old=read(r/'Tools/Artifacts/Workflow/Plans/codex-c020-music-ready-550c.json')
sources=[r/x['path'] for x in old['source_pins'] if not x['path'].endswith('CodexMusicCompile550B/identity.json')]
sources += [r/'Ported Game/Assets/Scripts/Sys4BattleMusicPreparationCandidates.cs',a/'CodexColdMusicCompile551B/identity.json']
plan=dict(milestone='551-C020-cold-selected-battle-music',changed=[
    'Sys4NativeOggPreparedStreams: held exact-task pending/unclaimed metadata query; no worker/replay/claim/retirement change.',
    'Sys4BattleMusicPreparationCandidates: actual parsed FIELD direct literal0x55 writes to global4FDC4 only; ignores dynamic ADD/local alternatives and never executes VM.',
    'CanonicalSessionSound: cold candidate task cache keyed by musicID/mode, validated again by sourceID/logicalID/shared byte identity/exact owned task eligibility; otherwise original entry preparation.',
    'CanonicalSessionUnityProbe: cold literal candidates prepared before existing cold Complete/live.Start. Entry keeps readiness join and reports actual reuse/readiness/wait. No clock rewind, authored duration, native comparator threshold or movie mode policy change.'],
    invariants=old['invariants'],
    reusableEvidence=['550 exact-source completion/media equivalence contract remains relevant but current source changed.550compact route PASS26.7804ms yet native3differences and623.6232ms entry wait; not reused as corrected-source integration proof.',
    '551A current runtime compile/12actual FIELD and controlled task metadata checks PASS.551Supplemental runs11completion/9readiness/49parsed input checks on same assembly.551B actualUnitycompilePASS80.62seconds.',
    '535four realmedia replay/fallback checks run after this route; unrelated claims and native user acceptance remain separate. No full legacy broad chain at this development diagnostic boundary.'],
    unresolved=['548active86.5473ms soundstall cause unknown;550timing regression cause unknown. Cold prep is an explicit readiness/loading improvement, not assumed historical cause.',
    'Source/mode identity cache is Editor fixture scope. Dynamic FIELD music domain remains unknown; fallback retained. Task eligibility is a snapshot, codec claim/byte matching remains authoritative.',
    'Native manager scheduling, animated samebuild, HP, FB006, production/player/persistence/manual gates remain. Proposed8.2policy not applied.'],
    source_pins=[pin(p) for p in dict.fromkeys(sources)],
    stages=[dict(name='unity-compact-cold-music',command=['C:/Program Files/PowerShell/7/pwsh.exe','-NoProfile','-NonInteractive','-File','Tools/Automation/Test-UnityCanonicalSession533.ps1','-ArtifactDirectory','Tools/Artifacts/CombatC3Animated/CodexBattleOff551C','-Profile','battleoff','-ReleaseCode','-BattleCapture','-SoundLoadTrace'],reason='One changed-source compact run falsifies cold candidate preparation/exact task reuse and determines whether native timing differences remain when selected BGM32 is already ready at BTLentry.551fixtures/compile cannot prove actual Unity loading/frame/clock integration; no repeated unchanged profile.',reaches='Authored TITLEConfig11 to FIELD writes global4FDC4=32 then BTL BF@3FB0 consumes it. Cold collector reads the same parsedFIELD. Entry reports candidates/taskReused/initiallyReady/waitMs; live load readiness and realmedia byte equality retained. Existing compactD3/D4/D5 capture plus fixed nativePTS analysis tests remaining timing without retuning.',timeoutSeconds=3100)],stopOnFailure=True)
p=r/'Tools/Artifacts/Workflow/Plans/codex-c020-cold-music-551c.json'
with p.open('x',encoding='utf-8') as f:json.dump(plan,f,indent=2);f.write('\n')
print(p.relative_to(r))
