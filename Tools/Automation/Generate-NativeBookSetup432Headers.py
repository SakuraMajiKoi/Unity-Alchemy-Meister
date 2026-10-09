"""Generate numeric relocation metadata and pinned owned isolation helpers."""
from pathlib import Path
import argparse,hashlib,json
root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated'
ap=argparse.ArgumentParser();ap.add_argument('--output-directory',required=True);out=(root/ap.parse_args().output_directory).resolve()
assert out.is_relative_to(root/'Tools/Artifacts')
def verify(ref):
 p=root/ref['path'];assert hashlib.sha256(p.read_bytes()).hexdigest().upper()==ref['sha256'].upper()
prior=json.loads((art/'NativeTruncation425Acceptance.json').read_text(encoding='utf-8-sig'));assert prior['status']=='PASS_SCOPED_NATIVE_TRUNCATION_ORACLE'
for section in ('sources','static','reports','regressions'):
 for ref in prior[section]:verify(ref)
a=json.loads((art/'NativeBookSetup431Audit/audit.json').read_text(encoding='utf-8-sig'));assert a['status']=='PASS_STATIC_NATIVE_BOOK_SETUP_AUDIT' and a['instructionCount']==297
for ref in a['evidence']:verify(ref)
source=(root/'Tools/Native/CodecOverlapOracle/codec_truncation_oracle.cpp').read_text(encoding='utf-8');assert source.count('static uint32_t featureCalls=')==1
helpers=source.split('static uint32_t featureCalls=',1)[0].replace('#include "trunc_audit425.h"','')
lines=['// Numeric metadata only; no proprietary instruction payload.','#pragma once','struct BookSpan{unsigned start;size_t raw,length;const char* hash;};','static const BookSpan BookSpans[]={']
for s in a['spans']+[a['cookieSpan']]:lines.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
lines+=['};','struct BookCall{unsigned instruction,target;size_t displacement;};','static const BookCall BookCalls[]={']
for c in a['directCalls']:lines.append(f'{{{c["instruction"]}u,{c["target"]}u,{c["displacementOffset"]}u}},')
lines+=['};','struct BookRead{unsigned instruction,address;size_t displacement;};','static const BookRead BookReads[]={']
for r in a['globalReads']+[dict(instruction=0x556EAE,address=0x5C6750,displacementOffset=2)]:lines.append(f'{{{r["instruction"]}u,{r["address"]}u,{r["displacementOffset"]}u}},')
s=a['cookieSnapshot'];lines+=['};',f'constexpr BookSpan CookieSnapshot={{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}};']
out.mkdir(parents=True,exist_ok=True)
for name,text in [('trunc425_helpers.h',helpers),('book_audit432.h','\n'.join(lines)+'\n')]:
 p=out/name;assert not p.exists();p.write_text(text,encoding='utf-8')
print('PASS: pinned numeric book metadata and owned utilities generated; no execution')
