"""Execute only pinned numeric rows in synthetic memory; no native/API execution."""
from pathlib import Path
import json,hashlib,runpy,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save781/NumericA';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(n,d):
    with (OUT/n).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    OUT.mkdir(exist_ok=False);source=OUT.parent/'diagnostic-joined-numeric-A.txt';machine=OUT.parent/'diagnostic-machine-A.py'
    parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];Machine=runpy.run_path(str(machine))['Machine'];rows=parse(source.read_text());assert len(rows)==175
    pe_module=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));image=pe_module['IMAGE'];assert sha(image)==pe_module['PIN'];pe=pe_module['Pe'](image.read_bytes())
    imports={x['iat']:x for x in pe.imports()};assert imports['00574320']['symbol']=='wsprintfA'
    direct={0x80004005:(0x579164,19),0x80004002:(0x57919c,14),0x80004001:(0x579178,33),0x80040110:(0x582a14,40),0x8007000e:(0x5829c0,46),0x80070057:(0x5829f0,33),0x8878000a:(0x582968,85)}
    cases={0x48c325:(0x582864,59),0x48c308:(0x5828a0,65),0x48c2eb:(0x5828e4,33),0x48c2b1:(0x582940,40),0x48c344:(0x582828,57),0x48c2cd:(0x582908,54),0x48c361:None}
    selectors=pe.va_bytes(0x48c39c,121);table=pe.va_bytes(0x48c380,28)
    inputs=sorted(set(list(direct)+list(range(0x88780032,0x887800ab))+[0,1,0x7fffffff,0x80000000,0xffffffff,0x88780031,0x887800ab,0x80004000,0x80004003]))
    checks=0;visited=set();fallbacks=0;constantCases=0;outputHashes=[]
    def check(ok,why):
        nonlocal checks
        checks+=1
        if not ok:raise AssertionError(why)
    for value in inputs:
        m=Machine(rows);m.map(0x5c9ac0,128);m.map(0x48c380,28+121);m.map(0x574320,4);m.write(0x574320,4,0x70000100)
        for i,b in enumerate(table+selectors):m.mem[0x48c380+i]=b
        for at,length in set(direct.values())|{x for x in cases.values() if x is not None}:
            m.map(at,length)
            for i,b in enumerate(pe.va_bytes(at,length)):m.mem[at+i]=b
        baseline=dict(m.mem);regs=dict(m.r);sp=m.r['ESP'];fs=m.fs;calls=[]
        synthetic=(value.to_bytes(4,'little')*4)
        def format_hook(mm):
            args=tuple(mm.read(mm.r['ESP']+4+4*i,4) for i in range(3));calls.append(args)
            check(args==(0x5c9ac0,0x577870,value),'fallback passes scratch,format and exact DWORD in cdecl order')
            for i,b in enumerate(synthetic):mm.write(0x5c9ac0+i,1,b)
            return 0,len(synthetic)
        m.hooks={0x70000100:format_hook}
        chosen=direct.get(value)
        if chosen is None and 0x88780032<=value<=0x887800aa:
            ix=selectors[value-0x88780032];chosen=cases[int.from_bytes(table[ix*4:ix*4+4],'little')]
        expected=synthetic if chosen is None else pe.va_bytes(*chosen)
        result=m.run(0x48c120,(value,))
        check(result==0x5c9ac0,'every path returns same process-global address')
        check(bytes(m.mem[0x5c9ac0+i] for i in range(len(expected)))==expected,'exact native fixed copy or explicitly synthetic formatter output')
        check(len(calls)==int(chosen is None),'only fallback invokes format import')
        check(m.r['ESP']==sp+8 and m.fs==fs and all(m.r[k]==regs[k] for k in ('EBX','ESI','EDI','EBP')),'RET4 stack/nonvolatile/FS normal ABI')
        allowed=set(range(m.STACK,m.STACK+0x10000))|set(range(0x5c9ac0,0x5c9ac0+len(expected)))
        check(m.writes<=allowed and all(m.mem[a]==b for a,b in baseline.items() if a not in allowed),'writes confined to explicit scratch extent/stack;tail/other memory unchanged')
        visited.update(m.visited);fallbacks+=chosen is None;constantCases+=chosen is not None;outputHashes.append(hashlib.sha256(expected).hexdigest())
    check(len(visited)==175,'all175 joined numeric instructions visited')
    create('result.json',dict(status='PASS_SCOPED_NATIVE_DIAGNOSTIC781',checks=checks,cases=len(inputs),constantCases=constantCases,fallbackCases=fallbacks,visitedInstructions=len(visited),maximumFixedCopyBytes=max(n for _,n in direct.values()),sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (source,machine,image)],outputHashes=outputHashes,scope='Complete175numericrows/known121selectorentries:exactopaqueconstantcopyextents,normalABI/FS/nonvolatiles/global-return/unchangedtail andfallbackcdeclarguments. wsprintfAisasynthetic16bytehook,NOTrealformatting/nativeAPI/hosterror/locale proof. Synthetic128bytescratchcapacityNOTnativeallocatedcapacity. No stringsviewed/printed;no concurrency/consumer-pointerlifetime/reentry/privatefailure/nativeCPU/Unity/B7/adoptionacceptance.'))
    print(json.dumps(dict(status='PASS_SCOPED_NATIVE_DIAGNOSTIC781',checks=checks,cases=len(inputs),visitedInstructions=len(visited))))
if __name__=='__main__':
    try:main()
    except BaseException:
        raw=traceback.format_exc();create('failure.json',dict(status='FAIL',raw=raw));h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json';h['record_failure'](ROOT,dict(test='Save781 numeric diagnostic',build='numeric-only',subsystem='native-save-load',classification='Restricted numeric fixture failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg);print(raw,flush=True);raise SystemExit(1)
