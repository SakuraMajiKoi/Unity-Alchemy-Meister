# Integer formatter wrapper: decimal sign selection

The [strict export verification](integer-format-buffer-root-exact-export-codex-d01ed4815c3c4bd399c45d14d55558a7/result.json) establishes 56 primary instruction sites: 18 at `5585BC` and 38 at `566C7C`. The formatter wrapper has no unresolved static edges; the companion buffer window retains successors `566CFB`, `566DC8` and `566E1C`. Neither static coverage nor a successful collection establishes helper behavior.

At `5585BC`, the wrapper reads its first frame argument into EAX and its second into ECX. It compares the fourth argument with decimal 10. For decimal input, it selects a flag from the integer sign: one for a negative value, zero otherwise. For other radices, it supplies zero as the flag and forwards the radix. Both paths call `558502`, forwarding the third argument as well. The helper's integer conversion, capacity, terminator, return value and stack cleanup have not yet been verified. In particular, this wrapper alone does not prove a C# formatting equivalent or locale behavior.

The already verified ordinary string readers call this wrapper with decoded 32-bit input, scratch destination and radix 10. C-013's tag-12 string contract therefore depends on the ordinary decimal helper and the subsequent normalization or string-construction route. The raw reader's normalization and scratch lifetime remain separate from object-string ownership.

At `566C7C`, the first frame argument is forwarded to `566C56` without a positivity check. Its result is tested, followed by opaque calls and branches. The captured window ends before a return. Allocation meaning, buffer contents, extent, ownership and successful return remain unknown; error helpers and unresolved targets are not followed or exercised.

The independent bounded reviewer checked the two pinned windows only, without execution or target following. Root integration deliberately makes no helper stack-cleanup or allocation claim. A separately gated fixed collection of `558502` and `566C56` is the next dependency check. Ordinary radix-10 formatting with a nonzero denominator is separate from the parked exceptional arithmetic investigation. No exceptional arithmetic, fault, termination, restricted operation/output or quota-exhausted review is retried.

These findings strengthen partial responses; they do not close C-013 or C-016. Full helper contracts, canonical ownership, failure behavior and player integration remain necessary. Native opcode verification remains 68/437.
