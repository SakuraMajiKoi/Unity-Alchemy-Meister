# C2h — fresh movie queries and authored waits

## Review and plan — 2026-10-03

Native handlers0x23E/0042B3E0 and0x23F/0042B460 evaluate slot operand2, query IMediaPosition current/stop seconds, multiply by1000.0, call CRT00557C30 and write destination1. Absent owner writes-1 without COM. HRESULT is ignored and output stack is uninitialized on failure: failed-query values remain a recovery gate.

CRT has a stored-double/SSE32 branch and an x87/int64 fallback with truncation adjustment. Prove a named fast-branch conversion profile independently; do not claim startup selector, fallback exceptional values or overflow parity. Native EOF compares full seconds independently of these integer query opcodes.

Deliverables: numeric native conversion oracle; prepared fresh-query service with host-thread consumption, source/pass/cancellation guards and explicit conversion limits; numeric-only authored BTL query/wait inventory; muted worker and canonical Unity query/EOF regression. No stale Starting snapshot may satisfy a fresh query. Query submissions cannot block display. Opcode0x236 remains unsupported; VM opcode wiring and generic backend remain separate gates.

Proof: headless conversion/ownership tests, actual completed worker replies, Unity first-picture/forecast/load regression. User smoke optional after all pass. Do not infer new waits from worker queue latency.

## Native contract and limits

Fresh exports: `Tools/Artifacts/CombatC2h/NativeContract` and `NativeSelector`. Native progress is5 words; evaluate operand2 (movie slot) before querying, then write operand1 after conversion. Existing owner does not require playing status. Current uses interface+414/vtable+24; stop uses+28. Missing interface on existing owner is not an absent owner; the native handler dereferences it. Prepared service gates that invalid interface explicitly.

CRT00557C30 fast path stores product to double then CVTTSD2SI, truncating toward zero to signed32. x87 fallback converts signed64 and adjusts truncation, returning low32 bits; exceptional/fallback precision semantics are not interchangeable. Independent probe uses hardware instructions and an independently derived finite fallback truncation, not copied proprietary CRT code. Multiply runs at nearest rounding before truncation; setting truncation rounding before the multiply was corrected during development.

Initializer0055CC72 calls imported IsProcessorFeaturePresent with10, writes return to005CE848; data reference00574450 points to initializer. Selector initially0. Local SDK10.0.26100.0 `um/winnt.h:14194` defines PF_XMMI64_INSTRUCTIONS_AVAILABLE=10. Owned numeric probe reports feature10=1, own CRT x87 control0x27F. **Inference:** native initializer selects the fast branch on this host. Original process initialization/control word was not executed or observed. No original save-location access. Explicit stored-double profile remains the service contract; unsupported platforms and exceptional conversion remain gates.

## Prepared fresh-query service

`Sys4PreparedMovieQueries` submits a task for sequential completed current/stop calls, captures source and playback pass, and consumes exactly once on the host thread. This pair is not an atomic graph snapshot or an implementation of both VM opcodes in one instruction. It is a prepared research boundary used for EOF proof. Pending replies cannot fabricate values; repeated submit rejects until consumed. Starting rejects query interleaving that native synchronous Run would prevent. Prepared/pending-start owner may query before playback. Fault/cancel surfaces explicitly; stale owner/source/pixels/pass rejects before conversion/publication. Source dictionary is never read by a background continuation.

`StoredDoubleMilliseconds` supports finite signed32 in-range truncated results. Native fast-branch overflow/NaN hardware returns indefinite INT_MIN, while fallback differs; service deliberately throws an explicit recovery gate rather than claiming exceptional parity. A failed native HRESULT can leave uninitialized output; transport research rejects failed queries. No invented-1 fallback for that case.

Canonical Unity EOF now uses a completed correlated KMB2 query, not diagnostic phase snapshots. Phase4 only prompts the fresh request. Full seconds drive native EOF/retirement. Headless case current.997 versus stop.9970056 both converts997: owner must remain alive despite integer equality.

## Authored BTL inventory

Numeric-only scan: BTL.BIN SHA256 **8687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404**,3076 instructions. No strings/images/audio decoded. One0x23F, zero0x23E; therefore current-query authentic BTL proof is unavailable, not fabricated.

- First movie entry0x236@10D24 schedules with literal flags0 and an authored delay operand. Next0x23F@10D64 writes through type12 pointer destination0 using movie slot local11. Result is stored through indexed pointer setup before later timing logic; do not replace it with encoded audio duration.
- 0x23A@F440 queries canonical status into local6, followed by authored conditional branch and0x23C clock service. Status and duration are distinct services.
- After stored stop result,0x50@10E4C adds pointed operands into local4077;0x5C@10E68 compares local4098 < local4077 and0xA0@10E84 branches. These locals/table pointer dependencies need caller/clock recovery.0x5@10F04 is a script return, **not an invented media wait/yield**. Structural context alone does not close callback cadence or actual battle wait execution.
- No VM query opcode enabled; no opcode/effect coverage or ledger regeneration.0x236 remains unsupported at10D24 and original fixture/RNG/damage frontier unchanged.

## Evidence

Final artifacts: `Tools/Artifacts/CombatC2h/Verified/ConversionComplete`, `QueriesComplete`, `Bridge`, `Unity/Player`, `Regression`.

- Native oracle10044 cases;10040 finite managed matches +4 explicit unsupported cases.10059 assertions include ownership, once-only consumption, outstanding query/Run guard, full-seconds EOF, stale source/pixel/pass/retirement and fault/cancel. Fast profiles53/64 agree in this dataset;4895 fast versus extended fallback differences establish why fallback cannot be guessed. This is tested-profile evidence, not an exhaustive floating-point proof.
- Numeric executableSHA256 **A67B0939F4CAE31C13F01B2F22428EE751F01568940D2947B7A4D3E57D0787BE**; oracleSHA256 **3C39D70AA31CC1C1AD84CD24CAE062B3218A58BABC0E95CEC1FA584A7779D554**. Known ordinary graph executable reused unchanged C2g2 x86CAA1FEEA31A5E5BEBD6BFC59E7119F6DCB13C03538E383E36983CFA102C5120B.
- Live muted worker: fresh current0.1019886/stop0.9970056 →101/997 ms; actual attenuation-10000; requested audio state5555 persists; one Run and joined cleanup. Blocked Run cancellation0.1106 ms, no late playing/flags. Existing43 acknowledgment/40 lifecycle/28 owner/1587 propagation and KMB1 frame/cancel regressions PASS.
- Unity6000.5.8f1 assembly **89E34DD6B96BBE87CBA8CD5D04B564E2966327256BCFBF685FE221D3BB46E263**: prepared complete GPU picture4.068 ms, Start submit2.449 ms, host Run acknowledgment76.895 ms. Backend latency remains a gate. Fresh EOF reply current=stop0.9970056, converted997/997, then canonical owner deleted/retained picture allocation unchanged. All changing buffers byte-exact. First PNG59BDF8D11FB432B0649090B01B91CD7DA57D88438871DFF7A7C6CC61DF325DDC unchanged and not reopened.
- Forecast4.975 ms/all18 texts/zero StepLimit, RMB one16-ms injected frame, load/v2 backup PASS. Engage/cancel46 absolute cases/732 source hashes, fixture hashes and RNG/damage unchanged. QUICKSAVE00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2 and backupD5A05ED74727AA98FCF836672C8299C7A1A70CF9B592903CD7EBB3E0CE81140C unchanged.
- Development failures retained/documented: initial inline assembly formatting compiler failure; C# multiple-var declaration compiler error, corrected. First fallback experiment incorrectly changed rounding before multiply, corrected before final oracle. Adding host feature metadata produced a numeric executable nonzero exit after full output; explicit main return0 corrected it. Earlier artifact directories remain distinct from final passing evidence. No production/media failure hidden.

```powershell
& Tools/Automation/Build-MovieQueryConversionProbe.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2h/Reproduction/Conversion
dotnet build Tools/Probes/MovieDecoderProbe --no-restore -v quiet
& Tools/Automation/Validate-MovieQueryProof.ps1 -Oracle Tools/Artifacts/CombatC2h/Reproduction/Conversion/oracle.tsv -ArtifactDirectory Tools/Artifacts/CombatC2h/Reproduction/Queries
& Tools/Automation/Validate-MovieBridgeProbe.ps1 -AudioControls -NativeDirectory Tools/Artifacts/CombatC2g2/Verified/Native -ArtifactDirectory Tools/Artifacts/CombatC2h/Reproduction/Bridge
& Tools/Automation/Validate-CombatServices.ps1 -BuildPlayer -CanonicalSurfaceProbe -PlayerModes Bridge,Forecast,Load -NativeBridgeDirectory Tools/Artifacts/CombatC2g2/Verified/Native -CanonicalMovieOracle Tools/Artifacts/CombatC2f4e3/Final/native-first-oracle.json -MovieEntryFixture Tools/Artifacts/CombatC2d/Final/TraceFinal/engage-boundary.json -ArtifactDirectory Tools/Artifacts/CombatC2h/Reproduction/Unity
& Tools/Automation/Validate-CombatServices.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2h/Reproduction/Regression
```

## Next gate

Prepared query units, bounded conversion profile and fresh consumption proved. Authored duration pointer writeback and clock/callback scheduling remain separate from graph EOF. Generic preparation, normal audio/sync, VM audio dispatcher, raw seek/loop/reload/native errors and actual BTL presentation remain open.

**Next actionable step:** C2h2 — recover BTL stop-time destination/table ownership and clock callback dependencies; document timeline and prove duration writeback/order before VM movie/query wiring. **Agent test:** native pointer/evaluation/clock contracts, numeric authored routes and instant publication, existing exact-player/source/save/RNG regressions. **User test — optional:** rebuilt port → Load Data → known leftward action → immediate complete forecast → immediate RMB return. No new battle playback/sound yet; first playable battle/return remains mandatory original comparison.
