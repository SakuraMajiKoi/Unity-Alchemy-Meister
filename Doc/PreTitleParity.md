# Pre-title startup parity

Status: implemented and automatically proven 2026-08-31. Full title-screen parity remains open.

User manually confirmed corrected `BGM036.OGG` title track on 2026-08-31.

## Oracle contract

- Cold launch first presents translated patched `SO006.AGF`, silently. No original setting changes pre-title behavior.
- Natural route: wait 4500 ms, transition for 500 ms, play `LOGO.MPG` with its embedded audio, then play `OP.MPG` with its embedded music, then enter title.
- Disclaimer click route: once the disclaimer is presented, a click uses the startup transition and goes directly to `OP.MPG`, bypassing the logo.
- Opening click route: a click while the opening movie is visible skips to title.
- Title starts its own BGM.

User screenshots establish the disclaimer, later logo, opening first-frame, and title visual checkpoints. `LOGO.BIN` supplies disclaimer ordinal `0x452E`, 4500 (`0x1194`) wait, 500 (`0x1F4`) transition, and movie ordinal `0x4432` (`LOGO.MPG`). `OP.BIN` supplies movie ordinal `0x4533` (`OP.MPG`). Patched `TITLE.BIN` calls opcode `0xB9` with operand `0x24`: hexadecimal 36, therefore logical `BGM036.OGG`. It must not be passed to numeric VFS resolution: numeric ordinal `0x24` is `BGM037.OGG`, which the user identified as the wrong/world-map track.

## Runtime contract

- `PreTitleFlow` owns deterministic states and click rules; test-only `--title-test` bypass preserves the older deep regression harness.
- `TitleScreen` resolves disclaimer, scripts, movies, and title BGM through the shared priority VFS. Patch sources therefore override original entries for every resource class.
- VFS precedence is `Mods/<id>` → `Remaster/<id>` → `Original Game/patch/<id>` → `Original Game/<id>` → legacy archive entry (no `*.aroduc` tier since 670; see [VfsAndPrologue](VfsAndPrologue.md)).
- `VfsMediaCache` materializes only the selected VFS movie entry into `Ported Game/Cache/Media/`, names it by SHA-256, never writes source data, and reuses an identical cached payload.
- Unity's own splash is disabled so the disclaimer is the first game frame. The development-build watermark is test-build instrumentation, not authored content.
- BGM uses track-number resolution (`BGM{decimal:D3}.OGG`). Voice and SFX continue to use SYS4INI numeric ordinals, as independently proven by authentic calls.

## Proof

Build with exact project editor:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.5.8f1\Editor\Unity.exe' -batchmode -nographics -quit -projectPath 'Ported Game' -executeMethod Kamidori.Editor.BuildAutomation.BuildWindowsTitleSlice -logFile 'Ported Game\TestArtifacts\pretitle-build-final.log'
```

Headless logic/regression proof:

```powershell
& 'Tools\Automation\Run-TitleTest.ps1' -Player 'Ported Game\Build\KamidoriPort.exe' -GameData 'Ported Game\Original Game' -Artifacts 'Ported Game\TestArtifacts\pretitle-headless-final'
```

Foreground proof (real window ownership, physical clicks, CopyFromScreen screenshots, player logs):

```powershell
& 'Tools\Automation\Run-Visible-PreTitle.ps1' -Player 'Ported Game\Build\KamidoriPort.exe' -Artifacts 'Ported Game\TestArtifacts\visible-pretitle-final2'
```

The foreground test proves natural logo arrival, disclaimer-click logo bypass, opening-click title arrival, one embedded audio track in each movie, and active decoded `BGM036.OGG` at title. Retained evidence is under `Ported Game/TestArtifacts/visible-pretitle-final2/`.

## Open parity boundaries

- Foreground visuals use the original authored resources and match supplied checkpoints. Exact original-engine transition curve/frame timing still needs a timed original capture before claiming sub-frame equality.
- Windows reports the authored MPEG first decodable frame at a nonzero timestamp; current captured output matches the supplied opening checkpoint, but decoder timing/color warnings remain recorded in player logs.
- Title is reached with the corrected track, but hover-only button behavior, debug labels, precise title input/sound/transition contract, and full `TITLE.BIN` ownership remain PP1 work.
