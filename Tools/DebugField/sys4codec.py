"""SYS4 script codec for the debug field generator (669).

Format (as read by Ported Game/Assets/Scripts/Sys4ScriptParser.cs):
- 0x3C-byte header: 8-byte signature ("SYS4" + version digits), 13 little-endian u32 fields:
  F00..F05 local bank sizes, F06 = 0x1C, then three footer tables (length, word offset):
  T1 = instructions of opcode 0x71, T2 = opcode 0x03 (call-script), T3 = opcode 0x8F (call).
- Instruction stream from byte 0x3C: u32 opcode, then `arity` (type, value) u32 pairs.
- Type-2 operands point (word offset from 0x3C) at strings: bytes XOR 0xFF, terminated by 0xFF.
- Opcode 0x64 operand 1 points at an inline array: u32 length, then the values.
- Branch targets and footer entries are word offsets relative to 0x3C.

encode(decode(b)) == b is the codec's acceptance test over the corpus (roundtrip_test.py).
The generator builds scripts with Assembler, which uses the same layout rules.
"""
import json, struct
from pathlib import Path

HEADER = 0x3C
_CATALOG = None


def catalog():
    global _CATALOG
    if _CATALOG is None:
        data = json.loads((Path(__file__).with_name('sys4-opcode-catalog.json')).read_text(encoding='utf-8'))
        _CATALOG = {int(k, 16): v['arity'] for k, v in data['opcodes'].items()}
    return _CATALOG


class Script:
    def __init__(self, signature, fields, instructions, data, tables, tail=b''):
        self.signature = signature      # 8 bytes
        self.fields = fields            # F00..F05 (local bank sizes)
        self.instructions = instructions  # list of (opcode, [[type, value], ...]); string/array values are data keys
        self.data = data                # ordered list of (kind, payload): ('s', bytes) xor-decoded string bytes, ('a', [ints])
        self.tables = tables            # three lists of instruction indexes
        self.tail = tail                # bytes after the last footer table (must be empty for generated scripts)


def decode(raw):
    if raw[:4] != b'SYS4':
        raise ValueError('not SYS4')
    f = struct.unpack_from('<13I', raw, 8)
    if f[6] != 0x1C:
        raise ValueError('sub-header')
    tables_raw = [(f[7], f[8]), (f[9], f[10]), (f[11], f[12])]
    ar = catalog()
    end = min(HEADER + t[1] * 4 for t in tables_raw)
    pos = HEADER
    instructions, offsets = [], []
    refs = {}  # byte offset -> (kind, payload)
    while pos < end:
        op = struct.unpack_from('<I', raw, pos)[0]
        if op not in ar:
            raise ValueError('unknown opcode 0x%X at 0x%X' % (op, pos))
        start = pos
        pos += 4
        args = []
        for k in range(ar[op]):
            t, v = struct.unpack_from('<II', raw, pos)
            pos += 8
            if t == 2:
                at = HEADER + v * 4
                stop = raw.index(b'\xff', at)
                refs.setdefault(at, ('s', bytes(b ^ 0xFF for b in raw[at:stop])))
                end = min(end, at)
            elif op == 0x64 and k == 1:
                at = HEADER + v * 4
                n = struct.unpack_from('<I', raw, at)[0]
                refs.setdefault(at, ('a', list(struct.unpack_from('<%di' % n, raw, at + 4))))
                end = min(end, at)
            args.append([t, v])
        offsets.append(start)
        instructions.append((op, args))
    if pos != end:
        raise ValueError('instruction stream end mismatch')
    data_offsets = sorted(refs)
    table_start = min(HEADER + t[1] * 4 for t in tables_raw)
    data = []
    for i, o in enumerate(data_offsets):
        kind, payload = refs[o]
        stop = data_offsets[i + 1] if i + 1 < len(data_offsets) else table_start
        if kind == 's':
            data.append(('s', payload, stop - o))  # exact allocated slot; generated strings use string_slot()
        else:
            if stop - o != 4 + 4 * len(payload):
                raise ValueError('array slot gap at 0x%X' % o)
            data.append(('a', payload))
    key_of = {o: i for i, o in enumerate(data_offsets)}
    for op, args in instructions:
        for k, a in enumerate(args):
            if a[0] == 2 or (op == 0x64 and k == 1):
                a[1] = ('data', key_of[HEADER + a[1] * 4])
    word_index = {(o - HEADER) // 4: i for i, o in enumerate(offsets)}
    tables = []
    for n, w in tables_raw:
        tables.append([word_index[x] for x in struct.unpack_from('<%dI' % n, raw, HEADER + w * 4)])
    # Branch targets stay raw word offsets; encode re-derives them through the same instruction layout.
    script = Script(raw[:8], list(f[:6]), instructions, data, tables)
    script._word_index = word_index
    last = max(HEADER + w * 4 + n * 4 for n, w in tables_raw)
    script.tail = raw[last:]
    return script


def string_slot(text_bytes):
    """Allocated bytes for a generated string: the minimal word-aligned slot round_up_4(bytes + 1).
    Authored slots vary (roundtrip-E: 113,417 of 198,755 match round_up_4(2*chars+1), the rest are smaller), and both the
    port's parser and the string reader stop at the 0xFF terminator, so slot size is a layout freedom, not a semantic."""
    return (len(text_bytes) + 1 + 3) // 4 * 4


def _layout_instructions(instructions):
    ar = catalog()
    pos, offs = HEADER, []
    for op, args in instructions:
        if len(args) != ar[op]:
            raise ValueError('arity mismatch for opcode 0x%X' % op)
        offs.append(pos)
        pos += 4 + 8 * len(args)
    return offs, pos


def encode(script):
    offs, pos = _layout_instructions(script.instructions)
    out = bytearray(pos)
    data_at = []
    blob = bytearray()
    for item in script.data:
        kind, payload = item[0], item[1]
        at = pos + len(blob)
        if (at - HEADER) % 4:
            raise ValueError('unaligned data item')
        data_at.append(at)
        if kind == 's':
            slot = item[2] if len(item) > 2 else string_slot(payload)
            if slot < len(payload) + 1 or slot % 4:
                raise ValueError('bad string slot')
            body = bytes(b ^ 0xFF for b in payload) + b'\xff' * (slot - len(payload))  # terminator and padding are 0xFF
        else:
            body = struct.pack('<I%di' % len(payload), len(payload), *payload)
        blob += body
    for i, (op, args) in enumerate(script.instructions):
        at = offs[i]
        struct.pack_into('<I', out, at, op)
        for k, (t, v) in enumerate(args):
            if isinstance(v, tuple):
                v = (data_at[v[1]] - HEADER) // 4
            struct.pack_into('<II', out, at + 4 + 8 * k, t, v & 0xFFFFFFFF)
    out += blob
    table_fields = []
    for entries in script.tables:
        table_fields += [len(entries), (len(out) - HEADER) // 4]
        out += struct.pack('<%dI' % len(entries), *[(offs[i] - HEADER) // 4 for i in entries])
    out += script.tail
    head = bytearray(script.signature) + struct.pack('<13I', *script.fields, 0x1C, *table_fields)
    out[:HEADER] = head
    return bytes(out)
