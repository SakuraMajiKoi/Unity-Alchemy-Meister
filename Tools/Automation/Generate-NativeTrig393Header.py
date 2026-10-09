"""Emit only numeric audit metadata, never proprietary code/data payloads."""
import argparse
import hashlib
import json
from pathlib import Path

root = Path.cwd()
parser = argparse.ArgumentParser()
parser.add_argument('--output', required=True)
output = (root / parser.parse_args().output).resolve()
assert output.is_relative_to((root / 'Tools/Artifacts').resolve()) and not output.exists()
audit = json.loads((root / 'Tools/Artifacts/CombatC3Animated/NativeSseTrig392FloatPiAudit/audit.json').read_text(encoding='utf-8-sig'))
assert audit['status'] == 'PASS_SCOPED_STATIC_SSE_TRIG_DOMAIN_AUDIT' and audit['instructionCount'] == 201
for ref in audit['evidence']:
    assert hashlib.sha256((root / ref['path']).read_bytes()).hexdigest().upper() == ref['sha256']
rows = ['// Owned numeric span/operand metadata; no original code/table bytes.',
        'struct TrigSpan { unsigned start; size_t raw,length; const char* hash; };',
        'static const TrigSpan TrigSpans[] = {']
for span in audit['spans']:
    rows.append(f'{{{span["start"]}u,{span["rawOffset"]}u,{span["length"]}u,"{span["sha256"]}"}},')
rows += ['};', 'struct TrigSnapshot { unsigned start; size_t raw,length; const char* hash; };',
         'static const TrigSnapshot TrigSnapshots[] = {']
for snapshot in audit['snapshots']:
    rows.append(f'{{{snapshot["start"]}u,{snapshot["rawOffset"]}u,{snapshot["length"]}u,"{snapshot["sha256"]}"}},')
rows += ['};', 'struct TrigRead { unsigned instruction,address; size_t displacement; };',
         'static const TrigRead TrigReads[] = {']
for read in audit['dataRelocations']:
    rows.append(f'{{{read["instruction"]}u,{read["address"]}u,{read["displacementOffset"]}u}},')
rows += ['};', 'struct TrigExit { unsigned instruction,target; size_t displacement; };',
         'static const TrigExit TrigExits[] = {']
for exit in audit['externalExits']:
    rows.append(f'{{{exit["source"]}u,{exit["target"]}u,{exit["relativeOperandOffset"]}u}},')
pi = audit['fixturePi']
rows += ['};', f'static const size_t FixturePiRaw={pi["rawOffset"]}u;',
         f'static const char* FixturePiHash="{pi["sha256"]}";']
output.parent.mkdir(parents=True, exist_ok=True)
output.write_text('\n'.join(rows)+'\n', encoding='utf-8')
print('PASS: numeric trig span/hash/operand metadata generated; no original execution.')
