"""670 automatic Debug Map play: one command, no input.

Runs the pinned verified development build hidden on the generated debug map (Tools/Artifacts/DebugField669/gen-D) with
--canonical-field-debug-autoplay 3 all: FIELD's own AI plays the party (category 3, opponent rule rows), the driver deploys party units through
the game's own UI, ends turns, acknowledges messages, for 10 turns. Writes a fresh artifact directory and prints a summary
(outcome, turns, battles, deployments, exceptions, battle frame statistics). Owned process with a timeout; no focus, input or desktop capture.

Usage: python -I -S -B Tools/Automation/Run-DebugAutoPlay670.py [build-name]
"""
from pathlib import Path
import csv, datetime, json, re, subprocess, sys

r = Path.cwd()
build = sys.argv[1] if len(sys.argv) > 1 else 'ClaudeFieldDevelopment670O'
if not re.fullmatch(r'[A-Za-z0-9_-]+', build):
    raise ValueError('build name')
name = 'DebugAutoPlay670-' + datetime.datetime.now().strftime('%Y%m%d-%H%M%S')
runner = r / 'Tools/Automation/Test-CodexPartyActionsPlayer654.py'
done = subprocess.run([sys.executable, '-I', '-S', '-B', str(runner), name, build, 'debugautoplay'], capture_output=True, text=True, timeout=1000)
a = r / 'Tools/Artifacts/Frontend576' / name
log = (a / 'Player.log').read_text(encoding='utf-8', errors='replace') if (a / 'Player.log').exists() else ''
events = [line.split('AUTOPLAY670_EVENT ', 1)[1] for line in log.splitlines() if 'AUTOPLAY670_EVENT ' in line]
outcome = next((line.split('outcome=', 1)[1] for line in log.splitlines() if 'AUTOPLAY670_COMPLETE' in line), None)
exceptions = [line for line in log.splitlines() if 'Exception' in line]
summary = dict(artifact=str(a.relative_to(r)), build=build, runner=(done.stdout.strip().splitlines() or [''])[-1][:200], outcome=outcome,
               turns=sum(e.startswith('turn-') for e in events), battles=sum(e.startswith('battle-') for e in events),
               deployed=sum(e.startswith('deployed ') for e in events), deployRefused=sum(e.startswith('deploy-refused') for e in events),
               messageBoxes=sum(e.startswith('mes-box-') for e in events), exceptions=exceptions[:3])
journal = a / 'frame-journal.tsv'
if journal.exists():
    rows = [x for x in csv.DictReader(journal.open(encoding='utf-8'), delimiter='\t') if x['name'] == 'BTL.BIN']
    if rows:
        iv = sorted(float(x['intervalMs']) for x in rows)
        summary['battleFrames'] = dict(updates=len(rows), intervalP50=iv[len(iv) // 2], intervalP95=iv[95 * len(iv) // 100], intervalMax=iv[-1],
                                       over33=sum(v > 33 for v in iv))
(a / 'autoplay-summary.json').write_text(json.dumps(summary, indent=2), encoding='utf-8') if a.exists() else None
print(json.dumps(summary, indent=2))
sys.exit(0 if outcome and not exceptions else 1)
