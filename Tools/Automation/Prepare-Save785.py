from pathlib import Path
import hashlib
ROOT=Path(__file__).resolve().parents[2]
p=ROOT/'Ported Game/Assets/Scripts/Sys4Vm.NativeRestoreControl785.cs'
with p.with_suffix(p.suffix+'.meta').open('x') as f:f.write('fileFormatVersion: 2\nguid: '+hashlib.sha256(p.name.encode()).hexdigest()[:32]+'\n')
s=(ROOT/'Tools/Automation/Run-Save784.py').read_text()
s=s.replace('Save784/HeadlessA','Save785/HeadlessA').replace('frozen784HeadlessA','frozen785HeadlessA')
s=s.replace("[('music784','--restore-music784'),('guard','--canonical-guard567')]","[]")
s=s.replace('PASS_B7_RESTORATION_ONLY','BUILT_ONLY').replace('PASS784 frozen binary and source pins unchanged.','BUILT785 exact binary; no execution acceptance.').replace('Save784 restoration B7','Save785 restoration controls')
s=s.replace('Explicit development-only B7 restoration capability against authentic metadata-ranked save/private physical Sound and existing canonical music methods. Synthetic nondefault caller snapshot; no actual Title caller/native preservation/L1/L2 claim. Default724 refusal and normal StepFrame/adoption guards remain.','Build only: scoped restore A0/8C/1CF/observed-inactive1BC/B6 via canonical handlers; saved-track immutable admission and actual boundary voice pre-VFS observation. No test/gameplay claim until separate exact-binary verification; sandbox device denial already known, do not repeat it.')
(ROOT/'Tools/Artifacts/Save785').mkdir(exist_ok=False)
with (ROOT/'Tools/Automation/Build-Save785.py').open('x',encoding='utf-8') as f:f.write(s)
s=(ROOT/'Tools/Automation/Verify-Save784.py').read_text().replace('Save784','Save785').replace('Save784','Save785')
s=s.replace("[('music784','--restore-music784'),('guard','--canonical-guard567')]","[('control785','--restore-control785'),('boundary737','--native-boundary737'),('guard','--canonical-guard567')]")
s=s.replace('PASS_SCOPED_RESTORATION_B7','PASS_SCOPED_RESTORATION_CONTROL').replace('One exact-binary retry outside sandbox after stage3 HRESULT8876086A, historical723 identical device-access restriction.','First execution of frozen785 binary outside sandbox because784 established stage3 HRESULT8876086A device-access restriction.').replace('Save785 exact binary device retry','Save785 exact binary restoration controls')
with (ROOT/'Tools/Automation/Verify-Save785.py').open('x',encoding='utf-8') as f:f.write(s)
print('Prepared785 build-only then exact physical verification, no repeated sandbox device failure.')
