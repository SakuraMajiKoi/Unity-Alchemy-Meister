# Generic forward and backward byte-copy contracts

The reviewed bidirectional collectioncad47395f6c9460cbda77de6b6d4e86c completed PASS. Strict validation checks488 primary instructions, exactly30 audited seeds per fixed window, source/profile/input identity, repeat equality and completed owned processes. Each routine has244 rows. All original computed-dispatch markers and the external optimized-path marker remain in the export.

The actual instruction projection passes7,488 prepared states against independent whole-buffer snapshot expectations:

- 1,760 states with disjoint source/destination allocations.
- 3,936 states sharing an allocation and taking the generic forward path, including same-pointer and nonoverlapping subranges.
- 1,792 states taking the backward-overlap path.

Lengths cover every0..15 and selected16..264 boundaries, source/destination alignment variations and a prepared optimized-path guard word0/1. Whole768-byte buffers and guard regions, return destination, saved registers and a clear direction flag on return are checked. The backward path uses the observed STD/CLD instructions and primary-audited negative table indices. No opaque copy adapter replaces these executed local integer/byte/word/REP instructions.

There are128 explicitly uncovered optimized-external states: forward count>=128 with matching16-byte alignments and a nonzero guard. They are not passes. Guard initialization and the external implementation remain unknown. No real CPU timing, complete calling ABI, native/Unity integration or failure semantics are inferred.

This supplies a bounded copy/overlap contract for ordinary string append, insertion and move helpers. In particular, it strengthens the suffix-shift dependency that previous concat evidence kept opaque. Growth/free/allocator, complete high-level alias composition and unsupported/error outcomes remain separate contracts. The usage-limited independent erase/growth correction review is not replaced or retried by this byte-copy work.

[488-site strict identity](string-copy-bidirectional-seeds-exact-export-codex-2e191cccca614533afe10e67aab8f47b/result.json), [7,488 projected states and128 uncovered cases](string-copy-bidirectional-model-codex-6c294157997f4963884104f5153b66dd/result.json), [60 numeric dispatch targets](string-copy-bidirectional-tables-codex-91c381a2b2e2436994d3952d1a9442fe/result.json).

No game strings, assets, diagnostic formats or protected content were inspected. No original code, global cursor/input API, Unity process, native fault or restricted operation was executed.
