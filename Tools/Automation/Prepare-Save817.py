"""Attach scoped empty movie-frame owner/live Sound callbacks; root/playback/save guards stay intact."""
from pathlib import Path
import uuid
ROOT=Path(__file__).resolve().parents[2];(ROOT/'Tools/Artifacts/Save817').mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save816.py').read_text().replace('Save816/','Save817/').replace('Save816 ','Save817 ').replace('BUILT816','BUILT817').replace('frozen816','frozen817')
    with (ROOT/f'Tools/Automation/{name}-Save817.py').open('x') as f:f.write(s)
for name in ('Sys4Vm.NativeRestoreMovie817.cs','Sys4CanonicalSession.NativeRestoreMovie817.cs'):
    with (ROOT/'Ported Game/Assets/Scripts'/name).with_suffix('.cs.meta').open('x') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
print('Prepared817 scoped nonmovie frame owner,live Sound callbacks,retirement and pre-write refusal;ordinary StepFrame/adoption remain blocked.')
