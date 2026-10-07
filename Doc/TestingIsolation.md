# Workstation-safe port testing

## Incident and cause (2026-09-07)

Configuration gamepad automation used global Win32 focus, topmost, pointer, mouse, and keyboard calls. Screenshot helpers used `Graphics.CopyFromScreen`, copying desktop pixels rather than Unity's framebuffer. Focus races and guessed sleeps let browser/VS Code occupy captured coordinates. Unity legacy input did not reliably consume injected OS events, so route partially advanced and was rerun. Repeated full startup routes, stale/readiness ambiguity, and no SHA-256 deduplication caused excessive time and repeated inspection of an unchanged image.

## Binding rules

1. Game pixels only: Unity `ScreenCapture`, renderer readback, or existing in-player `WriteSnapshot` path.
2. In-process input only: deterministic samples at `Sys4InputSnapshot`/test-driver boundary. No desktop cursor, global keyboard, focus, topmost, or screen capture APIs.
3. State gates, not guessed delays: wait for explicit phase/checkpoint/result with timeout.
4. Focused test first; full regression once after focused pass. Maximum two identical failed runs without code/test change.
5. Hash before viewing. Unchanged hash means no second visual inspection.
6. Physical controller, window focus/chrome, fullscreen edge behavior, and other OS/hardware contracts use required manual user checks when no faithful non-interfering driver exists.

## Evidence contract

Every runtime artifact records player/build identity, arguments, result, log, game-owned capture provenance, and SHA-256. Desktop-derived images are invalid and must not be retained as parity evidence.
