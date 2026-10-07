# C2f3: silent delivered movie timestamps and EOF — 2026-10-01

## Scope and result

The reconstructed x86/x64 native-shaped graph now has a bounded numeric-only running probe. Start, stopped seek to 250 ms, and restart at zero pass across three processes per architecture: **18 playback epochs**. This is platform reconstruction evidence, not original SYS4433 execution, native pixel comparison, or Unity integration. Opcode `0x236` remains unsupported. No damage or new RNG draws execute.

Use the exact C2f2 source/topology described in [CombatMovieGraphMetadata.md](CombatMovieGraphMetadata.md). Fixture: VFS-derived `0x346B`, private `MVB010.MPG`, 466948 bytes, SHA-256 `426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11`. Original data and installed saves are untouched.

Two in-place taps observe decoded video/audio sample metadata before the existing sinks. The custom video sink derives from the recovered native base, `CBaseVideoRenderer`. Taps preserve formats, timestamps, segment propagation and graph clock selection. Neither observer calls `IMediaSample::GetPointer`; no sample buffers are read, exported or displayed. PCM passes unchanged through the DirectSound renderer. Volume is set to and verified as **-10000 before every Run**, which Microsoft documents as silence. No desktop capture/input/window, original process or voice audition. [IBasicAudio volume contract](https://learn.microsoft.com/en-us/windows/win32/api/control/nf-control-ibasicaudio-put_volume).

Owned processes: hidden, 60-second cap; individual playback five-second cap; traces capped at 4096 samples and 64 segments. Polling sleep belongs solely to this measurement tool and adds no VM/game delay.

## Measured timing

All sample `GetTime` calls returned `S_OK`; media-time calls returned `VFW_E_MEDIA_TIME_NOT_SET` (`-2147220911`). Preserve sample-time HRESULT handling rather than assuming timestamps universally exist. Microsoft defines these times relative to stream time. [IMediaSample time contract](https://learn.microsoft.com/en-us/windows/win32/api/strmif/nf-strmif-imediasample-gettime).

| Quantity | Zero start/restart | Seek to 250 ms |
|---|---:|---:|
| NewSegment start, 100 ns ticks | 0 | 2500000 |
| NewSegment end / graph stop | 9970056 | 9970056 |
| Segment rate | 1 | 1 |
| First delivered video start | -55 | -166722 |
| Last delivered video end | 7333277 | 4833277 |
| First delivered audio start | -55 | 112166 |
| Last delivered audio end | 7575394 | 5075394 |
| Delivered PCM bytes | 133632 | 87552 |
| Stereo PCM frames | 33408 | 21888 |
| Audio delivery blocks | 9 | 6 |

PCM negotiation: 44100 Hz, stereo, signed 16-bit, block alignment four. Video negotiation: 368×368 RGB24, 406272 bytes per sample. Zero-start PCM total equals the independent FFmpeg decoder's **29 MP2 frames × 1152 stereo frames**, despite only nine DirectShow delivery blocks. Delivery blocks, PES headers, and decoded MP2 frames are different units.

Adding segment start to sample start/end restores a common absolute media timeline. Video timestamps lie on the 30 Hz cadence with approximately **-55 ticks** initial offset and at most two ticks rational-conversion variation in this fixture. Negative segment-relative starts are real, including the first seek frame spanning zero; do not blindly clamp them away before frame selection. Both streams' last endpoints remain identical after adding seek offset.

This establishes segment-relative mapping and sample endpoints for the current fixture. The tiny origin offset's exact splitter arithmetic is not yet independently recovered; it is a measured fixture expectation, **not a shipping constant**. FFmpeg's millisecond normalization discards submillisecond detail and cannot supply graph stop/current by itself.

## Delivery and completion differ from encoded duration

FFmpeg decodes 22 video frames. Warm platform runs deliver/render 20; the 250 ms seek delivers/renders 14. Initial x86 runs varied (12 in exploration, 17 in the first validated matrix). Missing timestamps are already absent at the decoder-output tap, before the video sink. Quality-control dropping is a plausible explanation, not independently proven. Never require these counts as universal parity constants, or reproduce machine-load-dependent drops as fixed frame omissions. The tests validate cadence, order, format and renderer membership instead.

Graph stop is **997.0056 ms**, whereas the final audio sample ends at **757.5394 ms** and final video sample at **733.3277 ms**. Sample EOF is not graph duration. The current-position query reaches the exact graph stop around completion and remains there while graph state still reports Running. Warm observed EC_COMPLETE times were about 906–938 ms from Run; seeks about 719–750 ms. Initial x86 completion can be later. In the final cold x86 epoch, current reached stop at 1016 ms before EC_COMPLETE was observed at 1063 ms. One seek epoch observed EC_COMPLETE at 734 ms and stop on the next clock poll at 750 ms; queries are sampled separately from events, so synchronous clamping order is not proven. Polling, preroll, filter startup and audio clock behavior make wall-time values measurement bounds, not game constants.

Therefore these are distinct owners:

1. Encoded/PES timestamp origin and decoded frame/sample cadence.
2. Segment-relative sample times after seek.
3. Graph-reported stop/current positions.
4. Decoder EOF and renderer/graph completion.
5. Host scheduling and visible frame publication.

The prior 758-versus-997 discrepancy is now explained as different measured quantities. This does not establish a universal duration formula or exact original renderer scheduling. Replacing stop with 758 ms, holding current until exactly 997 ms of wall time, or equating decoder EOF with graph completion would each invent behavior.

## Reproduction and regressions

```powershell
& Tools/Automation/Build-MovieGraphProbe.ps1 -OutputDirectory Tools/Artifacts/CombatC2f3/Native
& Tools/Automation/Validate-MovieSampleProbe.ps1
& Tools/Automation/Validate-MovieGraphProbe.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f3/GraphRegression -NativeDirectory Tools/Artifacts/CombatC2f3/Native
& Tools/Automation/Validate-MovieDecoder.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f3/DecoderRegression
& Tools/Automation/Validate-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f3/Regression
```

Numeric evidence: `Tools/Artifacts/CombatC2f3/Samples/` JSON per process, `summary.json`, source/header/binary/payload `identity.json`, `result.txt`. `Initial/` retains exploratory evidence. Microsoft dependencies remain pinned/licensed as in C2f2. Build identity now includes the sample header as well as CPP. Graph metadata regression still passes all 24 stopped constructions, including synthetic mux-rate variants; only the exact unchanged fixture is run.

Decoder/changing-frame/seek/audio, pure surface-copy, 33 media, 30 delayed-channel, 46 absolute, atomic forecast, preferences/surface/cache and repeated Engage/cancel/save regressions PASS; 732 source hashes verified. Engage fixture remains `5C795E1BF0450AF7BC8302E5DEF128E98B4B9CC8549B384EC6BD10E6B4D56248`; cancel fixture remains `E002C2042EE9B0E1461EEBA34E82100F22F82D7CD426C00C1410DEB79C60372C`. Installed Unity player unchanged. Quicksave SHA-256 `00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2`; backup `D5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C`, both unchanged.

## Integration gate

C2f3 numeric research complete. Before movie entry, C2f4 must select and prove a retained backend that owns graph stop/current/EOF without guessed duration or machine timing constants. Reusing platform queries is a candidate; replacing them requires independently proven arithmetic and clock semantics. Define preparation/cache invalidation, first-frame readiness, seeks, loops, completion, volumes, replacement/retirement and save replay. Keep immediate Engage presentation complete before its first displayed frame. Preserve authored waits and synchronized audio/movie timing. Native image/copy variants and full battle effects remain separate open requirements.

**Next actionable step:** C2f4 — prove retained movie backend clock/EOF ownership and preparation readiness, then connect only the proven lifecycle. **Agent test:** measured segment/sample/current/stop contract, lifecycle/replacement/replay cases, complete first-frame readiness and unchanged forecast/cancel/save/RNG; player evidence when shipping integration changes. **User test — optional:** current player → Load Data → known leftward action → complete forecast immediately → right-click returns immediately. Avoid Engage; first rendered battle/return retains mandatory original comparison.

Subsequent [C2f4a readiness experiment](CombatMovieRetainedReadiness.md): retained current/stop lifecycle passes; activation/first-frame integration gate fails. Warmup is insufficient; C2f4 remains open. Later sample runs deliver 22/15 video frames, confirming that this document's 20/14 observations are not fixed parity counts.
