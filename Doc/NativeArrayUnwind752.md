# Native save/load array-unwind audit 752

The bounded R09 compiler-array audit now covers the registered handler, three pinned scope tables, reverse cleanup, local-unwind notification and finally dispatch. This is numeric native-evidence and synthetic component verification. It does not enable B7, replace the active session, close R09, or establish resumed-gameplay acceptance. Runtime750A and user709C are unchanged.

## Evidence and verification scope

[Native review](../Tools/Artifacts/Save752/native-review-A.json) pins four successful, fixed-target trusted-Ghidra operations: 15 exports, 378 listed instruction rows, 371 distinct instruction addresses after checking overlapping instructions for equality. All 16 owned processes retired; 80 pre-job safety checks passed. The reviewed jobs remain under the existing CPU/memory/time/input/quarantine limits. No original game process was executed. Decompiler output was hashed, never retained as shipping code.

The fixed metadata probe reads exactly 84 bytes: three seven-DWORD scope records at 5B2FF0, 5B3010 and 5B3030. Headers and level-zero parent/filter/handler fields are recorded in [scope evidence](../Tools/Artifacts/Save752/fixed-scope-metadata-A.json). The effective image identity remains 977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4. The read-only research MCP identity was checked; its existing catalog was not refreshed or claimed to include these new exports.

| Component suite | Assertions | Cases | Actual scope |
|---|---:|---:|---|
| UnwindA | 43,392 | 7,258 | Reverse-walker/finally projections; completed/remaining object selection; 78 explicit callback-fault frontiers |
| DispatchA | 90,837 | 12,474 | Actual numeric-prologue frames; all 256 flag-byte values, high-word samples, three scope profiles, CPP/non-CPP and cookie-failure boundaries |
| LocalUnwindA | 9,072 | 978 | Numeric handler → local guard → notification → finally → walker sequence; 42 cleanup-fault frontiers |
| Total | 143,301 | 20,710 | Synthetic memory and callback stubs, not native CPU or OS exception delivery |

The interpreters derive from immutable, pinned predecessor snapshots and admit only reviewed instructions/calls. Unknown memory/calls refuse. Object callbacks deliberately clobber volatile registers; they are not implementations of real constructors, destructors or allocation. Injected faults stop at the unproved dispatch/error boundary. These tests do not silently continue a failed destructor or run termination. All three suites passed once; no component test or native job failed. One seal-preflight reporting failure was retained: the follow-up751Bmanifest lacks duplicated assembly-hash fields, which belong to its pinned predecessor751A. The lookup stopped before checklist mutation; the corrected seal uses explicit predecessor provenance. Before-source and failure evidence are retained, with no unchanged retry.

## Native findings

The compiler prologue's encoded scope and cookie offsets match the actual captured frames: header GS offset -2 skips that check, and EH offsets -52/-44/-48 match the three prologue layouts. Each level-zero parent is -2. The walker has filter558253/handler55827C; destructor and constructor have filter0 with finally5582D9/55833E respectively. Stack metadata is temporary compiler state, not a newly invented persistent gameplay owner.

Handler560620 tests the exception record's low flag byte against66hex. The ordinary search route skips filter0 and returns native disposition1 for the walker's non-CPP filter result0. CPP exception code E06D7363 reaches55DDD3. These three scope profiles do not select a positive filter before that unresolved boundary. Consequently the generic callback59ED80, validation56A950, global unwind56BD82 and handler transfer56BD69 are not reached in this scoped proof. Their globals are not assumed zero and the entire generic handler is not declared harmless.

Local unwind56BC60 publishes the parent scope before invoking a finally routine. Nonzero-filter walker scope gets no finally. Zero-filter constructor/destructor scopes call notification55B905 with phase101hex, then55B924 calls the handler held in EAX. Known finally routines dispatch reverse walker558230. The walker decrements the remaining count and moves the pointer before calling the destructor, so failed or already destroyed elements are excluded from remaining cleanup. Successful modeled cleanup restores the incoming registration, stack and nonvolatile registers; it does not unwind the original function back to its caller or establish the OS exception protocol.

Notification55B905 writes three process-global DWORDs: 5C6808=phase, 5C6804=code address, 5C680C=frame. They are not proved debugger-only, harmless, private, persisted or owned by GameSession. The local test leaves their initial values unknown, records the exact writes and retains them when a callback faults. **NEW R10**, revealed by R09/R02/U04/A16, tracks consumers, ownership, lifetime, persistence relevance and exceptional candidate-isolation consequences. This is an unwind-route dependency, not automatically another prerequisite on the verified normal success path, which does not call this notification.

Local guard56BCF0 checks flags against6, validates its cookie and can re-enter56BC60 with saved arguments, then publish an output pointer and return disposition3. Its 21 numeric rows were reviewed but this re-entry was not executed by the synthetic local-unwind suite. OS delivery and nested failure behavior remain R09.

55DDD3 expresses termination intent but nonreturn is not proved: it calls TLS helper55DB0F, optionally invokes TLS+78, then calls fallback566C02. The callback, fallback, cookie-failure target55DEBC and full failure-side effects remain unknown. Ordinary successful-load preservation and port private-candidate failure isolation are separate requirements; a native termination route cannot be called an active-session-preserving load rejection.

Generic validation56A950 calls56A8C0/56A900. A section lookup reaches an unconditional MOV EAX1 after shifting section flags, so its name does not prove read-only-section validation. Generic positive-filter dependencies stay explicit even though these fixed scopes do not reach them.

## Runtime and acceptance boundary

No C# runtime file changed and no new Unity binary or player was run. The seal rechecks runtime750 source/binary identities and immutable fixture hashes. The last actual guarded Unity test remains750A: Title → slot5 prelude → isolated observed audio/transition binding → 12 callback instructions → B7 guard. Caller observations stayed unchanged and private owners retired within that scope. This was not a successful original-save resume. Its private310.6438ms is not complete load readiness; the original <=2s acceptance gate remains open. Existing FB090 slow frames, including three >=33ms, remain recorded and unaccepted; no new frames were measured here.

All prior known requirement IDs, targets, discovery parents and states are retained. [Full persistent checklist](SaveLoadChecklist.md), JSON and chained history distinguish implementation, component verification, integration verification and actual resumed-gameplay acceptance. Version58 has120known /38scopedDONE /82outstanding /15blocked:81start +1new -0closed =82end. The restoration dependency graph remains incompletely audited; none of these counts is a completion percentage. R09 and R08 remain unfinished. Shipping load/save writing and native candidate adoption remain disabled.

Agent test: 143,301 synthetic assertions in20,710cases, four static native jobs and80safetychecks. No native CPU/OS differential, real object allocation, new runtime integration or gameplay acceptance is claimed.

Current User test **optional**: existing `Play Workshop Mode Development.cmd` → System → Save/Load pages → Return, menu regression only. No new original-save loading test is available.

Next actionable step: resolve the 12 remaining normal numbered-loader buffer call sites' extents and aliases from their actual receivers/allocations and immutable slot layout, before extending caller-preservation/B7 admission. Keep R09 exceptional behavior and R10 global ownership as separate unfinished dependencies instead of expanding the whole generic CRT failure graph as an assumed normal-path prerequisite.
