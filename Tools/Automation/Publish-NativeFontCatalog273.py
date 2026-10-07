from pathlib import Path
import hashlib, json

root = Path(__file__).resolve().parents[2]
base = root / 'Tools/Artifacts/CombatC3Animated'
report = json.loads((base/'NativeFontCatalog273Unity/native-font-catalog-tests.json').read_text(encoding='utf-8-sig'))
raw = json.loads((base/'NativeFontCatalog273Unity/native-raw-record-vm-tests.json').read_text(encoding='utf-8-sig'))
assert report['status'] == raw['status'] == 'PASS' and report['checks'] == 35410 and raw['checks'] == 12292
body = '''### Current C3 native font-family catalog273 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered458040/455010/423A50 preparation now enumerates charset128/outprecision8, accepts non-raster matching charset, excludes leading@, retains exact order/duplicates/ANSI names and LOGFONT pitch byte. Explicit blocked names, native313BC proportional policy and packed required-glyph threshold prune in native order. Native special constants are IPA P family names (9/13 ANSI bytes), not assumed MS names. Prepared lookup compares exact bytes/length and ignores exactly one leading@; empty count/lookup return-1. Canonical names/pitch metadata captured, not original string-vector RAM/physical pointers. Native empty-before-enumeration/glyph-pass and GDI-failure policy remain gated. Actual startup configuration/defaults/2DC-2DE VM/font state/aspect/save integration remain subsequent recovery.

Owned x86 two identical repeats/two .NET/current Unity PASS32 configurations/928 ordered family packets/33,668 exact bytes/35,410 checks.9,168 GDI calls confined to preparation; caller thread DPI restored.128 warm lookup runs Unity p950.0001ms/max0.0023ms, zero allocation/active GDI. Fresh native Unity-session captures match every accepted semantic byte. First managed test incorrectly assumed shortening a name cannot match another family; corrected bounded-length assertion, failed evidence retained. Existing1,728 physical effect cases/7,077,888 pixels/complete frames, rawVM12,292/font/layout/ownership/angular/finite/queue/composition/save203/prefix regressions pass. Protected originals/saves/player/backend unchanged. No full authentic font producer/prefix/new-content save/factory/video/full gameplay60FPS acceptance.

Next: canonical2DC/2DD/2DE sequencing over prepared native catalog, actual startup catalog/default/raw selected-font state/aspect1/2 integration; movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped273 native catalog/x86/.NET/current Unity/source/frame/save regressions. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontCatalog273Acceptance.json.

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
for name, text in [('Doc/NativeOpcodeEvidence.md','Native458040/455010/423A50 catalog preparation273: exact callback filters/order/pitch byte, blocked/proportional/native IPA P special-name filtering, GGO required-glyph threshold, stock444 restore and exact first-index ANSI lookup ignoring one leading@. NativeFontCatalog273Checked/Unity PASS32/928families/33668bytes/35410checks; actual startup/VM/state/aspect remains required.'),
                   ('Doc/ReadableBinReference.md','273 retained numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.')]:
    with (root/name).open('a',encoding='utf-8') as out:out.write('\n\n### Native font catalog273 — 2026-10-07\n\n'+text+'\n')
paths=['Ported Game/Assets/Scripts/Sys4PreparedNativeFontCatalog.cs','Ported Game/Assets/Editor/NativeFontCatalogTests.cs','Tools/Native/FontCatalogProbe/font_catalog_probe.cpp','Tools/Automation/Prepare-NativeFontCatalog.py','Tools/Automation/Test-NativeFontCatalog.ps1','Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeRecords.cs','Ported Game/Assets/Scripts/Sys4TextState.cs','Ported Game/Assets/Scripts/Sys4PreparedNativePlainText.cs','Ported Game/Assets/Editor/NativeConfiguredViewVmTests.RawRecords.cs','Ported Game/Assets/Editor/PreparedRecordRasterTests.cs','Tools/Probes/CombatBoundaryProbe/NativeRecordMatrixReview.cs']
data=dict(status='SCOPED_PASS_C3_OPEN',phase=273,productionFactoryInstalled=False,nativeVideoAccepted=False,fullGameplay60FpsAccepted=False,newProducerSaveAccepted=False,mandatoryUserTestReady=False,actualRawFontRebuildImplemented=False,actualGdiRebuildPreparationImplemented=True,actualCatalogPreparationImplemented=True,actualCatalogStartupImplemented=False,activeFontCommandIntegrationImplemented=False,report=report,raw=raw,
          managed='NativeFontCatalog273Checked',physical='NativeFontCatalog273Unity',unity='NativeFontCatalog273Unity',sources=[dict(path=p,sha256=hashlib.sha256((root/p).read_bytes()).hexdigest().upper()) for p in paths])
(base/'NativeFontCatalog273Acceptance.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
print('Published273 scoped PASS; C3 OPEN; C4 gated.')
