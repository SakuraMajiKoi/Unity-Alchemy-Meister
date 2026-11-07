"""Known bounded nonoverlapping key-sort ranges through the canonical handler."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];(ROOT/'Tools/Artifacts/Save808').mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save807.py').read_text().replace('Save807/','Save808/').replace('Save807 ','Save808 ').replace('BUILT807','BUILT808').replace('frozen807','frozen808')
    with (ROOT/f'Tools/Automation/{name}-Save808.py').open('x') as f:f.write(s)
print('Prepared808 bounded actual Map Mode source sort;no raw-pointer admission.')
