"""Check inventory conservation and slot-operation branch ordering; no real file I/O."""
from pathlib import Path
import hashlib,json,runpy,itertools
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save758/ValidationA';OUT.mkdir(exist_ok=False)
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
g=read(ROOT/'Tools/Artifacts/Save758/restoration-graph-C.json');checks=0
def check(ok,why):
    global checks
    checks+=1
    if not ok:raise AssertionError(why)
nodes={n['address']:n for n in g['nodes']};check(len(nodes)==len(g['nodes']),'unique nodes')
for e in g['edges']:
    check(e['function'] in nodes,'edge source exists')
    if e['kind'] in ('direct-call','tail-call'):check(e['target'] in nodes,'direct target inventoried, including missing')
for n in g['nodes']:
    check(n['semanticState'] in ('requires-contract-review','unassessed'),'numeric inventory never promotes semantic acceptance')
    if 'source' in n:check(sha(ROOT/n['source']['path'])==n['source']['sha256'],'selected numeric pin stable')
inventory=read(ROOT/'Tools/Artifacts/Save747/caller-mode3-inventory-A.json')
expected={(x['at'],x['operand']) for x in inventory['allModes']['calls']};parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse']
root=nodes['0040faa0'];actual={(a,v) for a,op,v in parse((ROOT/root['source']['path']).read_text()) if op=='CALL'};check(actual==expected,'independent earlier all-mode root call inventory retained')
check(nodes['0055768d']['state']=='listed-interior-target' and nodes['0055768d']['source']['address']=='00556878','known interior allocation route remains explicit')
# Numeric execution of paired file-operation branch logic. All path/operand/
# formatting/OS calls are explicit synthetic contracts, never native execution.
model=runpy.run_path(str(ROOT/'Tools/Automation/NativeStringRecordMachine756.py'));Base=model['Machine'];rows=[]
for address in ('00428c50','00428d30'):
    p=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/4ef336233f254d8a88a7ff4200eeb948/exports'/('function-'+address+'.txt');rows+=parse(p.read_text())
source=(ROOT/'Tools/Automation/NativeStringRecordMachine756.py').read_text();mark="            elif op in ('INC','DEC'):\n";assert mark in source
source=source.replace(mark,"            elif op=='SHL':\n                x,y=map(self.get,a);assert 0<y<32;self.put(a[0],x<<y);self.cf=bool(x&(1<<(32-y)));self.zf=((x<<y)&0xffffffff)==0\n"+mark)
ns={};exec(compile(source,'synthetic-slot-branches758','exec'),ns);Machine=ns['Machine'];cases=0;visited=set()
for address in (0x428c50,0x428d30):
    for first,second in itertools.product((0,1,2,0xffffffff),repeat=2):
        m=Machine(rows);vm=0x100000;slot=2;marker=vm+slot*120+0x58014
        for a in (vm+0x57fa0,marker,0x5740e4,0x5740e8):m.map(a,4)
        m.write(vm+0x57fa0,4,slot);m.write(0x5740e4,4,0x700000);m.write(0x5740e8,4,0x700100);paths={};events=[];result=[]
        def directory(mm):return 8,0
        def operand(mm):
            arg=mm.read(mm.r['ESP']+4,4);assert arg in (2,3);return 4,11 if arg==2 else 22
        def fmt(mm):
            sp=mm.r['ESP'];dest,maximum,formatid,dirname,number=(mm.read(sp+4+4*i,4) for i in range(5));assert maximum==0x100 and formatid in (0x5770a8,0x5770bc);paths[dest]=(formatid,number);return 0,0
        def mutation(mm):
            sp=mm.r['ESP'];src=mm.read(sp+4,4);event=[paths[src]]
            if address==0x428d30:
                event.append(paths[mm.read(sp+8,4)]);assert mm.read(sp+12,4)==0
            events.append(event);return (12 if address==0x428d30 else 4),(first if len(events)==1 else second)
        def writeResult(mm):
            sp=mm.r['ESP'];assert mm.read(sp+4,4)==1;result.append(mm.read(sp+8,4));return 8,0
        m.hooks={0x40b680:directory,0x4198d0:operand,0x407ab0:fmt,0x700000:mutation,0x700100:mutation,0x426750:writeResult,0x556eae:lambda mm:(0,0)}
        old=dict(m.r);sp=m.r['ESP'];m.run(address,(),vm)
        expected=2 if second==0 else 1 if first==0 else 0
        check(result==[expected] and len(events)==2,'both operations always attempted;STH error wins')
        check(events[0][0]==(0x5770a8,11) and events[1][0]==(0x5770bc,11),'DAT before STH on source slot')
        if address==0x428d30:check(events[0][1]==(0x5770a8,22) and events[1][1]==(0x5770bc,22),'copy destination paired with source')
        check(m.read(marker,4)==(5 if address==0x428c50 else 7),'native marker before helper/API work')
        check(m.r['ESP']==sp+4 and all(m.r[k]==old[k] for k in ('EBX','ESI','EDI','EBP')),'normal handler ABI')
        check(all(m.STACK<=a<m.STACK+0x10000 or marker<=a<marker+4 for a in m.writes),'only admitted marker/stack writes in synthetic model')
        visited.update(m.visited);cases+=1
record=dict(status='PASS_SCOPED_GRAPH_AND_SLOT_BRANCHES',checks=checks,cases=cases,visitedSlotInstructions=len(visited),scope='Graph conservation/pins/earlierrootinventory andnumeric1AB/1ACfailureordering/ABI withsynthetic path/operand/formatter/OS/resultwriter contracts. No actualfiledelete/copy/WinAPI/sharedprofile/writer integration/semanticopcodepromotion. W10unfinished.')
with (OUT/'result.json').open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
print(json.dumps(record))
