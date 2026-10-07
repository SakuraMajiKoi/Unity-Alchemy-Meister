from pathlib import Path
import hashlib, json

root = Path(__file__).resolve().parents[2]
base = root / 'Tools/Artifacts/CombatC3Animated'
report = json.loads((base/'NativeFontLayout271Unity/native-font-layout-tests.json').read_text(encoding='utf-8-sig'))
raw = json.loads((base/'NativeFontLayout271Unity/native-raw-record-vm-tests.json').read_text(encoding='utf-8-sig'))
assert report['status'] == raw['status'] == 'PASS' and report['checks'] == 126472 and raw['checks'] == 12292
body = '''### Current C3 native mode0 raw font layout271 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Recovered163D0/52320 mode0 arithmetic now prepares immutable primary/rotated/reference/scaled60-byte records, native35588/8C/90 and exact distinct glyph-storage sizes. Size setter resets both signed half-widths; rebuild retains widths and restores heights. Primary bold does not overwrite rotated weight. Native reference face0057D0D4 and double0.5 verified read-only. Nonzero sourceB61C bypasses scaling; sourceB61C0 uses explicit single24/truncation and optional AspectMode1 width correction. No transferred prequel odd/32/33-size adjustment. Vertical/empty face, aspect1/2, exceptional scaling and53-bit policy remain explicit gates. GDI handles/metrics/cache retirement and actual command-worker ownership are subsequent recovery, not claimed by numeric snapshots.

Owned x86 two identical repeats/independent rational24/two .NET/current Unity PASS512 cases/133,124 exact packet bytes/126,472 checks. Every raw record byte and storage/native field compared; prepared snapshots detached from input/copy mutation.128 warm reads Unity p950.0002ms/max0.0021ms, zero allocation/GDI. Existing six font command/12,292 rawVM checks and1,728 physical effect cases/7,077,888 pixels/complete frames, finite/queue/composition/GDI/save203/prefix regressions pass. Protected originals/saves/player/backend unchanged. Scoped font-record preparation does not close authentic font bootstrap/ownership/aspect, new-content save, prefix, video or full gameplay60FPS.

Next: recover52320 GDI selection/retirement and actual prepared font-command rebuild ownership, then catalog/aspect1/2, movie/source-copy and authentic prefix. Native rotated metrics query occurs after creating but before selecting the new rotated font; preserve actual selected-object ownership rather than assuming new rotated metrics. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped271 raw font/x86/independent/.NET/current Unity/source/frame/save regressions. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontLayout271Acceptance.json.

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
for name, text in [('Doc/NativeOpcodeEvidence.md','Native163D0/52320 mode0 raw font layout271: exact four60-byte records, widths/heights/reference weight, optional sourceB61C scaling, PC24(+0.5)/truncate/display aspect correction and signed storage formulas. NativeGDI selections/retirement remain separate. NativeFontLayout271Verified/Unity PASS512/133124bytes/126472checks.'),
                   ('Doc/ReadableBinReference.md','271 retained numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.')]:
    with (root/name).open('a',encoding='utf-8') as out:out.write('\n\n### Native font layout271 — 2026-10-07\n\n'+text+'\n')
paths=['Ported Game/Assets/Scripts/Sys4PreparedNativeMode0FontLayout.cs','Ported Game/Assets/Editor/NativeFontLayoutTests.cs','Tools/Native/FontLayoutProbe/font_layout_probe.cpp','Tools/Automation/Compare-NativeFontLayout.py','Tools/Automation/Test-NativeFontLayout.ps1','Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeRecords.cs','Ported Game/Assets/Scripts/Sys4TextState.cs','Ported Game/Assets/Scripts/Sys4PreparedNativePlainText.cs','Ported Game/Assets/Editor/NativeConfiguredViewVmTests.RawRecords.cs','Ported Game/Assets/Editor/PreparedRecordRasterTests.cs','Tools/Probes/CombatBoundaryProbe/NativeRecordMatrixReview.cs']
data=dict(status='SCOPED_PASS_C3_OPEN',phase=271,productionFactoryInstalled=False,nativeVideoAccepted=False,fullGameplay60FpsAccepted=False,newProducerSaveAccepted=False,mandatoryUserTestReady=False,actualRawFontRebuildImplemented=False,report=report,raw=raw,
          managed='NativeFontLayout271Verified',physical='NativeFontLayout271Unity',unity='NativeFontLayout271Unity',sources=[dict(path=p,sha256=hashlib.sha256((root/p).read_bytes()).hexdigest().upper()) for p in paths])
(base/'NativeFontLayout271Acceptance.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
print('Published271 scoped PASS; C3 OPEN; C4 gated.')
