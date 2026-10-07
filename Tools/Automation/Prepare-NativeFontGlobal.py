"""Reuse known native metadata and proven aspect fixture, then vary global wrapper display gate."""
from pathlib import Path
import json,struct,subprocess,sys
out=Path(sys.argv[1]);subprocess.run([sys.executable,'Tools/Automation/Prepare-NativeFontAspect.py',str(out)],check=True,timeout=60)
raw=bytearray((out/'input.bin').read_bytes())
for n in range(128):
 at=4+n*136;struct.pack_into('<i',raw,at+72,n%2);struct.pack_into('<i',raw,at+92,1)
(out/'input.bin').write_bytes(raw)
(out/'metadata.json').write_text(json.dumps(dict(cases=128,inputBytes=17412,outputBytes=43012,scope='52080 global reference/calibration/record merge with captured catalog flags and display gate; output full raw bytes retained'))+'\n',encoding='utf-8')
print('Prepared128 global font wrapper cases.')
