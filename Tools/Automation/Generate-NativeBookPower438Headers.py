"""Pin native math metadata and owned isolation source; no native payload."""
from pathlib import Path
import argparse,json,hashlib
root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated';ap=argparse.ArgumentParser();ap.add_argument('--output-directory',required=True);out=(root/ap.parse_args().output_directory).resolve();assert out.is_relative_to(root/'Tools/Artifacts')
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def verify(r):assert hashlib.sha256((root/r['path']).read_bytes()).hexdigest().upper()==r['sha256'].upper()
for name,status in [('NativeFloatUnpack434Acceptance.json','PASS_SCOPED_NATIVE_FLOAT_UNPACK_ORACLE'),('NativeTruncation425Acceptance.json','PASS_SCOPED_NATIVE_TRUNCATION_ORACLE')]:
 a=read(art/name);assert a['status']==status
 for key in ('sources','static','reports','regressions','dependencies'):
  for r in a[key]:verify(r)
a=read(art/'NativeBookPower437CorrectedAudit/audit.json');assert a['status']=='PASS_STATIC_NATIVE_BOOK_POWER_AUDIT' and a['instructionCount']==1118
for r in a['evidence']:verify(r)
out.mkdir(parents=True,exist_ok=True)
for folder in ('NativeFloatUnpack434Build','NativeTruncation425SchemaBuild'):
 m=read(art/folder/'identity.json')
 for r in m.get('generatedIncludes',[]):
  verify(r);p=root/r['path'];target=out/p.name
  if target.exists():assert target.read_bytes()==p.read_bytes()
  else:target.write_bytes(p.read_bytes())
#425 build schemas may call their generated numeric header a source pin.
if not (out/'trunc_audit425.h').exists():
 p=art/'NativeTruncation425SchemaBuild/x86/trunc_audit425.h';m=read(art/'NativeTruncation425SchemaBuild/identity.json');assert any(r['path']==p.relative_to(root).as_posix() and hashlib.sha256(p.read_bytes()).hexdigest().upper()==r['sha256'] for values in m.values() if isinstance(values,list) for r in values if isinstance(r,dict) and 'path' in r and 'sha256' in r);(out/p.name).write_bytes(p.read_bytes())
f=(root/'Tools/Native/CodecOverlapOracle/codec_float_unpack_oracle.cpp').read_text(encoding='utf-8');f='static void __cdecl unproved_math'+f.split('static void __cdecl unproved_math',1)[1].split('static uint32_t raw(',1)[0]
t=(root/'Tools/Native/CodecOverlapOracle/codec_truncation_oracle.cpp').read_text(encoding='utf-8');t='static uint32_t featureCalls='+t.split('static uint32_t featureCalls=',1)[1].split('static int native_convert(',1)[0]
rows=['// Numeric complete math metadata only.','#pragma once','struct MathSpan{unsigned start;size_t raw,length;const char*hash;};','static const MathSpan MathSpans[]={']
for s in a['spans']:rows.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows+=['};','struct MathTransfer{unsigned instruction,target;size_t displacement,width,size;};','static const MathTransfer MathCalls[]={']
for c in a['directCalls']:rows.append(f'{{{c["instruction"]}u,{c["target"]}u,{c["displacementOffset"]}u,{c["displacementSize"]}u,{c["size"]}u}},')
rows+=['};','static const MathTransfer MathBranches[]={']
for c in a['branches']:rows.append(f'{{{c["instruction"]}u,{c["target"]}u,{c["displacementOffset"]}u,{c["displacementSize"]}u,{c["size"]}u}},')
rows+=['};','struct MathRead{unsigned instruction,address;size_t displacement,size;};','static const MathRead MathReads[]={']
for r in a['globalReads']:rows.append(f'{{{r["instruction"]}u,{r["address"]}u,{r["displacementOffset"]}u,{r["size"]}u}},')
rows+=['};','static const MathRead MathAnchors[]={']
for r in a['opaqueAnchors']:rows.append(f'{{{r["instruction"]}u,{r["address"]}u,{r["displacementOffset"]}u,0u}},')
rows+=['};','static const MathSpan MathConstants[]={']
for s in a['constants']:rows.append(f'{{{s["address"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows+=['};']
for name,text in [('float434_math_helpers.h','#include "float_audit434.h"\nnamespace Float434 {\n'+f+'}\n'),('trunc425_math_helpers.h','#include "trunc_audit425.h"\nnamespace Trunc425 {\n'+t+'}\n'),('math_audit438.h','\n'.join(rows)+'\n')]:
 p=out/name;assert not p.exists();p.write_text(text,encoding='utf-8')
print('PASS: pinned numeric math metadata and owned helper composition; no execution')
