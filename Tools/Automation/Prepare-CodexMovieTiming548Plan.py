"""Freeze identities/reason/reachability for one new-helper animated integration."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';p=r/'Tools/Artifacts/Workflow/Plans/codex-c020-movie-timing-548c.json'
def pin(x):return dict(path=x.relative_to(r).as_posix(),sha256=hashlib.sha256(x.read_bytes()).hexdigest())
sources=sorted(set([*(r/'Ported Game/Assets/Scripts').glob('*.cs'),*(r/'Ported Game/Assets/Editor').glob('*.cs'),*(r/'Tools/Native/MovieGraphProbe').glob('*.h'),r/'Tools/Automation/Test-UnityCanonicalSession533.ps1',r/'Ported Game/ProjectSettings/ProjectVersion.txt',a/'NativeMovieTiming547C/Native/x86/movie_graph_probe.exe',r/'Ported Game/Original Game/BTL.BIN']))
plan=dict(milestone='548-C020-actual-movie-timing',changed=['547 KMB5 optional measured Run/pre-Run volume/post-query split; native call order unchanged, legacy unknownness retained. Prepared runtime reports submission-to-reply after gain wait, not full lifecycle. Editor selects independently built/tested helper.',
 '548 optional parsed-byte observer on canonical cold script resolver; existing parsed buffer observed once, BTL-only hash in editor fixture. Bounded D3/D4/D5 before-dispatch marks use held local/clock/cursor values; no BeforeInstruction/kernel disable, no extra clock sample or VM tick.',
 'Prior545 capture CNG and546 real60Hz fixture policies unchanged; no phase constant, interval, threshold, wait/VM routing, renderer, RNG or authored input changes.'],
 invariants=['Exact Unity6000.5.8f1 ReleaseCode, source/build/fixture freeze; one owned hidden batchmode editor; no concurrent CPU/GPU/video/build/Ghidra performance load.',
 'Fresh game-owned captures/protected source/save/player pins and33ms active gate; record every over16.67ms frame; loading/diagnostic separate. Native timing comparison may remain DIFFERENT; no acceptance inferred from route pass.'],
 reusableEvidence=['547A183parser checks;547Csource-stable x86/x64 VS18 SDK26100 helper;547Efull runtime compile98warnings0errors;547F39actualordinary muted KMB4/KMB5 transport checks, joined retirement/source/save unchanged. Cannot establish Unity host/battle latency.',
 '548Afull managed compile99warnings0errors;548B49exact-read and normal timed observer checks, source/VM stop/clock/RNG/kernel trace-on/off equality, actual integer kernel available. Does not prove rendering/liveobserver overhead.',
 '545H/546Ccompact event mismatches retained;546Cactual60Hz median16.6666. No unchanged compact replay: this run is animations ON, directly observes missing FB012actualmovie split and generic schedule markers after telemetry/source changes.',
 'Current547G BTLmatchesEnglishreference8687.../3076, not retroactive oldrun identity.548records actual parsedbytes. No opaque protected text/image/audio inspection.'],
 source_pins=[pin(x) for x in sources],
 stages=[dict(name='unity-animated-split-telemetry',command=['C:/Program Files/PowerShell/7/pwsh.exe','-NoProfile','-NonInteractive','-File','Tools/Automation/Test-UnityCanonicalSession533.ps1','-ArtifactDirectory','Tools/Artifacts/CombatC3Animated/CodexBattle548C','-Profile','battle','-ReleaseCode','-BattleCapture'],
 reason='Single actual Unity animated battle integration needed for FB012 because payload/alignment tests and old helper172 reports cannot distinguish COM Run from transport/host acknowledgment. New diagnostics and helper, no unchanged failure replay. One frozen route also validates exact-parsed input observations/normal schedule marks/newUnity source compilation.',
 reaches='Canonical existing TITLE->NewGame->FIELD keyboard approach->BTL animated loads/runs->REWARD->FIELD route. Battle source uses Sys4PreparedBattleMovieRuntime Run command13 with newhelperKMB5, TimingEvidence at StopCapture; optional parsed observer called for closure BTL bytes and ManagedInstruction D3/D4/D5 marks during BTL owned capture.',timeoutSeconds=3100)],stopOnFailure=True)
with p.open('x',encoding='utf-8') as f:json.dump(plan,f,indent=2);f.write('\n')
print(p.relative_to(r))
