"""Correct821 missing VFS namespace; freeze a fresh build, never use failed-build output."""
from pathlib import Path
import json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save822';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save821.py').read_text().replace('Save821','Save822').replace('BUILT821','BUILT822').replace('frozen821','frozen822')
    with (ROOT/f'Tools/Automation/{name}-Save822.py').open('x',encoding='utf-8') as f:f.write(s)
(OUT/'intent-A.json').write_text(json.dumps(dict(changes='One compiler fix: import existing Kamidori.Vfs namespace for Sys4IndexReader in the820 integration helper',
    retained=['Save820 font-bound failure','Save821 CS0103 missing namespace; complete emitted error blocks retained, no verifier or player executed'],
    acceptance='Exact binary component checks then actual Unity source/text-owner integration; no ordinary frame/adoption/writers'),indent=2)+'\n')
print('Prepared822 namespace correction; fresh build required.')
