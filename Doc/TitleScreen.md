# Title Screen Vertical Slice

## Reference properties

Attached target screenshot is 1280×720, 16:9. Required visible content:

- Bright sky/floating-island setting framed by white inset border.
- Large pale dragon crossing left and center.
- Four foreground people on bridge: blonde woman, pink-haired woman, blond man, dark-haired woman.
- Floating fortress/island behind dragon.
- English logo at upper-right: `Alchemy Meister` / `The God Captor`.
- Six right-side buttons: `Extra Stories`, `New Game`, `Load Data`, `Eushully's Room`, `Configuration`, `Quit`.

## Verified legacy sources

- Background: `patch/SO005.AGF.aroduc`; Windows BMP payload, 1024×576, 24-bit. **Superseded 670:** native `age.exe` never opens `*.aroduc`, so the background is the archive `SO005.AGF` (`DATA1.ALF`); the `.aroduc` file is retained here as the rejected historical source.
- Logo and button states: `patch/SO004.AGF`; Windows BMP payload, 720×700, 32-bit.
- Base archive also contains `SO005.AGF` at `DATA1.ALF:0x5007960F`, length `1400883`.
- `SYS4INI.BIN` contains 18,405 indexed entries across five ALF volumes.

Reference SHA-256 evidence:

- `SYS4INI.BIN`: `0F061F10505631B10DA734B090F6F424247FD95C96C4121AD823C837B7CBC652`
- `patch/SO004.AGF`: `C5147A507E3D0BAFFB75856F3504C14069B77434714BE7E3E0ADB6882A783F96`
- `patch/SO005.AGF.aroduc`: `E707F8DEE3DDCE590A46B740DDA95F0FDC95830B557C502F257771EE24957562`

Runtime reads sources from legal game-data directory. No title bitmap is embedded in Unity project or build.

## Runtime contract

Resolution uses 1280×720 reference stage with aspect-preserving fit and black letterbox. Background fills stage. Sprite regions render logo/buttons. Transparent `GUI.Button` hit regions sit over each visible button. Current click action logs label and activation count; deeper layers intentionally unimplemented.

Game-data root resolution order:

1. `--game-data <path>` command-line argument.
2. `KAMIDORI_GAME_DATA` environment variable.
3. `Ported Game/Original Game/` beside project/build.

Within selected root, title assets now resolve through read-only VFS precedence: `Mods/` → `Remaster/` → translated/original loose patch files → SYS4-indexed ALF archives. See `Doc/VfsAndPrologue.md`.

## Automated validation

Build editor in batch mode:

```powershell
& $UnityEditor -batchmode -quit -projectPath "Ported Game" -executeMethod Kamidori.Editor.BuildAutomation.BuildWindowsTitleSlice -logFile "Ported Game/TestArtifacts/build.log"
```

Run hidden player test:

```powershell
& "Tools/Automation/Run-TitleTest.ps1" -Player "Ported Game/Build/KamidoriPort.exe" -GameData "Original Translated Game" -Artifacts "Ported Game/TestArtifacts"
```

Run real-window audio and full-frame-transition acceptance:

```powershell
& "Tools/Automation/Run-Visible-TitleRoute.ps1" `
  -Player "Ported Game/Build/KamidoriPort.exe" `
  -Artifacts "Ported Game/TestArtifacts/audio-transitions" `
  -ExploreMessages 70 `
  -RequireSecondCharacterContinuity `
  -RequireGirlDepartureContinuity `
  -RequireAudioPlayback `
  -RequireInstantCgTransitions
```

This test is intentionally non-headless. It drives real Win32 clicks, captures immediate/stable frames, rejects white or major intermediate CG frames, and requires live playback telemetry for BGM, Yuela voice, and looping SFX.

Pass requires both title assets decoded, exact six labels present, all six activation handlers invoked, 1280×720 render completed, a content-bearing PNG snapshot written, and player exit code zero. The headless player uses deterministic software composition from the same decoded textures and layout rectangles because Unity batch-mode framebuffer capture is black on this host.

## Verified milestone — 2026-08-15

`Tools/Automation/Build-And-Test.ps1` completed with exit code zero using Unity `6000.3.21f1` and the immutable `Original Translated Game/` directory as runtime input.

- Result: `PASS`; assets loaded; screen `1280x720`.
- Buttons, in order: `Extra Stories`, `New Game`, `Load Data`, `Eushully's Room`, `Configuration`, `Quit`.
- All six handlers activated; final activation was `Quit`.
- Snapshot contains 915,096 non-black pixels.
- Visual review confirmed bright floating-island sky, white frame, pale dragon, four foreground characters, floating fortress, English logo, and six-button right-side stack against the supplied reference screenshot.
- Snapshot: `Ported Game/TestArtifacts/title-screen.png`; SHA-256 `6AA9F29FE3E5509CA969296E581D119F8C4C1A505EE85A01CB679A91649C8469`.
- Player: `Ported Game/Build/KamidoriPort.exe`; SHA-256 `C8B0D73DC40E4F2CDDBF656CFB7257FCB8273DA22E44E12A8694CD8E275C6FB2`.
- Logs: `Ported Game/TestArtifacts/build.log`, `title-screen.log`, and `title-screen.result.txt`.

The source asset hashes still match the evidence recorded above after the run. No file under `Original Translated Game/` was written or repackaged.

The 2026-08-15 mouse/cursor VM batch also passed explicit-data and automatic-data hidden runs. `New Game` now executes 1,027 authentic startup instructions and stops honestly at `0xFB @ 0x10E0`; the diagnostic image still visibly retains the dragon, four characters, logo, six menu labels, and Back button. Diagnostic SHA-256: `DA5D4B3BDD00861A92B5C14A73F1869B97B0906506F2CC6D87DD08A90C3C2134`.

Input-callback batch passed both hidden modes. `New Game` now executes 1,038 authentic instructions, registers 11 callbacks, and stops honestly at `0xCC @ 0x11BC`. Visual properties remain intact. Diagnostic SHA-256: `A0E255C017FE435F0E54F6B37F6DE5BF0B1030413533B494DF901E7B3EB5F1AC`.

Wait/timer batch passed both hidden modes. Later live-selection evidence corrected callback lifetime from one-shot to periodic; current frame-2 baseline is 1,053 instructions before the first 50 ms dispatch. The cooperative wait remains `0xC8(1) @ 0xC34`.

Resumable-frame batch passed explicit-data and automatic-data hidden modes. `New Game` preserves one VM context across two cooperative waits and now reaches 1,053 instructions at frame 2 under corrected periodic timing.

Unity frame-driver batch passed explicit-data and automatic-data hidden modes. Corrected timer test reaches frame 60/1,487 instructions, includes one periodic callback, and proves the configured frame ceiling still pauses deterministically.

Native logical-input batch passed both hidden modes. Enter/keypad Enter/left or right mouse produce proven action 4; arrows, Space, and Backspace follow recovered native indices. Corrected totals are 1,503 after confirm and 1,510 after release, with no stuck repeat.

Live Game Setting selection batch passed explicit-data and automatic-discovery hidden modes. Corrected periodic timer polling reaches native `0x12E`; cursor `(734,401)` selects `Begin Game` (`-1→0`), copies layer 100→200 once, and executes text-style `0x75`–`0x77` before honest frontier `0x1A5`. Live preview now reports `Authentic selection: Begin Game`. Raw composite remains pixel-identical because the highlight layer duplicates the selected pixels; selection is exposed from VM state, not faked. Baseline composite SHA-256 remains `86984112F67A87D48E647EEA3AD246D371DCEB6A020C94C7029B21ED6F1FBEFC`.

Text-runtime batch passed both hidden modes. XOR/Shift-JIS footer parsing recovers translated `Prologue`; synthetic coverage proves `0x1A4` layout pair, `0x1A5` font face, `0x1A6` half-byte-length, and `0x1A7` no-op. Authentic hover executes past `0x1A5` and stops honestly at `0x2BD @ 0x6698`. Selection label, layer-copy proof, title controls, and snapshot golden remain intact.

Text-presentation batch passed both hidden modes. Native `0x2BD` sets font weight `700/0`; `0x197` derives secondary height/width from size; `0x078` and `0x08B` preserve exact offset-named fields pending stronger semantic evidence. Authentic `Begin Game` hover passes all four plus `0x1A4` and advances to external `call-script(0x44F4)`, `0x03 @ 0x6718`. Selection snapshot remains visually intact and pixel-identical at SHA-256 `86984112F67A87D48E647EEA3AD246D371DCEB6A020C94C7029B21ED6F1FBEFC`.

External-script batch passed both hidden modes. `0x44F4` resolves to archived `GSMES.BIN`; VM enters a fresh local context at depth 1 while retaining global, timer, text, and renderer state. Synthetic call/return proof restores caller locals and resume offset. Authentic hover now stops inside `GSMES.BIN` at `0x07F @ 0x3C`; live diagnostics show active script name/ID and depth. Selection snapshot remains pixel-identical.

Tooltip-runtime batch passed both hidden modes on 2026-08-21. `Begin Game` hover now completes translated loose `GSMES.BIN`, visibly reports `Begin the game with the current settings.`, returns through native external-exit opcode `0x02`, and resumes `GAMESTART.BIN` at healthy wait `0xC8 @ 0xC34`. Exactly one text emission, line end, external call, and external return are asserted; final external depth is zero. Automatic selection snapshot remains visually complete and SHA-256 `86984112F67A87D48E647EEA3AD246D371DCEB6A020C94C7029B21ED6F1FBEFC`.

Begin Game activation batch passed both hidden modes on 2026-08-21. Scripted mouse remains down until periodic timer dispatch 3, then releases before dispatch 4. Authentic path applies transition values `700`/`0x10003`, raises native control bit `0x400`, clears Game Setting to white, and enters `UNITECH.BIN` at external depth 1. Live preview reports `Authentic phase: UNITECH.BIN`; next honest frontier is `0x12C @ 0x740`. White transition snapshot SHA-256: `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65`.

UNITECH data-lookup batch passed both hidden modes on 2026-08-21. Runtime now performs native row-major `0x12C` integer/string pointer indexing, `0x1B0` integer block copying, and string-capable `0x61/0x62`. Authentic totals are 16 two-dimensional indexes, four copies, and 44 cells. Frontier advances from `0x12C @ 0x740` to `0x192 @ 0xEEC`; active phase remains `UNITECH.BIN`. White transition golden remains `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65`.

String-assignment/CALCCC batch passed explicit-data and automatic-discovery hidden modes on 2026-08-21. Native `0x192` direct/pointer string assignment is covered synthetically and executes once authentically. `call-script(0xD1)` now resolves and enters `CALCCC.BIN` at external depth 2; the deterministic frontier is `0x6C @ 0x78`. Visual inspection confirms the boundary snapshot remains the expected full white transition; SHA-256 remains `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65`.

CALCCC zero-fill/completion batch passed both hidden modes on 2026-08-21. Native `0x6C` zeroes integer blocks; five authentic calls initialize 1,044 cells. Execution no longer stops inside CALCCC: it reaches root `GAMESTART.BIN` completion at `0x02 @ 0x6BB8`, with 1,027 2D indexes, five copies/48 cells, two string assignments, three balanced external calls/returns, depth zero, `global[0]=1`, and prior state `global[2]=0`. Automatic snapshot was visually inspected as full white transition and retains SHA-256 `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65`.

First-scene handoff batch passed both hidden modes on 2026-08-21. The managed host consumes exact root completion `0x02 @ 0x6BB8`, preserves globals and renderer/audio/text subsystems, clears per-root locals, and enters translated loose `SC0000.BIN`. Its full stream parses to 32,882 instructions and 1,513 strings; execution performs atomic-update entry `0x1F4 @ 0x3C` and stops honestly at `0x259 @ 0x40`. Both modes preserve `global[0]=1`, `global[2]=0`, three balanced external calls/returns, and one root transition. Visual phase snapshot clearly reports `PHASE: SC0000.BIN`; SHA-256 `893DF2F4859E7CD6A456594731C7AC343D37265587F29268B384289DE67C61BF`.

SC0000 slot-initialization batch passed both hidden modes on 2026-08-21. Native `0x259` clears two mirrored 1,000-entry two-bit flag tables; `0x258(index,mask)` writes mask bits 0/1 to both mirrors. Authentic entry performs one reset plus 30 sets, executes 32 instructions, and advances to `0x07B @ 0x29C` without changing globals or context depth. Visual overlay reports active decode count 32,882 and new frontier; SHA-256 `D260D5A6B9F520405ACB6CB81BC68075F30F002972C1C09FE65E24F7B86FA7CF`.

SC0000 entry-control batch passed explicit-path and automatic-discovery hidden modes on 2026-08-21. Managed `0x07B/0x1AD/0x07C` state is scoped to each script context and synthetic tests cover registration, progress transitions, completion, target resolution, and mutation-free failure. Authentic entry registers `0x1630/0x1740`, enters its first subroutine, executes 39 instructions, and preserves call depth `1` at honest unsupported `0x090 @ 0x454`. Globals remain `1/0`, external depth remains zero, and the existing title/gameplay preview remains intact. Phase snapshot SHA-256: `676AE2BDE3293ACD26F7555FA1CDC23F1B8279E97BD94317287704736A8C76C6`.

SC0000 mouse-region batch passed both hidden modes on 2026-08-21. Managed `0x090/0x097` creates fixed-capacity regions and updates first exact rectangle; synthetic coverage includes valid lifecycle, missing rectangle, invalid callback target, and capacity 101 rejection. Authentic first subroutine creates six regions, applies six updates without misses, executes 75 instructions, and stops honestly at `0x094 @ 0x964`. Title and preview pixels remain unchanged; phase overlay visibly reports new frontier. SHA-256: `E241A503E23136ACAC3F96DFFA85A6AE423D999ABAAF65B66353FCE941BC6035`.

SC0000 region-lifecycle batch passed both hidden modes on 2026-08-21. Managed `0x088/0x093/0x094` covers enable/disable control, clear/reset, first cursor sample, inclusive hit test, timeout `10000`, latch consumption, and deferred reset. Authentic path activates tracking, returns from first subroutine, executes `0x1AD`, balances call depth to zero, and advances to `0x0AE @ 0x18B4` after 80 instructions. Existing title and render preview remain unchanged; phase snapshot SHA-256: `1DE28186F17024711468C4EE449B80FD2CF18E751F656EB56949C14C0871C8F1`.

## Known presentation differences

User side-by-side screenshot supplied on 2026-08-15 exposes unresolved parity quirks between original translated runtime and Unity port under windowed display:

- viewport/aspect handling produces different horizontal framing and character visibility;
- logo and menu stack differ in apparent scale and placement;
- original window chrome/client-area sizing affects usable render area;
- side-by-side windows are clipped/overlapped, so screenshot is qualitative evidence, not a pixel-exact golden master.

Do not tune from this composite alone. Later parity task must capture each runtime separately at known client resolution, then compare stage transform, crop policy, sprite rectangles, filtering, and button hitboxes. Preserve current screenshot as evidence that functional similarity is not pixel parity.

## Perfect Parity title interaction recovery (2026-08-31)

The earlier approximate host rectangles are superseded. Effective patched `TITLE.BIN` supplies exact normal/selected source crops, draw destinations, and six `340x55` hit regions. Native selection indices are `0 New Game`, `1 Load Data`, `2 Eushully's Room`, `3 Configuration`, `4 Quit`, `5 Extra Stories`; visual order places index five first. Unity converts the authored 1024x576 geometry to its 1280x720 reference stage and renders only the selected atlas variant—no generic button control or pressed tint remains.

Mouse selection updates only when the cursor moves. A physical down arms activation; release over an authored region activates it. Arrow actions select and wrap; Enter/keypad Enter confirms native action four. Native default-key evidence currently proves Up/Right/Down/Left/Enter/Space/Backspace. Controller and cancel behavior remain unknown rather than inferred.

`TITLE.BIN` sound ordinals resolve through numeric VFS: selection `0x3443 = SE020.WAV` on channel two; activation `0x44F0 = SE015.WAV` on channel one. Host-title SFX use isolated presenter sources so VM binding stops title BGM/VM buses without truncating the activation sound.

Verification: exact Unity `6000.5.8f1` hidden suite plus `Tools/Automation/Run-Visible-PreTitle.ps1`. Foreground artifacts and full player log are in `Ported Game/TestArtifacts/title-interaction-parity-final/`; all six distinct hover captures, mouse-release Configuration activation, keyboard New Game selection/activation, title BGM, and both SFX pass.

## Configuration handoff (2026-08-31)

The Configuration title branch calls SYS4 ordinal `0x447A` (`CONFIG.BIN`) after the ordinary activation SFX and title selection cleanup. CONFIG calls `CONFIG1.BIN..CONFIG5.BIN` through ordinals `0x44E6..0x44EA`; ordinal `0x44EB` is the authored configuration atlas. The called screen inherits the complete title backbuffer, then draws its dim layer and page UI. Starting CONFIG against a fresh white buffer produces a uniform gray field and is invalid.

Unity now performs this handoff and authentically reaches Basic page wait `0xC8 @ 0x67C` in `CONFIG1.BIN`. Hidden proof renders 34 layers with zero missing; the foreground mouse-release route captures `Ported Game/TestArtifacts/visible-configuration-parity-final/07-configuration-basic.png`. Escape is temporarily a host bridge back to title; native callback-owned back/default/navigation behavior remains the next parity batch.

`Ported Game/Original Game/` now contains the user's local translated-game copy for direct manual testing. Runtime may read it through documented data resolution; tests and generated artifacts must remain outside it.

SC0000 entry-transfer batch passed explicit-data and automatic-discovery hidden modes on 2026-08-21. Managed global state now models `0x199` first/second routing and exact `0x07C` resume/identity cleanup; synthetic tests include wrong-script mutation safety. Authentic idle `0x0AE` is crossed without fabricating the unresolved scheduler-active branch. Execution enters subroutine `0x2650` and stops honestly at `0x1A8 @ 0x2750` after 88 instructions with call depth one. Visual inspection confirms intact title art and overlay `PHASE: SC0000.BIN`; SHA-256 `82017AECEE0E1FD7000355A117AD0C46D3BF2CCE6EA7C729C821A7C9EF9E0688`.

SC0000 progress-marker batch passed both hidden modes on 2026-08-21. Native `0x1A8` directly writes current context progress one; managed synthetic proof distinguishes it from `0x1AD` activation. Authentic execution crosses marker, performs two more translated string assignments, and stops honestly at `0x0B8 @ 0x2790` after 92 instructions with call depth one. Visual overlay and title art remain intact; SHA-256 `76CA4CBC07704045B62EE0961B35160CAFB48E2CD7D238304E049D00CE37157D`.

SC0000 scene-bootstrap batch passed both hidden modes on 2026-08-21. Managed `0x0B8` models BGM reset/fade-control behavior; `0x218/0x21A` preserve raw entity primary/secondary vector bits and native zero-on-missing behavior. Authentic route crosses first vector pair inside nested helper and advances to `0x215 @ 0x83E24` after 101 instructions at call depth two. Visual overlay and title art remain intact; SHA-256 `98205C3E2B9385C44A9DD936FBFF7999AE8B19FD22869268984A2CCE829C48DC`.

SC0000 entity-scalar batch passed both hidden modes on 2026-08-21. Managed `0x214/0x215/0x216` covers complete-record swap/move, active scalar with `-1` sentinel, and native scalar-table reads. Authentic route takes one missing-scalar fallback and advances to `0x217 @ 0x83F34` after 111 instructions at call depth two. Visual inspection confirms title characters, dragon, logo, controls, and phase overlay remain intact; phase SHA-256 `8495F4063C0B80FD145AD463689EED31DA81488C721375BE7D0333A4DA8D4F8C`.

SC0000 entity-vector-write batch passed both hidden modes on 2026-08-21. Managed `0x217/0x219` ensures records, converts numeric coordinates to raw single-precision vectors, preserves sibling state, and tracks dirty writes. Authentic route performs one primary create/write and advances to `0x208 @ 0x84090` after 118 instructions at call depth two. Diagnostic composition safely counts undecoded `EV999YA.AGF` as missing instead of losing snapshot coverage. Visual inspection confirms dragon, four characters, logo, buttons, and SC0000 overlay remain intact; phase SHA-256 `71D96C227C5DE0F914018726AC68DD088A12FE1F2E58113F19EF632234E83F47`.

SC0000 legacy-image-metrics batch passed both hidden modes on 2026-08-21. Managed `0x208` returns cached loaded-texture dimensions with native missing/invalid zero behavior, and the image stack now recognizes untagged ACGF payloads. Authentic `EV999YA.AGF` resolves from `DATA2.ALF`, decodes at `1024x576`, and is drawn before the honest frontier `0x242 @ 0x841E8`: 128 instructions, call depth two, 3 texture loads, 53 draws, and one successful metric query. Visual inspection confirms `begin-game-boundary.png` now shows the first actual prologue frame with centered translated text `Eushully Presents...`; boundary SHA-256 `0D313712584023F3E6B13C67FCACECA9D900E7C8E142D63847D94BC9F458D951`, phase SHA-256 `2536308C05F2A38C23B16F5558549766415D0CA4DF4FE1B868B601311F5035A5`.

SC0000 `0x20A` batch passed both hidden modes on 2026-08-26. Automated input now presses once and releases on the next tick; host click buffering preserves the physical-down edge until the legacy 50 ms poll, so `Begin Game` no longer requires a hold. Preview composition caches immutable decoded AGF pixels, removing repeated decode growth across VM revisions. Authentic execution reaches `0x1FD @ 0x8138` after 8,891 instructions. Visual inspection confirms the ninja scene is intact. Boundary SHA-256 is `1C48ACA513227F57E69BA3FB62AC6A498305480D3D5D6EF37573C6710BC84C48`; phase SHA-256 is `6CB84353A0C2C576E55B64D8CD5D70AE668E344726533D5995443160BEA62E32`.

SC0000 normalized entity-presentation batch passed both hidden modes on 2026-08-26. Managed `0x1FD` preserves native XYZ-first evaluation, `/100.0` normalization, float-bit storage at entity record `+0x6C`, field `+0x68`, missing-record creation, and dirty marking. Authentic entity zero receives `(4.0,4.0,1.0)` and execution advances to `0x1FE @ 0x855C` after 9,076 instructions at call depth one. Automated input remains one press plus immediate release. Visual inspection confirms the honest boundary is a full-white transition frame and the title-backed phase overlay reports the new frontier. Boundary SHA-256 `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65`; phase SHA-256 `3F7F0DE1B2DCF475C6674505896EEDD5D31D87218ED9923092A144C4493D9DF8`.

SC0000 axis-angle presentation batch passed both hidden modes on 2026-08-26. Managed `0x1FE` preserves native axis/degrees-before-ID evaluation, record creation, exact raw fields, π/180 radians conversion, transform call state, and dirty marking. Four authentic calls end with entity-zero axis `(0,0,1)` and angle `-87°`. Route now reaches natural SC0000 exit `0x02 @ 0x18FC` after 21,721 instructions at call depth zero. Diagnostic overlay correctly shows `STOP: SCRIPT COMPLETED` and `EXIT`, while one-click Begin Game behavior remains intact. Boundary SHA-256 `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65`; phase SHA-256 `8FEA7935C17A02354BCF2D9947DAF51C1CACDAC2BD7BA40F5B56A3C1C7093555`.

SC0000 entity-auxiliary batch passed both hidden modes on 2026-08-21. Managed `0x242` ensures an entity and preserves existing state while writing native field `+0x2D0`; `0x243` implements exact transition-field reset and bit-2 guard branches. Authentic route executes one existing-entity auxiliary write, returns one call level, and advances to `0x21E @ 0x29F8`: 148 instructions, call depth one. Visual inspection confirms `Eushully Presents...` remains intact; boundary SHA-256 stays `0D313712584023F3E6B13C67FCACECA9D900E7C8E142D63847D94BC9F458D951`, phase SHA-256 `EEDC48A480C3A4A624DA222139FEE1331BA09F32514BCFDC90AA786B624FE1A7`.

SC0000 triple-entity-transform batch passed both hidden modes on 2026-08-21. Managed `0x21E/0x21F/0x220` preserves exact normalized/direct/degree-to-radian float inputs, active guards, offset-specific links, and dirty semantics. Authentic `0x21E` correctly skips mutation for existing inactive target and advances to `0x21B @ 0x82D20`: 155 instructions, call depth two. Visual inspection confirms `Eushully Presents...` remains intact; boundary SHA-256 stays `0D313712584023F3E6B13C67FCACECA9D900E7C8E142D63847D94BC9F458D951`, phase SHA-256 `313C4309A70F936394D89045C587BF47CBE22FC9425604E2C232B44F484AE826`.

SC0000 engine-boolean-gate batch passed explicit-data and automatic-discovery hidden modes on 2026-08-21. Managed `0x21B` models exact zero/nonzero normalization into offset-named global field `+0x9D73C`, progress three, and write counters; synthetic coverage includes negative and minimum signed values. Authentic execution writes literal one once and advances to `0x1C7 @ 0x82EB8`: 158 instructions, call depth two. Visual inspection confirms centered translated `Eushully Presents...` remains intact; boundary SHA-256 stays `0D313712584023F3E6B13C67FCACECA9D900E7C8E142D63847D94BC9F458D951`, phase SHA-256 `A680790B775712D2D1C6917000A37FD3958278F7CC560A9EC1516B70C1B906BB`.

SC0000 engine-status-query batch passed both hidden modes on 2026-08-21. Managed `0x1C7/0x1CC` writes proven control-bit/text-skip values through normal destinations while preserving source state; synthetic clear/set paths pass. Authentic control flags `0x408` and latch zero produce `0/0`, select a third `0x21C`, and advance to `0x224 @ 0x82F20`: 163 instructions, call depth two. Visual inspection confirms centered translated `Eushully Presents...` remains intact; boundary SHA-256 stays `0D313712584023F3E6B13C67FCACECA9D900E7C8E142D63847D94BC9F458D951`, phase SHA-256 `971039B2A29BE2E38A1DEFA979AED5F17C316967056E35986ED7CD16DD224839`.

SC0000 scene-object-registry batch passed explicit-data and automatic-discovery hidden modes on 2026-08-21. Managed `0x224` recursively clears an offset-qualified scene-manager registry, restores native sentinel invariants, and reports deterministic reset/cleanup counts; empty and multi-record synthetic cases pass. Authentic looping invokes the sole static site six times and advances to play-BGM `0x0BF @ 0x3418`: 722 instructions, call depth one. `begin-game-boundary.png` is now a full-white `1280x720` transition boundary, a valid later script state after the earlier prologue image; SHA-256 `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65`. The phase snapshot retains title art beneath the diagnostic overlay and hashes to `2C060C5365AFC0766C96BB55B83DF9DBFFFCCBABA627E615FC638F61C35C87C2`.

SC0000 BGM-playback batch passed both hidden modes on 2026-08-21. Managed `0x0BF` models ID/loop selection, matching-request backend reuse, pending-fade completion, and exact three-gate voice-fade volume policy. Synthetic branches pass. Authentic startup requests BGM ID five with loop mode one, starts backend once, and correctly skips conditional volume because native `KeepMusicVolume` defaults to zero. Execution reaches `0x1BC @ 0x83D7C`: 935 instructions, call depth four. Visual inspection confirms `begin-game-boundary.png` now shows the first world map; SHA-256 `AF1068319388783A00893D8916EFB391D22207501AF9F9C4CFC78EF7147408D1`. Phase SHA-256 is `CCE5309F42FEABE6CC8013B16704B195C56E50F1FA0440E9D73F677988555E4F`.

SC0000 voice/text-reset batch passed both hidden modes on 2026-08-21. Managed `0x1BC` preserves offset owner `+0x14908`, conditionally cleans generic channel 12, and always clears four proven transient fields; synthetic empty and occupied cases pass. Authentic route executes two reset sites with no live owner/cleanup and reaches `0x1BF @ 0x34D0`: 1,062 instructions, call depth one. Visual inspection confirms world map remains intact; boundary SHA-256 `AF1068319388783A00893D8916EFB391D22207501AF9F9C4CFC78EF7147408D1`, phase SHA-256 `07D72CED580FDD0D48EAE3593CAE53D7603185C36403AD8B7BA5DD7596A6AC2C`.

SC0000 voice-activity batch passed both hidden modes on 2026-08-21. Managed `0x1BF` reproduces native `+0x72098` high-bit whole-field clearing and low-bit-controlled `+0x72094` preserve/write behavior; four synthetic combinations pass. Authentic route executes one gate call and reaches `0x072 @ 0x3518`: 1,068 instructions, call depth one. Visual inspection confirms the world map remains intact. Boundary SHA-256 `AF1068319388783A00893D8916EFB391D22207501AF9F9C4CFC78EF7147408D1`; phase SHA-256 `69BB150B7D33F9E84AF2B8001EA05C111E780C0C439FE84628F3747E249D0CDF`.

SC0000 message-wait batch passed both hidden modes on 2026-08-21. Managed `0x072` covers normal message-window initialization, pending-playback completion, read-skip, forced-input, and automatic-message branches. Authentic route executes six waits and advances 462 instructions to `0x228 @ 0x3A40`: 1,530 instructions, call depth one. Visual inspection confirms world map remains intact. Boundary SHA-256 `AF1068319388783A00893D8916EFB391D22207501AF9F9C4CFC78EF7147408D1`; phase SHA-256 `B1B1EFB12E0EFE2C2935AE65E89B3EB5D8E1266F0844BF347B6B8925D0DF4AE6`.

SC0000 world-vector batch passed both hidden modes on 2026-08-21. Managed `0x228` models status/key/X/Y/Z roles, raw float output, and failure non-mutation. Authentic key zero succeeds with zero vector and execution advances 481 instructions to `0x196 @ 0x3F68`: 2,011 instructions, call depth one. Visual inspection confirms later authentic script phase is a full white transition frame, not rendering failure. Boundary SHA-256 `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65`; phase SHA-256 `59F001B77E17FDEA2C9B68AEEC47A0FBCB779D919CB6FB3A9898D0CDA9965349`.

SC0000 furigana batch passed both hidden modes on 2026-08-21. Managed `0x196` preserves structured mode/base/reading runs, native operand order, progress seven, and guarded missing-string behavior. Preview renders nonblank ruby readings smaller above base text; authentic first call is intentionally whitespace-only and therefore invisible. Execution advances 61 instructions to `0xC2 @ 0x40B8`: 2,072 instructions, call depth one. Visual inspection confirms valid white transition boundary and intact title-backed phase overlay. Boundary SHA-256 `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65`; phase SHA-256 `3E793EC8832BAEDFDF1A01F43399DDE9ED648D98656DAD768FD9124EA0DA4225`.

SC0000 BGM-volume-fade batch passed both hidden modes on 2026-08-21. Managed `0xC2` models target, signed duration normalization, fade step, control flag, and suppressed forced-completion route. Authentic `(0,2000)` schedules fade-to-zero over 20 ticks with step one, then execution advances five instructions to `0x1CF @ 0x413C`: 2,077 instructions, call depth one. Visual inspection confirms valid white transition boundary and intact title-backed phase overlay. Boundary SHA-256 `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65`; phase SHA-256 `B756724E2DCC8FE32F7061F2FF5A50BCE9EF220FC86E60DF941F57A3AB27E417`.

SC0000 voice-activity-source batch passed explicit-data and automatic-discovery hidden modes on 2026-08-21. Managed `0x1CF` writes its integer operand verbatim to native field `+0x72098`, records source-set calls, and leaves `0x1BF` gate behavior separate. Synthetic raw-value and malformed-arity cases pass. Authentic source zero advances execution by 2,146 instructions to `0x28 @ 0x51B0`: 4,223 instructions, call depth one. `begin-game-boundary.png` now shows a detailed shop/interior; boundary SHA-256 `1DBEB7F2AEFA81E85EEB662129AD9F86040DEE86ACA6F731EAD4A27310471E89`, phase SHA-256 `602335359FE05BD295111BCE9FCC6FE7EA178EE52F227FA26D6308162AF5C31C`.

SC0000 striped-image-transition batch passed both hidden modes on 2026-08-21. Managed `0x28` models direction validation, width/height strip divisibility, immediate suppressed path, helper failure, control bit `0x10`, and timer normalization. Authentic `(2,15,64,0)` creates twenty horizontal segments and advances execution to `0x1D2 @ 0x86208`: 4,525 instructions, call depth two. Visual inspection confirms detailed shop/interior remains intact; boundary SHA-256 `1DBEB7F2AEFA81E85EEB662129AD9F86040DEE86ACA6F731EAD4A27310471E89`, phase SHA-256 `8932A3ED1CC0971C930D6F7A7E4C5087406128FB00E9EE179F842BE9F64436D6`.

Real-window input/pacing regression passed 2026-08-26. `Run-Visible-TitleRoute.ps1` launches the non-headless player, uses Win32 cursor/down/up input, and captures dense window screenshots. Mouse confirm is delivered once on release with a clean physical edge and timer latch; no retry occurs. Normal play uses resumable 500-instruction slices, exposing SC0000 presentation frames that previously executed and returned to GAMESTART inside one Unity update. Captures visibly include `UNITECH.BIN`, `SC0000.BIN`, translated tooltips, and the content-bearing shop/interior before one scheduler return. Headless suite retains its deterministic large budget and passes unchanged.

Interactive message-wait regression passed 2026-08-27. Visible runtime stops at first ordinary SC0000 `0x072`, leaves world map and translated line stable, and consumes one fresh click as native message action `0x40`; GAMESTART dispatcher count stays one. Begin Game's trigger is flushed during root handoff and mouse release is armed/deduplicated, preventing stale first-line advancement. Non-headless automation captures identical first-line frames two seconds apart, then one changed second-line frame after one real click. Stable/advanced SHA-256: `F2245A635ABF2211A2590FFBA554E974B75763C13AABAA3596BF2EB47E52A20E`, `E2FAA4532E9C46BDBCF06F8637A8C286531C4C6947229D547C7DCF9D40059003`.

Gameplay message presentation passed 2026-08-27. Pure model maps pending VM text/style into normalized 1024×576 bottom-window geometry, config alpha, RGB text, padding, and acknowledgement marker. Unity scales it with the stage and renders it independently from hideable diagnostics. Real-window screenshots show intact world map plus gold translated text inside translucent bordered message backing; first frame remains byte-identical for two seconds and one click produces the second line. Hidden suite passes. Stable/advanced hashes: `B36BE8686F9764CFD12778B6E4D870249C147180E8408EC75B2C439983080F37`, `667CC0FCED15D079D9E06F79CE397289CC76CEFEF58FA0A74AA79427E0AEDF39`. Window geometry/backing is provisional pending exact native/resource evidence; VM-driven text and wait behavior are proven.

Dialogue-boundary investigation passed 2026-08-27. Automation can explore arbitrary message counts using real Win32 clicks and per-wait screenshots. Ordered block runs preserve split translated lines. Message 12 begins Wilfred's event CG (`0x72`); message 34 is first external spoken line and loads `CS005AAA.AGF` (`0x75`, `440x590`). The legacy preview used slot-9 writes as a speaker-name cue alongside quoted text sent to the current layout. The slot-9 operand is a runtime string pointer in SC0000. Preview now retains native backbuffer content while a smaller alpha-zero incoming visual is pending and does not overwrite that retained frame during transient no-source slices. Genuine white frames 7-11/18-23 remain white. Line-34 workshop frame is nonblank and stable for two seconds, SHA-256 `3B549DBC6A6374AEE2962688625D76232DE185513F335BCDC8EBFB2957EC3086`. Character transition/alpha progression remains next work.

Character-layer lifecycle passed 2026-08-27. Managed `0x202/0x203` presentation advances primary-to-secondary ARGB with native delay/duration fields and commits the endpoint; interactive transition timers block and clear their native control bit on completion. Smaller external overlays retain the uncleared workshop backbuffer throughout their fade. Hidden build/tests pass. Non-headless automation uses real Win32 clicks through message 34 and proves source `0x75` appears as Leguna without a second click: message 33→34 changes 26,202 sampled character-region pixels, while two settled line-34 screenshots are identical at SHA-256 `693DA8F982DCFF1EDEA5B8B5F9901A20AAFC9E0AE41455434197BB52647DA1EA`.

Portrait continuity passed 2026-08-27. Messages 34–36 retain open-eye Leguna source `0x75`; one click to message 37 replaces it with closed-eye source `0x76` on the same entity placement `(292,-14)`. Message 38 remains outdoors; message 39 intentionally loads workshop `0x38` while retaining portrait `0x76`. No white flash or accumulated portrait occurs. Native `0x223` eight-operand composition-record contract is implemented and synthetic-tested. Hidden suite passes.

Outdoor-background parity superseded the collapsed-layer assumption on 2026-08-27. SC0000 initializes per-entity resource slots through its subroutine at word `0x20EC7` and expects identity globals `0xFD43B..0xFD444 = 0..9`. Missing identity initialization forced every entity onto owner zero, letting Leguna replace `BG001A.AGF` (`0x51`) and reveal cached `BG002A.AGF`. First-scene entry now restores this native context. Exact foreground proof reaches message 37 with sources `[0x51,0x76]`, solid centered Leguna over the outdoor city, isolated Auto/Skip controls, and stable SHA-256 `D046D9EAD4579181EFB23D2D9624DAB8CDCF83693AED37106EE09058FB32149B`. Hidden suite passes with completed-scene instruction count `29,810`.

Second-character continuity passed 2026-08-27. Exact foreground frames pin messages 41/43/48/50 to workshop-plus-Leguna sources `[0x38,0x76/0x78/0x79/0x7A]`, then messages 51/54 to full-frame girl CG sources `[0x7B]` and `[0x7E]`. Every transition settles to two byte-identical captures; no stacking or drift remains. Narration no longer inherits a stale name. The legacy preview resolves names on observed SC0000 blocks with a slot-9 text run and clears the name for observed narration using only the current layout. Message-51 and message-54 hashes are `CBACE3F09EC99ADBA4C2D876D592B6930F23F19C0CA4548585975C72D2960DB0` and `A087A4FB0C09E2B6F3DFB9B29CA9AE9DC44AA1217C5EB826A051AC98CC9DB3B7`.

Girl exchange/departure passed 2026-08-27. Sources settle as `0x7E→0x80→0x82→0x7E→0x51`; message 68 restores outdoor city and removes girl CG. Speaker display now reads SC0000 scene ID global `0x306D` and dynamically extracts short names from `CNINIT.BIN`'s canonical consecutive-ID loop: `1=Wil`, `2=Yuela`, `5=Leguna`. The legacy preview uses writes to layout 9 as a cue for the observed spoken blocks. Narration using the current layout uses speaker ID `-1` and hides the nameplate. Exact real-window assertions cover names, narration suppression, source ownership, departure difference, stable hashes, one-click input, and Auto/Skip isolation through message 70.

Opening-flow parity update 2026-08-31 supersedes the earlier missing-intro note. Patched disclaimer, Eushully logo movie, opening movie, click bypass/skip, and title `BGM036.OGG` now run through VFS-backed pre-title flow; see `Doc/PreTitleParity.md`. Actual VFS-backed `SO001.AGF` pixels provide rounded VN textbox, nameplate, and five control buttons. Exact native font/raster metrics and complete control variants remain unresolved. TITLE buttons still require original hover-only highlight and script-owned activation parity; see `Doc/TitleOpcodeAudit.md`.

SRPG FIELD/SC2500 presentation update 2026-08-30. FIELD camera writes now drive world composition with native pivot/scale/translation, aligning the visible Wilfred cells to hit indices `22/23`. FIELD ownership survives the isolated scenario-layer handoff through its committed snapshot, centering Leguna instead of clipping her at the right edge. The exact foreground route loads message 142, advances without Skip, dismisses AIM, accepts the visible lower cell, and stops at SC2500 message 166 with the actual SO001 textbox/nameplate/five controls. Remaining defect: committed dungeon terrain appears as separated rectangular islands beneath the otherwise correct dialogue presentation.

SC2500 choice update 2026-08-30. Original `BUNKI.BIN` geometry and translated strings now render through exact archive `SO002.AGF` (`SYS4INI` ordinal `0x4540`), including silver corners/edges, magenta center, and blue hover. One real click selects either row. No-Skip foreground proof reaches distinct message-169 lines for tutorial and short branches. Terrain islands beneath choice remain tracked non-parity.
