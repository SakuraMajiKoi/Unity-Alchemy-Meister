"""Pinned patched-open fragment, synthetic filenames/handles; no host API execution."""
from pathlib import Path
import hashlib,itertools,json,runpy,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save765/PatchA';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    source=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/21f3aded05414d1fb75bcd15b5daf364/exports/function-00630000.txt'
    assert sha(source)=='a66e2ae90d4640a6a86dc03f05884ce24d18013c5449841851c269f6025965ba'
    rows=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'](source.read_text());rows=[r for r in rows if r[0]>='00630000'];assert len(rows)==34
    pe=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));raw=pe['IMAGE'].read_bytes();assert hashlib.sha256(raw).hexdigest()==pe['PIN'];image=pe['Pe'](raw)
    prefix=image.va_bytes(0x630100,6);assert prefix==bytes.fromhex('70617463685c')
    imported=next(x for x in image.imports() if x['iat']=='00574224');assert imported['symbol']=='CreateFileA'
    base=ROOT/'Tools/Automation/NativeStringRecordMachine756.py';machine=base.read_text();assert "start=self.r['ESP'];self.write(start,4,self.RETURN)" in machine
    machine=machine.replace("start=self.r['ESP'];self.write(start,4,self.RETURN)","start=self.r['ESP'] # Jump fragment, six caller arguments already staged; no synthetic return word.")
    mark="            elif op in ('INC','DEC'):";assert mark in machine
    machine=machine.replace(mark,"""            elif op=='SHL':
                x=self.get(a[0]);shift=self.get(a[1])&31
                if shift:
                    value=(x<<shift)&MASK;self.put(a[0],value)
                    self.cf=bool((x>>(32-shift))&1);self.zf=value==0;self.sf=bool(value&0x80000000)
                    self.of=bool(value&0x80000000)!=self.cf if shift==1 else False
"""+mark)
    # SHL by4 in this fragment is immediately followed by ADD, which replaces
    # condition flags; undefined shift-overflow is not consumed or certified.
    (OUT/'restricted-machine-A.py').write_text(machine,encoding='utf-8');ns={};exec(compile(machine,'patch765-restricted','exec'),ns);Machine=ns['Machine'];Boundary=ns['Boundary']
    checks=0;reports=[];visited=set()
    def check(ok,why):
        nonlocal checks
        checks+=1
        if not ok:raise AssertionError(why)
    for length,first_success,fallback_success in itertools.product((0,1,504,505,506,1000),(False,True),(False,True)):
        m=Machine(rows);owner=0x100000;name=0x300000;index=3
        filename=bytes(65+i%26 for i in range(length));m.map(name,length+1)
        for i,b in enumerate(filename+b'\0'):m.write(name+i,1,b)
        m.map(owner+0x414,4);m.write(owner+0x414,4,name-index*80)
        m.map(0x630100,0x200)
        for i,b in enumerate(prefix):m.write(0x630100+i,1,b)
        m.map(0x574224,4);m.write(0x574224,4,0x700000)
        m.r.update(ESI=owner,EDI=index,EBX=index*80,ECX=name);saved=dict(m.r);sp=m.r['ESP']
        staged=(0x80000000,1,0,3,0x8000020,0) # Exact44EC06..44EC19caller operands.
        for i,v in enumerate(staged):m.write(sp+4*i,4,v)
        calls=[]
        def open_(mm):
            args=[mm.read(mm.r['ESP']+4+4*i,4) for i in range(7)]
            check(tuple(args[1:])==staged,'all seven source-open argument positions')
            calls.append(args[0]);check(args[0]==(0x630100 if len(calls)==1 else name),'override then original filename pointer')
            return 28,(0x1234 if first_success else 0xffffffff) if len(calls)==1 else (0x5678 if fallback_success else 0xffffffff)
        m.hooks={0x700000:open_}
        try:m.run(0x630000);raise AssertionError('Expected explicit continuation boundary')
        except Boundary as e:check(e.target==0x44ec27,'return to original open continuation,not guessed RET')
        expected_handle=0x1234 if first_success else 0x5678 if fallback_success else 0xffffffff
        check(m.r['EAX']==expected_handle and len(calls)==(1 if first_success else 2),'override success skips fallback;two failures preserved')
        check(m.r['ESP']==sp+24,'both paths consume exactly prestaged caller arguments')
        check(all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'scoped nonvolatile preservation')
        n=min(length,0x6302ff-0x630106);expected=prefix+filename[:n]+b'\0'+bytes([0xa5])*(0x200-len(prefix)-n-1)
        actual=bytes(m.mem[0x630100+i] for i in range(0x200));check(actual==expected,'copy/terminator bound and untouched scratch suffix')
        check(bytes(m.mem[name+i] for i in range(length+1))==filename+b'\0','original synthetic filename unmodified')
        check(all(m.STACK<=a<m.STACK+0x10000 or 0x630106<=a<=0x6302ff for a in m.writes),'only caller stack and explicit global filename scratch writes')
        visited.update(m.visited);reports.append(dict(length=length,firstSuccess=first_success,fallbackSuccess=fallback_success,calls=len(calls),steps=m.steps))
    create('result.json',dict(status='PASS_SCOPED_PATCH_FRAGMENT',checks=checks,cases=len(reports),visitedInstructions=len(visited),reports=reports,
        sourcePins=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (source,base,Path(__file__))],nativeImageSha256=pe['PIN'],prefix=dict(address='00630100',bytesHex=prefix.hex()),imported=imported,
        scope='Exact34instruction630000jumpfragment only;24synthetic filename/handle cases,505bytebound and argument/fallback/global-write/nonvolatile/stack checks. SyntheticCreateFileAcontract,not hostAPI/nativeCPU/opencontinuation/canonicalVFS/alias/error/lifetime/nativepreservation proof. Original game/assets never executed/resolved. Larger102instructionexport reused;R13 remainsunfinished.'))
    print(json.dumps(dict(status='PASS_SCOPED_PATCH_FRAGMENT',checks=checks,cases=len(reports),visitedInstructions=len(visited))),flush=True)
if __name__=='__main__':
    OUT.mkdir(exist_ok=False)
    try:main()
    except BaseException:
        raw=traceback.format_exc();create('failure.json',dict(status='FAIL',raw=raw));(OUT/'full-failure.log').write_text(raw,encoding='utf-8')
        h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
        h['record_failure'](ROOT,dict(test='Save765 native patch fragment',build='numeric-only',subsystem='native-save-load',classification='Restricted numeric fixture failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
        print(raw,flush=True);raise SystemExit(1)
