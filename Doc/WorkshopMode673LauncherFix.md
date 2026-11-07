# Workshop Mode 673 launcher fix — 2026-10-21

User-reported startup failure retained in CodexWorkshop673User-20261021-183155/Player.log and registered as a2aebe472ba918d9e8fbaa25. Root cause was the missing --canonical-field-report argument required by mission-town. Install rejected the route, then legacy startup produced the misleading missing-data-folder message. No data migration is needed.

Changed Tools/Automation/Launch-CodexWorkshop673.py to supply its own Reference report directory and frame journal. Play Workshop Mode Development.cmd continues to call that launcher. Runtime/build673C unchanged. Added bounded Verify-CodexWorkshop673Launcher.py to execute the real launcher with hidden diagnostic isolation; it does not operate user-owned processes or take focus.

Agent test: real corrected launcher on the exact673C binary PASS; mission-town visits2/2, no failures, town readiness and local input handoff. Source hash checked; owned process retired. Evidence Tools/Artifacts/Frontend576/CodexWorkshop673User-20261021-183451/launcher-verification.json. Town framebuffer hash matches the previously inspected673C frame; no duplicate viewing. Every over-target measured frame added to FB-038; existing runtime performance gate remains open.

User test must: close the failed window if still open, rerun Play Workshop Mode Development.cmd, wait for town and confirm location hover. Next actionable step: after that mandatory entry check, prepare Home/STUDIO entry.
