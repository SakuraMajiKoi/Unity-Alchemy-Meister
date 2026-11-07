from pathlib import Path
import hashlib
ROOT=Path(__file__).resolve().parents[2]
p=ROOT/'Ported Game/Assets/Scripts/Sys4Vm.NativeRestoreSource787.cs'
with p.with_suffix(p.suffix+'.meta').open('x') as f:f.write('fileFormatVersion: 2\nguid: '+hashlib.sha256(p.name.encode()).hexdigest()[:32]+'\n')
(ROOT/'Tools/Artifacts/Save787').mkdir(exist_ok=False)
for source,dest in [('Build-Save786.py','Build-Save787.py'),('Verify-Save786.py','Verify-Save787.py')]:
    s=(ROOT/'Tools/Automation'/source).read_text().replace('Save786','Save787').replace('frozen786','frozen787').replace('BUILT786','BUILT787')
    s=s.replace("[('state786','--restore-state786'),('observed750','--native-observed-audio750'),('guard','--canonical-guard567')]","[('source787','--restore-source787'),('preparation733','--native-load-preparation733'),('guard','--canonical-guard567')]")
    s=s.replace('scoped restore A0/8C/1CF/1BC/B6/1BB/80 via canonical handlers; typed exact private Sound voice receiver (not inactive voice inference)','authored callback return only at reached2/empty stack; immutable pinned source closure; saved SYSTEM4 entry and owned raw WinMM Data completion; preparation regressions. No full session/gameplay/adoption grant')
    with (ROOT/'Tools/Automation'/dest).open('x',encoding='utf-8') as f:f.write(s)
print('Prepared787 authored return/source-entry integration batch.')
