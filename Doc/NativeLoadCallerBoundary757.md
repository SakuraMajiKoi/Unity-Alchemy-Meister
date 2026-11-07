# Caller preparation observation and ownership757

The load transaction now freezes every field in its existing caller-observation scope **before** VFS/source preparation. Previously audio was captured before preparation, but RNG/host flags/input slot/frame count were read by the constructor afterward. An intervening write to those later-read fields could become the accepted baseline. The corrected boundary receives the earlier values and checks the caller before returning the preparation. It detects a changed observation; it does not invent rollback of an externally mutated caller.

## Implementation and ownership scope

`Sys4NativeLoadBoundary737.cs` freezes the already-observed audio plus RNG/host flags/input/frame values, performs the existing read-only preparation, and requires the same observation before publication. Native B7/normal-frame/session-adoption/writer refusals remain unconditional. Diagnostic750's separate observed-audio binding remains diagnostic, not a native preservation certificate. No native constant/default, callback permission or saved-state interpretation changed.

The756 native write-set review is joined to the current source constructors in [ownership review](../Tools/Artifacts/Save757/ownership-review-A.json):

| Native write destination | Reconstructed owner and scope |
|---|---|
| Cleared CString bank and growth buffer | ValueBanks711 copies saved byte slices and creates a fresh dictionary of immutable strings; a fresh candidate VM installs it. Immutable empty/string content sharing is distinct from mutable dictionary sharing. Native capacity/physical addresses are not transplanted. |
| Record node, payload and tree metadata | SavedRecords723 clones each185-word row, copied row and tail. Fresh VM construction creates SavedRecordGraph723, its wait manager, registry and surface registry. Retained setup creates RecordMatrices which clones its input words. |
| Prepared frames/local banks | LoadSequence713 creates prepared frame/local-bank owners before candidate publication. Its source dictionary is local to the preparation call. |
| Caller observation | The existing managed snapshot covers named audio fields/backend identity, RNG, host flags, input slot and frame count. It is not a full mutable caller hash or physical backend clone. |

This is a bounded source ownership join plus existing preparation isolation tests. It does not prove all transitive aliases, devices, resource caches, source clocks, physical audio/renderer services or failure lifetimes. The remaining40FAA0virtual/resource/clock/backend effects and native audio preservation remain required before B7 admission. Successful native helper contracts do not certify whole-caller preservation. Cold CRT/error graphs stay separate from normal successful-load prerequisites.

## Component and integration verification

The regression injects one RNG write through the actual VFS/source-preparation adapter, confirms the intervention occurred, and requires refusal instead of publishing a baseline containing that change. The test restores only its own injected mutation. It also forwards the underlying resource catalogue and native append-mount table, preserving source admission/quarantine rather than bypassing them.

HeadlessA compiled but its first adapter omitted IReadOnlyVfsAppendMounts. Registered-source admission correctly rejected it before the intended comparison. That failed attempt is retained. The corrected adapter was compiled into freshHeadlessB;6613checks passed: boundary23, observed caller/audio2615,331-slot preparation3962 and canonical guard13.329slots prepared;two protected-source routes refused before source resolution. The injected-write check is a component test, not a physical-thread/native-memory or full caller isolation proof.

Fresh guarded757A Unity6000.5.8f1 build succeeded with verified marker/fresh outputs/source and protected hashes. That exact binary passed background/nonactivating Title→slot5:13-site buffer plan, same-private-owner observed binding,12callback instructions, B7@228 refusal, outer1A1@2D28 refusal, scoped caller unchanged and private owners retired. No focus/global input/desktop capture, original process, protected scene/CG/voice/thumbnail viewing or save writing occurred. User709C launcher remains unchanged. All uncommitted work is retained.

FB-092 logs every measured frame>16.67ms:1724complete rows,7slow,3>=33ms,max136.621ms. These mixed setup/render/diagnostic observations remain unaccepted; no cause is assigned to the guard change from this comparison. EarlierFB-091 and other failures remain. Private preparation368.9425ms is not full rendered/controllable load readiness. The2s/hard33ms gates remain open.

Retained findings/failures: the original observation-ordering gap, first adapter failure, two distinct avoidable source-filename lookup failures, expected unresolved B7/load guard and frame-budget observation. No unchanged failed command was retried. No subagent was spawned: resolved routing identity for a new delegated session was not established; primary owned the cross-owner change/review. No new Ghidra operation or native evidence query was required;756fixed helper evidence was reused only in its pinned scope.

## Persistent acceptance checklist

[Full checklist v66](SaveLoadChecklist.md) retains all121known IDs/states/targets/discovery parents, includingR11.38scopedDONE,83outstanding,15blocked;83start+0new-0closed=83end. The observation bug is corrected within existingR04/R02/L03/U04 requirements; those broader rows remain unfinished. No independent new requirement was discovered. Implementation, component verification, integration and actual resumed-gameplay acceptance remain separate. The complete restoration dependency graph is not established;U01–06 remain unfinished.

Agent test:6613fresh headless checks plus exact757A guarded Unity route; scoped caller observation fixed, full load still refused. Current User test **optional**: existing `Play Workshop Mode Development.cmd`(709C) → System → Save/Load pages → Return, menus only. Next actionable step: resolve the remaining normal image-load virtual/resource receivers underX10, binding their resource/backend writes to candidate versus caller owners before B7; retain full callback/AE/outcome/adoption/gameplay/writing/performance gates.
