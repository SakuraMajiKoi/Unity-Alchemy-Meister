"""Execute only pinned410B08..410D76 numeric loops with explicit synthetic callees."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save763/LoopB';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/51743a01242f49a98732f8a40be7b996/exports/function-0040faa0.txt'
assert sha(p)=='a2f473b8f15e3b31ef9ce663eb7b7fa7276361bf0403a8e2ff81fb717e056919'
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse']
rows=[r for r in parse(p.read_text()) if '00410b08'<=r[0]<'00410d76']
base=ROOT/'Tools/Automation/NativeStringRecordMachine756.py';source=base.read_text()
assert "'JBE','JGE')" in source and "'JGE':self.sf==self.of}" in source
source=source.replace("'JBE','JGE')","'JBE','JGE','JL')").replace("'JGE':self.sf==self.of}","'JGE':self.sf==self.of,'JL':self.sf!=self.of}")
assert 'range(20000)' in source;source=source.replace('range(20000)','range(100000)') # Host fixture budget, not native constant.
(OUT/'restricted-machine-A.py').write_text(source,encoding='utf-8');ns={};exec(compile(source,'resource-loop763','exec'),ns);Machine=ns['Machine'];Boundary=ns['Boundary']
corpus=ROOT/'Tools/Artifacts/Save763/MetadataA/Corpus';metadata=json.loads((corpus/'result.json').read_text());assert metadata['status']=='PASS_SCOPED_METADATA_ONLY'
checks=cases=0;visited=set();reports=[];seen={}
def check(ok,why):
    global checks
    checks+=1
    if not ok:raise AssertionError(why)
def evaluate(raw,expectedA,expectedB,name,fail=None):
    global cases
    owner=0x100000;selector=0x12345678;m=Machine(rows);m.r['EBX']=owner;m.r['EBP']=m.STACK+0x9000
    m.map(owner+0x8e110,len(raw));
    for i,b in enumerate(raw):m.write(owner+0x8e110+i,1,b)
    m.map(owner+0x59274,4);m.write(owner+0x59274,4,selector)
    events=[];loaded=[];owned=set();serial=0;length=0
    arg=lambda mm,n:mm.read(mm.r['ESP']+4+4*n,4)
    def open_(mm):
        nonlocal serial,length
        serial+=1;length=64+serial # Synthetic callee-produced length, not recovered file size.
        check(mm.r['ECX']==owner+0xa0700 and arg(mm,0)==selector,'source-open receiver/selector')
        check(arg(mm,2)==m.r['EBP']-0x434,'caller length output address')
        mm.write(arg(mm,2),4,length);owned.add(serial);events.append(('open',arg(mm,1),serial));return 12,serial
    def handle(mm):
        check(mm.r['ECX']==owner+0xa0700 and arg(mm,0) in owned,'handle receiver/owned index')
        events.append(('handle',arg(mm,0)));return 4,0x700000+arg(mm,0)
    def loadA(mm):
        row=(arg(mm,0),arg(mm,1));check(mm.r['ECX']==owner+0x1c38,'primary receiver')
        check(arg(mm,2)==0x700000+serial and arg(mm,3)==length,'primary filehandle/length ordering')
        loaded.append(('A',row));events.append(('loadA',*row));return 16,0 if fail=='A' else 1
    def loadB(mm):
        row=(arg(mm,2),arg(mm,0),arg(mm,3));check(mm.r['ECX']==owner+0x4a884,'secondary receiver')
        check(arg(mm,1)==0x700000+serial and arg(mm,4)==0,'secondary filehandle/final zero ordering')
        loaded.append(('B',row));events.append(('loadB',*row));return 20,0 if fail=='B' else 1
    def release(mm):
        index=arg(mm,0);check(mm.r['ECX']==owner+0xa0700 and index in owned,'release receiver/once-only stream ownership')
        owned.remove(index);events.append(('release',index));return 4,0
    m.hooks={0x44eab0:open_,0x44e650:handle,0x40a790:loadA,0x47e4f0:loadB,0x44ed50:release}
    sp=m.r['ESP']
    try:m.run(0x410b08);raise AssertionError('Expected explicit subgraph boundary')
    except Boundary as e:
        check(e.target==(0x44e170 if fail else 0x410d76),'normal boundary or unreviewed error-name callee refuses')
    if fail:
        check(len(loaded)==1 and loaded[0][0]==fail and events[-1][0]=='release' and not owned,'failed receiver releases before error handling boundary')
    else:
        expected=[('A',tuple(v&0xffffffff for v in x)) for x in expectedA]+[('B',tuple(v&0xffffffff for v in x)) for x in expectedB]
        if loaded!=expected:
            create('mismatch.json',dict(name=name,actual=loaded,expected=expected,events=events))
        check(loaded==expected,'full ordered selected receiver arguments:'+name)
        check(len(events)==4*len(loaded) and not owned,'every successful open/handle/load/release balanced')
        check(m.r['ESP']==sp,'loop scoped stack balance')
        check(m.read(m.r['EBP']-0x424,4)==1000,'loop termination index')
    check(all(m.STACK<=a<m.STACK+0x10000 for a in m.writes),'loops do not rewrite payload,selector or caller owners')
    check(bytes(m.mem[owner+0x8e110+i] for i in range(len(raw)))==raw,'all prefix bytes retained')
    visited.update(m.visited);cases+=1
    reports.append(dict(name=name,loads=len(loaded),primary=sum(k=='A' for k,_ in loaded),secondary=sum(k=='B' for k,_ in loaded),steps=m.steps,errorBoundary=fail))
for f in metadata['facts']:
    raw=(corpus/f['prefix']).read_bytes();check(hashlib.sha256(raw).hexdigest()==f['prefixSha256'],'pinned original numeric prefix')
    if f['prefixSha256'] in seen:continue
    seen[f['prefixSha256']]=f['path']
    evaluate(raw,[(x['Index'],x['Id']) for x in f['primary']],[(x['Index'],x['Id'],x['Parameter']) for x in f['secondary']],f['prefix'])
for f in metadata['synthetic']:
    raw=(corpus/f['file']).read_bytes();check(hashlib.sha256(raw).hexdigest()==f['sha256'],'pinned synthetic prefix')
    evaluate(raw,[(i,f['id']) for i in range(100)] if f['selected'] else [],[(i,f['id'],-i) for i in range(1000)] if f['selected'] else [],f['file'])
# Each table has an independent failed receiver boundary; no error formatter/callback no-op.
for table in ('A','B'):
    raw=bytearray(0x5304);at=0x34 if table=='A' else 0x4e4;flag=at+4 if table=='A' else at+8
    raw[flag:flag+4]=(1).to_bytes(4,'little');evaluate(bytes(raw),[],[],'failure-'+table,table)
create('result.json',dict(status='PASS_SCOPED_NUMERIC_RESOURCE_LOOPS',checks=checks,cases=cases,corpusSlots=len(metadata['facts']),uniqueCorpusPrefixes=len(seen),synthetic=len(metadata['synthetic']),visitedInstructions=len(visited),
    pins=[dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)) for q in (p,base,Path(__file__),corpus/'result.json')],reports=reports,
    scope='Only410B08..410D76normal resource loops and first error-release paths. Open/handle/load/release are explicit synthetic contracts,not native implementation/OS/renderer. Exact args/order/skip/sign/flags/stack/prefix conservation;all331prefixes pinned,183unique executed. No protected assets resolved or adoption/resource-effect/runtime acceptance. Error processing stops at44E170;unwind/callback branches stay unknown.'))
print(json.dumps(dict(status='PASS_SCOPED_NUMERIC_RESOURCE_LOOPS',checks=checks,cases=cases,visitedInstructions=len(visited))))
