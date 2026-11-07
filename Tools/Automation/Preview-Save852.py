"""Losslessly encode only completed, hash-identified safe Map/Town game frames."""
from pathlib import Path
import binascii
import hashlib
import json
import struct
import zlib

ROOT = Path(__file__).resolve().parents[2]
RUN = ROOT / 'Tools/Artifacts/Frontend576/CodexLoad852MapPlayerA'
OUT = ROOT / 'Tools/Artifacts/Save852/ViewA'
read = lambda p: json.loads(p.read_text(encoding='utf-8-sig'))
sha = lambda p: hashlib.sha256(p.read_bytes()).hexdigest()
result = read(RUN / 'execution.json')
assert result['status'] == 'PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY'
assert result['ownedProcessRetired'] and not result['changedPins']
assert '--canonical-user-room-presentation700' not in read(RUN / 'intent.json')['command']
OUT.mkdir(exist_ok=False)
frames = []
for source, expected, name in (
    ('restore837-first-map.rgba', result['outcome']['firstMapSha256'], 'first-map'),
    ('restore834.rgba', result['outcome']['sha256'], 'settled-town')):
    path = RUN / 'Reference' / source
    raw = path.read_bytes()
    assert len(raw) == 1024 * 576 * 4 and sha(path) == expected
    def chunk(kind, data):
        return struct.pack('>I', len(data)) + kind + data + struct.pack('>I', binascii.crc32(kind + data) & 0xffffffff)
    scans = b''.join(b'\0' + raw[y * 4096:(y + 1) * 4096] for y in range(576))
    payload = zlib.compress(scans)
    assert zlib.decompress(payload) == scans
    encoded = (b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', struct.pack('>IIBBBBB', 1024, 576, 8, 6, 0, 0, 0))
               + chunk(b'IDAT', payload) + chunk(b'IEND', b''))
    png = OUT / (name + '.png')
    with png.open('xb') as f:
        f.write(encoded)
    frames.append(dict(source=path.relative_to(ROOT).as_posix(), sourceSha256=expected,
                       png=png.relative_to(ROOT).as_posix(), pngSha256=sha(png), width=1024, height=576))
title = RUN / 'Reference/title688.png'
prior = read(ROOT / 'Tools/Artifacts/Save836/title-frame-observation-A.json')['frame']
assert sha(title) == prior['sha256']
with (OUT / 'provenance.json').open('x', encoding='utf-8') as f:
    json.dump(dict(status='COMPLETED_GUARDED_SAFE_FRAMES_HASHED_BEFORE_VIEW', frames=frames,
                   unchangedTitleObservationReused=prior,
                   provenance='Exact game-owned first Map before replacement and settled Town after ordinary input. Guard retained, no protected scene/CG/voice or desktop capture. Unmodified RGBA rows/filter0/lossless PNG, no resize/edit/synthesis. Not a native golden.'), f, indent=2)
print(json.dumps(frames))
