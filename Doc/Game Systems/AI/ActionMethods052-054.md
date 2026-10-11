# M052 and M054 target filters

Complete raw/independent-model proofs replace the strong inferences retained in [the frontier](PolicyResultDispatch.md). No game/runtime or live native RNG executes.

| Method | Effective identity | Proof |
|---|---|---|
| M052 /44D0 | 138 instructions; SHA `a79feb79236f85f5ed571e43b9b3268447a2bb3e486bdd66d8e4f18377fa8b33` | [audit](audit_m052.py), [method52-01](method52-01/result.json),512 cases |
| M054 /44D2 | 143 instructions; SHA `674a4d8eadeeb534439ae48e9eaa88fd1e2ecbb95f07ec17fe97ce01daede59b` | [audit](audit_m054.py), [method54-01](method54-01/result.json),17,280 cases |

M052 uses [M051](ActionMethod051.md)'s exclusive-radius nonzero-mask precheck, target active/capability39/category gates and enabled positive-coefficient action membership. Maintain minimum **current resource0** `G545DA[target*3+0]`, initialized to literal9999. Targets above9999 cannot enter the list; equal9999 targets can. A strictly lower eligible value clears ties; equal values append. Each target is appended once after its first qualifying action. Distance must be positive and its mask signed positive, but there is no separate distance<=G5293C comparison. Draw among retained minimum-resource targets, then recompute the chosen target's actual distance and draw among its enabled positive-coefficient actions. This matters when equal-resource targets have different distance masks. Publish target/action, increment usage, set result2. Count1 still draws twice. Fixtures vary negative/9999/10000 values, ties, caps, compatibility, masks and beyond-radius distances. Displayed resource names/authored bounds remain unknown; do not replace9999 with infinity.

M054 reads two50-entry-per-rule arguments before the usual precheck. `G16573E[rule*50+entry]` negative bypasses its restriction; otherwise require equality with target category `G60CAE[target]`. `G171A8E[rule*50+entry]` zero bypasses its restriction; otherwise require equality with target field `G53BB2[target]`. The latter equality role is verified; a displayed template/type name still requires initializer linkage. Matching these arguments does not override compatibility rejection.

Among restricted targets satisfying M051's normal gates, retain nearest positive distance<=G5293C. Strictly nearer targets clear the list; equal distance retains ascending participant order. Draw target, then enabled positive-coefficient action; publish target/action, increment usage and set result2. No coefficient-magnitude scoring or random sort occurs.

M054's audit reuses pinned M051 fixture/projector scaffolding by explicit checked substitutions. Effective M054 instructions are separately decoded and VFS-verified; base and transformed harness hashes are retained. The independent target model adds the predicates. Its17,280 fixtures vary category arguments−1/0/1, property arguments0/17/18, nearest ties, caps, masks and coefficients. Scaffolding reuse is not native execution or an independent native VM implementation.

Reproduce with new directory names:

`C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_m052.py" method52-02`

`C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_m054.py" method54-02`

All four51..54 selectors are now numerically specified. Their FIELD result2 helper, authored eligibility/coefficient/rule writers, invalid indices and caller-wide native CRT order remain open.
