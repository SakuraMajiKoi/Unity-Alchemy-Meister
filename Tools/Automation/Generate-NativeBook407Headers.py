"""Reuse pinned owned packet isolation; emit numeric Huffman metadata only."""
from pathlib import Path
import argparse,hashlib,json
root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated'
parser=argparse.ArgumentParser();parser.add_argument('--output-directory',required=True)
output=(root/parser.parse_args().output_directory).resolve()
assert output.is_relative_to((root/'Tools/Artifacts').resolve())
source=root/'Tools/Native/CodecOverlapOracle/codec_packet_oracle.cpp'
prior=json.loads((art/'NativePacket404Acceptance.json').read_text(encoding='utf-8-sig'))
ref=next(r for r in prior['sources'] if r['path']==source.relative_to(root).as_posix())
assert hashlib.sha256(source.read_bytes()).hexdigest().upper()==ref['sha256']
audit=json.loads((art/'NativeBook406Audit/audit.json').read_text(encoding='utf-8-sig'))
assert audit['status']=='PASS_STATIC_CODEBOOK_ENTRY_AUDIT' and audit['instructionCount']==172
for ref in audit['evidence']:
    assert hashlib.sha256((root/ref['path']).read_bytes()).hexdigest().upper()==ref['sha256']
rows=['// Numeric metadata only; no original instructions.',
      'struct BookSpan { unsigned start; size_t raw,length; const char* hash; };','static const BookSpan BookSpans[] = {']
for s in audit['spans']:rows.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows+=['};','struct BookCall { unsigned instruction,target; size_t displacement; };','static const BookCall BookCalls[] = {']
for r in audit['calls']:rows.append(f'{{{r["instruction"]}u,{r["target"]}u,{r["displacementOffset"]}u}},')
rows+=['};']
output.mkdir(parents=True,exist_ok=True)
for name,text in [('book407_packet_helpers.h',source.read_text().split('int wmain(',1)[0]),('book_audit407.h','\n'.join(rows)+'\n')]:
    path=output/name;assert not path.exists();path.write_text(text,encoding='utf-8')
print('PASS: pinned owned packet isolation and numeric Huffman metadata; no execution.')
