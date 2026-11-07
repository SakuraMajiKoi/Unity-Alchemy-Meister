"""Extend the passed numeric fixture with the already-pinned inverse rotation producer."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=ROOT/'Tools/Automation/Test-NativeStartup769.py';s=p.read_text().replace('Save769/BranchesA','Save769/BranchesB').replace("('004165c0','0049610f','0049616e')","('004165c0','0049610f','0049616e','004052e0')")
mark='    statusCases=cases\n';assert mark in s
s=s.replace(mark,"""    #4052E0's existing14-instruction producer rotates raw input left21;
    #4165C0 rotates that value left11, completing a full DWORD turn.
    for rawSeed in (0,1,0x7fffffff,0x80000000,0xffffffff,0x12345678):
        m=Machine(rows);m.map(owner+0x593ac,16);m.write(owner+0x593ac,4,rawSeed);m.write(owner+0x593b8,4,0)
        bits=f'{rawSeed:032b}';expectedEncoded=int(bits[21:]+bits[:21],2);saved=dict(m.r);sp=m.r['ESP'];fs=m.fs
        encoded=m.run(0x4052e0,(rawSeed,),owner)
        check(encoded==expectedEncoded,'pinned raw validation producer is exact rotate-left21')
        check(m.r['ESP']==sp+8 and m.fs==fs and all(m.r[k]==saved[k] for k in ('EBX','ESI','EDI','EBP')),'producer normal ABI')
        m.write(owner+0x593b0,4,encoded)
        check(m.run(0x4165c0,(),owner)==int(rawSeed==0),'inverse rotation pair accepts only matching nonzero raw seed when callback absent')
        cases+=1;visited.update(m.visited)
"""+mark)
s=s.replace('Pinned31status+37registryhelper+70platformcaller numeric bodies','Pinned31status+14inverseproducer+37registryhelper+70platformcaller numeric bodies')
with (ROOT/'Tools/Automation/Test-NativeStartup769B.py').open('x',encoding='utf-8') as f:f.write(s)
g=json.loads((OUT/'restoration-graph-R.json').read_text());parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];source=next(n['source'] for n in g['nodes'] if n['address']=='00413e50');p=ROOT/source['path'];assert sha(p)==source['sha256'];rows=parse(p.read_text())
writes=[dict(at=a,opcode=op,operand=v) for a,op,v in rows if v.split(',')[0]=='dword ptr [EBP + -0x14]'];near=[dict(at=a,opcode=op,operand=v) for a,op,v in rows if 0x415630<=int(a,16)<=0x415707 or 0x414178<=int(a,16)<=0x41419a]
with (OUT/'constructor-validation-producer-A.json').open('x',encoding='utf-8') as f:json.dump(dict(source=source,directLocalWrites=writes,numericSites=near,scope='Primaryindependentpinnedlisting review:41418Bnonzeropairlocalsaved,4052E0rawargument->ROL21->593B0;415646loadsECXfromsameEBP-14local before415701593ACstore. Directlocalproducer/storecorrelationonly;callee/unwind/alias/moduleeffects andcompleteconstructor execution remainunverified.'),f,indent=2)
print('FreshBranchesB extends passedA with reused4052E0producer;no original collection/test expectation change.')
