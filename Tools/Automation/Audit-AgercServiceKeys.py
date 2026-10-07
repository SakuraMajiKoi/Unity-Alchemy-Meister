"""Match opaque agerc.dll pointer bytes against age.exe without decoding text."""

from __future__ import annotations

import hashlib
import csv
import struct
from pathlib import Path


ROOT = Path(__file__).resolve().parents[2]
GAME = ROOT / "Tools/Artifacts/NativeTraceSandbox/Game"


def image_info(data: bytes) -> tuple[int, list[tuple[int, int, int, int]]]:
    pe = struct.unpack_from("<I", data, 0x3C)[0]
    assert data[pe : pe + 4] == b"PE\0\0"
    sections_count = struct.unpack_from("<H", data, pe + 6)[0]
    optional_size = struct.unpack_from("<H", data, pe + 20)[0]
    optional = pe + 24
    assert struct.unpack_from("<H", data, optional)[0] == 0x10B
    image_base = struct.unpack_from("<I", data, optional + 28)[0]
    sections = []
    for index in range(sections_count):
        section = optional + optional_size + index * 40
        virtual_size, rva, raw_size, raw_offset = struct.unpack_from("<IIII", data, section + 8)
        sections.append((rva, max(virtual_size, raw_size), raw_offset, raw_size))
    return image_base, sections


def offset_for_va(va: int, base: int, sections: list[tuple[int, int, int, int]]) -> int:
    rva = va - base
    for section_rva, size, raw_offset, raw_size in sections:
        if section_rva <= rva < section_rva + min(size, raw_size):
            return raw_offset + rva - section_rva
    raise ValueError(f"Unmapped address 0x{va:08X}")


def va_for_offset(offset: int, base: int, sections: list[tuple[int, int, int, int]]) -> int | None:
    for section_rva, _, raw_offset, raw_size in sections:
        if raw_offset <= offset < raw_offset + raw_size:
            return base + section_rva + offset - raw_offset
    return None


def main() -> None:
    plugin = (GAME / "agerc.dll").read_bytes()
    executable = (GAME / "age.exe").read_bytes()
    plugin_base, plugin_sections = image_info(plugin)
    exe_base, exe_sections = image_info(executable)
    corpus = ROOT / "Tools/Artifacts/OpcodeCensus/Corpus"
    names = set()
    for filename in ("effective-sys4-scripts.csv", "non-sys4-bin.csv"):
        with (corpus / filename).open(newline="", encoding="utf-8-sig") as source:
            names.update(row["Script"] for row in csv.DictReader(source))
    print(f"plugin_sha256={hashlib.sha256(plugin).hexdigest()} exe_sha256={hashlib.sha256(executable).hexdigest()}")
    for va in (0x10012264, 0x10012274, 0x1001253C, 0x10012570):
        start = offset_for_va(va, plugin_base, plugin_sections)
        end = plugin.index(b"\0", start, start + 256)
        needle = plugin[start : end + 1]
        catalog_matches = sorted(
            name for name in names if (name.encode("ascii") + b"\0").upper() == needle.upper()
        )
        matches = []
        offset = executable.find(needle)
        while offset >= 0:
            matches.append((offset, va_for_offset(offset, exe_base, exe_sections)))
            offset = executable.find(needle, offset + 1)
        print(
            f"plugin_va=0x{va:08X} length={len(needle)-1} "
            f"catalog_matches={catalog_matches} "
            f"exe_matches={[(hex(o), None if v is None else hex(v)) for o, v in matches]}"
        )


if __name__ == "__main__":
    main()
