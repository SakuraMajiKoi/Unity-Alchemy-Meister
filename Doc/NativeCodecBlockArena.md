# Native block arena allocation and retirement

## Contracts412–413

Complete audit412 covers allocation005474F0..00547555 and ripcord00547560..005475C2:84 instructions/201 bytes. Five calls resolve to malloc0055C713 twice, free0055B5EB twice and realloc0055C998 once. All redirect to owned Cdecl callbacks; original CRT/heap/OS code is never executed. Audited spans run in private RX memory with trapped gaps and whole executable/span hashes checked.

Native/public x86 block fields: localstore68, localtop72, localalloc76, totaluse80, reap84. Retained links are8 bytes, store pointer0/next4. A request rounds up to8 bytes. Existing top is not independently aligned; bounded synthetic nonaligned top therefore remains nonaligned. Zero request returns current store+top without allocator calls; empty store/top0 returns null.

On insufficient capacity, an existing store is retained through a newly allocated link(8), its **used top** is added to totaluse, and the link prepends to reap. New capacity is exactly the rounded request, not an expansion heuristic. A new store is allocated and top resets before advancing. Ripcord frees each retained store, then zeroes/frees its link. It consolidates current capacity+totaluse through realloc only when totaluse is nonzero; top/reap/totaluse then become zero while current store/capacity remain. `reap!=null,totaluse==0` still frees the chain and skips consolidation.

Owned callbacks always succeed within bounded sizes. They preserve logical pointer lifetimes, retain physically freed allocations until fixture destruction and prevent pointer-address reuse. Realloc always supplies a new owned pointer, copies min(old,new) bytes and marks old allocation dead. Fresh bytes use known fixture fill; **original uninitialized heap/realloc tail contents are unproved**. Normalized pointer IDs represent only these controlled callback results, not native live addresses or allocator behavior.

Three separate guarded owners run native, unchanged public Vorbis1.0 with allocator hooks, and separately written bookkeeping. Every operation compares the complete normalized guarded public block, callback order/sizes/pointer epochs, return offset, retained topology, allocation lifetimes and payloads. Live links normalize their two pointers; other payload bytes compare exactly. Returned positive write extents are validated before fixture writes. Public block object112 bytes is fixture ABI, not proof of original allocation stride. Unused fields are explicitly patterned known fixture bytes, not inferred initial state.

Fresh `NativeArena413Compared` passes **768 allocations and96 retirements twice**, **4622992 compared bytes per repeat**.48 scenarios combine capacities0/8/64/256, tops0/half/full and four eight-request sequences; each repeats allocation/retirement twice. Requests cover zero,8-byte boundaries, growth, retained unused stores and4096-byte requests. Returned storage receives deterministic fixture writes, proving preservation across retention/consolidation. An independent size-only calculation confirms compared-byte accounting. The bookkeeping model restates recovered semantics; it is not a wholly independent native specification.

Counter/size overflow, failed malloc/realloc and native heap initialization remain outside scope. Owned pointer graphs are bounded, acyclic and checked; all state/allocation guards pass. Caller integer control word/direction flag and protected identities remain unchanged. Both hidden runs have60-second limits and error-dialog suppression; original process is never launched.

Failures retained before execution: static auditor incorrectly rejected indexed LEA00547505 as a data access. Separate Windows min/max macro build failure and subsequent public os.h min/max macro failure occurred before producing a valid binary. NOMINMAX alone was insufficient because pinned public os.h defines those macros. Parenthesized standard min/max calls fix owned C++ source without changing public sources. Exact fresh `NativeArena413MacroReviewedBuild` passes. Rejected sources/logs remain available; no stale failed-build binary was run.

Tier1 covers isolated arena state/ordering/edges. Tier2 covers allocator-interface ownership and public/native ABI. Corrected build receives the complete applicable isolated arena matrix and exact unchanged dependency/source/toolchain checks; no managed/Unity producer or shipping binary changed. Native heap/init, full floor/residue/synthesis/PCM/audio/persistence/Unity/performance/C3 acceptance remain uncovered; those gates are not waived.

Readable/OpenMaid Ogg inventory/routing retain their earlier limited scope, recorded in `NativeCodecCodebookEntry.md`. Reproduce in fresh directories through `Audit-NativeArena412.py`, `Build-NativeArena413.ps1`, `Test-NativeArena413.ps1`.

## Next dependency

Recover floor1 memo/application and residue callbacks with real owned packets and these allocation lifetimes. Original setup tables remain a separate gate. Whole native PCM, canonical physical audio and fresh versioned persistence require further verification before C3 integration.
