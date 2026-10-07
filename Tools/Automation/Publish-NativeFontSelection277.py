from pathlib import Path
import hashlib, json

root = Path(__file__).resolve().parents[2]
base = root / 'Tools/Artifacts/CombatC3Animated'
report = json.loads((base/'NativeFontSelection277Unity/native-font-selection-vm-tests.json').read_text(encoding='utf-8-sig'))
raw = json.loads((base/'NativeFontSelection277Unity/native-raw-record-vm-tests.json').read_text(encoding='utf-8-sig'))
assert report['status'] == raw['status'] == 'PASS' and report['checks'] == 55 and raw['checks'] == 12421
body = '''### Current C3 canonical font-family selection277 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical1A5 now requires selection capability on same prepared font owner: progress3, string-read operand1, then2C080 worker callback. VM does not assign logical face before worker validates family; no legacy font fallback. Repeated/case/@/empty input reaches worker exactly, without claiming native acceptance of those synthetic inputs. Unprepared/fault/rebind/cross-owner behavior preserved; worker-owned partial changes retained on exception and active guard released. Actual2C080 raw font/rebuild/face-vector/error policy remains required.

Two .NET/current Unity PASS55 new opcode checks; rawVM12,421. Current bootstrap64/17,412bytes, aspect128/43,012bytes, catalog32/928families/33,668bytes, all1,728 effect cases/7,077,888 pixels, font/layout/GDI/finite/queue/composition/save203/prefix regressions PASS. Protected originals/saves/player/backend unchanged. Callback sequencing does not claim concrete selected-font producer/startup/GDI/vector/new-content save/factory/video/full gameplay60FPS acceptance.

Next: concrete global52080/52320 raw font transition and calibrated glyph/cache owner, sharing35598 and preserving native rebuild order/generations; actual native caller/catalog/default configuration then direct surface aspect baseline/advance. Direct surface35598=0 uses actual glyph advance in aspect1/2; ADV reference-cell layout is distinct. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped277 actualVM selection/.NET/current Unity/source/frame/save regressions. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontSelection277Acceptance.json.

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
for name, text in [('Doc/NativeOpcodeEvidence.md','1A5 canonical selection dispatch277 proved55 actualVM checks; raw12421;2C080 actual raw/rebuild/vector worker remains required. Existing458040/455010/423A50 catalog preparation273: exact callback filters/order/pitch byte, blocked/proportional/native IPA P special-name filtering, GGO required-glyph threshold, stock444 restore and exact first-index ANSI lookup ignoring one leading@. NativeFontAspect276Checked/Unity PASS32/928families/33668bytes/37394checks plus74 actualVM catalog checks; actual startup/state/aspect remains required.'),
                   ('Doc/ReadableBinReference.md','273 retained numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.')]:
    with (root/name).open('a',encoding='utf-8') as out:out.write('\n\n### Native family selection277 — 2026-10-07\n\n'+text+'\n')
paths=['Ported Game/Assets/Scripts/Sys4PreparedNativeFontAspect.cs','Ported Game/Assets/Editor/NativeFontAspectTests.cs','Tools/Native/FontAspectProbe/font_aspect_probe.cpp','Tools/Automation/Prepare-NativeFontAspect.py','Tools/Automation/Test-NativeFontAspect.ps1','Tools/Automation/Prepare-NativeFontAspectSession.py','Ported Game/Assets/Scripts/Sys4PreparedNativeFontBootstrap.cs','Ported Game/Assets/Editor/NativeFontBootstrapTests.cs','Tools/Native/FontBootstrapProbe/font_bootstrap_probe.cpp','Tools/Automation/Prepare-NativeFontBootstrap.py','Tools/Automation/Test-NativeFontBootstrap.ps1','Ported Game/Assets/Scripts/Sys4PreparedNativeFontCatalogCommands.cs','Tools/Automation/Test-NativeRecordReview.ps1','Tools/Automation/Test-UnityPreparedType0Queue.ps1','Ported Game/Assets/Scripts/Sys4PreparedNativeFontCatalog.cs','Ported Game/Assets/Editor/NativeFontCatalogTests.cs','Tools/Native/FontCatalogProbe/font_catalog_probe.cpp','Tools/Automation/Prepare-NativeFontCatalog.py','Tools/Automation/Test-NativeFontCatalog.ps1','Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeRecords.cs','Ported Game/Assets/Scripts/Sys4TextState.cs','Ported Game/Assets/Scripts/Sys4PreparedNativePlainText.cs','Ported Game/Assets/Editor/NativeConfiguredViewVmTests.RawRecords.cs','Ported Game/Assets/Editor/PreparedRecordRasterTests.cs','Tools/Probes/CombatBoundaryProbe/NativeRecordMatrixReview.cs']
data=dict(status='SCOPED_PASS_C3_OPEN',phase=277,productionFactoryInstalled=False,nativeVideoAccepted=False,fullGameplay60FpsAccepted=False,newProducerSaveAccepted=False,mandatoryUserTestReady=False,actualRawFontRebuildImplemented=False,actualGdiRebuildPreparationImplemented=True,actualCatalogPreparationImplemented=True,actualCatalogStartupImplemented=False,actualCatalogCommandIntegrationImplemented=True,actualPreRebuildRawBootstrapImplemented=True,actualAspectHelperPreparationImplemented=True,actualFontSelectionDispatchImplemented=True,actualFontSelectionProducerImplemented=False,activeFontCommandIntegrationImplemented=False,report=report,raw=raw,
          managed='NativeFontSelection277Records', records='NativeFontSelection277Records',physical='NativeFontSelection277Unity',unity='NativeFontSelection277Unity',sources=[dict(path=p,sha256=hashlib.sha256((root/p).read_bytes()).hexdigest().upper()) for p in paths])
(base/'NativeFontSelection277Acceptance.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
print('Published277 scoped PASS; C3 OPEN; C4 gated.')
