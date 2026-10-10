# Outer header lifecycle — 465

Raw PE versus frozen Ghidra audit covers382 instructions,38 direct calls and34 branches across native dispatcher5489F0, identification548590, comment548660, byte reader548310, comment init548340, comment clear548360 and bitreader init56E830. Native register ABI is preserved: identification uses EDI info/ESI reader, comment uses ESI comment plus stack reader, byte copying uses EAX count/ECX destination/EBX reader.

Actual types1/3/5 and six-byte format signature now dispatch through native identification, comment and setup parsing, then native shared construction and complete populated retirement. Identification supplies channels/rate/bitrate/block sizes; no prepared identification fields are transplanted. Synthetic comments contain owned numeric bytes only, including zero lengths and empty entries. Native/public full owner records, nested arrays and opaque bytes agree; independent checks cover identification fields, comments/terminators, allocation sizes/order and destruction order.

**Agent test: PASS twice — 232 cases:36 valid shared graphs,32 controlled invalid cases,164 incomplete identification/comment prefixes. 5,757,288 compared bytes per run.** Output hash `6271EF39DE115A49A00B559CC7F7DFC465FD0DF6394FDEDCB13A62240FAAF968`. Evidence `Tools/Artifacts/CombatC3Animated/NativeOuterHeader465ErrorCompared/identity.json`; exact build `NativeOuterHeader465ErrorBuild/identity.json`.

Controlled errors cover version, channel/rate, short/long block ordering, framing, signature, BOS, unknown packet type, missing prerequisite identification/comment, duplicate identification, NULL packet and absent info setup. Distinct native error codes −129/−132/−133/−134 match public output. EOF probes are bounded complete-length prefixes of owned identification/comment packets; unsafe arbitrary setup tags/EOF and huge positive comment allocations remain excluded.

Comment clear requires a non-NULL context. Native's apparent NULL guard skips frees but still reaches its four zero stores; public1.0 likewise performs memset outside its guarded body. Tests preserve this contract rather than inventing NULL safety. Negative byte-copy counts, repeated successful comments on already-populated comment owners, allocator failure, floor0, encoding and already-decoded-book reuse remain excluded. `pcmret` entries remain unknown; only defined fixture poison preservation is tested.

One static audit failure retained: empty register name expected `''`; Capstone returns `None` for absent index. Corrected pinned audit validates that representation. No465 build or executed probe failures. Initial narrower successful build remains retained; final error/independent-byte checks use a fresh exact build.

No original process, original media/text inspection, AppData, live audio/persistence/Unity/production or C3 acceptance. Protected files and Shipping179 unchanged; factory off, C3 open, C4 gated.

Next: feed genuine synthetic Ogg stream packets through native outer headers/shared ownership and proven synthesis/overlap/PCM, without public-prepared graph replacement. Then integrate the portable decoder with live audio owners and canonical startup.
