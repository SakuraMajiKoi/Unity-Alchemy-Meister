# TITLE/SYSTEM4 opcode audit: `0x001`, `0x0B9`, `0x140`, `0x1BE`

Status: historical legacy batch implemented and tested 2026-08-31. Canonical corrections below supersede its B9/query descriptions; historical fixtures remain separate.

## Canonical correction (2026-10-08)

Native B9 publishes progress3 and completes pending fade **before** evaluating its operand, then always calls forced helper0046A1F0(track,0). B7/BF use00469E90(track,1), with equal nonzero-track/mode reuse. Evidence and managed/Unity scope: `Tools/Artifacts/CombatC3Animated/NativeBgm364Acceptance.json`. Canonical1BE requires the recorded shared Sound query owner; absent SFX requests do not establish physical slot11 playback. `Doc/CombatNativeSoundOwnership.md` records that boundary. These corrections do not close complete native TITLE/physical audio/persistence or C3 acceptance.

## Native contracts

- `0x001/0` (`0x00416A60`) throws native integer control exception `1` and never returns. Authored sites are TITLE's debug shutdown route and SYSTEM4's invalid execution-mode path. Managed VM stops with `EngineTermination`, records `EngineTerminationRequested`, and executes no following instruction.
- `0x0B9/1` (`0x0041E3B0`) publishes progress3, completes pending BGM fade state, evaluates one sound ID, then forces BGM through manager `engine+0xA4C2C` with loop mode `0`. This differs from `0x0BF`, which passes loop mode `1` and applies the separate voice-fade volume policy. Effective calls are TITLE `0x24`, STAGECLEAR `0x26`, and SC5300 `0x27`.
- `0x140/4` (`0x0042A870`) copies authored string operands two and three into bounded 256-byte buffers, evaluates integer operand four, calls AGE host command `8` with current script handle plus those three values, and writes the callback result to operand one. Corpus uses are TITLE `("BIN", "SC????.BIN", value)` and scenario/debug label lookup variants. Managed VM exposes this boundary as an injected `HostMetadataLookup`; missing host ownership is a hard invalid-operand stop, never a guessed result.
- `0x1BE/2` (`0x00429400`, helper `0x0048ABF0`) evaluates channel operand two, queries native 13-slot sound table `0..12`, and writes boolean playback state to operand one. Unready manager, absent slot, invalid channel, or inactive slot returns zero. TITLE polls channel `0xB` before continuing its timed menu loop.

Native exports and helpers: `Tools/Artifacts/OpcodeBatch/native-title-audit/`. Effective call inventory: `Tools/Artifacts/OpcodeCensus/effective-call-sites.csv` plus decompiled corpus call windows.

## Managed proof

- Parser now recognizes all four arities and semantic labels.
- Synthetic family test covers one-shot BGM/fade completion, active/missing/gated channel queries, exact host callback argument order/result write, missing-callback rejection, and non-returning engine termination.
- Exact Unity `6000.5.8f1` build succeeded.
- Full automated player suite passed under `Ported Game/TestArtifacts/title-system-opcode-batch/`.
- Foreground real-window pre-title/title regression passed under `Ported Game/TestArtifacts/title-system-opcode-visible/`: natural logo route, disclaimer-click logo bypass, opening click, original title composition, and live `BGM036.OGG` all remained intact.
- Mounted-archive census refresh (2026-09-30) retains `269/269` active native handler exports; ledger SHA-256 `D286795457F445BD9F53BBA36ABD4E169085886BCF0CD4D063045F707AE31489`.
- Refreshed managed registry reports parser `226`, VM direct references `210`, synthetic references `202`; SHA-256 `01582EBA6CE1C5144CFE4B367E71FD6A083F76B792A8913D00C8F7AA31FD0688`.

## Remaining boundary

`0x140` forwarding is proven, but game-specific command-8 lookup semantics still belong to the host/VFS metadata service. Implement its `BIN/SC????.BIN` and `LABEL/J` providers only after native/plugin or original-engine evidence proves matching, failure, wildcard, case, and return rules. Do not derive them from filenames or the observed returned constants alone.
