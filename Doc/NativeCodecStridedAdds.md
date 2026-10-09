# Native strided vector addition and stack helpers

## Contracts410–411

Complete audit410 covers strided00551150 (two authored code spans), aligned stack allocation0055CA90, stack probe00556EC0 and cookie check00556EAE:267 instructions/721 bytes. Eleven calls comprise two aligned allocations, three packet looks, three advances, one reversal and two cookie checks. The allocator jumps to the audited probe; the cookie mismatch branch redirects to a private trap. No original failure-report, CRT allocator, process initialization or OS routine executes.

Two absolute cookie reads use the same private read-only exact4-byte file snapshot at005C6750. The original section is writable; live initialized cookie value is unknown. This establishes self-consistent local stack checks only, **not original security initialization**. Instruction copying checks whole executable and each complete span, and private executable gaps remain trapped.

Strided C arguments are book/output/packet/count. It computes `step=floor(count/dim)` for nonnegative count and positive dimensions. Two temporary arrays each use `4*step` bytes; native alignment can add0..15 bytes independently. Bounds dim1..16/count0..64 limit each allocation to271 bytes. The complete native probe moves the return address and ESP while touching required stack pages. No helper is replaced with a no-op or allocator approximation.

The owned process grows its own same-thread stack by touching16KB in a bounded helper and returning. Immediately before each native call, VirtualQuery checks a continuous8KB range below active ESP, same allocation, MEM_COMMIT and exact PAGE_READWRITE (no guard). Growth alone is not the safety proof; the per-call committed-range check is mandatory. Both zero-step and positive-step native allocations run under this condition.

All scalar entries are collected before any output write. Success adds component-major vectors into `output[component*step+i]`, writing `step*dim<=count` samples. A failed entry returns−1 before the output loop: input can advance while the complete output remains unchanged. A nonmultiple count leaves trailing output untouched. This differs from contiguous/interleaved partial output; no behavior is normalized away.

Fresh `NativeStrided411Compared` passes **13824 cases twice**, **10948608 compared bytes per repeat**. Four public-owned setup books, eight dimensions, six counts, two explicit x8724/53 profiles, three input patterns, four storage sizes and three alignments cover zero-step/nonmultiple/EOF and unrolled/remainder output loops. Finite guarded value tables include float rounding boundaries. Complete guarded128-sample output and20-byte cursor state match public Vorbis1.0 and independent component-major indexing. The independent path shares the public packed-entry helper; its independence covers indexing/atomic EOF output, not Huffman decoding.

Every case preserves input/book/value/scalar tables and canaries; failure additionally proves byte-exact unchanged output. Complete caller FXSAVE context is restored. Protected identities pass. Both hidden owned runs have60-second bounds and error-dialog suppression. Original process is never launched. No runtime failure occurred.

Retained static failures: initial auditor omitted ECX+EAX temporary entry-array write005512BF; corrected classification recognizes that stack-derived address. Next audit rejected Capstone `REPZ RET` versus Ghidra `RET` at00556EB6; correction requires exactF3C3 prefixed instruction bytes. Both failures occurred before execution. `NativeStrided410CompleteAudit` supplies the executed identity; rejected diagnostics identify the corrected source hash, not an unavailable original failing-source snapshot.

Tier1 covers bounded strided/stack/security arithmetic; Tier2 covers guarded book/packet/value ownership, reused pinned dependencies and verified committed same-thread stack. No managed/Assets/shipping producer changed. Cookie initialization/live value, original setup/full floor/residue/PCM/audio/persistence/Unity/gameplay/C3 remain uncovered; existing acceptance gates stay binding.

Relevant Readable/OpenMaid framing/routing limits remain recorded in `NativeCodecCodebookEntry.md`. Reproduce with fresh directories via `Audit-NativeStrided410.py`, `Build-NativeStrided411.ps1` and `Test-NativeStrided411.ps1`.

## Next dependency

Recover block arena allocator005474F0:8-byte size alignment, retained allocation chain, local cursor/capacity/total ownership and reset/retirement. Then prove floor1 memo/application and residue synthesis with real owned packets before genuine whole PCM integration.
