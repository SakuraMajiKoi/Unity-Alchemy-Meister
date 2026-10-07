# Native input dispatch review — 2026-10-04

### Runtime152 and native owner recovery154 — 2026-10-05

Current compiled player152: E020C10870E5BD1E9919ED70D5BEB0061E4912ADFDBAEE2540C5F91F124E02BE. Normal animated339-frame profiles max17.647/16.454ms: one isolated final-FIELD overrun retained; comparison PASS, not all-samples-under-budget. Compact239-frame profiles15.980/15.527ms, zero overruns, comparison PASS. Frame attribution retains animated17.037ms (managers1.563/instructions9.038/composition6.246), no collection. Opcode-cost instrumentation disables integer acceleration and is diagnostic only (24.287ms entry/48.702ms final return); never treat those timings as normal gameplay proof. Protected pixels/state/RNG/savev4 pass in these routes. Full final same-build presentation/cancel and native integration acceptance remain pending.

Build148 repeated animated20.323/20.461ms FAIL retained. Extracting rare native route from hot dispatch in149 repaired animated15.152/16.109ms. Compact149 retained one17.533ms collection event. Loading-only explicit collection150 did not prevent gameplay collection overruns and was removed. Native callback bank reconstruction is now explicit opt-in, not default legacy-session work. Authentic legacy FIELD replay reconstructs root targets6044,6232,6420,6608,6868,6796,6862,6928,6951,6967,6944; promotion requires safe root boundary, never a cloned global callback bank.

Source153/154 headless verified, newer than compiled152:80 fake owned-window checks include installation/rollback failure, retained delegate rooting, destruction and exact prior-procedure restoration. No physical window hook executed.27 actual-VM/audio checks include recorded native PCM music base getter/setter aliasing, separation from physical fade and fresh device-free replay. BGM journal commands avoid captured per-command delegates.36 native mouse-region checks prove distinct enter/leave/click tables40C/59C/72C, wrapped nonnegative key bindings7304, first-match/inclusive rectangles and leave-before-enter phase preservation through changed live hover. Post-instruction/message-manager/caret and physical position mapping remain unjoined.

Native voice constructor0048FE90 sets owner+414=1 (engine14914); startup00415A20 and reconfiguration00409620 normalize registry sound.Voice to0/1, with actual manager/index binding via0048A0B0. Toggle004084F0 stops channel12 when disabling then writes registry and applies category setting. Legacy voice gate0 remains unchanged until explicit native policy initialization; no invented pointer availability. NativeVoiceInitialization151/NativeVoiceBinding153 and NativeMouseRouting154/Owners/Lifecycle/Reset154 retain read-only numeric evidence. NativeWindowRecovery153,NativeMusicBank153,NativeMouseRegion154 each repeat217 authentic exchange assertions byte-identically, protected originals/checkpoints unchanged.

C3 OPEN; C4 gated. Continue autonomously: complete reached message/mouse/caret managers and physical ownership; atomic recorded GameSession clock/input/audio activation with versioned workspace save/replay; actual prepared PCM/voice/mixer; New Game readiness; then final same-build performance/pixel/state/save proofs and mandatory original-video user comparison. Earlier147/143 headers are historical, not current build identity. No blanket opcode/effect, full-game performance or physical audio parity claim.


### Internal audio/input VM binding147 — 2026-10-05

Source147 remains internal; compiled player remains Build143/A982C6EADE7BF7D7E35F87E647E9CE70A9C6C6FDF939E6716B498773541C4599. Shared clock journal now records ordered BGM base/physical commands, start/loop pairs, actual playing/voice-ended queries, raw mouse-held queries and one-event suppression.19 audio journal checks,17 actual-VM B7/C2/B8 checks,224 actual-VM physical flush checks and28 instruction-level skip/callback/voice-gate checks PASS. Fade arithmetic suite now7,071 checks; native play0 restarts retained track, identical nonzero track/loop reuses, B8 performs actual stop after pending fade completion. Native progress is field418; play/stop clear different410 and preserve418. Skip cancellation re-reads CancelMesSkipOnClick after flush/registry write; callback replacement uses reserved37 FIFO before original instruction. Deferred voice restart uses indexed owner and explicit14914 gate, preserving default0.

Fresh serialized replay preserves clock/audio/input order, flags, gain, callback phase and registry mutation without physical audio/input queries or playback. NativeAudioJournal145,NativeBgmVm145Verified,NativeInputFlush146,NativeSkipVoiceGate147Verified retain evidence; latest147 repeats217 exchange assertions twice byte-identically with protected saves/inputs unchanged. Registry regenerated/validated:269 active/230 parser/218 managed/206 synthetic candidates, SHA1DAAA5AD466CB642032C08541C43B18D1975CD0594DAD222A1984F9599FEF7A5 unchanged. These are scoped internal bindings, not new blanket opcode/effect or physical production parity.

C3 OPEN; C4 gated. Continue through native message acknowledgement/post-instruction mouse-region managers, game-owned physical capture, atomic GameSession timing/input and versioned save/replay, actual prepared PCM/voice/mixer binding, New Game readiness, then final same-build proofs and required original-video comparison. No optional confirmation pause; user authorization remains active. Current Build143 representative gameplay profiles remain accepted; source147 has no new player/performance acceptance claim.



## Scope and current status

C3 remains open. Build141 full rendered/save proofs and both active-frame
comparisons pass: animated15.460/15.271ms,compact15.908/15.602ms, all zero
overruns.139 isolated and137/138 repeated failures remain retained evidence.
Authored input-count metadata and cooperative short-sleep hosting are verified
internally and compiled into141; they remain unactivated. Experimental timing
is internal, unactivated in GameSession and forbidden from writing savev4.

Do not apply native callback corrections independently to old histories.124's
partial C8 skip change timed out deterministic legacy replay; atomic recorded
activation and input/clock observations are required.

## Proven owners

- FE0041F380 sets progress3, reads one integer, rejects unsigned values>=32 with
  native10005 and writes engine814.365 checks cover every valid count, signed
  invalid values, literals/globals/locals/pointers, progress and unchanged RNG.
- Effective SYSTEM4@6D0 declares count10. SHA256
  5849E286AFEA8DEFE5A8D7612330277433B4636B14F888290E437BDE638BA7BF.
  AuthoredStartupInput validates opcode/type/range and imports this metadata;
  it does not execute the unrecovered full SYSTEM4 body. New Game and replay
  obtain the same authored count. Changed structural operands fail closed.
- FB0041F260 sets progress5 and writes a callback in the current context's
  33-slot bank after checking index0..31. Context separation is required;
  the existing single legacy callback dictionary is not native bank parity.
- FF00417630 sets progress1, zeros A519C and calls held-level00466200, then
  resets current-context71DDC scan index and stores action-count814 in71E7C.
-10000417690 sets progress1. Empty mask selects callback index814; nonzero
  mask scans ascending indices below814. Bits above count do not turn a nonzero
  mask into neutral input. Positive-mask branch pushes the current opcode PC
  so return resumes100 to process remaining bits; neutral branch pushes PC+4.
  Missing target=-1 pops the transient return and advances without branching.
-10100417860 calls consuming-edge004661C0, clears skip08000000 and A519C,
  sets71F1C=1 and clears71F28. A held action is not the same observation as a
  consumed keyboard/mouse/controller edge.
- CC/CD own the separate global timed callback63960/63988.131's native field
  inventory finds no input manager writer to63960. CD's signed interval/equality,
  skip, absent-target reset, ownership and replay have510 new-policy checks.
  Legacy "input replaces CD target" remains only old-history compatibility.

NativeInputCount136 exports FE count consumers and constructor/context facts.
OpenMaid vm-map/engine-ctx.toml identifies814 as input_action_count and agrees
on neutral slot=count; other-game addresses are hypotheses, not Kamidori proof.
Readable SYSTEM4/FIELD numeric listings supply authored10 and callback call sites.

## Internal bank/VM/journal binding140–141

NativeInputBank139 finds every immediate63A54 reference.004053A0 initializes
0x14A0 bytes to FF:40 banks of33 slots.0040E380 disposes one0x84-byte bank,
preserving other banks and shared A519C.0040E6B0 disposes before resource load.
Native003 increments the current slot (00419F90), rather than external stack
depth;008 switches to its explicit retained slot (0041A1F0).00418360 disposes
returning slot when parent+1 equals current, including an adjacent activation.
Nonadjacent retained return preserves the bank; root reload clears root slot0.

Internal Sys4NativeInputCallbacks passes27,683 cases across40 contexts and
all counts0..31, absent/neutral/multiple/higher-bit callbacks, separate scans,
live FE count versus FF snapshot and disposal/reset isolation. Actual VM binding
passes103 checks: positive callbacks resume100, neutral resumesafter100,
native progress/error-before-target order, skip-only flush, child+retained banks
and independent serialized combined clock/input replay. HeldInput and ConsumeInput
are typed observations in the clock journal; input does not age time. Replay
performs no physical host polls/consumption. Corrupt discard markers, wrong
operation order and surplus observations reject. Host ConsumeInput records the
discard operation, not an invented action mask.

No production activation or savev5 integration. Physical device queue/order,
flagged instruction polling and context resource replacement remain generic
audit gates. Current legacy retained resolver still supplies known startup
contexts; bank tests do not claim a complete mutable native resource-slot table.
Evidence NativeInputBankLifecycle139,NativeInputContextSlots140,
NativeCallbackBank140,NativeCallbackVm140Complete,NativeCallbackJournal141Complete.
Two test compile errors used nonexistent RNG/trace counter names; corrected to
RandomModuloCount/ExecutedInstructionCount. Failed artifacts retained.

## Required migration before activation

### Native host callback and instruction routing143 — 2026-10-05

Source143 passes149 fake WinMM device checks: signed device-count guard,
device0/capability0x194/initial JOYINFOEX0x34 flags8FF sequence, startup failures,
nonpositive native hardware button count, independent polling families, live
seven configured bindings (not FE count10), shift wrapping and ignored later
poll error with partially written buttons. Sys4NativeJoystickDevice owns this
new path; legacy LegacyGamepadDevice remains unchanged. No physical poll run.

Flagged host interface separates held/skip/mouse004110F0 from consuming keyboard/
mouse/controller/skip004661C0. Shared callback-bank71F28 follows native idle→
confirm→release cancellation; configured2 requests CALLBACK_SETTING, configured1
clears skip without callback. ProcessFlaggedMask reports required side effects;
it does not execute them.400,087 tests cover families, phase and journal replay.
Journal stores FlaggedInput repeat count only when input index/purpose/value all
match.200,000 actual host polls still occur and replay individually; storage one
run. Mouse edge, other operation or input boundary splits runs. No VM time aging,
host polls on replay, polling omission or approximation. Zero repeat/truncation/
wrong-kind/partial consumption reject. Internal unpublished policy1 adds typed
FlaggedInput/EdgeInput records; no production savev4 format change.

NativeFlaggedFlush143/00411A40 corrects the broad "flagged instruction polling"
description:004110F0 is specifically skip08000000 path after higher priority
wait/manager branches. Nonzero nonblocking flags can still reach direct opcode
dispatch at00412880.171 selector checks prove tail priority, including skip
outranking C8/text/ack waits and635D8 gating movie2000. Selector applies AFTER
reached managers/scheduled callbacks; it does not execute those side effects.

Native004050F0 first consumes full edges, then probes raw held mouse00465C00;
held mouse sets suppression marker1C30, then shared A519C clears. This is distinct
from101: it does not set71F1C or reset71F28 by itself. Physical suppression and
native voice restart0048FF60 side effects still need complete VM/session binding.

NativeCallbackQueue143/00408D50/0040F4D0 and NativeFlaggedFlush143/0040F600
prove FIFO host callbacks:minus1 ignored; zero consumes one queue entry without
activation;635D8 gate defers; busy callbacks append. Positive resources load
reserved slot37, not caller+1; negative values activate retained explicit slot.
Host return sentinel-10 resumes unchanged caller PC, preserves callback voice4000
OR saved flags maskedFFDFFFFF, does not dispose returning callback bank and
starts next queued callback.96 actual-VM checks PASS. Internal VM owner retains
last positive callback's mutable resource37 for subsequent negative37 activation,
including bank/local state. Generic resource alias/collision audits outside this
reached path remain open. Host callback queue not activated by production input.

Evidence NativeInputRouting143Verified: every prior internal suite PASS plus two
byte-identical217-assertion exchanges and protected saves unchanged. Missing
namespace brace in initial selector caused build error; corrected and failed
NativeInputRouting143Complete artifact retained. Unity143 build/runtime verification
is separate; these internal proofs do not establish live native session parity.

### Physical device owners142 — 2026-10-05

Internal Sys4NativeDeviceInput passes2,172 keyboard/mouse/settings checks:
held polls preserve edges; releases during waits clear levels; consuming polls
flush once; native WM_KEYDOWN repeat never enqueues. All256 VK slots and mouse
bindings0..31/phase/swap combinations covered. One selected suppressed mouse
event clears the marker; wrong phase leaves it intact. Escape remains native
window close, not action7. No Unity/OS capture or input synthesis in this owner.

AuthoredStartupInput.InitializeDevices validates every literal word at SYSTEM4
6DC/6F0/704/718/72C/740/754/768 (10C), then7F4 (10B), before any binding write.
00465540 fixed scan→VK table supplies reached keys; native defaults retain arrows
0..3 and Backspace6. Authored Z/Enter4,Space5,C/Ctrl6,X7,PgUp8/PgDn9; right mouse
3+4 cancels, left0+4 confirms. SYSTEM4 SHA remains
5849E286AFEA8DEFE5A8D7612330277433B4636B14F888290E437BDE638BA7BF.
Metadata import does not implement generic10B/10C opcode dispatch.

NativeClickPhaseDefault142/00471270 defaults set:ClickOnUp0;
NativeMousePhaseInitialization142/0048F110 reads it into005C9BD8;
NativeInputWindowMessages141/0048DD90 selects down/up messages accordingly.
Effective SYS4INI.BIN and Readable_BIN_Files/ENG_Patched/SYS4INI.BIN both SHA
0F061F10505631B10DA734B090F6F424247FD95C96C4121AD823C837B7CBC652.
Bounded S4IC trailer reader proves CLICKONUP1: mouse release queues actions.
Requested key case-insensitive; unrelated values skipped undecoded. Truncated,
unterminated, duplicate requested key, integer overflow and surplus payload reject.
This strict reader is not full native settings-key/registry validation. OpenMaid
trailer format is a primer; actual Kamidori bytes provide value and identity.
Its different-image no-observed-reader claim is not adopted.

Sys4NativeJoystickInput pure one-slot owner passes90 checks against
NativeInputQueues141/00465CC0,NativeWaitDevices118/00465DC0 and
NativeJoystickInitialization142/004658E0. Independent zero-initialized held/edge
caches refresh only unsigned elapsed>20ms, including wrap. Hardware button
count<=0 suppresses axes/host calls. Inclusive axis thresholds are neutral.
Opposite direction latch persists until neutral; button release rearms its own
latch. Button shifts wrap mod32; bindings copied. Calibration wraps sum to signed32
then divides by2 toward zero. Supplied callback owns platform error/partial-write
behavior. No physical device init or generic multi-device ownership proof yet.

NativePhysicalConfiguration142Complete repeats217 exchange assertions twice
byte-identically, retains protected saves, and passes prior clock/VM/bank suites.
Source142 headless compiled only; Build141 remains accepted playable/rendered
performance baseline. Remaining: physical capture/phase/swap/wheel, controller
setup, suppression marker writers, flagged instruction input consumption,
mutable resource slots, then atomic session/journal/save migration and audio/
NewGame preparation. Internal helpers remain unactivated.

1. Complete native physical device held/consuming-edge
   ordering on the reached first-battle flags. Preserve real pointer down/hold/
   release, pending edges, skip, wheel and controller20ms snapshots.
2. Integrate the internal FB/FF/100/101 owner with the session. Verify simultaneous
   actions, missing/neutral targets, return PC, nested/external/native contexts,
   pending C8 input and releases; preserve accepted old policy for v1-v4.
3. Integrate GameSession clock activation, short-sleep completion observations,
   movie/audio observations, save format and fresh replay/rebase. Reject corrupt,
   missing and surplus observations before gameplay publication.
4. Reprove rendered default/compact/cancel/FIELD/save/cleanup and all five active
   performance boundaries. Native video/audio comparison remains user-must after
   the agent-ready C3 build. Do not weaken a gate or change native timing to pass.

## Cooperative short sleeps135

22 checks include an actual-VM pending/completed request, serialized replay with
no host callbacks, nonboolean completion rejection, ten real0..9ms worker sleeps,
invalid duration/tail rejection and joined/idempotent worker cleanup.
Short requests run on one prepared owned background worker; an unfinished request
blocks VM instructions and reached managers. Exact completion is journaled as
a boolean observation, not a clock sample. Native1..4ms completion tails remain
separate synchronous authored sleeps. No per-request task/thread allocation.
Production activation and physical input/frame cadence remain unproved.

## Physical input capture investigation141

Native00465A10 initializes mouse count2 and32 identity binding entries, with
entry2=30; held polling00465B30 uses physical button plus OS swap mapping.
Effective SYSTEM4@7F4 declares10B(3,1), remapping right button to action7
(binding3+4); FE count10 controls callback scan, not controller button count.
Native controller input40C is independently initialized7 by00465F70, and
00465CC0 loops that field. Do not replace accepted controller count7 with FE10.
Level and consuming controller polls have separate20ms caches/latches.

10B0041F740 evaluates destination operand2 before action operand1 and silently
retains prior binding when unsigned action>=32.10C0041F780 uses the native
scan-to-VK table, evaluates destination first and throws10005 for invalid action.
Current legacy Unity adapter's combined action masks cannot stand in for the
new policy's separate keyboard/mouse queues and actual held mapping.

Engine mouse-edge writer0048D860 ORs engine13E0/inputFD8 unless native1C30
suppresses one event; keyboard writer0048D890 maps virtual key through input1020
and ORs engine13E4/inputFDC. Numeric window-message review must establish which
press/release messages call these writers before production capture integration.
Evidence NativeInputQueues141,NativeInputCapture141,NativeInputMessageEdges141;
Readable SYSTEM4 and OpenMaid remain secondary cross-checks, native authority.

## New Game readiness boundary investigation

Readable effective patched FIELD clears appearance bank53C48 during map setup.
SETCH@898/8C4 copies three appearance cells from63905 into the unit row;
SETEN@1574 copies the enemy row. Effective script hashes are pinned in the corpus:
SETCH830B36B0AEAF858493EFC2C8C4F6674560C75EB682EE795EFC60B65969B2D96B,
SETEN95D63C449231FDF7D40CE8CB7B1825A8270196EEC5310E42EAF87C7BB64ED3AC.
FIELD calls SETEN@2E98 and SETCH@133F8. Initialization at the New Game button
contains zero movie sources, so that button alone cannot prepare later combat.
Select an authored unit/map readiness boundary after actual data population,
prepare only reached immutable sources before interactive publication, and
journal any host boundary needed for deterministic replay. No implementation
or full New Game battle readiness is claimed by this structural review.
