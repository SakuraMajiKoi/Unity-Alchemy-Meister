"""Exercise listing-tail guard and retain the actual legacy callback counterexample."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save749/CoverageA';OUT.mkdir(exist_ok=False)
tool=ROOT/'Tools/Automation/NativeFunctionCoverage749.py';m=runpy.run_path(str(tool));f=m['coverage'];checks=0
def check(ok):
    global checks
    checks+=1
    if not ok:raise AssertionError('coverage749check'+str(checks))
r=f('00400000  CMP EAX,0x0\n00400003  JZ 0x00400009\n00400005  RET\n00400009  MOV ECX,EAX')
check(r['fallOff']==['00400009']);check(r['returns']==['00400005'])
r=f('00400000  CMP EAX,0x0\n00400003  JZ 0x00400009\n00400005  RET\n00400009  RET')
check(not r['fallOff']);check(len(r['returns'])==2)
for terminator in ('INT3','UD2','RET 0x8','IRETD'):
    r=f('00400000  '+terminator);check(not r['fallOff'])
r=f('00400000  JMP 0x00400200');check(r['externalTailJumps']==[dict(at='00400000',target='00400200')]);check(not r['fallOff'])
r=f('00400000  JZ 0x00400200');check(r['outsideConditionalBranches']==['00400200']);check(r['fallOff']==['00400000'])
r=f('00400000  JMP EAX');check(len(r['indirectBranches'])==1);check(not r['fallOff'])
r=f('00400000  CALL EAX');check(r['fallOff']==['00400000'])
r=f('00400000  JMP 0x00400000');check(r['reachable']==1 and not r['fallOff'])
r=f('00400000  RET\n00400001  MOV ECX,EAX');check(not r['fallOff'] and r['reachable']==1)
p=ROOT/'Tools/Artifacts/OpcodeBatch/native-call-script/helper-0040e6b0.txt';legacy=f(p.read_text(encoding='utf-8'))
check(legacy['listed']==500);check(legacy['lastListed']=='0040ede6');check(legacy['fallOff']==['0040ede6']);check(not legacy['outsideConditionalBranches'])
with (OUT/'result.json').open('x',encoding='utf-8') as o:json.dump(dict(status='PASS_SCOPED',checks=checks,legacySource=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest()),legacy=legacy,toolSha256=hashlib.sha256(tool.read_bytes()).hexdigest(),scope='Syntheticdirect-CFGtail/refusal cases and retainedlegacy500-row counterexample;not full native function/effects completeness.'),o,indent=2);o.write('\n')
print('PASS coverage749:'+str(checks)+'checks;legacycallbackfalloff40EDE6retained')
