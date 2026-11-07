# Current operating guide

The execution environment is **not operational**. This folder contains working protocol/evidence/admission/lifecycle components, not an installed Hyper-V broker or a provisioned guest. The immutable baseline still refuses every external launch.

## Available operations now

Run the actual implementation's safe synthetic suite through the established trusted interpreter profile:

```text
C:\Python314\python.exe -I -S -B "Doc/Game Systems/ToolingIsolation/Controller/test_controller.py"
```

It creates fresh UUID evidence, source snapshots, complete test logs and a review of existing isolation results/failures. It executes no Java, Ghidra, VM, original executable, native helper or child process. Synthetic accepted/failed captures are explicitly labeled synthetic and never promote live acceptance.

Prepare a fresh rejected execution attempt:

```text
C:\Python314\python.exe -I -S -B "Doc/Game Systems/ToolingIsolation/Controller/host_evidence.py" --owner research
```

Expected result: exit 2 / BLOCKED, new execution manifest and journal, `execution_permitted: false`. This is a tested metadata operation, not a VM launch command. There is no run, arbitrary-command, stop-process, repair or cleanup option. Do not edit JSON flags to bypass missing prerequisites.

[Inspect-Platform.ps1](Inspect-Platform.ps1) records only non-mutating OS edition/service/module/drive/token metadata, without importing Hyper-V or invoking VM APIs. Equivalent checks produced [HostInspection.json](HostInspection.json). Do not use historical free disk/CPU observations for resource admission. Free physical RAM, active performance-sensitive work and platform identity must be independently established at the future live admission point; unknowns refuse admission.

## Implemented numeric channel

[host_core.py](host_core.py) implements KAMISO1 framing: network-byte-order header `8-byte magic, uint32 version, uint64 sequence, uint32 payload length`; payload is bounded ASCII JSON; final 32 bytes are HMAC-SHA256 over `attempt UUID bytes + header + payload`. The key is 32 fresh random bytes per future attempt, delivered only in broker-private input media, never command lines or logs. HMAC authenticates data possessing that key; it does **not** replace OS pipe DACL/peer/VM identity checks.

Only fixed `status`, `metric`, `numeric` and terminal `end` schemas are accepted. No filenames, path fields, arbitrary text, archives, executable payloads or native assets. Numeric IDs generate exclusive export names. Integers are unsigned 64-bit; booleans, floats, constants, oversized integers, duplicate fields, excessive nesting, unknown fields, Unicode, replay, reordered frames, duplicate exports, malformed headers and incomplete endings fail closed. Status transitions, record count, stream size, read size and monotonically advancing deadline checks are enforced.

[host_evidence.py](host_evidence.py) integrates that parser with the unchanged guard's fresh cooperative evidence allocator. It preserves bounded raw prefixes and accepted numeric exports, creates new journal files rather than rewriting one log, records transport/setup failures and seals attempts against continued use. Existing destinations cannot be overwritten. This writer is **nonprivileged agent metadata**, not OS-enforced private broker storage. No claim is made against malicious same-user namespace mutation.

## Failure behavior and maintenance

Failures retain capture fragments, exports, manifest and result. Retries allocate a new identity; never repair, delete, reopen or overwrite the old attempt. Do not interpret a later protocol pass as resolving the initial setup failure or proving live confinement. [ImplementationStatus.md](ImplementationStatus.md) links each retained outcome.

No installed environment presently needs maintenance. Future operation requires a separately approved broker-private root/base, retention capacity and an accepted standing profile. On unknown ownership, stale lease, changed pins, missing capacity or policy, block rather than change host settings, move drives, kill processes or reclaim evidence. Base/tool updates create new immutable versions and need new review; standing authorization does not permit cleanup.

## Minimum unblock

Provide a user/admin-provisioned supported Windows Pro/Enterprise (or Windows Server) Hyper-V host and approved private storage, or explicitly approve a local edition/licensing/setup plan. Current Home/Core host is not supported for client Hyper-V; `vmcompute` is not evidence that VM management is provisioned. No upgrades, feature enablement, firmware/registry/ACL/account/service changes, installations or reboots have been performed.

After selecting the platform, the next agent milestone is implementing/reviewing the narrow OS adapter and concrete broker/guest setup against that platform, then requesting approval for only the necessary admin changes. Stage 1 and Stage 2 each need their own concrete live-test authorization, in that order; Stage 3 standing use requires explicit approval after both pass. [standing_profile_spec.json](standing_profile_spec.json) names the required bindings but grants no permission. [guest_configuration.json](guest_configuration.json) is unprovisioned configuration data, not installed security enforcement.
