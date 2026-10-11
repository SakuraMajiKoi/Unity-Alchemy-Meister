# FIELD thirty-record eligibility and per-owner lists

The candidate list consumed by the [ungated weighted selector](FieldWeightedSelection.md) comes from FIELD words0x9BEC..0x9CC5. It scans **record IDs0..29**, rather than participant IDs1..49. Global `G2A9B8A` carries the record index here and cannot automatically be called a target participant. Effective FIELD `0x4547` is pinned to SHA-256 `0C93C6815A7B6903564000FF470D4C5854B5BAAC4C994CDDCDA81899E25CBFD4`.

| Base | Indexed role | Observed width/domain |
|---|---|---|
| G140996 | Owner/list-row index | Record IDs0..29; owner bounds unknown |
| G1409B4 | Comparison value against G43655[stage,owner] | One cell per record |
| G1409D2 | Bitmask checked at G320B | One cell per record |
| G1409F0 | Mode tested against literal2 | One cell per record |
| G140A0E | Signed weight and nonzero gate | One cell per record |
| G140A2C | Mapping value; zero excludes | One cell per record |
| G140B58 | Required flag indices | Width7, record-major |
| G140C2A | Forbidden flag indices | Width5, record-major |

The builder zero-fills50 local counts at0x3950 and scans records ascending. A zero weight skips the record before its predicate call. Nonzero weight invokes same-frame routine0x4ACB, fully recovered through its final return0x4BFA. It initializes local0x2F60 to0 and rejects in this order:

1. Mapping G140A2C[id] equals0.
2. Bit G320B of G1409D2[id] is zero.
3. Mode G1409F0[id] equals2 and G4A6D[G378B] equals1.
4. Any positive entry k in the seven required indices has G50D[k-1] unequal to1.
5. Any positive entry k in the five forbidden indices has G50D[k-1] equal to1.

Nonpositive index entries are skipped by signed >0. Flags use exact equality with1: value2 fails a requirement but does not trigger a prohibition. After all checks pass, local0x2F60 becomes1. The [native bit contract](../Opcodes/CheckBitContract.md) establishes normalization and invalid-index behavior; the caller's valid phase domain remains unknown.

After predicate success, owner o=G140996[id] and kind t=G1404AA[o] must satisfy `((1<=t<=4) && G43655[G378B*50+o]==G1409B4[id]) || t==5 || t==26`. Kinds5/26 bypass the equality gate. These are numeric table values, without accepted faction/turn labels. An accepted record is appended to local[0x2F8C+o*50+count[o]], then local[0x3950+o] increments. Each owner's list preserves ascending record-ID order. The pass ends with G2A9B8A=30. No RNG opcode occurs in the builder or predicate; the later selector draws from the summed weights.

Run `python -B "Doc/Game Systems/AI/audit_field_candidate_builder.py" NEW_RUN_NAME`. [builder-02/result.json](builder-02/result.json) covers83 raw instructions:33 builder plus50 predicate. It retains72 builder cases with an explicit mock predicate and144 cases executing the full predicate through actual call/return control flow. Cases cover kind boundaries0/1/4/5/6/26, comparison results, weight0/1/-1, mapping0/nonzero, enabled/disabled bit, mode/stage gates and flag0/1/2. List contents, counts and all30 predicate returns are independently checked. [builder-01/result.json](builder-01/result.json) preserves the mock-boundary-only proof.

Fixtures supply owner7 and phase2 explicitly, rather than claiming native defaults. Missing memory fails instead of receiving zero. No game/native/managed runtime, scene text or protected assets are executed or decoded. Native pointer, zero-fill, arithmetic and branch contracts come from the pinned evidence used by preceding FIELD studies; OpenMaid supplies no accepted field names. ADDEN/CHANGEEN/SELSTAGE references support an authored record-selection dependency without proving complete combat AI ownership.

Unknowns: field producer/initializer; owner/kind/mapping/mode meanings and ranges; full route cadence; downstream selected-record execution; phase/index validation and broader error effects. Keep this selector separate from BTRTN action weights and participant filters until native callers prove their relationship.
