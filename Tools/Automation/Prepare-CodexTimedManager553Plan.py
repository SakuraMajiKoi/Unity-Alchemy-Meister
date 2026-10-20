"""Freeze changed recorded-clock manager for one development compact integration."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())
assert read(a/'CodexTimedManager553AfterC/execution.json')['status']=='PASS'
assert read(a/'CodexTimedManager553AfterC/Result/result.json')['checks']==32
assert read(a/'CodexTimedManager553RegressionD/execution.json')['status']=='PASS'
assert read(a/'CodexTimedManagerCompile553E/identity.json')['status']=='PASS'
old=read(r/'Tools/Artifacts/Workflow/Plans/codex-c020-cold-music-551c.json')
sources=[r/x['path'] for x in old['source_pins'] if not x['path'].endswith('CodexColdMusicCompile551B/identity.json')]
sources += [a/'CodexTimedManagerCompile553E/identity.json',r/'Ported Game/Original Game/patch/FIELD.BIN']
plan=dict(milestone='553-C020-recorded-timed-manager',changed=[
    'Sys4Vm.TryWaitTimedBranch: recorded profile only, delay>=50 invokes actual Sleep1 and yields; short positive delay sleeps within same manager and selects callback using retained elapsed; dispatch Sleep0 ends host pass. Legacy synthetic profile unchanged.',
    'Sys4TimerState: bounded manager sleep0..49 requires idle recorded owner, no clock observation/fabricated advancement, optional host-pass yield.',
    'ISys4RecordedHostClock and WorkspaceHostClockJournal: explicit TimedBranchSleep tag28, old tags unchanged; bounded validation, binary roundtrip/replay and mismatch rejection. Existing historical journal behavior is not auto-migrated or production accepted.',
    'CanonicalSessionUnityProbe: accepts actual manager-validated sleep0..49 in its owned synchronous sleep callback; subtracts measured authored sleep as before. ShortSleeps diagnostic now includes bounded manager sleeps. No source/VFS/RNG/input/native duration/comparator thresholds changed.'],
    invariants=old['invariants'],
    reusableEvidence=['552retained native manager instruction-order proof and9current551VM synthetic-clock tests identify discrepancy, not live cause.553Before initial header setup failure retained/fa6a03848e5f74d8804f0331; corrected BeforeB demonstrates contract failure/7ca78c6d1ac3b11bd7db2e35.',
    '553AfterC32recorded fake-clock manager/journal checks PASS including1/9/10/16/49/50ms and oversleep.553RegressionD119journal+140recorded C8+510callback+22cooperative short sleep+51legacy timed callback checks PASS. None executes OS sleep/native media or replaces Unity timing.',
    '553E actualUnityreleasecompilePASS21.996seconds; source pinning includes all affected runtime/editor code.551cold BGM already-ready/reused0.0068ms/27.0104ms route is retained but VM/journal changed, so cannot be reused as this build live proof.',
    'Four real media byte-equivalence cases run after measured passes. First changed-source compact run is development integration, not full acceptance. Same corrected build animated/player/persistence/production/manual gates and broader milestone regressions remain. Proposed8.2policy remains unapplied.'],
    unresolved=['Fixed551native comparator StopIteration retained. Do not change thresholds or force a timeline if detection fails; inspect recorded phase/callback evidence.548hard failure cause unknown.',
    'Full native interrupt/control/final-record/caller contracts remain partial; new journal tag rejects mismatched replay instead of adopting an old correction profile. Production capability/version migration not proved. No native save writer/import.',
    'Compare only actual measured cadence, nativePTS intervals and complete frames; no544Fextra tick, backdated timestamps or inferred original clock.'],
    source_pins=[pin(p) for p in dict.fromkeys(sources)],
    stages=[dict(name='unity-compact-timed-manager',command=['C:/Program Files/PowerShell/7/pwsh.exe','-NoProfile','-NonInteractive','-File','Tools/Automation/Test-UnityCanonicalSession533.ps1','-ArtifactDirectory','Tools/Artifacts/CombatC3Animated/CodexBattleOff553F','-Profile','battleoff','-ReleaseCode','-BattleCapture','-SoundLoadTrace'],reason='One decisive changed-source run tests recorded D5 manager sleep/sample behavior on actual Unity, including FIELD movement and compact exchange callbacks. Fake clocks/compile/legacy callback tests cannot prove real sleeps, callback presentation, frame accounting or native timing.551failure retained; no repeat of unchanged source.',reaches='Authored TITLEConfig11->FIELD->BTLcompact->REWARD->FIELD. BUNKIMOVE and BTL D3/D4/D5 use attached recorded clock; compact14030schedule has actual locals0/600/16/38. Existing exact-source/timed-point and movie/sound diagnostics retained. Source/protected/input pins freeze route; post-run fixed nativePTS comparison and ledger include failures.',timeoutSeconds=3100)],stopOnFailure=True)
p=r/'Tools/Artifacts/Workflow/Plans/codex-c020-timed-manager-553f.json'
with p.open('x',encoding='utf-8') as f:json.dump(plan,f,indent=2);f.write('\n')
print(p.relative_to(r))
