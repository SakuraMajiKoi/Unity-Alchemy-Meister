"""Pinned outer header fragments and genuine shared decoder composition."""
from pathlib import Path
import argparse,hashlib,json,subprocess,sys
r=Path.cwd().resolve();a=r/'Tools/Artifacts/CombatC3Animated'
p=argparse.ArgumentParser();p.add_argument('--output-directory',required=True);out=(r/p.parse_args().output_directory).resolve()
assert out.is_relative_to(r/'Tools/Artifacts') and not out.exists()
def verify(q):assert hashlib.sha256((r/q['path']).read_bytes()).hexdigest().upper()==q['sha256'].upper()
m=json.loads((a/'NativeSharedDecoder464Acceptance.json').read_text(encoding='utf-8-sig'));assert m['status']=='PASS_SCOPED_NATIVE_SHARED_DECODER_ORACLE'
for key in ('sources','static','reports','regressions','dependencies'):
    for q in m.get(key,[]):verify(q)
subprocess.run([sys.executable,str(r/'Tools/Automation/Generate-NativeSharedDecoder464Headers.py'),'--output-directory',str(out)],check=True)
s=(r/'Tools/Native/CodecOverlapOracle/codec_shared_decoder_oracle464.cpp').read_text(encoding='utf-8').split('int wmain(',1)[0]
(out/'shared464_helpers.h').write_text(s,encoding='utf-8')
m=json.loads((a/'NativeOuterHeader465TypedAudit/audit.json').read_text(encoding='utf-8-sig'));assert m['status']=='PASS_STATIC_NATIVE_OUTER_HEADER_AUDIT' and m['instructionCount']==382
for q in m['evidence']:verify(q)
rows=['#pragma once','struct OuterSpan465{unsigned start;size_t raw,length;const char*hash;};','static const OuterSpan465 OuterSpans465[]={']
for q in m['spans']:rows.append(f'{{{q["start"]}u,{q["rawOffset"]}u,{q["length"]}u,"{q["sha256"]}"}},')
rows+=['};','struct OuterCall465{unsigned instruction,target;size_t displacement;};','static const OuterCall465 OuterCalls465[]={']
for q in m['directCalls']:rows.append(f'{{{q["instruction"]}u,{q["target"]}u,{q["displacementOffset"]}u}},')
rows+=['};','struct OuterGlobal465{unsigned instruction,address;size_t displacement;};','static const OuterGlobal465 OuterGlobals465[]={']
for q in m['globalOperands']:rows.append(f'{{{q["instruction"]}u,{q["address"]}u,{q["displacementOffset"]}u}},')
rows+=['};'];(out/'outer_header_audit465.h').write_text('\n'.join(rows)+'\n',encoding='utf-8')
print('PASS frozen shared ownership and numeric outer headers composed; no execution')
