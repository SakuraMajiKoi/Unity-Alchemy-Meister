from pathlib import Path
import hashlib
ROOT=Path(__file__).resolve().parents[2]
p=ROOT/'Ported Game/Assets/Scripts/Sys4Vm.NativeRestoreMusic784.cs'
with p.with_suffix(p.suffix+'.meta').open('x') as f:f.write('fileFormatVersion: 2\nguid: '+hashlib.sha256(p.name.encode()).hexdigest()[:32]+'\n')
s=(ROOT/'Tools/Automation/Run-Save783B.py').read_text(encoding='utf-8-sig')
s=s.replace('Save783/HeadlessB','Save784/HeadlessA').replace('frozen783HeadlessB','frozen784HeadlessA')
s=s.replace("[('corpus783','--restore-corpus783'),('view609','--view-checkpoint609'),('guard','--canonical-guard567')]","[('music784','--restore-music784'),('guard','--canonical-guard567')]")
s=s.replace('Canonical restore core reuses actual VM/manager/registry; restores graphics+428/42C/430 saved view, refuses guessed B5D0, normal execution/adoption still blocked. Corpus metadata grouping/automatic ranking/per-case refusal; not complete session or L1/L2.','Explicit development-only B7 restoration capability against authentic metadata-ranked save/private physical Sound and existing canonical music methods. Synthetic nondefault caller snapshot; no actual Title caller/native preservation/L1/L2 claim. Default724 refusal and normal StepFrame/adoption guards remain.')
s=s.replace('PASS_CORE_JOIN_ONLY','PASS_B7_RESTORATION_ONLY').replace('PASS783 frozen','PASS784 frozen').replace('Save783 canonical restoration core','Save784 restoration B7')
(ROOT/'Tools/Artifacts/Save784').mkdir(exist_ok=False)
with (ROOT/'Tools/Automation/Run-Save784.py').open('x',encoding='utf-8') as f:f.write(s)
print('Prepared frozen784 runner, scoped B7 only.')
