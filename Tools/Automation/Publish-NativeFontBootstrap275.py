from pathlib import Path
import hashlib, json

root = Path(__file__).resolve().parents[2]
base = root / 'Tools/Artifacts/CombatC3Animated'
report = json.loads((base/'NativeFontBootstrap275Unity/native-font-bootstrap-tests.json').read_text(encoding='utf-8-sig'))
raw = json.loads((base/'NativeFontBootstrap275Unity/native-raw-record-vm-tests.json').read_text(encoding='utf-8-sig'))
assert report['status'] == raw['status'] == 'PASS' and report['checks'] == 18116 and raw['checks'] == 12366
body = '''### Current C3 native raw font bootstrap275 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered58C10 pre-52320 boundary prepares exact primary/secondary/rotated-primary/rotated-secondary60-byte records and eight font/effect/aspect scalars. Primary-24/-12 and secondary-8/-4; both rotated angles2700. Only primary rotated face gets@; secondary rotated retains ordinary native MS Gothic face. Native copy/CRT string writes preserve bytes beyond NUL. Explicit prior record and bounded nonempty ANSI face required; unknown oversized/empty error policy gates. Pointer bindings/string vectors/GDI/whole startup side effects remain separate recovery.

Independent Python/native metadata, two owned x86 CRT repetitions/two .NET/current Unity PASS64 cases/17,412 exact bytes/18,116 checks.128 warm record reads zero allocation/GDI; timings in acceptance. Current catalog commands74/rawVM12,366; all1,728 effect cases/7,077,888 pixels, font/layout/GDI/finite/queue/composition/save203/prefix regressions PASS. Protected originals/saves/player/backend unchanged. No actual startup/selected-font producer/new-content save/factory/video/full gameplay60FPS acceptance.

Next: selected-font/aspect1/2 helper ownership and prepared glyph/cache integration, actual caller/catalog configuration; movie/source-copy and authentic prefix. Native51340/51910/51B70/52080/4FF60 read-only evidence retained; never assume aspect1 means unchanged mode0 glyphs. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped275 native raw bootstrap/x86/Python/.NET/current Unity/source/frame/save regressions. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontBootstrap275Acceptance.json.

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
for name, text in [('Doc/NativeOpcodeEvidence.md','Raw58C10 pre-rebuild bootstrap275 additionally proved64/17412bytes/18116checks against owned CRT/Python. Existing458040/455010/423A50 catalog preparation273: exact callback filters/order/pitch byte, blocked/proportional/native IPA P special-name filtering, GGO required-glyph threshold, stock444 restore and exact first-index ANSI lookup ignoring one leading@. NativeFontBootstrap275Checked/Unity PASS32/928families/33668bytes/37394checks plus74 actualVM catalog checks; actual startup/state/aspect remains required.'),
                   ('Doc/ReadableBinReference.md','273 retained numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.')]:
    with (root/name).open('a',encoding='utf-8') as out:out.write('\n\n### Native raw font bootstrap275 — 2026-10-07\n\n'+text+'\n')
paths=['Ported Game/Assets/Scripts/Sys4PreparedNativeFontBootstrap.cs','Ported Game/Assets/Editor/NativeFontBootstrapTests.cs','Tools/Native/FontBootstrapProbe/font_bootstrap_probe.cpp','Tools/Automation/Prepare-NativeFontBootstrap.py','Tools/Automation/Test-NativeFontBootstrap.ps1','Ported Game/Assets/Scripts/Sys4PreparedNativeFontCatalogCommands.cs','Tools/Automation/Test-NativeRecordReview.ps1','Tools/Automation/Test-UnityPreparedType0Queue.ps1','Ported Game/Assets/Scripts/Sys4PreparedNativeFontCatalog.cs','Ported Game/Assets/Editor/NativeFontCatalogTests.cs','Tools/Native/FontCatalogProbe/font_catalog_probe.cpp','Tools/Automation/Prepare-NativeFontCatalog.py','Tools/Automation/Test-NativeFontCatalog.ps1','Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeRecords.cs','Ported Game/Assets/Scripts/Sys4TextState.cs','Ported Game/Assets/Scripts/Sys4PreparedNativePlainText.cs','Ported Game/Assets/Editor/NativeConfiguredViewVmTests.RawRecords.cs','Ported Game/Assets/Editor/PreparedRecordRasterTests.cs','Tools/Probes/CombatBoundaryProbe/NativeRecordMatrixReview.cs']
data=dict(status='SCOPED_PASS_C3_OPEN',phase=275,productionFactoryInstalled=False,nativeVideoAccepted=False,fullGameplay60FpsAccepted=False,newProducerSaveAccepted=False,mandatoryUserTestReady=False,actualRawFontRebuildImplemented=False,actualGdiRebuildPreparationImplemented=True,actualCatalogPreparationImplemented=True,actualCatalogStartupImplemented=False,actualCatalogCommandIntegrationImplemented=True,actualPreRebuildRawBootstrapImplemented=True,activeFontCommandIntegrationImplemented=False,report=report,raw=raw,
          managed='NativeFontBootstrap275Checked', records='NativeFontCatalogCommands274Records3',physical='NativeFontBootstrap275Unity',unity='NativeFontBootstrap275Unity',sources=[dict(path=p,sha256=hashlib.sha256((root/p).read_bytes()).hexdigest().upper()) for p in paths])
(base/'NativeFontBootstrap275Acceptance.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
print('Published275 scoped PASS; C3 OPEN; C4 gated.')
