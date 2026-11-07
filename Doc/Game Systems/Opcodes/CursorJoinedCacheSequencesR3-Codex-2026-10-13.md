# Joined prepared cursor cache sequences

The actual retained cache-scan prefix and front-removal/sufficient-storage append graphs pass76 distinct prepared memory sequences on shared cache/record memory. Each sequence invokes11 supplied operations:6 scans,3 front removals and2 appends. This produces456 scan,228 removal and152 append executions. There are264 cached-null hit observations across those sequences; observations are not distinct native executions or resources.

After every operation, the independent list oracle checks all66 DWORDs of every active264-byte record, start/end/iterator and first-match return. Both shifted and zero starts, initial lengths0/1/9/10/12, IDs42/17475, null/non-null handles and initial first/last/absent matches are covered. Empty removals preserve the destination; nonempty removals copy the old front and clamp the iterator upward. Two same-key appends retain the earliest remaining match, including a cached zero handle. Scans advance the iterator before comparing keys. Configured/active cursor owner fields retain their supplied sentinels through these three local graphs.

The scheduler and sufficient capacity are supplied. This does **not** validate the whole loader miss path, its eviction threshold, canonical initialization, compaction/growth, allocations, OS calls, file/resource lifetime, live cursor publication or errors. No helper with an unverified contract is replaced by a successful allocator or host adapter. RET is a stopping boundary; complete interprocedure ABI is not claimed. Prepared forward direction and valid DWORD storage remain explicit assumptions.

The helper export historically contains five incorrectly selected file windows. This model consumes **only** the independently primary-verified first two cache windows; other windows remain quarantined. Successful joins do not relabel the historical whole-export failure. Scan and helper source dependencies, numeric decoder and exports are pinned before use.

[76 shared-memory sequences](cursor-cache-sequences-r3-codex-ae365c1df4ef4225acd24affd3711595/result.json), [scan prefix](Cursor086LoaderContractsR2-Codex-2026-10-13.md), [front removal and append](CursorCachePopAppendContracts-Codex-2026-10-13.md). Reproduce with the known stdlib-only interpreter; a fresh artifact is allocated:

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_cursor_cache_sequences_r3.py'
```

No native/API/Unity execution, asset/text inspection, protected-content access or restricted-operation retry. These are scoped instruction projections useful for cache implementation tests, not complete opcode or production acceptance.

Correction: the initial104-label harness had8 duplicate one-record placements and an unrelated synthetic device/cache overlap. R2 separated the buffer and removed those labels but still counted20 unused-handle parameter duplicates. R3 deduplicates actual prepared memory, yielding76 states from96 remaining labels. Cache storage is0x600000 and device sentinel0x500418 stays42 after every operation. Both earlier artifacts and the initial published finding are retained; the latter was withdrawn through codex-resolution-c522835255d14aa9b49cfec40c4275fb. No device-native behavior is inferred from the synthetic sentinel.
