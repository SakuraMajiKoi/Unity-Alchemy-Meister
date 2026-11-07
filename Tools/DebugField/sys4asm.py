"""Small SYS4 assembler for generated debug field scripts (669), built on sys4codec.

Layout rules (proven by roundtrip_test.py over 1,265 corpus scripts):
- instructions from byte 0x3C, then all strings, then all inline arrays (each in first-reference order), then footer tables;
- footer T1/T2/T3 = every opcode 0x71 / 0x03 / 0x8F instruction in program order (holds for all 1,265 scripts);
- branch targets are type-0 word offsets relative to 0x3C: jmp 0x8C arg0, call 0x8F arg0, jcc 0xA0 args 1 and 2
  (VM: condition != 0 -> arg1, == 0 -> arg2; -1 = fall through).
Header fields F00..F05 are copied from a named authored template script (their native meaning is research item R6;
the port does not read them).
Operand helpers: lit(v) type 0, gint(i) type 3, gstr(i) type 5, lint(i) type 9, lptr(i) type 12, string(text) type 2.
"""
import struct
import sys4codec

LABEL_SLOTS = {0x8C: (0,), 0x8F: (0,), 0xA0: (1, 2)}


def lit(v):
    return (0, v & 0xFFFFFFFF)


def gint(i):
    return (3, i)


def gstr(i):
    return (5, i)


def lint(i):
    return (9, i)


def lptr(i):
    return (12, i)


def string(text):
    return ('string', text)


def rawstring(data):
    """A string operand from already-decoded script bytes (copied authored strings stay opaque)."""
    return ('rawstring', bytes(data))


def array(values):
    """Inline integer array operand (opcode 0x64 operand 1 only)."""
    return ('array', list(values))


def label(name):
    return ('label', name)


FALLTHROUGH = lit(-1)


class Assembler:
    def __init__(self, template_fields, signature=b'SYS4433 '):
        if len(template_fields) != 6:
            raise ValueError('six header fields required')
        self.signature = signature
        self.fields = list(template_fields)
        self.items = []      # ('ins', op, operands) | ('label', name)
        self.labels = set()

    def label(self, name):
        if name in self.labels:
            raise ValueError('duplicate label ' + name)
        self.labels.add(name)
        self.items.append(('label', name))

    def emit(self, op, *operands):
        arity = sys4codec.catalog().get(op)
        if arity is None:
            raise ValueError('opcode 0x%X is not in the port catalog' % op)
        if len(operands) != arity:
            raise ValueError('opcode 0x%X takes %d operands, got %d' % (op, arity, len(operands)))
        for k, o in enumerate(operands):
            if o[0] == 'label' and k not in LABEL_SLOTS.get(op, ()):
                raise ValueError('label operand outside a branch slot (opcode 0x%X operand %d)' % (op, k))
        self.items.append(('ins', op, operands))

    def add(self, items):
        for item in items:
            if item[0] == 'label':
                self.label(item[1])
            else:
                self.emit(item[1], *item[2])

    def build(self):
        offsets, pos, positions = {}, sys4codec.HEADER, []
        for item in self.items:
            if item[0] == 'label':
                offsets[item[1]] = (pos - sys4codec.HEADER) // 4
            else:
                positions.append(pos)
                pos += 4 + 8 * len(item[2])
        instructions, data, data_key = [], [], {}
        for item in self.items:
            if item[0] != 'ins':
                continue
            _, op, operands = item
            args = []
            for k, o in enumerate(operands):
                if o[0] == 'label':
                    if o[1] not in offsets:
                        raise ValueError('undefined label ' + o[1])
                    args.append([0, offsets[o[1]]])
                elif o[0] in ('string', 'rawstring'):
                    raw = o[1].encode('cp932') if o[0] == 'string' else o[1]
                    if 0 in raw:  # a NUL byte would encode as the 0xFF terminator
                        raise ValueError('string contains NUL')
                    key = ('s', raw)
                    if key not in data_key:
                        data_key[key] = len(data)
                        data.append(('s', raw))
                    args.append([2, ('data', data_key[key])])
                elif o[0] == 'array':
                    if op != 0x64 or k != 1:
                        raise ValueError('inline arrays belong to opcode 0x64 operand 1')
                    data.append(('a', list(o[1])))
                    args.append([0, ('data', len(data) - 1)])
                else:
                    args.append([o[0], o[1]])
            instructions.append((op, args))
        # Data region order: every string (first-reference order), then every inline array (first-reference order).
        order = [k for k, d in enumerate(data) if d[0] == 's'] + [k for k, d in enumerate(data) if d[0] == 'a']
        remap = {old: new for new, old in enumerate(order)}
        data = [data[k] for k in order]
        for _, args in instructions:
            for a in args:
                if isinstance(a[1], tuple):
                    a[1] = ('data', remap[a[1][1]])
        tables = [[i for i, (op, _) in enumerate(instructions) if op == t] for t in (0x71, 0x03, 0x8F)]
        return sys4codec.Script(self.signature, self.fields, instructions, data, tables)

    def assemble(self):
        return sys4codec.encode(self.build())


def lift(raw, prefix='L'):
    """Decode an authored script into editable assembler items: ('label', name) and ('ins', op, operands).
    Branch targets become labels, strings stay opaque bytes (rawstring), inline arrays stay arrays."""
    s = sys4codec.decode(raw)
    offs, _ = sys4codec._layout_instructions(s.instructions)
    word_to_index = {(o - sys4codec.HEADER) // 4: i for i, o in enumerate(offs)}
    targets = set()
    for op, args in s.instructions:
        for k in LABEL_SLOTS.get(op, ()):
            t, v = args[k]
            if t == 0 and v in word_to_index:
                targets.add(word_to_index[v])
    items = []
    for i, (op, args) in enumerate(s.instructions):
        if i in targets:
            items.append(('label', '%s%d' % (prefix, i)))
        operands = []
        for k, (t, v) in enumerate(args):
            if k in LABEL_SLOTS.get(op, ()) and t == 0 and v in word_to_index:
                operands.append(label('%s%d' % (prefix, word_to_index[v])))
            elif isinstance(v, tuple):
                item = s.data[v[1]]
                operands.append(rawstring(item[1]) if item[0] == 's' else array(item[1]))
            else:
                operands.append((t, v))
        items.append(('ins', op, tuple(operands)))
    return s, items


def operands_of(op, args, script):
    """Operands of one decoded instruction (from templates.* bodies) in assembler form; bodies have no branches."""
    if op in LABEL_SLOTS:
        raise ValueError('branch instruction in a copied body')
    out = []
    for t, v in args:
        if isinstance(v, tuple):
            item = script.data[v[1]]
            out.append(rawstring(item[1]) if item[0] == 's' else array(item[1]))
        else:
            out.append((t, v))
    return tuple(out)


def template_fields(raw_script):
    """F00..F05 of an authored script, for generated scripts that mirror it."""
    return list(struct.unpack_from('<6I', raw_script, 8))
