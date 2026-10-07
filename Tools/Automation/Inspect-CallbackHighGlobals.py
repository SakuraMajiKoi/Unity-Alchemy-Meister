"""List numeric runtime-only callback operands without showing script text."""

import pathlib
import re
import sys


if len(sys.argv) != 2:
    raise SystemExit("usage: Inspect-CallbackHighGlobals.py DECOMPILED_CALLBACK")

saved_count = 0xFD40F
current_label = "entry"
for line_number, line in enumerate(pathlib.Path(sys.argv[1]).read_text(encoding="utf-8").splitlines(), 1):
    if re.fullmatch(r"label_[0-9a-f]+", line):
        current_label = line
    indices = [int(match, 16) for match in re.findall(r"\(global-int ([0-9a-f]+)\)", line)]
    high = sorted(set(index for index in indices if index >= saved_count))
    if high:
        opcode = line.split(" ", 1)[0]
        print(f"line={line_number} label={current_label} opcode={opcode} high={','.join(hex(index) for index in high)}")
