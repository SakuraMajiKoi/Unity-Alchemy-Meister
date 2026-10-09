"""Generate numeric float-unpack metadata; no proprietary code payload."""
from pathlib import Path
import argparse,hashlib,json
root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated';ap=argparse.ArgumentParser();ap.add_argument('--output-directory',required=True);out=(root/ap.parse_args().output_directory).resolve();assert out.is_relative_to(root/'Tools/Artifacts')
def verify(ref):assert hashlib.sha256((root/ref['path']).read_bytes()).hexdigest().upper()==ref['sha256'].upper()
p=art/'NativeTruncation425Acceptance.json';m=json.loads(p.read_text(encoding='utf-8-sig'));assert m['status']=='PASS_SCOPED_NATIVE_TRUNCATION_ORACLE'
for section in ('sources','static','reports','regressions'):
 for ref in m[section]:verify(ref)
a=json.loads((art/'NativeFloatUnpack433Audit/audit.json').read_text(encoding='utf-8-sig'));assert a['status']=='PASS_STATIC_NATIVE_FLOAT_UNPACK_AUDIT'
for ref in a['evidence']:verify(ref)
source=(root/'Tools/Native/CodecOverlapOracle/codec_truncation_oracle.cpp').read_text(encoding='utf-8');assert source.count('static uint32_t featureCalls=')==1
helpers=source.split('static uint32_t featureCalls=',1)[0].replace('#include "trunc_audit425.h"','')
rows=['// Numeric addresses/identities only.','#pragma once','struct FloatSpan{unsigned start;size_t raw,length;const char* hash;};','static const FloatSpan FloatSpans[]={']
for s in a['spans']:rows.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows+=['};','struct FloatCall{unsigned instruction,target;size_t displacement;};','static const FloatCall FloatCalls[]={']
for c in a['directCalls']:rows.append(f'{{{c["instruction"]}u,{c["target"]}u,{c["displacementOffset"]}u}},')
rows+=['};','struct FloatRead{unsigned instruction,address;size_t displacement;};','static const FloatRead FloatReads[]={']
for r in a['globalReads']:rows.append(f'{{{r["instruction"]}u,{r["address"]}u,{r["displacementOffset"]}u}},')
rows+=['};','static const FloatSpan FloatConstants[]={']
for s in a['constants']:rows.append(f'{{{s["address"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows+=['};',f'constexpr unsigned FloatAuditedInstructions={a["instructionCount"]}u;']
out.mkdir(parents=True,exist_ok=True)
for name,text in [('trunc425_helpers.h',helpers),('float_audit434.h','\n'.join(rows)+'\n')]:
 p=out/name;assert not p.exists();p.write_text(text,encoding='utf-8')
print('PASS: pinned numeric unpack/CRT metadata generated; no execution')
