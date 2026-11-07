# Ordinary 0x13A/0x2DA indexed record registration

The two registered handlers write the same seven-DWORD,28-byte inline records. With VM receiver V, prepared frame F and operand1 index I in0..10, record address is `V+5940C+28*I`.0x13A evaluates integers1..6 and stores operands2..6 into words0..4, then clears words5/6.0x2DA evaluates integers1..8 and stores operands2..8 into all seven words. These are verified normal local store contracts under supplied operand-reader returns. Their numerical-glyph names and field meanings remain secondary hypotheses until a native consumer is verified.

| Contract | 0x13A | 0x2DA |
|---|---|---|
| Registered handler |41FAE0|4234E0|
| Fixed catalog pairs / instruction bytes |6 /52|8 /68|
| Progress at V+120*F+58014, before reader1 |13|17|
| Reader call order |1,2,3,4,5,6|1,2,3,4,5,6,7,8|
| Record words0..4 |Reader results2..6|Reader results2..6|
| Words5/6 |Both zero|Reader results7/8|
| EAX at normal plain pre-RET |0|Supplied last-reader result|

The record fields are published incrementally: before readerN, fields corresponding to prior data operands are already stored. Gathering all operands before updating the record is not equivalent if a reader observes those bytes. The guard checks this ordering at each supplied reader boundary, as well as the final image. No helper or host action beyond the supplied integer reader occurs on the tested normal paths; opaque calls on other paths remain unexecuted and unknown. This does not characterize the actual reader's own side effects.

Fresh reviewed profile `CodexNumericGlyphRegistration`, SHA-256 `b9117b31fa5de6f88351c4523674ef5a606ad31a49712ad47e65dac07ce3dd0a`, collects only512-byte windows at the two registered entries. Live attempt `9eb6b5a939684319908da2740a3acd5d` completes PASS with owned exit0/no active descendants, unchanged research metadata/input/source pins, repeat equality and no analysis/function creation/decompiler/seeds or call/data/string/vtable/provenance follows. Export SHA-256 `90d1545f04c9f49ab6cdc3873c268a728fa12b281c2e4ed32659e39927a8f38c`. Strict result `numeric-glyph-registration-exact-export-codex-11f79ebd18454e09ad41c307bcabbf80/result.json` matches127 primary sites:61 and66, no unresolved local edges. This is a numeric collection, never original-game or native-instruction execution. The trusted application mode is not an OS sandbox.

`project_numeric_glyph_registration_guarded_r2.py`, SHA-256 `64a9b3dcf1198add955267cf4590b730f6ec3dcb89f5977b6190b95eab15c87f`, passes1056 states,528 per handler, with7392 supplied reader calls. The product covers every prepared index0..10, two VM addresses/stacks/frames/volatile profiles and three DWORD patterns. It compares all11 seeded records plus side guards, frame176 bytes and selected global bytes exactly; all reads require prepared bytes and the final keyset must not gain an address. Entry32/lower16 stack values, ESP, nonvolatiles and plain pre-RET are checked; other scratch-stack values may change. Result `numeric-glyph-registration-guarded-r2-codex-d5f4f00d38d6436f8a62fce89b5e4613/result.json`. Source-only review supports internal checks; it does not verify native results or create an independent oracle.

Retained failures and method limits:

- The initial boundary probe expected a first opaque normal helper. It returned normally instead, falsifying that assumption before any unknown callee. Failure `numeric-glyph-registration-boundary-codex-bb53b89fb6bb4a648ddb39d08f8209f9/failure.txt` and source remain unchanged. Fresh R2 observations record direct stores, not helper semantics.
- The first guarded model guessed13A EAX=28*I. Its actual run failed that assertion. Localized return-relation observations then falsified both7*I and28*I at nonzero indices; a conservative primary GPR audit independently represents the normal return as known zero. The source-reviewed fresh guarded R2 asserts0 using that source-backed correction; no native expected value was changed merely to fit a run. The wrong equation and failed source/results are retained. That failing run did not log its current loop tuple, so its exact failing case is not claimed.
- The localized return observation source actually uses indices1/10 despite an inherited0/10 scope string. Its explicit observations and source define the domain; the inaccurate string is preserved and qualified by `numeric-glyph13a-static-return-codex-cd7c2ed3e3b54f608cce0ce1b48f2e48/result.json`. Static aliases are conservative GPR facts with supplied callee preservation, not memory or full ABI proof.

Readable indexes and conversion manifest were consulted first. `audit_numeric_glyph13a_field_site.py` passes seven structural fixtures and matches the current two English FIELD candidate hashes to the manifest read at that run. Both have one selected13A site at physical byte2EEBC/Readable wordBBA0, six immediate tags and52-byte framing, with identical instruction/value hashes. It retains no operand values or listing text. Result `numeric-glyph13a-field-site-codex-7841fec6fc0f4c7eb90ff2413b89a916/result.json`. The manifest itself is reported by hash rather than previously pinned by the auditor; this proves consistency with that observed snapshot. It is not a complete parse, next-PC/dispatcher proof or live Mods/Remaster VFS selection. Catalog counts1/66 are retained effective-corpus counts, not native execution counts. No fresh2DA authentic site was inspected.

OpenMaid `VirtualMachine.AdvText.cs` calls these register-numeric-glyph-style and register-extended-numeric-glyph-style, associating fields with surface/atlas/digit dimensions and extensions. Its exact consulted source is pinned in the collection profile. Native direct stores agree with a seven-word registration record, but they do not independently prove those meanings, font/texture identity, draw equations, pixels, device/resource lifetime or timing. Do not import semantic names, defaults or bounds policy from OpenMaid.

Remaining: native consumer and field meanings, real operand banks and legal frame/receiver/record production, outside-domain/failure/diagnostic/return contracts, actual rendering/ownership/lifetime and canonical managed/player behavior. Only ordinary prepared indices0..10 were run. Historical restricted operations/outputs and all parked arithmetic/reporter/acquisition/type2/matrix/cache-growth/cursor-return/empty-removal boundaries remain excluded. No protected content, assets, API/host/original game execution, runtime/Claude edits, build/current user test or complete-opcode acceptance is included.

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_numeric_glyph_registration_guarded_r2.py'
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/audit_numeric_glyph13a_field_site.py'
```
