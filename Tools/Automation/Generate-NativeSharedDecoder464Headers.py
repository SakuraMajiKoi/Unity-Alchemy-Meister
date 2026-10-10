"""Compose shared decode ownership from frozen numeric native fragments."""
from pathlib import Path
import argparse, hashlib, json, re, struct, subprocess, sys
r=Path.cwd().resolve();a=r/'Tools/Artifacts/CombatC3Animated'
p=argparse.ArgumentParser();p.add_argument('--output-directory',required=True)
out=(r/p.parse_args().output_directory).resolve()
assert out.is_relative_to(r/'Tools/Artifacts') and not out.exists()
def verify(q): assert hashlib.sha256((r/q['path']).read_bytes()).hexdigest().upper()==q['sha256'].upper()
for name in ('NativeAllocatedTransforms463Acceptance.json','NativeSharedInit461StaticAcceptance.json','NativeFloorLook446Acceptance.json','NativeResidueLook448Acceptance.json'):
    m=json.loads((a/name).read_text(encoding='utf-8-sig'));assert m['status'].startswith('PASS_')
    for key in ('sources','static','reports','regressions','dependencies'):
        for q in m.get(key,[]):verify(q)
subprocess.run([sys.executable,str(r/'Tools/Automation/Generate-NativeAllocatedTransforms463Headers.py'),'--output-directory',str(out)],check=True)
def prefix(name):return (r/'Tools/Native/CodecOverlapOracle'/name).read_text(encoding='utf-8').split('int wmain(',1)[0]
def body(s,signature,text):
    left=s.index('{',s.index(signature));right=left+1;depth=1
    while depth:
        depth+=(s[right]=='{')-(s[right]=='}');right+=1
    return s[:left]+'{'+text+'}'+s[right:]
# These are new arena callbacks, not altered frozen semantics/acceptance claims.
p=out/'large440_root_helpers.h';s=p.read_text(encoding='utf-8')
for name,args in [('root_malloc','false,n,1'),('root_calloc','true,count,n')]:s=body(s,'static void* __cdecl '+name,'return allocate463('+args+');')
s=body(s,'static void* __cdecl root_memset','return zeroRecord464(p,v,n);')
s=body(s,'static void __cdecl root_qsort','sortBook464(p,count,width,compare);')
p.write_text(s,encoding='utf-8')
p=out/'book432_helpers.h';s=p.read_text(encoding='utf-8')
s=body(s,'static void* __cdecl owned_malloc','mallocCalls++;outputAllocation=allocate463(false,n,1);return outputAllocation;')
s=body(s,'static void* __cdecl record_memset','zeroCalls++;return zeroRecord464(p,v,n);')
p.write_text(s,encoding='utf-8')
# Copy only frozen lookup metadata and licensed lookup declarations; public
# codec_internal/backends headers already define the parsed info records.
for build, names in [('NativeFloorLook446PublicCBuild',('floor_lookup_audit446.h','public_floor446_layout.h')),('NativeResidueLook448Build',('residue_lookup_audit448.h','public_residue448_layout.h'))]:
    b=json.loads((a/build/'identity.json').read_text(encoding='utf-8-sig'))
    for name in names:
        q=next(q for q in b['generatedIncludes'] if q['path'].endswith('/'+name));verify(q)
        s=(r/q['path']).read_text(encoding='utf-8')
        if name.startswith('public_'):
            typ='vorbis_look_floor1' if 'floor' in name else 'vorbis_look_residue0'
            s=re.search(r'typedef struct \{.*?\} '+typ+';',s,re.S).group()+'\n'
        (out/name).write_text(s,encoding='utf-8')
s=prefix('codec_floor_lookup_oracle.cpp');s=s[s.index('static_assert'):]
s=body(s,'static void* __cdecl owned_calloc446','require(count==1&&n==1312,"floor exact dynamic look allocation");allocations446++;return allocate463(true,count,n);')
s=body(s,'static void* __cdecl owned_zero446','zeroes446++;return zeroRecord464(p,value,n);')
s=body(s,'static void __cdecl owned_free446','frees446++;free460(p);')
(out/'floor464_helpers.h').write_text(s,encoding='utf-8')
s=prefix('codec_residue_lookup_oracle.cpp');s=s[s.index('struct AllocationPlan448'):s.index('struct Profile448')]
s=body(s,'static void* allocate448','return allocate463(zero,count,width);')
s=body(s,'static void* __cdecl zero448','return zeroRecord464(p,value,n);')
(out/'residue464_helpers.h').write_text(s,encoding='utf-8')
# Populated DSP retirement now binds independently verified free-look callbacks.
p=out/'clear462_helpers.h';s=p.read_text(encoding='utf-8')
s=s.replace('explicit ClearCode462(const wchar_t*path){','explicit ClearCode462(const wchar_t*path,FloorCode446&floor,ResidueCode448&residue){')
s=s.replace('void*trap=(void*)unsupported462;memcpy((unsigned char*)desc+16,&trap,4);','void*callback=i==0?(void*)unsupported462:i==1?(void*)floor.retire.data:(void*)residue.retire.data;memcpy((unsigned char*)desc+16,&callback,4);')
p.write_text(s,encoding='utf-8')
m=json.loads((a/'NativeSharedInit461TypedAudit/audit.json').read_text(encoding='utf-8-sig'))
assert m['status']=='PASS_STATIC_NATIVE_SHARED_INIT_AUDIT' and m['instructionCount']==328
for q in m['evidence']:verify(q)
rows=['#pragma once','struct SharedSpan464{unsigned start;size_t raw,length;const char*hash;};','static const SharedSpan464 SharedSpans464[]={']
for q in m['spans']:rows.append(f'{{{q["start"]}u,{q["rawOffset"]}u,{q["length"]}u,"{q["sha256"]}"}},')
rows+=['};','struct SharedCall464{unsigned instruction,target;size_t displacement;};','static const SharedCall464 SharedCalls464[]={']
for q in m['calls']:
    if q['kind']=='direct':rows.append(f'{{{q["instruction"]}u,{q["target"]}u,{q["displacementOffset"]}u}},')
rows+=['};','struct SharedGlobal464{unsigned instruction,address;size_t displacement;};','static const SharedGlobal464 SharedGlobals464[]={']
for q in m['globals']:rows.append(f'{{{q["instruction"]}u,{q["absoluteIndexedTableAddress"]}u,{q["patchMetadata"]["displacementOffset"]}u}},')
rows+=['};'];(out/'shared_init_audit464.h').write_text('\n'.join(rows)+'\n',encoding='utf-8')
# Inert raw-PE descriptor slots establish look/free-look identity independently.
image=(r/'Original Translated Game/age.exe').read_bytes();assert hashlib.sha256(image).hexdigest().upper()==m['originalSha256']
pe=struct.unpack_from('<I',image,60)[0];opt=pe+24;sh=opt+struct.unpack_from('<H',image,pe+20)[0]
sections=[struct.unpack_from('<IIII',image,sh+i*40+8) for i in range(struct.unpack_from('<H',image,pe+6)[0])]
def word(va):
    offsets=[raw+va-0x400000-start for vs,start,rs,raw in sections if 0x400000+start<=va and va+4<=0x400000+start+min(vs,rs)]
    assert len(offsets)==1;return struct.unpack_from('<I',image,offsets[0])[0]
registry=json.loads((a/'NativeSetupHeader460Registry/callbacks.json').read_text(encoding='utf-8-sig'))
callbacks=[]
for q in registry['rows']:
    if q['family']=='mapping':continue
    assert word(q['slot'])==q['descriptor']
    look,free=word(q['descriptor']+8),word(q['descriptor']+16)
    if q['family']=='floor' and q['type']==1:assert (look,free)==(0x5546B0,0x554290)
    if q['family']=='residue':assert (look,free)==(0x552CB0,0x5529E0)
    callbacks.append(dict(family=q['family'],type=q['type'],slot=q['slot'],descriptor=q['descriptor'],look=look,freeLook=free))
(out/'callbacks464.json').write_text(json.dumps(dict(status='PASS_STATIC_SHARED_CALLBACK_IDENTITY',originalSha256=m['originalSha256'],rows=callbacks,scope='Inert original table words only; private callbacks remain owned; floor0 excluded'),indent=2)+'\n',encoding='utf-8')
print('PASS shared root metadata, owned allocation/callback composition and inert registry identity; no execution')
