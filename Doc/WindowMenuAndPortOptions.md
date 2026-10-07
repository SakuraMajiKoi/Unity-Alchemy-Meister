# Window menu, debug, and Port Options parity plan

Status: requirements recorded 2026-09-01; implementation intentionally waits until in-game Configuration parity completes.

## Display sizing backlog — user confirmation 2026-10-01

User accepts the current changed window resolution for now and requires eventual proper fullscreen, a window client area fitting the selected resolution, and resolution changes. These presentation requirements are deferred from combat logic; record them alongside native window/menu recovery.

Recover original supported modes/defaults/config persistence, logical 1024×576 canvas scaling and aspect ratio, pointer-coordinate mapping, DPI/monitor/focus/minimize behavior, and fullscreen menu lifecycle. Compare gameplay/VM/RNG state across identical logical inputs at different output sizes. A mode or resolution change must preserve combat state and obey proven original timing/focus behavior. Keep game-owned logical-frame captures separate from output-window size assertions; the current 1422×693 versus required 1280×720 suite surface discrepancy remains open. See `Doc/CombatRequirements.md` display acceptance checklist.

## User-observed original contract

- Windowed mode shows native top title/menu area.
- Fullscreen hides top menu; moving pointer close to top reveals it.
- Supplied windowed screenshot proves top-level labels: `Game(G)`, `Save Image(S)`, `Message(M)`, `Configuration(C)`, and `Help(H)`.
- Submenu contents, enabled/disabled states, checks, shortcuts, nesting, activation timing, and fullscreen reveal/hide thresholds remain evidence-open. Never infer them from label names.

## Port expansion contract

- Preserve original menu behavior as vanilla baseline.
- Add separate opt-in `Debug Options` and `Port Options`; do not silently mix remaster behavior into original menus.
- First planned debug option: launch straight to title screen. Default remains authentic disclaimer/logo/movie route.
- Debug/Port settings need persisted schema, command-line override for automation, visible state, reset/default behavior, and tests. Hidden debug options must never alter vanilla runs unless enabled.

## Required oracle captures when this becomes active gate

Ask user for one screenshot per opened top-level submenu, including disabled/checkmarked items and any nested submenu; one neutral windowed bar; one fullscreen frame hidden; one fullscreen frame revealed by pointer near top. If menu content changes by title/VN/SRPG state, request each distinct context. Short video preferred for fullscreen reveal/hide timing.
