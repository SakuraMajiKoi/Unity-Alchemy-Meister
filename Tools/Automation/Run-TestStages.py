"""Run a risk-based test plan stage by stage and record wall time per stage (user decision 2026-10-15, Doc/DevelopmentTestWorkflow.md section 8).

Plan file (JSON):
  {"milestone": "540", "changed": ["Ported Game/Assets/Scripts/Sys4Vm.cs: ..."],
   "stages": [{"name": "battle528", "command": ["pwsh", "-NoProfile", "-File", "..."],
               "reason": "which changed component/invariant this stage can falsify, and why accepted evidence cannot be reused",
               "reaches": "evidence that the route of this stage executes the changed code (opcode/script/trace reference)"}]}

Every stage must state `reason` and `reaches`; a stage without them is refused before anything runs. Stages run serially (shared GPU/Unity/audio/movie
helper), each with its full stdout/stderr kept in <out>/<name>.log. A failing stage does not stop later independent stages unless "stopOnFailure": true.
One JSON line per stage is appended to Tools/Artifacts/Workflow/test-stages.jsonl (milestone, stage, reason, start, seconds, exit), also when the stage
times out (exit "timeout") or cannot be started. Writes nothing else.

Usage: python Tools/Automation/Run-TestStages.py <plan.json> <fresh output dir>
"""
import json, subprocess, sys, time
from datetime import datetime, timezone
from pathlib import Path

root = Path(__file__).resolve().parents[2]
plan_path, out = Path(sys.argv[1]), Path(sys.argv[2]).resolve()
plan = json.loads(plan_path.read_text(encoding='utf-8-sig'))
if not out.is_relative_to(root): raise SystemExit('Output outside workspace')
if out.exists() and any(out.iterdir()): raise SystemExit('Use a fresh output directory')
missing = [s.get('name', '?') for s in plan['stages'] if not s.get('reason') or not s.get('reaches') or not s.get('command')]
if missing or not plan.get('changed'): raise SystemExit(f'Plan refused: every stage needs command, reason and reaches; plan needs changed ({missing})')
out.mkdir(parents=True, exist_ok=True)
(out / 'plan.json').write_text(json.dumps(plan, indent=2), encoding='utf-8')
ledger = root / 'Tools/Artifacts/Workflow/test-stages.jsonl'; ledger.parent.mkdir(parents=True, exist_ok=True)
results = []
for stage in plan['stages']:
    started = datetime.now(timezone.utc).strftime('%Y-%m-%dT%H:%M:%SZ'); t0 = time.monotonic()
    with (out / f"{stage['name']}.log").open('w', encoding='utf-8') as log:
        try:
            process = subprocess.Popen(stage['command'], cwd=root, stdout=log, stderr=subprocess.STDOUT)
            try: code = process.wait(timeout=stage.get('timeoutSeconds', 3600))
            except subprocess.TimeoutExpired:  # end only this owned tree, and still write the ledger row
                code = 'timeout'
                subprocess.run(['taskkill', '/PID', str(process.pid), '/T', '/F'], stdout=log, stderr=subprocess.STDOUT, timeout=20)
                process.wait(timeout=20)
        except (OSError, subprocess.TimeoutExpired) as error: code = f'{type(error).__name__}: {error}'
    row = {'milestone': plan.get('milestone'), 'stage': stage['name'], 'reason': stage['reason'], 'start': started, 'seconds': round(time.monotonic() - t0, 1), 'exit': code,
           'log': (out / f"{stage['name']}.log").relative_to(root).as_posix()}
    results.append(row)
    with ledger.open('a', encoding='utf-8') as f: f.write(json.dumps(row) + '\n')
    print(f"{stage['name']:24s} exit {code} {row['seconds']:8.1f} s")
    if code != 0 and plan.get('stopOnFailure'): break
(out / 'stages.json').write_text(json.dumps(results, indent=2), encoding='utf-8')
total = sum(r['seconds'] for r in results)
print(f"total {total / 60:.1f} min; failing stages: {[r['stage'] for r in results if r['exit'] != 0] or 'none'}")
sys.exit(1 if any(r['exit'] != 0 for r in results) else 0)
