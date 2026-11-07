"""Numeric Data reset/completion and pinned play-seconds producer/consumer join."""
from pathlib import Path
import hashlib,json,runpy,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save765/DataClockA';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];rows=[];pins=[]
    for job,address in [('6e7c7b85d3fa47709fba471b426e1902','004304c0'),('234a6adbb6c749f9b3f52ff192f3d711','00431090')]:
        base=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'/job;p=base/'exports'/('function-'+address+'.txt');d=json.loads((base/'result.json').read_text());f=next(f for f in d['acceptance']['functions'] if f['address']==address)
        assert d['status']=='PASS' and sha(p)==f['disassembly_sha256'];rr=parse(p.read_text());assert len(rr)==f['instructions'];rows.extend(rr);pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    base=ROOT/'Tools/Automation/NativeStringRecordMachine756.py';machine=base.read_text();mark="            elif op in ('INC','DEC'):";assert machine.count(mark)==1
    machine=machine.replace(mark,"""            elif op=='MUL':
                product=self.r['EAX']*self.get(v);self.r['EAX']=product&MASK;self.r['EDX']=(product>>32)&MASK
                self.cf=self.of=self.r['EDX']!=0
            elif op=='SHR':
                x=self.get(a[0]);shift=self.get(a[1])&31
                if shift:
                    value=x>>shift;self.put(a[0],value);self.cf=bool((x>>(shift-1))&1)
                    self.zf=value==0;self.sf=False
                    self.of=bool(x&0x80000000) if shift==1 else False
"""+mark)
    # Undefined MUL ZF/SF and multi-bit SHR OF are never consumed by these bodies.
    with (OUT/'restricted-machine-A.py').open('x',encoding='utf-8') as f:f.write(machine)
    ns={};exec(compile(machine,'dataclock765-restricted','exec'),ns);Machine=ns['Machine'];checks=cases=0;visited=set()
    def check(ok,why):
        nonlocal checks
        checks+=1
        if not ok:raise AssertionError(why)
    ticks=(0,1,999,1000,1001,0x7fffffff,0x80000000,0xfffffc17,0xffffffff)
    values=(0,1,0x7fffffff,0x80000000,0xffffffff)
    for entry in (0x4304c0,0x431090):
      for tick in ticks:
       for loaded in values:
        m=Machine(rows);owner=0x100000;m.map(owner,0x4bc);m.write(owner+0x408,4,0x13579bdf);m.write(owner+0x40c,4,0x2468ace0);m.write(owner+0x410,4,loaded)
        before=dict(m.mem);m.map(0x5743f0,4);m.write(0x5743f0,4,0x700000);saved=dict(m.r);fs=m.fs;sp=m.r['ESP'];events=[]
        def sample(mm):
            check(mm.read(owner+0x408,4)==0x13579bdf,'old epoch remains until fresh observation returns')
            check(mm.read(owner+0x40c,4)==(0 if entry==0x4304c0 else loaded),'reset/load accumulation store precedes observation')
            check(mm.read(owner+0x410,4)==(0 if entry==0x4304c0 else loaded),'reset clears pending elapsed; completion preserves it')
            check(mm.read(owner+0x4b4,4)==0xa5a5a5a5 and mm.read(owner+0x4b8,4)==0xa5a5a5a5,'version words remain unchanged at observation boundary')
            events.append(tick);return 0,tick
        m.hooks={0x700000:sample};m.run(entry,(),owner)
        fields={0x408:tick//1000,0x40c:0 if entry==0x4304c0 else loaded}
        if entry==0x4304c0:fields.update({0x410:0,0x4b4:0,0x4b8:0})
        expected={owner+off+i:b for off,v in fields.items() for i,b in enumerate(v.to_bytes(4,'little'))}
        check(events==[tick],'one fresh tick observation per native entry')
        check(all(m.mem[a]==v for a,v in expected.items()),'exact quantized fields and raw loaded DWORD')
        check(all(m.mem[a]==before[a] for a in range(owner,owner+0x4bc) if a not in expected),'maps, pending fields and opaque instance bytes preserved')
        check(m.writes <= set(expected)|set(range(m.STACK,m.STACK+0x10000)),'bounded writes')
        check(m.r['ESP']==sp+4 and m.fs==fs and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'normal-return ABI')
        visited.update(m.visited);cases+=1
    # Serialized header base EBP-13C, native local EBP-24 => offset118.
    reader=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/b76e75dc1e584854ac30ff86c4b22173/exports/function-004309c0.txt';text=reader.read_text()
    check(sha(reader)=='ef5fda00dc7f1e80264da9f946ba31a0bf54db4198c5a9956898f169322ffa94','accepted full numbered reader pin')
    check('00430a45  LEA EAX,[EBP + 0xfffffec4]' in text and '00430efa  MOV ECX,dword ptr [EBP + -0x24]' in text and '00430efe  MOV dword ptr [EDI + 0x410],ECX' in text and '00430fcf  MOV ECX,dword ptr [EBP + -0x24]' in text and '00430fd3  MOV dword ptr [EDI + 0x410],ECX' in text,'both successful numbered reader branches stage raw header118 at410')
    writer=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/6e7c7b85d3fa47709fba471b426e1902/exports/function-00430500.txt';text=writer.read_text()
    check(sha(writer)=='02fecdec3a898c4e64dd5e5d413d3aa5e3aaca386eee781d8d99aeb5fed97096','accepted writer pin')
    sequence=['0043080d  MOV ECX,dword ptr [EAX + 0x40c]','00430813  SUB ECX,dword ptr [EAX + 0x408]','0043081c  SHR EDX,0x6','0043081f  ADD EDX,ECX','00430848  MOV dword ptr [EBP + -0x30],EDX']
    positions=[text.index(s) for s in sequence];check(positions==sorted(positions),'writer emits modulo quantized-now plus accumulated minus epoch into header118')
    create('result.json',dict(status='PASS_SCOPED_DATA_CLOCK',checks=checks,cases=cases,visitedInstructions=len(visited),sources=pins+[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (reader,writer,base)],scope='Full normal reset/completion numeric bodies, nine clock values/five raw loaded words, fresh call ordering, untouched maps/opaque bytes, header118 producer/consumer pins. Existing749alluint quantization proof remains separate. No live epoch/clock journal/canonical lifecycle/replay/persistence/runtime load integration, native CPU/API/unwind or resumed gameplay acceptance.'))
    print(json.dumps(dict(status='PASS_SCOPED_DATA_CLOCK',checks=checks,cases=cases,visitedInstructions=len(visited))))
if __name__=='__main__':
    OUT.mkdir(exist_ok=False)
    try:main()
    except BaseException:
        raw=traceback.format_exc();create('failure.json',dict(status='FAIL',raw=raw));h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
        h['record_failure'](ROOT,dict(test='Save765 native Data clock',build='numeric-only',subsystem='native-save-load',classification='Restricted numeric fixture failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg);print(raw,flush=True);raise SystemExit(1)
