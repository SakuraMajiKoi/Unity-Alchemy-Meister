"""539: every decoded frame of the native battle segment of the immutable reference video, at its actual PTS.

Read-only: no audio, no OCR, no interpolation. Each decoded frame (game viewport crop 1536x864 at 0,0, scaled to the logical 1024x576)
gets its source frame index, PTS, SHA-256 of the scaled RGB bytes and its mean absolute RGB difference to the previous decoded frame
(whole viewport and the four analysis bands used by Compare-C3BattlePresentation). Labelled 256x144 contact sheets allow a single
visual inspection of the phase boundaries; full 1024x576 PNGs are written only for the frames listed with --keep.
"""
import argparse, hashlib, json, subprocess
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw

p = argparse.ArgumentParser(); p.add_argument('root', type=Path); p.add_argument('output', type=Path)
p.add_argument('--start', type=float, default=6.5); p.add_argument('--end', type=float, default=13.6)
p.add_argument('--keep', type=int, nargs='*', default=[])
# 544: the animations-off recording (same capture session, 1920x1080) by its pinned identity; its game-viewport crop is verified by Check-C3ReferenceCrop.py first.
p.add_argument('--reference', choices=['on', 'off'], default='on')
a = p.parse_args(); root = a.root.resolve(); out = a.output.resolve()
if not out.is_relative_to(root): raise SystemExit('Output outside workspace')
if out.exists() and any(out.iterdir()): raise SystemExit('Use a fresh output directory')
out.mkdir(parents=True, exist_ok=True)
REFS = {'on': ('Doc/神採りアルケミーマイスター 2026-10-03 15-25-26.mp4', 'EC9DD2416A7E4D076D637EAB0C621260DDEFB8D86720C86CD480F3C427C9781D'),
        'off': ('Doc/神採りアルケミーマイスター 2026-10-03 15-23-54.mp4', '7E9FDB83C00301F18E1A8BADF654078A907686E5F4EB5A4272E70EE12B4FAC6C')}
video = root / REFS[a.reference][0]
def digest(path):
    with path.open('rb') as f: return hashlib.file_digest(f, 'sha256').hexdigest().upper()
identity = digest(video)
if identity != REFS[a.reference][1]: raise SystemExit('Native reference identity changed')
exe = root / 'Tools/Artifacts/CombatC2e/Dependencies/SDK/ffmpeg-n8.1-latest-win64-lgpl-shared-8.1/bin'
meta = json.loads(subprocess.run([str(exe / 'ffprobe.exe'), '-v', 'error', '-select_streams', 'v:0', '-show_frames', '-show_entries',
    'frame=best_effort_timestamp,best_effort_timestamp_time', '-of', 'json', str(video)], capture_output=True, timeout=120, check=True).stdout)
frames = meta['frames']
selected = [n for n, f in enumerate(frames) if a.start <= float(f['best_effort_timestamp_time']) <= a.end]
if not selected or len(selected) > 1000: raise SystemExit('Battle segment frame bound')
first, last = selected[0], selected[-1]
# Decode by frame index (select between first..last), no frame-rate conversion: each output frame is one decoded source frame.
raw = subprocess.run([str(exe / 'ffmpeg.exe'), '-v', 'error', '-nostdin', '-i', str(video), '-an', '-vf',
    f'select=between(n\\,{first}\\,{last}),crop=1536:864:0:0,scale=1024:576', '-fps_mode', 'passthrough', '-pix_fmt', 'rgb24', '-f', 'rawvideo', '-'],
    capture_output=True, timeout=300, check=True).stdout
size = 1024 * 576 * 3
if len(raw) != size * len(selected): raise SystemExit(f'Decoded frame count differs: {len(raw) // size} vs {len(selected)}')
bands = {'whole': (0, 0, 1024, 576), 'enemyHalf': (0, 0, 512, 480), 'playerHalf': (512, 0, 1024, 480), 'status': (0, 443, 1024, 576), 'order': (364, 380, 620, 443), 'enemyHp': (130, 505, 460, 560), 'playerHp': (565, 505, 895, 560), 'enemyCard': (344, 96, 472, 264), 'playerCard': (540, 96, 680, 264)}  # 542: HP panels; 544: compact VS cards (analysis masks only)
records = []; previous = None; thumbs = []
for k, n in enumerate(selected):
    img = np.frombuffer(raw, np.uint8, size, k * size).reshape(576, 1024, 3)
    f = frames[n]; row = {'sourceFrame': n, 'pts': int(f['best_effort_timestamp']), 'seconds': float(f['best_effort_timestamp_time']),
                          'sha256': hashlib.sha256(img.tobytes()).hexdigest().upper()}
    if previous is not None:
        d = np.abs(img.astype(np.int16) - previous.astype(np.int16))
        row['diff'] = {name: round(float(d[y0:y1, x0:x1].mean()), 3) for name, (x0, y0, x1, y1) in bands.items()}
    if n in a.keep:
        name = f'native-dense-{n:05d}.png'; Image.fromarray(img).save(out / name); row['file'] = name; row['fileSha256'] = digest(out / name)
    records.append(row); previous = img; thumbs.append(Image.fromarray(img).resize((256, 144)))
per = 48
for s in range(0, len(thumbs), per):
    chunk = thumbs[s:s + per]; sheet = Image.new('RGB', (256 * 6, 160 * ((len(chunk) + 5) // 6))); draw = ImageDraw.Draw(sheet)
    for i, t in enumerate(chunk):
        x = i % 6 * 256; y = i // 6 * 160; r = records[s + i]; sheet.paste(t, (x, y + 16)); draw.text((x + 2, y + 2), f"f{r['sourceFrame']} {r['seconds']:.4f}s", fill='white')
    sheet.save(out / f'sheet-{s // per:02d}.png')
if digest(video) != identity: raise SystemExit('Reference modified')
(out / 'native-dense.json').write_text(json.dumps({'status': 'EXTRACTED_NOT_PARITY', 'source': video.relative_to(root).as_posix(), 'sha256': identity,
    'crop': [0, 0, 1536, 864], 'logicalSize': [1024, 576], 'interpolatedFrames': False, 'noAudioPlayback': True, 'window': [a.start, a.end], 'reference': a.reference,
    'bands': bands, 'frames': records}, indent=2), encoding='utf-8')
print(f'PASS: {len(records)} decoded frames {records[0]["seconds"]:.4f}..{records[-1]["seconds"]:.4f}s; reference unchanged')
