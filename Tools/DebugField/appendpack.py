"""Append layer packer for the debug field generator (669): writes an S4AC index (.AAI) and its archive (.ALF).

Layout, read from the shipped APPEND01..03.AAI (and the port's Sys4IndexReader / Sys4AppendMount):
- .AAI: 8-byte signature "S4AC433 ", 0x100-byte title field (bytes 8..0x107), u32 namespace at 0x108,
  then the triple (expanded, expanded, compressed) at 0x10C and LZSS data at 0x118.
- Expanded blob: u32 archive count, 0x100-byte archive names, u32 entry count, then 0x50-byte entries:
  name[0x40], u32 archive index, u32 field 0x44 (meaning unknown: not the table position in APPEND01; the port
  ignores it; this packer writes the table position), u32 offset, u32 length.
- .ALF: the entry bytes concatenated, no header.
- LZSS (Okumura, 4 KiB window): a flag byte per 8 tokens, bit set = literal. This packer writes literals only,
  which every LZSS reader accepts; compression ratio is irrelevant for development layers.
Namespaced resource IDs are (namespace << 24) | table position, so entry order defines the IDs.
"""
import struct

SIGNATURE = b'S4AC433 '


def lzss_literals(data):
    out = bytearray()
    for i in range(0, len(data), 8):
        chunk = data[i:i + 8]
        out.append((1 << len(chunk)) - 1 if len(chunk) < 8 else 0xFF)
        out += chunk
    return bytes(out)


def lzss_decode(src, n):
    out, win, wc, i, flags = bytearray(), bytearray(4096), 4096 - 18, 0, 0
    while i < len(src) and len(out) < n:
        flags >>= 1
        if not flags & 0x100:
            flags = src[i] | 0xFF00
            i += 1
        if flags & 1:
            v = src[i]
            i += 1
            out.append(v)
            win[wc] = v
            wc = (wc + 1) % 4096
            continue
        a, b = src[i], src[i + 1]
        i += 2
        pos, length = a | ((b & 0xF0) << 4), (b & 0x0F) + 3
        for k in range(length):
            if len(out) >= n:
                break
            v = win[(pos + k) % 4096]
            out.append(v)
            win[wc] = v
            wc = (wc + 1) % 4096
    if len(out) != n:
        raise ValueError('LZSS short')
    return bytes(out)


def pack(namespace, archive_name, entries, title=b''):
    """entries: list of (name, bytes) in local-ordinal order. Names must carry the `$namespace$` prefix.
    Returns (aai_bytes, alf_bytes)."""
    if not 1 <= namespace <= 127:
        raise ValueError('namespace must be 1..127 (>=128 would be a negative native record)')
    prefix = '$%d$' % namespace
    alf = bytearray()
    blob = bytearray(struct.pack('<I', 1))
    name = archive_name.encode('ascii')
    if len(name) >= 0x100:
        raise ValueError('archive name too long')
    blob += name + b'\0' * (0x100 - len(name))
    blob += struct.pack('<I', len(entries))
    seen = set()
    for ordinal, (entry_name, data) in enumerate(entries):
        if not entry_name.startswith(prefix) or entry_name.upper() in seen:
            raise ValueError('entry %r needs prefix %s and a unique name' % (entry_name, prefix))
        seen.add(entry_name.upper())
        raw_name = entry_name.encode('ascii')
        if len(raw_name) >= 0x40:
            raise ValueError('entry name too long')
        blob += raw_name + b'\0' * (0x40 - len(raw_name))
        blob += struct.pack('<IIII', 0, ordinal, len(alf), len(data))
        alf += data
    if len(title) > 0x100:
        raise ValueError('title too long')
    packed = lzss_literals(bytes(blob))
    aai = bytearray(SIGNATURE + title + b'\0' * (0x100 - len(title)))
    aai += struct.pack('<IIII', namespace, len(blob), len(blob), len(packed)) + packed
    return bytes(aai), bytes(alf)


def read(aai):
    """Inverse used by the tests: (namespace, archives, [(name, archive, ordinal, offset, length)])."""
    if aai[:4] != b'S4AC':
        raise ValueError('not S4AC')
    ns, e1, e2, c = struct.unpack_from('<IIII', aai, 0x108)
    blob = lzss_decode(aai[0x118:0x118 + c], e1)
    na = struct.unpack_from('<I', blob, 0)[0]
    archives = [blob[4 + k * 256:4 + (k + 1) * 256].split(b'\0')[0].decode('ascii') for k in range(na)]
    p = 4 + na * 256
    n = struct.unpack_from('<I', blob, p)[0]
    rows = []
    for k in range(n):
        q = p + 4 + k * 0x50
        rows.append((blob[q:q + 0x40].split(b'\0')[0].decode('ascii'),) + struct.unpack_from('<IIII', blob, q + 0x40))
    return ns, archives, rows
