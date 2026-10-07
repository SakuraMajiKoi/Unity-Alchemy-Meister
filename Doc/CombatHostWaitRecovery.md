# Native authored waits and host pacing

## Current143 runtime /144 internal audio — 2026-10-05

Build143 four repeated representative animated/compact profiles zero overruns;
full rendered/savev4 proofs PASS.149 WinMM/400,087 flagged-journal/96 callback VM/
171 instruction-tail checks PASS.144 audio7,065 factor/backend-order and107
strict periodic/actual-voice-restoration guard checks PASS, headless only.
Native host callbacks use reserved37/FIFO/sentinel-10, not caller+1 nesting;
skip08000000 specifically owns held/mouse polling after higher wait branches.
Physical suppression/side effects, actual audio backend journaling and atomic
GameSession/replay/save activation still gate C3/C4. See native input/audio docs.

## Current checkpoint — 2026-10-05

Accepted player Build141 four repeated animated/compact profiles zero overruns;
full pixels/state/savev4 proofs PASS. Internal141 callback bank/VM/journal and
142 pure physical queue/controller owners remain unactivated.142 headless proofs:
2,172 keyboard/mouse/settings,90 controller checks; repeat217 exchange/protected
saves PASS. Actual GameSession clock/input/save activation remains pending.
See CombatNativeInputDispatch.md; earlier133 timing checkpoint below retained.

## Recorded internal clock/VM checkpoint133 — 2026-10-04

119 serialized clock-journal/rebase checks,140 actual-VM C8 wait checks at
30/60/120/240Hz and510 separate CC/CD callback checks PASS, together with
137332 deadline assertions and repeated217 authentic exchange assertions.
The binding is internal and unactivated in production. Legacyv1-v4 replay stays
unchanged; experimental native activation cannot write a legacy save.

NativeCallbackOwner131 immediate-field inventory proves CC alone writes63960.
CD does not consume a host-selected input target; FF/100 held-action callbacks
remain separate. CD uses signed duration<=elapsed or skip, resets origin before
target=-1 handling, and checks resource identity. No completion tail belongs to
this callback. New tests cover exact evaluation/progress, signed wrap/equality,
zero/negative intervals, absent targets, ownership and fresh replay.

Complete physical input queue/held hosting and versioned session policy before
activation. In particular, draining FIELD's repeated authored1ms sleeps on the
Unity thread is not a valid generic host. See CombatLiveTimingPolicy.md.
Current133 default/compact full pixels/state/save proofs PASS; active machine
comparisons PASS with one isolated animated A final-return GC frame18.650ms
versus B16.609ms. Compact maxima16.407/15.895ms, zero overruns. Preserve isolated
failure evidence and prior125 zero-overrun reference.

## Pending-wait input and arithmetic checkpoint — 2026-10-04

Five measured active gameplay boundaries now pass Build116 two independent
339-frame profiles (max15.722/15.746ms, zero overruns). This does not close
authored host timing. Clock work must retain the accepted performance/pixels/state
baseline and preserve old v1–v4 histories.

Numeric exports NativeWaitInput117, NativeWaitDevices118 and NativeWaitLevels119
recover the two distinct input polls. Manager004661C0 consumes queued keyboard
action bits through00465B10 (input+FDC is ORed into output then cleared), consumes
queued mouse edges through00465C60 (input+FD8, native swap/binding mapping), and
uses gamepad edge/latch poll00465DC0. It injects skip bit0x40 from input+FD4.
Per-instruction004110F0 instead calls00466200: keyboard00465A80 reads held
GetAsyncKeyState values through256 native bindings; mouse00465B30 reads held
buttons using GetSystemMetrics(SM_SWAPBUTTON); controller00465CC0 polls held
directions/buttons. It then consumes queued mouse edges and applies skip,
CancelMesSkipOnClick and dispatch/progress semantics. Controller polls use
separate cached snapshots with native elapsed>20ms refresh; do not conflate
their level and edge masks.

Main00411A40 continues Windows message dispatch and reached audio/movie manager
work while flag1 waits. Its flag1 branch queries0044C950 and clears flag1 only
on nonnegative completion. That branch does not call004661C0 or004110F0.
Therefore pending wait does not itself consume queued keyboard/mouse edges;
held input is sampled by the instruction path after wait. Manager/movie waits
with other flags have distinct poll paths. Skipping all host input collection
or feeding every pending-wait pass to script callbacks is incorrect.

Sys4NativeDeadlineTimer is a clean-room arithmetic owner only, currently NOT
attached to VM/live clock. It accepts recorded uint32 timestamps and a mandatory
caller-owned sleep-tail callback. Start/restart/duration, periodic equality,
signed wrap, lateness/skipped periods and completion-tail order follow the pinned
0044C8C0/0044C8F0/0044C930/0044C9C0/0044C950 contracts. No real sleeps in tests.
NativeDeadlineTimer120Verified repeats137332 assertions plus217 authentic
exchange assertions; original/protected inputs unchanged. An incorrect synthetic
skipped-period expectation was corrected from4 to3 (elapsed81/duration16 minus
previous tick2); production arithmetic was unchanged by that correction.

### Next policy implementation gate

Build123 shares A5198 between manager and transition/audio flags (163 bit/manager
assertions and full animated/compact runtime/save proofs PASS). Build124 isolated
C8 progress/skip correction passed54 synthetic cases but timed out legacy replay:
when the old virtual-clock polling path skips its sleeps, it loses time advancement
and spins. Isolated correction and its prototype tests were removed. Native
progress3/skip-before-operand must be integrated atomically with the recorded new
clock policy; do not retrofit it into legacyv1–v4 execution. NativeHostFlagsLegacy125
repeats137332 timer,163 owner and217 exchange proofs successfully after removal.

1. Review explicit fresh-history timing journal/version before wiring timers.
   CombatLiveTimingPolicy.md records this bounded implementation contract.
   Capture unsigned clock observations, manager-pass/input ordering and short-tail
   completion; never infer wall elapsed from display frequency or logical slice count.
2. Keep v1–v4 replay under accepted legacy policy. A live policy switch after
   restoration must itself be journaled at the exact input boundary for later saves.
3. Pending C8: service reached managers using the sampled host clock, preserve
   queued edges, execute no further instruction before native completion. A1–4ms
   authored tail completes only after its actual recorded wait, never early.
4. Pure budget continuations consume no invented milliseconds; C8 signed<10
   direct Sleep and skip behavior remain distinct. Negative DWORD durations cannot
   silently become immediate/no-op. Resolve their bounded host contract before use.
5. Prove equal authored timing at30/60/120/240Hz, held/down/up input across waits,
   manager order, wrapped timestamps, replay/save restoration and all five active
   budget boundaries. Only then make policy production default.

Agent test: arithmetic/native input review PASS; live integration remains OPEN.
User test optional during work: Load Data, move left, inspect complete instant
forecast, RMB instant return. Mandatory original-video battle comparison follows
production timing/audio/readiness and final agent suite.

## Evidence — 2026-10-04

Research includes Readable_BIN_Files opcode200 (`sleep`, one operand), effective
BTL/ADDEXP scripts and native census handler0041EFB0. Readable labels alone do
not prove timing. Repeated numeric audits retain effective script hashes.

Native C8 publishes context progress3. Unless skip flag0x08000000 suppresses
waits, it evaluates the one operand. Durations whose signed value is below10
call Windows Sleep directly; larger durations set control flag1 and initialize
timer engine+0x635E0 through0044C8C0. Negative Sleep operands are passed as DWORD;
do not reinterpret them as an immediate managed wait.

0044C8C0 sets next tick1, captures unsigned timeGetTime into+0x14 and writes
duration+0x18, replacing zero with1. 0044C8F0 resets origin/tick while retaining
duration;0044C930 changes duration only, also replacing zero with1.

0044C9C0 is a periodic elapsed-step query used by the BGM fade timer+0x636DC.
It checks disabled+0x10 and positive signed duration, computes wrapped32 elapsed
and next-tick*duration, and returns-1 until the signed difference is negative.
After crossing, it stores lateness, updates tick to elapsed/duration+1, and
returns skipped tick count. Equality does not fire this periodic query.
Do not assume this is the same deadline comparator used to finish C8.

0044C950 is the completion-style query used by the manager's flag1 branch.
It computes the same wrapped32 remaining difference. Remaining>=5 returns-1;
remaining1–4 calls Sleep for that exact remainder, then projects elapsed to the
deadline. Remaining<=0 completes immediately. It stores lateness and advances
tick through signed division. Therefore a live policy must account for this
authored short blocking tail; equality and the four-millisecond look-ahead
cannot be copied from the periodic0044C9C0 query.

Numeric exports: `Tools/Artifacts/CombatC3Animated/NativeWaitPump`,
`NativeWaitDeadline`, `NativeC8Wait`, `NativeWaitCompletion`.

## Current defect and implementation requirements

Legacy managed RequestSleep advances virtual time by the requested duration
immediately. Remaining-budget carry prevents repeated catch-up overspending,
but Unity's first Tick is unconditional, so a16ms wait can still execute every
4ms display at240Hz. External movie start clocks fix movie delay owners only.

Before adopting a new policy, preserve native manager/input order during pending
waits and the recovered0044C950 completion tail. Merely skipping Update
would lose physical/action edges and stop manager/movie/animation service.
Merely clamping frame rate would conceal the defect. Changing virtual clock
advancement without recording host elapsed would break deterministic replay.

Required policy review: pending wait origin/deadline, synchronous versus manager
wait, zero/signed/wrap/skip behavior, input captured during waits, immediate
instruction-budget continuations, elapsed manager calls and checkpoint replay.
Old v1–v4 histories must retain their accepted deterministic policy. Fresh live
history must record enough timing/policy to replay every input and observation.
Generic New Game must acquire the same preparation/time policy as checkpoint Load.

Agent test: native exports/readable metadata review completed; host policy remains
OPEN. No new timing implementation or blanket opcode coverage claimed.
User timing comparison remains mandatory at agent-ready C3 completion.
