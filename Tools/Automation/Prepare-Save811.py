"""Batch fresh string pointers and proved empty-text ADV history clearing."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];(ROOT/'Tools/Artifacts/Save811').mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save810.py').read_text().replace('Save810/','Save811/').replace('Save810 ','Save811 ').replace('BUILT810','BUILT811').replace('frozen810','frozen811')
    if name=='Verify':s=s.replace("('preloads797','--restore-preloads797')","('preloads797','--restore-preloads797'),('town811','--restore-town811')")
    with (ROOT/f'Tools/Automation/{name}-Save811.py').open('x') as f:f.write(s)
print('Prepared811 string-address/history batch plus metadata-pinned actualTown05 input with synthetic caller witness.')
