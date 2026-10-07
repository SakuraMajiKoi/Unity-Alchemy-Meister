"""Known/synthetic ANSI history metadata; no text/image presentation."""
from pathlib import Path
import json,random,struct,sys
out=Path(sys.argv[1]);out.mkdir(parents=True,exist_ok=True);rng=random.Random(280)
names=[b'FaceA',b'facea',b'@FaceA',b'FontFixtureLongerThanReference','ＭＳ ゴシック'.encode('cp932')]
def padded(face):assert len(face)<=30 and b'\0' not in face;return face+bytes(32-len(face))
cases=[]
for n in range(32):
 initial=names[n%len(names)];queries=[initial,initial,b'FaceA',b'facea',b'@FaceA',b'',b'F'*30,names[(n+1)%len(names)]]
 if n&1:rng.shuffle(queries)
 cases.append(padded(initial)+b''.join(map(padded,queries)))
(out/'input.bin').write_bytes(struct.pack('<I',32)+b''.join(cases))
(out/'metadata.json').write_text(json.dumps(dict(cases=32,snapshots=288,inputBytes=9220,scope='58C10/2C080 resize+push exact primary/rotated history contents and indices; normalized canonical strings, not STL RAM'))+'\n',encoding='utf-8')
print('Prepared32 native history sequences/288 snapshots.')
