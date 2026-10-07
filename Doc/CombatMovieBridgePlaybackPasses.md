# Live bridge controls and playback passes

2026-10-03 — C2f4e9. Opt-in KMB2 research controls and isolated canonical seek/restart pictures proved. Full VM/movie/audio parity remains gated.

## Changes

`movie_control_bridge.h` adds an explicit `--bridge-controls` transport, separate from original KMB1 research mode. Same immutable approved MVB010 bytes, source SHA-256 `426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11`, resource 13419, authored surface43/304×304. No unknown media or audio audition.

KMB2 magic **0x32424D4B**, Windows little endian. Each frame and diagnostic snapshot carries source/surface generation plus **playback pass**; replies carry correlated request ID, pass, command/HRESULTs and completed current/stop/rate values. Byte3 commands carry kind/operand/generation/request ID; byte2 remains retirement. Native graph and every COM call stay on owned worker. Pipe/frame callbacks remain separate; decoder callbacks never write transport.

`MovieFrameCapture` stamps private immutable copies with pass, clearing capture storage only after worker Stop completes and before seek/restart. Initial pass1, prepared reposition pass2, EOF restart pass3. Timestamp/sequence ordering is checked within a pass; rewinding cannot mix with preceding pass. Source identity and playback pass are separate: same resource may have several passes without allocating a new native graph.

Managed `Sys4NativeMovieBridgeProbe` adds opt-in controls, `ControlAsync`, explicit `CopyPlaybackPass` and retained first rendered callback for verification. Pass-changing submit immediately clears old readiness/latest/first-rendered references; old-pass records are consumed and dropped, old-pass copies reject. Correlated completed replies are asynchronous; stale replies fail rather than silently becoming current query values. Rate rejection returns HRESULT and unchanged actual rate. Retirement cancels pending replies immediately, disables all publication and joins owned child before disposal.

Supported research commands: query0, rate2, start3, Stop4, EOF restart5 and **prepared reposition7**. Kind7 explicitly does Stop→seek(milliseconds)→Pause→decoded readiness; **not native 0x245**, which adds no Stop/Pause. Existing numeric raw-seek command remains separate. Live native raw seek/flush epochs are not claimed implemented.

## Publication strategy and limits

Known fixture first preroll is retained before activation. Reposition prepares decoder off display thread, then publishes complete ready picture. Its preparation takes multiple display frames and is not exposed as a native instant seek action.

EOF zero-restart can immediately publish a private copy of original prepared first picture while native Stop/Seek0/Run executes. Three independent native passes prove zero-restart first callback matches this cached picture byte-for-byte. This is an isolated known-source preparation technique, not a shipping generic cache policy or proof of original loop cadence/audio synchronization.

Canonical proof renews **managed pixel publication binding** on pass change, invalidating prior publisher while preserving actual surface allocation and owner/source identity. Native bridge source key stays fixed; current canonical binding and explicit current pass both must validate. Identity-layout test layer is not authored BTL placement. `Sys4PreparedMovieLifecycle` and VM opcodes are not wired to KMB2 controls; prepared coordinator still explicitly rejects native loop scheduling.

## Headless proof

`Tools/Artifacts/CombatC2f4e9/Final/Headless`:

- Three passes, correlated fresh EOF replies, current=stop **0.9970056 s**.
- Pass1 preroll and first rendered callback hash **29B1CC6FFDB3C7551DDCAA4938E9EE59F54CFF7F6D9CC5B3B10D9F74476C091B**, ticks -55.
- Prepared 250-ms reposition: preroll/first rendered **B91D836E6C8D099EF9E01991A6B12BF44C38FDF01195F3846C0E3A7FDA4F185F**, relative sample ticks **-166722**. Native sample times are relative to segment, not an invented absolute seek clock.
- Pass3 zero-restart preroll/first callback returns exact pass1 hash and ticks -55. All passes have changing frames; counts vary.
- Old-pass copy rejects immediately after transition submit. Rate200 succeeds; rate0 rejects without changing actual rate2; rate reset100 succeeds.
- Pending prepared-reposition reply cancels on retirement; publication disabled immediately, joined cleanup, **zero Run calls**.
- Existing KMB1 live first/changing frame, native EOF, source generation, prepared/blocked-Run cancellation and retirement proofs PASS with updated native binary. **40 lifecycle + 28 ownership assertions PASS**.

Earlier `Headless` and `FirstCallback/Headless` evidence retained; final adds explicit pending-control cancellation. Native binaries compiled once after native changes under `Native`: x86 **18BD428F75FA8CCA15C3D3B2D1716762BC84E16269B5E04FE6498CFB5F440C37**, x64 **C60C48BCA385D804FF552166E4E4CECC9A4BF3A833F147674DFEDC48E4326142**. Build identity includes capture/queue/control bridge headers and pinned Microsoft MIT dependency/SDK hashes.

## Exact Unity proof

Unity **6000.5.8f1**, assembly **BFD31C44F65971E3FA69F90E15433C9ED2D70CE9466E6E7A6E9C89AFB71A9789**, evidence `Final/Unity/Player`. Opt-in `BridgeControls` drives actual canonical composition and game-owned GPU readback; legacy `Bridge`, `Forecast`, `Load` independently test same binary.

- Compositor preparation **37.142 ms outside activation**.
- Pass1 ready publication **11.684 ms**, complete and GPU byte-exact.
- Pass2 preparation worker **25.551 ms**, coroutine yields; ready publication **11.011 ms**, GPU byte-exact.
- Pass3 native restart worker **31.042 ms**, coroutine yields; **cached immediate publication 10.550 ms**, later actual preroll publication **10.221 ms**. Native first rendered callback matches cached/prepared oracle. This is measured publication proof, not claiming worker itself fits a frame.
- First/changing canonical pictures pass all three passes; fresh completed query establishes each EOF. Stale source binding/pass rejected; joined retirement disables publication. Full native cadence and audio are still unproved.
- Legacy canonical bridge first copy+GPU **4.397 ms**; clear/retain/owner deletion/frozen snapshot and cancellation PASS.
- Forecast **5.475 ms**, complete first publication, zero StepLimit frames. RMB one injected **16-ms frame**; Load/v2 backup PASS.
- Native-first PNG hash **59BDF8D11FB432B0649090B01B91CD7DA57D88438871DFF7A7C6CC61DF325DDC**, already inspected earlier; reused without reopening. No new image inspection or audio playback.
- Headless Engage/cancel under `Final/Regression`: 46 absolute cases, 732 source hashes, fixtures/RNG/damage unchanged. Honest stop **0x236 @ 0x10D24**.
- QUICKSAVE **00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2**, backup **D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C** unchanged.

Earlier successful player matrix under `Unity` is retained; final rebuild adds first-rendered equality/readback API and verifies exact new binary. Existing unrelated Sys4RenderState nullable warning remains. No failure/retry hidden.

```powershell
dotnet build Tools/Probes/MovieDecoderProbe --no-restore -v quiet
& Tools/Automation/Validate-MovieBridgeProbe.ps1 -Controls -NativeDirectory Tools/Artifacts/CombatC2f4e9/Native -ArtifactDirectory Tools/Artifacts/CombatC2f4e9/Reproduction/Headless
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer -CanonicalSurfaceProbe -PlayerModes BridgeControls,Bridge,Forecast,Load -NativeBridgeDirectory Tools/Artifacts/CombatC2f4e9/Native -MovieEntryFixture Tools/Artifacts/CombatC2d/Final/TraceFinal/engage-boundary.json -CanonicalMovieOracle Tools/Artifacts/CombatC2f4e3/Final/native-first-oracle.json -ControlBridgeOracle Tools/Artifacts/CombatC2f4e9/Reproduction/Headless/control-bridge.json -ArtifactDirectory Tools/Artifacts/CombatC2f4e9/Reproduction/Unity
```

## Next gate

C2g: recover/implement movie audio category, configuration-enabled ownership and attenuation/gain arithmetic, then prove backend volume results and warmup/onset timing numerically with output muted. Original raw-seek flush/pass handling, active reload/resource/error callback, generic VFS readiness, fresh VM query conversion and actual BTL lifecycle placement remain explicit gates. Never turn prepared reposition or cached fixture proof into guessed native opcode semantics. No movie opcode or battle effect coverage added.

**Next actionable step:** C2g movie audio ownership/gain and muted backend timing. **Agent test:** independent native selectors/constants/widths, disabled/category/master/overflow cases and stopped/muted backend HRESULTs/timing, plus exact-player regressions after integration. **User test — optional:** rebuilt port → Load Data → known leftward action → complete forecast immediately → right-click returns immediately. First playable battle/return still requires original comparison.
