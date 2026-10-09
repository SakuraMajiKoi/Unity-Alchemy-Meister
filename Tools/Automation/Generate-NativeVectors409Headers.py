"""Reuse owned reviewed book isolation; generate numeric vector relocation metadata."""
from pathlib import Path
import argparse
import hashlib
import json
root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
parser = argparse.ArgumentParser()
parser.add_argument('--output-directory', required=True)
output = (root / parser.parse_args().output_directory).resolve()
assert output.is_relative_to((root / 'Tools/Artifacts').resolve())
source = root / 'Tools/Native/CodecOverlapOracle/codec_book_oracle.cpp'
prior = json.loads((art / 'NativeBook407Acceptance.json').read_text(encoding='utf-8-sig'))
ref = next(r for r in prior['sources'] if r['path'] == source.relative_to(root).as_posix())
assert hashlib.sha256(source.read_bytes()).hexdigest().upper() == ref['sha256']
audit = json.loads((art / 'NativeVectors408BoundedAudit/audit.json').read_text(encoding='utf-8-sig'))
assert audit['status'] == 'PASS_STATIC_CODEBOOK_VECTOR_AUDIT' and audit['instructionCount'] == 282
for ref in audit['evidence']:
    assert hashlib.sha256((root / ref['path']).read_bytes()).hexdigest().upper() == ref['sha256']
rows = ['// Numeric metadata only; no original instructions.',
        'struct VectorSpan { unsigned start; size_t raw,length; const char* hash; };',
        'static const VectorSpan VectorSpans[] = {']
for s in audit['spans']:
    rows.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows += ['};', 'struct VectorCall { unsigned instruction,target; size_t displacement; };',
         'static const VectorCall VectorCalls[] = {']
for r in audit['calls']:
    rows.append(f'{{{r["instruction"]}u,{r["target"]}u,{r["displacementOffset"]}u}},')
rows += ['};']
t = audit['jumpTable']
rows += [f'static const size_t VectorJumpRaw={t["rawOffset"]}u;',
         f'static const char* VectorJumpHash="{t["sha256"]}";',
         'static const unsigned VectorJumpTargets[] = {' + ','.join(f'{v}u' for v in t['targets']) + '};',
         f'static const size_t VectorJumpOperand={audit["jumpRelocations"][0]["instruction"] - 0x5513E0 + audit["jumpRelocations"][0]["displacementOffset"]}u;']
output.mkdir(parents=True, exist_ok=True)
for name, text in [('vector409_book_helpers.h', source.read_text().split('int wmain(', 1)[0]),
                   ('vector_audit409.h', '\n'.join(rows)+'\n')]:
    path = output / name
    assert not path.exists()
    path.write_text(text, encoding='utf-8')
print('PASS: pinned owned book helpers and numeric vector metadata; no execution.')
