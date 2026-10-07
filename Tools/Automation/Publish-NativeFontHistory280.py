from pathlib import Path
import hashlib, json

root = Path(__file__).resolve().parents[2]
base = root / 'Tools/Artifacts/CombatC3Animated'
report = json.loads((base/'NativeFontHistory280Unity/native-font-history-tests.json').read_text(encoding='utf-8-sig'))
raw = json.loads((base/'NativeFontHistory280Unity/native-raw-record-vm-tests.json').read_text(encoding='utf-8-sig'))
assert report['status'] == raw['status'] == 'PASS' and report['checks'] == 129316 and raw['checks'] == 12421
body = '''### Current C3 exact native font-family history280 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered58C10/2C080 family history: resize2 creates two blank strings, then push initial face. Exact byte/length lookup starts at index1. New selection after rebuild resizes by one blank then pushes family; primary and rotated histories independent. Empty selections can diverge counts. Immutable prepared history nodes preserve blanks, repeated/case/@ names and detached prior states; no active allocation. Canonical string metadata is not STL RAM/pointers/capacity.

Static error chain034F0/4766D0/476650/431C00 logs unknown family then returns; negative catalog lookup does not inherently abort2C080 raw writes/rebuild/history. Callback may affect logging; do not invent fatal family-validation policy. Separate mode1 missing-family vector access remains unsupported. Original code never executed, original logs/settings untouched.

Two owned x86 repeats/two .NET/current Unity PASS32 sequences/288 snapshots/132,548 exact bytes/129,316 checks;121 asymmetric snapshots.128 warm reads Unity p950.0023ms/max0.0043ms, zero allocation/active GDI. Current font/bootstrap/aspect/global/full-layout/catalog/selection/rawVM12,421/all1,728 effects7,077,888 pixels/finite/queue/composition/save203/prefix PASS. Protected originals/saves/player/backend unchanged. No live font-selection/cache/save/factory/video/full gameplay60FPS acceptance.

Next: prepared selected-family raw transition and shared font/glyph owner, concrete startup/catalog/default configuration and direct surface aspect baseline/advance. Preserve native raw assignment/rebuild/primary-history/logical-face/rotated-history order and retained raw tails. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped280 exact native history/x86/.NET/current Unity/source/frame/save regressions. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontHistory280Acceptance.json.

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
        out.write('\n\n### Native face history280 — 2026-10-07\n\n58C10/2C080 exact histories proved32 sequences/288 snapshots/132548 bytes/129316 checks. Native42BF30 resizes,42BFF0 pushes. Unknown family logging returns through431C00; no intrinsic abort. Native evidence280Vector/ErrorPolicy/ErrorSink/ErrorTerminal retained. Existing numeric SYSTEM4/CHECKCONFIG/SELFONT effective Readable BIN census274 and OpenMaid font references retained; revision-local native authority. Live selector/font/glyph/save/factory remains required.\n')
paths=['Ported Game/Assets/Scripts/Sys4PreparedNativeFontFamilyHistory.cs','Ported Game/Assets/Editor/NativeFontHistoryTests.cs','Tools/Native/FontHistoryProbe/font_history_probe.cpp','Tools/Automation/Prepare-NativeFontHistory.py','Tools/Automation/Test-NativeFontHistory.ps1','Tools/Automation/Test-UnityPreparedType0Queue.ps1']
data=dict(status='SCOPED_PASS_C3_OPEN',phase=280,productionFactoryInstalled=False,nativeVideoAccepted=False,fullGameplay60FpsAccepted=False,newProducerSaveAccepted=False,mandatoryUserTestReady=False,actualRawFontRebuildImplemented=False,actualGdiRebuildPreparationImplemented=True,actualCatalogPreparationImplemented=True,actualCatalogStartupImplemented=False,actualCatalogCommandIntegrationImplemented=True,actualPreRebuildRawBootstrapImplemented=True,actualAspectHelperPreparationImplemented=True,actualFontSelectionDispatchImplemented=True,actualFontSelectionProducerImplemented=False,actualGlobalCalibrationPreparationImplemented=True,actualCompleteLayoutPreparationImplemented=True,actualFamilyHistoryPreparationImplemented=True,activeFontCommandIntegrationImplemented=False,report=report,raw=raw,
          managed='NativeFontHistory280Checked', records='NativeFontSelection277Records',physical='NativeFontHistory280Unity',unity='NativeFontHistory280Unity',sources=[dict(path=p,sha256=hashlib.sha256((root/p).read_bytes()).hexdigest().upper()) for p in paths])
(base/'NativeFontHistory280Acceptance.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
print('Published280 scoped PASS; C3 OPEN; C4 gated.')

