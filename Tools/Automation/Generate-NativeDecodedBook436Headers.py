"""Compose pinned owned helper source and numeric book relocations only."""
from pathlib import Path
import argparse,hashlib,json
root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated';ap=argparse.ArgumentParser();ap.add_argument('--output-directory',required=True);out=(root/ap.parse_args().output_directory).resolve();assert out.is_relative_to(root/'Tools/Artifacts')
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def verify(r):assert hashlib.sha256((root/r['path']).read_bytes()).hexdigest().upper()==r['sha256'].upper()
for name,status in [('NativeBookSetup432Acceptance.json','PASS_SCOPED_NATIVE_BOOK_SETUP_ORACLE'),('NativeFloatUnpack434Acceptance.json','PASS_SCOPED_NATIVE_FLOAT_UNPACK_ORACLE')]:
 m=read(art/name);assert m['status']==status
 for section in ('sources','static','reports','regressions','dependencies'):
  for r in m[section]:verify(r)
a=read(art/'NativeDecodedBook435Audit/audit.json');assert a['status']=='PASS_STATIC_NATIVE_DECODED_BOOK_AUDIT' and a['instructionCount']==724
for r in a['evidence']:verify(r)
stack=read(art/'NativeStrided410CompleteAudit/audit.json');book=read(art/'NativeBook406Audit/audit.json')
assert stack['status']=='PASS_STATIC_STRIDED_STACK_AUDIT' and book['instructionCount']==172
for m in (stack,book):
 for r in m['evidence']:verify(r)
spans=a['spans']+[s for s in stack['spans'] if s['start'] in (0x55CA90,0x556EC0)]+[s for s in book['spans'] if s['start']==0x549520];assert len(spans)==5
rows=['// Numeric complete root/unquantize/helper metadata only.','#pragma once','struct RootSpan{unsigned start;size_t raw,length;const char* hash;};','static const RootSpan RootSpans[]={']
for s in spans:rows.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows+=['};','struct RootCall{unsigned instruction,target;size_t displacement;};','static const RootCall RootCalls[]={']
for c in a['directCalls']:rows.append(f'{{{c["instruction"]}u,{c["target"]}u,{c["displacementOffset"]}u}},')
rows+=['};','struct RootRead{unsigned instruction,address;size_t displacement;};','static const RootRead RootReads[]={']
for r in a['globalReads']:rows.append(f'{{{r["instruction"]}u,{r["address"]}u,{r["displacementOffset"]}u}},')
rows+=['};',f'constexpr unsigned RootAuditedInstructions={a["instructionCount"]}u;']
out.mkdir(parents=True,exist_ok=True)
for folder in ('NativeBookSetup432NamedBuild','NativeFloatUnpack434Build'):
 m=read(art/folder/'identity.json')
 for r in m['generatedIncludes']:
  verify(r);p=root/r['path'];destination=out/p.name
  if destination.exists():assert destination.read_bytes()==p.read_bytes()
  else:destination.write_bytes(p.read_bytes())
s=(root/'Tools/Native/CodecOverlapOracle/codec_book_setup_oracle.cpp').read_text(encoding='utf-8');prefix=s.split('static uint32_t reverse(',1)[0];assert 'int wmain' not in prefix
f=(root/'Tools/Native/CodecOverlapOracle/codec_float_unpack_oracle.cpp').read_text(encoding='utf-8');floating=f.split('static void __cdecl unproved_math',1)[1].split('static uint32_t raw(',1)[0];floating='static void __cdecl unproved_math'+floating
for name,text in [('book432_helpers.h',prefix),('float434_helpers.h','#include "float_audit434.h"\nnamespace Float434 {\n'+floating+'}\n'),('root_audit436.h','\n'.join(rows)+'\n')]:
 p=out/name;assert not p.exists();p.write_text(text,encoding='utf-8')
print('PASS: pinned owned book/float helper composition and numeric root metadata; no execution')
