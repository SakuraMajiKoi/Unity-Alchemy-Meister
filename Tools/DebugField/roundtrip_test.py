"""669 codec acceptance: decode and re-encode every SYS4 .BIN copy in Doc/Readable_BIN_Files (read-only) and require identical bytes.

Usage: python -I Tools/DebugField/roundtrip_test.py <fresh artifact dir>
Writes roundtrip.json (counts, failures with first differing offset). Never writes next to the inputs.
"""
import sys, json, hashlib
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
import sys4codec

root = Path(__file__).resolve().parents[2]
out = Path(sys.argv[1])
out.mkdir(parents=True, exist_ok=False)
inputs = sorted(p for p in (root / 'Doc/Readable_BIN_Files').rglob('*') if p.suffix.lower() == '.bin')
ok, failures, skipped = 0, [], []
slot_stats = {'minimal': 0, 'larger': 0}
slot_examples = []
for p in inputs:
    raw = p.read_bytes()
    if raw[:4] != b'SYS4':
        skipped.append(p.relative_to(root).as_posix())
        continue
    try:
        again = sys4codec.encode(sys4codec.decode(raw))
    except Exception as e:  # report, never hide
        failures.append(dict(path=p.relative_to(root).as_posix(), error=repr(e)))
        continue
    for item in sys4codec.decode(raw).data:  # authored slot vs the minimal generated slot (informational)
        if item[0] == 's':
            try:
                rule = sys4codec.string_slot(item[1])
            except UnicodeDecodeError:
                rule = None
            slot_stats['minimal' if rule == item[2] else 'larger'] += 1
            if rule != item[2] and len(slot_examples) < 20:
                slot_examples.append(dict(path=p.name, length=len(item[1]), slot=item[2], rule=rule))
    if again == raw:
        ok += 1
    else:
        first = next((i for i in range(min(len(raw), len(again))) if raw[i] != again[i]), min(len(raw), len(again)))
        failures.append(dict(path=p.relative_to(root).as_posix(), sizes=[len(raw), len(again)], firstDiff=hex(first)))
result = dict(status='PASS' if not failures and ok else 'FAIL', identical=ok, failures=len(failures), skippedNonSys4=len(skipped),
              catalogSha256=hashlib.sha256((Path(sys4codec.__file__).with_name('sys4-opcode-catalog.json')).read_bytes()).hexdigest(),
              failureDetails=failures[:200], stringSlotRule=slot_stats, stringSlotExceptions=slot_examples)
(out / 'roundtrip.json').write_text(json.dumps(result, indent=2), encoding='utf-8')
print(result['status'], 'identical', ok, 'failures', len(failures), 'skipped', len(skipped), 'string slots', slot_stats)
for e in slot_examples[:6]:
    print('  slot', e)
for f in failures[:8]:
    print(' ', f)
