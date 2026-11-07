"""669 assembler acceptance: rebuild corpus scripts from a label-level form (branch targets -> labels, data -> strings/arrays)
and require byte identity wherever the authored layout is canonical (no duplicate strings, minimal string slots).
Also requires DEBUGMAP.BIN (the debug entry the generator replaces) to reassemble exactly.

Usage: python -I Tools/DebugField/asm_test.py <fresh artifact dir>
"""
import sys, json
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
import sys4codec, sys4asm

root = Path(__file__).resolve().parents[2]
out = Path(sys.argv[1])
out.mkdir(parents=True, exist_ok=False)


def relabel(raw):
    s = sys4codec.decode(raw)
    offs, _ = sys4codec._layout_instructions(s.instructions)
    word_to_index = {(o - sys4codec.HEADER) // 4: i for i, o in enumerate(offs)}
    targets = set()
    for op, args in s.instructions:
        for k in sys4asm.LABEL_SLOTS.get(op, ()):
            t, v = args[k]
            if t == 0 and v in word_to_index:
                targets.add(word_to_index[v])
    a = sys4asm.Assembler(s.fields, s.signature)
    for i, (op, args) in enumerate(s.instructions):
        if i in targets:
            a.label('L%d' % i)
        operands = []
        for k, (t, v) in enumerate(args):
            if k in sys4asm.LABEL_SLOTS.get(op, ()) and t == 0 and v in word_to_index:
                operands.append(sys4asm.label('L%d' % word_to_index[v]))
            elif isinstance(v, tuple):
                item = s.data[v[1]]
                operands.append(sys4asm.string(item[1].decode('cp932')) if item[0] == 's' else ('array', item[1]))
            else:
                operands.append((t, v))
        a.emit(op, *operands)
    return s, a.assemble()


def canonical(s):
    strings = [d[1] for d in s.data if d[0] == 's']
    return len(set(strings)) == len(strings) and all(d[2] == sys4codec.string_slot(d[1]) for d in s.data if d[0] == 's')


stats = dict(identical=0, canonicalMismatch=0, nonCanonical=0, undecodable=0)
mismatches = []
for p in sorted(x for x in (root / 'Doc/Readable_BIN_Files').rglob('*') if x.suffix.lower() == '.bin'):
    raw = p.read_bytes()
    if raw[:4] != b'SYS4':
        continue
    try:
        s, again = relabel(raw)
    except UnicodeDecodeError:
        stats['undecodable'] += 1
        continue
    if again == raw:
        stats['identical'] += 1
    elif canonical(s):
        stats['canonicalMismatch'] += 1
        if len(mismatches) < 20:
            mismatches.append(p.relative_to(root).as_posix())
    else:
        stats['nonCanonical'] += 1
debugmap = (root / 'Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/DEBUGMAP.BIN').read_bytes()
debugmap_ok = relabel(debugmap)[1] == debugmap
status = 'PASS' if stats['canonicalMismatch'] == 0 and debugmap_ok and stats['identical'] > 0 else 'FAIL'
(out / 'asm.json').write_text(json.dumps(dict(status=status, debugmapIdentical=debugmap_ok, **stats, mismatches=mismatches), indent=2), encoding='utf-8')
print(status, 'DEBUGMAP identical' if debugmap_ok else 'DEBUGMAP differs', stats, mismatches[:5])
