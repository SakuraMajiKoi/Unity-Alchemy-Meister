"""Strict synthetic inventory tests plus pinned numeric route checks; no child process."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save747/InventoryA';OUT.mkdir(exist_ok=False)
m=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'));checks=0
def check(ok):
    global checks
    checks+=1
    if not ok:raise AssertionError('inventory747 check'+str(checks))
parse=m['parse'];inv=m['inventory']
rows=parse('00400000  CMP EAX,0x3\n00400003  JNZ 0x00400010\n00400005  CALL 0x00400200\n0040000a  JMP 0x00400015\n00400010  CALL EDX\n00400015  RET ')
for choice,expected in ((None,2),({'00400003':True},1),({'00400003':False},1)):
    r=inv(rows,choice);check(len(r['calls'])==expected);check(not r['outsideBranches']);check(not r['indirectBranches'])
check(inv(rows,{'00400003':True})['calls'][0]['operand']=='EDX')
check(inv(rows,{'00400003':False})['calls'][0]['operand']=='0x00400200')
for bad in ('','00400000  RET\n00400000  RET','00400001  RET\n00400000  RET','00400000  RET\n'+'x'*1048576):
    try:parse(bad)
    except ValueError:check(True)
    else:check(False)
check(len(parse('00400000  RET\nDECOMPILATION\n00400001  CALL EDX'))==1)
check(inv(parse('00400000  JMP EAX'))['indirectBranches']==[dict(at='00400000',operand='EAX')])
check(inv(parse('00400000  JMP 0x00400200'))['outsideBranches']==['00400200'])
try:inv(rows,{'00400100':True})
except ValueError:check(True)
else:check(False)
check(inv(parse('00400000  CALL EAX\n00400002  RET\n00400003  CALL EBX'))['reachableInstructions']==2)
check(inv(parse('00400000  JMP 0x00400000'))['reachableInstructions']==1)
check(len(inv(parse('00400000  MOV dword ptr [ESI + 0x40c],EAX\n00400005  RET'))['stores'])==1)
actual=m['actual'](ROOT);a=actual['allModes'];b=actual['mode3']
check(a['listedInstructions']==1256);check(b['reachableInstructions']<a['reachableInstructions']);check(len(b['calls'])<len(a['calls']))
check(not a['outsideBranches'] and not b['outsideBranches']);check(not a['indirectBranches'] and not b['indirectBranches'])
calls={r['at']:r['operand'] for r in b['calls']}
for at,target in (('0040fc2e','0x004309c0'),('00410d9b','0x0048a200'),('00410da6','0x00403ea0'),('00410db1','0x00403ea0'),('00410dc1','0x0044e1d0'),('00410e03','0x0040e6b0')):check(calls.get(at)==target)
for at in ('004100bd','00410560','00410696'):check(at not in calls)
p=OUT/'result.json'
with p.open('x',encoding='utf-8') as f:json.dump(dict(status='PASS',checks=checks,toolSha256=hashlib.sha256((ROOT/'Tools/Automation/NativeLoadEffectInventory747.py').read_bytes()).hexdigest(),scope='Synthetic parser/direct-CFG behavior and pinned1256instruction mode3 projection only;no full x86/callee/alias/native preservation acceptance.'),f,indent=2);f.write('\n')
print('PASS inventory747:'+str(checks)+'checks')
