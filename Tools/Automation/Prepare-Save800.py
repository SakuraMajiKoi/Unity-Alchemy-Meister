"""Prepare800 multidimensional-pointer/copy continuation after retained preloads."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save799.py').read_text().replace('Save799/','Save800/').replace('Save799 ','Save800 ').replace('BUILT799','BUILT800').replace('frozen799','frozen800')
    with (ROOT/f'Tools/Automation/{name}-Save800.py').open('x') as f:f.write(s)
print('Prepared800 typed pointer/copy batch;decoded known cells only,overlap refused.')

