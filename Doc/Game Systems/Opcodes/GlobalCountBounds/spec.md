# Native global integer configured count

The installed configuration scalar is **0x3D4301 = 4,014,849**. It comes from the little-endian dword at `SYS4INI.BIN +0x114`, not an immediate constructor store. The six runtime scalars are `0x3D4301,2,0xD7F4,2,2,2`.

Pinned inputs:

- `Ported Game/Original Game/age.exe` SHA-256 `977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4`.
- `Ported Game/Original Game/SYS4INI.BIN` SHA-256 `0f061f10505631b10da734b090f6f424247fd95c96c4121ad823c837b7cbc652`, 375969 bytes. This matches `Doc/Readable_BIN_Files/_bin_conversion_manifest.json`'s `ENG_Patched/SYS4INI.BIN` identity. No converted resource names or scene payloads were inspected.

Initializer chain:

1. `48F39A` pushes literal pointer `583208`, whose bounded filename metadata is `SYS4INI.BIN`. `48F3A6` calls `409D50`. On failure the caller retries with `SYS3INI.BIN` at `48F3BB`; no SYS3INI file is present in this installation's input root.
2. `409D9C` pushes the filename argument to `CreateFileA` (IAT `574224`). `409DC3` requests `0x12C` bytes; `409DC8` selects engine `+A506C`; `409DD0` calls `ReadFile` (IAT `574210`). Thus engine `+A5180` is header offset `A5180-A506C = 0x114`.
3. `40A150` reads `+A5180`; `40A162` writes the scalar into `+57F08`. The adjacent five copies occur in the same window. Allocation/fill details are separately proven by `../global-zero-rng-02/result.json`.

Do not call this scalar an unqualified maximum index. Full-state export `40DE68..40DEA3` enumerates `i < +57F08`, covering indices `0..0x3D4300`. Allocation/fill and post-load recoding deliberately include one extra slot: `42887F..4288DC` increments the scalar and enumerates `i < count+1`. Consequently the installed bank initializes 4,014,850 logical-position cells after padding, while export enumerates 4,014,849 cells. This investigation does not establish whether scripts may legally use the extra position. The unguarded decoder `41995B` alone cannot establish an authored validity bound.

Attempted paths and conflicting evidence: the direct `.text` store scan did not find immediate stores at `+A5180`; it missed the bulk header read. Constructor helper `4034C0` only initializes offsets 0 and 4. Candidate subobjects `+A4B78` / `+A4C2C` and their relative displacements did not establish the count owner. `469BE0` initializes a different owner and is not the header-count setter. Existing `Doc/SaveFormat.md:78` and `Doc/Plan.md:4402` independently identify the same catalog vectors, and use exclusive runtime-count terminology. Their saved-vector distinction must remain intact; a save subset is not runtime capacity.

OpenMaid cross-check: `engine/Age.Engine/Profiles/GameProfileManifest.cs`'s `GameCatalogIdentity.ReadSys4IniHeader` reads only the first 264 identity bytes, so it neither proves nor contradicts this count. Native instructions and matched catalog bytes establish this result.

Agent test: run `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/GlobalCountBounds/probe.py"` from the workspace. It verifies both input hashes, filename literals, numeric vector, header-read/copy instructions, and writes `result.json` with per-window hashes/disassembly. Exit 0 obtained. Only numeric metadata and the two engine filenames are emitted. Linear scan candidates are discovery evidence; selected instruction-boundary windows are the actual proof. No native/Unity process, runtime build, AppData, protected scene content, or reference write occurred.

Scope: static configured installation metadata and storage/export iteration distinction. Live startup success, caller-selected current directory, arbitrary filename overrides, VM address-validity policy and full save/load semantics remain outside this bounded proof.

Next actionable step: use the pinned count and exclusive/export versus inclusive/storage distinction when defining the managed integer-bank allocation and valid-index contract; recover any native VM bounds predicate before treating the extra slot as authored storage.
