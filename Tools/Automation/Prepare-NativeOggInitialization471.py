"""Compose actual owner initialization, Ogg469 and genuine codec467 dependencies."""
from pathlib import Path
import argparse, hashlib, json, subprocess, sys
r=Path.cwd().resolve();a=r/'Tools/Artifacts/CombatC3Animated'
p=argparse.ArgumentParser();p.add_argument('--output-directory',required=True);out=(r/p.parse_args().output_directory).resolve()
assert out.is_relative_to(r/'Tools/Artifacts') and not out.exists()
def verify(q):assert hashlib.sha256((r/q['path']).read_bytes()).hexdigest().upper()==q['sha256'].upper(),q['path']
for name in ('NativeOggPreamble470Acceptance.json','NativeGenuineStream467Acceptance.json'):
 m=json.loads((a/name).read_text(encoding='utf-8-sig'));assert m['status'].startswith('PASS')
 for key in ('sources','static','reports','regressions','dependencies'):
  for q in m.get(key,[]):verify(q)
subprocess.run([sys.executable,str(r/'Tools/Automation/Generate-NativeGenuineStream467Headers.py'),'--output-directory',str(out)],check=True)
subprocess.run([sys.executable,str(r/'Tools/Automation/Prepare-NativeOggPreamble470.py'),'--output-directory',str(out/'preamble')],check=True)
# Extend the newly derived audit with actual initializer; retain both audits.
s=(out/'preamble/audit_preamble470.py').read_text(encoding='utf-8')
s=s.replace("'NativeSound368Decoder':[0x46D910]", "'NativeSound368Decoder':[0x46D350,0x46D910]")
s=s.replace('0x57408C,0x5740BC}', '0x57408C,0x5740BC,0x574210,0x574320}')
s=s.replace("=={0x46D963:'eax'}", "=={0x46D64D:'ebx',0x46D680:'edi',0x46D68C:'ebx',0x46D6A1:'edi',0x46D6AD:'ebx',0x46D963:'eax'}")
s=s.replace("'CloseHandle','GetCurrentThreadId'}", "'CloseHandle','GetCurrentThreadId','ReadFile','wsprintfA'}")
s=s.replace('PASS_STATIC_NATIVE_OGG_PREAMBLE_AUDIT','PASS_STATIC_NATIVE_OGG_INITIALIZATION_AUDIT').replace('functionCount=9','functionCount=10').replace('/9functions/','/10functions/')
(out/'audit_initialization471.py').write_text(s,encoding='utf-8')
subprocess.run([sys.executable,str(out/'audit_initialization471.py'),'--output',str(out/'audit.json')],check=True)
m=json.loads((out/'audit.json').read_text(encoding='utf-8'))
rows=['#pragma once','struct OwnerSpan470{unsigned start;size_t raw,length;const char*hash;};','static const OwnerSpan470 OwnerSpans470[]={']
for q in m['spans']:rows.append(f'{{{q["start"]}u,{q["rawOffset"]}u,{q["length"]}u,"{q["sha256"]}"}},')
rows+=['};','struct OwnerCall470{unsigned instruction,target;size_t displacement;};','static const OwnerCall470 OwnerCalls470[]={']
for q in m['directCalls']:rows.append(f'{{{q["instruction"]}u,{q["target"]}u,{q["displacementOffset"]}u}},')
rows+=['};','struct OwnerGlobal470{unsigned instruction,address;size_t displacement;};','static const OwnerGlobal470 OwnerGlobals470[]={']
for q in m['globalOperands']:rows.append(f'{{{q["instruction"]}u,{q["address"]}u,{q["displacementOffset"]}u}},')
rows+=['};','struct OwnerLiteral470{unsigned instruction,value;size_t displacement;};','static const OwnerLiteral470 OwnerLiterals470[]={']
for q in m['literalPointers']:
 assert q['immediateSize']==4;rows.append(f'{{{q["instruction"]}u,{q["value"]}u,{q["immediateOffset"]}u}},')
q=next(q for q in m['constants'] if q['address']==0x5C6750)
rows+=['};',f'static constexpr size_t CookieRaw470={q["rawOffset"]}u;',f'static const char*CookieHash470="{q["sha256"]}";']
(out/'owner_audit471.h').write_text('\n'.join(rows)+'\n',encoding='utf-8')
# All standard headers stay at global scope; Ogg allocator journal is separate
# from codec/header allocator journal. No public graph is transplanted.
s=(out/'preamble/ogg469_helpers.h').read_text(encoding='utf-8')
s=s[s.index('static void require('):]
(out/'ogg471_helpers.h').write_text('#include "preamble/ogg_audit469.h"\nnamespace Ogg471 {\n'+s+'\n}\n',encoding='utf-8')
s=(r/'Tools/Native/CodecOverlapOracle/codec_genuine_stream_inverse_bridge467.cpp').read_text(encoding='utf-8')
s=s[:s.index('// Compare defined current state')]
s+='''
struct Block471 {ArenaCode arena;BlockLifecycle467 lifecycle;ArenaContext context;
 Block471(const wchar_t*p):arena(p),lifecycle(p,arena){}
};
extern "C" void* owned_block_create471(const wchar_t*p){return new Block471(p);}
extern "C" void owned_block_init471(void*p,vorbis_dsp_state*d,vorbis_block*b){auto&x=*(Block471*)p;x.lifecycle.init(d,b);require(x.context.records.empty(),"decode block init allocates nothing");}
extern "C" void owned_block_clear471(void*p,vorbis_block*b){auto&x=*(Block471*)p;ActiveArena=&x.context;x.lifecycle.clear(b);ActiveArena=nullptr;require(x.context.records.empty(),"unfilled block clear allocates nothing");}
extern "C" void owned_block_destroy471(void*p){delete (Block471*)p;}
'''
(out/'block471_bridge.cpp').write_text(s,encoding='utf-8')
print('PASS actual initialization audit/metadata and embedded block bridge; no execution')
