"""Fixed heap-word/import byte candidates in executable PE sections only.

Not a disassembler or confirmed reference graph. No raw bytes, assets or text
leave the reader. Candidate entry points require subsequent native validation.
"""
from pathlib import Path
import hashlib,json,runpy,struct,sys
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save755'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text(encoding='utf-8'))
if sys.argv[1:]==['--resume-import-discovery']:
    assert OUT.is_dir() and (OUT/'Inspect-HeapProducer755-before-import-fix.py').is_file() and d['document_version']==63
else:
    assert not sys.argv[1:] and d['document_version']==62;OUT.mkdir(exist_ok=False)
    create('checklist-before.json',d);d.update(document_version=63,session='20261027-755',session_status='NormalTLS/heapproducer andallocationownership audit inprogress;82inheritedoutstanding. Runtime753B/B7/adoption unchanged.')
    p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
image=ROOT/'Original Translated Game/age.exe';assert sha(image)=='977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4';data=image.read_bytes()
reader=ROOT/'Tools/Automation/Inspect-NativeLoad741.py';Pe=runpy.run_path(str(reader))['Pe'];pe=Pe(data)
imports=[x for x in pe.imports() if x['symbol'].startswith('Heap') or x['symbol']=='GetProcessHeap'];assert any(x['symbol']=='HeapAlloc' for x in imports)
u16=lambda a:struct.unpack_from('<H',data,a)[0];u32=lambda a:struct.unpack_from('<I',data,a)[0]
header=u32(0x3c);sections=header+24+u16(header+20);spans=[]
for n in range(u16(header+6)):
    s=sections+n*40
    if u32(s+36)&0x20000000:
        va=pe.base+u32(s+12);raw=u32(s+20);size=u32(s+16);assert raw+size<=len(data);spans.append((va,raw,size))
heap=struct.pack('<I',0x5cd5e0);candidates=[];calls=[]
for va,raw,size in spans:
    block=data[raw:raw+size]
    directCallsByTarget={};callAt=0
    while True:
        callAt=block.find(b'\xe8',callAt)
        if callAt<0 or callAt+5>len(block):break
        target=(va+callAt+5+struct.unpack_from('<i',block,callAt+1)[0])&0xffffffff
        directCallsByTarget.setdefault(target,[]).append(f'{va+callAt:08x}');callAt+=1
    for x in imports:
        pattern=b'\xff\x15'+struct.pack('<I',int(x['iat'],16));at=0
        while True:
            at=block.find(pattern,at)
            if at<0:break
            calls.append(dict(address=f'{va+at:08x}',importSymbol=x['symbol'],iat=x['iat']));at+=1
    at=0
    while True:
        at=block.find(heap,at)
        if at<0:break
        # These are byte-shape hypotheses only,not instruction-boundary claims.
        shape='otheroperand'
        if at>=1 and block[at-1]==0xa3:shape='MOV_abs_EAX_candidate';start=at-1
        elif at>=2 and block[at-2]==0x89 and block[at-1]&0xc7==5:shape='MOV_abs_reg_candidate';start=at-2
        elif at>=2 and block[at-2:at]==b'\xc7\x05':shape='MOV_abs_imm_candidate';start=at-2
        else:start=at
        if shape!='otheroperand':
            references=[]
            for i in range(max(0,start-128),start+1):
                target=va+i
                sources=directCallsByTarget.get(target,[])
                if sources:references.append(dict(target=f'{target:08x}',directCallByteCandidates=sources[:32],truncated=len(sources)>32))
            candidates.append(dict(address=f'{va+start:08x}',shape=shape,nearbyEntryCandidates=references,nearbyHeapImports=[x for x in calls if abs(int(x['address'],16)-(va+start))<=128]))
        at+=1
assert len(candidates)<=32 and len(calls)<=256
create('fixed-heap-producer-candidates-A.json',dict(status='UNVERIFIED_BYTE_CANDIDATES',imageSha256=sha(image),heapWord='005cd5e0',imports=imports,stores=candidates,heapImportCalls=calls,sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (Path(__file__),reader)],scope='Exactfixedheapword/importbytepatterns inexecutablePEsections only;no rawbytes/decompilation/text/assets. E8/import/storebytecandidates canbe falsepositives. Entryalignment/caller/controlflow/produceridentity neednativevalidation;notactualheapinitialization/nonalias/preservation proof.'))
print(json.dumps(dict(status='UNVERIFIED_BYTE_CANDIDATES',stores=candidates,heapImportCalls=calls)))
