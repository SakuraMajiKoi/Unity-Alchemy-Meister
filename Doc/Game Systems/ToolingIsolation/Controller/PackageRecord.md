# Immutable candidate package record

This task produced an **unaccepted, non-executing implementation package**; it did not provision a VM execution environment.

- [Candidate profile manifest](../Attempts/b0dd562440d74b5c83928395389061a5/execution-profile-candidate.json)
- [Manifest SHA-256](../Attempts/b0dd562440d74b5c83928395389061a5/execution-profile-candidate.sha256): `68c104c94a3332b39000acb08d3deb5e19ec29ea155bf13458b583c8a5233012`
- [Source/document snapshots](../Attempts/b0dd562440d74b5c83928395389061a5/scripts/)
- [Package result](../Attempts/b0dd562440d74b5c83928395389061a5/result.json)
- [25-test actual implementation proof](../Attempts/d6aedcb565794a6a8028536d9dce91ca/result.json)
- [Operating guide](OperatingGuide.md) and [precise implementation/blocker report](ImplementationStatus.md)

The sealer verified that every previously tested implementation/configuration source pin still matched the 25-test result, created a new exclusive attempt and recorded canonical candidate bytes plus their independent digest. No deployment, authorization, guest base, OS adapter or live proof is implied. Those manifest fields remain null and `execution_permitted` is false. Future accepted execution must have a new profile binding real platform/base/policy/controller pins and explicit approvals; do not edit or repurpose this retained candidate.

This record is written after sealing and is not part of the sealed snapshot set. Earlier evidence/failures, baseline contract/guard and workspace instructions remain unchanged. The workstream is stopped at the essential platform/user-admin prerequisite.

The non-executing prepare CLI was also exercised: it emitted BLOCKED/false and created fresh manifests/journals under attempt `e1405c253a4042dbb1b8085e13e818bc`. The shell wrapper initially reported exit 1 for the native nonzero exit, so a separate fresh invocation explicitly propagated PowerShell's LASTEXITCODE; it returned the expected exit 2. Both blocked attempts remain retained. Neither invocation launched a VM/tool or altered host resources.
