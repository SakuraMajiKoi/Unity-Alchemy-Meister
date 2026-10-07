# C2f4e2 — decoder-stage evidence and native-picture Unity upload

2026-10-03. **Stage comparison and retained native-picture upload PASS. Exact decoder cause and live backend parity remain OPEN.**

## Contract and scope

Continue [native pixels](CombatMovieNativePixels.md) using only the exact-hash approved ordinary `MVB010.MPG` fixture. No original process, unknown movie, audio audition, desktop capture/input, installed save access, codec installation or system modification. Source bytes and authored 304×304 surface dimensions unchanged. Reference engine remains the behavior oracle; these are reconstructed platform graphs and opt-in research routes.

Native `--frames` now restricts negotiation to the expected RGB24 subtype. New `--yuv-frames` requests YUY2 instead; this is a deliberate diagnostic graph alteration, never claimed as original renderer parity. Copies retain packed transport rows without RGB conversion. Numeric modes still attach no buffer readers. Stopped filter/pin topology, dimensions, bit count and compression recorded before Pause; source/canonical sizes remain 368×368 and 304×304.

Eight native processes, two repetitions per architecture per transport, under `Tools/Artifacts/CombatC2f4e2/Final/RGB24` and `Final/YUY2`: preroll equals first render, callbacks have exact delivered owners, repeated first hashes stable, changing pictures and native current>=stop PASS. RGB hashes retain prior C2f4e1 results. Delivery counts vary and are not timing constants.

## Difference exists before RGB conversion

Both graphs use MPEG video decoder CLSID `{FEB50740-7BEF-11CE-9BD9-0000E202599C}` and negotiate identical YUY2 dimensions/bit depth. First packed YUY2 hashes:

- x86: `B0FCAE805D207A36F388BA8E5E7F1879BB71E131BBD38933E9965DBEB051D934`
- x64: `F5FB9C36848C9BD32C2EFE83B49FB429A0F9F87387F429295F06937D01DB47E3`

| Packed component | Differing samples | Maximum absolute difference | Sum of differences |
|---|---:|---:|---:|
| Y | 4,542 | 21 | 11,460 |
| U | 4,300 | 19 | 11,036 |
| V | 4,668 | 17 | 11,994 |

This falsifies an explanation consisting solely of final RGB channel order, alpha, padding or RGB conversion. Luma and chroma already differ at the packed decoder output. It does **not** distinguish IDCT, decoder configuration, reconstruction/rounding, postprocessing or binary revision. FFmpeg RGB mismatch remains measured, but no FFmpeg YUV-stage equivalence or replacement algorithm is claimed.

### System decoder provenance

Toolhelp reports `C:\Windows\System32\quartz.dll` in both processes. A 64-bit reader must account for the x86 process's filesystem redirection. `Read-MovieDecoderProvenance.ps1` resolves that path, verifies DOS/PE signatures and machine before hashing:

| Architecture | Actual file | PE machine | File version | SHA-256 |
|---|---|---|---|---|
| x86 | `C:\Windows\SysWOW64\quartz.dll` | `0x014C` | `10.0.26100.8972` | `D3020B659E0A3ABEF94783163099317DED00E8761543E8013548453B735E79FB` |
| x64 | `C:\Windows\System32\quartz.dll` | `0x8664` | `10.0.26100.8875` | `73130B6585BD86886AC23DE09469DD61E0CF78EEF8B0F5C7BB203817C8A7674C` |

Architectures **and versions differ**. Do not attribute the mismatch to bitness alone, infer an exact algorithm, swap system DLLs or install another codec. Initial path-only hashing mistakenly inspected the x64 file for both paths; corrected provenance above and dedicated PE validation replace that interpretation. Filter CLSID alone cannot prove binary equality.

## Unity native callback replay

RGB capture emits a private three-frame manifest: source hash, surface ID, dimensions, architecture, ordered native timestamps, filenames and pixel hashes. Harness verifies source/surface against the authentic movie-entry fixture and emits a fixed six-line TSV interchange for the opt-in player probe. Existing Unity module set stays unchanged. Initial build failure from using absent JsonUtility is retained under `Final/Unity`; probe parser now uses explicit fixed fields and no added package.

Player revalidates source hash, surface, dimensions, x86 identity, exact frame lengths/hashes, relative filenames and nondecreasing callback times. Native times stay named `native_start_100ns`; they are never relabeled FFmpeg PTS or used as a replacement playback clock. The three callback files are replayed in their actual observed order into an owned RenderTexture. No live callback/IPC service or canonical VM bank is wired.

Exact rebuilt player Unity **6000.5.8f1**, assembly SHA-256 `0AC9BE2950469FC05CD79A61D3EB92CF0E30BD79BDD16592C732140AEBC671C5`; evidence `CombatC2f4e2/Verified/Unity/Player`.

| Callback | Native start (100 ns) | Activation to completed readback | GPU bytes |
|---|---:|---:|---|
| 0 | -55 | 0.966 ms | exact |
| 1 | 999944 | 1.373 ms | exact |
| 2 | 1999944 | 0.969 ms | exact |

Native first RGBA hash remains `29B1CC6FFDB3C7551DDCAA4938E9EE59F54CFF7F6D9CC5B3B10D9F74476C091B`. PNG hash `59BDF8D11FB432B0649090B01B91CD7DA57D88438871DFF7A7C6CC61DF325DDC` hashed then inspected once: ordinary orange particles on black. Changing-frame GPU byte comparisons PASS. Preparation, including an unused-frame FFmpeg metadata open and cold GPU initialization, takes 180.704 ms outside activation; this route is not shipping Engage readiness.

Forecast, instant RMB release and workspace load PASS on this assembly. First forecast work measured 31.875 ms in the first regression; retained that result and ran one targeted timing follow-up on the identical build, obtaining 4.335 ms. This does not establish a universal worst-case wall-time bound. Both publish complete first state with zero StepLimit frames and unchanged forecast/cancel/RNG fixtures. No forecast algorithm changed. Save and backup hashes remain `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2` and `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C`.

## Remaining integration gates

Use x86 as the closer **research candidate** to the x86 original. The upload result proves Unity can preserve its exact captured bytes; it does not prove original-process pixel parity, live cadence, device audio onset or architecture-independent decoding. Do not ship captured fixture files as a backend.

Next prove an owned live x86 worker publishes preroll and actual callbacks through a bounded, source/surface-generation-guarded bridge to Unity. Preserve actual native current/stop separately, cancellation and joined retirement. Complete native pixel/cadence/audio comparison and actual canonical bank/lifecycle before `0x236` wiring. No new opcode implementation, combat damage, rewards or RNG coverage here.

## Reproduction

```powershell
& Tools/Automation/Build-MovieGraphProbe.ps1 -OutputDirectory Tools/Artifacts/CombatC2f4e2/Final/Native
& Tools/Automation/Validate-MovieFrameCapture.ps1 -Format YUY2 -NativeDirectory Tools/Artifacts/CombatC2f4e2/Final/Native -ArtifactDirectory Tools/Artifacts/CombatC2f4e2/Final/YUY2
& Tools/Automation/Validate-MovieFrameCapture.ps1 -NativeDirectory Tools/Artifacts/CombatC2f4e2/Final/Native -ArtifactDirectory Tools/Artifacts/CombatC2f4e2/Final/RGB24
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer -CanonicalMovieProbe -NativeCapturedManifest Tools/Artifacts/CombatC2f4e2/Final/RGB24/x86-0/upload-manifest.json -PlayerModes Decoder,Forecast,Load -MovieEntryFixture Tools/Artifacts/CombatC2d/Final/TraceFinal/engage-boundary.json -ArtifactDirectory Tools/Artifacts/CombatC2f4e2/Verified/Unity
```

**Next actionable step:** C2f4e3 — live x86 worker-to-Unity frame bridge, with preroll readiness and generation/cancellation ownership. **Agent test:** complete immediate first upload, actual changing callbacks, stale-generation rejection, cancel/retire, native current>=stop and byte-exact owned readback; forecast/cancel/load/save/RNG regression on the integrated build. **User test — optional:** current port → Load Data → known leftward action → complete forecast immediately → right-click returns immediately. Avoid Engage; first playable battle/return retains mandatory original comparison.
