"""Retained numeric shared handlers with synthetic callee contracts, no text output."""
from pathlib import Path
import hashlib,json,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save760';DEST=OUT/'ValidationB';DEST.mkdir(exist_ok=False)
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse']
review=read(OUT/'native-review-A.json');g=read(OUT/'restoration-graph-E.json');checks=0
def check(ok,why):
    global checks
    checks+=1
    if not ok:raise AssertionError(why)
check(sum(f['instructions'] for f in review['functions'])==1202,'actual instruction sum, not narrative1302 typo')
before=ROOT/'Tools/Automation/Review-Save760.py';shutil.copyfile(before,DEST/'Review-Save760.py.before')
s=before.read_text();check('1302instructions' in s,'retain exact mistaken narrative');before.write_text(s.replace('1302instructions','1202instructions'),encoding='utf-8')
g['version']=6;g['scope']=g['scope'].replace('1302instructions','1202instructions')
g['correction']=dict(previous='Tools/Artifacts/Save760/restoration-graph-E.json',sha256=sha(OUT/'restoration-graph-E.json'),scope='Narrative total corrected from1302 toactual1202;numeric per-function counts unchanged;oldE retained.')
create(OUT/'restoration-graph-F.json',g)
create(OUT/'instruction-total-correction.json',g['correction'])
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save760 narrative instruction total',build='760tooling',subsystem='reporting',classification='Arithmetic narrative typo',normalized_signature='15function narrative1302 actual1202',raw_signature='GraphE scope said1302 instructions; actual sum of15 pinned functions and native-review numeric total is1202. GraphF corrects narrative;E retained.',evidence=dict(path='Tools/Artifacts/Save760/instruction-total-correction.json',sha256=sha(OUT/'instruction-total-correction.json'))),registry)
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
old=read(OUT/'restoration-graph-D.json');canon=lambda d:json.dumps(d,sort_keys=True)
check(set(map(canon,old['edges']))<=set(map(canon,g['edges'])),'all domainD edges retained')
nodes={n['address']:n for n in g['nodes']}
for n in g['nodes']:
    check(n['semanticState'] in ('unassessed','requires-contract-review'),'no promotion')
    if 'source' in n:check(sha(ROOT/n['source']['path'])==n['source']['sha256'],'pin')
for e in g['edges']:
    check(e['function'] in nodes,'source known')
    if 'target' in e:check(e['target'] in nodes,'direct frontier retained')
# Add only SHL semantics needed by the four fixed handlers. Unknown operations
# remain fail-closed; all nested operand/map/string/formatter calls are hooks.
source=(ROOT/'Tools/Automation/NativeStringRecordMachine756.py').read_text()
mark="            elif op in ('INC','DEC'):\n";check(mark in source,'explicit interpreter extension point')
source=source.replace(mark,"            elif op=='SHL':\n                x,y=map(self.get,a);assert 0<y<32;self.put(a[0],x<<y);self.cf=bool(x&(1<<(32-y)));self.zf=((x<<y)&0xffffffff)==0\n"+mark)
ns={};exec(compile(source,'shared-handler760-restricted','exec'),ns);Machine=ns['Machine']
rows=[]
for f in review['functions']:
    if f['address'] in ('0042dfe0','00428bd0','0042e060','0042cd60'):rows+=parse((ROOT/f['path']).read_text())
cases=0;visited=set()
for handler in (0x42dfe0,0x428bd0,0x42e060,0x42cd60):
    for index in (0,1,0x7fffffff,0x80000000,0xffffffff):
        for present in (False,True):
            m=Machine(rows);vm=0x100000;context=2;marker=vm+context*120+0x58014
            m.map(vm+0x57fa0,4);m.write(vm+0x57fa0,4,context);m.map(marker,4)
            m.map(0x574320,4);m.write(0x574320,4,0x700000)
            m.map(0x710000,4);m.write(0x710000,4,0x80000001)
            events=[];keys=[];value=0x80000001
            def arg(mm,offset):return mm.read(mm.r['ESP']+offset,4)
            def operand(mm):
                check(mm.r['ECX']==vm and arg(mm,4)==1,'operand owner/number');return 4,index
            def integer_value(mm):
                check(mm.r['ECX']==vm and arg(mm,4)==1,'integer source owner/number');return 4,value
            def fmt(mm):
                dest,fmtid,tag,address=(arg(mm,4+4*i) for i in range(4));check(fmtid==0x576e1c and address==index and tag in (3,5),'native key format args')
                raw=bytes([tag])+format(address,'08x').encode('ascii')+b'\0'
                for i,b in enumerate(raw):mm.write(dest+i,1,b)
                keys.append((dest,raw));return 0,len(raw)-1
            def integer_store(mm):
                check(mm.r['ECX']==vm+0x5190,'integer map owner');check(arg(mm,4)==keys[-1][0] and mm.read(arg(mm,8),4)==value,'integer key/value')
                events.append('integer-store');return 8,0
            def integer_lookup(mm):
                check(mm.r['ECX']==vm+0x5190 and arg(mm,4)==keys[-1][0],'integer lookup owner/key');events.append('integer-lookup');return 4,0x710000 if present else 0
            def integer_write(mm):
                check(mm.r['ECX']==vm and arg(mm,4)==1 and arg(mm,8)==(value if present else 0),'integer missing->0 or retained raw signed bits');events.append('integer-write');return 8,0
            def string_value(mm):
                dest=arg(mm,4);check(mm.r['ECX']==vm and arg(mm,8)==1,'string source owner/argument')
                mm.write(dest+0x10,4,0);mm.write(dest+0x14,4,15);mm.write(dest,1,0);events.append(('string-value',dest));return 8,dest
            def string_store(mm):
                check(mm.r['ECX']==vm+0x51e0 and arg(mm,4)==keys[-1][0] and arg(mm,8)==events[-1][1],'string map owner/key/source');events.append('string-store');return 8,0
            def string_lookup(mm):
                check(mm.r['ECX']==vm+0x4d7c and arg(mm,4)==5 and arg(mm,8)==index,'1AA generic lookup owner/tag/address');events.append('string-lookup');return 8,0x710000
            def string_write(mm):
                check(mm.r['ECX']==vm and arg(mm,4)==1 and arg(mm,8)==0x710000,'1AA passes lookup result to actual destination writer');events.append('string-write');return 8,0
            m.hooks={0x4198d0:integer_value,0x4166b0:operand,0x416760:operand,0x700000:fmt,0x42dd80:integer_store,
                     0x423f30:integer_lookup,0x426750:integer_write,0x425750:string_value,0x42de80:string_store,
                     0x424550:string_lookup,0x42c600:string_write,0x556eae:lambda mm:(0,0)}
            saved=dict(m.r);sp=m.r['ESP'];fs=m.fs;m.run(handler,(),vm)
            check(m.read(marker,4)==3,'progress marker3')
            check(m.r['ESP']==sp+4 and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')) and m.fs==fs,'normal ABI/temporaryFS preserved')
            check(bool(events),'actual fixed handler reached its owner hooks')
            visited.update(m.visited);cases+=1
create(DEST/'result.json',dict(status='PASS_SCOPED_OWNER_HANDLERS',checks=checks,cases=cases,visitedHandlerInstructions=len(visited),
    instructions=1202,graphSha256=sha(OUT/'restoration-graph-F.json'),stats=g['indexStats'],
    scope='Pinned graph conservation/exporthashes and numeric handler call arguments/progress/ABI with synthetic callee contracts. Tests do not execute generic lookup/map/string allocation/actual x86/OS/VM/shared installation;no semantic opcode or requirement closure. Narrative typo corrected with prior evidence retained.'))
print(json.dumps(dict(status='PASS_SCOPED_OWNER_HANDLERS',checks=checks,cases=cases,visitedHandlerInstructions=len(visited))))
