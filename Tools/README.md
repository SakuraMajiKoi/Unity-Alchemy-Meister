# Tools

- `Unity/6000.3.21f1/`: pinned Unity 6.3 LTS editor/SDK.
- `Automation/`: hidden batch build, launch, interaction, and screenshot tests.
- `LegacyProbe/`: selective read-only SYS4/ALF inspection and extraction.
- `Eushully-Decompiler/`: pinned external script decompiler research.
- `Automation/Build-EffectiveSys4Corpus.ps1`: materializes/decompiles generated effective SYS4 corpus using runtime VFS priority; never writes game data.
- `Automation/Build-FullOpcodeCensus.ps1`: joins full effective call sites, native dispatch, catalog, and prior evidence into exhaustive ledger.
- `Automation/Test-FullOpcodeCensus.ps1`: headless completeness/priority/drift gate for census.
- `Automation/GhidraScripts/ExportOpcodeDispatch.java`: exports every initialized native opcode slot without bulk handler decompilation.
- `EushlatorV2/`: pinned external extraction/decompilation pipeline research.
- `Eushully-Bin-Editor/`: pinned MIT-licensed SYS4/BIN parser and editor research.
- `Ghidra/ghidra_12.1_PUBLIC/`: native AGE executable analysis and bundled offline docs.
- `Installers/`: ignored upstream installers/archives.
- `Artifacts/`: ignored generated samples, traces, and screenshots.

See `Doc/Toolchain.md` for versions, commits, licenses, and verified commands. Never aim a writer/recompiler at `Original Translated Game/`.
