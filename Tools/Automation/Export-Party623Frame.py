"""Lossless format conversion of a completed, verified safe Party framebuffer."""
from pathlib import Path
import hashlib,json,struct,sys,zlib
r=Path.cwd();run=r/'Tools/Artifacts/Frontend576'/sys.argv[1]/'native-party-entry623'
d=json.loads((run/'canonical-frontend576.json').read_text(encoding='utf-8'))
assert d['partyEntryComplete'] and d['nativeFunctional'] and d['nativeRetired'] and d['gpuBytes']==1024*576*4
assert d['status']=='PASS' or d['failure'].startswith('Raw native player Update exceeded unchanged33ms hard gate:') or d['failure'].startswith('System.InvalidOperationException: Frontend576: frozen Party has an enabled fixture renderer and no further VM input/tick')
raw=run/'party-entry623.rgba';data=raw.read_bytes();width,height=1024,576;stride=width*4;assert len(data)==stride*height
# VerifyNativeTexture wrote CPU raster top-down, compared byte-exactly with
# vertically reversed GPU readback. No resize/crop/correction/interpolation.
def chunk(tag,payload):return struct.pack('>I',len(payload))+tag+payload+struct.pack('>I',zlib.crc32(tag+payload)&0xffffffff)
png=b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',width,height,8,6,0,0,0))+chunk(b'IDAT',zlib.compress(b''.join(b'\x00'+data[y*stride:(y+1)*stride] for y in range(height))))+chunk(b'IEND',b'')
out=run/'party-entry623.png'
with out.open('xb') as f:f.write(png)
meta=dict(scope='Lossless RGBA→PNG format conversion only, completed safe Party first input-loop frame. CPU native raster equals full game-owned Unity GPU readback; no native parity/Party completeness/manual acceptance.',width=width,height=height,orientation='top-down, as emitted by VerifyNativeTexture',retainedRunStatus=d['status'],retainedRunFailure=d['failure'],acceptance=False,rawSha256=hashlib.sha256(data).hexdigest(),pngSha256=hashlib.sha256(png).hexdigest())
with (run/'party-entry623-image.json').open('x',encoding='utf-8') as f:json.dump(meta,f,indent=2);f.write('\n')
print(json.dumps(meta))
