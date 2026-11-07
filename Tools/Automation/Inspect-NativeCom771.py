"""Pinned COM startup/retirement sites and fixed PE code-reference candidates."""
from pathlib import Path
import json,hashlib,runpy,re,struct
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save771';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
g=json.loads((OUT/'restoration-graph-U.json').read_text());parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse']
entries=['0048f110','00412cf0'];functions=[]
for address in entries:
    pin=next(n['source'] for n in g['nodes'] if n['address']==address);p=ROOT/pin['path'];assert sha(p)==pin['sha256'];rows=parse(p.read_text());hits=[]
    for i,(at,op,value) in enumerate(rows):
        if op=='CALL' and value in ('dword ptr [0x00574414]','dword ptr [0x00574424]'):
            hits.append(dict(at=at,operand=value,context=[dict(at=a,opcode=o,operand=v) for a,o,v in rows[max(0,i-6):i+9]]))
    functions.append(dict(address=address,source=pin,hits=hits))
mod=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));data=mod['IMAGE'].read_bytes();assert hashlib.sha256(data).hexdigest()==mod['PIN'];pe=mod['Pe'](data)
at=pe.u32(0x3c);count=pe.u16(at+6);size=pe.u16(at+20);sections=[]
for i in range(count):
    s=at+24+size+i*40
    if pe.u32(s+36)&0x20000000:sections.append(dict(va=pe.base+pe.u32(s+12),raw=pe.u32(s+20),length=pe.u32(s+16)))
candidates=[]
for iat in (0x574414,0x574424):
    needle=b'\xff\x15'+struct.pack('<I',iat)
    for section in sections:
        code=pe.bytes(section['raw'],section['length']);start=0
        while True:
            n=code.find(needle,start)
            if n<0:break
            start=n+1
            if len(candidates)>=32:raise ValueError('Fixed raw COM reference output limit exceeded')
            candidates.append(dict(iat=f'{iat:08x}',candidateCall=f'{section["va"]+n:08x}'))
leads=[]
for rel in ['Doc/Darkshade/docs/Game_Files/kamidori-native-engine-analysis.md','Doc/Darkshade/docs/Game_Files/kamidori-save-collection-analysis.md',
            'OpenMaidEngine/OpenMaidEngine-develop/engine/Age.Engine/Vm/VirtualMachine.cs','OpenMaidEngine/OpenMaidEngine-develop/engine/Age.Engine/Vm/VirtualMachine.Persistence.cs']:
    p=ROOT/rel;assert p.stat().st_size<1024*1024
    matches=[i for i,s in enumerate(p.read_text(encoding='utf-8-sig').splitlines(),1) if re.search('CoInitialize|CoUninitialize|apartment',s,re.I)]
    leads.append(dict(path=rel,sha256=sha(p),matchingLines=matches,scope='Exactterms/selectedadmittedsmalldocsonly;negativeisnotabsenceofconceptualimplementation. No contentlinesemitted.'))
d=dict(status='SCOPED_COM_LIFECYCLE_DEPENDENCY',nativeImageSha256=mod['PIN'],functions=functions,fixedRawReferenceCandidates=candidates,
    metadataApiIdentities=[x for x in pe.imports() if x['iat'] in ('00574414','00574424')],externalLeadComparison=leads,
    primarySources=['https://learn.microsoft.com/en-us/windows/win32/api/combaseapi/nf-combaseapi-couninitialize','https://learn.microsoft.com/en-us/windows/win32/api/objbase/nf-objbase-coinitialize'],
    scope='TwofixedIATinstructionidentities/acceptednumericcontextsandboundedFF15candidatesonly;rawcandidatesnotautomaticinstruction/xref/functionentryproof. No nativeCOMinvocation/hostapartmentchange/registry/originalprocess/gamecontent. Completeroot/caller/successbalance/thread/alias/failure/reentrancy/lifetimestillunestablished. APIcontractcansendCOMmessages;do not assume cleanup ispureorclone/persistaCOMapartment.')
with (OUT/'native-com-lifecycle-A.json').open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
print(json.dumps(dict(status=d['status'],pinnedSites=[dict(function=f['address'],hits=[x['at'] for x in f['hits']]) for f in functions],fixedRawReferenceCandidates=candidates,leadMatches=[dict(path=x['path'],lines=x['matchingLines']) for x in leads])))
