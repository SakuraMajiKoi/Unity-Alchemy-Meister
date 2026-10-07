"""Report numeric control flow from disposable decompiled namespace autoruns.

Never prints script string operands or source lines.
"""

from collections import Counter
from pathlib import Path
import json
import re
import sys


def audit(path: Path) -> dict[str, object]:
    lines = path.read_text(encoding="utf-8-sig").splitlines()
    start = lines.index("====") + 1
    opcodes: Counter[str] = Counter()
    calls: list[int] = []
    direct_high_writes: list[dict[str, object]] = []
    for line in lines[start:]:
        match = re.match(r"^([a-z][a-z0-9_-]*|u[0-9A-Fa-f]{8})\b", line)
        if not match:
            continue
        opcode = match.group(1)
        opcodes[opcode] += 1
        if opcode == "call-script":
            target = re.match(r"^call-script ([0-9a-fA-F]+)\b", line)
            if target:
                calls.append(int(target.group(1), 16))
        if opcode in {"mov", "copy-local-array", "bit-set", "bit-clear", "add", "sub"}:
            target = re.match(r"^[^ ]+ \(global-int ([0-9a-fA-F]+)\)", line)
            if target and int(target.group(1), 16) >= 0xFD40F:
                direct_high_writes.append({"opcode": opcode, "index": int(target.group(1), 16)})
    return {
        "file": path.name,
        "opcodes": dict(sorted(opcodes.items())),
        "call_count": len(calls),
        "first_call": f"0x{calls[0]:X}" if calls else None,
        "last_call": f"0x{calls[-1]:X}" if calls else None,
        "direct_high_write_count": len(direct_high_writes),
        "direct_high_write_indices": [f"0x{item['index']:X}" for item in direct_high_writes],
        "direct_replay_cell_refs": {
            f"0x{index:X}": sum(len(re.findall(r"\(global-int " + f"{index:x}" + r"\)", line, re.I)) for line in lines[start:])
            for index in (0x1372D9, 0xFEC10)
        },
    }


if __name__ == "__main__":
    if len(sys.argv) < 2:
        raise SystemExit("usage: Audit-MountedAutoruns.py DECOMPILED...")
    print(json.dumps([audit(Path(name)) for name in sys.argv[1:]], indent=2))
