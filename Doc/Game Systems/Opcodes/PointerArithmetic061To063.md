# Native pointer arithmetic061–063

[Native proof](pointer-arithmetic-02/result.json): **PASS2,400 composed cases**, freshly decoded complete opcode windows, actual integer reader4198D0, address resolver4261A0, pointer writers416900/416810 and the actual valid-cookie556EAE return path. [Reproducer](audit_pointer_arithmetic.py) reuses the unchanged retained arithmetic interpreter with explicitly declared added paths/NEG/REPZ RET support; the generated projection and both source identities are pinned. It never launches age.exe or reads game string contents.

| Opcode | Ordered native contract | Handler |
|---|---|---|
|061|Marker7; integer-read3; address-resolve2; pointer-write1 with positive offset|4277A0|
|062|Marker7; integer-read3;32-bit NEG of offset; address-resolve2; pointer-write1|4277F0|
|063|Marker5; address-resolve2; pointer-copy1|427840|

For061/062 the actual output is `(address2 + offset*scale(destination_tag)) mod2^32`. NEG itself wraps, so negating INT_MIN preserves80000000. **Destination tags6/12 select scale4; tags8/14 select scale28.** Source tag does not select this scale.063 copies the raw address with no scaling, encoding, referent dereference or scalar-value copy. Both writers accept these four pointer destination kinds on the proven normal paths and write the pointer-bank slot directly.

## Resolver and pointer-bank fields

| Operand tag | Native address resolution | Pointer destination bank |
|---|---|---|
|3|Address of encoded global integer atbank[index]|Unsupported here|
|6|Load raw pointer fromglobal integer-pointer bank[index]|VM+57F38|
|9|Address of encoded local integer atbank[index]|Unsupported here|
|12|Load raw pointer fromlocal integer-pointer bank[index]|VM+57FE0+120*frame|
|5|Address of global28-byte string record atbank[index]|Unsupported here|
|8|Load raw pointer fromglobal string-pointer bank[index]|VM+57F48|
|11|Address of local28-byte string record atbank[index]|Unsupported here|
|14|Load raw pointer fromlocal string-pointer bank[index]|VM+57FE8+120*frame|
|8003|Decode global integer entry as **vector object pointer**, return it when nonnull|Unsupported here|
|8009|Decode local integer entry as **vector object pointer**, return it when nonnull|Unsupported here|

Global integer and local integer banks/codec remain as specified for [050–05F](IntegerArithmetic050To05F.md). Global string-record bank isVM+57F30; local string-record bank isVM+57FDC+120*frame. The resolver does not inspect string record content on tags5/11; these are numeric record addresses only. For8003/8009, pointer resolution returns the vector object, not begin or element0. This differs from scalar integer reading of8003/8009. Do not silently implement the two helpers as interchangeable “get value” operations.

The resolver records operand2's value-address at native scratch5C9068, installs/restores FS exception linkage and verifies the native security cookie on normal return. Pointer-copy writer uses scratch5C7FF0; scaled writer uses5C7FF4. Neither scratch address is a logical game variable.061/062 pass two additionalFFFFFFFF values;063 also passes two. The verified normal pointer-bank writer paths do not use those trailing arguments; RET consumes them according to the native stack contract. Their meanings must not be invented.

Cases cross destination6/8/12/14, ten source tags, offsets0/±1/±7/INT_MAX/INT_MIN, frames0/7 and keys0/89ABCDEF.063 uses offset0 because it has no authored third operand. Independent equations check pointer values, complete prepared memory outside destination/marker/scratch/stack, nonvolatile registers, FS restoration and operand call order. Source/destination pointer aliasing and unusual raw-pointer values are not dynamically covered. It is valid to form a wrapped address here without dereferencing that referent; the proof does not imply later pointer access will be safe.

**Verified:** complete opcode-specific normal pointer contracts and listed resolver/writer paths, destination-selected scaling, storage field mappings, ordered marker and evaluation effects. **Unknown:** resolver allocation for null integer vector pointers, string-vector tags8005/800B and their conversion/callback effects, unsupported-tag exceptions, cookie failure handling, malformed addresses, dispatcher behavior, runtime implementation and composed alias cases. Allocation/error routes can add effects or RNG; this proof does not claim route-wide RNG closure. No strings or protected assets are viewed.

Retained [pointer-arithmetic-01 failure](pointer-arithmetic-01/failure.txt) was a generated-interpreter indentation error before native projection started. Its source/projection snapshots remain unchanged. Corrected02 passed; no native behavior was changed to satisfy the audit.

Reproduce: `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/audit_pointer_arithmetic.py" <new-run>`. Authentic numeric syntax is collected separately with `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/audit_pointer_opcode_sites.py" <new-run>`; it does not execute authored scripts.

[Fresh numerical sites](pointer-sites-02/result.json) corroborate061/063 in the12 selected scripts.062 has no site there and the retained full-corpus ledger records0 calls; it remains a verified registered native operation without fabricated authored usage. [pointer-sites-01 failure](pointer-sites-01/failure.txt) retained an incorrect collector expectation that all three must appear; its preliminary collector PASS is not a successful wrapper audit. Corrected02 records absence explicitly.

## Canonical implementation subset715

[715 implementation evidence](../../../Tools/Artifacts/Save715/component-result-B.json) adds ordinary same-kind string-address copies and native marker5 to canonical0x063, with78 focused pointer checks on715B. This implements part of the retained native contract above; it does not expand its native verification count. Native mixed-kind raw reinterpretation, dynamic string vectors, cross-context local owner identity and complete pointer persistence remain unimplemented/unadmitted. Fresh local string constructor and saved-source binding are documented separately in [owners715](../../NativeSaveOwners715.md) and [source binding716](../../NativeSaveSources716.md).
