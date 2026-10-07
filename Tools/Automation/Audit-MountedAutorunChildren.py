"""Audit numeric operands of INIT2 mounted-autorun children without printing script text."""

import csv
import json
from pathlib import Path
import re
import subprocess
from collections import Counter


ROOT = Path(__file__).resolve().parents[2]
GAME = ROOT / "Ported Game" / "Original Game"
MANIFEST = ROOT / "Tools" / "Artifacts" / "OpcodeCensus" / "Corpus" / "effective-sys4-scripts.csv"
PROBE = ROOT / "Tools" / "LegacyProbe" / "LegacyProbe.csproj"
TARGETS = (0x1372D9, 0xFEC10)
WRITE_OPS = {"mov", "copy-local-array", "bit-set", "bit-clear", "add", "sub", "mul", "div", "and", "or"}


def instruction_lines(path: Path) -> list[str]:
    lines = path.read_text(encoding="utf-8-sig").splitlines()
    return lines[lines.index("====") + 1 :]


with MANIFEST.open(newline="", encoding="utf-8-sig") as stream:
    sources = {row["Script"].upper(): row for row in csv.DictReader(stream)}

results = []
for namespace in (1, 2, 3):
    listing = subprocess.run(
        ["dotnet", "run", "--project", str(PROBE), "--", str(GAME), ".BIN", "-", f"APPEND0{namespace}.AAI"],
        check=True,
        capture_output=True,
        text=True,
    )
    indexed = {}
    for line in listing.stdout.splitlines():
        match = re.match(r"^0x([0-9A-Fa-f]+)\t([^\t]+)\t", line)
        if not match:
            raise ValueError(f"Unrecognized index record in namespace {namespace}")
        indexed[int(match.group(1), 16)] = match.group(2)

    autorun_key = f"${namespace}$AUTORUN.BIN"
    autorun = sources[autorun_key]
    calls = [int(match.group(1), 16) for line in instruction_lines(ROOT / autorun["Decompiled"])
             if (match := re.match(r"^call-script ([0-9A-Fa-f]+)\b", line))]
    if len(calls) != 28:
        raise ValueError(f"Autorun child count changed in namespace {namespace}: {len(calls)}")

    target_refs = {f"0x{target:X}": [] for target in TARGETS}
    high_writes = 0
    nested_calls = 0
    opcodes = Counter()
    destination_kinds = Counter()
    child_names = []
    for script_id in calls:
        if script_id >> 24 != namespace:
            raise ValueError(f"Cross-namespace child 0x{script_id:X}")
        local_index = script_id & 0xFFFFFF
        name = indexed.get(local_index)
        if name is None or name.upper() not in sources:
            raise ValueError(f"Missing selected child for 0x{script_id:X}")
        child_names.append(name)
        child = sources[name.upper()]
        for line in instruction_lines(ROOT / child["Decompiled"]):
            opcode_match = re.match(r"^([a-z][a-z0-9_-]*|u[0-9A-Fa-f]{8})\b", line)
            if not opcode_match:
                continue
            opcode = opcode_match.group(1)
            opcodes[opcode] += 1
            first_operand = re.match(r"^[^ ]+ \(([a-z-]+) ", line)
            if first_operand:
                destination_kinds[first_operand.group(1)] += 1
            if opcode == "call-script":
                nested_calls += 1
            for target in TARGETS:
                if re.search(r"\(global-int " + f"{target:x}" + r"\)", line, re.I):
                    target_refs[f"0x{target:X}"].append({"script_id": f"0x{script_id:X}", "name": name, "opcode": opcode})
            if opcode in WRITE_OPS:
                destination = re.match(r"^[^ ]+ \(global-int ([0-9A-Fa-f]+)\)", line)
                if destination and int(destination.group(1), 16) >= 0xFD40F:
                    high_writes += 1

    results.append({
        "namespace": namespace,
        "children": len(calls),
        "unique_children": len(set(child_names)),
        "nested_direct_calls": nested_calls,
        "direct_high_write_sites": high_writes,
        "opcodes": dict(sorted(opcodes.items())),
        "first_operand_kinds": dict(sorted(destination_kinds.items())),
        "replay_cell_references": target_refs,
    })

print(json.dumps(results, indent=2))
