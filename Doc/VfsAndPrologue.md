# Read-only VFS and Prologue Gate

## Scope

First coding-layer foundation completed on 2026-08-15. Unity now resolves stable logical IDs through a read-only priority VFS and turns `New Game` into an explicit deterministic state transition. SYS4 structure parsing and conservative startup trace now continue in `Doc/Sys4ScriptFormat.md`.

## Resolution order

For logical ID such as `GAMESTART.BIN` or `SO005.AGF`:

1. `Ported Game/Mods/<folder>/<logical-id>` for each Mods layer enabled in `Ported Game/config.ini`, in list order (see [ModSystem](ModSystem.md)); the probes and an explicit `--mods <dir>` keep the historical flat `Mods/<logical-id>` root
2. `Ported Game/Remaster/<logical-id>`
3. Patch layers in list order, each with `patch/<id>`, then `<id>` (670: no `*.aroduc` tier, see below): the built-in `Original:Patch` (the loose files of `Ported Game/Original Game/Kamidori/`) and external `Ported Game/Patch/<folder>/`
4. Append layers in list order: external `Ported Game/Append/<folder>/` loose files, then each layer's mounted `.AAI` indexes (built-in `Original:APPENDnn`)
5. base-install loose files that shadow no archive entry (only while `Original:Patch` is off; otherwise step 3 covers them)
6. indexed range inside original ALF archive from `SYS4INI.BIN`

Every result reports source kind, path, archive offset, and length. Inputs are opened read-only with shared-read access. Logical IDs reject path traversal. Archive ranges are checked against source file length before reading.

Implementation:

- `Ported Game/Assets/Scripts/ReadOnlyVfs.cs`: VFS contracts, precedence, provenance, safe loose/archive reads.
- `Ported Game/Assets/Scripts/Sys4IndexReader.cs`: clean-room S4IC/S4AC index and LZSS reader.
- `Ported Game/Assets/Scripts/GameSession.cs`: `Title` and `PrologueReady` states plus authentic SYS4 resource validation.
- `Ported Game/Assets/Scripts/TitleScreen.cs`: VFS-backed title assets, `New Game`, diagnostic screen, Back navigation, and headless regression.

## Verified original-data evidence

- `SYS4INI.BIN`: 5 archives, 18,405 index rows, 17,565 case-insensitive unique logical IDs.
- `patch/GAMESTART.BIN`: 33,364 bytes, `SYS4` header, SHA-256 `CDDF66A807380568AA97549FC329EE978FFE852A0D1D4D079C9B4457619BB0F5`.
- `patch/SC0000.BIN`: 645,312 bytes, `SYS4` header, SHA-256 `54D6BC4D8CF85E32903808979D16FF851F10E62F06DCB8AB87BC8076A31C1E30`.
- Archive-only probe `CSC002AAA.AGF`: `DATA1.ALF:0x19324B54`, 1,238,926 bytes; read length matched index.
- Loose translated `GAMESTART.BIN` and `SC0000.BIN` correctly override archived base entries.

Duplicate archive logical IDs remain an investigation item. Current lookup uses last index row for a duplicate ID; no parity claim depends on a duplicate during this milestone.

## Native numeric resource IDs

Opcode `0x1F9` does not receive a filename. Native resolver `0x0044EAB0` treats plain values whose top byte is zero as global `SYS4INI.BIN` entry-table ordinals. Managed `ResolveNumeric` now maps ordinal to logical ID, then re-enters normal VFS resolution so translated loose files and mods still override archived bytes.

Authentic startup mappings:

- `0x44F3` (17,651) → `SO023.AGF`; runtime resolves translated loose `patch/SO023.AGF`.
- `0x44F4` (17,652) → `GSMES.BIN`; external script calls parse it from `DATA1.ALF` unless higher-priority loose/mod data exists.
- `0x45AF` (17,839) → `SO026.AGF`; observed transient source is released during startup sweep.

`Tools/LegacyProbe` accepts `#0x44F3` or decimal `#17651` and prints ordinal, logical name, archive, offset, and size. Native evidence: `Tools/Artifacts/OpcodeBatch/native-texture-source/`.

## Automated acceptance

Command:

```powershell
& "Tools/Automation/Build-And-Test.ps1" -UnityEditor "Tools/Unity/6000.3.21f1/Editor/Unity.exe" -Project "Ported Game" -GameData "Ported Game/Original Game"
```

Result: `PASS`.

- title assets loaded through VFS;
- `Mods > Remaster > OriginalLoose` precedence proved with isolated generated fixtures;
- archive-only entry resolved and read;
- translated startup/scene scripts validated as SYS4;
- `New Game` reached `PrologueReady`;
- Back returned `Title`;
- default data discovery also passed without `--game-data`, matching direct user launch;
- title regression and diagnostic snapshots passed headless visual review.

Evidence:

- `Ported Game/TestArtifacts/title-screen.result.txt`
- `Ported Game/TestArtifacts/title-screen.log`
- `Ported Game/TestArtifacts/title-screen.png`
- `Ported Game/TestArtifacts/prologue-ready.png`, SHA-256 `ED9206EBFB181CEBFBB7B51644A3DAE4621BB39A3BEE606BFA75E067A58E5F06`
- built managed runtime `Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll`, SHA-256 `063AE2317DDD389037351870C99452B513BD1D38ABBD28E2AB370C5C190A9BE3`

## Manual novice test

1. Open `Ported Game/Build/`.
2. Double-click `KamidoriPort.exe`.
3. Click `New Game`.
4. Expect dark `STARTUP SCRIPT INSPECTED` screen listing decoded/executed counts and exact unsupported opcode/offset.
5. Click `Back to title` and expect original title screen.

This screen is an honest engine diagnostic, not simulated prologue gameplay. Replace it only when script decoding/execution reaches same deterministic gate.

## Legacy image metadata and first prologue frame

`Tools/Probes/VfsEntryProbe` resolves one logical entry through production VFS and reports source, length, hash, header bytes, and dimensions without extracting into either protected game-data directory. Probe command:

```powershell
dotnet run --project Tools/Probes/VfsEntryProbe/VfsEntryProbe.csproj -- "Original Translated Game" EV999YA.AGF
```

Probe also accepts hexadecimal numeric resource IDs, for example `0x75`, and resolves them through SYS4INI ordinal mapping before printing provenance, hashes, header/section structure, and dimensions.

`EV999YA.AGF` resolves from `DATA2.ALF`, is 210,985 bytes, has SHA-256 `D6598489B8304297CF65351E81993A8F3F3F5F4DFA28968E0C6515FF34355705`, and reports `1024x576`. Unlike tagged files beginning `ACGF`, it begins with four zero bytes followed by type `1` and reserved `0`; native evidence proves this is an accepted untagged ACGF variant. Production metadata probing and decoding support both forms. The authentic Unity route now renders its translated `Eushully Presents...` frame before stopping honestly at `0x242 @ 0x841E8`.

## 670: no `*.aroduc` tier (user decision 2026-10-21)

- **Evidence:** the reference `age.exe` and `agerc.dll` contain no `aroduc` string in ASCII or UTF-16, so the native engine cannot open `<id>.aroduc` files. The installation has two: `patch/SO005.AGF.aroduc` (no plain sibling) and `patch/SO009.AGF.aroduc` (2011, SHA-256 `14460a78…`), next to `patch/SO009.AGF` (2012, `2b198023…`).
- **Visible effect (failure 668E):** the user's native screenshot shows the movement squares' 移動 label and gradient fill. They exist in `patch/SO009.AGF` at (939,365)–(1039,390); in the `.aroduc` sheet that region is empty (21 of 2,500 pixels have alpha), and its fill is flat. The port drew the label records from the empty region.
- **Change:** `ReadOnlyVfs.PatchCandidates` yields `patch/<id>`, then `<id>`; `Build-EffectiveSys4Corpus.ps1` drops its `.aroduc` tiers; `--mod-system` expects a `*.aroduc` file to stay unresolved. The title background now comes from the archive `SO005.AGF`, as in native.
- **Rejected claim retained:** the earlier precedence (`patch/<id>.aroduc` first) in the 2026-08 VFS work, Plan and TitleScreen.
