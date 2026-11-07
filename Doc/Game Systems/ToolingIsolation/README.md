# Tool isolation research

Read the permanent [IsolationContract.md](IsolationContract.md) first. External analysis remains blocked; [isolation_guard.py](isolation_guard.py) is the unchanged non-executing baseline.

The next-step [execution boundary design](ExecutionBoundaryDesign.md) compares restricted Windows accounts/tokens/AppContainer with a dedicated offline VM. It recommends fresh per-attempt VMs conditionally on approved platform, ownership, capacity and a narrow controller. It lists exact future setup/authorization requirements and remaining gaps.

The [verification plan](VerificationPlan.md) separates safe static/synthetic checks from later explicitly authorized live boundary and Ghidra tests. [confinement_design.py](confinement_design.py) is an in-memory consistency model, not a launcher or sandbox. [test_confinement_design.py](test_confinement_design.py) records reproducible results/source snapshots in new UUID attempts; all plans retain `execution_permitted: false`.

All prior evidence and failures remain immutable. New design documentation does not amend accepted workspace policy, authorize host modifications or resume opcode research.
