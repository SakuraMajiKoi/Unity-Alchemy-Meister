# Message-text helpers for opcodes 0x82/0x83 (fixed operation native-save970a)

State: PREPARED FOR REVIEW, not launched. Collection only; no semantic, runtime or acceptance grant.

- Derived from the reviewed `native-history679` by exact, counted replacements; line diffs and generator: `Tools/Artifacts/Save970Native82/` (`*.diff`, `make_operation.py`).
- Fixed targets with inclusive end, no other address accepted: 004553C0..0045648F (body of 0x82), 00450410..0045047A (query of 0x83), 00451E10..00451EF9 (key redraw that produces operand 1 of 0x83). Each window ends at the function's own end or padding; the next functions start at 00456490, 00450480 and 00451F00.
- Bounds: the exact window instead of 8192 bytes, 2048 instructions instead of 4096, the function body must lie inside its window. Two 30-second decompilations must match; C text is discarded, only numeric disassembly, lengths and hashes leave the process.
- Unchanged: owned_job.py, isolation_guard.py, input/Ghidra/JDK pins, environment, argument vector, fresh attempt, 25 percent CPU, 2 GiB job, 1 GiB heap, timeout 60..1200 s (default 600).
- Reason: the unified lookup (69 jobs, 421 historical listings, 147 windows) and a full text search of the attempts and of `CombatC3Animated`, hexadecimal and decimal, found only single cross-reference lines, no body.
- During a run nothing may write below `Doc/Game Systems/` (the launcher compares its metadata) and no Unity, player or performance workload may overlap.
