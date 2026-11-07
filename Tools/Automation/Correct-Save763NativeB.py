"""Preserve unlaunched B draft; bound630000 fragment to its actual raw section."""
from pathlib import Path
import json,hashlib,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save763';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
dest=OUT/'NativeB-before-window-correction';dest.mkdir()
for name in ('launcher_save763b.py','NativeSave763B.java','test_save763b.py','profile_save763b.json','Save763.md','OperatingMode.md'):shutil.copyfile(HERE/name,dest/name)
shutil.copyfile(OUT/'native-operation-review-B.json',dest/'native-operation-review-B.json')
m=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));data=m['IMAGE'].read_bytes();assert hashlib.sha256(data).hexdigest()==m['PIN'];pe=m['Pe'](data)
section=next((a,n,r) for a,n,r in pe.sections if pe.base+a==0x630000);assert section[1]==768
window=pe.va_bytes(0x630000,768)
p=OUT/'native-fragment-window-correction.json';raw='Read-only PE.va_bytes(0x630000,8192) refused: ValueError: Ambiguous/unmapped PE section. Actual raw section768bytes. No live Boperation launched. PriorB review statement8192windowmapped checked was incorrect;withdrawn by this correction,all prior draft/source retained.'
with p.open('x',encoding='utf-8') as f:json.dump(dict(status='PREFLIGHT_FAIL_CORRECTED_BEFORE_LIVE',raw=raw,address='00630000',sectionRawBytes=768,sectionSha256=hashlib.sha256(window).hexdigest(),source=dest.relative_to(ROOT).as_posix()),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save763 patched-fragment window preflight',build='unlaunched763B',subsystem='native-research',classification='Raw section shorter than general8192window; premature draft provenance assertion',normalized_signature='763 6300008192rawsection refusal',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
p=HERE/'NativeSave763B.java';s=p.read_text();old='Address windowEnd=entry.add(8191);';new='Address windowEnd=target==0x630000L?entry.add(767):entry.add(8191);'
assert old in s;p.write_text(s.replace(old,new),encoding='utf-8')
p=HERE/'test_save763b.py';s=p.read_text();mark='    def test_numeric_script_no_game_or_text_execution_exports(self):';assert mark in s
s=s.replace(mark,"    def test_fixed_patch_fragment_shorter_window(self):\n        text=(HERE / l.SCRIPT).read_text()\n        self.assertIn('target==0x630000L?entry.add(767):entry.add(8191)',text)\n\n"+mark);p.write_text(s,encoding='utf-8')
p=HERE/'profile_save763b.json';d=json.loads(p.read_text());d['source_sha256']={n:sha(HERE/n) for n in ('launcher_save763b.py','owned_job.py','NativeSave763B.java')};p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
for name in ('Save763.md','OperatingMode.md'):
 p=HERE/name;p.write_text(p.read_text()+'\n763Bpreexecutioncorrection:630000rawsectionis768bytes,soonlythatfixedfragmentusesentry+767;othersretain8192window. OriginalBdraft/review retained underTools/Artifacts/Save763/NativeB-before-window-correction. Prior8192mappedstatementwithdrawn.21safetychecksrequiredaftercorrection;allotherbounds/ownership/quarantine unchanged. NoBnativejobpreviouslylaunched.\n',encoding='utf-8')
with (OUT/'native-operation-review-B-corrected.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PRIMARY_FIXED_SHORT_SECTION_DELTA_REVIEWED',correction=dict(path='Tools/Artifacts/Save763/native-fragment-window-correction.json',sha256=sha(OUT/'native-fragment-window-correction.json')),pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save763b.py','NativeSave763B.java','test_save763b.py','profile_save763b.json','owned_job.py')],scope='Exactly630000section768bytewindow,notfunctionentryproof. Other8192/4096/two30sdecompile/resource/ownership/freshproject/alloriginalgates retained.21safetychecks required beforelive.'),f,indent=2)
print('UnlaunchedBdraft retained; fixed768bytefragment window,21safetychecks required.')
