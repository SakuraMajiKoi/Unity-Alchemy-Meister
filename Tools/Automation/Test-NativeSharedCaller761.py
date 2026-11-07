"""Native caller branch ordering on a bounded zero-entry catalog profile.

All file/transport/map/catalog/allocator calls are explicit synthetic contracts.
This test never opens a save, calls a WinAPI or mutates an actual candidate.
"""
from pathlib import Path
import hashlib,itertools,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save761/SharedCallerA';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/4a3107e8147c4037b0dcf62f93d0bac2/exports/function-0040cbb0.txt'
d=json.loads((p.parent.parent/'result.json').read_text());fact=next(f for f in d['acceptance']['functions'] if f['address']=='0040cbb0');assert d['status']=='PASS' and sha(p)==fact['disassembly_sha256']
rows=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'](p.read_text())
source=(ROOT/'Tools/Automation/NativeStringRecordMachine756.py').read_text()
assert "'JGE'):" in source and "'JGE':self.sf==self.of}" in source
source=source.replace("'JGE'):","'JGE','JG','JLE','JL'):").replace("'JGE':self.sf==self.of}","'JGE':self.sf==self.of,'JG':not self.zf and self.sf==self.of,'JLE':self.zf or self.sf!=self.of,'JL':self.sf!=self.of}")
ns={};exec(compile(source,'shared-caller761-restricted','exec'),ns);Machine=ns['Machine'];checks=cases=0;visited=set();summaries=[]
def check(ok,why):
    global checks
    checks+=1
    if not ok:raise AssertionError(why)
for current_open,current_decode,backup_open,backup_decode,rt_open,rt_decode,copy_result in itertools.product((False,True),repeat=7):
    m=Machine(rows);vm=0x100000;formats={};opened={};events=[];allocations=set();next_pointer=[0x300000]
    for a,n in ((vm+0xa0b0c,4),(vm+0xa4b78,4),(vm+0x5230,8),(0x710004,4),(0x5740e8,4)):
        m.map(a,n,fill=0)
    m.write(vm+0xa4b78,4,0x710000);m.write(0x710004,4,0x700400);m.write(0x5740e8,4,0x700500)
    m.write(vm+0x5230,4,3);m.write(vm+0x5234,4,20)
    def arg(mm,offset):return mm.read(mm.r['ESP']+offset,4)
    def directory(mm):
        check(mm.r['ECX']==vm and arg(mm,8)==256,'native save directory receiver/bound');events.append('directory');return 8,arg(mm,4)
    def fmt(mm):
        dest,maximum,formatid=(arg(mm,4+4*i) for i in range(3));check(maximum==256 and formatid in (0x575b8c,0x575c3c,0x575c24),'primary/backup/RT-only formats')
        formats[dest]=formatid;return 0,0
    def allocate(mm):
        check(arg(mm,4)==0x400000,'native fixed requested catalog buffer size');ptr=next_pointer[0];next_pointer[0]+=0x100
        # Only the zero-entry test's read footprint is mapped. Requested native
        # allocation size is recorded, never claimed to have been performed.
        mm.map(ptr,32,fill=0);allocations.add(ptr);return 0,ptr
    def free(mm):
        ptr=arg(mm,4);check(ptr in allocations,'free belongs to this synthetic caller');allocations.remove(ptr);return 0,0
    def fill(mm):
        dest,value,count=(arg(mm,4+4*i) for i in range(3));check(value==0 and count==0x400,'native selector zero setup')
        for i in range(count):mm.write(dest+i,1,0)
        return 0,dest
    def open_file(mm):
        formatid=formats[arg(mm,4)];opened[mm.r['ECX']]=formatid;events.append(('open',formatid))
        return 4,int({0x575b8c:current_open,0x575c3c:backup_open,0x575c24:rt_open}[formatid])
    def handle(mm):return 0,{0x575b8c:0x730001,0x575c3c:0x730002,0x575c24:0x730003}[opened[mm.r['ECX']]]
    def settings(mm):
        check(mm.r['ECX']==vm+0xa4b78 and arg(mm,4) in (0x575c48,0x575c5c),'native saved-version settings receiver/key')
        return 4,20 if arg(mm,4)==0x575c48 else 3
    def shared_read(mm):
        handleid=arg(mm,4);check(mm.r['ECX']==vm+0x4d7c and handleid in (0x730001,0x730002),'shared context/selected handle')
        check(arg(mm,8)==vm+0x57e00 and arg(mm,12)==vm+0xa5074 and arg(mm,16)==3 and arg(mm,20)==20,'shared game/header/version arguments')
        events.append(('decode',handleid));success=current_decode if handleid==0x730001 else backup_decode
        if success:
            # Explicit successful reader contract: two framing words and no
            # catalog flag entries in either base or append domain.
            mm.write(arg(mm,28),4,2);mm.write(arg(mm,36),4,2)
        return 40,int(success)
    def copy(mm):
        check(formats[arg(mm,4)]==0x575b8c and formats[arg(mm,8)]==0x575c3c and arg(mm,12)==0,'primary-to-backup copy/overwrite false')
        events.append('copy-primary-to-backup');return 12,int(copy_result)
    def read_text(mm):
        check(mm.r['ECX']==vm+0x49f24 and arg(mm,4)==0x730003 and arg(mm,8)==vm+0x57e00 and arg(mm,12)==vm+0xa5074 and arg(mm,16)==1 and arg(mm,20)==0,'read-text owner/header/version/RT.DAT handle')
        events.append('read-text');return 20,int(rt_decode)
    def close(mm):events.append(('close',opened.get(mm.r['ECX'])));return 0,0
    m.hooks={0x44d8c0:lambda mm:(0,0),0x40b680:directory,0x407ab0:fmt,0x556878:allocate,0x557251:free,
        0x556a50:fill,0x44d8f0:open_file,0x44dac0:handle,0x700400:settings,0x431880:shared_read,
        0x44d8d0:close,0x44dae0:lambda mm:(0,0),0x404b30:lambda mm:(0,0),0x44e2e0:lambda mm:(0,0),
        0x700500:copy,0x46f880:read_text,0x556eae:lambda mm:(0,mm.r['EAX'])}
    saved=dict(m.r);sp=m.r['ESP'];fs=m.fs;m.run(0x40cbb0,(),vm)
    primary_success=current_open and current_decode
    expected_open=[0x575b8c]+([] if primary_success else [0x575c3c])+[0x575c24]
    actual_open=[e[1] for e in events if isinstance(e,tuple) and e[0]=='open']
    check(actual_open==expected_open,'DAT first,BAK only after primary open/decode failure,RT.DAT last')
    check(events.count('copy-primary-to-backup')==int(primary_success),'only primary success refreshes backup;copy result ignored')
    check(events.count('read-text')==int(rt_open),'RT read return does not alter caller completion')
    check(not allocations,'all admitted caller buffers retired')
    check(m.r['ESP']==sp+4 and m.fs==fs and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'normal modeled stack/nonvolatiles/FS')
    visited.update(m.visited);cases+=1
    summaries.append(dict(currentOpen=current_open,currentDecode=current_decode,backupOpen=backup_open,backupDecode=backup_decode,
                          rtOpen=rt_open,rtDecode=rt_decode,copyResult=copy_result,openFormatAddresses=[f'{x:08x}' for x in actual_open],backupCopies=events.count('copy-primary-to-backup')))
create(OUT/'result.json',dict(status='PASS_SCOPED_SHARED_CALLER_BRANCHES',checks=checks,cases=cases,visitedInstructions=len(visited),listedInstructions=len(rows),
    source=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)),casesMetadata=summaries,
    scope='Native direct caller branch ordering on synthetic3.20zero-entrycatalog framing with explicit file/transport/map/settings/allocator/catalog/cookie contracts.128Booleancombinations include failed copy/read results. No actual file/WinAPI/shared install/nonempty catalog/partial decoder writes/RT queue/lifecycle/native caller isolation or transaction integration. L07/M09/M10/M12/L02 unfinished.'))
print(json.dumps(dict(status='PASS_SCOPED_SHARED_CALLER_BRANCHES',checks=checks,cases=cases,visitedInstructions=len(visited))))
