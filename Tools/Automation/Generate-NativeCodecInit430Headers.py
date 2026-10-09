"""Generate constructor metadata and pinned owned isolation utilities only."""
from pathlib import Path
import argparse,hashlib,json
root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated'
parser=argparse.ArgumentParser();parser.add_argument('--output-directory',required=True)
out=(root/parser.parse_args().output_directory).resolve()
assert out.is_relative_to((root/'Tools/Artifacts').resolve())
def verify(ref):
    p=root/ref['path'];assert p.is_file() and hashlib.sha256(p.read_bytes()).hexdigest().upper()==ref['sha256'].upper()
prior=json.loads((art/'NativeTruncation425Acceptance.json').read_text(encoding='utf-8-sig'))
assert prior['status']=='PASS_SCOPED_NATIVE_TRUNCATION_ORACLE'
for section in ('sources','static','reports','regressions'):
    for ref in prior[section]:verify(ref)
audit=json.loads((art/'NativeCodecInit429Audit/audit.json').read_text(encoding='utf-8-sig'))
assert audit['status']=='PASS_STATIC_NATIVE_CODEC_INIT_AUDIT' and audit['instructionCount']==92
assert len(audit['spans'])==5 and len(audit['directCalls'])==5 and len(audit['globalReads'])==len(audit['constants'])==1
for ref in audit['evidence']:verify(ref)
source=(root/'Tools/Native/CodecOverlapOracle/codec_truncation_oracle.cpp').read_text(encoding='utf-8')
marker='static uint32_t featureCalls='
assert source.count(marker)==1
utilities=source.split(marker,1)[0].replace('#include "trunc_audit425.h"','')
rows=['// Numeric constructor evidence only; no original instruction payload.','#pragma once',
      'struct InitSpan { unsigned start; size_t raw,length; const char* hash; };','static const InitSpan InitSpans[] = {']
for s in audit['spans']:rows.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows+=['};','struct InitCall { unsigned instruction,target; size_t displacement; };','static const InitCall InitCalls[] = {']
for c in audit['directCalls']:rows.append(f'{{{c["instruction"]}u,{c["target"]}u,{c["displacementOffset"]}u}},')
rows+=['};','struct InitRead { unsigned instruction,address; size_t displacement; };','static const InitRead InitReads[] = {']
for r in audit['globalReads']:rows.append(f'{{{r["instruction"]}u,{r["address"]}u,{r["displacementOffset"]}u}},')
rows+=['};','struct InitSnapshot { unsigned address; size_t raw,length; const char* hash; };']
s=audit['constants'][0];rows.append(f'constexpr InitSnapshot InitConstant={{{s["address"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}};')
out.mkdir(parents=True,exist_ok=True)
for name,text in (('trunc425_helpers.h',utilities),('init_audit430.h','\n'.join(rows)+'\n')):
    p=out/name;assert not p.exists();p.write_text(text,encoding='utf-8')
print('PASS: owned SHA/page utilities and numeric constructor metadata generated; no execution.')
