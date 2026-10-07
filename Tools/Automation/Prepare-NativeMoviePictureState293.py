"""Numeric valid-copy traces from 468DC0/68230/404E90/404EF0; no game content."""
from pathlib import Path
import struct
import json
import random

root = Path(__file__).resolve().parents[2]
output = root / "Tools/Artifacts/CombatC3Animated/NativeMoviePictureState293Prepared"
if output.exists():
    raise SystemExit("Fresh movie-state evidence required")
output.mkdir(parents=True)
rng = random.Random(293)
ready, copying = False, False
inputs, expected = [], []
counts = [0] * 5
for _ in range(4096):
    op = rng.randrange(5)
    if op in (1, 2) and not copying:
        op = 0
    if op == 0:  # Native increment >1 rolls back and returns S_OK; no copy.
        result = not copying
        copying = True
    elif op == 1:
        ready, copying, result = True, False, False
    elif op == 2:  # Valid renderer's explicit lock-failure unwind.
        copying, result = False, False
    elif op == 3:
        result, ready = ready, False
    else:
        result = copying
    inputs.append(op)
    expected.extend((int(result), int(ready), int(copying)))
    counts[op] += 1
(output / "input.bin").write_bytes(struct.pack("<4097i", 4096, *inputs))
(output / "oracle.bin").write_bytes(struct.pack("<12289i", 4096, *expected))
(output / "identity.json").write_text(json.dumps({
    "cases": 4096, "operations": counts,
    "native": ["00468DC0 fresh5B4/5B8 zero", "00468230 guarded copy/ready before decrement",
               "00404E90 read then clear", "00404EF0 increment/test/decrement"],
    "scope": "Valid prepared renderer copy and explicit lock-failure only; null/media/pointer errors and production manager separate"
}, indent=2) + "\n")
print("PASS4096 independent native movie renderer state oracles prepared.")
