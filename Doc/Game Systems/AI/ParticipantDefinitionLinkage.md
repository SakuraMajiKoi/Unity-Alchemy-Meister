# Participant index versus definition ID: numeric linkage audit

## Result

The first-battle record `unit 10 / definition 761` is a runtime participant index joined to a separate native definition ID, not a single identifier with two labels. The clearest authored structural route is SETEN's indexed 14-cell copy: source definition row `GInt[0x2BEB7C + GInt[0x2A9B8B]*14]` is copied to runtime participant row `GInt[0x54062 + GInt[0x2A9B89]*14]` (SETEN words `0x12A`, `0x13A`, `0x14A`; existing table audit). The first-battle CALCDMG capture records participant 10 with definition 761, and its runtime record/effective-stat values are separately present. This falsifies `participant index 10 == definition ID 10` for that fixture; it does not establish that every participant/definition pairing is one-to-one or recover the exact earlier spawn instruction that supplied these two arguments.

## Pinned numeric sources

| Input | Identity and relation |
|---|---|
| Runtime RTINIT logical ID `0x4510` | `VfsEntryProbe` source inspected: two-argument invocation resolves and hashes only; no output-file argument, so no write path. Probe resolves `OriginalLoose` `Ported Game/Original Game/RTINIT.BIN`, 68,152 bytes, SHA-256 `6CF42D9AA1F05132184CB3FE63970A625E02337073F8DAE67ACEF06B27658841`. This equals the `ENG_Patched/RTINIT.bin` source SHA-256 in `_bin_conversion_manifest.json` and the corresponding local readable numeric source. |
| Runtime EBINIT logical ID `0x4508` | Probe resolves `OriginalLoose` `Ported Game/Original Game/patch/EBINIT.BIN`, 400,156 bytes, SHA-256 `B1B935F22F5090650FDAB320788645143184FC1F2B0C8814DE629539D71C0528`. Equals `Doc/Readable_BIN_Files/ENG_Patched/patch/EBINIT.bin` SHA-256. |
| SETEN logical ID `0x4434` | Probe resolves `OriginalArchive` DATA1.ALF entry, 7,624 bytes, SHA-256 `95D63C449231FDF7D40CE8CB7B1825A8270196EEC5310E42EAF87C7BB64ED3AC`, equal to `ALF_ORIGINAL/DATA1/SETEN.BIN`. Numeric window words 298, 314, 330 is independently available in the `SETEN` readable disassembly. |
| SETEN definition/runtime copy schema | `Doc/Readable_BIN_Files/Docs/kamidori-databases-analysis.md` documents words `0x12A`, `0x13A`, `0x14A` and bases; runtime-table index independently records base `0x2BEB7C`, stride 14, consumers INFO5/SETEN/UNITECH. |
| Actual first battle | `Doc/CombatExchangeDryRun.md`, captured CALCDMG input: actor participant/definition `1/1`; target `10/761`. It records numerical class/equipment and 14-cell effective-stat rows independently from those IDs. |

The probe implementation at `Tools/Probes/VfsEntryProbe/Program.cs` was inspected. Its no-write path is the 2-argument numeric-ID case: it calls `ResolveNumeric`, `ReadAllBytes`, and prints provenance, length, hash and a bounded header. The 3-argument branch is the only output-file write path and was not used. No native game execution occurred.

## Authored EBINIT row writes

I parsed the effective patch EBINIT bytecode as numeric instructions only. The reproducible projection is `project_participant_definition.py`; it checks both source hashes and prints opcode `0x55` literal writes only when the typed integer destination lies in the 14-cell definition matrix and the row is 1 or 761. It does not decode string references or run scripts. The values below are raw column indices; no unproven semantic column labels are added. `—` means no literal write was found for that row/column in this selected program, not that the runtime value is zero.

| Definition ID | c0 | c1 | c2 | c3 | c4 | c5 | c6 | c7 | c8 | c9 | c10 | c11 | c12 | c13 |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 10 | — | 9 | 6 | 5 | 5 | 7 | 8 | 3 | 24 | 18 | 10 | 19 | 10 |
| 761 | — | — | 8 | 3 | — | 1 | 2 | 1 | 1 | — | 12 | — | 15 | — |

The 14-cell stride is the structural schema; field meanings remain unknown apart from existing narrowly attributed cross-checks for definition 1. Source byte offsets for selected literal writes (header is 60 bytes; instruction body word offsets are word indices) are recorded in `participant_definition_rows.json`; all stored row values and raw write words can be regenerated with the script. Row 761's sparse writes are not interpreted as implicit zeros.

The bounded SETEN numeric slice at words 298 and 314 contains `0x12C` lookups from base `0x2BEB7C` and `0x54062` respectively, each with width 14; word 330 has the 14-cell copy opcode. The existing table analysis supplies the interpreted source/runtime row formulas. I did not infer additional local-pointer state from those raw words. A static text-free slice cannot prove a particular spawn site's inputs were 761 and 10; the actual combat input bank capture is the evidence for that fixture's pair.

## RTINIT relevance and frontier

The selected patch RTINIT source is hash-matched, but this audit did not find an authored/runtime link from its routine registry to the first-battle pair `10/761`. The file index classifies RTINIT as initialization/definitions, and database analysis describes it as a numeric routine registry with unresolved provider selectors/parameters. Thus RTINIT identity is pinned for the question, but neither its presence nor its ID/name proves that it selects the enemy action. No claim that RTINIT causes, ranks, or targets the participant is supported here.

## Reproduction and limitations

Run `py -3 "Doc/Game Systems/AI/project_participant_definition.py"`. It reads only the two numeric BIN inputs and the opcode arity JSON; it writes its small numeric result beside itself. Expected hashes are asserted before decoding. The output also preserves a partial scan of the two selected rows and distinguishes an absent write from a zero write. This is a static authored-data projection, not native runtime execution or a claim that every EBINIT write executes in the first-battle route.

Failed/limited searches: no checked-in standalone normalized runtime participant/definition join table was found in the consulted runtime-table index; those indexes prove access formulas, not row contents. The readable file index has no authored label that equates participant slot 10 with definition 761, and no such label is relied upon. The exact STINIT/SETEN spawn call that introduced this pair remains the next producer frontier. The available evidence does establish separate ID domains and the SETEN copy mechanism, while the observed battle capture establishes this particular pairing.
