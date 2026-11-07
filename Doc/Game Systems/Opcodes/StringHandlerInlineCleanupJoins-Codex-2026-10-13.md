# String caller bodies: progress, evaluation order and inline cleanup

The actual ordinary bodies of192 and193 now join the supported readers, concat/append/move, shared writer/assignment and generic-copy graphs, then execute their inline temporary cleanup. R3 passes312 base prepared-memory fixtures (60 for192,252 for193). R4 expands those fixtures across three explicit entry-register/flag profiles:936 prepared states (180/756),312 source/destination aliases,3,492 projected copy calls and2,448 local reset checks. These are not936 distinct memory fixtures or complete native opcode verification.

192 stores5 and193 stores7 at VM+58014+120*frame before operand callbacks.192 resolves selector2 then writes selector1.193 resolves3 before2, concatenates their resulting objects, then writes1. The bridge checks progress at every callback, so the local caller ordering is exercised rather than supplied by the earlier transaction scheduler. The native frame calculation uses15*frame followed by indexed scale8; prior reviewer displacement/stride errors are rejected and corrected by primary evidence.

After assignment,192 cleans one temporary and193 cleans three. Each inline route bypasses556960 because capacity is below16, then sets capacity15, size0 and only the first byte tozero. Full28-byte records preserve all other bytes, including old payload tails. Heap-path helper arguments, when the guard admits them, are loaded first DWORDs rather than object addresses; no such helper is executed here. This does not establish returned heap-pointer ownership, retirement or failure behavior.

The initial model stopped before the final193 byte store42CAE9 and failed on the retained synthetic right-temp byte. A diagnostic R2 retained the precise one-byte difference. R3 uses its fallthrough42CAEC, completing cleanup before compiler unlink. R4's nonzero/high-bit entry profiles address the concern that generic CPU initialization supplied zero registers:193 itself zerosEBX at42CA54, and192's reset uses an immediate byte zero. No hidden initial-zero dependency was found for the tested caller EAX/EBX/EDX/EDI and four flags. These limited profiles do not prove all ABI states.

Compiler prologue/epilogue/SEH/cookie handling is excluded. Body entries42C979/42CA2B use explicit EBP anchors and ESP=EBP−34/−74. Child frames and return/nonvolatile/RET bridges are supplied; common reader prefixes/switches are bypassed at the separately verified tag2/tag14 roots. Nested own helper graphs actually execute within that projection. Native allocator/free/error callbacks are refused. All resulting temporaries remain inline capacity15; growth input labels are excluded (64 labels inR3,192 labels across the threeR4 profiles), not unique cases or passes. Frame/canonical initialization, complete heap lifetime, unsupported operand/error semantics and native/player timing still remain open.

[312 base fixtures](string-handler-inline-cleanup-codex-17005e75602a48c0a76c3dec8b92b18d/result.json), [936 register/flag states](string-handler-inline-cleanup-codex-9b1abf15cb354ffd9ac24e12a00f6dd3/result.json), [independent corrected source/oracle review](../ToolingIsolation/Reviews/codex-string-handler-inline-independent-4142a544f55b4a2dacc392768f55eb41/result.json), [existing eight primary progress/call checks](concat-progress-primary-r3-codex-bbfc649ccbf54ab6a50715fbf12aa446/result.json), [prior literal/storage composition](LiteralStringAndConcatStorageJoins-Codex-2026-10-13.md). Reviewer did not run models; root retained all failure/source versions.

Retained failures: [attempt 1](string-handler-inline-cleanup-codex-20231129d0de4b72ba62156163b1ab82/failure.txt), [attempt 2](string-handler-inline-cleanup-codex-34bc13e0c0a148f49314aab9a8544070/failure.txt).

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_string_handler_inline_cleanup_join_r4.py'
```

No original game/native/API/Unity or heap/fault/restricted-operation execution, actual script/literal text, protected content, runtime/source modifications or acceptance-ledger promotion. C-013/C-019 receive normal caller/inline lifetime evidence; complete requests remain partial.
