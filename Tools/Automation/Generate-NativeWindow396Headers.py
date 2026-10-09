"""Generate owned helper reuse and numeric constructor metadata only."""
import argparse
import hashlib
import json
from pathlib import Path

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
parser = argparse.ArgumentParser()
parser.add_argument('--output-directory', required=True)
output = (root / parser.parse_args().output_directory).resolve()
assert output.is_relative_to((root / 'Tools/Artifacts').resolve())
helpers = output / 'window396_trig_helpers.h'
metadata = output / 'window_audit396.h'
assert not helpers.exists() and not metadata.exists()
prior = json.loads((art / 'NativeTrig393Acceptance.json').read_text(encoding='utf-8-sig'))
source = root / 'Tools/Native/CodecOverlapOracle/codec_trig_oracle.cpp'
source_ref = next(ref for ref in prior['sources'] if ref['path'] == source.relative_to(root).as_posix())
assert hashlib.sha256(source.read_bytes()).hexdigest().upper() == source_ref['sha256']
owned_helpers = source.read_text(encoding='utf-8').split('int wmain(', 1)[0]
assert 'struct TrigCode' in owned_helpers and 'static double original_trig' in owned_helpers
audit = json.loads((art / 'NativeWindowConstruction395Audit/audit.json').read_text(encoding='utf-8-sig'))
assert audit['status'] == 'PASS_STATIC_WINDOW_CONSTRUCTION_DEPENDENCIES'
assert audit['instructionCount'] == 60 and audit['span']['length'] == 148
for ref in audit['evidence']:
    assert hashlib.sha256((root / ref['path']).read_bytes()).hexdigest().upper() == ref['sha256']
span = audit['span']
rows = ['// Numeric metadata only; no original code/constant payloads.',
        f'static const unsigned WindowStart={span["start"]}u;',
        f'static const size_t WindowRaw={span["rawOffset"]}u,WindowLength={span["length"]}u;',
        f'static const char* WindowHash="{span["sha256"]}";',
        'struct WindowConstant { unsigned address; size_t raw; const char* hash; };',
        'static const WindowConstant WindowConstants[] = {']
for constant in audit['constants']:
    rows.append(f'{{{constant["address"]}u,{constant["rawOffset"]}u,"{constant["sha256"]}"}},')
rows += ['};', 'struct WindowRead { unsigned instruction,address; size_t displacement; };',
         'static const WindowRead WindowReads[] = {']
for read in audit['constantReads']:
    rows.append(f'{{{read["instruction"]}u,{read["address"]}u,{read["displacementOffset"]}u}},')
rows += ['};', 'struct WindowCall { unsigned instruction,target; size_t displacement; };',
         'static const WindowCall WindowCalls[] = {']
for call in audit['calls']:
    rows.append(f'{{{call["instruction"]}u,{call["target"]}u,{call["displacementOffset"]}u}},')
rows += ['};']
output.mkdir(parents=True, exist_ok=True)
# Derived content is our owned isolation implementation, never proprietary decompilation.
helpers.write_text(owned_helpers, encoding='utf-8')
metadata.write_text('\n'.join(rows)+'\n', encoding='utf-8')
print('PASS: pinned owned helper reuse and numeric window metadata; no execution.')
