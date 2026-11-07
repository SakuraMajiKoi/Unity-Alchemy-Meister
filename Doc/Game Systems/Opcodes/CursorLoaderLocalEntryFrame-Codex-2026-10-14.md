# Cursor loader's local entry-to-scan frame relation

The existing loader entry prefix independently establishes the three GPR/stack-offset relations supplied by the 1,152-case `0x086` cache-hit-body join: EBX is the initial receiver plus `410`, EBP is loader-entry ESP minus four, and the key at `[EBP+8]` aliases the first formal at loader-entry ESP plus four. This replaces an unsupported offset relationship with a scoped native-prefix dataflow result; the execution join still bridges the compiler entry and normal return.

`audit_cursor_loader_normal_entry_frame_r3.py`, SHA-256 `c573bf83db563614670d6072b1f41b52b3094b2f7d5fb5392561c3460041ac66`, passes in `cursor-loader-local-entry-frame-r3-codex-f66dc7211416468ea1a15a83a5c585f8/result.json`. It interprets 20 selected prefix sites from entry to the known scan boundary, using the existing primary-verified loader export `6c8ecedc1fdb4241b87c50cb0eccbad6`, SHA-256 `ebac922e18713b429eefc0b6b9592a93ff3025c340207cf02cd0019dfd4b971d`. No call target, branch, host operation or error path is followed. Initial ECX and ESP are symbolic entry inputs; all memory loads are unknown and memory writes are unmodeled. This establishes local GPR offsets, not real segment/compiler state, memory coherence or a whole physical stack.

The join's `old ESP` denotes caller ESP before the loader CALL. The loader's entry ESP is four bytes lower because of its return word. Consequently the existing supplied EBP value, caller ESP minus eight, agrees with the recovered loader-entry ESP minus four. The original diagnostic accidentally compared loader-entry ESP with caller-before-CALL coordinates; its partial result `cursor-loader-local-entry-frame-codex-c9fc70aa88ae4959928d54ba0beebfbe/result.json` remains. It does not contradict the unchanged 1,152-case join. R2 corrected the audit baseline; R3 additionally fixes generic PUSH ESP evaluation order and refuses POP ESP. No native result or execution golden was changed to hide a mismatch.

`test_cursor_loader_entry_frame_r3.py` passes six synthetic checks in `cursor-loader-entry-frame-r3-synthetic-codex-b9b3f4d6a3e44049813fd2d295c311c3/result.json`: first-formal/frame relation, PUSH ESP before decrement, POP ESP refusal, and refusal of calls, branches and unknown instructions. Independent source-only review by `/root/vm_owner_window_profile_review` passes the scoped method and coordinate comparison. The reviewer did not inspect native exports or execute the model; root owns primary identity and execution. Neither check independently decodes native instructions.

The cache-hit-body join is reused by pinned identity, not rerun for messaging. Its compiler/segment state, physical stack extent, normal epilogue/nonvolatile restoration/RET12, DF, valid cache/storage/handle owners and host result effects remain supplied. Real cache production/cardinality/epochs, misses, retirement, ownership and canonical Unity publication remain open. Null/error/reporting, acquisition and exhausted growth/erase boundaries stay parked. No original game, host API, protected-content or restricted operation is executed or retried. No runtime build or current user test.

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/audit_cursor_loader_normal_entry_frame_r3.py'
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/test_cursor_loader_entry_frame_r3.py'
```

[Prior cache-hit body join](Cursor086ActualCacheHitBodyJoin-Codex-2026-10-14.md).
