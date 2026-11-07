"""Pinned numeric buffer operations on isolated synthetic bytes; no native process."""
from pathlib import Path
import hashlib,json,runpy,sys,time,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save751'/('BufferA' if len(sys.argv)==1 else sys.argv[1])
assert OUT.name in ('BufferA','BufferB');OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
began=time.perf_counter();current=None;checks=cases=0
sources=[];rows=[];tables={};counts={};visited=set();tableReads=set();overreadCases=0;maxOverread=0
try:
    native=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'
    parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse']
    for ident,wanted in [('d9a3f02054554c62b046ea790ea40103',('00556a50',)),('521352bb937a4c08b12441e42a850d23',('00556ef0','00557260','0055cbb8','0055dfc2'))]:
        d=read(native/ident/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0
        for f in d['acceptance']['functions']:
            if f['address'] not in wanted:continue
            p=native/ident/'exports'/('function-'+f['address']+'.txt');assert sha(p)==f['disassembly_sha256']
            packet=parse(p.read_text(encoding='utf-8'));assert len(packet)==f['instructions'];rows+=packet
            sources.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)));counts[f['address']]=len(packet)
            for x in f.get('fixed_cases',[]):
                a,b=int(x['cell'],16),int(x['target'],16);assert a not in tables;tables[a]=b
    assert sum(counts.values())==700 and len(tables)==60 and len({x[0] for x in rows})==len(rows)
    # Structural identity check is independent of byte-result testing. The two
    # recovered routines differ only by370hex at internal code/table addresses.
    a=[x for x in rows if 0x556ef0<=int(x[0],16)<=0x557250];b=[x for x in rows if 0x557260<=int(x[0],16)<=0x5575c0]
    import re
    def normalized(packet,delta):
        def address(match):
            n=int(match[0],16)
            return '0x'+format(n-delta,'x') if 0x556ef0+delta<=n<=0x557250+delta else match[0]
        return [(int(at,16)-delta,op,re.sub(r'0x[0-9a-f]+',address,v)) for at,op,v in packet]
    assert normalized(a,0)==normalized(b,0x370);checks+=1
    scripts=[Path(__file__),ROOT/'Tools/Automation/NativeBufferMachine751.py',ROOT/'Tools/Automation/NativeLoadEffectInventory747.py']
    for p in scripts:
        sources.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
        with (OUT/p.name).open('xb') as f:f.write(p.read_bytes())
    create('intent.json',dict(sources=sources,nativeInstructions=700,codePointers=60,scope='Sequential synthetic byte effects only. No execution of native code, original program, syscall, protectedcontent, clock, audio or save writes. Unknown instruction/call/access refuses. Not completex86/exception/ABI/effect proof.',bounds=dict(maximumInstructionsPerCase=100000,arenaBytes=24576),delegation='Primary;no delegated session.'))
    Machine=runpy.run_path(str(ROOT/'Tools/Automation/NativeBufferMachine751.py'))['Machine']
    def check(yes,why):
        global checks
        checks+=1
        if not yes:raise AssertionError(why)
    # The small interpreter is a verification aid, not an independent x86
    # implementation. Check critical flags/subregister/readonly guards first.
    m=Machine([],{},bytes(64),Machine.DATA,0,4,0);m.put('EAX',0x12345678);m.put('AH',0xab);m.put('AL',0xcd)
    check(m.get('EAX')==0x1234abcd,'subregister preservation')
    m.put('AX',0x55aa);check(m.get('EAX')==0x123455aa,'word register preservation')
    try:m.write(Machine.DATA+4,1,0);raise AssertionError('Unbounded write allowed')
    except ValueError:checks+=1
    try:m.read(0x400000,4);raise AssertionError('Arbitrary read allowed')
    except ValueError:checks+=1
    try:Machine([('00000001','CALL','0x00000002')],{},bytes(64),Machine.DATA,0,0,0).run(1);raise AssertionError('Call allowed')
    except ValueError:checks+=1
    # Pin all supplied native operands, including both CPU-feature branches.
    initial=bytes((i*37+i//251)&255 for i in range(24576))
    lengths=list(range(33))+[35,63,64,65,95,127,128,129,143,144,145,255,256,257,511,512,513,1023,1024,1025,4095,4096,4097]
    def accept(machine,expected,dest,count):
        global cases,overreadCases,maxOverread
        cases+=1;machine.run(current['entry']);visited.update(machine.visited);tableReads.update(machine.tableReads)
        check(machine.arena==expected,'independent bytearray result and every redzone')
        check(machine.r['EAX']==dest,'return destination')
        check(machine.r['ESP']==machine.start+4 and all(machine.r[k]==v for k,v in machine.preserved.items()),'stack and callee-preserved registers')
        check(not machine.df,'direction flag cleared on return')
        check(machine.writes==set(range(dest,dest+count)),'exact destination write footprint')
        if current['kind']=='copy' and machine.readOutsideSource:
            overreadCases+=1;maxOverread=max(maxOverread,len(machine.readOutsideSource))
    for feature in (0,1):
        for count in lengths:
            for alignment in range(16):
                for value in (0,0x80,0xff,0x101):
                    dest=Machine.DATA+8192+alignment;expected=bytearray(initial);expected[dest-Machine.DATA:dest-Machine.DATA+count]=bytes([value&255])*count
                    current=dict(kind='fill',entry=0x556a50,feature=feature,count=count,alignment=alignment,value=value)
                    accept(Machine(rows,tables,initial,dest,value,count,feature),expected,dest,count)
                for delta in (0,1,-1,3,-3,7,-7,15,-15,31,-31,4096,-4096):
                    source=Machine.DATA+8192+alignment;dest=source+delta;expected=bytearray(initial)
                    expected[dest-Machine.DATA:dest-Machine.DATA+count]=initial[source-Machine.DATA:source-Machine.DATA+count]
                    for entry in (0x556ef0,0x557260):
                        current=dict(kind='copy',entry=entry,feature=feature,count=count,alignment=alignment,delta=delta)
                        accept(Machine(rows,tables,initial,dest,source,count,feature),expected,dest,count)
    assert all(sha(ROOT/x['path'])==x['sha256'] for x in sources)
    create('result.json',dict(status='PASS_SCOPED',checks=checks,cases=cases,nativeInstructions=700,visitedInstructions=len(visited),unvisitedInstructions=[a for a,_,_ in rows if int(a,16) not in visited],tableCellsVisited=len(tableReads),tableCellsTotal=len(tables),sourceOverreadCases=overreadCases,maximumSourceOverreadBytes=maxOverread,seconds=time.perf_counter()-began,scope='Pinned numeric operations interpreted on bounded synthetic memory and compared to independent bytearray slices. Source/destinationalign0..15,zero/small/boundary/4097lengths,both feature branches,both copy bodies,overlap directions,return ABI,directionflag,exactwritefootprint. Not execution on a nativeCPU,fullx86/error/allocator/alias/callerpreservation proof or B7/adoption/gameplay acceptance.'))
    print(json.dumps(dict(status='PASS_SCOPED',checks=checks,cases=cases,visited=len(visited),tableCells=len(tableReads),seconds=time.perf_counter()-began)))
except Exception:
    diagnostic=traceback.format_exc()
    with (OUT/'failure.txt').open('x',encoding='utf-8') as f:f.write(diagnostic)
    create('result.json',dict(status='FAIL',checks=checks,cases=cases,current=current,diagnostic=diagnostic,seconds=time.perf_counter()-began))
    print(diagnostic,flush=True);raise SystemExit(1)
