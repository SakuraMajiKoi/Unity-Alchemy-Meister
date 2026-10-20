"""Create the separate CanonicalRuntime/Win32Movie657 package (FieldDevelopment only).

Copies the verified657A x86 movie helper plus the unchanged worker489/codec384
and notices from the existing547 package. Every source byte stream is hash
checked before and after; the target directory must not exist. The547 package,
MovieRuntime, shipping build and saves are only read/hashed, never written.
Package identity only; Unity pool/menu/native acceptance is separate.
"""
from pathlib import Path
import hashlib, json, re, sys

r = Path.cwd()
if len(sys.argv) != 2 or not re.fullmatch(r'[A-Za-z0-9_-]+', sys.argv[1]):
    raise ValueError('Fresh simple artifact name required')
a = r / 'Tools/Artifacts/Frontend576' / sys.argv[1]
a.mkdir()
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def save(n, x):
    with (a / n).open('x', encoding='utf-8') as f: json.dump(x, f, indent=2)

old = r / 'Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32'
new = r / 'Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32Movie657'
helper = r / 'Tools/Artifacts/CombatC3Animated/NativeMovieVideo657A/Native/x86/movie_graph_probe.exe'
files = [
    ('movie_graph_probe.exe', helper, '62e40b4682d72bbacdf2c45d09b5cc213592bdf8ba8ce0652123a06c474516dd'),
    ('kamidori_ogg_codec_worker489.exe', old / 'kamidori_ogg_codec_worker489.exe', 'e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b'),
    ('ogg_codec_candidate382.dll', old / 'ogg_codec_candidate382.dll', '665e4826467e0fa9ef06c85325bda2969014aae62d17ad4b6f8900d2aec2cf97'),
    ('Microsoft-LICENSE.txt', old / 'Microsoft-LICENSE.txt', '3645a237b872306e4955bc2ce75783537bd7123bcb57332f8819e4cfbcf50b45'),
    ('Vorbis-COPYING.txt', old / 'Vorbis-COPYING.txt', '85ecc32fd3e0ba175d476a738be0c1806a3f9b46353b2244553f6d3644522633'),
    ('Ogg-COPYING.txt', old / 'Ogg-COPYING.txt', '67f8c51f45535639ff1731cc52db377c2ab2f27f67850e080a40aa111305c93d'),
]
preserved = sorted([p for p in old.iterdir() if p.is_file()]) + [r / x for x in [
    'Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll',
    'Ported Game/Saves/QUICKSAVE.KPS', 'Ported Game/Saves/QUICKSAVE.KPS.bak']]
preserved += sorted(p for p in (r / 'Ported Game/Assets/StreamingAssets/MovieRuntime').rglob('*') if p.is_file())
preserved = [p for p in preserved if p.is_file()]
before = {p.relative_to(r).as_posix(): sha(p) for p in preserved}
save('intent.json', dict(
    scope='Separate FieldDevelopment movie runtime package: verified657A x86 video-only helper plus unchanged worker489/codec384/notices. Package identity only; no Unity, pool, menu, native or user acceptance.',
    target=new.relative_to(r).as_posix(),
    sources=[dict(name=n, source=s.relative_to(r).as_posix(), sha256=h) for n, s, h in files],
    preserved=before))
if new.exists(): raise FileExistsError('Package directory already exists; refusing to overwrite')
for n, s, h in files:
    if sha(s) != h: raise ValueError('Source identity differs: ' + s.as_posix())
new.mkdir()
written = []
for n, s, h in files:
    data = s.read_bytes()
    if hashlib.sha256(data).hexdigest() != h: raise ValueError('Source changed during copy: ' + n)
    with (new / n).open('xb') as f: f.write(data)
    if sha(new / n) != h: raise ValueError('Written identity differs: ' + n)
    written.append(dict(name=n, sha256=h))
manifest = dict(schema=1,
    scope='Separate runtime package of owned movie657A (video-only connected graphs, truthful absent-audio E_NOTIMPL replies, no worker stdout JSON) plus unchanged worker489/public BSD codec384 and notices. Selected only by canonical FieldDevelopment; package547 and default Load unchanged. Package identity only.',
    files=written)
with (new / 'deployment657.json').open('x', encoding='utf-8') as f: json.dump(manifest, f, indent=2)
after = {k: sha(r / k) for k in before}
changed = [k for k in before if after[k] != before[k]]
status = 'PASS' if not changed else 'FAIL_PRESERVED_CHANGED'
save('execution.json', dict(status=status, written=written, manifestSha256=sha(new / 'deployment657.json'), preservedChanged=changed))
print(json.dumps(dict(status=status, artifacts=str(a))))
sys.exit(0 if status == 'PASS' else 1)
