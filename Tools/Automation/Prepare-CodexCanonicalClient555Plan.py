"""Focused actual GameSession canonical client, not a full first-battle replay."""
from pathlib import Path
import json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())
assert read(a/'CodexCanonicalGame555A/execution.json')['status']=='PASS'
assert read(a/'CodexCanonicalGame555A/Result/result.json')['checks']==27
assert read(a/'CodexCanonicalGameCompile555B/identity.json')['status']=='PASS'
for x in read(a/'CodexCanonicalGame555A/intent.json')['sources']:
    if x['path'].startswith('Ported Game/Assets/Scripts/'):
        assert pin(r/x['path'])['sha256']==x['sha256']
sources=[*(r/'Ported Game/Assets/Scripts').glob('*.cs'),*(r/'Ported Game/Assets/Editor').glob('*.cs'),r/'Tools/Automation/Test-UnityCanonicalSession533.ps1',r/'Ported Game/ProjectSettings/ProjectVersion.txt',a/'NativeMovieTiming547C/Native/x86/movie_graph_probe.exe',a/'CodexCanonicalGameCompile555B/identity.json']
plan=dict(milestone='555-functional-GameSession-canonical-client',changed=[
    'GameSession adopts prepared canonical VM/owners by reference, supplies canonical Tick/StepFrame/frame delegate, records input and exposes native input ordinal. Legacy bootstrap/host entries and incomplete canonical saves are rejected; existing legacy branch remains.',
    'Sys4CanonicalGameSessionOwner reuses actual canonical VM/frame/movie owners and explicit bootstrap retirement boundary, no source/global copy or replacement rendering/audio stack.',
    'Sys4CanonicalSession accepts host input ordinal callback; default fixture0unchanged. New focused Editor LOGO client binds actual GameSession ordinal and drives same VM/frame owners, then ends its owned graph through GameSession.',
    'Default frontend/legacy player unchanged. Production live input/bootstrap, audible output and versioned owner persistence remain to be integrated.'],
    invariants=['Exact same VM/VFS/owner identity, no legacy transplant or extra VM pass','No invented clock/RNG/input state; old clock purposes and native timing findings preserved','Real frame ownership and joined retirement, no user focus/global input/desktop capture','Unversioned canonical save rejects before writes; originals/saves/shipping179immutable','33ms and16.67ms ledger policies unchanged; no small timing acceptance promotion'],
    reusableEvidence=['555A27adoption/input history/no-bootstrap/frame delegation/lifetime/budget/VFS/save-guard checks PASS; all runtime sources still match current. Editor client added after that run is not covered by .NET.',
    '555B actualUnity6000.5.8f1releasecompilePASS80.438seconds. ShortLOGO reaches actual canonical GameSession owner without replaying10minute battle. Logo frame checks/helperEOF existing533oracle reused only in its original scope.',
    '553Ffunctional route reachedFIELD/246captures but1.37s gateFAIL retained/FB016.554two bounded profiles no1.37srecurrence; active heartbeat max6.5243ms. This does not resolve cause or native timing.',
    'User2026-10-16prioritizes functional/production integration. Formal exact timing/FB012/performance/manual/C3gates stay open, expensive full routes reserved for meaningful integration/acceptance.'],
    source_pins=[pin(p) for p in sorted(set(sources))],
    stages=[dict(name='unity-GameSession-logo-client',command=['C:/Program Files/PowerShell/7/pwsh.exe','-NoProfile','-NonInteractive','-File','Tools/Automation/Test-UnityCanonicalSession533.ps1','-ArtifactDirectory','Tools/Artifacts/CombatC3Animated/CodexCanonicalGame555C','-Profile','logo','-ReleaseCode','-GameSessionClient'],reason='Short actual Unity proof of GameSession adoption of real canonical VM/frame/movie/retirement owners and input ordinal. Supplied headless owner cannot prove GPU/Mono lifecycle. First battle not replayed for timing; no changing tests/goldens/thresholds.',reaches='LOGO starts canonical VM through GameSession.Tick, renders via PresentCanonicalFrame, checks same VM and no legacy Prologue, records exactly one ordinal per VM pass, and GameSession.EndCanonicalSession retires actual movie/device graph. Retirement writes dedicated status artifact.',timeoutSeconds=400)],stopOnFailure=True)
p=r/'Tools/Artifacts/Workflow/Plans/codex-functional-game-session-555c.json'
with p.open('x',encoding='utf-8') as f:json.dump(plan,f,indent=2);f.write('\n')
print(p.relative_to(r))
