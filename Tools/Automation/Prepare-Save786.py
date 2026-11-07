from pathlib import Path
import hashlib
ROOT=Path(__file__).resolve().parents[2]
p=ROOT/'Ported Game/Assets/Scripts/Sys4Vm.NativeRestoreState786.cs'
with p.with_suffix(p.suffix+'.meta').open('x') as f:f.write('fileFormatVersion: 2\nguid: '+hashlib.sha256(p.name.encode()).hexdigest()[:32]+'\n')
(ROOT/'Tools/Artifacts/Save786').mkdir(exist_ok=False)
for source,dest in [('Build-Save785.py','Build-Save786.py'),('Verify-Save785.py','Verify-Save786.py')]:
    s=(ROOT/'Tools/Automation'/source).read_text().replace('Save785','Save786').replace('frozen785','frozen786').replace('BUILT785','BUILT786')
    s=s.replace("[('control785','--restore-control785'),('boundary737','--native-boundary737'),('guard','--canonical-guard567')]","[('state786','--restore-state786'),('observed750','--native-observed-audio750'),('guard','--canonical-guard567')]")
    s=s.replace('scoped restore A0/8C/1CF/observed-inactive1BC/B6 via canonical handlers','scoped restore A0/8C/1CF/1BC/B6/1BB/80 via canonical handlers; typed exact private Sound voice receiver (not inactive voice inference)')
    with (ROOT/'Tools/Automation'/dest).open('x',encoding='utf-8') as f:f.write(s)
print('Prepared786 typed private voice receiver/state batch; no default shipping activation.')
