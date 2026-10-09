"""Generate numeric strided metadata and reuse pinned owned book isolation."""
from pathlib import Path
import argparse, hashlib, json
root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated'
parser=argparse.ArgumentParser();parser.add_argument('--output-directory',required=True)
output=(root/parser.parse_args().output_directory).resolve()
assert output.is_relative_to((root/'Tools/Artifacts').resolve())
source=root/'Tools/Native/CodecOverlapOracle/codec_book_oracle.cpp'
prior=json.loads((art/'NativeBook407Acceptance.json').read_text(encoding='utf-8-sig'))
ref=next(r for r in prior['sources'] if r['path']==source.relative_to(root).as_posix())
assert hashlib.sha256(source.read_bytes()).hexdigest().upper()==ref['sha256']
audit=json.loads((art/'NativeStrided410CompleteAudit/audit.json').read_text(encoding='utf-8-sig'))
assert audit['status']=='PASS_STATIC_STRIDED_STACK_AUDIT' and audit['instructionCount']==267
for ref in audit['evidence']:
    assert hashlib.sha256((root/ref['path']).read_bytes()).hexdigest().upper()==ref['sha256']
rows=['// Numeric metadata only; no original instructions.',
      'struct StridedSpan { unsigned start; size_t raw,length; const char* hash; };','static const StridedSpan StridedSpans[] = {']
for s in audit['spans']:rows.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows+=['};','struct StridedCall { unsigned instruction,target; size_t displacement; };','static const StridedCall StridedCalls[] = {']
for r in audit['calls']+audit['externalBranches']:rows.append(f'{{{r["instruction"]}u,{r["target"]}u,{r["displacementOffset"]}u}},')
rows+=['};','struct StridedRead { unsigned instruction; size_t displacement; };','static const StridedRead StridedReads[] = {']
for r in audit['reads']:rows.append(f'{{{r["instruction"]}u,{r["displacementOffset"]}u}},')
s=audit['cookie'];rows+=['};',f'static const size_t CookieRaw={s["rawOffset"]}u;',f'static const char* CookieHash="{s["sha256"]}";']
output.mkdir(parents=True,exist_ok=True)
for name,text in [('strided411_book_helpers.h',source.read_text().split('int wmain(',1)[0]),('strided_audit411.h','\n'.join(rows)+'\n')]:
    path=output/name;assert not path.exists();path.write_text(text,encoding='utf-8')
print('PASS: pinned book isolation and numeric strided/stack/security metadata; no execution.')
