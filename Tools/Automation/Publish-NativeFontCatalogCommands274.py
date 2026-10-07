from pathlib import Path
import hashlib, json

root = Path(__file__).resolve().parents[2]
base = root / 'Tools/Artifacts/CombatC3Animated'
report = json.loads((base/'NativeFontCatalogCommands274Unity/native-font-catalog-tests.json').read_text(encoding='utf-8-sig'))
raw = json.loads((base/'NativeFontCatalogCommands274Unity/native-raw-record-vm-tests.json').read_text(encoding='utf-8-sig'))
assert report['status'] == raw['status'] == 'PASS' and report['checks'] == 37394 and raw['checks'] == 12366
body = '''### Current C3 canonical native font catalog commands274 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical2DC/2DD/2DE now use same-VM/source-table prepared catalog owner. Native progress3/5, count empty-minus1, index-read/name-copy-before-destination and query-read/lookup-before-destination ordering retained. Missing prepared query gates before destination; callback exceptions release ownership guards. No legacy case-insensitive fallback. Concrete273 adapter retains lossless CP932 names, first matching duplicate and exactly one leading@; query encoding occurs only during preparation. Foreign/rebinding/reentrant workers rejected. Actual startup configuration/default selected-font/aspect/save integration remains open.

Two .NET/current Unity PASS74 new three-opcode checks; raw VM12,366. Concrete adapter plus owned x86 repeated catalog PASS32 configurations/928 ordered families/33,668 bytes/37,394 checks.128 warm catalog+adapter calls allocate zero/call no GDI; current Unity timings recorded in acceptance. Effective SYSTEM4/CHECKCONFIG/SELFONT numeric font sites match immutable Readable BIN revisions; census uses complete opcode ledger rather than incomplete runtime parser. Initial census/compile failures retained. All1,728 effect cases/7,077,888 pixels, font/layout/GDI/finite/queue/composition/save203/prefix regressions PASS. Protected originals/saves/player/backend unchanged. No authentic startup/font producer/prefix/new-content save/factory/video/full gameplay60FPS acceptance.

Next: native bootstrap/default raw font state, actual caller/catalog configuration and aspect1/2; movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain. Historical workspace test labels explicitly demoted; current-only handoff rule retained.

Agent test: PASS scoped274 VM/native catalog adapter/x86/.NET/current Unity/source/frame/save regressions. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontCatalogCommands274Acceptance.json.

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
for name, text in [('Doc/NativeOpcodeEvidence.md','Native458040/455010/423A50 catalog preparation273: exact callback filters/order/pitch byte, blocked/proportional/native IPA P special-name filtering, GGO required-glyph threshold, stock444 restore and exact first-index ANSI lookup ignoring one leading@. NativeFontCatalogCommands274Checked/Unity PASS32/928families/33668bytes/37394checks plus74 actualVM catalog checks; actual startup/state/aspect remains required.'),
                   ('Doc/ReadableBinReference.md','273 retained numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.')]:
    with (root/name).open('a',encoding='utf-8') as out:out.write('\n\n### Native font catalog commands274 — 2026-10-07\n\n'+text+'\n')
paths=['Ported Game/Assets/Scripts/Sys4PreparedNativeFontCatalogCommands.cs','Tools/Automation/Test-NativeRecordReview.ps1','Tools/Automation/Test-UnityPreparedType0Queue.ps1','Ported Game/Assets/Scripts/Sys4PreparedNativeFontCatalog.cs','Ported Game/Assets/Editor/NativeFontCatalogTests.cs','Tools/Native/FontCatalogProbe/font_catalog_probe.cpp','Tools/Automation/Prepare-NativeFontCatalog.py','Tools/Automation/Test-NativeFontCatalog.ps1','Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeRecords.cs','Ported Game/Assets/Scripts/Sys4TextState.cs','Ported Game/Assets/Scripts/Sys4PreparedNativePlainText.cs','Ported Game/Assets/Editor/NativeConfiguredViewVmTests.RawRecords.cs','Ported Game/Assets/Editor/PreparedRecordRasterTests.cs','Tools/Probes/CombatBoundaryProbe/NativeRecordMatrixReview.cs']
data=dict(status='SCOPED_PASS_C3_OPEN',phase=274,productionFactoryInstalled=False,nativeVideoAccepted=False,fullGameplay60FpsAccepted=False,newProducerSaveAccepted=False,mandatoryUserTestReady=False,actualRawFontRebuildImplemented=False,actualGdiRebuildPreparationImplemented=True,actualCatalogPreparationImplemented=True,actualCatalogStartupImplemented=False,actualCatalogCommandIntegrationImplemented=True,activeFontCommandIntegrationImplemented=False,report=report,raw=raw,
          managed='NativeFontCatalogCommands274Adapter', records='NativeFontCatalogCommands274Records3',physical='NativeFontCatalogCommands274Unity',unity='NativeFontCatalogCommands274Unity',sources=[dict(path=p,sha256=hashlib.sha256((root/p).read_bytes()).hexdigest().upper()) for p in paths])
(base/'NativeFontCatalogCommands274Acceptance.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
print('Published274 scoped PASS; C3 OPEN; C4 gated.')
