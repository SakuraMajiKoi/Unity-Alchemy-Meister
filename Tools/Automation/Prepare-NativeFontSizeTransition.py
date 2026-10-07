"""Explicit preceding-reference/current geometry distinguishes163D0 from52320."""
from pathlib import Path
import struct,json,subprocess,sys
p=Path(sys.argv[1]);subprocess.run([sys.executable,'Tools/Automation/Prepare-NativeFontCompleteLayout.py',str(p)],check=True,timeout=60)
data=(p/'input.bin').read_bytes();rows=[]
for n in range(128):
 row=bytearray(data[4+n*160:4+(n+1)*160]);struct.pack_into('<i',row,124,0)
 #Distinct inherited rotated widths expose incorrect mode0 reset in nonzero-aspect075.
 struct.pack_into('<i',row,64,-(11+n%13))
 current=struct.pack('<4i2h',11+n%5,13,2,3,17,0);box=[2,6,12,24,32,64,128,256][n%8]
 rows.append(row+current+struct.pack('<I',box))
(p/'input.bin').write_bytes(struct.pack('<I',128)+b''.join(rows))
(p/'metadata.json').write_text(json.dumps(dict(cases=128,inputBytes=23556,outputBytes=63492,scope='Native163D0 prepass records/currentGM plus subsequent52320 layout. Distinct preceding reference bbox and rotated widths; explicit known font/catalog/configuration.'))+'\n',encoding='utf-8')
print('Prepared128 native size transitions.')
