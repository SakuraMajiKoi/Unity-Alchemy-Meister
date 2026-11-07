# Joined prepared cursor cache sequences

The actual retained cache-scan prefix and front-removal/sufficient-storage append graphs pass104 distinct prepared sequences on shared cache/record memory. Each sequence invokes11 supplied operations:6 scans,3 front removals and2 appends. This produces624 scan,312 removal and208 append executions. There are348 cached-null hit observations across those sequences; observations are not distinct native executions or resources.

After every operation, the independent list oracle checks all66 DWORDs of every active264-byte record, start/end/iterator and first-match return. Both shifted and zero starts, initial lengths0/1/9/10/12, IDs42/17475, null/non-null handles and initial first/last/absent matches are covered. Empty removals preserve the destination; nonempty removals copy the old front and clamp the iterator upward. Two same-key appends retain the earliest remaining match, including a cached zero handle. Scans advance the iterator before comparing keys. Configured/active cursor owner fields retain their supplied sentinels through these three local graphs.

The scheduler and sufficient capacity are supplied. This does **not** validate the whole loader miss path, its eviction threshold, canonical initialization, compaction/growth, allocations, OS calls, file/resource lifetime, live cursor publication or errors. No helper with an unverified contract is replaced by a successful allocator or host adapter. RET is a stopping boundary; complete interprocedure ABI is not claimed. Prepared forward direction and valid DWORD storage remain explicit assumptions.

The helper export historically contains five incorrectly selected file windows. This model consumes **only** the independently primary-verified first two cache windows; other windows remain quarantined. Successful joins do not relabel the historical whole-export failure. Scan and helper source dependencies, numeric decoder and exports are pinned before use.

[104 shared-memory sequences](cursor-cache-sequences-codex-f67103072cec4868a01d43be1a11b365/result.json), [scan prefix](Cursor086LoaderContractsR2-Codex-2026-10-13.md), [front removal and append](CursorCachePopAppendContracts-Codex-2026-10-13.md). Reproduce with the known stdlib-only interpreter; a fresh artifact is allocated:

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_cursor_cache_sequences.py'
```

No native/API/Unity execution, asset/text inspection, protected-content access or restricted-operation retry. These are scoped instruction projections useful for cache implementation tests, not complete opcode or production acceptance.
