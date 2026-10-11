# CombatC2j CALCDMG stored-roll trace

## Scope and finding

This audit follows one complete, recorded numeric `CALCDMG.BIN` call reached from BTL. It is a battle-calculation slice, not a full animation/exchange/return route. The capture records 31,017 CALCDMG instruction events with initial RNG state `2888055511`, phase `10`, and draw count `5158`. On this captured call, two stored rolls are read at table row `global-int[0x538C3] = 10`, columns 0 then 1. Each read is followed by cursor increment and modulo-20 store. No opcode `0x60` occurs in the call trace, and seed, phase, and draw count remain unchanged on every recorded instruction row.

The source inspection identifies the producer opcode `0x60` as a gameplay CRT draw. In this trace, the stored-roll `0x12C` reads are consumption from the existing table; they do not advance that CRT stream. The evidence does not establish when or by which earlier route the two cells were filled.

## Pinned sources and evidence

The read-only `VfsEntryProbe` resolves BTL and CALCDMG as loose entries, and COMMITBTL from the DATA1 archive. The original and ported game roots both resolve the same bytes:

| Entry | Length | SHA-256 | Resolution |
|---|---:|---|---|
| BTL.BIN | 86,728 | `8687a3d9f18fa8f114e8b01fa010286f0c99cb012f22e3146d845c9c4e1d4404` | OriginalLoose |
| CALCDMG.BIN | 22,720 | `d47f30b8afa9ddf5382b73d0dc790a29e7379c8b632336c20c7880460a0f78a9` | OriginalLoose |
| COMMITBTL.BIN | 9,484 | `487a225012c8ce579b956025e579a2cfd43d15073fed29c01a9ec719c1abd8b3` | OriginalArchive, DATA1.ALF offset `0x2DCEE168` |

The matching conversion-manifest entries are `ENG_Patched/BTL.BIN`, `ENG_Patched/CALCDMG.BIN`, and `ALF_ORIGINAL/DATA1/COMMITBTL.BIN`. Their numeric listing hashes are respectively `c0969d75f545024ae82fc51670905e38c06e7398ee600bf1d6d5ff00c78b71d6`, `81800583c7edeabbe66c99dd9929cea5330948ca31e4591a038bc9b7e848256d`, and `359b789b9a679bee0eadecf51f88384cfa97d0119567416ce306ff887f10babd`.

The dynamic evidence is `Tools/Artifacts/CombatC2j/Verified/CallerObserved/TraceFinal/exchange-calculation-trace.json`, SHA-256 `439158fce1e226f71a674c0f453e6599e6ab62e62b3c9e35b116cea461618b5f`; its paired input snapshot is SHA-256 `056907de2acfdac780e24006f4d1f9e6bd334b35c2ba9c396689ed6d6cc9fbe03`. The trace producer `Tools/Probes/CombatBoundaryProbe/ExchangeCalculationTrace.cs` is pinned by SHA-256 `8ba792526dbcaf85d82f9d17f93331e62507a857096f67ac776149b3b054856a`. That source captures the actual BTL call at byte `0x5680`, begins the input snapshot at CALCDMG byte `0x3C`, records the complete CALCDMG run through exit, and checks a disposable clone against the actual result and RNG state.

The probe identity is independently pinned: `VfsEntryProbe.exe` SHA-256 `209ac833ee326fff7f731a0b1c0c02f980637b2531adc25f2e677bb7fd3c721b`, DLL `691623779ce1639425e762ffab71feae34af84bbd734643961c27c4ef1a74552`, and source `Program.cs` `7b7cddbfcffe4ded05ac31dab900f0abfd09114c7b853e00295597832480b411`. The probe was invoked with only root and logical ID arguments, no output-file argument, and an eight-second timeout.

## Ordered route evidence

1. BTL byte `0x5680` calls numeric resource `0x3435` (`CALCDMG.BIN`).
2. CALCDMG byte `0x4698` executes opcode `0x12C` with base `global-int[0x4F9DC]`, row `global-int[0x538C3]`, stride 20, and column `global-int[0x534D4]`. The dynamic operand snapshot gives row 10 and column 0.
3. The result is copied through the pointer at byte `0x46C4`; byte `0x46D8` computes cursor+1 and byte `0x46F4` stores that value modulo 20.
4. The recorded path executes the comparison and conditional branch at byte `0x472C`, then reaches target block byte `0x4884`. The alternative lookup at `0x47B8` is absent from this call trace. This documents the observed branch outcome without assigning a higher-level meaning to the calculation predicate.
5. CALCDMG byte `0x4898` performs the next `0x12C` lookup against the same base and row, with dynamic column value 1. The result is copied at `0x48C4`; byte `0x48D8` increments the cursor and byte `0x48F4` stores modulo 20.

The trace contains these six related byte offsets in this order: `0x4698`, `0x46D8`, `0x46F4`, `0x4898`, `0x48D8`, `0x48F4`. The static listing also has other base references in CALCDMG; this recorded call executes only the two lookup/update groups above. It does not run the COMMITBTL or FIELD producer.

## Producer boundary and unresolved conditions

The independently pinned COMMITBTL entry contains a 20-cell opcode-`0x60` producer loop, but no evidence in this CALCDMG trace shows COMMITBTL being called. The effective FIELD script contains a separate conditional 50×20 producer. Its gate compares `global-int[0x4FDCB]` with literal 1: equality yields a nonzero result that selects the `-1` fallthrough in `jcc`, so equality enters refill; zero branches to `label_000094A4` and skips refill. The CALCDMG input snapshot also contains `global-int[0x4FDCB] = 1`, but FIELD is not part of the traced call, so this does not prove FIELD ran or produced the cells consumed here.

The first cursor operand seen in this call is zero, but the input snapshot does not contain a direct entry for cursor global `0x534D4`; no initialization or reset cause is inferred. The trace covers VM instruction events in CALCDMG and a separately checked disposable clone. It does not observe native calls outside that VM event stream, concurrent engine threads, an earlier table refill, or all steps of the full battle exchange. Route-level CRT draws outside the recorded call remain unknown.

## Reproduction

From the workspace root, run:

```powershell
python "Doc/Game Systems/RNG/Routes/audit_c2j_calcdmg_route.py"
```

The audit verifies pinned evidence/source hashes, probes BTL/CALCDMG/COMMITBTL in both data roots without writing an extracted file, checks numeric instruction listings at the call/read/cursor offsets, and checks only numeric RNG and typed-operand fields in the recorded trace. It does not scan script TXT corpora or decode message/dialogue content. Expected output is four `PASS` summary lines.
