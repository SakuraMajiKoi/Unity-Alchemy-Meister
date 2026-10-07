# C2f4e3 — live owned x86 movie bridge

2026-10-03. **Known-fixture live transport/target proof PASS. Full C2f4 readiness and movie opcode parity remain OPEN.**

## What changed

Previous native-picture Unity test replayed captured files. This milestone feeds actual effective VFS source bytes into an owned hidden x86 process, prepares its graph before activation, and uploads real renderer callback buffers while the graph runs. Only the approved ordinary movie SHA-256 `426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11` is accepted. Authored resource/surface/dimensions come from the authentic movie-entry fixture. No hard-coded movie pixels or original-code reuse.

`Sys4NativeMovieBridgeProbe` is an opt-in research client, separate from VM movie ownership. Unity main thread never calls DirectShow COM, launches a cold graph synchronously, reads a pipe, or waits for process cleanup. Preparation clones source bytes before queuing; source/hash/resource/surface/generation/dimensions use the existing value identity. Source transmission and preparation run on a task; binary records are read by another task. Start writes one tiny pipe command; retirement immediately disables publication and performs stop/join/disposal asynchronously.

In the child, graph construction/preroll/Run/current/stop/Stop/source detachment all belong to one owned MTA worker. Renderer and video tap copy sample bytes while the sample is valid. A distinct transport thread sends retained copies; decoder callbacks never block on pipe writes. Immutable source bytes outlive graph teardown. No audio sample buffer read or audition; DirectSound gain remains verified -10000 before Pause/Run.

## Research ABI and ownership

Private parent/child pipes only; no COM registration, shared desktop interface, machine input or named global service. `KMB1` (`0x31424D4B`) is our research protocol magic, not a recovered game constant. Fixed Windows little-endian records:

- Ready/render frame: kind `uint32`, generation `int64`, sequence `int64`, native sample start `int64` in 100 ns, payload length `uint32`, opaque canonical RGBA bytes.
- Numeric snapshot: kind/generation, phase `int32`, queried current/stop `double`, completed-query count `int32`.
- Retirement acknowledgement: kind/generation and native Run count `int32`.
- Input: bounded source length/bytes, then one-byte Start/Retire commands. Child rejects unknown commands and Start before readiness.

Client validates magic, generation, exact lengths, callback sequence/timestamp order and first rendered bytes against retained preroll. It retains private first/latest buffers and copies into caller-owned arrays. Mutating a returned buffer cannot modify retained pixels. Every publication checks the full current identity. Stale source/surface generations reject; retirement rejects publication immediately, including while native Run is blocked. Duplicate Start rejects before another child command. Research generation 1 belongs to the isolated target; this is not an invented canonical VM generation mapping.

Clock snapshots are **not direct VM call-time queries**. During Starting they can be stale; completed-query count distinguishes subsequently queried values. No decoder-PTS-to-current conversion, clock reset, duration guess or physical audio-onset claim. Exact query synchronization for `0x23E/0x23F` remains open. The host consumes the latest completed renderer buffer, so it may display fewer pictures than the callback reader receives; reader still validates every transmitted callback. Original frame pacing is not established by this transport proof.

Bounds remain research-only: known movie length, capture maximum 64 samples per stream, dimensions ≤4096, five-second preroll, ten-second preparation/worker/retirement and fifteen-second child transport lifetime, sixty-second parent test cap. This is not a shipping cache that can remain prepared indefinitely. Constructor transmission failure and retirement failure still dispose the owned process; timeout kills only that process. No source/save mutations.

## Evidence

Native x86/x64 build identity under `Tools/Artifacts/CombatC2f4e3/Final/Native`; bridge deliberately rejects x64. Pinned Microsoft transport/base-class licensing remains as earlier milestones; no release/distribution claim. Headless evidence under `Final/Headless`:

1. Preroll hash matches native x86 oracle `29B1CC6FFDB3C7551DDCAA4938E9EE59F54CFF7F6D9CC5B3B10D9F74476C091B`; caller mutation cannot change it.
2. Stale generation rejects; duplicate Start rejects; actual changing callback buffers and native current>=stop pass; joined retirement reports one Run.
3. Cancel while prepared: zero Run calls and no subsequent publication.
4. Cancel during blocked Run: retirement submission 0.0093 ms; publication disables immediately; worker subsequently stops and joins with one Run. No synchronous host wait hides the activation stall.

Final rebuilt Unity **6000.5.8f1** assembly SHA-256 `56F4E4F481B3DB75BE0A8E558EBE578E30620EB89AF308AE5733F4CAB16B6C0F`; evidence under `CombatC2f4e3/Verified/Unity/Player`:

- Preparation allows displayed frames; final run yields two frames while preparing. Earlier exploratory build yielded 2,770 very fast batch frames; counts are observations, never game waits or constants.
- First complete native preroll copy **0.379 ms**, upload/readback **1.116 ms**, combined **1.495 ms**. GPU pixels are byte-exact. First picture publishes before the Start command.
- Start command submission **0.298 ms**. Actual callback buffers then publish with exact GPU readback; final graph provides 21 callbacks. Earlier build provided 22: preserve scheduling variability.
- Native current and stop both **0.9970056 s** at completion; 428 completed position-query cycles. Joined retirement disables further publication, one Run.
- First PNG hash `59BDF8D11FB432B0649090B01B91CD7DA57D88438871DFF7A7C6CC61DF325DDC` matches the already inspected ordinary orange-particle frame from C2f4e2; reused observation, not reopened.
- Forecast/cancel/load PASS on the exact build. First forecast work **4.350 ms**, zero StepLimit publication frames; RMB release one injected 16-ms display frame. Forecast/cancel hashes and RNG unchanged. Workspace v2 load and backup replay PASS.
- QUICKSAVE and backup SHA-256 unchanged: `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2`, `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C`.

Initial dotnet proof failed because its VFS constructor omitted mods/remaster arguments; fixed before running the successful proof. Existing unrelated nullable warning in Sys4RenderState remains. Exploratory artifacts retained under `Headless` and `Final/Unity`; final client cleanup and blocked-Run cancellation were verified under `Final/Headless` and `Verified/Unity`.

## Gates still open

This is a live **owned target** proof, not actual VM canonical bank publication. Surface generations/replacement/clear/retain rules need a real render-state owner; current `BindPreparedMovie` replacement behavior is not the native `0x236` reuse contract. The transport still accepts only the known fixture and has research lifetime bounds. Generic byte-backed ownership, seek/restart/loop/fast-forward, native volume selection, current-query precision, audio synchronization/onset and original-process frame parity remain required. The decoder-stage binary discrepancy from C2f4e2 remains explicit.

`0x236@0x10D24` stays unsupported. No new opcode coverage, damage, RNG, reward, battle exit or native-save compatibility. Avoid solving this by wiring a test route into shipping VM execution.

## Reproduction

```powershell
& Tools/Automation/Build-MovieGraphProbe.ps1 -OutputDirectory Tools/Artifacts/CombatC2f4e3/Final/Native
dotnet build Tools/Probes/MovieDecoderProbe -v quiet
& Tools/Automation/Validate-MovieBridgeProbe.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f4e3/Final/Headless
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer -PlayerModes Bridge,Forecast,Load -MovieEntryFixture Tools/Artifacts/CombatC2d/Final/TraceFinal/engage-boundary.json -CanonicalMovieOracle Tools/Artifacts/CombatC2f4e3/Final/native-first-oracle.json -ArtifactDirectory Tools/Artifacts/CombatC2f4e3/Verified/Unity
```

`native-first-oracle.json` is generated from the prior validated x86 RGB upload manifest (width/height/first hash); it contains no movie pixels. Launches remain hidden/background, bounded and game-owned capture only.

**Next actionable step:** C2f4e4 — recover canonical surface generations and dynamic movie-frame publication/retirement rules; connect the proven live research bridge to an isolated actual render-state surface before movie opcode wiring. **Agent test:** byte-exact composed first/changing pictures, stale-source/surface rejection, replace/clear/retain/retire, and forecast/cancel/load/save/RNG on the exact build. **User test — optional:** launch current port → Load Data → known leftward action → complete forecast appears immediately → right-click returns immediately. Avoid Engage; first playable battle/return retains mandatory original comparison.
