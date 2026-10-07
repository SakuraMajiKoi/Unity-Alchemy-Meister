# First-battle audio defaults and PCM volume owners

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



## Internal native factor/manager owners144 — 2026-10-05

Source144 headless compiled, not in accepted player143 and not activated.
Sys4NativeBgmFade passes7,065 checks against00469F80/0046A0C0 and full PCM table.
Source/target initial10000 proven by AudioOwnerConstructors/00469BE0. Native signed
progress wraps, adds(ticks+1)*step and upper-clamps at100 without a lower clamp.
Factor numerator wraps32, divides100 toward zero; base*factor wraps32 then
divides10000. Backend physical application happens before completion updates
source factor and target0 stop. Stored base never changes during advance.

Fade start preserves ordered base-read→normal-volume0→track start→stored-base
restore via slot24. Actual IsPlaying query may cause another identical start
attempt after source0 restart; both attempts preserved. Target0 clears desired
track immediately but active backend stops only at fade completion. Tests cover
zero onset, failed start, completed duck factor5000 and restoration to10000.
Fake backend proves control contract, not physical PCM/Unity output.

Sys4NativeBgmFadeManager passes107 cases against native0041E550 and00411A40
0041206C..004120EC. Normal duration<1000 divides10 and uses step10; otherwise
divides100 and uses step1. Native zero timer duration becomes1. Skip uses raw
step and one Advance100 without clock sampling; an already-set200 is preserved.
Periodic equality does not fire, unsigned wrap follows existing deadline owner.
Completion clears200 after last gain/stop. Voice4000 queries actual playback
ended before remaining72094/200/72098 checks; successful restoration clears4000,
sets200, starts10ms timer and factor10000 step1. No decoded-clip-ready substitute.

NativeAudioOwners144Verified: all prior internal suites and two byte-identical217
exchange proofs PASS; protected saves unchanged. Current player143 four active
profiles all zero overruns; full animated/compact pixels/save proofs PASS.
Remaining: actual backend request/result/completion journal, PCM/Unity mixer
binding without per-frame base reset, voice backend availability/restart and
atomic GameSession/save activation. No audible parity or C3 closure claim.

## Scope and status — 2026-10-04

C3 remains open. This evidence covers the default wrapped PCM BGM backend,
native volume defaults and gain conversion. It does not close audible timing,
voice-duck restoration, other BGM backends or host wait scheduling.

Research includes effective VFS scripts, `Doc/Readable_BIN_Files` versions of
INITCONFIG/CHECKCONFIG, native dispatch and constructor evidence. Readable
opcode labels remain hypotheses. Original files and installed saves stay immutable.

## Defaults and implemented mixer correction

Native constructor `00413E50` initializes SE/voice/movie/sound volumes to10000.
Sound constructor `0048A620` initializes channel gains and master gain to10000.
Registry constructor `00471270` defaults Music to0 (PCM backend selection),
SE/Voice/Movie to1, and volume overrides to-1 (no override).
Initialization `00409620` applies only nonnegative volume overrides.

Managed `Sys4AudioState` now starts volume banks0–4 at10000, enable banks2–4
at1 and Music mode at0. Initialization does not count as script writes.
Explicit saved configuration stays authoritative; old explicit zero values
are not silently changed. Fresh replay of the protected legacy checkpoint
recovers these defaults and retains the accepted numeric outcome/RNG.

Ordinary `Sys4AudioPresenter.Synchronize` now propagates mixer configuration.
Native `0048ACD0` and movie `00468010` use signed wrapped master/category
scaling followed by logarithmic attenuation and CRT truncation. Managed
`TryMixerAmplitude` uses that contract, rejects invalid attenuation while
preserving prior gain, and converts accepted centidB attenuation to amplitude.
For master5000/category5000, effective2500 produces -2000centidB and amplitude0.1.
Native mute/minimum attenuation produces0. Linear amplitude0.25 was incorrect.

`NativeMixerAmplitudeExchange` passes the repeated217-case C2 fixture and16
additional default/gain/mute/rejection checks. Build32 includes this correction;
all nine movie owners report requested/master/music10000 and enabled true.
Automated movie research remains muted, so this is not an audible parity claim.

## PCM table: base gain and applied fade gain are distinct

Full pointer table at `0057EA34`:

| Offset | Function | Recovered contract |
| --- | --- | --- |
| +0x14 | 0046DEA0 | Calls Sound `0048B2F0` for channel11; normal base-volume setter |
| +0x18 | 0046DF00 | Reads wrapped Sound+0x528; returns1 if wrapped Sound is absent |
| +0x1C | 0046DED0 | Calls Sound `0048ACD0` for channel11; applies physical gain |
| +0x24 | 0046DF20 | Writes wrapped Sound+0x528 only; does not apply physical gain |
| +0x28 | 0046DE00 | Backend playing query |

Earlier reasoning that identified `0046DF20` as +0x1C was wrong. Its pointer
is at0057EA58, which is +0x24 from table base0057EA34. Full table export
and function exports are retained under
`Tools/Artifacts/CombatC3Animated/BgmFullBackendTables` and `BgmPcmFadeContract`.

Native fade advance `0046A0C0` obtains the stored base through+0x18, interpolates
source/target factors, then calls+0x1C. Fade start `00469F80` may set normal
volume to0, start a track and restore stored base through+0x24. Therefore
physical ducking does not by itself prove a change in the base getter used
for movie Music dependency. Do not derive exponential fades from the incorrect
slot mapping.

NoMusic constructor uses table0057E35C. Its+0x1C points to00404170 (stub),
whereas+0x24 points to00469B70. This does not establish PCM behavior for every
backend. CD/MIDI/absent-owner contracts remain separately scoped.

## Remaining acceptance

- Recover and wire complete base/fade/stop/voice restoration state and timing.
- Native00407CE0 category1 calls00469E50, which dispatches backend+0x18.
  For the initialized wrapped PCM backend, that is0046DF00/stored channel11
  base gain. Normal configured-volume00469DF0 sets both selected owners through
  +0x14. Current default movie Music dependency therefore uses the stored base,
  not the ducked physical gain. This closes the default base-getter distinction;
  absent-owner and other backend modes remain scoped separately.
- Compare production physical gain/onset and authored movie cadence with original evidence.
- Keep high-frame-rate wait/input/replay work and instant presentation gates open.

Agent test: defaults, gain conversion and full PCM slot mapping pass.
User test optional during work; mandatory full C3 audio/animation/results/FIELD
comparison remains pending an agent-ready build.
