"""Prepare791 call/local/return owner verification on one frozen binary."""
from pathlib import Path
import uuid
ROOT=Path(__file__).resolve().parents[2]
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save790.py').read_text().replace('Save790/','Save791/').replace('Save790 ','Save791 ').replace('BUILT790','BUILT791').replace('frozen790','frozen791')
    if name=='Verify':
        s=s.replace("[('session788',","[('calls791','--restore-calls791'),('transitions717','--native-transitions717'),('initialization718','--native-initialization718'),('session788',")
    with (ROOT/f'Tools/Automation/{name}-Save791.py').open('x') as f:f.write(s)
for p in (ROOT/'Ported Game/Assets/Scripts').glob('*791.cs'):
    meta=p.with_suffix('.cs.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
print('791 build/verification prepared; temporary calls use native fresh bank extents and canonical parent/return service.')

