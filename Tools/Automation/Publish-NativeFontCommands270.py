from pathlib import Path
import hashlib, json

root = Path(__file__).resolve().parents[2]
base = root / 'Tools/Artifacts/CombatC3Animated'
report = json.loads((base/'NativeFontCommands270Unity/native-font-command-vm-tests.json').read_text(encoding='utf-8-sig'))
raw = json.loads((base/'NativeFontCommands270Unity/native-raw-record-vm-tests.json').read_text(encoding='utf-8-sig'))
assert report['status'] == raw['status'] == 'PASS' and report['checks'] == 111 and raw['checks'] == 12292
body = '''### Current C3 native font command sequencing270 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. Continue until corrected build requires mandatory comparison. No production native presentation factory installed.

Canonical075/076/077/078/2BD/2DB now dispatch only through a same-VM/source-table prepared font worker: progress3, operand1 read, logical assignment, then size163D0 or rebuild52320 callback. RGB low24 swaps to COLORREF; signed aspect313D0 retained; any nonzero bold means700. Repeated values still rebuild. Unprepared/throwing callback preserves preceding state; absent/foreign owner cannot fall through to legacy style. Callback owner rebind and cross font/text reentry guarded. Captured physical profiles now explicitly initialized; callback proof does not claim actual raw font/GDI/bootstrap/catalog/aspect recovery. Captured mode0 additionally rejects changed/restored313D0 epoch before source writes.

Two .NET/current Unity PASS111 new six-opcode sequencing checks/12,292 rawVM checks; all1,728 effect0-3 cases/7,077,888 exact source pixels/complete frames, current GDI/angular/physical/finite/queue/composition/save203/prefix regressions pass. Warm angular Unity p950.0451ms/max0.0593ms, zero allocation/GDI/upload/grid. Effective BTL/FIELD font sites independently match immutable Readable BIN copies; SYS4433 OpenMaid confirms2DB but revision-local native assembly remains authority. Protected originals/saves/player/backend unchanged. No new-producer save/full native prefix/video/full gameplay60FPS acceptance.

Next: actual native mode0 raw LOGFONTA/reference/scaled font rebuild and prepared profile ownership; then catalog/aspect1/2, movie/source-copy and authentic prefix. Corrected12-phase/video/60FPS/state/RNG/replay/save/input/audio gates and urgent postcombat queue remain.

Agent test: PASS scoped270 actualVM sequencing/.NET/current Unity/source/frame/save regressions. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return. No optional confirmation pause. Evidence: Tools/Artifacts/CombatC3Animated/NativeFontCommands270Acceptance.json.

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
for name, text in [('Doc/NativeOpcodeEvidence.md','Native075/076/077/078/2BD/2DB: progress3/read1/direct state write then163D0/52320. Canonical same-owner callback route270 and111 checks prove command sequencing, not actual font producer. Color/effect changes rebuild; no epoch bypass.'),
                   ('Doc/ReadableBinReference.md','270 numeric effective BTL/FIELD font-site audit matches ENG_Patched/BTL.BIN and ENG_Patched/patch/FIELD.BIN byte-for-byte. OpenMaid docs/engine-re.md SYS4433 font section and vm-map/opcodes.toml2DB corroborate mode313D0/rebuild; no SYS4422 offset/odd-size transfer. Owned tests do not expose strings.')]:
    with (root/name).open('a',encoding='utf-8') as out:out.write('\n\n### Native font sequencing270 — 2026-10-07\n\n'+text+'\n')
paths=['Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeRecords.cs','Ported Game/Assets/Scripts/Sys4TextState.cs','Ported Game/Assets/Scripts/Sys4PreparedNativePlainText.cs','Ported Game/Assets/Editor/NativeConfiguredViewVmTests.RawRecords.cs','Ported Game/Assets/Editor/PreparedRecordRasterTests.cs','Tools/Probes/CombatBoundaryProbe/NativeRecordMatrixReview.cs']
data=dict(status='SCOPED_PASS_C3_OPEN',phase=270,productionFactoryInstalled=False,nativeVideoAccepted=False,fullGameplay60FpsAccepted=False,newProducerSaveAccepted=False,mandatoryUserTestReady=False,actualRawFontRebuildImplemented=False,report=report,raw=raw,
          managed='NativeFontCommands270Checked',physical='NativeFontCommands270Physical',unity='NativeFontCommands270Unity',sources=[dict(path=p,sha256=hashlib.sha256((root/p).read_bytes()).hexdigest().upper()) for p in paths])
(base/'NativeFontCommands270Acceptance.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
print('Published270 scoped PASS; C3 OPEN; C4 gated.')
