"""Reuse the canonical pure voice activity-gate state operation."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];(ROOT/'Tools/Artifacts/Save809').mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save808.py').read_text().replace('Save808/','Save809/').replace('Save808 ','Save809 ').replace('BUILT808','BUILT809').replace('frozen808','frozen809')
    with (ROOT/f'Tools/Automation/{name}-Save809.py').open('x') as f:f.write(s)
print('Prepared809 activity gate;no voice playback/query or scene presentation added.')
