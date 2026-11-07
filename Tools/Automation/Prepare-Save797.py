"""Prepare797 observed preloader-guard/retained contexts and exact regressions."""
from pathlib import Path
import uuid
ROOT=Path(__file__).resolve().parents[2];(ROOT/'Tools/Artifacts/Save797').mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save796.py').read_text().replace('Save796/','Save797/').replace('Save796 ','Save797 ').replace('BUILT796','BUILT797').replace('frozen796','frozen797')
    if name=='Verify':s=s.replace("[('calls791',","[('preloads797','--restore-preloads797'),('calls791',")
    with (ROOT/f'Tools/Automation/{name}-Save797.py').open('x') as f:f.write(s)
for p in (ROOT/'Ported Game/Assets/Scripts').glob('*797.cs'):
    meta=p.with_suffix('.cs.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
print('Prepared797 preloader guard/context exact build; default root-only attachment unchanged.')

