from pathlib import Path
import hashlib, json

root = Path(__file__).resolve().parents[2]
base = root / 'Tools/Artifacts/CombatC3Animated'
report = json.loads((base/'NativeDecoratedGlyphCache283Unity/native-decorated-glyph-cache-tests.json').read_text(encoding='utf-8-sig'))
raw = json.loads((base/'NativeDecoratedGlyphCache283Unity/native-raw-record-vm-tests.json').read_text(encoding='utf-8-sig'))
assert report['status'] == raw['status'] == 'PASS' and report['checks'] == 157188 and raw['checks'] == 12421
body = '''### Current C3 native decorated glyph cache283 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Direct35598=0/31478=0 cache keys preserve native low height byte, low(weight+1), encoded existing face-history index, character word and C-string truncation. Signed-byte hash wraps*33. Width/aspect/format/color are not added to keys.4097 buckets/75% historical insertion count/growth+4097/ascending rehash recovered. Ring4096 advances2; miss erases first occupied hash node with current ring value, preserves count and creates native collision holes, then retires paired ownership before replacement. Resident cache hit returns original prepared packet ID; no allocation/GDI. Bounded preallocated tables support12291 buckets; greater/full/zero-bitmap/GGO-error/physical pointers remain gated.

548 changed413DC0 rebuilds then resets hashes/rings/pointer arrays; unchanged548 retains state.52320/463080 alone does not reset. Explicit cache model remains unjoined to glyph/pixel/shared VM/config/save/factory owners. Native C-string zero-byte aliasing caught incorrect synthetic warm/fill expectations; corrected dedicated boundary sequences, retained truncation cases and failed evidence.

Two owned x86 repeats/independent Python/two .NET/current Unity PASS8,192 operations/401,428 bytes/157,188 checks;170 hits/8,021 misses, two growths/one reset, two still-resident queries hidden by eviction holes. Every key/hash/hit/miss/old packet/ring/count/capacity plus final table/pair residency exact.128 warm misses include3073 insertion growth; Unity p950.0068ms/max0.0416ms; hits p950.0001ms/max0.0021ms. Zero allocation/GDI. Existing rawVM12,421/glyph128/82,724bytes/direct spacing4,096/all1,728 effects7,077,888 pixels/font/finite/queue/composition/save203/prefix PASS. Protected originals/saves/player/backend unchanged. No active shared font/save/factory/video/full gameplay60FPS acceptance.

Next: join prepared direct glyph packets, native cache, shared font/current31424/35598/3147C and same actual204/205 GPU owner; then raw-font transition/canonical callback owner and native startup/configuration. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped283 native cache/x86/Python/.NET/current Unity/source/frame/save regressions. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeDecoratedGlyphCache283Acceptance.json.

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
        out.write('\n\n### Native decorated glyph cache283 — 2026-10-07\n\n460250/423F30/42DD80/2D990/413C70/413D40/413DC0 logical direct positive-packet cache8192 operations/401428bytes/157188checks matches owned x86 and independent Python. Native binary key truncation/byte-sign hashing/collision holes/ring/history/growth/reset preserved. Actual shared font/GDI-packet/pixel/save/factory integration remains required. Native283CacheBootstrap/CacheReset/HashInitialize and282GlyphKeys/CacheIdentity evidence retained; effective Readable font census274/OpenMaid references retained.\n')
paths=['Ported Game/Assets/Scripts/Sys4NativeDecoratedGlyphCache.cs','Ported Game/Assets/Editor/NativeDecoratedGlyphCacheTests.cs','Tools/Native/DecoratedGlyphCacheProbe/decorated_glyph_cache_probe.cpp','Tools/Automation/Prepare-NativeDecoratedGlyphCache.py','Tools/Automation/Test-NativeDecoratedGlyphCache.ps1','Tools/Automation/Test-UnityPreparedType0Queue.ps1','Ported Game/Assets/Editor/NativeConfiguredViewProbe.cs']
data=dict(status='SCOPED_PASS_C3_OPEN',phase=283,productionFactoryInstalled=False,nativeVideoAccepted=False,fullGameplay60FpsAccepted=False,newProducerSaveAccepted=False,mandatoryUserTestReady=False,actualRawFontRebuildImplemented=False,actualGdiRebuildPreparationImplemented=True,actualCatalogPreparationImplemented=True,actualCatalogStartupImplemented=False,actualCatalogCommandIntegrationImplemented=True,actualPreRebuildRawBootstrapImplemented=True,actualAspectHelperPreparationImplemented=True,actualFontSelectionDispatchImplemented=True,actualFontSelectionProducerImplemented=False,actualGlobalCalibrationPreparationImplemented=True,actualCompleteLayoutPreparationImplemented=True,actualFamilyHistoryPreparationImplemented=True,actualDirectTextAdvanceImplemented=True,actualDirectGlyphPreparationImplemented=True,actualDecoratedCacheCoreImplemented=True,activeFontCommandIntegrationImplemented=False,report=report,raw=raw,
          managed='NativeDecoratedGlyphCache283Corrected', records='NativeFontSelection277Records',physical='NativeDecoratedGlyphCache283Unity',unity='NativeDecoratedGlyphCache283Unity',sources=[dict(path=p,sha256=hashlib.sha256((root/p).read_bytes()).hexdigest().upper()) for p in paths])
(base/'NativeDecoratedGlyphCache283Acceptance.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
print('Published283 scoped PASS; C3 OPEN; C4 gated.')

