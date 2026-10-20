"""539: native versus port battle-intro/exchange timing from actual presented frames. No OCR, audio or desktop capture.

Native: NativeBattleDense539 (every decoded frame of the reference battle at its actual PTS) plus native-phases.json (events labelled by one inspection:
last frame before / first frame showing). A native duration is therefore an interval [min, max] from PTS only.
Port: a Unity battle-profile run with -BattleCapture (presentation-timeline.json: one row per presented frame with its live clock, SHA-256 and the same
band differences; raw RGBA frames every Nth sample). Port events are found by the rules below on the port's own frames; authored BTL marks are reported
beside them as a cross-check, never substituted. A port duration is an interval too (each event lies between the previous present and the first present
showing it). A duration passes when the two intervals overlap: the comparison resolution is the two recordings' own frame intervals, not a chosen threshold.
Visual likeness is not judged here (different battle, RNG, codec); it remains the user's native-versus-port comparison.
"""
import argparse, hashlib, json
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw

def digest(path):
    with path.open('rb') as f: return hashlib.file_digest(f, 'sha256').hexdigest().upper()

p = argparse.ArgumentParser(); p.add_argument('root', type=Path); p.add_argument('port', type=Path); p.add_argument('output', type=Path)
p.add_argument('--native-dir', default='Tools/Artifacts/CombatC3Animated/NativeBattleDense539')
a = p.parse_args(); root = a.root.resolve(); port = a.port.resolve(); out = a.output.resolve()
if not out.is_relative_to(root): raise SystemExit('Output outside workspace')
if out.exists() and any(out.iterdir()): raise SystemExit('Use a fresh output directory')
native_dir = root / a.native_dir
dense = json.loads((native_dir / 'native-dense.json').read_text(encoding='utf-8'))
# Event labels refer to decoded source frame indices of the same reference video (identical decode in every dense extraction).
labels = json.loads((root / 'Tools/Artifacts/CombatC3Animated/NativeBattleDense539/native-phases.json').read_text(encoding='utf-8'))
video = root / dense['source']
if dense['sha256'] != 'EC9DD2416A7E4D076D637EAB0C621260DDEFB8D86720C86CD480F3C427C9781D' or digest(video) != dense['sha256'] or dense['interpolatedFrames']:
    raise SystemExit('Native reference provenance differs')
identity = json.loads((port / 'identity.json').read_text(encoding='utf-8-sig'))
report = json.loads((port / 'canonical-session533.json').read_text(encoding='utf-8-sig'))
if not identity.get('presentationProbe') or identity.get('status') != 'PASS' or report.get('status') != 'PASS' or not report.get('battleCapture'):
    raise SystemExit('Port run must be a completed battle-profile presentation capture')
timeline = json.loads((port / 'presentation-timeline.json').read_text(encoding='utf-8-sig'))
rows = timeline['rows']; marks = timeline['marks']
if not rows or [r['sample'] for r in rows] != list(range(len(rows))): raise SystemExit('Port capture rows incomplete')

# Raw game-owned frames -> PNG (top-down RGBA readback; alpha of the X8 backbuffer is not image content and is dropped).
cap = port / 'capture'
for r in rows:
    if not r['file']: continue
    raw, png = cap / r['file'], cap / r['file'].replace('.rgba', '.png')
    if raw.exists():
        data = raw.read_bytes()
        if len(data) != 1024 * 576 * 4 or hashlib.sha256(data).hexdigest().upper() != r['sha256']: raise SystemExit('Raw frame identity differs ' + r['file'])
        Image.frombytes('RGBA', (1024, 576), data).convert('RGB').save(png); raw.unlink()
    r['png'] = png.name; r['pngSha256'] = digest(png)
out.mkdir(parents=True, exist_ok=True)
kept = [r for r in rows if r.get('png')]
for s in range(0, len(kept), 48):
    chunk = kept[s:s + 48]; sheet = Image.new('RGB', (256 * 6, 160 * ((len(chunk) + 5) // 6))); draw = ImageDraw.Draw(sheet)
    for i, r in enumerate(chunk):
        x = i % 6 * 256; y = i // 6 * 160; sheet.paste(Image.open(cap / r['png']).resize((256, 144)), (x, y + 16))
        draw.text((x + 2, y + 2), f"s{r['sample']} {(r['live'] - rows[0]['live']) / 1000:.3f}s p{r['pass']}", fill='white')
    sheet.save(out / f'port-sheet-{s // 48:02d}.png')

# Native event intervals (seconds of the video).
by_frame = {f['sourceFrame']: f for f in dense['frames']}
native = {e['id']: (by_frame[e['lastBefore']]['seconds'], by_frame[e['firstAt']]['seconds']) for e in labels['events']}

# Port event detection on the port's own presented frames (times in seconds of the live clock). Rules mirror what identifies each native event.
t = [r['live'] / 1000.0 for r in rows]
def band(r, k): return r.get(k, 0.0)
def first(pred, start=1):
    for i in range(max(start, 1), len(rows)):
        if pred(rows[i]): return i
    return None
def uniform(r): return min(band(r, 'enemyHalf'), band(r, 'playerHalf'), band(r, 'status'), band(r, 'order')) > 0.3
port_idx = {'battle-cut': 0}
dim = first(lambda r: uniform(r) and band(r, 'whole') > 0.5, 2)
port_idx['dim-start'] = dim
if dim is not None:
    settled = first(lambda r: not uniform(r), dim + 1); port_idx['dim-settled'] = settled
    sv = first(lambda r: band(r, 'status') > 0.5 and not uniform(r), (settled or dim) + 1); port_idx['status-visible'] = sv
    if sv is not None:
        es = first(lambda r: band(r, 'status') < 0.3, sv + 1); port_idx['entrance-settled'] = es
# Exchanges: each authored exchange starts one group of 0x236 movie Runs sharing one manager start clock (movieTiming start_clock). The port event is the first
# presented frame at or after that clock in which a battler half changes (the attack effect), on the same manager clock as the rows.
groups = sorted({int(m.split('start_clock')[1].split(':')[0]) for m in timeline.get('movieTiming', []) if m.startswith('movie_timing') and ':delay' in m
                 and int(m.split('start_clock')[1].split(':')[0]) > 0})
# The strike is seen on the target's half, as the native labels define it (player strikes: enemy half; the counter: player half); the attacker's wind-up on
# its own half is not the strike (542).
for name, start, target in zip(('first-strike', 'counter-strike', 'second-strike'), groups, ('enemyHalf', 'playerHalf', 'enemyHalf')):
    port_idx[name] = next((i for i in range(1, len(rows)) if rows[i]['manager'] >= start and band(rows[i], target) > 0.5), None)
# Defeat fade: after the second strike, the first run of at least 5 consecutive presented frames in which only the enemy half changes (above 0.5, player half
# below 0.1); native frames 317..325 show the same signature before the Attack Order change.
if port_idx.get('second-strike') is not None:
    fade = lambda r: band(r, 'enemyHalf') > 0.5 and band(r, 'playerHalf') < 0.1
    port_idx['defeat-fade'] = next((i for i in range(port_idx['second-strike'] + 1, len(rows) - 4) if all(fade(rows[i + k]) for k in range(5))), None)
# First strike cross-check: the authored 0x21C@49E8 wait is followed by the first attack; the first present after its completion (the first later BTL mark at a later
# sample) is reported from the marks, and the visual rule takes the first frame after status-visible whose battler halves change while the status band does not.
def mark_samples(prefix): return [int(m.split(':sample')[1].split(':')[0]) for m in marks if m.startswith(prefix)]
wait49 = mark_samples('21C@49E8')
later = [int(m.split(':sample')[1].split(':')[0]) for m in marks if ':sample' in m and not m.startswith('21C@49E8') and wait49 and int(m.split(':sample')[1].split(':')[0]) > wait49[0]]
port_marks = {'wait49E8-entered-sample': wait49[0] if wait49 else None, 'first-mark-after-wait49E8-sample': min(later) if later else None,
              'dim-0x1FF@45A8-sample': (mark_samples('1FF@45A8') or [None])[0], 'swords-wait-0x21C@3F8C-sample': (mark_samples('21C@3F8C') or [None])[0]}
def interval(i):
    if i is None or i >= len(rows): return None
    return (t[i - 1] if i > 0 else t[0], t[i])
port_ev = {k: interval(v) for k, v in port_idx.items()}
results = []
for d in labels['durations']:
    n0, n1 = native.get(d['from']), native.get(d['to']); q0, q1 = port_ev.get(d['from']), port_ev.get(d['to'])
    nat = [round(n1[0] - n0[1], 4), round(n1[1] - n0[0], 4)] if n0 and n1 else None
    prt = [round(q1[0] - q0[1], 4), round(q1[1] - q0[0], 4)] if q0 and q1 else None
    status = 'NOT_DETECTED' if prt is None else ('OVERLAP' if nat and prt[0] <= nat[1] and nat[0] <= prt[1] else 'DIFFERS')
    results.append({**d, 'nativeSeconds': nat, 'portSeconds': prt, 'status': status})
# 542 HP-bar intermediate animation: within each exchange window (its strike to the next strike, or the window end), the frames in which the target's HP
# panel changes (band difference above 0.3). Compared per exchange: step count, delay from the strike to the first step, span from first to last step.
hp = []
if 'enemyHp' in dense['bands'] and rows and 'enemyHp' in rows[1]:
    nf = dense['frames']; ns = [f['seconds'] for f in nf]
    other = {'enemyHp': 'playerHp', 'playerHp': 'enemyHp'}
    # A step: after the strike frame, the target panel changes (above 0.3) and clearly more than the other panel (flashes change both equally).
    def step(d, side): return d.get(side, 0) > 0.3 and d.get(side, 0) > 2 * d.get(other[side], 0)
    def nsteps(t0, t1, side): return [i for i, f in enumerate(nf) if t0 < f['seconds'] < t1 and step(f.get('diff', {}), side)]
    def psteps(i0, i1, side): return [i for i in range(max(i0 + 1, 1), i1) if step(rows[i], side)]
    strikes = ['first-strike', 'counter-strike', 'second-strike']
    for k, (name, side) in enumerate(zip(strikes, ('enemyHp', 'playerHp', 'enemyHp'))):
        if name not in native or port_idx.get(name) is None: continue
        n0 = native[name][1]; n1 = native[strikes[k + 1]][1] if k + 1 < 3 else native['defeat-fade'][1]
        p0 = port_idx[name]; p1 = port_idx.get(strikes[k + 1]) if k + 1 < 3 else len(rows)
        ni, pi = nsteps(n0, n1, side), psteps(p0, p1 or len(rows), side)
        if not ni or not pi: hp.append({'exchange': name, 'side': side, 'native': len(ni), 'port': len(pi), 'status': 'NOT_DETECTED'}); continue
        def nint(i): return (nf[i - 1]['seconds'], nf[i]['seconds'])
        def pint(i): return (t[i - 1], t[i])
        ndelay = [round(nint(ni[0])[0] - native[name][1], 4), round(nint(ni[0])[1] - native[name][0], 4)]
        pdelay = [round(pint(pi[0])[0] - pint(p0)[1], 4), round(pint(pi[0])[1] - pint(p0)[0], 4)]
        nspan = [round(nint(ni[-1])[0] - nint(ni[0])[1], 4), round(nint(ni[-1])[1] - nint(ni[0])[0], 4)]
        pspan = [round(pint(pi[-1])[0] - pint(pi[0])[1], 4), round(pint(pi[-1])[1] - pint(pi[0])[0], 4)]
        ov = lambda x, y: x[0] <= y[1] and y[0] <= x[1]
        hp.append({'exchange': name, 'side': side, 'nativeSteps': len(ni), 'portSteps': len(pi), 'nativeDelay': ndelay, 'portDelay': pdelay, 'nativeSpan': nspan, 'portSpan': pspan,
                   'status': 'OVERLAP' if len(ni) == len(pi) and ov(ndelay, pdelay) and ov(nspan, pspan) else 'DIFFERS'})
for h in hp: print(f"hp {h['exchange']:15s} {h.get('side')} steps {h.get('nativeSteps', h.get('native'))}/{h.get('portSteps', h.get('port'))} delay {h.get('nativeDelay')} / {h.get('portDelay')} span {h.get('nativeSpan')} / {h.get('portSpan')} {h['status']}")
final = 'FAIL' if any(r['status'] == 'DIFFERS' and r['authoredMs'] is not None for r in results) else 'REVIEW_REQUIRED'
(out / 'battle-timeline-comparison.json').write_text(json.dumps({'status': final, 'native': {'source': dense['source'], 'sha256': dense['sha256'], 'events': native},
    'port': {'run': port.relative_to(root).as_posix(), 'samples': len(rows), 'kept': len(kept), 'events': {k: {'sample': port_idx[k], 'interval': port_ev[k]} for k in port_idx},
    'marks': port_marks, 'keptFrames': [{'sample': r['sample'], 'png': r['png'], 'sha256': r['pngSha256']} for r in kept]}, 'durations': results,
    'rule': 'interval overlap at the two recordings own frame resolution; authored-duration rows decide FAIL, exchange rows (participant-dependent movies) are reported for review',
    'hpDrain': hp, 'nativeVisualParity': False}, indent=2), encoding='utf-8')
for r in results: print(f"{r['id']:16s} native {r['nativeSeconds']} port {r['portSeconds']} {r['status']}")
print(final)
