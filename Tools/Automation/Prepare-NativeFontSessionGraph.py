"""Known-font numeric callback sequences; no story/text imagery is exposed."""
from pathlib import Path
import struct,subprocess,sys,json
p=Path(sys.argv[1]);subprocess.run([sys.executable,'Tools/Automation/Prepare-NativeFontAspect.py',str(p)],check=True,timeout=60)
rows=[]
for n in range(32):
 rows.extend([(0x75,[15,16,24,25][n%4]),(0x76,0x123456+n),(0x77,0xabcdef-n),(0x78,n%4),(0x2bd,n%2),(0x2db,1),(0x75,[24,25,32,33][n%4]),(0x2db,2),(0x75,[15,16,33,48][n%4]),(0x1a5,1),(0x1a5,1),(0x1a5,0),(0x2bd,0),(0x2db,0),(0x75,24),(0x76,0xffffff)])
(p/'input.bin').write_bytes(struct.pack('<I',32)+b''.join(struct.pack('<ii',*row) for row in rows))
(p/'metadata.json').write_text(json.dumps(dict(sequences=32,operations=512,states=544,inputBytes=4100,outputBytes=193668,scope='Known MS Mincho/MS Gothic with actual native catalog indices/pitch, captured sourceB61C1/scale1/displayAspect0. Native callback raw layout sequence; not startup/text/save/factory acceptance.'))+'\n',encoding='utf-8')
print('Prepared32 native callback sequences/512 operations.')
