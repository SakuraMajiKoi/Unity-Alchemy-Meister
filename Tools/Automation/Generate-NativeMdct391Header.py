"""Generate numeric audit metadata only, never original code/table bytes."""
import argparse
import hashlib
import json
from pathlib import Path

root = Path.cwd()
parser = argparse.ArgumentParser()
parser.add_argument('--output', required=True)
args = parser.parse_args()
output = (root / args.output).resolve()
assert output.is_relative_to((root / 'Tools/Artifacts').resolve()) and not output.exists()
path = root / 'Tools/Artifacts/CombatC3Animated/NativeMdct390ExplicitSnapshotAudit/audit.json'
audit = json.loads(path.read_text(encoding='utf-8-sig'))
assert audit['status'] == 'PASS_SCOPED_STATIC_MDCT_CLOSURE'
assert audit['instructionCount'] == 1062 and audit['rawByteCoverage'] == 2810
for ref in audit['evidence']:
    assert hashlib.sha256((root / ref['path']).read_bytes()).hexdigest().upper() == ref['sha256']
rows = ['// Owned numeric metadata from the complete static audit; no executable bytes.',
        'struct AuditedSpan { unsigned start; size_t raw,length; const char* hash; };',
        'static const AuditedSpan MdctSpans[] = {']
for span in audit['spans']:
    rows.append(f'{{{span["start"]}u,{span["rawOffset"]}u,{span["length"]}u,"{span["sha256"]}"}},')
rows += ['};', 'struct AuditedConstant { unsigned address; size_t raw; const char* hash; };',
         'static const AuditedConstant MdctConstants[] = {']
for constant in audit['constants']:
    rows.append(f'{{{constant["address"]}u,{constant["rawOffset"]}u,"{constant["sha256"]}"}},')
rows += ['};', 'struct AuditedRead { unsigned instruction,address; size_t displacement; };',
         'static const AuditedRead MdctReads[] = {']
for read in audit['constantReads']:
    rows.append(f'{{{read["instruction"]}u,{read["address"]}u,{read["displacementOffset"]}u}},')
rows += ['};']
output.parent.mkdir(parents=True, exist_ok=True)
output.write_text('\n'.join(rows)+'\n', encoding='utf-8')
print('PASS: generated numeric span/hash/operand metadata only; no original execution.')
