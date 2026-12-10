"""Count ADV layout operands in original and effective scene-script corpora."""

import csv
import hashlib
import json
import re
import struct
from collections import Counter
from pathlib import Path


ROOT = Path(__file__).resolve().parents[2]
CENSUS = ROOT / "Tools/Artifacts/OpcodeCensus"
EFFECTIVE_MANIFEST = CENSUS / "Corpus/effective-sys4-scripts.csv"
READABLE_BIN = ROOT / "Doc/Readable_BIN_Files"
ORIGINAL_MANIFEST = READABLE_BIN / "_bin_conversion_manifest.json"
SCENE_NAME = re.compile(r"(?:\$\d+\$)?(?:SC|SP)\d+\.BIN", re.IGNORECASE)
LAYOUT_OPCODES = {0x6E, 0x6F, 0x71, 0x72}
HEADER_SIZE = 0x3C


def csv_rows(path):
    with path.open(encoding="utf-8-sig", newline="") as stream:
        yield from csv.DictReader(stream)


def opcode_arities():
    catalog = ROOT / "Tools/Eushully-Decompiler/Decompiler/age-shared.cpp"
    definitions = re.findall(
        r'\{0x([0-9A-Fa-f]+),\s*"[^"]+",\s*0x([0-9A-Fa-f]+)\}',
        catalog.read_text(encoding="utf-8-sig"),
    )
    arities = {int(opcode, 16): int(arity, 16) for opcode, arity in definitions}
    for row in csv_rows(ROOT / "Tools/Automation/sys4-opcode-supplement.csv"):
        arities[int(row["Opcode"], 16)] = int(row["ArgumentCount"])
    return arities


def instructions(raw, arities):
    if len(raw) < HEADER_SIZE or raw[:4] != b"SYS4":
        raise ValueError("Invalid SYS4 header")
    footer_words = min(struct.unpack_from("<I", raw, offset)[0] for offset in (40, 48, 56))
    end = HEADER_SIZE + 4 * footer_words
    if end > len(raw):
        raise ValueError("SYS4 footer outside file")
    pos = HEADER_SIZE
    while pos < end:
        offset = pos
        opcode, = struct.unpack_from("<I", raw, pos)
        pos += 4
        args = []
        for index in range(arities[opcode]):
            kind, value = struct.unpack_from("<II", raw, pos)
            pos += 8
            args.append((kind, value))
            # Inline string and array offsets delimit code. Read no payloads.
            if kind == 2 or (opcode == 0x64 and index == 1):
                data_offset = HEADER_SIZE + 4 * value
                if data_offset >= len(raw):
                    raise ValueError(f"Data reference outside file at {offset:#x}")
                end = min(end, data_offset)
        if pos > end:
            raise ValueError(f"Instruction overlaps SYS4 data at {offset:#x}")
        yield opcode, args


def scene_sources(entries):
    files = {}
    for path, digest in entries:
        script = path.name.upper()
        if not SCENE_NAME.fullmatch(script):
            continue
        if script in files or not path.resolve().is_relative_to(ROOT):
            raise ValueError(f"Unexpected script path for {script}")
        files[script] = (path, digest.upper())
    return files


def scan(files, arities):
    operands = Counter()
    totals = Counter()
    slot_nine = Counter()
    for script, (path, digest) in files.items():
        raw = path.read_bytes()
        if hashlib.sha256(raw).hexdigest().upper() != digest:
            raise ValueError(f"Unexpected script identity for {script}")
        previous_slot_nine = False
        previous_binding = False
        for opcode, args in instructions(raw, arities):
            if previous_slot_nine:
                slot_nine["followed by 0x1B5"] += opcode == 0x1B5
            if opcode in LAYOUT_OPCODES:
                totals[script, opcode] += 1
                operands[opcode, args[0]] += 1
            previous_slot_nine = opcode == 0x6E and args[0] == (0, 9)
            if previous_slot_nine:
                slot_nine["type 14, index 0 text operand"] += args[1] == (14, 0)
                slot_nine["preceded by 0x12C binding from bank 0x322"] += previous_binding
            previous_binding = opcode == 0x12C and args[:2] == [(14, 0), (5, 0x322)]
    return totals, operands, slot_nine


def check_retained_call_sites(files, totals):
    retained = Counter()
    for row in csv_rows(CENSUS / "effective-call-sites.csv"):
        script = row["Script"].upper().removesuffix(".TXT")
        opcode = int(row["Opcode"], 16)
        if script in files and opcode in LAYOUT_OPCODES:
            # The retained call-site CSV hashes its decompiled listing.
            if ROOT / row["SelectedSource"] != files[script][0]:
                raise ValueError(f"Call-site census source mismatch for {script}")
            retained[script, opcode] += int(row["Calls"])
    if totals != retained:
        raise ValueError("Parsed totals differ from the retained call-site census")


def report(label, manifest, count, operands, slot_nine):
    print(f"{label}. {count} hash-matched scripts")
    print(f"Manifest SHA-256 {hashlib.sha256(manifest.read_bytes()).hexdigest()}")
    for (opcode, (kind, value)), count in sorted(operands.items()):
        print(f"0x{opcode:03X} arg0 (type {kind}, value {value}) = {count}")
    for observation, count in sorted(slot_nine.items()):
        print(f"0x06E(9, text) {observation} = {count}")


def main():
    arities = opcode_arities()
    effective = scene_sources(
        (ROOT / row["SelectedSource"], row["Sha256"])
        for row in csv_rows(EFFECTIVE_MANIFEST)
    )
    original_rows = json.loads(ORIGINAL_MANIFEST.read_bytes())["files"]
    original = scene_sources(
        (READABLE_BIN / row["source"], row["source_sha256"])
        for row in original_rows
        if row["source"].startswith("ALF_ORIGINAL/")
    )
    if not effective or original.keys() != effective.keys():
        raise ValueError("Original and effective scene-script names differ")

    totals, operands, slot_nine = scan(effective, arities)
    check_retained_call_sites(effective, totals)
    report("Effective selection", EFFECTIVE_MANIFEST, len(effective), operands, slot_nine)
    print("Effective per-script opcode totals agree with the retained call-site census")
    _, operands, slot_nine = scan(original, arities)
    report("Readable ALF originals", ORIGINAL_MANIFEST, len(original), operands, slot_nine)


if __name__ == "__main__":
    main()
