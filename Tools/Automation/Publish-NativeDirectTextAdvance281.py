from pathlib import Path
import hashlib, json

root = Path(__file__).resolve().parents[2]
base = root / 'Tools/Artifacts/CombatC3Animated'
report = json.loads((base/'NativeDirectTextAdvance281CorrectedUnity/native-direct-text-advance-tests.json').read_text(encoding='utf-8-sig'))
raw = json.loads((base/'NativeDirectTextAdvance281CorrectedUnity/native-raw-record-vm-tests.json').read_text(encoding='utf-8-sig'))
assert report['status'] == raw['status'] == 'PASS' and report['checks'] == 4105 and raw['checks'] == 12421
body = '''### Current C3 native direct text advance281 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Native direct35598=0 advance distinguishes plain45E4E0 from decorated460250. Successful plain glyph always uses actual signed gmCellIncX; decorated mode0 does likewise, but decorated modes1/2 use reference313E8 divided2 for ASCII/1 for double-byte, +double0.5 then truncate. Blank paths differ: ordinary uses configured extent or signed reference integer half; decorated uses configured extent only for aspects<=1, otherwise requested313D4 integer half. Decorated mode2 ignores configured blank extent. No scaled/ADV/failed-GGO transfer. New kernel remains uninstalled pending coherent glyph/font owner.

Two owned x86 PC24 repeats/independent rational oracle/two .NET/current Unity PASS4,096 cases/16,388 output bytes/4,105 checks,1,026 plain/decorated split cases.128 warm full-kernel reads zero allocation/GDI; timings in acceptance. Full-head audit caught initial wrongly generalized blank oracle; earlier281Checked/Verified/Verified2/Unity evidence retained and rejected, superseded by281Corrected/CorrectedUnity. Existing rawVM12,421/font/history/bootstrap/aspect/global/full-layout/catalog/all1,728 effects7,077,888 pixels/finite/queue/composition/save203/prefix PASS. Protected originals/saves/player/backend unchanged. No live glyph/cache/save/factory/video/full gameplay60FPS acceptance.

Next: prepare actual per-glyph51B70/base-font packets and shared font owner, respecting native decorated cache key/residency while ordinary renderer has no decorated cache. Native52320 recolor463080 does not clear glyph cache; do not invent rebuild invalidation. Concrete startup/catalog/default configuration and direct surface baseline remain required. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped281 direct advance/x86/rational/.NET/current Unity/source/frame/save regressions. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeDirectTextAdvance281Acceptance.json.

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
        out.write('\n\n### Native direct text advance281 — 2026-10-07\n\n45E4E0/460250 full-head+tail assembly proves distinct successful glyph/blank paths. New kernel4096 cases/16388 bytes/4105 checks matches owned PC24 and rational arithmetic. Earlier281 partial blank proof rejected before acceptance. Native282CacheIdentity/GlyphKeys/RebuildCache evidence retained: ordinary has no decorated cache;52320 color preparation463080 does not clear cache. Effective Readable BIN numeric font census274 and OpenMaid SYS4433 ADV section retained; ADV spacing cannot transfer wholesale to direct surface.\n')
paths=['Ported Game/Assets/Scripts/Sys4NativeDirectTextAdvance.cs','Ported Game/Assets/Editor/NativeDirectTextAdvanceTests.cs','Tools/Native/DirectTextAdvanceProbe/direct_text_advance_probe.cpp','Tools/Automation/Prepare-NativeDirectTextAdvance.py','Tools/Automation/Test-NativeDirectTextAdvance.ps1','Tools/Automation/Test-UnityPreparedType0Queue.ps1','Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs','Ported Game/Assets/Editor/NativeConfiguredViewProbe.cs']
data=dict(status='SCOPED_PASS_C3_OPEN',phase=281,productionFactoryInstalled=False,nativeVideoAccepted=False,fullGameplay60FpsAccepted=False,newProducerSaveAccepted=False,mandatoryUserTestReady=False,actualRawFontRebuildImplemented=False,actualGdiRebuildPreparationImplemented=True,actualCatalogPreparationImplemented=True,actualCatalogStartupImplemented=False,actualCatalogCommandIntegrationImplemented=True,actualPreRebuildRawBootstrapImplemented=True,actualAspectHelperPreparationImplemented=True,actualFontSelectionDispatchImplemented=True,actualFontSelectionProducerImplemented=False,actualGlobalCalibrationPreparationImplemented=True,actualCompleteLayoutPreparationImplemented=True,actualFamilyHistoryPreparationImplemented=True,actualDirectTextAdvanceImplemented=True,activeFontCommandIntegrationImplemented=False,report=report,raw=raw,
          managed='NativeDirectTextAdvance281Corrected', records='NativeFontSelection277Records',physical='NativeDirectTextAdvance281CorrectedUnity',unity='NativeDirectTextAdvance281CorrectedUnity',sources=[dict(path=p,sha256=hashlib.sha256((root/p).read_bytes()).hexdigest().upper()) for p in paths])
(base/'NativeDirectTextAdvance281Acceptance.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
print('Published281 scoped PASS; C3 OPEN; C4 gated.')

