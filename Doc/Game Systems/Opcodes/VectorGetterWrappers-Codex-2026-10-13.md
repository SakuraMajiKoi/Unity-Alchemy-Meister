# Native float-output wrapper family and reference identities

[Primary wrapper audit](vector-getter-wrappers-codex-ce0714b31c9848eda9890f9da2a27b8e/result.json) checks five retained wrapper windows against original SHA-256 `977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4`. Each complete bounded-window hash matches the earlier map. It separately verifies 32 direct-call targets and 27 immediate argument-position pushes against original bytes, with only receiver-register moves between the selected push and helper call.

| Opcode | Kamidori handler | Integer-reader position | Float-writer positions | Integer-writer sites | Opaque worker |
|---|---|---:|---|---|---|
| 218 | 42B050 | 1 | 2, 3, 4 | None in selected graph | 4861F0 |
| 21A | 42B0E0 | 1 | 2, 3, 4 | None in selected graph | 486180 |
| 226 | 42B170 | 2 | 3, 4, 5 | Two sites, both position 1 | 4843F0 |
| 227 | 42B230 | 2 | 3, 4, 5, 6 | Two sites, both position 1 | 484510 |
| 228 | 42B2E0 | 2 | 3, 4, 5 | Two sites, both position 1 | 484590 |

Integer readers use 4198D0; float writers use 426CA0; integer writers use 426750. The table records sites in native address order. Query branch conditions and integer status values were not modeled in this audit; two position-1 sites do not mean two writes on every execution. Helper return, exceptions, worker output initialization and manager semantics remain dependencies. The earlier [227 getter clone proof](RotationGetter227-Codex-2026-10-13.md) remains a separate narrower worker result.

The [ordinary float destination contract](FloatOperandContracts-Codex-2026-10-13.md) therefore applies to these output positions under its own destination-tag preconditions. A float writer call does not by itself imply a float bank: encoded integer destination tags invoke an opaque conversion before integer encoding. Only 227's separately retained authored bindings establish actual integer output tags here; the other four opcodes' authored destination tags remain unreviewed in this batch.

The audit reads the retained map as data and never imports or reruns its historical Capstone collector. Native byte checks establish selected calls and argument-position literals, not complete opcode semantics or dynamic execution. The machine result also pins a current inventory observation, Readable index/conversion manifest and relevant local OpenMaid source/license. Readable metadata is navigation evidence only; no new BIN offsets, script payloads or effective source claims were consumed. Existing opcode verification and implementation counts are unchanged.

[Reference-label audit](openmaid-getter-label-codex-3fc96d8538cd4b6f88de23f452f6999c/result.json) observes OpenMaid's current `u00421940` case comment naming opcode 228. Kamidori's 228 handler is 42B2E0; Kamidori's actual 421940 handler belongs to 22E. This corroborates the permanent rule that historical OpenMaid address labels are not stable Kamidori native addresses. It does not demonstrate an OpenMaid behavior defect. Reference files are pinned by local hash/line; their external commit/version is unknown. The local MIT license is recorded in the wrapper result. OpenMaid descriptions of geometry/translation are hypotheses until their native workers and ownership are verified.

No original/native helper/API/Unity/Claude process was executed. No unregistered worker body, pointed string/data, diagnostic path or parked investigation was followed. Reader tag 7 remains at its separately documented opaque boundary. Subsequent worker/ownership recovery requires permitted evidence and applicable tool review; these call sites cannot authorize it.
