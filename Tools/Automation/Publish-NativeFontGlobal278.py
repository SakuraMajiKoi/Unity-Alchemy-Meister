from pathlib import Path
import hashlib, json

root = Path(__file__).resolve().parents[2]
base = root / 'Tools/Artifacts/CombatC3Animated'
report = json.loads((base/'NativeFontGlobal278Unity/native-font-global-tests.json').read_text(encoding='utf-8-sig'))
raw = json.loads((base/'NativeFontGlobal278Unity/native-raw-record-vm-tests.json').read_text(encoding='utf-8-sig'))
assert report['status'] == raw['status'] == 'PASS' and report['checks'] == 50978 and raw['checks'] == 12421
body = '''### Current C3 native global font calibration278 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered52080 setup wrapper always queries4FF60 MS Gothic reference, then displayAspectMode0 bypasses calibration for absent/fixed non-IPA family: current height/2 width, newly measured reference GM. Other paths delegate51340/51910 for8C83, then copy only adjusted height/width into supplied record, preserving all styles/face/tails. Mode2 fixed/short helpers preserve caller geometry. Explicit global/local size, captured catalog flags and caller bbox retained. Actual native catalog/default/bootstrap/full52320/scaled transitions/live glyph-cache producer remain required.

Two owned x86 PC24 repeats/two .NET/current Unity PASS128 cases/43,012 exact raw/reference/GDI/calibration bytes/50,978 checks;32 per-glyph fallback/6 short/10 tall/32 proportional/16 fixed/32 global bypass.2,790 GDI calls confined to preparation;128 warm reads zero allocation/active GDI. Current Unity timings in acceptance. Fresh owned Unity captures preserve all semantic bytes; only TM digitized aspect device metadata may differ. Existing bootstrap/aspect/catalog/selection/rawVM12,421/all1,728 effects7,077,888 pixels/font/layout/GDI/finite/queue/composition/save203/prefix PASS. Protected originals/saves/player/backend unchanged. No new-producer save/factory/video/full gameplay60FPS acceptance.

Next: full primary/scaled/rotated52320 profile transition and same prepared native font/glyph owner, concrete native catalog/default/bootstrap caller; direct surface aspect baseline/advance. Native original saved settings copy identifies known MS Mincho family, AspectMode0/UseAntiFont1/AntiFontLevel0; snapshot is reference evidence, not assumed current live preferences. Native415A20 reads set:UseProportionalFont and message:Font; preserve actual configuration source/ownership. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped278 native global calibration/x86/.NET/current Unity/source/frame/save regressions. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontGlobal278Acceptance.json.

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
for name, text in [('Doc/NativeOpcodeEvidence.md','52080 global calibration278 proved128/43012bytes/50978checks against owned x86 PC24. Whole52320/real startup/catalog/font/glyph producer remains required. Existing458040/455010/423A50 catalog preparation273: exact callback filters/order/pitch byte, blocked/proportional/native IPA P special-name filtering, GGO required-glyph threshold, stock444 restore and exact first-index ANSI lookup ignoring one leading@. NativeFontAspect276Checked/Unity PASS32/928families/33668bytes/37394checks plus74 actualVM catalog checks; actual startup/state/aspect remains required.'),
                   ('Doc/ReadableBinReference.md','273 retained numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.')]:
    with (root/name).open('a',encoding='utf-8') as out:out.write('\n\n### Native global calibration278 — 2026-10-07\n\n'+text+'\n')
paths=['Ported Game/Assets/Scripts/Sys4PreparedNativeGlobalFont.cs','Ported Game/Assets/Editor/NativeFontGlobalTests.cs','Tools/Native/FontGlobalProbe/font_global_probe.cpp','Tools/Automation/Prepare-NativeFontGlobal.py','Tools/Automation/Test-NativeFontGlobal.ps1','Tools/Automation/Prepare-NativeFontGlobalSession.py','Ported Game/Assets/Scripts/Sys4PreparedNativeFontAspect.cs','Ported Game/Assets/Editor/NativeFontAspectTests.cs','Tools/Native/FontAspectProbe/font_aspect_probe.cpp','Tools/Automation/Prepare-NativeFontAspect.py','Tools/Automation/Test-NativeFontAspect.ps1','Tools/Automation/Prepare-NativeFontAspectSession.py','Ported Game/Assets/Scripts/Sys4PreparedNativeFontBootstrap.cs','Ported Game/Assets/Editor/NativeFontBootstrapTests.cs','Tools/Native/FontBootstrapProbe/font_bootstrap_probe.cpp','Tools/Automation/Prepare-NativeFontBootstrap.py','Tools/Automation/Test-NativeFontBootstrap.ps1','Ported Game/Assets/Scripts/Sys4PreparedNativeFontCatalogCommands.cs','Tools/Automation/Test-NativeRecordReview.ps1','Tools/Automation/Test-UnityPreparedType0Queue.ps1','Ported Game/Assets/Scripts/Sys4PreparedNativeFontCatalog.cs','Ported Game/Assets/Editor/NativeFontCatalogTests.cs','Tools/Native/FontCatalogProbe/font_catalog_probe.cpp','Tools/Automation/Prepare-NativeFontCatalog.py','Tools/Automation/Test-NativeFontCatalog.ps1','Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeRecords.cs','Ported Game/Assets/Scripts/Sys4TextState.cs','Ported Game/Assets/Scripts/Sys4PreparedNativePlainText.cs','Ported Game/Assets/Editor/NativeConfiguredViewVmTests.RawRecords.cs','Ported Game/Assets/Editor/PreparedRecordRasterTests.cs','Tools/Probes/CombatBoundaryProbe/NativeRecordMatrixReview.cs']
data=dict(status='SCOPED_PASS_C3_OPEN',phase=278,productionFactoryInstalled=False,nativeVideoAccepted=False,fullGameplay60FpsAccepted=False,newProducerSaveAccepted=False,mandatoryUserTestReady=False,actualRawFontRebuildImplemented=False,actualGdiRebuildPreparationImplemented=True,actualCatalogPreparationImplemented=True,actualCatalogStartupImplemented=False,actualCatalogCommandIntegrationImplemented=True,actualPreRebuildRawBootstrapImplemented=True,actualAspectHelperPreparationImplemented=True,actualFontSelectionDispatchImplemented=True,actualFontSelectionProducerImplemented=False,actualGlobalCalibrationPreparationImplemented=True,activeFontCommandIntegrationImplemented=False,report=report,raw=raw,
          managed='NativeFontGlobal278Checked', records='NativeFontSelection277Records',physical='NativeFontGlobal278Unity',unity='NativeFontGlobal278Unity',sources=[dict(path=p,sha256=hashlib.sha256((root/p).read_bytes()).hexdigest().upper()) for p in paths])
(base/'NativeFontGlobal278Acceptance.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
print('Published278 scoped PASS; C3 OPEN; C4 gated.')
