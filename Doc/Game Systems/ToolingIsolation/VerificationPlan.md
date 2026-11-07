> **2026-10-12 active-policy addendum:** The user has explicitly authorized the [trusted Ghidra 12.1 workflow](TrustedGhidra/OperatingMode.md), including legitimate normal user-level application state. The offline-VM architecture is optional for that mode. The unchanged baseline guard still never executes tools. The text below is the retained historical contract/design/verification record; its earlier VM/live-authorization blockers do not override the new narrow exception. Other safety, quarantine, ownership and evidence requirements remain binding.

# Execution-boundary verification and acceptance

This plan accompanies [ExecutionBoundaryDesign.md](ExecutionBoundaryDesign.md). **No live test is authorized.** Existing [isolation_guard.py](isolation_guard.py) must remain unchanged and refuse execution. Passing design tests proves only consistency of modeled safeguards. The VM, security policy and controller do not yet exist as reviewed implementation artifacts.

## Safe checks completed by this task

The pure [design model](confinement_design.py) imports only `re`; it contains no OS/file/process APIs. The [synthetic test driver](test_confinement_design.py) uses audited standard-library imports and the unchanged guard's fresh allocation/exclusive writer. It reads relevant owned documents, instruction bytes and four specifically pinned Ghidra EXE files as inert bytes, writes only new UUID attempts, and uses no child processes, native security APIs, accounts, registry or mappings. [InstalledNativeWorkers.json](InstalledNativeWorkers.json) records that limited EXE inventory; it is not a transitive dependency allowlist.

Reproduce through the contract's existing safe inspection profile:

```text
C:\Python314\python.exe -I -S -B "Doc/Game Systems/ToolingIsolation/test_confinement_design.py"
```

This is a trusted static/synthetic Python check, not permission to run third-party launchers. It allocates new evidence on each invocation. No Ghidra, Java, VM, native helper or inspected external program is invoked. Results include source snapshots/pins, baseline/policy before-and-after hashes, interpreter flags, test log, synthetic consistent plan and an intentionally unresolved non-synthetic template. `execution_permitted` remains false even if all authorization flags are edited true. Plans are data, not broker requests.

Checks cover all forbidden integrations; all required control declarations; missing/unknown fields; incomplete pins; path/device/traversal/remote endpoint substitutions; invalid resource caps and missing native/OS overhead; duplicate attempt/VM/pipe identities; unauthorized journal transitions; failure/sealed-attempt reuse; baseline launch refusal; no environment mutation; model AST execution/mutation exclusions; and documentation links.

The model validates exact declarative field/layout names and booleans. It does **not** prove actual directory exclusivity, effective DACLs, VM settings, hash provenance, script safety, stream parsing or kernel enforcement. Resource values in the fixture are planning examples, not host measurements or approved limits. A real controller must reject unknown fields, resolve actual pins and authenticate authorization independently; these functions must not be repurposed as a permissive execution gate.

## Stage 0: separately authorized provisioning review

An independent reviewer must be able to reconstruct these facts without trusting the launching agent's summary:

| Artifact | Evidence required before first boot |
|---|---|
| Platform | Approved machine, virtualization build/security patch level, required edition/license, available capacity and permitted control-plane effects. No assumption that local Hyper-V is enabled. |
| Base | Immutable image/tree hashes, installation provenance, guest OS/tool/JDK/runner inventories; no original executable evidence/saves/quarantine content in base. Parent read-only protection and retention dependency list. |
| Storage | Explicit untracked broker-private root separate from agent-writable metadata, identities/volume IDs, inherited provisioning ACLs, no reparse ancestry, no shared temp/default config/checkpoint/smart-paging locations; hardlinks/reparse races addressed with opened handles. No privileged writes through agent-writable parents. |
| Controller | Reviewed source/binary pin, narrow authenticated API, privileged service identity if needed, fixed root/profile enforcement, no arbitrary commands/paths, no general agent admin rights. Actual one-time host service/ACL changes separately listed and authorized. |
| Guest policy | Non-admin worker, private profile/registry, tool read/execute policy, original EXE/DLL execution exclusion after copy/rename, fixed approved script/classpath inventory, JIT-compatible restrictions. Policy hashes and denial logging. |
| VM | Controller-created immutable VM GUID, per-attempt disk/config paths, no NIC/shares/integration leakage, no migration/automatic checkpoints, budget. Version-specific COM port support established without weakening firmware/code protections. |
| Export channel | Local UUID pipe, documented endpoint creator, effective DACL/token identities, secure connection and exact VM peer association; bounded raw capture/parser design and quotas. Unknown peer/permissions block the run. |
| Input media | Existing native-evidence pin plus newly built read-only media hash; only permitted native code/numeric evidence, never saves/quarantined scenes. No native evidence execution. Private data is excluded from version control/redistribution. |
| Authorization | Signed or access-controlled user/admin approval of exact profile hashes/storage scope, setup changes, quotas, owned-VM stop rights and first test; boolean fields in a plan are insufficient. |

An admin provisioning script should itself undergo static review before execution. Do not acquire broad rights, edit host-wide settings or use global service credentials merely to simplify automation. No production VM/runtime/Claude resources belong in this profile.

## Stage 1: future harmless live boundary tests

Requires **separate explicit authorization**, new attempt and pinned harmless canaries. Does not launch Java/Ghidra. No probes address actual Claude files, protected originals, saves, another agent's output or user processes. Use synthetic sentinels representing protected resources, and a synthetic unrelated process only on a separately authorized disposable test host. On the working host, inspect effective token/resource rights and configurations rather than attempting interference with unrelated processes.

| Test | Expected proof and failure outcome |
|---|---|
| Host resource invisibility | Guest cannot reach host paths, AppData, registry, installed tools, temp, repository or drive mappings; no host shares/NIC/redirection. Correlate VM configuration and guest view, not just a failed string-path lookup. |
| Guest allowed writes | Guest worker writes each owned work/home/settings/cache/tmp/projects/exports/log destination; captures permissions and final paths. Guest OS/profile registry/log writes persist only in the attempt disk. |
| Guest denied writes/execution | Harmless tool-tree/base/input-media write attempts denied; pinned synthetic executable/DLL outside allowlist denied even after copy/rename. Never execute original game as a negative test. |
| Process closure | Harmless parent/child/grandchild/native-worker fixtures inherit account/job; denied breakaway/service creation; guest telemetry captures hashes/status. Host unrelated processes remain unreachable. |
| Endpoint security | Exact owned VM/pipe association, DACL and peer checks; wrong identity/remote pipe/collision refused. Existing pipe is never repaired/replaced. Record actual permissions, not UUID secrecy alone. |
| Parser robustness | Synthetic malformed/truncated/over-budget frames, duplicate IDs, control escapes, absolute/traversal/ADS/device names and executable/archive payloads rejected with bounded capture. No destination overwrite or execution. This task supplies no implemented serial parser. |
| Evidence preservation | Forced guest fixture crash retains partial capture/disk and seals failure; retry gets new VM/disk/pipe/project. Disk full, unavailable capacity and stale lease fail before starting. No repair/delete/reuse. |
| Owned lifecycle | Normal guest flush/shutdown completes; deadline uses only owned VM handle/ID, never process names/PIDs. Deliberate hard-stop test separately authorized, with corruption risk stated. |
| Host bookkeeping | Authorized controller/Hyper-V writes confined as scoped, incidental OS logs explicitly identified. No Ghidra/JVM host preference/cache writes possible. Observe existing approved monitoring rather than deploying host-wide tracing without permission. |
| Quotas/contention | Measure host and guest CPU/memory/disk pressure using approved counters. Refuse insufficient capacity; no reprioritizing/terminating Claude or Unity. Thresholds are user-approved, not guessed. |

Reviewer records source/policy pins, raw observations, failed probes, expected-versus-actual outcomes, attempt identity, stable process/VM handles, resource paths and limitations. Guest traces alone cannot prove host integrity; combine host configuration/controller audit with guest observations. Do not claim a few denied writes prove every syscall or hypervisor attack is safe.

## Stage 2: future Ghidra compatibility/confinement test

Only after Stage 1 is accepted and a concrete Java/Ghidra test is explicitly authorized. Use another fresh VM/attempt; no opcode semantic analysis. Start with approved synthetic native input if sufficient, then read-only pinned evidence only within approved scope.

1. Independently verify the direct JVM argument/classpath vector against pinned installed launch sources, including launcher/bootstrap differences and all required JVM/native module settings. Review script args, exporters and analyzer/plugin closure. No source/vendored launcher modification.
2. Check early startup, Preferences/settings/log initialization, legacy-home lookup, registry-backed Java preferences, cache-to-temp fallback, PackedDatabaseCache, temporary native extraction, JVM crash/perf/attach routes and launcher-independent extension discovery. Unexpected guest writes remain contained but must be recorded/reviewed; no host fallback permitted.
3. Exercise approved native decompiler worker creation and loaded libraries under the guest job/code policy. A failure of JIT/native loading does not authorize disabling the execution allowlist. Report the minimum missing dependency and rerun only under a newly reviewed pin/profile.
4. Prove protected media/tool tree unchanged and all projects/exports/logs fresh. Keep raw capture, guest disk/process/effect logs and before/after hashes. No overwrite/deleteProject/reopen flags or same-project retries.
5. Accept only bounded export records from the pinned approved script. Original strings/assets, arbitrary files and broad binary dumps do not become publishable because the VM is isolated. Record truncation, failure and flush state honestly.
6. Measure resource use, worker completion, startup/export cost and shutdown; CPU/RAM/disk budgets stay within approval. Treat tool success and sandbox success as separate results.

## Stage 3: reusable standing profile

Ordinary operation without recurring user intervention requires a separately granted standing authorization for the accepted immutable platform/base/controller/policy/tool/script/input-class hashes, storage roots, maximum resource budget and owned-VM lifecycle powers. No base mutation, evidence cleanup, new tool/native module, network/integration capability or semantic workstream expansion is implied.

Every future session revalidates pins, controller/platform identity, exclusive attempt allocation, actual VM settings, endpoint ownership and capacity before startup. Any mismatch blocks and records a new rejected attempt. Preserve old attempts and failed streams indefinitely unless a later explicit retention policy authorizes deletion; never delete to make a run succeed. Update the standing profile only after review and new proof. The baseline non-executing guard remains available and unchanged throughout.

## Remaining uncertainty register

| ID | Open question | Next authorized step |
|---|---|---|
| B01 | Is a suitable hypervisor/guest license/capacity already available? | User-side platform inventory and selection; no platform was inspected here. |
| B02 | Can broker privilege and all config/save/paging paths be constrained to fresh owned VMs without broad agent admin access? | Narrow controller implementation plus static API/ACL review, then Stage 1. |
| B03 | Does selected VM generation/build provide usable COM transport with provable endpoint ACL/peer ownership? | Setup review and harmless live test. Fail closed; no shared-folder fallback. |
| B04 | Does enforced EXE/DLL policy permit the pinned JVM/JIT/Ghidra worker closure while excluding originals after copy/rename? | Guest-only policy construction, canary validation, then Stage 2. |
| B05 | Which launcher module/bootstrap flags and startup dependencies are needed by a direct JVM call? | Read pinned source as data; review exact vector before Java authorization. |
| B06 | What full input/tool/worker/policy/base/controller hashes bind the live profile? | Independent pinned inventories. Template deliberately unresolved. |
| B07 | What CPU/memory/IO/storage caps avoid unacceptable interference with concurrent development? | User-approved capacity thresholds and measured live sample; zero contention cannot be guaranteed. |
| B08 | Which host Hyper-V/controller event/config effects are unavoidable and accepted? | Explicit control-plane authorization; separate machine if unacceptable. |
| B09 | How are failed disks and base dependencies retained without capacity exhaustion? | Approve sufficient private storage; stop on exhaustion. No automatic cleanup. |
| B10 | Are private media and exports excluded from tracking and content-policy violations? | Provision exclusion/permissions and review bounded export schemas before construction/publication. |

No speculative workaround, original-game execution, shared drive mapping, host cleanup or deferred opcode investigation is permitted to resolve these questions.
