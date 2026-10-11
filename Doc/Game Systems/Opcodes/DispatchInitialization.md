# Native opcode dispatch initialization

This independent audit reproduces the existing Kamidori dispatch census from executable bytes. It establishes registration and fallback behavior only; it is not semantic coverage of the registered opcodes.

Pinned `Ported Game/Original Game/age.exe` SHA-256: `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`, PE32 x86 image base `0x400000`. Existing Ghidra export uses constructor entry `0x413E50`; independently mapped Capstone decoding reaches its first linear return at `0x4159F2`. Complete checked range hash and every explicit slot assignment address are in `dispatch-result.json`.

At `0x4145CC..0x4145DC`, native initialization loads destination `engine+0x9F700`, count `0x400` and handler `0x416A30`, then executes `REP STOSD`. Therefore it initializes exactly 1,024 contiguous 32-bit slots, indexes 0..1023, to the same fallback handler. The slot byte formula is `engine + 0x9F700 + opcode*4`.

Subsequent immediate assignments register 437 slots with 436 distinct handler addresses. The highest explicit opcode is `0x2DE`; gaps below that value also retain the fallback. The other 587 slots retain the default in this checked initializer. The independently extracted mapping agrees exactly with hash-pinned `Tools/Artifacts/OpcodeCensus/native-dispatch.csv`; there are no duplicate assignment events to these slots in the scanned constructor.

Opcodes `0xAF` and `0x1A8` share entry `0x416DD0`. A shared entry does not by itself establish identical external semantics: the handler may inspect current instruction/context state. Other explicit entries are distinct.

The default prefix at `0x416A30` prepares a record containing numeric code `0x10001`, calls helper `0x5581E4` at `0x416A4F`, and is followed by `INT3` padding rather than a normal return. This is verified machine evidence for an error path, not a no-op fallback. Existing Ghidra/native documentation classifies the helper as the exception/error route. The independent prefix audit does not yet recover the full exception payload, helper ABI, catch boundary, or malformed-index dispatch access.

Reproduce with `python -B "Doc/Game Systems/Opcodes/audit_dispatch.py"` from workspace root. It reads only the pinned image and existing dispatch CSV, writes only sibling metadata JSON, and fails on any map disagreement. Current result: 437 explicit slots, 436 distinct explicit addresses, 587 remaining default slots. Counts describe native registration, not recovered purposes, implemented handlers or accepted gameplay.

Discovery sources: Readable `Docs/kamidori-script-opcode-analysis.md` and conversion metadata, Ghidra `ExportOpcodeDispatch.java` plus retained headless log, `Doc/OpcodeCensus.md`, and OpenMaid `vm-map/opcodes.toml`. The latter explicitly carries Himegari SYS4422 evidence defaults; its names and registration map are hypotheses for this SYS4433 image.

Unknown: dynamic writes to dispatch after construction, actual dispatch read bounds/error behavior, complete handler operand contracts and the complete effective script corpus outside existing scoped audits. These remain separate targets; no shared ledger or progress metadata was changed.
