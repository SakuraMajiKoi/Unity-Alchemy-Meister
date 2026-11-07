# All437 native registrations: bounded code and dependency map

[Proof/map](native-handler-map-01/result.json): **PASS437 registrations,436 unique handler starts,21,486 decoded instruction sites**. [Reproducer](audit_native_handler_map.py) freshly hashes the original executable and native dispatch CSV, decodes executable-section bytes only, follows bounded direct branch edges and records helper calls without executing them. It does not read pointed-to strings, assets, runtime sources or protected scene payloads.

The single shared registered handler is416DD0 for0AF/1A8, independently agreeing with the [complete state-only proof](StateOnly0100AF19B1D521C.md). Each row links its native handler graph in the machine result. Graphs retain instruction addresses, direct call targets, indirect expressions, return sites, unresolved edges, numerical disassembly and window hashes. They supply investigation leads for all registrations, including the168 unused by the retained corpus.

| Direct helper target | Unique mapped handler graphs containing that target | Meaning established elsewhere or remaining lead |
|---|---:|---|
|4198D0|314|Integer operand reader; prepared integer paths verified, conversions/error dependencies open|
|426750|110|Integer-value writer; prepared scalar destinations verified, float/vector/error paths open|
|407AB0|52|Formatting/error construction boundary; full semantics not verified by this map|
|556EAE|44|Security-cookie checker; valid fast return verified in pointer projections, failure path open|
|5581E4|36|Exception-raising boundary; disposition/cleanup/route continuation open|
|4034F0|32|Unresolved helper lead|
|419C30|26|Operand helper lead; complete contract not verified by this map|
|44C8C0|24|Unresolved helper lead|
|4261A0|20|Address resolver; prepared scalar/record/preexisting integer-vector paths verified|
|418FF0|19|Operand helper lead; complete contract not verified by this map|

Counts are **unique handler graph occurrences**, not dynamic call counts, whole-program cross references or437 distinct semantic implementations. Each graph also records direct call-site frequency separately. This establishes the integer reader as the highest shared dependency target:314 of436 starts contain a direct call in the conservative decoded graph. Finishing that reader's conversion/error/array dependencies can unblock more opcode reconstruction than isolated catalog-name review.

34 registration graphs have unresolved edges under these conservative bounds; one has an unresolved indirect branch. **These figures do not mean403 fully verified functions.** Boundaries are next distinct registered start or4096 bytes, whichever comes first, with2048 instructions per graph. Calls are recorded and assumed to fall through solely for mapping; nonreturning errors, exception unwinding, indirect calls/jumps, tail calls, unregistered helper boundaries, overlapping instruction interpretations and missed data tables can invalidate apparent closure. Every out-of-window edge, trap/undecodable/budget condition or indirect jump remains explicit. Manager/dependency semantics, authored reachability, RNG order and current implementation are not inferred.

The map promotes **zero opcodes** to V. [Explicit verified reviews](OpcodeReviews.json) and [ascending index](../OpcodeIndex.md) remain authoritative for the narrower opcode-specific contracts. This map is original numerical code evidence for choosing further bounded investigations, not an implementation recipe or production acceptance proof. No failed run.

Reproduce: `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/audit_native_handler_map.py" <new-run>`.
