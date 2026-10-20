"""544: native-versus-port timing of the first battle with combat animations off (compact VS cards).

Native: every decoded frame of the animations-off reference at actual PTS (Extract-C3BattleNativeDense.py --reference off). Port: the game-owned
battle capture of the Unity battleoff profile (presentation-timeline.json, one row per presented frame, game clock 'live' in ms).
The same rules locate the same events on both sides (analysis bands only, no pixel threshold claims parity):
  t0       first frame of the battle (native: the cut from the forecast, whole > 20; port: the first frame presented after BTL entry)
  dim      first frame after t0 with whole > 2 (the screen dims)
  cards    first frame after dim with enemyCard > 2 and whole < 2 (the VS cards appear)
  hit1     first frame after the cards' fade with enemyCard > 4 (first strike on the enemy card)
  counter  first frame after hit1 with playerCard > 1 and playerCard > 2 * enemyCard (counter strike on the player card)
  hit2     first frame after counter with enemyCard > 4 (second strike)
  panel    first frame after hit2 with whole > 2 (the result panel)
An event lies between the frame before it and its own frame; a duration between two events is the interval (prevB - atA, atB - prevA). Durations
OVERLAP when the native and port intervals intersect. Damage numbers differ by design (recording RNG/difficulty); only timing is compared.
"""
import argparse, json
from pathlib import Path

p = argparse.ArgumentParser(); p.add_argument('root', type=Path); p.add_argument('--native-dir', required=True); p.add_argument('--port-dir', required=True); p.add_argument('--output', required=True)
a = p.parse_args(); root = a.root.resolve()
out = (root / a.output).resolve()
if not out.is_relative_to(root): raise SystemExit('Output outside workspace')
dense = json.loads((root / a.native_dir / 'native-dense.json').read_text(encoding='utf-8'))
if dense.get('reference') != 'off': raise SystemExit('Native frames are not the animations-off reference')
timeline = json.loads((root / a.port_dir / 'presentation-timeline.json').read_text(encoding='utf-8-sig'))
nat = [(f['seconds'], f.get('diff', {})) for f in dense['frames']]
rows = timeline['rows']
if not rows or 'enemyCard' not in rows[-1]: raise SystemExit('Port capture lacks the compact card bands')
port = [((r['live'] - rows[0]['live']) / 1000.0, {k: r.get(k, 0.0) for k in ('whole', 'enemyCard', 'playerCard')}) for r in rows]

def events(frames, native):
    ev = {}
    i0 = next(i for i, (_, d) in enumerate(frames) if d.get('whole', 0) > 20) if native else 0
    ev['t0'] = i0
    def find(start, pred):
        return next(i for i in range(start + 1, len(frames)) if pred(frames[i][1]))
    ev['dim'] = find(ev['t0'], lambda d: d.get('whole', 0) > 2)
    ev['cards'] = find(ev['dim'], lambda d: d.get('enemyCard', 0) > 2 and d.get('whole', 0) < 2)
    fade_end = next(i for i in range(ev['cards'] + 1, len(frames)) if frames[i][1].get('enemyCard', 0) < 2.5)
    ev['hit1'] = find(fade_end, lambda d: d.get('enemyCard', 0) > 4)
    ev['counter'] = find(ev['hit1'], lambda d: d.get('playerCard', 0) > 1 and d.get('playerCard', 0) > 2 * d.get('enemyCard', 0))
    ev['hit2'] = find(ev['counter'], lambda d: d.get('enemyCard', 0) > 4)
    ev['panel'] = find(ev['hit2'], lambda d: d.get('whole', 0) > 2)
    return ev

def interval(frames, ev, x, y):
    ax, bx = frames[ev[x]][0], frames[ev[y]][0]; ap, bp = frames[max(ev[x] - 1, 0)][0], frames[max(ev[y] - 1, 0)][0]
    return (round(bp - ax, 4), round(bx - ap, 4))

ne, pe = events(nat, True), events(port, False)
pairs = [('dim', 'cards'), ('cards', 'hit1'), ('hit1', 'counter'), ('counter', 'hit2'), ('hit2', 'panel'), ('t0', 'dim')]
durations = []
for x, y in pairs:
    ni, pi = interval(nat, ne, x, y), interval(port, pe, x, y)
    overlap = ni[0] <= pi[1] and pi[0] <= ni[1]
    durations.append({'id': x + '->' + y, 'native': ni, 'port': pi, 'status': 'OVERLAP' if overlap else 'DIFFERENT'})
# t0->dim: the port's t0 is the first presented frame after BTL entry; native's is the cut from the forecast. Reported, not gated.
gated = [d for d in durations if d['id'] != 't0->dim']
status = 'OVERLAP_REVIEW_REQUIRED' if all(d['status'] == 'OVERLAP' for d in gated) else 'DIFFERENT'
out.mkdir(parents=True, exist_ok=True)
result = {'status': status, 'nativeVisualParity': False, 'scope': 'animations-off first battle: compact VS card phases; timing only',
          'nativeEvents': {k: round(nat[i][0], 4) for k, i in ne.items()}, 'portEvents': {k: round(port[i][0], 4) for k, i in pe.items()},
          'durations': durations, 'ungated': ['t0->dim (different t0 definitions)']}
(out / 'battle-off-timeline-comparison.json').write_text(json.dumps(result, indent=2), encoding='utf-8')
print(status + ': ' + '; '.join(f"{d['id']} native {d['native']} port {d['port']} {d['status']}" for d in durations))
