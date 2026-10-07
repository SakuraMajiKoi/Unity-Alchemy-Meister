from pathlib import Path
import hashlib, json

root = Path(__file__).resolve().parents[2]
base = root / 'Tools/Artifacts/CombatC3Animated'
report = json.loads((base/'NativeDirectGlyph282Unity/native-direct-glyph-tests.json').read_text(encoding='utf-8-sig'))
raw = json.loads((base/'NativeDirectGlyph282Unity/native-raw-record-vm-tests.json').read_text(encoding='utf-8-sig'))
assert report['status'] == raw['status'] == 'PASS' and report['checks'] == 87626 and raw['checks'] == 12421
body = '''### Current C3 native direct glyph preparation282 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Prepared direct35598=0 uncached45E4E0 or decorated460250-miss query now composes actual51B70 ASCII calibration and GGO bitmap preparation. Native31478 disables calibration; fullwidth/mode0 use raw primary. Preserve exact raw60/current31424/GM20/bitmap and independent signed-SAR effect bitmap. Explicit catalog flags/known families include MS Mincho. Packet lookup has zero active allocation/GDI; no runtime font creation. Resident decorated cache hits must retain original packets and bypass calibration.

Native ordinary restores/deletes preceding temporary before every next nonblank glyph, then optionally calibrates ASCII; decorated restores base after calibrated miss. Wrapper44F8A0 uses initial selected ascent, substitutes reference ascent only for mode1. Per-glyph calibrated ascent does not replace initial draw baseline. Native52320/463080 rebuild does not clear decorated cache. Raw/shared ownership, logical3147C, cache key/residency and failure policy remain required before active producer integration.

Two owned x86 repeats/two .NET/current Unity PASS128 cases/82,724 exact bytes/87,626 checks;42 calibrated, modes48/40/40, formats44/42/42.2,050 GDI calls confined to preparation;128 warm reads zero allocation/active GDI. Fresh Unity-session owned captures match every raw/geometry/bitmap byte. Existing rawVM12,421/direct spacing4,096/font/history/bootstrap/aspect/global/full-layout/catalog/all1,728 effects7,077,888 pixels/finite/queue/composition/save203/prefix PASS. Protected originals/saves/player/backend unchanged. No live cache/font/save/factory/video/full gameplay60FPS acceptance.

Next: actual decorated cache key/residency/shared owner and prepared raw font transitions, then concrete startup/catalog/default configuration and direct surface drawing. Cache423F30/42DD80 and native bootstrap/hash initialization under review. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped282 direct glyph/x86/.NET/current Unity/source/frame/save regressions. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeDirectGlyph282Acceptance.json.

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
for name in ['Doc/NativeOpcodeEvidence.md','Doc/ReadableBinReference.md']:
    with (root/name).open('a',encoding='utf-8') as out:
        out.write('\n\n### Native direct glyph282 — 2026-10-07\n\n51B70/base GGO descriptors128/82724bytes/87626checks proved against owned x86. ASCII-only calibration, raw/current31424/GGO/SAR bytes exact. Native282DirectWrapper/GlyphKeys/CacheIdentity/RebuildCache evidence proves temporary restore/initial baseline and preserved cache across52320; actual cache/shared font owner remains required. Effective Readable BIN census274 and OpenMaid ADV distinction retained.\n')
paths=['Ported Game/Assets/Scripts/Sys4PreparedNativeDirectGlyph.cs','Ported Game/Assets/Editor/NativeDirectGlyphTests.cs','Tools/Native/DirectGlyphProbe/direct_glyph_probe.cpp','Tools/Automation/Prepare-NativeDirectGlyph.py','Tools/Automation/Test-NativeDirectGlyph.ps1','Tools/Automation/Prepare-NativeDirectGlyphSession.py','Tools/Automation/Test-UnityPreparedType0Queue.ps1','Ported Game/Assets/Scripts/Sys4PreparedNativeFontAspect.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeFont.cs','Ported Game/Assets/Editor/NativeConfiguredViewProbe.cs']
data=dict(status='SCOPED_PASS_C3_OPEN',phase=282,productionFactoryInstalled=False,nativeVideoAccepted=False,fullGameplay60FpsAccepted=False,newProducerSaveAccepted=False,mandatoryUserTestReady=False,actualRawFontRebuildImplemented=False,actualGdiRebuildPreparationImplemented=True,actualCatalogPreparationImplemented=True,actualCatalogStartupImplemented=False,actualCatalogCommandIntegrationImplemented=True,actualPreRebuildRawBootstrapImplemented=True,actualAspectHelperPreparationImplemented=True,actualFontSelectionDispatchImplemented=True,actualFontSelectionProducerImplemented=False,actualGlobalCalibrationPreparationImplemented=True,actualCompleteLayoutPreparationImplemented=True,actualFamilyHistoryPreparationImplemented=True,actualDirectTextAdvanceImplemented=True,actualDirectGlyphPreparationImplemented=True,activeFontCommandIntegrationImplemented=False,report=report,raw=raw,
          managed='NativeDirectGlyph282Verified', records='NativeFontSelection277Records',physical='NativeDirectGlyph282Unity',unity='NativeDirectGlyph282Unity',sources=[dict(path=p,sha256=hashlib.sha256((root/p).read_bytes()).hexdigest().upper()) for p in paths])
(base/'NativeDirectGlyph282Acceptance.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
print('Published282 scoped PASS; C3 OPEN; C4 gated.')

