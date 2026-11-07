"""Independent synthetic safety cases plus pinned-byte callback inventory checks."""
from pathlib import Path
import hashlib,json,runpy,struct
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save743'
module=runpy.run_path(str(ROOT/'Tools/Automation/Audit-NumericControl743.py'));audit=module['audit']
checks=0
def check(value,why):
    global checks
    checks+=1
    if not value:raise AssertionError(why)
def arg(value,tag=0):return dict(type=tag,value=value)
def row(at,op,*args):return dict(at=at,op=op,args=list(args))
def word(at):return (at-0x3c)//4
r=audit([row(60,5),row(64,0xb7)],60)
check(r['returns']==[60] and len(r['rows'])==1,'return stops before adjacent helper')
r=audit([row(60,0x8f,arg(word(84))),row(72,5),row(84,0x8f,arg(word(108))),row(96,5),row(108,5)],60)
check(len(r['rows'])==5 and r['returns']==[72] and not r['openEdges'],'nested calls restore each return')
r=audit([row(60,0x8f,arg(word(72))),row(72,5)],60)
check(r['states']==3 and any(e['kind']=='return' for e in r['edges']),'call to following instruction still pushes return')
r=audit([row(60,0x8f,arg(0xffffffff)),row(72,5)],60)
check(r['states']==2 and r['returns']==[72],'minus-one call is no-call')
r=audit([row(60,0x8c,arg(0xffffffff)),row(72,5)],60)
check(r['returns']==[72] and not r['openEdges'],'minus-one jump continues')
r=audit([row(60,0x8c,arg(0))],60)
check(r['states']==1 and not r['returns'] and not r['openEdges'],'literal cycle terminates without inventing exit')
r=audit([row(60,0x8f,arg(0))],60,max_depth=2)
check(r['openEdges']==[dict(at=60,reason='call-depth-limit')],'recursive depth fails open explicitly')
r=audit([row(60,0x55,arg(1,9),arg(0)),row(80,5)],60,max_states=1)
check(r['openEdges']==[dict(at=80,reason='state-limit')],'state budget does not silently truncate')
r=audit([row(60,0xa0,arg(1,9),arg(word(88)),arg(word(92))),row(88,5),row(92,5)],60)
check(r['returns']==[88,92] and not r['openEdges'],'unknown condition retains both paths')
r=audit([row(60,0xa0,arg(1,9),arg(2,9),arg(0xffffffff)),row(88,5)],60)
check(r['returns']==[88] and r['openEdges']==[dict(at=60,reason='computed-control-target')],'computed path stays unknown alongside known path')
r=audit([row(60,0x8c,arg(word(100)))],60)
check(r['openEdges']==[dict(at=100,reason='missing-instruction')],'missing target is explicit')
r=audit([row(60,0xb7),row(64,5)],60)
check(r['openEdges']==[dict(at=60,reason='unmodelled-opcode-B7')] and not r['returns'],'unknown service never silently continues')
r=audit([row(60,0x8f)],60)
check(r['openEdges']==[dict(at=60,reason='control-arity')],'invalid call arity')
r=audit([row(60,0xa0)],60)
check(r['openEdges']==[dict(at=60,reason='conditional-arity')],'invalid conditional arity')
r=audit([row(60,5,arg(0))],60)
check(r['openEdges']==[dict(at=60,reason='return-arity')],'invalid return arity')
try:audit([row(60,5),row(60,5)],60)
except ValueError:check(True,'duplicate boundary refused')
else:check(False,'duplicate boundary accepted')
result=json.loads((OUT/'callback-control-B.json').read_text())
source=ROOT/'Doc/Readable_BIN_Files/ENG_Patched/patch/SAVE.BIN';raw=source.read_bytes()
check(hashlib.sha256(raw).hexdigest()==result['sourceSha256']==module['PIN'],'authored source identity')
inventory=ROOT/'Doc/Game Systems/OpcodeInventory.json'
arities={r['opcode']:r['catalog_arity'] for r in json.loads(inventory.read_text())['rows']}
allrows={r['at']:r for report in result['reports'] for r in report['rows']}
for at,r in allrows.items():
    check(struct.unpack_from('<I',raw,at)[0]==r['op'],'real opcode at '+str(at))
    check(arities[r['op']]==len(r['args']),'catalog arity at '+str(at))
    for n,a in enumerate(r['args']):check(struct.unpack_from('<II',raw,at+4+8*n)==(a['type'],a['value']),'real numeric operand at '+str(at))
on,late=result['reports']
check(len(on['rows'])==43 and on['states']==43 and on['returns']==[0x8170] and not on['openEdges'],'complete bounded on-time inventory')
check(len(late['rows'])==2 and late['states']==2 and late['returns']==[0x8170] and not late['openEdges'],'overdue inventory')
check(set(on['opcodes'])=={5,0x50,0x51,0x52,0x53,0x54,0x55,0x5a,0x5c,0x5e,0x61,0x8c,0x8f,0xa0,0x1f7,0x203,0x20c,0x21d},'exact named effect families')
report=dict(status='PASS_SCOPED',checks=checks,scope='Numeric control inventory and real-byte operand/framing agreement;not native service/error effects or execution verification.',pins=[dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest()) for p in (Path(__file__).resolve(),ROOT/'Tools/Automation/Audit-NumericControl743.py',OUT/'callback-control-B.json',source,inventory)])
with (OUT/'numeric-control-tests-A.json').open('x',encoding='utf-8') as f:json.dump(report,f,indent=2);f.write('\n')
print(json.dumps(dict(status=report['status'],checks=checks)))
