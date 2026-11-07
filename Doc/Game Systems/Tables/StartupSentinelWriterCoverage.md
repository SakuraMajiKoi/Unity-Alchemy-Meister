# Expanded startup sentinel writer coverage

The selected-field numerical writer inventory now covers **117 effective sources**:29 base sources from the [cold-field audit](cold-field-origins-01/result.json), one original INIT from [pre-INIT2 audit](preinit-sentinels-01/result.json), and84 append initializer children plus3 record0 autoruns from [append audit](append-sentinels-02/result.json). Each scope pins effective source bytes and matching Readable inventory; source count is inventory coverage, not full startup execution or gameplay acceptance.

Verified INIT4544 has exactly five numerical instructions: four literal global integer assignments at words0/5/A/F, then RET at14. It writes G429A=3,G4F9A6=3,G7EA39=500,G3612=1. It has no child call, selected sentinel mutation or RNG opcode. Thus INIT itself is excluded as a direct writer for the seven selected fields.

The append child IDs are taken from previously verified autorun03 call operands, not filename guesses:28 children per namespace. Metadata resolution uses root+numeric local ID+null extraction marker+AAI basename; relevant archived slices stay in memory. Loose precedence is independently matched to existing VFS where present. Only numerical instructions whose direct operands or statically resolved copy/fill spans intersect the seven targets are retained; opcode192 strings are skipped. No scene/dialogue/image/voice is opened.

Across all87 append sources, the only selected references are literal MOV registrations:

| Source | Word | Destination | Script ID |
|---|---|---|---|
| AUTORUN1 | 7C | G3D4281 | 01000231 |
| AUTORUN2 | 86 | G3D4282 | 02000115 |
| AUTORUN3 | 8B | G3D4283 | 0300024F |

No selected numerical writes/references were found in the84 children for skill0 group/priority/links, item0 skill grant/minimum/maximum range, or callback slots. Together with INIT2's base slot0 registration4524 and the [native cold0/capacity proof](ColdSentinelFieldOrigins.md), the literal selected profile therefore retains skill0/item0 sentinels0 and callback slots4..31 zero. These are conditional post-profile values, not a proof excluding computed/native writes or all startup descendants.

Full-state uncertainty remains: argument/pointer-derived destinations, unassessed opcodes/native callbacks, skipped string instruction side effects, INIT2's gated registered startup children, bank swaps/context restoration, later actor/item initialization, dynamic script registrations and actual execution/mount success. The absence of direct writes does not close those paths. The complete revision fixture's callback slots4..31 zero now have cold-allocation and expanded literal-profile provenance; their live value remains unmeasured.

Reproduce using unused names: `C:\Python314\python.exe -B "Doc/Game Systems/Tables/audit_preinit_sentinel_writers.py" preinit-sentinels-NEW` and `C:\Python314\python.exe -B "Doc/Game Systems/Tables/audit_append_sentinel_writers.py" append-sentinels-NEW`.

Retained append run01 and its source snapshot passed the same source/field equations. Run02 corrects the reused resolver's old six-source scope label to87; both runs remain. An exploratory filename regex matched many unrelated initializer index rows and produced noisy metadata output; a basename-exact filter replaced it. No failed native/runtime experiment occurred.

Next target: recover INIT2's gated G3D42E0 registered-child chain and native/string-effect write ownership before promoting the conditional sentinel profile to a complete startup state.
