# Correction to the supporting configured-cursor condition audit

The [shared 0x087 ordinary join](Configured087ConstraintNormalSharedJoin-Codex-2026-10-14.md), its **2,592 prepared cases / 1,152 supplied slot callbacks**, and fresh primary identities remain unchanged. Its first supporting local condition audit had two method gaps: unknown instructions were treated as neutral, and computed conditional edges were not rejected. The original source/result and original publications remain immutable. Their condition-gate attribution is withdrawn and replaced; no native semantic count or runtime acceptance is inferred.

`audit_configured087_cross_call_condition_dependencies_r2.py`, SHA-256 `524b2b97c99179ed465ce13cf40b81c68d9e37113f918d1d00aceff563bed8d6`, explicitly classifies supported instruction uses, definitions and neutral operations. Unknown operations, computed conditional/jump edges, missing continuations and local frontiers leave unresolved dependencies. Each subsequent CALL has its own local-return audit; no call target is followed. Defined condition bits end the dependency search for those bits.

R2 passed **10 synthetic accepted/rejected CFG cases** and checks **11 selected CALL continuations with zero unresolved dependencies** in `configured087-local-condition-gate-r2-codex-0b688b0a75f3400b9e4b3a60e003ace6/result.json`. Rejection fixtures include unsupported instructions, computed conditional flow while carry remains unknown after INC, use before definition, missing continuation, computed jump and frontier. Synthetic fixtures are authored metadata, not extra native paths or original execution. The unchanged join fixture result is reused by its source/input pins; the gate correction does not require re-running an unrelated unchanged execution suite.

Independent source-only review by `/root/vm_owner_window_profile_review` rejected R1 as a standalone method, then reviewed R2 and passed the bounded correction. The reviewer did not run either audit or inspect native input/results/rows/bytes. Root owns execution and native identity. This method concerns **ZF, SF, OF and CF only** in the seven previously pinned integer windows. It does not prove PF/AF/DF values, cross-call DF preservation, full ABI, actual flags, call-target behavior, physical call stacks, native decoding or canonical runtime. DF clear remains supplied at modeled child entries, and host/callback/owner/empty-rectangle assumptions remain explicit.

Original R1: `audit_configured087_cross_call_condition_dependencies.py`, SHA-256 `015debc048508f0559d7ad63bf642ab65d1d96f33c8d41a70ff684580a3ad0b0`; result `configured087-local-condition-gate-codex-9fd6a391fe094791a1d11b0086ef8e49/result.json`. C-016 response `codex-response-69af6906b0244813aa9025dbcf3e8381` and C-018 response `codex-response-cd9e997f568048bb8ed66fd45dd84ea2` receive separate author correction resolutions and replacement responses. Their immutable originals and any archive copies stay intact. The corrected gate does not close the positive flag writer, startup, host timing or real callback/producer/lifetime contracts.

Reproduce the corrected gate:

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/audit_configured087_cross_call_condition_dependencies_r2.py'
```

No platform restriction occurred in either audit; this was a source-method review finding. All restricted operations/outputs and parked/exhausted domains remain excluded. No API, game, FPU, host/input, protected payload or runtime operation was executed.
