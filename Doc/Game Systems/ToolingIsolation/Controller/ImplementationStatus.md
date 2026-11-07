# Execution isolation implementation status

**Overall: BLOCKED by missing user/admin platform prerequisite; not complete or operational.** The approved offline-VM architecture is preserved. No alternative/weaker model, Ghidra/Java execution, live VM test, original-game execution or opcode investigation occurred. No runtime, shared instructions, vendor installation, accepted evidence or unrelated process was changed.

## Platform evidence

Current non-mutating checks report `EditionID=Core`, build `26200`, display version `25H2`; the legacy ProductName string is `Windows 10 Home`. No `vmms` service or Hyper-V management module was returned, `vmcompute` was running, current token is non-admin, and the broker-private execution root does not exist. D: is NTFS with 287,590,830,080 bytes free at inspection; 12 logical processors were visible. Spare RAM, firmware virtualization, guest license/base, service/broker and active performance-sensitive workload status are unproved. [HostInspection.json](HostInspection.json) records observations and the initial CIM access-denied failure. No permission repair was attempted.

Microsoft does not support the Hyper-V role on Windows Home. A Home edition upgrade involves licensing/installation decisions and Hyper-V enablement can require administrative action and restart, so this operation cannot proceed under current permissions. An existing prepared separate host is the least disruptive unblock. [Official platform requirements](https://learn.microsoft.com/en-us/windows-server/virtualization/hyper-v/get-started/Install-Hyper-V).

## Requirement classification

| Requirement | Classification | Actual artifact / limit |
|---|---|---|
| Authenticated bounded numeric framing/parser | **Implemented and verified** | [host_core.py](host_core.py): actual HMAC/sequence/schema/count/size/deadline logic; tested on synthetic bytes. OS serial transport and peer identity remain unimplemented. |
| Exclusive metadata manifests, journals, exports and failure retention | **Implemented and verified** | [host_evidence.py](host_evidence.py): actual guard integration, fresh attempts, exclusive writers, failure result and sealing. Cooperative nonprivileged metadata only, not privileged filesystem confinement. |
| Resource refusal logic | **Implemented and verified** | Exact thresholds, fresh samples, unknown RAM/workload refusal, single-research-VM admission. Trusted live observation provider and OS resource caps are absent. |
| Owned lifecycle receipt checks | **Implemented and verified** | One VM reservation identity, legal transitions, failure sealing and no reuse. No actual VM/process control exists. |
| Host OS VM adapter and narrowly privileged broker | **Blocked by missing user/admin prerequisite** | Not implemented/deployed. No general admin API or arbitrary-command interface was introduced. `request_live_execution` explicitly refuses. |
| Fresh actual VM identities/config/disks; immutable guest base | **Blocked by missing user/admin prerequisite** | Only metadata identities are allocated. No VM/disk/base exists; no VHDX/ISO/original bytes copied. |
| Guest non-admin worker, EXE/DLL policy and Ghidra/JDK/native tools | **Blocked by missing user/admin prerequisite** | [guest_configuration.json](guest_configuration.json) is configuration data, not an account, policy or runner. No claim that declarations enforce controls. |
| Disabled integrations and bounded OS serial channel | **Blocked by missing user/admin prerequisite** | Platform-specific COM/pipe security must be implemented and proven on selected host. HMAC primitive alone does not satisfy this requirement. |
| Stage 1 live isolation | **Blocked by missing user/admin prerequisite** | NOT RUN: no platform/base/broker or concrete live authorization. |
| Stage 2 Ghidra compatibility | **Blocked by missing user/admin prerequisite** | NOT RUN: Stage 1 absent and specific Ghidra test authorization absent. |
| Stage 3 standing profile | **Blocked by missing user/admin prerequisite** | [standing_profile_spec.json](standing_profile_spec.json) has null bindings/approvals; source-pinned package is an unaccepted candidate only. |

Nothing is labeled “implemented but awaiting live validation” when its OS implementation does not exist. Home edition is a demonstrated incompatibility for **local Hyper-V role provisioning**, not evidence that all virtualization is impossible or permission to substitute another architecture.

## Tests, failures and immutable evidence

Final [25-test pass](../Attempts/d6aedcb565794a6a8028536d9dce91ca/result.json), [complete log](../Attempts/d6aedcb565794a6a8028536d9dce91ca/test.log) and [source snapshots](../Attempts/d6aedcb565794a6a8028536d9dce91ca/scripts/) cover real parser/evidence code, HMAC known vector, exhaustive packet split points and single-byte corruptions, seeded chunks, malformed/authenticated hostile JSON, replay/cross-attempt authentication, quotas, clock bounds, guest failure, resource boundaries, exclusive evidence, terminal reuse, transport/setup failure retention and absence of execution/global-mutation APIs. Zero test failures/errors in the final run. Synthetic protocol results are never live isolation or tool acceptance.

Earlier [24-test pass](../Attempts/77d396bc583e4a9287fc24e8d80b06c3/result.json) remains unchanged. Subsequent review added structured sealing for invalid key/timeout setup failures and the 25th test; the fresh rerun verifies that change.

The first run stopped in history collection before running tests because earlier baseline fixtures intentionally write non-JSON raw bytes into `result.json`. Its incomplete attempt `6fa48b1e883f4dc9857a8f19e541606b` remains untouched; [retained failure and pre-correction snapshots](../Attempts/8e43cea4c57345c8880b7a8227f7c116/result.json) preserve the exception and cause. [Full traceback](../Attempts/8e43cea4c57345c8880b7a8227f7c116/failure.txt) is retained. The corrected collector reads every prior result file, hashes it, records malformed artifacts separately and retains their bytes unchanged. It does not repair historical records. [Final history review](../Attempts/d6aedcb565794a6a8028536d9dce91ca/history-review.json) also retains earlier isolation failure diagnostics.

The baseline guard hash is still `de0b8d667f57771096fc430ed3ec578feca89cb43a040b143fad611363c50dcf`. Existing contract/design/verification and workspace instruction bytes are pinned before/after the tests and unchanged. All new code/data/artifacts are confined to ToolingIsolation. Trusted Python was run with `-I -S -B`, without child processes or native OS security calls. The platform query used already-authorized read-only shell inspection; no admin escalation or host-state modification occurred.

## Exact remaining user action

Select/provide a supported prepared Hyper-V execution host and a licensed guest OS/base provision route. Alternatively, explicitly authorize planning a Home-to-supported-edition upgrade and Hyper-V setup on this host; it may require a paid license, feature changes and reboot, and must be scheduled away from concurrent acceptance/performance work. No cost/licensing choice is made for the user.

Once the target is available, broker-private directories/ACL inheritance, narrow service identity/deployment if required, guest account/policy/base provisioning and any host Hyper-V bookkeeping need a concrete separately reviewed admin setup approval. Avoid broad agent administrator or Hyper-V-administrator rights. Then authorize the concrete harmless Stage 1 test; only after its independent evidence passes authorize the fresh Stage 2 workload. Finally approve the fully pinned standing profile. All these gates remain open; arbitrary JSON flags cannot close them.

**Next actionable step:** user supplies the prepared platform (preferred) or explicitly chooses a local upgrade/setup plan. Agent then implements the OS adapter and concrete provisioning package for that platform. Stop here rather than inventing a live deployment, weakening isolation or starting another general design cycle.
