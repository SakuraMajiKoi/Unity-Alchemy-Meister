# RTN_M006 targeting/ranking review corrections

This review supersedes only the whole-semantics confidence of the historical
`../audit_method006.py` / `../result.json` PASS. Those files and their result
remain unchanged. Their recorded source and execution were useful, but two
oracle/interpreter mistakes were hidden by the fixture values: the dimension
oracle used G17031/G17032 although the effective method reads G4287/G4288,
and opcode 0x58 was modeled with a logical right shift. The retained old result
hashes are pinned in the corrected audit and its result.

The corrected projection is [audit_method006_review.py](audit_method006_review.py).
Its current successful output is [review-04/result.json](review-04/result.json).
`review-03` is an identical successful run: both result files pin the same
audit source SHA-256 (`b12966136db95eee0b62babe9e286fc3925cae3b690ee63b0fd7b0e57907cae3`)
and have the same result SHA-256
(`e008be034aa65d84e3e2c1a8f867973e9d2e7f74cda702dca8044b2ebbc6116c`). No
audit-source change occurred between those runs. The audit
audit reads the indexed effective numeric body, checks the two dimension
operands directly, verifies VFS/native/helper dependencies by SHA-256, invokes
the VfsEntryProbe with two arguments and a 30-second timeout, and writes only
to a caller-named directory that must not already exist. Reproduce with:

```powershell
python -B "Doc/Game Systems/AI/Method006/review/audit_method006_review.py" review-NN
```

Choose a fresh `review-NN` directory for every run; the script fails before
writing if that directory already exists. It never writes the historical
`../result.json`.

## Corrected numeric findings

The method is the effective archived RTN_M006 entry ID `0x44C1`, 107
instructions, 2,832 bytes, SHA-256
`331696eb6e45d18ab443721dd928c3daca1feffd86f4014f84c75454d642ecf9`. The
two-argument, timed read-only VFS probe reports the same identity from
`DATA1.ALF @ 0x4F66B6DB`; no original game process is run. The review pins the
Readable conversion/index, effective `SYS4INI.BIN`, VFS probe executable,
managed DLL, deps/runtimeconfig files, probe source, `ReadOnlyVfs.cs`, and
`Sys4IndexReader.cs`. The native opcode census and opcode-0x58 numeric export
are also pinned.

Raw word `0x173` compares local y (`L2`) to G4288; word `0x190` compares local
x (`L1`) to G4287. The corrected fixture sets width/height to 3/2 and the old
oracle's decoy G17031/G17032 to 6/6. Only the in-bounds `(3,2)` route becomes a
candidate; `(4,2)` and `(3,3)` do not. The independent route oracle now iterates
the verified G4287/G4288 cells.

The native opcode-0x58 export pins handler `0x00427470`; its body executes
`SAR EAX,CL` at `0x004274A2`. The raw M006 interpreter now uses signed
arithmetic shift with the low five count bits. A bounded execution beginning
at raw word `0x24B` feeds packed `0x80010002` through the actual pointer and
opcode sequence and stops before the mocked context call. It publishes X
`-32767`, Y `2`; a logical shift would incorrectly publish X `32769`.

Fixtures also verify that target work zero meets a zero initial threshold and
work `-1` meets threshold `-1`; this target scan has no positive-work gate.
The loop includes the active actor's own participant ID when its category mask
bit is clear. Two IDs at the same coordinate remain separate tied entries and
produce a random bound of two. A successful route update from usage
`0x7FFFFFFF` wraps to signed `-2147483648`. Existing tie, exclusion, rank,
rejection, retry, and final destination fixtures remain in the corrected run.

Primary independently reran all16 fixtures in [primary-01](primary-01/result.json). During concurrent workspace work, the secondary native-evidence documentation hash changed from `4161417ebb53a8105054be0bb77fca165775cbab4e9d11bdeee9028aa05596fa` to `d6fc2eb515c0b3c497e18554285149c21c8b7d1ba36acb94a32e38c7a5352ae8`. Primary rechecked the exact two relied-on normalized-bit/stable-sort statements, which remain present, advanced only that documentation pin and reran [primary-02](primary-02/result.json) successfully. Native shift export, all effective source/helper pins, raw tuples and fixtures remain unchanged. This is a reviewed secondary reference-pin refresh, not a claim that the entire document is unchanged or freshly disassembled. The prior audit source is preserved in [primary-01/audit_snapshot.py](primary-01/audit_snapshot.py);03/04/primary01 result records remain historical under their original source hashes. The current audit matches primary02.

## Scope and limits

Raw method control flow, operand reads/writes, target/route table coordinates,
draw sites, stable ranking inputs, destination writes and success/usage writes
are compared against separate equation expectations. Method helper behavior is
still mocked explicitly: context 31/MVSEEK and context 30/SETROUTE are not
composed here, and call-script ID `0x44BB`/SETMVWORK is treated as an identity
mock with caller-supplied work banks. Route acceptance is supplied by the
fixture in G520AF. Opcode 0x60 results are scripted; opcode 0x12F relies on
the separately pinned native stable-sort evidence. The helper names follow
the existing numeric AI research; they do not establish target provenance or
map semantics. OpenMaid naming remains a hypothesis.

The old audit's PASS is retained as historical evidence, not silently edited.
The review result explicitly records both predecessor hashes and the two
superseded claims. [Failures.md](Failures.md) preserves the full diagnostics
visible in the original tool outputs. The first copied audit used the previous
directory depth when resolving the workspace root; after correction, the
second run exposed a missing scripted route roll in the active-actor fixture.
The passing third and fourth runs include that roll. These failures were audit
setup defects and do not change the numeric conclusions.
