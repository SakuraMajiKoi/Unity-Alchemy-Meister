# Scope thresholds, directions and retained action counter

Verified authored values: effective INIT2 (`0x4542`) writes direction X `(0,0,-1,0,1)`, direction Y `(0,1,0,-1,0)`, and resource minimum `(1,0,0)`. These close previously unknown initialization dependencies in [CALCSCOPE](CalcscopeComplete.md), rather than adopting its synthetic fixture constants as defaults.

[Reference census](scopeorigins-01/result.json) hashes six effective sources and inventories89 direct numeric global references, including neighbors and literal-address checks. Reproduce [audit_scope_state_origins.py](audit_scope_state_origins.py) with a fresh `scopeorigins-NN` argument. It parses indexed instructions only; negative reference findings do not exclude computed aliases, native loaders or other scripts. Runtime-table and database indexes were consulted first; OpenMaid's field-name metadata does not establish these meanings.

| Source | Effective SHA-256 | Indexed instructions |
|---|---|---:|
|SYSTEM4, archive|5849e286afea8defe5a8d7612330277433b4636b14f888290e437bde638ba7bf|505|
|INIT2, patch|a60b27687b52d51c06ecfb1371e3aea7393b45a21612bb3715992ef2970925f8|154|
|FIELD, patch|0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4|8563|
|REMOVECH, archive|e6797e1da6ef8ea81647077140cf4637a61d86f3a0976aaaded1ad74750a53e8|84|
|BTL, loose|8687a3d9f18fa8f114e8b01fa010286f0c99cb012f22e3146d845c9c4e1d4404|3076|
|USEITEM, archive|c4e99cee61ec2292b8aeff77337c2754cedaee96c4fd912f4bed1105a4b7fc33|255|

The census invokes the pinned two-argument read-only VFS probe for each ID and selects only Readable candidates matching effective hashes. It reads no footer strings. SYSTEM4 has no direct references to the four queried ranges in this scope; INIT2 has exactly the three integer-copy destinations below.

## Authored opcode64 arrays

| INIT2 instruction word | Destination | Length word | Length | Integer values |
|---|---|---|---:|---|
|1DA|G2A2D9A|34C|5|0,0,-1,0,1|
|1DF|G2A2D9F|352|5|0,1,0,-1,0|
|1E4|G2A2DA4|358|3|1,0,0|

Combined direction slots0..4 are self, down, left, up, right. Only the three payloads explicitly referenced by opcode64 were decoded as integer arrays; adjacent opcode192 text offsets were not followed. The arrays follow the indexed instruction end2D0 and are not instructions or text. [Value/slice audit](scopevalues-01/result.json) verifies exact copy tuples, length prefixes and every value, and freshly checks native63/64 handlers against the pinned executable through the [BOMBSEEK native audit](BombseekGeometry.md). It does not execute all INIT2 or establish fresh-session bootstrap reachability, immutability or absence of later mutations.

## G6380A counter: exact mutations

[audit_scope_state_values.py](audit_scope_state_values.py), fresh `scopevalues-NN`, verifies90 fixtures over six raw slices, comparing complete globals and preserved queue against independent equations. Actor alias G2A9B89 and selected actor G538C2 are explicit distinct selectors; fixtures set both to7. Copies retain their actual source/destination selectors.

| Owner / words | Verified equation |
|---|---|
|FIELD378..37C|Zero all50 G6380A cells through opcode6C|
|FIELD4D12..4D24|G6380A[G2A9B89] = G64139[G2D2843]|
|FIELD5EA5..5ECC|Read selected action G60C4A[G538C2]; G6380A[G538C2] = wrap(old + G3A4F48[action])|
|FIELD94F2..951B|If G6380A[L2F86]>0, decrement by1; otherwise preserve|
|FIELDA0F9..A104|Zero G6380A[G2A9B89]; next opcode60 atA105 is outside this slice|
|REMOVECH106..118|G64139[L2] = G6380A[G2A9B89]|

The decrement is inside FIELD helper94A8: participant IDs1..49, active bit0 required, then clear flags16/19 before the counter test. FIELD calls that helper at5378 before the later MVRTN/dispatch window. This call-site/loop ordering is static verified numeric evidence; complete phase cadence, preceding gates, save persistence and helper invocation count per turn remain unproved. Negative counter values survive the decrement and do not block CALCSCOPE's strictly-positive test. Addition wraps signed32, so overflow can remove its blocking effect. Restore/save equations show the counter travels with the reserve state rather than being inherently fresh zero on every deployment.

Strong inference: this is an action reuse-delay counter for type>=9 actions, because their scope eligibility requires counter<=0 and result4 adds an action-specific value that later decrements on active-participant passes. The role is supported by code, but its displayed label, enum classification and exact turn cadence are unknown. The database index reports40 direct G3A4F48 assignments with values3..5; that inventory is a lead, not an evaluated table/loadout specification.

No direct RNG occurs in the six verified slices. FIELDA105 immediately after the reset is a separate dynamic-bound draw; arithmetic/copy evidence cannot close its caller or global stream. No original process, runtime/test source, shared planning or protected-content files were altered. All results are new owned artifacts, and source hashes are retained.

Remaining dependencies: authored G3A4F48 table initialization and enum label; restore selector producer; whole helper94A8 path and status expiry effects; threshold/direction later writers; FIELD callback services/shared CRT. The associated [resource tick formulas](../Combat/FieldResourceTick.md) refine status and terrain contributions without inferring displayed names.
