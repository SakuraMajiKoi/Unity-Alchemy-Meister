from pathlib import Path
import hashlib
import json

root = Path(__file__).resolve().parents[2]
artifacts = root / 'Tools/Artifacts/CombatC3Animated'
body = '''### Current C3 native angular glyph integration269 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Captured mode0 now supports proven55C3: each selected glyph writes secondary554 at every immutable native angular offset in original order, including duplicates, then primary550 once and advances once. Radius pairs explicitly prepared before active draws; actual1A4 selects cached pair. Missing pair gates before35598/B610/source writes. Native trig/rounding268 unchanged; no active trig/GDI/bitmap allocation.

Two .NET/current Unity PASS768 angular default/configured cases/3,145,728 exact source pixels/768 complete canonical frames. All effects0-3 total1,728 cases/7,077,888 pixels/complete frames.128 warm angular runs: Unity default p950.0454ms/max0.0797ms; configured p950.0467ms/max0.0534ms; zero allocation/GDI/upload/grid. Numeric512 radius pairs/20,213 offsets and current font/physical/finite/queue/composition/12,181 VM/save203/prefix regressions pass. Protected originals/saves/player/backend unchanged. Scoped captured-profile proof does not close actual native selected-font producer, source-content save, authentic prefix, factory, video or full gameplay60FPS.

Next: actual native font rebuild/bootstrap/reference/catalog/aspect and style opcode sequencing; movie/source-copy and authentic prefix. Native076/077 both call52320 after color assignment: color-only epoch bypass would miss font/metrics/storage transitions. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped269 actualVM/source/frame/.NET/current Unity/save regressions. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeTextEllipse269Acceptance.json.

'''
docs = ['.github/workspace.instructions.md', 'Doc/Plan.md', 'Doc/GameSystemsChecklist.md',
        'Doc/CombatRequirements.md', 'Doc/CombatNativeGraphicsWait.md', 'Doc/CombatC3Timing.md',
        'Doc/CombatBattlePresentation.md', 'Doc/CombatNativeRangePresentation.md']
label = 'Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. '
for name in docs:
    path = root / name
    text = path.read_text(encoding='utf-8')
    text = text.replace('### Current C3 ', '### Historical C3 ').replace(label, '')
    first, rest = text.split('\n', 1)
    path.write_text(first + '\n\n' + body + rest.lstrip('\n'), encoding='utf-8')
for name in ['Doc/CombatNativeRecordMatrices.md', 'Doc/CombatNativeMovieManager.md']:
    path = root / name
    text = path.read_text(encoding='utf-8').replace('### Current C3 ', '### Historical C3 ').replace(label, '')
    path.write_text(text.rstrip() + '\n\n' + body, encoding='utf-8')
path = root / 'Doc/NativeOpcodeEvidence.md'
with path.open('a', encoding='utf-8') as out:
    out.write('\n\n### Native angular text effect269 — 2026-10-07\n\n'
              '460A8C/45DEC0 ordered secondary554 samples then primary550 joined to actual204/205/B610/privateGPU. '
              'Immutable268 offsets retained; missing radius profile fails before source/35598/B610 mutation. '
              'Independent native-packet Python composition verifies all source pixels/full frames. '
              'NativeTextEllipse269Checked (two .NET) and NativeTextEllipse269Unity PASS; see acceptance269. '
              '076/077→52320 rebuild remains required; captured font epoch gate retained.\n')
reports = {name: json.loads((artifacts / 'NativeTextEllipse269Unity' / name).read_text(encoding='utf-8-sig'))
           for name in ['native-text-ellipse-default-tests.json', 'native-text-ellipse-configured-tests.json']}
for report in reports.values():
    assert report['status'] == 'PASS' and report['cases'] == 384 and report['pixels'] == 1572864
    assert report['renderedComparisons'] == 384 and report['allocationBytes'] == 0
    assert report['activeGdiCalls'] == 0 and report['activeUploadDelta'] == 0 and report['activeGridDelta'] == 0
    assert report['frameP95Ms'] < 16.67
sources = ['Ported Game/Assets/Scripts/Sys4PreparedNativePlainText.cs',
           'Ported Game/Assets/Editor/PreparedRecordRasterTests.cs',
           'Tools/Automation/Prepare-NativePlainText.py',
           'Tools/Automation/Test-PreparedRecordRaster.ps1',
           'Tools/Automation/Test-UnityPreparedType0Queue.ps1']
acceptance = dict(status='SCOPED_PASS_C3_OPEN', phase=269, productionFactoryInstalled=False,
                  nativeVideoAccepted=False, fullGameplay60FpsAccepted=False, newProducerSaveAccepted=False,
                  mandatoryUserTestReady=False, textGpuJoined=True, reports=reports,
                  managed='NativeTextEllipse269Checked', unity='NativeTextEllipse269Unity',
                  nativeOffsets='NativeTextEllipse268Final',
                  sources=[dict(path=p, sha256=hashlib.sha256((root/p).read_bytes()).hexdigest().upper()) for p in sources])
(artifacts / 'NativeTextEllipse269Acceptance.json').write_text(json.dumps(acceptance, indent=2) + '\n', encoding='utf-8')
print('Published269: scoped PASS; C3 OPEN; C4 gated; production unchanged.')
