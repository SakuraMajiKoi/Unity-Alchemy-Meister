# Ordinary 22E setter state before the matrix call

This adds prepared prefix evidence to the retained 0x22E contract. It does not identify the matrix target or verify numerical angle conversion, caller FP state or runtime ownership.

Only the retained R2 window 479020 was inspected, pinned export `3a5864dd7144e62baaeac788869321ab37bf55a228b76b1105c567ea8d05e6a1`. [Fresh original identity](rotation-setter22e-identity-codex-1640b823d12b4acf87507560c18cac39/result.json) verifies 56 primary sites, 13 memory-field fixtures and four binary32 input kinds against original input `977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4`.

The worker takes six stack arguments in this order: delay, duration, axis x, axis y, axis z, degree. The first two are integer words; the four remaining values are binary32. These are worker positions, distinct from opcode evaluation order and operand tags.

| Receiver field | Value before 492E60 |
|---|---|
| +0x430 | Prior flags OR 2 |
| +0x464 | Zero start sentinel |
| +0x470 | Supplied delay |
| +0x484 | Supplied duration |
| +0x498 | Active value 1 |
| +0x628/+0x62C/+0x630 | Supplied axis x/y/z |
| +0x638 | Supplied degree |

[24 prepared prefix cases](rotation-setter22e-prefix-codex-23d1f43620184271a4ba4a299465d9e1/result.json) vary two receiver bases, four prior flag words and three ordinary finite axes. Delay=10, duration=100 and degree=30 are fixture inputs, not recovered game defaults. The model confirms flag preservation and target stores before the first call, and checks that its arguments contain receiver+0x55C, a local axis pointer and a materialized angle slot. That argument shape does not identify an external library or function.

FMUL, FDIV and subsequent angle materialization are deliberately symbolic. A synthetic placeholder word represents unresolved numerical output; no expected angle value, FP mode, rounding rule or native constant value is tested. The prefix stops before 492E60 and before the final helper and dirty/pending tail. Thus this model does not prove matrix writes, helper return, numerical conversion or post-call state publication. Retained static tail evidence remains separate.

Three failed preparatory models are preserved with original source snapshots: [failure A](rotation-setter22e-prefix-codex-0d4d4d3a3a984a2aad01aa6328f4a88b/failure.txt), [failure B](rotation-setter22e-prefix-codex-a5bcdbdbbfc94726bce208a0b26d6a07/failure.txt), [failure C](rotation-setter22e-prefix-codex-7dc03876bd1a4ba88a1e8725015fe78f/failure.txt). They exposed an unprepared prologue word, an incorrect assumed parameter stack position and reversed fixture input grouping. Corrections were made in fresh sibling sources; no unchanged failing model or native operation was retried. The final case comparison uses the field contract above, independently checked against native addressing.

Original/native helper/API/Unity/Claude processes were not executed. Actual pointer/capability production, matrix implementation, FP environment, clocks, reentrancy, lifetime, renderer and canonical integration remain unknown. No opcode verification, implementation or acceptance counts change; reported platform boundaries stay parked.
