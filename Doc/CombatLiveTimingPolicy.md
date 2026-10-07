# C3 live timing policy review — 2026-10-04

### Runtime152 and native owner recovery154 — 2026-10-05

Current compiled player152: E020C10870E5BD1E9919ED70D5BEB0061E4912ADFDBAEE2540C5F91F124E02BE. Normal animated339-frame profiles max17.647/16.454ms: one isolated final-FIELD overrun retained; comparison PASS, not all-samples-under-budget. Compact239-frame profiles15.980/15.527ms, zero overruns, comparison PASS. Frame attribution retains animated17.037ms (managers1.563/instructions9.038/composition6.246), no collection. Opcode-cost instrumentation disables integer acceleration and is diagnostic only (24.287ms entry/48.702ms final return); never treat those timings as normal gameplay proof. Protected pixels/state/RNG/savev4 pass in these routes. Full final same-build presentation/cancel and native integration acceptance remain pending.

Build148 repeated animated20.323/20.461ms FAIL retained. Extracting rare native route from hot dispatch in149 repaired animated15.152/16.109ms. Compact149 retained one17.533ms collection event. Loading-only explicit collection150 did not prevent gameplay collection overruns and was removed. Native callback bank reconstruction is now explicit opt-in, not default legacy-session work. Authentic legacy FIELD replay reconstructs root targets6044,6232,6420,6608,6868,6796,6862,6928,6951,6967,6944; promotion requires safe root boundary, never a cloned global callback bank.

Source153/154 headless verified, newer than compiled152:80 fake owned-window checks include installation/rollback failure, retained delegate rooting, destruction and exact prior-procedure restoration. No physical window hook executed.27 actual-VM/audio checks include recorded native PCM music base getter/setter aliasing, separation from physical fade and fresh device-free replay. BGM journal commands avoid captured per-command delegates.36 native mouse-region checks prove distinct enter/leave/click tables40C/59C/72C, wrapped nonnegative key bindings7304, first-match/inclusive rectangles and leave-before-enter phase preservation through changed live hover. Post-instruction/message-manager/caret and physical position mapping remain unjoined.

Native voice constructor0048FE90 sets owner+414=1 (engine14914); startup00415A20 and reconfiguration00409620 normalize registry sound.Voice to0/1, with actual manager/index binding via0048A0B0. Toggle004084F0 stops channel12 when disabling then writes registry and applies category setting. Legacy voice gate0 remains unchanged until explicit native policy initialization; no invented pointer availability. NativeVoiceInitialization151/NativeVoiceBinding153 and NativeMouseRouting154/Owners/Lifecycle/Reset154 retain read-only numeric evidence. NativeWindowRecovery153,NativeMusicBank153,NativeMouseRegion154 each repeat217 authentic exchange assertions byte-identically, protected originals/checkpoints unchanged.

C3 OPEN; C4 gated. Continue autonomously: complete reached message/mouse/caret managers and physical ownership; atomic recorded GameSession clock/input/audio activation with versioned workspace save/replay; actual prepared PCM/voice/mixer; New Game readiness; then final same-build performance/pixel/state/save proofs and mandatory original-video user comparison. Earlier147/143 headers are historical, not current build identity. No blanket opcode/effect, full-game performance or physical audio parity claim.


## Preconditions and scope

Latest accepted player143 replaces141: animated16.659/16.327ms,
compact15.203/15.003ms, four zero-overrun profiles; full pixels/save PASS.
143 native callback/routing owners compiled but inactive.144 native BGM fade/
periodic/voice-restoration owners headless only; actual physical backend and
journals still required. See CombatNativeInputDispatch.md/CombatBgmMixerOwners.md.

Current accepted player Build141: animated15.460/15.271ms,compact15.908/15.602ms,
four repeated profiles zero overruns. Older116 preconditions below historical.
141 bank/VM/typed clock-input journal and142 pure physical-input owners remain
unactivated.142 headless only; see CombatNativeInputDispatch.md. Production
activation requires complete physical polling ownership and atomic clock/input/
session/save policy; native-clock histories cannot writev4.

Build116 closes all five measured stalls with two independent339-frame active
profiles (max15.722/15.746ms, zero overruns). Keep this exact default-clock
render/state/save baseline. Native timer/input recovery and137332 arithmetic
assertions are in CombatHostWaitRecovery.md; the arithmetic primitive is not
attached to production yet. This review specifies the next bounded integration,
not an existing parity claim.

Native00411A40 has both a zero-flags direct instruction path and a flagged
004110F0 held-input path. Do not assume every instruction polls input. Native
flag1 C8 waits preserve queued keyboard/mouse edges while the Windows message
pump and reached managers continue. Other flags own different input polls.

143 clarification: skip08000000 selects004110F0 after higher priority waits.
Nonzero nonblocking flags may still reach direct00412880.171 internal selector
tests and96 reserved-slot/FIFO/sentinel actual-VM tests PASS.400,087 flagged-family/
exact repeated-journal checks preserve every poll; compression is storage only.
See CombatNativeInputDispatch.md; complete reached manager side effects and
physical suppression remain required before GameSession/native save activation.

## Clock ownership and deterministic continuation

### Internal binding checkpoint133

WorkspaceHostClockJournal passes119 checks including independent serialized
pause/resume rebases.127 initially rejected a restore recorded after input6 when
the next clock observation belonged to input7;128 consumes preceding recorded
rebase boundaries before the next exact operation. Rebase resets physical origin
without aging virtual gameplay time. Ordinary observations still require exact
input, purpose and duration; no host clock or sleep runs during replay.

Internal ISys4RecordedHostClock binding now reaches actual VM C8, D0 and clock-read
owners.140 native-wait checks cover30/60/120/240Hz scheduling, unsigned wrap,
manager activity during pending waits, zero subsequent instructions until
completion, exact tails, short requests, skip before operand evaluation and
zero invented time on pure budget continuations.129's first test used cumulative
instead of per-pass executed count;130 corrected the assertion. Legacy timing
and production activation remain unchanged.

NativeCallbackOwner131 scans all immediate63960/63988 references: CC alone writes
the target63960; CD owns signed duration<=elapsed (or skip), resetting origin
before absent-target handling and checking resource identity before branching.
Neither manager input nor timer completion-tail substitutes for that rule.
510 tests cover this separate callback path, including operand order, signed wrap,
equality, negative/zero intervals, skipped dispatch, absent targets and fresh
serialized replay. Normalized VFS logical resource names provide the internal
root/external owner identity; resource alias behavior remains a generic audit.

No GameSession activation or workspacev5 wiring exists yet. WorkspaceSaveService
explicitly rejects an internally activated native clock before any save/temp/
backup write. All normal133 animated/compact rendered/native/scalar/raw and
savev4 proofs pass. Do not publish an experimental history as savev4.

135 adds cooperative short-sleep hosting: one prepared owned worker executes
actual0..9ms requests. Pending requests block instructions and managers; boolean
completion observations replay without host sleeps or invented time.22 checks
cover the actual worker, fake asynchronous completion, corrupt replay and joined
cleanup. Completed short C8 remains a StepLimit continuation. FIELD's authored1ms
polling cannot drain synchronous sleeps on Unity's display thread. Integrate the
worker with recorded session/input ownership before generic activation; neither disabling
the safeguard, inflating a budget, nor forcing a display frame per opcode fixes
native cadence. Current headless rates prove the bounded C8 deadline contract,
not full native input/frame hosting or physical production timing.

Prerequisite Build123 unifies manager and transition/audio references to A5198.
All32 bits plus delayed-channel gate tests pass (163 assertions); full animated
and compact pixels/state/save proofs pass. Build124 tested isolated C8 native
progress3 and skip-before-operand:54 synthetic checks passed, but legacy replay
hit its180s timeout because skipped sleeps no longer advanced the old virtual
clock. That isolated change and prototype tests were removed. NativeHostFlagsLegacy125
restores repeated headless proofs. Native C8 correction must join the complete
recorded clock-policy switch; partial wiring is not safe for old histories.

1. Live clock samples use one unsigned32 monotonic host owner. Capture samples at
   manager/instruction continuation boundaries; logical500-instruction slices
   do not themselves advance time. Translate the host clock origin onto the
   current VM clock when switching a restored session. All existing animation,
   timer, delayed-audio and callback origins retain their remaining durations.
   Do not replace an imported136000ms VM timestamp directly with OS uptime.
2. Record the policy activation input index, host/VM origin and each subsequent
   manager-pass clock observation. Input snapshots remain in their existing
   ordered history, including passes which execute zero instructions during
   an authored wait. Replay consumes recorded observations and never reads a
   live clock or sleeps. Reject missing, surplus, unordered or invalid data.
3. Legacy workspacev1–v4 histories keep their accepted timing behavior. Fresh
   observations require an explicit new format/policy entry; restoration first
   replays old history, then applies the recorded switch. Existing originals and
   protected saves remain immutable. This is workspace replay, not native save
   reconstruction; PP3B remains deferred.
4. C8 signed<10 remains a distinct native Sleep(DWORD) operation. Zero yields
   host scheduling without inventing16ms or a displayed-frame boundary. Positive
   1–9ms completes only after its authored sleep. Negative values include DWORD
   huge/infinite waits: fail closed for unsupported host cancellation until that
   contract is recovered; never reinterpret them as zero.
5. C8>=10 creates a pending native deadline. Reached audio/movie/animation
   managers continue; no later VM instruction executes until completion.
   Native remaining>=5ms stays pending; remaining1–4ms invokes the actual
   caller-owned tail before continuation; equality/late completion resumes
   immediately. Record tail requests/completion; do not execute look-ahead early.
   Preserve skip suppression without evaluating/creating a wait when suppressed.
6. Movie manager clock and delayed voice/channel/fade clock observations must
   share the same pass ordering while retaining native external graph queries.
   Production DirectShow graph clock remains unchanged. Diagnostic SystemClock
   cannot become the solution to this policy.

## Input and backend observations

Pending waits capture physical/input edges but do not consume queued manager
actions. Held states are sampled by the reached native poll family on resumption;
release during a wait must not leave a sticky held action. Cursor, wheel, swap
mapping, skip and mouse lifecycle remain explicit. Extra immediate drain passes
must not duplicate triggered edges. Preserve zero-flags fast path versus flagged
instruction input; audit actual first-battle flags before generic substitution.

Voice completion is an observation input, like movie backend queries. Journal
actual source/request identity and completion before BGM restoration; a decoded
clip or scheduled load is not playback completion. Native4000/200 flags and
72094/72098 determine restoration eligibility. Fades retain base volume separately
from physical interpolation, using the recovered native arithmetic and periodic
timer equality rule. Complete the audio owner before claiming audible parity.

## Readiness findings

NewGameReadinessInventory121 repeats the authentic headless exchange and records
zero initialized movie sources at fresh New Game startup, versus eight at the
restored FIELD checkpoint (13412,13419,13421,13422,13441,13442,13445,13446).
Attaching/preparing only at the New Game button is insufficient. Locate the
authored unit-table/map initialization boundary, then prepare only newly available
immutable assets during loading before interactive combat. Do not execute future
gameplay to discover units or decode the entire movie catalog as a workaround.

## Required acceptance before production default

- Headless: native deadline/short sleep/skip/wrap, queue/held input order,
  manager order, no invented time on pure budget continuations,30/60/120/240Hz
  scheduling; live versus fresh replay exact state/RNG/clock/observations.
- Save: legacyv1–v4 unchanged, new policy switch round trip from fresh sessions,
  corrupt/missing/surplus journal rejection before gameplay publication; active
  movie and retained-picture save restrictions unchanged.
- Runtime: default animated/compact/cancel/drop/dialogue/FIELD routes, actual
  audio/fade/restoration, New Game first-map preparation and owned cleanup.
  Recheck all five active16.67ms boundaries on the final same-build player.
- User must: launch current build, Load Data, move left, Engage once; compare
  animation/audio/drop/dialogue with the supplied original videos, then verify
  controllable instant FIELD return and postbattle reload. This major-system
  subjective/physical check cannot be waived by numeric automation.

C3 OPEN; C4 remains gated until these contracts and final user evidence close.
