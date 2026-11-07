"""Join authored pointers in the already-proved fresh saved-source local bank."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save806.py').read_text().replace('Save806/','Save807/').replace('Save806 ','Save807 ').replace('BUILT806','BUILT807').replace('frozen806','frozen807')
    with (ROOT/f'Tools/Automation/{name}-Save807.py').open('x') as f:f.write(s)
print('Prepared807 source-owned fresh local pointer joins;raw/global pointers remain unknown.')
