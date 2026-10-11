# Stored-roll refill and exchange ordering

This note combines raw instruction order for the two pinned refill blocks with the one recorded CALCDMG call. It does not join them into one observed battle route: the dynamic CALCDMG trace never enters FIELD or COMMITBTL, so their relative route order remains unknown.

## Pinned sources and scope

The read-only `VfsEntryProbe` resolves these six numeric resources to the same bytes in `Original Translated Game` and `Ported Game/Original Game`; the audit checks source hash and length against the conversion manifest and numeric listing hash:

| Script | SHA-256 | Bytes | Resolution |
|---|---|---:|---|
| FIELD | `0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4` | 214,932 | OriginalLoose patch |
| BTL | `8687a3d9f18fa8f114e8b01fa010286f0c99cb012f22e3146d845c9c4e1d4404` | 86,728 | OriginalLoose |
| CALCDMG | `d47f30b8afa9ddf5382b73d0dc790a29e7379c8b632336c20c7880460a0f78a9` | 22,720 | OriginalLoose |
| COMMITBTL | `487a225012c8ce579b956025e579a2cfd43d15073fed29c01a9ec719c1abd8b3` | 9,484 | DATA1 archive, offset `0x2DCEE168` |
| MVSEEK | `82732289f54e34771addd2eb2b182b5c980e3dab1ba0a1ec5c1dccc6d5cd8281` | 5,756 | DATA1 archive |
| RTN_B001 | `f675772502424c66d41fd0502453c40848b1ae96950a15760bba87d57cdb7a97` | 808 | DATA1 archive |

The numeric listings are the indexed `ENG_Patched` candidates and `ALF_ORIGINAL/DATA1` resources checked by the audit. The investigation reads only instruction lines and manifest/index metadata from these six named streams. No script strings, protected content, or broad corpus scan is used. The audit calls the hash-pinned no-output VFS probe with an eight-second timeout.

## FIELD refill control and events

Effective FIELD byte `0x24F18` computes `local[0x542B] = (G[0x4FDCB] == 1)`. At `0x24F34`, `A0` takes target operand 2 for nonzero, target operand 3 for zero. Operand 2 is `-1` (fallthrough); operand 3 is label `0x94A4`. The raw interpreter fixtures are therefore `0 → skip`, `1 → refill`, `2 → skip`.

Inside the refill block, the outer local `0x2F86` begins at zero and loops while `<50`; the inner local `0x2F5D` begins at zero for each outer iteration and loops while `<20`. At `0x25038`, FIELD forms the cell pointer using base `G[0x4F9DC]`, row local `0x2F86`, stride 20, and column local `0x2F5D`. It then invokes opcode `0x60` at `0x25064` with bound 100. The raw event order per cell is:

`lookup(row, column) → opcode-0x60 draw(bound=100) → write returned value through pointer`

The two counter loops give row-major order: `(0,0)..(0,19), (1,0)..(1,19), …, (49,0)..(49,19)`. The audit decodes the effective BIN tuples directly and executes `MOV`, `ADD`, `LT`, `EQ`, `A0`, `JMP`, `0x12C`, and `0x60` over the selected loop window. It logs each logical destination as `(base operand G[0x4F9DC], flat index row*20+column, row, column)` and checks every write destination against an independently generated row-major expectation. A taken block has 1,000 lookups and 1,000 mocked CRT-call events. The mock supplies deterministic placeholder outputs to exercise pointer writes; it does not launch the game or execute native RNG. The [native opcode contract](../../NativeRngContract.md) says `0x60` draws before evaluating its modulus operand, then writes its result through operand 1; for this immediate bound the destination pointer is produced by the preceding `0x12C`.

## COMMITBTL row producer

The COMMITBTL bytes are independently VFS-pinned as an effective archive resource, correcting the earlier status that treated this as only an archive candidate. At byte `0x243C`, local column 0 is initialized. The `<20` test at `0x2478` controls a loop whose body looks up `G[0x4F9DC]` using row `G[0x538C3]`, stride 20, and local column at `0x24B0`; opcode `0x60`, bound 100, follows at `0x24DC`; the counter increments at `0x245C`. The same raw-tuple interpreter follows initialization, forward jump, test, conditional exit, lookup, mocked draw/write, increment, and back edge. With fixture row 10, it reaches logical pointer indices 200..219 (row 10, columns 0..19). Its row is an input global, not a literal or the FIELD refill's outer counter.

COMMITBTL also has a stored-roll consumer at bytes `0x2028`, `0x2068`, and `0x2084`: it looks up at the current `G[0x534D4]`, computes cursor+1, then stores modulo 20. The producer loop above does not reference or reset that cursor. The byte locations alone do not prove that this consumer executes before or after the producer on any route. The six streams contain no direct `MOV G[0x534D4],0`; this bounded absence cannot exclude indirect, native, alias, or unexamined-resource reset paths.

## Recorded CALCDMG exchange slice

The separately recorded CombatC2j evidence captures BTL byte `0x5680` calling CALCDMG and then records a complete CALCDMG invocation. Its observed table-consumption sequence is:

`lookup row 10 / cursor 0 at 0x4698 → cursor increment at 0x46D8 → modulo-20 store at 0x46F4 → lookup row 10 / cursor 1 at 0x4898 → increment at 0x48D8 → modulo-20 store at 0x48F4`.

It records 31,017 CALCDMG VM instruction events, no opcode-`0x60` event, and unchanged CRT seed, phase, and draw count throughout. The trace producer records VM events and checks a disposable clone; it does not include earlier FIELD or COMMITBTL execution. The input snapshot's `G[0x4FDCB]=1` is not evidence that FIELD ran. The observed first cursor operand is zero, but the input has no explicit `G[0x534D4]` entry, so the reset/initialization cause remains unknown. Trace provenance and pinned digests are in [CombatC2j CALCDMG trace](../CombatC2j-CalcdmgStoredRollTrace.md).

## Direct RNG operations in the six streams

The audit inventories direct opcode-`0x60` instruction sites from these six numeric listings only. They are static sites, not executed route counts.

| Script | Byte offsets | Operand note |
|---|---|---|
| FIELD | `0x09B0`, `0x25064` | Bound 100; `0x25064` is the verified 50×20 refill site |
| FIELD | `0x20F38`, `0x212B8`, `0x21534`, `0x21890`, `0x22134`, `0x268C4`, `0x27FC8`, `0x28450` | Opcode-0x60 sites with variable local modulus operands; specific executed order is not recovered here |
| BTL | `0xACC0` | Bound 4 |
| CALCDMG | `0x0214` | Bound 100; absent from the recorded CALCDMG call's executed offsets |
| COMMITBTL | `0x24DC` | Bound 100; verified row producer site |
| MVSEEK, RTN_B001 | none | No direct opcode-0x60 site in these listings |

No direct opcode `0x143` seed operation appears in these six streams. This says nothing about indirect engine seeding or call paths outside the selected instructions. `RTN_B001` separately indexes `G[0x4F9DC]` by eligible ordinal modulo 20 and does not use the exchange cursor or opcode `0x60`; its corrected contract is documented in [MVSEEK and B001 findings](../FieldConsumers/Movement/MVSEEK-Field8-and-StoredRollOrdinal.md).

## Reproduction and limits

From the workspace root:

```powershell
python "Doc/Game Systems/RNG/Routes/Order/audit_refill_order.py"
```

The audit enforces six effective resource pins in both roots, manifest and listing hashes, and decodes raw BIN tuples in the two refill loops. It executes the loop opcodes and checks gate fixtures, every pointer-write destination, event order, draw count, and unchanged fixture cursor 7. A deterministic `range()`-based event list is retained only as a weaker independent projection and compared with the raw interpreter result. It also checks direct opcode-`0x60` sites, the cursor consumer, and the absence of direct opcode `0x143` and direct cursor-zero stores in this six-resource scope. Expected output: four `PASS` lines.

The order between the two refill routines and the observed CALCDMG calls remains unknown. Static call sites cannot prove route occurrence. Thread scheduling outside the recorded VM call, indirect seed changes, and resets through aliases or outside these files are not covered.
