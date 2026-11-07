"""Reuse the native save-frame publication and bounded integer fill services."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];(ROOT/'Tools/Artifacts/Save812').mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save811.py').read_text().replace('Save811/','Save812/').replace('Save811 ','Save812 ').replace('BUILT811','BUILT812').replace('frozen811','frozen812')
    with (ROOT/f'Tools/Automation/{name}-Save812.py').open('x') as f:f.write(s)
print('Prepared812 actual save-frame marker and known integer fill;writing/ordinary frames remain blocked.')
