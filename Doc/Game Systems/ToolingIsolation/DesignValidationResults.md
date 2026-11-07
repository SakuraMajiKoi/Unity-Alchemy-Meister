# Execution design task results

Scope: static OS-boundary design and safe synthetic validation only. No Ghidra, Java, VM, privileged helper, native worker, original executable or inspected external launcher was executed. No accounts, ACLs, registry, mappings, installed applications, global environment, unrelated processes, runtime files or shared planning/progress were modified. The trusted Python checks used the baseline contract's `-I -S -B` profile. No live platform or kernel confinement claim is made.

## Deliverables and validation

- [ExecutionBoundaryDesign.md](ExecutionBoundaryDesign.md): conditional offline-VM recommendation; Windows account/token/LPAC comparison; actual launcher/native-worker requirements; separate broker-private and agent-visible namespaces; guest policy; export/lifecycle ownership; performance limitations and exact future setup/authorization requirements.
- [VerificationPlan.md](VerificationPlan.md): independently reviewable provisioning records, synthetic/live acceptance stages, standing-profile gates and ten unresolved boundary questions.
- [confinement_design.py](confinement_design.py): pure consistency model, no launcher or OS queries; reports `execution_permitted: false` for valid and invalid plans.
- [test_confinement_design.py](test_confinement_design.py): trusted static/synthetic driver and fresh evidence snapshots. Model controls, refusal/collision/ownership cases, interpreter flags, baseline/policy preservation, document links and four inert native EXE byte pins checked.
- [InstalledNativeWorkers.json](InstalledNativeWorkers.json): four Ghidra-tree Windows EXE path/size/SHA-256 pins. Presence alone does not prove invocation/dependencies/effects or grant execution.
- [README.md](README.md): local discovery entry point. Existing permanent workspace contract reference is preserved.

Final [18-test result](Attempts/ff418dcab71d4ee6842867b1002cb065/result.json) is **PASS**, zero failures/errors. [Test log](Attempts/ff418dcab71d4ee6842867b1002cb065/test.log), [source snapshots](Attempts/ff418dcab71d4ee6842867b1002cb065/scripts/), [synthetic plan](Attempts/ff418dcab71d4ee6842867b1002cb065/synthetic-plan.json) and [unresolved live-plan template](Attempts/ff418dcab71d4ee6842867b1002cb065/unresolved-plan-template.json) permit independent reproduction. The template deliberately lacks real pins; it is not runnable or authorized. Invented fixture pins remain labeled synthetic.

Earlier [16-test pass](Attempts/818a44fa69d84dcd862785fc44576867/result.json) and its snapshots remain intact. Subsequent review tightened the design by separating privileged broker storage from agent-writable parents, rejecting boolean schema/empty admission, adding malformed-input checks and pinning/rechecking installed native EXEs. The final rerun validates those changes. There were no failed test attempts in this design task; all failures from the earlier isolation audit remain retained unchanged.

Baseline guard SHA-256 remains `de0b8d667f57771096fc430ed3ec578feca89cb43a040b143fad611363c50dcf`; baseline contract remains `5131a7788c8fc44d72e22ed2e6f1e7eae3f8510c09f8f08b1e077aa4893fb685`. Workspace instruction bytes were unchanged across both runs, SHA-256 `1d293c583a68b9ac7bb6d56cd3cf92a432eda72cea48b4ad65f1f73ec2b3bf82`. Per-file source before/after hashes are in the final result. This results document is a subsequent task report and is not part of that earlier snapshot set.

## Authorization and unresolved limits

Minimum future sequence: user/admin confirms or provisions a suitable platform and private untracked storage; reviews/deploys a narrow controller and guest policy; explicitly authorizes a pinned harmless VM-only test; after boundary proof separately authorizes a bounded Ghidra compatibility test. A standing immutable profile can then authorize ordinary fresh runs without repeated user intervention. No setup or live-test authorization has been granted by publication of this design.

Principal risks: platform enablement/reboot if needed; CPU/RAM/IO contention; a privileged controller or pipe-identity defect; guest code-policy/JIT/native compatibility; hypervisor/device/output-parser attack surfaces; unbounded failed-disk retention; proprietary media leakage if tracking/exclusion is wrong. The exact controller/ACL/policy implementation remains to be reviewed, not falsely marked ready. Host virtualization bookkeeping must be explicitly accepted; if any same-host bookkeeping or resource competition is unacceptable, use a separate physical research host.

The model is neither kernel enforcement nor independent proof of actual host settings. Unknown capabilities, paths, endpoint permissions, hashes, native dependencies, capacity or authorizations block the affected operation. No shared-drive, host-setting, folder-share, disk-mount, evidence-reuse or process-kill workaround is permitted. Opcode semantics remain deferred. This design task stops here.
