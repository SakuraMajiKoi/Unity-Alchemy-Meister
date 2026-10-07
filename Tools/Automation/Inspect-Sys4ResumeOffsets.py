"""Print numeric SYS4 code-table targets without decoding script strings."""

import csv
import pathlib
import struct
import sys


def u32(data: bytes, offset: int) -> int:
    return struct.unpack_from("<I", data, offset)[0]


if len(sys.argv) < 4:
    raise SystemExit("usage: Inspect-Sys4ResumeOffsets.py SCRIPT LEDGER INDEX...")

data = pathlib.Path(sys.argv[1]).read_bytes()
if data[:4] != b"SYS4" or len(data) < 0x3C:
    raise ValueError("not a SYS4 script")
with pathlib.Path(sys.argv[2]).open(newline="", encoding="utf-8-sig") as stream:
    ledger = {
        int(row["Opcode"], 16): (int(row["ArgumentCount"]), row["CatalogLabel"])
        for row in csv.DictReader(stream)
        if row["CatalogPresent"] == "True" and row["ArgumentCount"].isdigit()
    }

table_specs = [(u32(data, 0x24 + i * 8), u32(data, 0x28 + i * 8)) for i in range(3)]
code_end = min(0x3C + words * 4 for _, words in table_specs)
length, word_offset = table_specs[1]
table_start = 0x3C + word_offset * 4
requested = [int(arg, 0) for arg in sys.argv[3:]]
if any(index < 0 or index >= length for index in requested):
    raise ValueError("code-table index out of bounds")
targets = {index: u32(data, table_start + index * 4) for index in requested}
last_target_byte = max(0x3C + word * 4 for word in targets.values())
instructions = {}
cursor = 0x3C
while cursor < code_end:
    opcode = u32(data, cursor)
    if opcode not in ledger:
        if cursor > last_target_byte:
            break  # Inline data can precede the trailing SYS4 tables.
        raise ValueError(f"unknown opcode 0x{opcode:X} at 0x{cursor:X}")
    count, label = ledger[opcode]
    size = 4 + count * 8
    if cursor + size > code_end:
        raise ValueError(f"instruction overruns code at 0x{cursor:X}")
    arguments = [(u32(data, cursor + 4 + i * 8), u32(data, cursor + 8 + i * 8)) for i in range(count)]
    instructions[cursor] = (opcode, label, arguments)
    cursor += size
for index, target_word in targets.items():
    target_byte = 0x3C + target_word * 4
    instruction = instructions.get(target_byte)
    if instruction is None:
        raise ValueError(f"code-table target 0x{target_byte:X} is not an instruction")
    opcode, label, arguments = instruction
    arg_summary = ",".join(f"t{kind}:0x{value:X}" for kind, value in arguments)
    print(f"RESUME index={index} word=0x{target_word:X} byte=0x{target_byte:X} opcode=0x{opcode:X} label={label} args={arg_summary}")

for byte_offset, (opcode, label, arguments) in instructions.items():
    if opcode == 3 and arguments and arguments[0][0] == 0 and arguments[0][1] in (0x4542, 0x4544):
        print(f"INIT_CALL byte=0x{byte_offset:X} script_id=0x{arguments[0][1]:X}")
