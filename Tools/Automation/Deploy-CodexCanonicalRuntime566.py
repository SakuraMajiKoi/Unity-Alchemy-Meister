"""Create a new runtime package from verified owned/public builds; never overwrite shipping helpers."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';out=a/'CodexRuntimeDeployment566';out.mkdir()
target=r/'Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32'
assert not target.exists(),'New package only; preserve any existing runtime owner'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p))
entries=[('NativeMovieTiming547C/Native/x86/movie_graph_probe.exe','movie_graph_probe.exe','1457c48ceac1caa09812a5f9d09c28991ecb4347ac1c8b3da36fed43a4a5c1cb'),
('OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe','kamidori_ogg_codec_worker489.exe','e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b'),
('ManagedOgg384Final/x86/ogg_codec_candidate382.dll','ogg_codec_candidate382.dll','665e4826467e0fa9ef06c85325bda2969014aae62d17ad4b6f8900d2aec2cf97'),
('NativeMovieTiming547C/Native/Microsoft-LICENSE.txt','Microsoft-LICENSE.txt','3645a237b872306e4955bc2ce75783537bd7123bcb57332f8819e4cfbcf50b45'),
('NativeCodec381Sources/vorbis/COPYING','Vorbis-COPYING.txt','85ecc32fd3e0ba175d476a738be0c1806a3f9b46353b2244553f6d3644522633'),
('NativeCodec381Sources/ogg/COPYING','Ogg-COPYING.txt','67f8c51f45535639ff1731cc52db377c2ab2f27f67850e080a40aa111305c93d')]
assert all(sha(a/src)==expected for src,_,expected in entries)
movie=read(a/'NativeMovieTiming547C/Native/source-identity.json')
assert sha(r/'Tools/Native/MovieGraphProbe/movie_graph_probe.cpp')==movie['sourceSha256'].lower()
worker=read(a/'OggCodecWorker489Final/Build/identity.json');assert all(sha(r/x['path'])==x['sha256'].lower() for x in worker['sources'])
codec=read(a/'ManagedOgg384Final/identity.json');assert sha(a/'ManagedOgg384Final/x86/ogg_codec_candidate382.dll')==codec['binary']['sha256'].lower()
protected=[r/'Original Translated Game/age.exe',r/'Ported Game/Saves/QUICKSAVE.KPS',r/'Ported Game/Saves/QUICKSAVE.KPS.bak',r/'Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll',r/'Ported Game/Assets/StreamingAssets/MovieRuntime/movie_graph_probe.exe']
before=[pin(p) for p in protected]
target.mkdir(parents=True)
for src,name,expected in entries:
    with (target/name).open('xb') as f:f.write((a/src).read_bytes())
    assert sha(target/name)==expected
assert all(sha(r/x['path'])==x['sha256'] for x in before)
scope='New separate runtime package of owned movie547/codec worker489/public BSD codec384 plus Microsoft/Vorbis/Ogg notices. Byte-identical verified builds, no original executable fragments or game assets. Shipping179 and existing MovieRuntime unchanged. Package identity only; execution/first-battle/default/native acceptance separate.'
package=dict(schema=1,status='PASS_DEPLOYED_IDENTITIES_ONLY',scope=scope,files=[pin(target/name) for _,name,_ in entries],provenance=[pin(a/'NativeMovieTiming547C/Native/source-identity.json'),pin(a/'OggCodecWorker489Final/Build/identity.json'),pin(a/'ManagedOgg384Final/identity.json')],protected=before)
save(out/'deployment.json',package)
save(target/'deployment566.json',dict(schema=1,scope=scope,files=[dict(name=name,sha256=expected) for _,name,expected in entries]))
print(scope)
