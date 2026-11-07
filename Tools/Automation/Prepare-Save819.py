"""Capture observed caller message values before VFS;no first-run substitution for actual caller."""
from pathlib import Path
import uuid
ROOT=Path(__file__).resolve().parents[2];(ROOT/'Tools/Artifacts/Save819').mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save818.py').read_text().replace('Save818/','Save819/').replace('Save818 ','Save819 ').replace('BUILT818','BUILT819').replace('frozen818','frozen819')
    with (ROOT/f'Tools/Automation/{name}-Save819.py').open('x') as f:f.write(s)
with (ROOT/'Ported Game/Assets/Scripts/Sys4NativeMessageConfig.Snapshot819.cs.meta').open('x') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
print('Prepared819 independent observed message configuration packet;ADV/direct text/ordinary frame still pending.')
