# Initial cache capacity and its first storage boundary

The normal constructor header can be handed to the independently verified ordinary append graph with explicit synthetic storage/frame bridges. Starting from capacity256, growth256, start0 and end0, the signed append predicate is `capacity > end+2`. Small positive constructor values have the same signed and unsigned representation here. The append ending at254 is the last sufficient-storage operation: pre-call end253 satisfies256>255, while the next pre-call end254 does not satisfy256>256.

[Eight corrected R2 sequences](cursor-constructor-cache-admission-r2-codex-80e39259284d42808fc77d60fb34b5b3/result.json) cover two receivers ×two buffer addresses ×two initial physical patterns. Each executes254 actual264-byte appends, giving2,032 successful operations, then stops before the first opaque storage call at48D2CA. That call targets55768D with135,168 bytes (`264*(256+256)`). Header pointer/start/capacity/growth/iterator remain unchanged at the call boundary; end is254. The full supplied67,584-byte buffer matches an independent record oracle, including its final two untouched records and exterior sentinels.

The [original failed model](cursor-constructor-cache-admission-codex-21bdd98d1cc24749ad064424e87b2fa0/failure.txt) incorrectly expected256 successful fills. Its source snapshot and failure remain intact. R2 changes the experiment to observe the first opaque call rather than force the old assumption. [Independent numeric/source review](../ToolingIsolation/Reviews/codex-cursor-cache-admission-independent-b5ecaf1e35f643b99501b01fd8ea897a/result.json) confirms the predicate,254/2-slot split, requested size and fixture identity.

The experiment supplies a physical extent equal to the constructor's request and a synthetic frame/DF state. It does not establish actual provider allocation extent, return/failure, relocation/free, complete ABI or lifetime. Nor does it execute the loader's distinct ten-item retention/popping policy or prove positive-start compaction spare-record reads. Constructor capacity256 is not a logical ten-item retention limit.

The R2 source materializes the complete historical seven-window numeric export before selecting the two previously validated cache windows and using only48D260. No other five windows' semantics were inspected, used or exposed. This parse-time limitation is retained; it does not authorize their investigation. Future expanded composition should first obtain a fresh narrowly reviewed cache export, rather than broaden consumption of that historical artifact. The current result is scoped to the independently validated73-site ordinary append graph.

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_cursor_constructor_cache_admission_join_r2.py'
```

[Normal constructor contract](CursorNormalInitialization-Codex-2026-10-14.md), [prior compaction boundaries](CursorCacheCompactionAndStorageBoundaries-Codex-2026-10-13.md). No allocator, original game, native/API/host/Unity, protected content or restricted operation was executed. This advances C-016's initialization/admission evidence while preserving provider, lifetime and player boundaries.
