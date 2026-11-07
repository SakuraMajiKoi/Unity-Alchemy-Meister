# Five ordinary raw integer string routes

Tags 0, 3, 6, 9 and 12 in raw reader `418FF0` now share a composed signed-decimal/fullwidth contract. [3536 guarded fixtures](raw-integer-string-five-routes-codex-ea47549886b540baa26327fd5e0d7b50/result.json) pass: tag 0 has 208 states and each other tag 832. Independent source/result review by string_prefix_dispatch_review passed without execution or export access. The formatter, normalizer, API success bridges and source identities are unchanged from the [two-route proof](RawIntegerStringFullwidthJoin-Codex-2026-10-14.md).

| Tag | Bank and payload contract | Published cell pointer |
|---|---|---|
|0|Immediate signed-32 payload|Unchanged|
|3|Pointer at VM `57F20`; encoded DWORD at bank plus 4 times payload index|Unchanged|
|6|Pointer bank at VM `57F38`; entry points to encoded DWORD cell|Global `5C8410` becomes selected cell|
|9|Pointer at VM `57FD4 + 120*frame`; encoded DWORD at bank plus 4 times index|Unchanged|
|12|Pointer bank at VM `57FE0 + 120*frame`; entry points to encoded DWORD cell|Global `5C8410` becomes selected cell|

Each encoded bank value uses `ROR25(ROL11(encoded) XOR key)` with key at VM `593AC`. Decoded signed bits feed actual `5585BC`/`558502` decimal conversion, then actual `4181F0`/`404E40` normalization. The final pointer is borrowed global scratch `5C8420`; tested output lengths including NUL are 3..23 bytes. A normalizer temporary is copied and released under matching nonnull/zero-init/success API bridges before return. The fullwidth Unicode/CP932 oracle applies only to these decimal digits and minus; broader normalization remains byte-rule based.

The fixture matrix has 13 values, two frames, two selectors, two temporary pointers and two volatile profiles. Non-immediate tags additionally have two keys and two indices. Scratch-and-guard storage is compared across 1040 bytes; selected frame/packet/key/bank/table/cell/selector/IAT/dispatch-seed words and publication-neighbor guards remain unchanged. Direct-bank and immediate routes preserve the publication sentinel. This is not a whole-VM memory proof. The outer RET4 and pre-return ESP are checked, but the pop and return-slot preservation are not executed/proved in this model.

All input domains, ordinary API outcomes and CALL/RET bridges are explicit assumptions. Other tags, float formatting, literals/storage ownership, bounds and invalid/error paths, object reader `425750`, scratch reentrancy/epochs and canonical managed/player integration remain open. No native/original/API/host execution, restricted dependency or exhausted review was attempted. This strengthens C-013 without accepting a whole opcode or changing the 68/437 ledger.

Reproduction: `C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_raw_integer_string_five_routes.py'`; it writes an exclusive fresh UUID artifact. No unchanged earlier test was rerun merely for coordination.
