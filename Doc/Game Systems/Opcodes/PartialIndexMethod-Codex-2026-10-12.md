# Scoped partial evidence index — reproducible maintenance

[OpcodePartialEvidence.json](OpcodePartialEvidence.json) adds ten explicitly **partial** registrations:027,0FA,137,147,227,22E,234,24F,250,251. Each entry pins native handler identity and authored evidence/reference SHA. These change F→P (discoverable scoped evidence), not V/I/production acceptance. Verified count stays68/437; implemented staysnull/unknown; retained candidates219 and secondary OpenMaid claims279 remain separate. Found437, corpus-used269, constructor-unused168 and catalog-only117 stay unchanged.

[Generation](index-partial-registration-codex-01/result.json) and [fresh hardened check](index-partial-check-codex-02/result.json) PASS. The latter uses final builder SHA d9cbbb1e481dfbe713663f4ae993cf67ce2a6855fc29e19ad0e8524247851725. Initial source is preserved in index-generator-review-codex-01/build_scoped_opcode_index.py.before; generated index/ledger before-images are retained in the generation run. Original build_opcode_index.py and audit_dispatch.py remain untouched.

The new builder imports standard library only under-I-S-B. It does not execute the historical audit AST (which imports a third-party decoder) or any collector. It reuses dispatch-result.json only after freshly hashing the full pinned native executable, constructor413E50..4159F3 bytes and native-dispatch.csv against that proof, then rechecks437 registrations/unique IDs/corpus/candidate sets. This is unchanged proven-constructor **identity reuse**, not a new disassembly/semantic result. Complete runtime dispatch mutation/feature closure remains unknown. Existing verified records retain their reviewed source/proof/id checks. P catalogs cannot create V.

[Six malformed-catalog tests](catalog-tests-codex-3ab598fadc554de6acc2646dad14df6b/result.json):PASS,0 failures/errors. Verified/incorrect-handler/empty-evidence/duplicate-id/changed-proof/traversal records are rejected in memory before output writes. No original data, runtime, third-party import or native process is executed. All logs/source snapshots are retained. The current catalogue is cooperative authored evidence metadata, not an ACL/authentication system.

Current generated files remain owned native research artifacts. Existing coordination requests pinning the old inventory hash naturally become stale snapshots after F→P; never rewrite those immutable request records or infer their native question changed. Each partial response points to fresh independently pinned proof. Existing stale NativeAdvText implementation snapshot already has Claude's separate replacement acknowledgement. Current scanner reports these drift flags explicitly. Index maintenance does not run Claude tests, modify runtime/shared progress or imply acceptance.

```text
C:\Python314\python.exe -I -S -B "Doc/Game Systems/Opcodes/build_scoped_opcode_index.py" <new-run>
C:\Python314\python.exe -I -S -B "Doc/Game Systems/Opcodes/build_scoped_opcode_index.py" --check <new-run>
```

Every invocation obtains a new owned run directory. Retain failed/stale attempts. Catalogue/schema/source changes require focused review and relevant checks. Do not regenerate unrelated proof or accepted-progress mappings from partial/index statistics.
