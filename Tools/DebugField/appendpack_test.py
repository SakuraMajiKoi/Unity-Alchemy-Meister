"""669 append packer acceptance, part 1 (Python): read the shipped APPEND01..03.AAI read-only and write a synthetic
namespace-100 layer into a fresh artifact directory for the port's C# reader (probe mode --appendpack669, part 2).

Usage: python -I Tools/DebugField/appendpack_test.py <fresh artifact dir>
"""
import sys, json, hashlib
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
import appendpack

root = Path(__file__).resolve().parents[2]
out = Path(sys.argv[1])
out.mkdir(parents=True, exist_ok=False)
checks = []


def check(ok, name):
    checks.append(name)
    if not ok:
        raise SystemExit('FAIL ' + name)


shipped = {}
for n in (1, 2, 3):
    aai = (root / 'Ported Game/Original Game' / ('APPEND%02d.AAI' % n)).read_bytes()
    ns, archives, rows = appendpack.read(aai)
    alf = root / 'Ported Game/Original Game' / archives[0]
    check(ns == n and archives == ['APPEND%02d.ALF' % n], 'shipped APPEND%02d namespace/archive' % n)
    check(all(r[0].upper().startswith('$%d$' % n) and r[1] == 0 for r in rows), 'shipped APPEND%02d prefixes and archive index' % n)
    # Entry field 0x44 is not the table position (APPEND01 restarts it at entry 71); its native meaning is unknown and the port
    # does not read it. Namespaced IDs use the table position (Sys4AppendMount.EntryAt).
    check(all(r[3] + r[4] <= alf.stat().st_size for r in rows), 'shipped APPEND%02d ranges inside archive' % n)
    shipped[n] = len(rows)
check(shipped == {1: 961, 2: 362, 3: 1239}, 'entry counts match the ModSystem inventory (961/362/1239)')

entries = [('$100$AUTORUN.BIN', b'SYS4-placeholder-0'), ('$100$DATA.BIN', bytes(range(256)) * 3), ('$100$EMPTY.BIN', b'')]
aai, alf = appendpack.pack(100, 'APPEND100.ALF', entries, title=b'DebugField669')
layer = out / 'Append' / 'DebugField669'
layer.mkdir(parents=True)
(layer / 'APPEND100.AAI').write_bytes(aai)
(layer / 'APPEND100.ALF').write_bytes(alf)
(layer / 'info.ini').write_text('[Info]\nName = Debug field generator test layer\nGames = Kamidori\n', encoding='ascii')
ns, archives, rows = appendpack.read(aai)
check(ns == 100 and archives == ['APPEND100.ALF'] and [r[0] for r in rows] == [e[0] for e in entries], 'python reader inverse')
check(all(alf[r[3]:r[3] + r[4]] == e[1] for r, e in zip(rows, entries)), 'entry bytes at their ranges')
for bad in ((0, entries), (128, entries), (100, [('NOPREFIX.BIN', b'')]), (100, [('$100$A.BIN', b''), ('$100$a.bin', b'')])):
    try:
        appendpack.pack(bad[0], 'X.ALF', bad[1])
        check(False, 'refusal %r' % (bad[0],))
    except ValueError:
        checks.append('refused %r' % (bad[0],))
expected = [dict(name=e[0], id=(100 << 24) | k, sha256=hashlib.sha256(e[1]).hexdigest()) for k, e in enumerate(entries)]
(out / 'expected.json').write_text(json.dumps(dict(layer=str(layer), namespace=100, entries=expected), indent=2), encoding='utf-8')
(out / 'appendpack-python.json').write_text(json.dumps(dict(status='PASS', checks=checks, shipped=shipped), indent=2), encoding='utf-8')
print('PASS', len(checks), 'checks; shipped', shipped)
