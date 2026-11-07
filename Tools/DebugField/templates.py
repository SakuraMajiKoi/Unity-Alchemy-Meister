"""Authored stage templates for the debug field generator (Doc/DebugFieldGenerator.md, milestone 1).

Every block is located structurally in effective script bytes and copied verbatim; nothing is synthesized:
- STINIT stage block: `eq L0, G[378B], id` + `jcc L0, -1, next` + straight-line body + `jmp end` (181/181 base blocks,
  ops 0x55/0x64/0x192/0x51 only, verified 669B);
- MPINIT map block: `eq L0, G[428E], lab` + `eq L1, G[428F], floor` + `and L2, L0, L1` + `jcc L2, -1, next` + body + `jmp end`;
- STINIT2 catalog row: the consecutive writes of one id's columns (labyrinth 141134+id, floor 14151C+id, name GStr 24B3+id
  and the SELSTAGE-only columns 140D4C/147E94/14CCB4+id).
"""
import sys4codec

STAGE_ID = 0x378B
LABYRINTH, FLOOR = 0x428E, 0x428F
MAP_W, MAP_H = 0x4287, 0x4288
CATALOG_COLUMNS = {0x141134: 'labyrinth', 0x14151C: 'floor', 0x140D4C: 'selstage-a', 0x147E94: 'selstage-b',
                   0x14CCB4: 'selstage-c'}
CATALOG_NAME = 0x24B3
FALL = [0, 0xFFFFFFFF]


def _words(ins):
    pos, w = [], 0
    for op, a in ins:
        pos.append(w)
        w += 1 + 2 * len(a)
    return {p: i for i, p in enumerate(pos)}


def _body(script, start, jcc_index):
    ins = script.instructions
    idx = _words(ins)
    nxt = ins[jcc_index][1][2]
    if ins[jcc_index][1][1] != FALL or nxt[0] != 0 or nxt[1] not in idx:
        raise ValueError('unexpected block guard')
    end = idx[nxt[1]]
    body = ins[start:end]
    if not body or body[-1][0] != 0x8C:
        raise ValueError('block does not end with jmp')
    body = body[:-1]
    bad = sorted({hex(op) for op, _ in body if op not in (0x55, 0x64, 0x192, 0x51)})
    if bad:
        raise ValueError('block is not straight-line data (opcodes %s)' % ', '.join(bad))
    return body


def stage_block(raw, stage_id):
    s = sys4codec.decode(raw)
    ins = s.instructions
    for i, (op, a) in enumerate(ins[:-1]):
        if op == 0x5A and a[1] == [3, STAGE_ID] and a[2] == [0, stage_id] and ins[i + 1][0] == 0xA0:
            return s, _body(s, i + 2, i + 1)
    raise KeyError('stage %d has no STINIT block' % stage_id)


def map_block(raw, labyrinth, floor):
    s = sys4codec.decode(raw)
    ins = s.instructions
    for i in range(len(ins) - 3):
        a, b, c, d = ins[i:i + 4]
        if (a[0] == 0x5A and a[1][1] == [3, LABYRINTH] and a[1][2] == [0, labyrinth]
                and b[0] == 0x5A and b[1][1] == [3, FLOOR] and b[1][2] == [0, floor] and c[0] == 0x56 and d[0] == 0xA0):
            body = _body(s, i + 4, i + 3)
            return s, body
    raise KeyError('labyrinth %d floor %d has no MPINIT block' % (labyrinth, floor))


def map_size(body):
    w = [a[1][1] for op, a in body if op == 0x55 and a[0] == [3, MAP_W] and a[1][0] == 0]
    h = [a[1][1] for op, a in body if op == 0x55 and a[0] == [3, MAP_H] and a[1][0] == 0]
    if len(w) != 1 or len(h) != 1:
        raise ValueError('map block without a single literal size')
    return w[0], h[0]


def catalog_row(raw, stage_id):
    """Literal catalog columns and the name string of one stage id (raw bytes, never decoded for display)."""
    s = sys4codec.decode(raw)
    row, name = {}, None
    for op, a in s.instructions:
        if op == 0x55 and a[0][0] == 3 and a[1][0] == 0:
            for base, label in CATALOG_COLUMNS.items():
                if a[0][1] == base + stage_id:
                    row[label] = a[1][1]
        if op == 0x192 and a[0] == [5, CATALOG_NAME + stage_id] and a[1][0] == 2:
            name = s.data[a[1][1][1]][1]
    if 'labyrinth' not in row or 'floor' not in row:
        raise KeyError('stage %d has no catalog row' % stage_id)
    return row, name


def data_of(script, operand):
    """Payload of a string/array operand of a decoded script: ('s', bytes) or ('a', ints)."""
    item = script.data[operand[1][1]]
    return item[0], item[1]


# HAINIT room decorations (669C): records i = 1..999, columns of stride 1000. SETROOM binds record i to the room containing
# (x, y) when its labyrinth/floor equal G[428E]/G[428F] and its flag conditions hold; DRAWMAP draws picture G[2A4193+i].
HALL_COLUMNS = {0x2A4193: ('picture', 1), 0x2A457B: ('labyrinth', 1), 0x2A4963: ('floor', 1), 0x2A4D4B: ('x', 1),
                0x2A5133: ('y', 1), 0x2A551B: ('requiresFlagSet', 2), 0x2A5CEB: ('requiresFlagUnset', 2)}  # SETROOM 0x167..0x232
HALL_RECORDS = 1000


def _literal_write(op, a):
    if op == 0x55 and a[0][0] == 3 and a[1][0] == 0:
        return a[0][1], a[1][1]
    if op == 0x51 and a[0][0] == 3 and a[1][0] == 0 and a[2][0] == 0:   # authored `sub G[x], 0, n` writes -n
        return a[0][1], (a[1][1] - a[2][1]) & 0xFFFFFFFF
    return None


def hall_records(raws, labyrinth, floor):
    """Records of the given labyrinth/floor across the HAINIT scripts (applied in order, later writes win):
    {index: {(column base, sub): value}}. Every write into the table must be a literal, or the template is refused."""
    table = {}
    for raw in raws:
        s = sys4codec.decode(raw)
        for op, a in s.instructions:
            if not a or a[0][0] != 3:
                continue
            for base, (_, width) in HALL_COLUMNS.items():
                if base <= a[0][1] < base + HALL_RECORDS * width:
                    w = _literal_write(op, a)
                    if w is None:
                        raise ValueError('non-literal HAINIT write at G[%X]' % a[0][1])
                    i, sub = divmod(a[0][1] - base, width)
                    table.setdefault(i, {})[(base, sub)] = w[1]
    return {i: r for i, r in table.items() if r.get((0x2A457B, 0)) == labyrinth and r.get((0x2A4963, 0)) == floor}
