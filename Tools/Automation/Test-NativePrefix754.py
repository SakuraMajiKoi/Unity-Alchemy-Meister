"""Pinned nine-instruction CRT prefix projection; no native RNG is executed."""
from pathlib import Path
import hashlib,json,runpy,time,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save754/PrefixA';OUT.mkdir(exist_ok=False);MASK=0xffffffff
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
checks=cases=0;began=time.perf_counter()
try:
    folder=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/a860620fa8714201abf01669cc25bccc';d=json.loads((folder/'result.json').read_text(encoding='utf-8'));assert d['status']=='PASS' and d['process']['active_processes_after']==0
    f=next(x for x in d['acceptance']['functions'] if x['address']=='00558368');p=folder/'exports/function-00558368.txt';assert sha(p)==f['disassembly_sha256']
    parser=ROOT/'Tools/Automation/NativeLoadEffectInventory747.py';rows=runpy.run_path(str(parser))['parse'](p.read_text(encoding='utf-8'))
    assert [(op,v) for a,op,v in rows]==[('CALL','0x0055db0f'),('MOV','ECX,EAX'),('MOV','EAX,dword ptr [ECX + 0x14]'),('IMUL','EAX,EAX,0x343fd'),('ADD','EAX,0x269ec3'),('MOV','dword ptr [ECX + 0x14],EAX'),('SHR','EAX,0x10'),('AND','EAX,0x7fff'),('RET','')]
    pins=[dict(path=x.relative_to(ROOT).as_posix(),sha256=sha(x)) for x in (p,parser,Path(__file__),folder/'result.json')]
    create('intent.json',dict(sources=pins,scope='Ninefixednumericinstructions;TLSgetter supplied syntheticvalidpointer or explicit boundary. No nativeTLS/RNG/CPU/allocator/gameplay execution;seedmutation isCRTthreadstate,not adopted gameRNG.'))
    def check(yes,why):
        global checks
        checks+=1
        if not yes:raise AssertionError(why)
    def project(seed):
        r={'EAX':0,'ECX':0};memory={0x3014:seed};writes=[]
        for _,op,v in rows:
            if op=='CALL':r['EAX']=0x3000 # Explicit synthetic TLSgetter model,not no-op nativeclaim.
            elif op=='MOV':
                dest,src=v.split(',')
                if dest.startswith('dword'):memory[r['ECX']+0x14]=r[src];writes.append((r['ECX']+0x14,r[src]))
                elif src.startswith('dword'):r[dest]=memory[r['ECX']+0x14]
                else:r[dest]=r[src]
            elif op=='IMUL':a,b,c=v.split(',');r[a]=(r[b]*int(c,16))&MASK
            elif op in ('ADD','SHR','AND'):
                a,b=v.split(',');b=int(b,16);r[a]=((r[a]+b) if op=='ADD' else r[a]>>b if op=='SHR' else r[a]&b)&MASK
            elif op=='RET':return r['EAX'],memory[0x3014],writes
            else:raise AssertionError('Unadmittedprefixinstruction')
        raise AssertionError('Prefixfalloff')
    inverse=pow(214013,-1,1<<32)
    for output in range(32768):
        # Every possible output has an independent affine inverse witness.
        seed=(((output<<16)-2531011)*inverse)&MASK;value,state,writes=project(seed);cases+=1
        check(value==output and state==output<<16,'all15bitoutputs reachable viaindependent inversewitness')
        check(writes==[(0x3014,state)],'only syntheticCRTseedcellwritten')
    seeds=[0,1,MASK,0x7fffffff,0x80000000]+[(1<<n)-1 for n in range(32)]+[1<<n for n in range(32)]
    for seed in seeds:
        value,state,writes=project(seed);cases+=1;expected=(seed*214013+2531011)%(1<<32)
        check(state==expected and value==(expected//65536)%32768,'wraparound/shift/truncation formula')
    # General bound:admitted logicalbankbytes<=Int32.MaxValue;even largest
    # prefix (32767*28) plus the stringarray4byteheader fits uint32. The
    # exactlinear identity proves prefix+suffix reaches requestedend.
    for stride in (4,28):
        limit=0x7fffffff//stride
        for cells in (1,2,55285,limit):
            if cells>limit:continue
            for prefix in range(32768):
                header=4 if stride==28 else 0;size=(cells+prefix)*stride+header;alias=prefix*stride+header;cases+=1
                check(size<=MASK and alias+cells*stride==size,'allnativeprefixvalues:nonoverflow andexactsuffixcapacity foradmittedboundextremes')
    check(rows[0][1:] == ('CALL','0x0055db0f'),'unprovedTLSgetter remains explicit firstboundary,not optional')
    assert all(sha(ROOT/x['path'])==x['sha256'] for x in pins)
    create('result.json',dict(status='PASS_SCOPED_PREFIX_DOMAIN',checks=checks,cases=cases,nativeInstructions=9,domain=[0,32767],seconds=time.perf_counter()-began,scope='Normal-return value domain0..32767provedbyfinalmask;all32768outputs haveaffineinversewitnesses. SyntheticTLSseedupdateandallprefixcapacityextremes;no nativeTLSgetter/allocator/lifetime/nonalias/nativeclock/preservation/B7/gameplay grant.'))
    print(json.dumps(dict(status='PASS_SCOPED_PREFIX_DOMAIN',checks=checks,cases=cases,seconds=time.perf_counter()-began)))
except Exception:
    diagnostic=traceback.format_exc();create('result.json',dict(status='FAIL',checks=checks,cases=cases,diagnostic=diagnostic));(OUT/'failure.txt').write_text(diagnostic,encoding='utf-8');print(diagnostic);raise SystemExit(1)
