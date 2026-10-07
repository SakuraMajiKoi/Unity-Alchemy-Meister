from pathlib import Path
import hashlib, json

root = Path(__file__).resolve().parents[2]
base = root / 'Tools/Artifacts/CombatC3Animated'
report = json.loads((base/'NativeFontAspect276Unity/native-font-aspect-tests.json').read_text(encoding='utf-8-sig'))
raw = json.loads((base/'NativeFontAspect276Unity/native-raw-record-vm-tests.json').read_text(encoding='utf-8-sig'))
assert report['status'] == raw['status'] == 'PASS' and report['checks'] == 43619 and raw['checks'] == 12366
body = '''### Current C3 native aspect font helpers276 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered51340/51910/4FF60 bounded preparation preserves native mode1 reference/selected-family TM/GGO, pitch/IPA P exceptions, ASCII/fullwidth width calibration and PC24 arithmetic. Mode2 absent/fixed-family fallback writes positive half width while retaining height/output geometry and calls no GDI. Mode2 tall branch uses global requested313D4, updates31424 and optional geometry; short branch preserves geometry. Mode1 fallback copies original geometry before optional ASCII calibration. Explicit captured catalog flags/prior geometry/reference bbox required. Missing mode1 ASCII family reaches fatal vector policy; zero denominator/unbounded/unknown failures remain gates. Temporary font/DC ownership and caller DPI restored. Actual catalog/font/glyph cache/live producer integration remains required.

Two owned x86 PC24 repeats/two .NET/current Unity PASS128 cases/43,012 exact raw/GDI/geometry/branch bytes/43,619 checks. Branch counts48 fallback/6 short/10 tall/32 proportional/32 fixed.1,713 GDI calls confined to preparation;128 warm reads zero allocation/active GDI. Current Unity timings in acceptance. First test caught missing short branch; known MS Gothic cases added and failed evidence retained. Fresh owned Unity captures preserve all semantic bytes; only TM digitized aspect device metadata may differ. All1,728 effect cases/7,077,888 pixels, rawVM12,366/font/bootstrap/layout/GDI/finite/queue/composition/save203/prefix regressions PASS. Protected originals/saves/player/backend unchanged. No actual startup/selected-font producer/new-content save/factory/video/full gameplay60FPS acceptance.

Next: native51B70 calibrated per-glyph cache/selected-font ownership and mode1 draw baseline/advance, concrete catalog/default/bootstrap integration; movie/source-copy and authentic prefix. Native renderer calibrates ASCII only when31478=0/nonzero313D0, uses reference ascent for mode1 and authored reference advances; do not substitute unchanged mode0 packets. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped276 native aspect helper/x86/.NET/current Unity/source/frame/save regressions. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontAspect276Acceptance.json.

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
for name, text in [('Doc/NativeOpcodeEvidence.md','51340/51910/4FF60 aspect preparation276 additionally proved128/43012bytes/43619checks against owned x86 PC24; captured catalog flags, no live glyph cache claim. Existing458040/455010/423A50 catalog preparation273: exact callback filters/order/pitch byte, blocked/proportional/native IPA P special-name filtering, GGO required-glyph threshold, stock444 restore and exact first-index ANSI lookup ignoring one leading@. NativeFontAspect276Checked/Unity PASS32/928families/33668bytes/37394checks plus74 actualVM catalog checks; actual startup/state/aspect remains required.'),
                   ('Doc/ReadableBinReference.md','273 retained numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.')]:
    with (root/name).open('a',encoding='utf-8') as out:out.write('\n\n### Native aspect helpers276 — 2026-10-07\n\n'+text+'\n')
paths=['Ported Game/Assets/Scripts/Sys4PreparedNativeFontAspect.cs','Ported Game/Assets/Editor/NativeFontAspectTests.cs','Tools/Native/FontAspectProbe/font_aspect_probe.cpp','Tools/Automation/Prepare-NativeFontAspect.py','Tools/Automation/Test-NativeFontAspect.ps1','Tools/Automation/Prepare-NativeFontAspectSession.py','Ported Game/Assets/Scripts/Sys4PreparedNativeFontBootstrap.cs','Ported Game/Assets/Editor/NativeFontBootstrapTests.cs','Tools/Native/FontBootstrapProbe/font_bootstrap_probe.cpp','Tools/Automation/Prepare-NativeFontBootstrap.py','Tools/Automation/Test-NativeFontBootstrap.ps1','Ported Game/Assets/Scripts/Sys4PreparedNativeFontCatalogCommands.cs','Tools/Automation/Test-NativeRecordReview.ps1','Tools/Automation/Test-UnityPreparedType0Queue.ps1','Ported Game/Assets/Scripts/Sys4PreparedNativeFontCatalog.cs','Ported Game/Assets/Editor/NativeFontCatalogTests.cs','Tools/Native/FontCatalogProbe/font_catalog_probe.cpp','Tools/Automation/Prepare-NativeFontCatalog.py','Tools/Automation/Test-NativeFontCatalog.ps1','Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeRecords.cs','Ported Game/Assets/Scripts/Sys4TextState.cs','Ported Game/Assets/Scripts/Sys4PreparedNativePlainText.cs','Ported Game/Assets/Editor/NativeConfiguredViewVmTests.RawRecords.cs','Ported Game/Assets/Editor/PreparedRecordRasterTests.cs','Tools/Probes/CombatBoundaryProbe/NativeRecordMatrixReview.cs']
data=dict(status='SCOPED_PASS_C3_OPEN',phase=276,productionFactoryInstalled=False,nativeVideoAccepted=False,fullGameplay60FpsAccepted=False,newProducerSaveAccepted=False,mandatoryUserTestReady=False,actualRawFontRebuildImplemented=False,actualGdiRebuildPreparationImplemented=True,actualCatalogPreparationImplemented=True,actualCatalogStartupImplemented=False,actualCatalogCommandIntegrationImplemented=True,actualPreRebuildRawBootstrapImplemented=True,actualAspectHelperPreparationImplemented=True,activeFontCommandIntegrationImplemented=False,report=report,raw=raw,
          managed='NativeFontAspect276Checked2', records='NativeFontCatalogCommands274Records3',physical='NativeFontAspect276Unity',unity='NativeFontAspect276Unity',sources=[dict(path=p,sha256=hashlib.sha256((root/p).read_bytes()).hexdigest().upper()) for p in paths])
(base/'NativeFontAspect276Acceptance.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
print('Published276 scoped PASS; C3 OPEN; C4 gated.')
