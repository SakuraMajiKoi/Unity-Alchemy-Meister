"""Numeric packet metadata and pinned owned floating-context helpers only."""
from pathlib import Path
import argparse,hashlib,json
root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated'
parser=argparse.ArgumentParser();parser.add_argument('--output-directory',required=True)
output=(root/parser.parse_args().output_directory).resolve()
assert output.is_relative_to((root/'Tools/Artifacts').resolve())
source=root/'Tools/Native/CodecOverlapOracle/codec_trig_oracle.cpp'
prior=json.loads((art/'NativeTrig393Acceptance.json').read_text(encoding='utf-8-sig'))
ref=next(r for r in prior['sources'] if r['path']==source.relative_to(root).as_posix())
assert hashlib.sha256(source.read_bytes()).hexdigest().upper()==ref['sha256']
audit=json.loads((art/'NativePacket403Audit/audit.json').read_text(encoding='utf-8-sig'))
assert audit['status']=='PASS_STATIC_PACKET_INTEGER_AUDIT' and audit['instructionCount']==170
for ref in audit['evidence']:
    assert hashlib.sha256((root/ref['path']).read_bytes()).hexdigest().upper()==ref['sha256']
rows=['// Numeric metadata only; no original instructions/table payloads.',
      'struct PacketSpan { unsigned start; size_t raw,length; const char* hash; };',
      'static const PacketSpan PacketSpans[] = {']
for s in audit['spans']:
    rows.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
s=audit['snapshot']
rows+=['};',f'static const size_t PacketLookupRaw={s["rawOffset"]}u;',f'static const char* PacketLookupHash="{s["sha256"]}";',
       'struct PacketRead { unsigned instruction; size_t displacement; };','static const PacketRead PacketReads[] = {']
for r in audit['reads']:rows.append(f'{{{r["instruction"]}u,{r["displacementOffset"]}u}},')
rows+=['};']
output.mkdir(parents=True,exist_ok=True)
for name,text in [('packet404_helpers.h',source.read_text().split('int wmain(',1)[0]),('packet_audit404.h','\n'.join(rows)+'\n')]:
    path=output/name;assert not path.exists();path.write_text(text,encoding='utf-8')
print('PASS: pinned owned helpers and numeric packet metadata; no execution.')
