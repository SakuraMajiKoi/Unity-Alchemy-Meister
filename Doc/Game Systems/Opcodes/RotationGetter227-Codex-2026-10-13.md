# Ordinary 227 getter clone and output order

This is additional partial evidence for 0x227. It does not verify the lookup helper, opcode handler integration, pointer validity or native runtime.

The retained reviewed R2 export is pinned SHA-256 `3a5864dd7144e62baaeac788869321ab37bf55a228b76b1105c567ea8d05e6a1`. Only its 42-site 484510 window was inspected. [Fresh primary identity and field checks](rotation-getter227-identity-codex-3d205f6f20e54b53b45aa9cb628245a9/result.json) verify every selected instruction against original SHA-256 `977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4`, seven memory fields and eight binary32 load/store kinds. No unrelated window or helper code was read.

The routine passes pointers to the first argument and a local iterator slot to opaque 4522B0, with receiver+0x408 as its receiver. It compares the supplied iterator with receiver+0x40C. Equality returns false without writing any output. Otherwise it copies 185 dwords from inline iterator+0x10 into a local clone. The source address is formed with LEA; iterator+0x10 does not contain another source pointer. The local area is 744 bytes and the cloned payload is 740 bytes.

| Output pointer argument | Clone field | Store order |
|---|---|---:|
| 2 | +0x1EC current axis x | 1 |
| 3 | +0x1F0 current axis y | 2 |
| 4 | +0x1F4 current axis z | 3 |
| 5 | +0x204 current angle | 4 |

Each field is loaded and stored as binary32. Success returns true. Both normal returns use 20-byte argument cleanup. This getter bool is separate from the opcode handler's retained status encoding; the getter model does not compose that handler or its float writer.

[Corrected prepared model](rotation-getter227-codex-7377eb1a59114ea7ac43553f0173ea75/result.json) passes 18 cases: nine supplied lookup hits and nine misses, three ordinary finite vectors and disjoint/all-shared/pair-shared output addresses. A successful forward copy checks all 185 dwords against the supplied record before the four writes; ordered writes and final destination values agree with independent expected mappings. Misses leave all output sentinels unchanged. Shared pointers show sequential stores under those supplied aliases; native production of these aliases is unproved.

The [first fixture failure](rotation-getter227-codex-9cf5a1621d08419ea14a6f94e02ecb14/failure.txt) is retained with its source snapshot. The initial model inserted an extra source-pointer indirection and failed at an unmapped prepared address. A new sibling source corrects the fixture to inline storage; neither the failed source nor its artifact was overwritten. The native semantic review explicitly identified the inline source and current-field order, without execution.

Assumptions and unknowns: the lookup adapter supplies a valid iterator or the sentinel; no helper side effects or iterator contract are established. The model supplies direction flag DF=0 for the forward REP MOVSD copy. No CLD or incoming direction-flag observation is claimed from this window. Original FP state, pointer production/alias validity, caller sequencing, object lifetime, reentrancy, errors and canonical runtime remain open. No original game/API/Unity/Claude process was executed; no verification or implementation count changes. Restricted investigations remain parked.
