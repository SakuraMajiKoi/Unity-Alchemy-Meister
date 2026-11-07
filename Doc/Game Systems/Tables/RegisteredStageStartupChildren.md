# Known registered stage startup children

[Fresh registered-child audit](registered-startup-03/result.json) identifies the three G3D42E1/E2/E3 scripts as effective STINIT1–3. It pins metadata/VFS/Readable identity and scans every parsed instruction while retaining only selected field references and03/08/60 sites. A second full opcode/destination census is retained without decoding strings.

| Child | ID | Effective SHA-256 | Instructions | Skipped192 |
|---|---|---|---:|---:|
| STINIT1 | 01000234 | 99376695127fb04ba5f8b952321d37673e59b2db15b5691a81f4f4aa7550351e | 4095 | 220 |
| STINIT2 | 02000118 | 20508947665527f101348908c11fce0b9ad0e81bb47b9a3b6cfc8df4a01adc70 | 1689 | 40 |
| STINIT3 | 03000252 | 280f81627bcd29b4b216fba50a75f3e96994d5e75ff9806bff5ddc405a06849b | 5490 | 300 |

Each uses only5A equality,A0 branch,8C jump,192 string write,55 integer move,64 integer payload copy,51 subtraction and2 return. There is **no opcode60,03 child call or08 external helper**. All55/51/64 write destinations are direct global integers (operand type3):3298/1099/4601 writes respectively. None of their direct operands or statically resolved integer copy spans intersects the selected skill0/item0/callback sentinels. Thus these three known registered descendants add no selected numerical writes and no explicit script-level RNG/helper dependency. String192 native allocation/side effects, comparison-result aliases and live scheduling/thread interleaving remain separate questions; no full native no-RNG claim follows from the script census alone.

Dispatch is conditional: INIT2's later gated32-slot G3D42E0 scan is distinct from143's record0 autorun queue. These source facts do not prove that the gate is true, all appends are mounted, all slots populated, or any invocation finishes. Other registered children remain unenumerated by this bounded scan. No original/Unity process, protected text inspection, AppData or reference write occurs.

The selected startup source inventory now covers120 effective sources (the previous117 plus these three). This is static source coverage, not accepted runtime integration. The sentinel state remains conditional on cold allocation and absence of unaccounted native/dynamic writers.

Retained failure01: a nested Python transform expanded newline escapes into an unterminated string literal before any resolution ran. Its failed source and failure record remain. Run02 fixes quoting and passes three sources. Run03 additionally pins full opcode and numeric destination-type censuses, retaining run02/source; no field expectation changed.

Reproduce with unused directory name: `C:\Python314\python.exe -B "Doc/Game Systems/Tables/audit_registered_startup_children.py" registered-startup-NEW`.

Next target: map the direct global stage-record fields to FIELD/SETEN/record consumers using numerical writes and native/script read sites; retain IDs as opaque metadata and do not inspect authored scene text.
