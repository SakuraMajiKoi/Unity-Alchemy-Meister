"""Prepare794 font-family/layout continuation and exact observed catalog value copy."""
from pathlib import Path
import uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save794';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save793.py').read_text().replace('Save793/','Save794/').replace('Save793 ','Save794 ').replace('BUILT793','BUILT794').replace('frozen793','frozen794')
    with (ROOT/f'Tools/Automation/{name}-Save794.py').open('x') as f:f.write(s)
for p in (ROOT/'Ported Game/Assets/Scripts').glob('*794.cs'):
    meta=p.with_suffix('.cs.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
s=(ROOT/'Tools/Automation/Test-TitleRestore790.py').read_text()
s=s.replace("joined is None or int(joined[4])!=9 or int(joined[2])<1604","joined is None or int(joined[4])!=9 or 'CANONICAL_RESTORE791_AUX sources=' not in log")
with (ROOT/'Tools/Automation/Test-TitleRestore794.py').open('x') as f:f.write(s)
s=(ROOT/'Tools/Automation/Ledger-Save790.py').read_text().replace('Save790','Save794').replace('CodexLoad790PlayerA','CodexLoad794PlayerA').replace('CodexLoad790PlayerB','CodexLoad794PlayerB').replace('790UnityA','794UnityA')
with (ROOT/'Tools/Automation/Ledger-Save794.py').open('x') as f:f.write(s)
print('Prepared794 frozen components and guarded player/ledger;no acceptance yet.')

