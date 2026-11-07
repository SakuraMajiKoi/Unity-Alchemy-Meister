# Toolchain and Sources

## Pinned production toolchain

- WSL is unavailable from2026-11-07 (user instruction). Current save/load runners use Windows PowerShell, `C:\Python314\python.exe`, Windows .NET8.0.403 and Unity6000.5.8f1 directly. No active941–944 save/load command depends on WSL; future commands must use Windows-native equivalents within the same workspace/isolation gates.
- Unity Hub 3.20.1.
- Unity project currently serialized by `6000.5.8f1`, changeset `5cb7df797b7d`; installed editor: `C:\Program Files\Unity\Hub\Editor\6000.5.8f1\Editor\Unity.exe`.
- Portable Unity 6.3 LTS `Tools/Unity/6000.3.21f1` remains retained, but cannot open the current project manifest because `com.unity.modules.physicscore2d` is unavailable in that editor generation.
- Windows x64 Mono development player for current PoC.
- .NET SDK 8.0.403, Git, CMake, Rust 1.96.0, Node 24.14.1, and Python 3.14.4 available on host.
- Eclipse Temurin JDK 21.0.12.8 installed for Ghidra; unrelated host Java 26 remains available.
- Ghidra 12.1 (`ghidra_12.1_PUBLIC_20260513.zip`), official SHA-256 `aa5cbcbbf48f41ca185fce900e19592f1ade4cd5994eb6e0ede468dac8a6f302`.
- `KamiModTools/agf2bmp` and `KamiModTools/exs4alf` retained as evidence/reference utilities.

Unity release/support reference:
https://unity.com/releases/unity-6/support

Current project editor release:
https://unity.com/releases/editor/whats-new/6000.5.8f1

Retained portable editor release:
https://unity.com/releases/editor/whats-new/6000.3.21f1

Official command-line references:

- Editor arguments: https://docs.unity3d.com/Manual/EditorCommandLineArguments.html
- Command-line player build: https://docs.unity3d.com/6000.0/Documentation/Manual/build-command-line.html
- Player arguments: https://docs.unity3d.com/Manual/PlayerCommandLineArguments.html

## Pinned research repositories

- `Tools/Eushully-Decompiler`: `21da1e80b992241027737b67310fa999690f02c1`
  - https://github.com/Kelebek1/Eushully-Decompiler
  - Useful: AGE BIN disassembly/reassembly and ALF format research.
  - No repository license file found at pinned revision. Treat as research-only; do not copy code into shipping runtime.
- `Tools/EushlatorV2`: `67a099b807a664488a0a0a356ba2687b83e05e6c`
  - https://github.com/ArsArcanumb/EushlatorV2
  - Useful: script extraction/decompilation pipeline and translation-oriented validation.
  - No repository license file found at pinned revision. Treat as research-only; do not copy code into shipping runtime.
- `Tools/Eushully-Bin-Editor`: `2393502f85e6d8466258cfa8c6c8c84a923d9f10`
  - https://github.com/moistmossyroc/Eushully-Bin-Editor
  - Useful: tested SYS4 ALF index parser, BIN parser/opcode models, round-trip tests.
  - License: MIT (`Tools/Eushully-Bin-Editor/LICENSE`). Preserve notice if code is reused.

## Local reproducible tools

- `Tools/LegacyProbe`: small .NET 8 SYS4 index reader. Lists or extracts only matching ALF entries; `#0x44F3`/`#17651` selects exact global ordinal. It avoids bulk extraction and never writes into source game folder.
- `Tools/Probes/VfsEntryProbe`: read-only .NET 8 single-entry inspector linked to production VFS/index/legacy-image code. Reports resolution source, byte length, SHA-256, header bytes, and BMP/tagged-ACGF/untagged-ACGF dimensions without extraction. `--list-init` lists INIT/INIT2 archive scripts in exact SYS4INI ordinal order.
- `Tools/Automation/Run-TitleTest.ps1`: launches built Unity player hidden, runs title/VFS/prologue/Back checks, captures title and diagnostic PNGs, writes result and log, then exits. `-GameData` is optional so automatic local-data discovery can be tested.
- `Tools/Automation/Build-And-Test.ps1`: builds the Windows player in editor batch mode and immediately runs the hidden title regression.
- `Tools/Automation/Build-OpcodeInventory.ps1`: inventories opcode counts and argument-type patterns across pinned scripts.
- `Tools/Automation/Build-Sys4ArrayInventory.ps1`: inventories every inline `0x64` footer array with bounds, signed ranges, hashes, and destinations.
- `Tools/Automation/Dump-Sys4InstructionWindow.ps1`: decodes a bounded byte-offset window using the pinned opcode catalog; used to map callbacks and exact hit-test operands without modifying scripts.
- `Tools/Automation/GhidraScripts/ExportOpcodeBatch.java`: exports neighboring native dispatch handlers in one headless analysis run.
- `Tools/Automation/GhidraScripts/DumpNativeEvidence.java`: exports one renderer callee's references, body, and decompilation; it can be repeated in one headless command for a call-family batch.
- `Tools/Automation/GhidraScripts/DumpMemoryValues.java`: exports exact bytes and little-endian float/double interpretations for native constants; used where decompilation hides literal values behind addresses.
- `Tools/Automation/GhidraScripts/DumpInstructionWindow.java`: records bounded disassembly around exact native evidence addresses.

Verified on 2026-08-15: Unity Personal licensing, editor batch compilation, Windows player build, headless launch, legacy bitmap decoding, six handler activations, and deterministic visual snapshot all passed. Evidence is under ignored `Ported Game/TestArtifacts/`; see `Doc/TitleScreen.md`.

SYS4 Shift-JIS support uses Unity's pinned Mono `I18N.dll` and `I18N.CJK.dll`. `Ported Game/Assets/csc.rsp` references copies owned by `Tools/Unity/6000.3.21f1`; project API compatibility is `.NET Framework` (`NET_Unity_4_8`). Player build packages both assemblies, verified in `Build/KamidoriPort_Data/Managed/`.

Latest native presentation export is `Tools/Artifacts/OpcodeBatch/native-presentation-batch/`: handlers `0x078`, `0x08B`, `0x197`, `0x2BD`, summary inventory, and font-rebuild helpers `0x00452320`/`0x0044EFE0`. Reproduce it with `ExportOpcodeBatch.java`; artifacts remain generated evidence, not source assets.

External-call evidence is `Tools/Artifacts/OpcodeBatch/native-call-script/` (`0x003`, `0x005`, loader `0x0040E6B0`). `Tools/LegacyProbe ... '#0x44F4' Tools/Artifacts/CallScript` creates read-only generated probe copy of `GSMES.BIN`; never extract into either original-game folder.

Tooltip/message evidence is `Tools/Artifacts/OpcodeBatch/native-gsmes-tooltip/`: handlers `0x06E`, `0x06F`, `0x07F`, `0x1B5`, external exit `0x02`, and generic destination helper `0x00426750`. Runtime proof uses the translated loose `Ported Game/Original Game/patch/GSMES.bin` only through read-only VFS resolution; generated evidence remains under `Tools/Artifacts/`.

Begin Game transition evidence is `Tools/Artifacts/OpcodeBatch/native-begin-game-boundary/` (`0x21C`, `0x238`, `0x24E`). `Tools/Artifacts/BeginGame/` contains generated read-only `UNITECH.BIN` probe plus opcode inventory. Reproduce resource probe with `dotnet run --project Tools/LegacyProbe/LegacyProbe.csproj -- "Ported Game/Original Game" "#0x122" "Tools/Artifacts/BeginGame"`; never extract into original-game folders.

UNITECH lookup evidence is `Tools/Artifacts/OpcodeBatch/native-unitech-lookup/` (`0x12C`, `0x1B0`), backed by shared resolver/writer exports `Tools/Artifacts/OpcodeBatch/array-resolver.txt` and `array-lookup-core.txt`. `Tools/Artifacts/BeginGameNext/` is generated read-only probe output resolving `0xD1` to `CALCCC.BIN`; it is evidence only, not distributable source data.

String-assignment evidence is `Tools/Artifacts/OpcodeBatch/native-string-assignment/`: `0x192` handler `0x0042C950`, shared reader `0x00425750`, and destination writer `0x0042C600`. `Tools/Artifacts/BeginGameNext/calccc-opcodes.csv` inventories the generated read-only `CALCCC.BIN` probe (17 distinct opcodes, SHA-256 `CE198812DD6236DBC104FF99CDBEE005A2DCD633F7233EF9C76CAAE694560824`).

CALCCC zero-fill evidence is `Tools/Artifacts/OpcodeBatch/native-copy-to-global/`: `0x6C` handler `0x00427B10` plus encoded-zero helper `0x004052E0`. Handler naming follows recovered semantics (`zero-integer-block`), not older upstream `copy-to-global` label.

Example selective probe:

```powershell
dotnet run --project Tools/LegacyProbe/LegacyProbe.csproj -- "Original Translated Game" "SO00" "Tools/Artifacts/Title"
```

## Acquisition rules

- Pin versions/commits before use.
- Store installers under ignored `Tools/Installers/`.
- Store generated extraction/trace output under ignored `Tools/Artifacts/` or `Ported Game/TestArtifacts/`.
- Preserve upstream license and notice files.
- Never execute writer/recompiler tools against `Original Translated Game/`.
