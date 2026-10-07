from pathlib import Path
import hashlib, json

root = Path(__file__).resolve().parents[2]
base = root / 'Tools/Artifacts/CombatC3Animated'
report = json.loads((base/'NativeFontRebuild272UnityFixed/native-font-rebuild-tests.json').read_text(encoding='utf-8-sig'))
raw = json.loads((base/'NativeFontRebuild272UnityFixed/native-raw-record-vm-tests.json').read_text(encoding='utf-8-sig'))
assert report['status'] == raw['status'] == 'PASS' and report['checks'] == 43585 and raw['checks'] == 12292
body = '''### Current C3 native selected-font GDI ownership272 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered bounded44FE00/52320 GDI preparation now preserves preceding primary/rotated/reference/scaled owners, reference query/restoration, old rotated deletion followed by failed old/null selection, unselected new rotated creation, and final current/scaled replacement. Native rotated metrics query describes stock font when old rotated exists, otherwise preceding selected primary/stock; it does not describe the newly created rotated font. Stock444 owner retained. Immutable result stores exact seven56-byte diagnostic/selected metric packets, reference GGO20 and eight normalized ownership/return observations; no physical HANDLE value comparison. GDI preparation only, temporary DPI-unaware thread context/restored caller, no global/window change. Actual active font-command state integration, defaults/catalog/aspect/failure/save policy remain subsequent gates.

Owned x86 two identical repeats/two .NET/current Unity PASS96 owner/profile combinations/42,628 exact bytes/43,585 checks; verified271 next raw profiles and every metric/geometry/selection byte.3,648 GDI calls confined to preparation.128 warm reads Unity p950.0003ms/max0.0021ms; zero active GDI/allocation. Fresh owned x86 per Unity session verifies all semantic bytes against immutable accepted captures; only tmDigitizedAspectX/Y device metadata may change, and current raw packets compare exactly. Existing1,728 physical effect cases/7,077,888 source pixels/complete frames, rawVM12,292, numeric/rawfont/finite/queue/composition/save203/prefix regressions pass. First Unity run failed asset import because two new GUIDs had33 characters; fixed32-character GUIDs, failed evidence retained. Protected originals/saves/player/backend unchanged. No new-producer save/factory/video/full gameplay60FPS acceptance.

Next: actual font-command/prepared selected-font state integration and native bootstrap/catalog/aspect1/2; movie/source-copy and authentic prefix. New native catalog evidence458040/455010 and constructor588D0 retained for next review. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped272 native GDI ownership/x86/.NET/current Unity/source/frame/save regressions. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontRebuild272Acceptance.json.

'''
label = 'Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. '
docs = ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md',
        'Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']
for name in docs:
    p=root/name
    first, rest=p.read_text(encoding='utf-8').replace('### Current C3 ','### Historical C3 ').replace(label,'').split('\n',1)
    p.write_text(first+'\n\n'+body+rest.lstrip('\n'),encoding='utf-8')
for name in ['Doc/CombatNativeRecordMatrices.md','Doc/CombatNativeMovieManager.md']:
    p=root/name
    old=p.read_text(encoding='utf-8').replace('### Current C3 ','### Historical C3 ').replace(label,'')
    p.write_text(old.rstrip()+'\n\n'+body,encoding='utf-8')
for name, text in [('Doc/NativeOpcodeEvidence.md','Native44FE00/52320 selected-font GDI ownership272: original reference/current restoration and rotated metric query before selecting new font. Old rotated absent retains current primary/stock; old rotated present restores stock444 before deletion and failed old-handle selection. Current/rotated/reference/scaled retirement and final current selection copied exactly. Owned x86/.NET/current Unity PASS96/42628bytes/43585checks. Active command integration remains gated.'),
                   ('Doc/ReadableBinReference.md','272 retained numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.')]:
    with (root/name).open('a',encoding='utf-8') as out:out.write('\n\n### Native font ownership272 — 2026-10-07\n\n'+text+'\n')
paths=['Ported Game/Assets/Scripts/Sys4PreparedNativeFontRebuild.cs','Ported Game/Assets/Editor/NativeFontRebuildTests.cs','Tools/Native/FontRebuildProbe/font_rebuild_probe.cpp','Tools/Automation/Prepare-NativeFontRebuild.py','Tools/Automation/Test-NativeFontRebuild.ps1','Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeRecords.cs','Ported Game/Assets/Scripts/Sys4TextState.cs','Ported Game/Assets/Scripts/Sys4PreparedNativePlainText.cs','Ported Game/Assets/Editor/NativeConfiguredViewVmTests.RawRecords.cs','Ported Game/Assets/Editor/PreparedRecordRasterTests.cs','Tools/Probes/CombatBoundaryProbe/NativeRecordMatrixReview.cs']
data=dict(status='SCOPED_PASS_C3_OPEN',phase=272,productionFactoryInstalled=False,nativeVideoAccepted=False,fullGameplay60FpsAccepted=False,newProducerSaveAccepted=False,mandatoryUserTestReady=False,actualRawFontRebuildImplemented=False,actualGdiRebuildPreparationImplemented=True,activeFontCommandIntegrationImplemented=False,report=report,raw=raw,
          managed='NativeFontRebuild272Checked',physical='NativeFontRebuild272UnityFixed',unity='NativeFontRebuild272UnityFixed',sources=[dict(path=p,sha256=hashlib.sha256((root/p).read_bytes()).hexdigest().upper()) for p in paths])
(base/'NativeFontRebuild272Acceptance.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
print('Published272 scoped PASS; C3 OPEN; C4 gated.')
