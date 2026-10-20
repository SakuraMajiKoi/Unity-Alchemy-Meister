"""One changed-fixture attribution of retained FB018, never a timing replay loop."""
from pathlib import Path
import hashlib,json
r=Path.cwd();base=r/'Tools/Artifacts/Workflow/Plans/codex-bootstrap-564-unity.json'
plan=json.loads(base.read_text(encoding='utf-8'));plan['milestone']='565-first-publication-attribution'
plan['changed']=['View records VM and frame work separately; fixture records capture, upload and native Present time without subtracting any active cost','Shared Sound attach uses actual GameSession input ordinal, independently checked by managed record/replay fixture; LOGO does not reach Sound']
plan['delegation']='Initial564 reviews integrated. Guard follow-up Luna usage-limit failure preserved; primary continues directly, no reroute/retry/model substitution.'
sources=sorted([*(r/'Ported Game/Assets/Scripts').glob('*.cs'),*(r/'Ported Game/Assets/Editor').glob('*.cs'),r/'Tools/Automation/Test-UnityCanonicalBootstrap565.ps1'])
plan['sourcePins']=[dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest()) for p in sources]
plan['stages']=[dict(name='unity-first-publication-phase-attribution',command=['C:/Program Files/PowerShell/7/pwsh.exe','-NoProfile','-NonInteractive','-File','Tools/Automation/Test-UnityCanonicalBootstrap565.ps1','-ArtifactDirectory','Tools/Artifacts/CombatC3Animated/CodexBootstrap565UnityA'],reason='564first complete active Update96.1789ms failed33ms. One changed fixture adds phase attribution to distinguish VM vs native frame/capture/upload; no optimizer tuning, acceptance threshold change or full-route replay. Original failed run immutable.',reaches='Same shared bootstrap LOGO route, actual engine Update, first complete native backbuffer/Unity texture publication, VM/frame/capture/upload/native Present timestamps and retirement. Sound-only input ordinal fix is not reached, so separate focused managed proof remains mandatory.',timeoutSeconds=240)]
out=r/'Tools/Artifacts/Workflow/Plans/codex-bootstrap-565-unity.json'
with out.open('x',encoding='utf-8') as f:json.dump(plan,f,indent=2);f.write('\n')
print(out.relative_to(r))
