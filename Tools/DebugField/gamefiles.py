"""Read-only effective game files for the debug field generator (Doc/DebugFieldGenerator.md).

Precedence mirrors the port's VFS below the Mods/Remaster layers (Doc/ModSystem.md, ReadOnlyVfs.cs):
  <root>/patch/<name> -> <root>/<name> -> archive entry (SYS4INI.BIN for base names, APPENDnn.AAI for `$n$` names).
Names compare case-insensitively. Nothing is written; the original data root stays untouched.
"""
import struct
from pathlib import Path
import appendpack


def _triple(data):
    # Same scan as Sys4IndexReader.FindCompressionTriple: (expanded, expanded, stored) followed by the LZSS stream.
    for off in range(8, min(len(data) - 12, 0x400), 4):
        a, b, c = struct.unpack_from('<III', data, off)
        rem = len(data) - off - 12
        if a == b and 0 < a < 0x10000000 and 0 < c <= rem and rem - c < 0x40:
            return off
    raise ValueError('SYS4 compression header not found')


def read_index(data):
    """(archives, [(name, archive_index, offset, length)]) of an S4IC/S4AC index."""
    if data[:4] not in (b'S4IC', b'S4AC'):
        raise ValueError('not an S4IC/S4AC index')
    t = _triple(data)
    expanded, _, stored = struct.unpack_from('<III', data, t)
    blob = appendpack.lzss_decode(data[t + 12:t + 12 + stored], expanded)
    na = struct.unpack_from('<I', blob, 0)[0]
    archives = [blob[4 + k * 256:4 + (k + 1) * 256].split(b'\0')[0].decode('ascii') for k in range(na)]
    p = 4 + na * 256
    n = struct.unpack_from('<I', blob, p)[0]
    rows = []
    for k in range(n):
        q = p + 4 + k * 0x50
        name = blob[q:q + 0x40].split(b'\0')[0].decode('ascii')
        archive, _field44, offset, length = struct.unpack_from('<IIII', blob, q + 0x40)
        rows.append((name, archive, offset, length))
    return archives, rows


def namespace_of(name):
    if len(name) >= 4 and name[0] == '$':
        close = name.find('$', 1)
        if 2 <= close <= 4 and name[1:close].isdigit():
            return int(name[1:close])
    return 0


class GameFiles:
    def __init__(self, root):
        self.root = Path(root)
        if not (self.root / 'SYS4INI.BIN').is_file():
            raise FileNotFoundError('game data root without SYS4INI.BIN: %s' % self.root)
        self._loose = {}
        for folder in (self.root / 'patch', self.root):
            if folder.is_dir():
                for f in folder.iterdir():
                    if f.is_file():
                        self._loose.setdefault((folder.name == 'patch', f.name.upper()), f)
        self._indexes = {}
        self.sources = {}  # name -> provenance string, for the manifest

    def _index(self, ns):
        if ns not in self._indexes:
            path = self.root / ('SYS4INI.BIN' if ns == 0 else 'APPEND%02d.AAI' % ns)
            archives, rows = read_index(path.read_bytes())
            self._indexes[ns] = (path, archives, {r[0].upper(): r for r in rows})
        return self._indexes[ns]

    def read(self, name):
        key = name.upper()
        for patch in (True, False):
            f = self._loose.get((patch, key))
            if f is not None:
                self.sources[name] = str(f.relative_to(self.root.parent)).replace('\\', '/')
                return f.read_bytes()
        ns = namespace_of(name)
        path, archives, rows = self._index(ns)
        if key not in rows:
            raise FileNotFoundError('%s is not in %s' % (name, path.name))
        _, archive, offset, length = rows[key]
        with open(path.parent / archives[archive], 'rb') as fh:
            fh.seek(offset)
            data = fh.read(length)
        if len(data) != length:
            raise ValueError('short archive read for ' + name)
        self.sources[name] = '%s[%s]' % (archives[archive], name)
        return data
