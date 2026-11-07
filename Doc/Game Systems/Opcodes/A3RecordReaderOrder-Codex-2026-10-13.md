# A3 record-reader composition and nullable lookup value

Further partial evidence for the urgent string-operand request. The selected caller is A3 at 4249F0; the string reader remains 418FF0. No original text, lookup implementation or actual script execution was used.

[Five exact field/kind checks and null-branch checks](a3-lookup-fields-codex-51ec491b70314a59b45ea95b0b2cec0f/result.json) support these caller facts from retained primary identity:

- String operand 1 is evaluated first. Its resulting pointer is passed to 423F30, whose receiver is the embedded address VM+0x6399C, rather than the whole VM.
- The caller tests the returned EAX against zero. A nonnull result is dereferenced as a 32-bit word; it is not consumed as a boolean value alone.
- That word selects an address by `frame[0x57FB4] + 4*word`. The native instruction is LEA, so it forms the address without an extra array-entry dereference. The computed address is stored in frame field 0x57FB8.
- The zero-result path reaches integer reader 4198D0 with operand position 2. The nonnull path skips that captured fallback site.

The lookup's concrete container, search semantics, side effects, value-pointer production and lifetime remain unknown. The facts above describe how the caller uses its result, not a complete helper contract.

[13-byte primary tail check](a3-tail-identity-codex-fffd9de76e3b40aebc5bf2b60d1d9493/result.json) covers the earlier R8 fallthrough boundary at 424AA0. The suffix contains a 32-bit immediate store of zero into frame field 0x58014, POP ESI and RET, with no helper call or branch. The field's broader control meaning is not inferred. This closes that narrow extraction gap; it does not complete A3's lookup, fallback or VM execution semantics.

[144 prepared composed cases](a3-record-reader-order-codex-90fe93bd7de5449fbd0fa4c8dede74ed/result.json) share one VM/address space and modeled call stack between the actual retained A3 caller and ordinary string-record reader paths. Four string tags, three frames, two indices, inline/heap capacities 15/16 and three supplied lookup outcomes are covered. The reader's existing record/buffer pointer reaches the lookup adapter unchanged. In 96 nonnull cases, two valid mapped lookup-value pointers supply words 7/13; the caller reaches the checked normal return, updates 0x57FB8 to the formed address and clears 0x58014. In 48 null cases, the model reaches operand-2 reader's boundary and stops before executing it. No fallback value or fallback side effects are verified here.

The lookup adapter supplies its returned pointer and one-argument stack cleanup. Actual helper internals, ABI, string/key contents, pointer ownership and program-counter lifecycle are not modeled. Tests exercise caller behavior under those supplied assumptions, not native hash lookup or runtime integration. The synthetic source base is opaque prepared data, never original script contents.

Three failed fixture/model assumptions remain with their sources: [failure A](a3-record-reader-order-codex-b93a2f6dbec24e8a8257cc4327f09da6/failure.txt), [failure B](a3-record-reader-order-codex-301de782c082415080fe87527eda221c/failure.txt), [failure C](a3-record-reader-order-codex-de2c173be95e45698e64398482b8b29c/failure.txt). They exposed the wrongly assumed whole-VM lookup receiver, a boolean stand-in where a mapped value pointer was needed, and an incorrect extra-dereference/flag-value oracle. New sibling sources correct these assumptions; no prior source/result was overwritten and no native fault was triggered.

Remaining dependencies include helper 423F30, source-buffer and lookup-value owners, actual integer fallback, literal/float formatting/object resolver behavior, reentrancy/aliases and canonical C3 execution. Reported restricted investigations remain parked. No opcode verification, implementation or runtime/production acceptance count changes.
