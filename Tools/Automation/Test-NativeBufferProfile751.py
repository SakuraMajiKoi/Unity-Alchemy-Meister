"""Extend synthetic buffer checking to the pinned Town save's logical-copy size."""
from pathlib import Path
import hashlib,json,runpy,time,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save751/ProfileA';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
checks=cases=0;current=None;began=time.perf_counter()
try:
    intent=read(ROOT/'Tools/Artifacts/Save751/BufferA/intent.json');assert all(sha(ROOT/r['path'])==r['sha256'] for r in intent['sources'])
    p=ROOT/'Tools/Artifacts/Save733/HeadlessB/preparation/load-preparation733.json';profile=read(p)
    row=next(x for x in profile['summary'] if x['fixture'].replace('\\','/')=='Ported Game/Saves/NativeImport710/InputsA/SAVE/SAVE05.DAT')
    fixture=ROOT/row['fixture'];assert sha(fixture)=='55affcea192aeca03e23ad504357c89c39226cbc2192c15d2aaf06c207c97f4e'
    count=0x5718+row['cutoff']*0x414;assert row['cutoff']==1 and count==23340
    inventory=read(ROOT/'Tools/Artifacts/Save747/caller-mode3-inventory-A.json');source=ROOT/inventory['source']['path'];assert sha(source)==inventory['source']['sha256']
    text=source.read_text(encoding='utf-8')
    for snippet in ('004107da  IMUL EDX,EDX,0x414','004107e0  ADD EDX,0x5718','004107e8  LEA EAX,[EBX + 0x8e110]','004107ef  CALL 0x00556ef0'):assert snippet in text
    end=0x8e110+count
    fields={'retainedTrack40C':0xa5038,'control410':0xa503c,'progress418':0xa5044,'step41C':0xa5048,'sourceFactor420':0xa504c,'targetFactor424':0xa5050,'hostFlags':0xa5198}
    assert all(end<=address or address+4<=0x8e110 for address in fields.values());checks+=1
    parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];rows=[];tables={}
    for pin in intent['sources']:
        if pin['path'].endswith('.txt'):rows+=parse((ROOT/pin['path']).read_text(encoding='utf-8'))
    native=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/521352bb937a4c08b12441e42a850d23/result.json'
    for f in read(native)['acceptance']['functions']:
        for x in f['fixed_cases']:tables[int(x['cell'],16)]=int(x['target'],16)
    Machine=runpy.run_path(str(ROOT/'Tools/Automation/NativeBufferMachine751.py'))['Machine']
    pins=intent['sources']+[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (Path(__file__),fixture,ROOT/'Tools/Artifacts/Save733/HeadlessB/preparation/load-preparation733.json',source,native)]
    create('intent.json',dict(sources=pins,reason='Actual pinned logical-copy count23340exceeds first generic suite4097;new targeted cases only,unchanged interpreter/native evidence. Native heap/pointer alias and full preservation not inferred.'))
    initial=bytes((i*37+i//251)&255 for i in range(98304));visited=set()
    def accept(m,expected,dest):
        global cases,checks
        m.run(current['entry']);cases+=1;visited.update(m.visited)
        facts=[m.arena==expected,m.r['EAX']==dest,m.r['ESP']==m.start+4 and all(m.r[k]==v for k,v in m.preserved.items()),not m.df,m.writes==set(range(dest,dest+count))]
        for yes in facts:
            checks+=1
            if not yes:raise AssertionError('Profile byte/ABI/direction/write-footprint mismatch')
    for feature in (0,1):
        for alignment in (0,1,3,15):
            source=Machine.DATA+32768+alignment
            for delta in (0,1,-1,3,-3,31,-31,32768,-32768):
                dest=source+delta;expected=bytearray(initial);expected[dest-Machine.DATA:dest-Machine.DATA+count]=initial[source-Machine.DATA:source-Machine.DATA+count]
                for entry in (0x556ef0,0x557260):
                    current=dict(kind='copy',entry=entry,feature=feature,alignment=alignment,delta=delta,count=count)
                    m=Machine(rows,tables,initial,dest,source,count,feature);accept(m,expected,dest)
                    if m.readOutsideSource:raise AssertionError('Profile source overread')
        for alignment in range(16):
            for value in (0,1,255):
                dest=Machine.DATA+32768+alignment;expected=bytearray(initial);expected[dest-Machine.DATA:dest-Machine.DATA+count]=bytes([value])*count
                current=dict(kind='fill',entry=0x556a50,feature=feature,alignment=alignment,value=value,count=count)
                accept(Machine(rows,tables,initial,dest,value,count,feature),expected,dest)
    assert all(sha(ROOT/r['path'])==r['sha256'] for r in pins)
    create('result.json',dict(status='PASS_SCOPED',checks=checks,cases=cases,count=count,cutoff=row['cutoff'],inlineLogicalCopy=dict(at='004107ef',start=f'{0x8e110:08x}',endExclusive=f'{end:08x}',disjointKnownFields={k:f'{v:08x}' for k,v in fields.items()}),visitedInstructions=len(visited),seconds=time.perf_counter()-began,scope='Pinned Town cutoff1implies23340byte logical copy;inline range disjoint from six named music fields and hostFlags. Synthetic matching-length copy/fill/ABI checks only;not actual engine heap/pointer aliases,other direct destinations,timer extent,allpossible lengths,x86CPU/error/nativepreservation/B7/adoption proof.'))
    print(json.dumps(dict(status='PASS_SCOPED',checks=checks,cases=cases,count=count,seconds=time.perf_counter()-began)))
except Exception:
    diagnostic=traceback.format_exc()
    with (OUT/'failure.txt').open('x',encoding='utf-8') as f:f.write(diagnostic)
    create('result.json',dict(status='FAIL',checks=checks,cases=cases,current=current,diagnostic=diagnostic));print(diagnostic);raise SystemExit(1)
