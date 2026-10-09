"""Generate numeric fragment metadata and reuse pinned owned trig helpers."""
from pathlib import Path
import argparse, hashlib, json
root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
parser = argparse.ArgumentParser()
parser.add_argument('--output-directory',required=True)
output = (root / parser.parse_args().output_directory).resolve()
assert output.is_relative_to((root / 'Tools/Artifacts').resolve())
source = root / 'Tools/Native/CodecOverlapOracle/codec_trig_oracle.cpp'
prior = json.loads((art / 'NativeTrig393Acceptance.json').read_text(encoding='utf-8-sig'))
ref = next(r for r in prior['sources'] if r['path'] == source.relative_to(root).as_posix())
assert hashlib.sha256(source.read_bytes()).hexdigest().upper() == ref['sha256']
audit = json.loads((art / 'NativeMdctConstruction397IndexedAudit/audit.json').read_text(encoding='utf-8-sig'))
assert audit['status'] == 'PASS_STATIC_CONTROLLED_MDCT_CONSTRUCTION_AUDIT'
for ref in audit['evidence']:
    assert hashlib.sha256((root / ref['path']).read_bytes()).hexdigest().upper() == ref['sha256']
rows = ['// Numeric metadata only; no original payloads.',
        'struct MdctSpan { unsigned start; size_t raw,length; const char* hash; };',
        'static const MdctSpan MdctSpans[] = {']
for s in audit['spans']:
    rows.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows += ['};','static const MdctSpan MdctSnapshots[] = {']
for s in audit['snapshots']:
    rows.append(f'{{{s["start"]}u,{s["rawOffset"]}u,{s["length"]}u,"{s["sha256"]}"}},')
rows += ['};','struct MdctOperand { unsigned instruction,target; size_t displacement; };']
for name,key,target in [('MdctReads','reads','address'),('MdctCalls','calls','target'),('MdctExits','exits','target')]:
    rows.append(f'static const MdctOperand {name}[] = {{')
    for r in audit[key]:
        rows.append(f'{{{r["instruction"]}u,{r[target]}u,{r["displacementOffset"]}u}},')
    rows.append('};')
output.mkdir(parents=True,exist_ok=True)
for name,text in [('mdct398_trig_helpers.h',source.read_text(encoding='utf-8').split('int wmain(',1)[0]),
                  ('mdct_audit398.h','\n'.join(rows)+'\n')]:
    path = output / name
    assert not path.exists()
    path.write_text(text,encoding='utf-8')
print('PASS: pinned owned helpers and numeric MDCT fragment metadata; no execution.')
