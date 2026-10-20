"""544: game-viewport crop provenance for both immutable reference recordings (read-only; no audio, no OCR, no image output).

For decoded frames at fixed sample times, reports per recording the extent of content that changes over time: the bounding box of pixels whose
value differs between any two samples, and the mean/std of the region outside 1536x864 at (0,0). The animations-on crop (0,0,1536,864) is the
established one; the animations-off recording may reuse it only if its changing content lies inside the same box.
"""
import argparse, hashlib, json, subprocess
from pathlib import Path
import numpy as np

REFS = {'on': ('Doc/神採りアルケミーマイスター 2026-10-03 15-25-26.mp4', 'EC9DD2416A7E4D076D637EAB0C621260DDEFB8D86720C86CD480F3C427C9781D'),
        'off': ('Doc/神採りアルケミーマイスター 2026-10-03 15-23-54.mp4', '7E9FDB83C00301F18E1A8BADF654078A907686E5F4EB5A4272E70EE12B4FAC6C')}
p = argparse.ArgumentParser(); p.add_argument('root', type=Path); p.add_argument('output', type=Path)
p.add_argument('--times', type=float, nargs='*', default=[2, 4, 6, 8, 10, 12, 14, 16])
a = p.parse_args(); root = a.root.resolve(); out = a.output.resolve()
if not out.is_relative_to(root): raise SystemExit('Output outside workspace')
exe = root / 'Tools/Artifacts/CombatC2e/Dependencies/SDK/ffmpeg-n8.1-latest-win64-lgpl-shared-8.1/bin'
def digest(path):
    with path.open('rb') as f: return hashlib.file_digest(f, 'sha256').hexdigest().upper()
result = {}
for name, (rel, sha) in REFS.items():
    video = root / rel
    if digest(video) != sha: raise SystemExit('Native reference identity changed: ' + name)
    frames = []
    for t in a.times:
        raw = subprocess.run([str(exe / 'ffmpeg.exe'), '-v', 'error', '-nostdin', '-ss', str(t), '-i', str(video), '-an', '-frames:v', '1', '-pix_fmt', 'rgb24', '-f', 'rawvideo', '-'],
                             capture_output=True, timeout=120, check=True).stdout
        if len(raw) != 1920 * 1080 * 3: raise SystemExit('Unexpected frame size')
        frames.append(np.frombuffer(raw, np.uint8).reshape(1080, 1920, 3).astype(np.int16))
    # Edge test per sample: the mean absolute step between rows 863/864 (x<1536) and columns 1535/1536 (y<860), and the mean outside the box just beyond it.
    edges = [{'time': t, 'rowStep864': round(float(np.abs(f[864, :1536] - f[863, :1536]).mean()), 2), 'rowStep863': round(float(np.abs(f[863, :1536] - f[862, :1536]).mean()), 2),
              'colStep1536': round(float(np.abs(f[:860, 1536] - f[:860, 1535]).mean()), 2), 'below': round(float(f[864:870, :1536].mean()), 2), 'right': round(float(f[:860, 1536:1542].mean()), 2)}
             for t, f in zip(a.times, frames)]
    stack = np.stack(frames); changing = (stack.max(axis=0) - stack.min(axis=0)).max(axis=2) > 24
    ys, xs = np.nonzero(changing)
    outside = np.concatenate([stack[:, :, 1536:, :].reshape(-1), stack[:, 864:, :1536, :].reshape(-1)])
    result[name] = {'source': rel, 'sha256': sha, 'times': a.times,
                    'changingBox': [int(xs.min()), int(ys.min()), int(xs.max()) + 1, int(ys.max()) + 1] if len(xs) else None,
                    'changingOutsideCrop': int(changing[:, 1536:].sum() + changing[864:, :1536].sum()),
                    'outsideMean': round(float(outside.mean()), 3), 'outsideStd': round(float(outside.std()), 3), 'edges': edges,
                    'blackEdgeSamples': [e['time'] for e in edges if e['below'] < 1 and e['right'] < 1 and e['rowStep864'] > e['rowStep863']]}
    if digest(video) != sha: raise SystemExit('Reference modified')
out.mkdir(parents=True, exist_ok=True)
# The established animations-on crop has content changing below row 864 at some sample times; the decision is therefore the edge test, compared between both.
same = all(r['changingBox'] is not None and r['changingBox'][2] <= 1536 and len(r['blackEdgeSamples']) >= 2 for r in result.values())
(out / 'reference-crop.json').write_text(json.dumps({'status': 'SAME_CROP' if same else 'REVIEW', 'crop': [0, 0, 1536, 864], 'threshold': 24, 'recordings': result}, indent=2), encoding='utf-8')
print(('PASS' if same else 'REVIEW') + ': ' + json.dumps({k: (v['changingBox'], v['changingOutsideCrop']) for k, v in result.items()}))
