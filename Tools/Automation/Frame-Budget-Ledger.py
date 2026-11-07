"""Frame budget ledger (user decision 2026-10-14): frames must stay below 33 ms; every frame over the 16.67 ms target is ledgered. Every pass over the
target is listed (slowFrames), including passes that present several frames inside them; the hard gate judges their longest displayed frame (538).

  render              write Doc/FrameBudgetLedger.md from Doc/FrameBudgetLedger.json
  record <run dir>... append the ledgered slow frames of runs to their entries, then render
  check <run dir>...  map each slowFrames record of a Unity canonical session report (canonical-session533.json) to a ledger entry;
                      exit 1 when a frame is not below the hard gate or has no matching entry. Read-only."""
from pathlib import Path
import json, sys
r = Path(__file__).resolve().parents[2]
LEDGER = r / 'Doc/FrameBudgetLedger.json'
PHASES = ['opening', 'LOGO modal', 'OP entry', 'OP modal', 'TITLE entry', 'TITLE fade', 'label_44', 'TITLE idle', 'TITLE hover', 'TITLE press', 'TITLE release', 'GAMESTART 0x25 cross-fade', 'GAMESTART idle', 'GAMESTART Start hover', 'GAMESTART Start press', 'GAMESTART Start release', 'GAMESTART 0x24 white fade', 'scenario to FIELD', 'FIELD wait', 'FIELD route to battle and return', 'FIELD wait after battle']

def load(): return json.loads(LEDGER.read_text(encoding='utf-8-sig'))

def matches(entry, frame):
    """Keep loading/active scopes separate; optionally identify a precise stop."""
    m = entry['match']
    if entry['status'] != 'open' or m.get('driver') != 'unity-canonical-session': return False
    if m.get('script', frame['script']) != frame['script']: return False
    if m.get('stopOffset', frame.get('stopOffset')) != frame.get('stopOffset'): return False
    if frame.get('loading'): return m.get('loading') is True
    return m.get('phase') == frame['phase']

def render():
    d = load(); out = ['# Frame budget ledger', '',
        f'Generated from [FrameBudgetLedger.json](FrameBudgetLedger.json) by `Tools/Automation/Frame-Budget-Ledger.py render`; edit the JSON, not this file.', '',
        d['policy'], '', f"Target {d['targetMs']} ms; hard gate below {d['hardGateMs']} ms.", '',
        '| ID | Status | Where | Worst ms | Samples |', '|---|---|---|---|---|']
    for e in d['entries']:
        ms = [o['ms'] for o in e['observations'] if o['ms'] is not None]
        unknown = len(e['observations'])-len(ms)
        count = str(len(ms)) if not unknown else f'{len(ms)} measured; {unknown} unmeasured'
        out.append(f"| {e['id']} | {e['status']} | {e['title']} | {(f'{max(ms):.2f}' if ms else 'unmeasured' if unknown else '-')} | {count} |")
    for e in d['entries']:
        out += ['', f"## {e['id']}: {e['title']} ({e['status']})", '', f"**Where:** {e['where']}", '', f"**Likely cause:** {e['likelyCause']}", '',
                f"**Likely solution:** {e['likelySolution']}", '']
        if e['failureIds']: out += ['Registered failures: ' + ', '.join(f'`{f}`' for f in e['failureIds']), '']
        out += ['| Run | ms | Note |', '|---|---|---|'] + [f"| {o['run']} | {format(o['ms'],'.3f') if o['ms'] is not None else 'unmeasured'} | {o.get('note', '')} |" for o in e['observations']]
    (r / 'Doc/FrameBudgetLedger.md').write_text('\n'.join(out) + '\n', encoding='utf-8'); print('rendered Doc/FrameBudgetLedger.md')

def check(dirs):
    d = load(); bad = 0
    for run in dirs:
        rep = json.loads((Path(run) / 'canonical-session533.json').read_text(encoding='utf-8-sig'))
        for f in rep.get('slowFrames', []):
            where = f"{run}: pass {f['pass']} phase {f['phase']} ({PHASES[f['phase']]}) {f['ms']:.3f} ms (vm {f['vmMs']:.3f}, frame {f['frameMs']:.3f})"
            # 538: the hard gate applies to displayed frames: the longest work between the pass start, each present inside it and its end (maxGapMs); reports
            # before 538 carry no maxGapMs and are judged by the whole pass.
            shown = min(f['ms'], f['maxGapMs']) if f.get('maxGapMs') else f['ms']
            if f.get('maxGapMs'): where += f", longest displayed frame {shown:.3f} ms over {f.get('presents', 0)} present(s)"
            if shown >= d['hardGateMs'] and not f.get('loading'): print('FAIL hard gate', where); bad += 1; continue  # loading boundaries are ledgered, not hard-gated
            hit = [e['id'] for e in sorted(d['entries'], key=lambda e: -len(e['match'])) if matches(e, f)]
            if hit: print('ledgered', hit[0], where)
            else: print('UNLEDGERED', where); bad += 1
    print('FAIL' if bad else 'PASS', bad, 'issue(s)'); return 1 if bad else 0

def record(dirs):
    """Append each ledgered slow frame of the given runs to its entry's observations (idempotent per run/pass), then re-render."""
    d = load(); added = 0
    for run in dirs:
        rel = Path(run).resolve().relative_to(r).as_posix()
        rep = json.loads((Path(run) / 'canonical-session533.json').read_text(encoding='utf-8-sig'))
        for f in rep.get('slowFrames', []):
            for e in sorted(d['entries'], key=lambda e: -len(e['match'])):  # the most specific match first
                if matches(e, f):
                    note = f"pass {f['pass']}, vm {f['vmMs']:.2f} ms, frame {f['frameMs']:.2f} ms, gen0 GCs {f['gc']}"
                    if not any(o['run'] == rel and o.get('note') == note for o in e['observations']):
                        e['observations'].append(dict(run=rel, ms=round(f['ms'], 3), note=note)); added += 1
                    break
    LEDGER.write_text(json.dumps(d, indent=2) + '\n', encoding='utf-8'); print('recorded', added); render()

if __name__ == '__main__':
    if sys.argv[1:2] == ['render']: render()
    elif sys.argv[1:2] == ['check'] and len(sys.argv) > 2: sys.exit(check(sys.argv[2:]))
    elif sys.argv[1:2] == ['record'] and len(sys.argv) > 2: record(sys.argv[2:])
    else: sys.exit(__doc__)
