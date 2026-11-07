"""Pinned numeric string/record helpers versus independent logical invariants."""
from pathlib import Path
import hashlib,json,runpy,itertools,random,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save756/HelpersA';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8'))
def create(n,d):
    with (OUT/n).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
checks=cases=0;current=None
try:
    review=read(ROOT/'Tools/Artifacts/Save756/native-operation-review-A.json');parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];rows=[];pins=list(review['reused'])
    for p in pins:
        path=ROOT/p['path'];assert sha(path)==p['sha256'];rr=parse(path.read_text());assert len(rr)==p['instructions'];rows+=rr
    module=ROOT/'Tools/Automation/NativeStringRecordMachine756.py';types=runpy.run_path(str(module));Machine=types['Machine'];Boundary=types['Boundary']
    for p in (module,Path(__file__),ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'):pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    create('intent.json',dict(pins=pins,scope='Numeric40AA90 cleared-string no-growth/explicit-growth boundary;40AF50+40AC70 node allocation/copy;40AB90+409B40+409120+409180 tree insertion. Allocation/copy/free hooks synthetic, not liveheap/nativeCPU/wholecallerpreservation. Independent sortedkeys/red-black/parent/payload/ABI checks;no actual gamecontent.'))
    visited=set();calls=set();growth=0
    def check(ok,why):
        global checks
        checks+=1
        if not ok:raise AssertionError(why)
    def preserved(m,old,start,cleanup,fs):
        check(all(m.r[k]==old[k] for k in ('EBX','ESI','EDI','EBP')),'nonvolatile ABI')
        check(m.r['ESP']==start+4+cleanup and m.fs==fs,'stack cleanup/FS restoration')
        visited.update(m.visited);calls.update(m.calls)
    # Arbitrary initialized synthetic addresses, capacities and bytes, never runtime defaults.
    for capacity in (15,16,31,64):
        for length in (0,1,14,15,16,17,31,32,64,65):
            for relation in ('null','before','at','insideCapacity','after'):
                current=dict(kind='string',capacity=capacity,length=length,relation=relation);m=Machine(rows);obj=0x100000;heap=0x110000;source=0x120000
                m.map(obj,28);m.map(heap,capacity+1);m.map(source,100);m.write(obj+16,4,0);m.write(obj+20,4,capacity)
                if capacity>=16:m.write(obj,4,heap)
                buffer=heap if capacity>=16 else obj
                src={'null':0,'before':buffer-1,'at':buffer,'insideCapacity':buffer+max(1,capacity//2),'after':source}[relation]
                # Invalid source extents are tested only through the earlier growth frontier.
                if length<=capacity and length and relation!='after':continue
                for i in range(100):m.write(source+i,1,(i*37+19)&255)
                before=dict(m.mem);old=dict(m.r);start=m.r['ESP'];fs=m.fs;copy=[]
                def memmove(mm):
                    sp=mm.r['ESP'];d,s,n=(mm.read(sp+4+4*i,4) for i in range(3));payload=[mm.read(s+i,1) for i in range(n)]
                    for i,b in enumerate(payload):mm.write(d+i,1,b)
                    copy.append((d,s,n));return 0,d
                m.hooks[0x556ef0]=memmove;boundary=None
                try:result=m.run(0x40aa90,(src,length),obj)
                except Boundary as e:boundary=e.target
                if length>capacity:
                    check(boundary==0x409990,'growth frontier, alias branch unreachable after clear');growth+=1
                    sp=m.r['ESP'];check(m.read(sp+4,4)==length and m.read(sp+8,4)==0,'growth receives requested length and cleared old length')
                    check(all(m.mem[a]==v for a,v in before.items() if not m.STACK<=a<m.STACK+0x10000),'growth-frontier no object/source writes')
                else:
                    check(boundary is None and result==obj,'normal assignment returns destination')
                    check(m.read(obj+16,4)==length and m.read(buffer+length,1)==0,'logical length and terminator')
                    check([m.read(buffer+i,1) for i in range(length)]==[before[source+i] for i in range(length)],'independent source bytes')
                    check(copy==([(buffer,source,length)] if length else []),'exact copy contract')
                    allowed=set(range(buffer,buffer+length+1))|set(range(obj+16,obj+20));check(all(a in allowed or m.STACK<=a<m.STACK+0x10000 for a in m.writes),'bounded string writes')
                    preserved(m,old,start,8,fs)
                visited.update(m.visited);calls.update(m.calls);cases+=1
    # All six-key permutations plus signed extremes and deterministic shuffled orders.
    orders=list(itertools.permutations(range(6)));rng=random.Random(756)
    orders += [tuple(range(32)),tuple(reversed(range(32))),(-2147483648,2147483647,-1,0,1,-2)]
    for _ in range(24):
        seq=list(range(-16,16));rng.shuffle(seq);orders.append(tuple(seq))
    for oi,order in enumerate(orders):
        current=dict(kind='tree',order=oi);m=Machine(rows);tree=0x100000;head=0x110000;pair=0x120000;output=0x130000
        for a,n in ((tree,16),(head,0x2f8),(pair,744),(output,8)):m.map(a,n)
        m.write(tree+4,4,head);m.write(tree+8,4,0)
        for off in (0,4,8):m.write(head+off,4,head)
        m.write(head+0x2f4,1,1);m.write(head+0x2f5,1,1);allocated=[];freed=[];expected={}
        def allocate(mm):
            assert mm.read(mm.r['ESP']+4,4)==0x2f8
            a=0x140000+0x400*len(allocated);mm.map(a,0x2f8);allocated.append(a);return 0,a
        def free(mm):freed.append(mm.read(mm.r['ESP']+4,4));return 0,0
        m.hooks={0x55768d:allocate,0x556960:free}
        for index,key in enumerate(tuple(order)+(order[0],order[-1])):
            current.update(index=index,key=key)
            payload=bytes((index*17+i*23)&255 for i in range(740));m.write(pair,4,key)
            for i,b in enumerate(payload):m.write(pair+4+i,1,b)
            old=dict(m.r);start=m.r['ESP'];fs=m.fs;node=m.run(0x40af50,(pair,),tree);preserved(m,old,start,4,fs)
            check(node==allocated[-1] and m.read(node+0xc,4)==(key&0xffffffff),'allocated node/key')
            check(bytes(m.mem[node+16+i] for i in range(740))==payload,'exact185DWORD record payload')
            check(m.read(node+0x2f4,2)==0 and m.read(node+0x2f6,2)==0xa5a5,'node flagword and unwritten tail')
            check(all(m.read(node+off,4)==head for off in (0,4,8)),'initial sentinel links')
            old=dict(m.r);start=m.r['ESP'];fs=m.fs;result=m.run(0x40ab90,(output,node,0),tree);preserved(m,old,start,12,fs)
            duplicate=key in expected;check(result==output and m.read(output+4,1)==int(not duplicate),'insert return/success flag')
            if duplicate:check(freed[-1]==node and m.read(output,4)==expected[key][0],'duplicate free/keep original')
            else:expected[key]=(node,payload)
            root=m.read(head+4,4);seen={};heights=[]
            def walk(a,parent,black):
                if a==head:heights.append(black+1);return []
                check(a not in seen,'tree acyclic');seen[a]=True;check(m.read(a+4,4)==parent and m.read(a+0x2f5,1)==0,'parent/sentinel metadata')
                raw=m.read(a+12,4);k=raw if raw<0x80000000 else raw-0x100000000;color=m.read(a+0x2f4,1);check(color in (0,1),'binary node color')
                left,right=m.read(a,4),m.read(a+8,4)
                if color==0:check(m.read(left+0x2f4,1)==m.read(right+0x2f4,1)==1,'red children black')
                check(k in expected and expected[k][0]==a and bytes(m.mem[a+16+i] for i in range(740))==expected[k][1],'logical record ownership/content')
                return walk(left,a,black+color)+[k]+walk(right,a,black+color)
            keys=walk(root,head,0);check(keys==sorted(expected) and len(set(heights))==1,'independent signed order/equal black height')
            check(m.read(root+0x2f4,1)==1 and m.read(tree+8,4)==len(expected),'black root/count')
            check(m.read(head,4)==expected[min(expected)][0] and m.read(head+8,4)==expected[max(expected)][0],'minimum/maximum header')
            cases+=1
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
    create('result.json',dict(status='PASS_SCOPED_STRING_RECORD',checks=checks,cases=cases,orders=len(orders),growthBoundaries=growth,visitedInstructions=len(visited),visited=[f'{x:08x}' for x in sorted(visited)],calls=[f'{x:08x}' for x in sorted(calls)],scope='Synthetic initialized memory/allocator/copy/free contracts, numeric helper bodies, ABI and independent signed-tree/content invariants. Growth409990explicitfrontier;null allocation/exception/lifetime/actualnativeheap/wholecallerpreservation not verified. No runtime change/native execution/gameplay/adoption permission.'))
    print(json.dumps(dict(status='PASS_SCOPED_STRING_RECORD',checks=checks,cases=cases,orders=len(orders),visitedInstructions=len(visited))))
except Exception:
    diagnostic=traceback.format_exc();create('result.json',dict(status='FAIL',checks=checks,cases=cases,current=current,diagnostic=diagnostic));print(diagnostic);raise SystemExit(1)
