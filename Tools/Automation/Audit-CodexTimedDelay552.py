"""Read-only source-order audit and bounded arithmetic projection, no native execution."""
from pathlib import Path
import hashlib,json,uuid
r=Path.cwd();out=r/'Doc/Game Systems/Opcodes'/('timed-delay-sampling-codex-'+uuid.uuid4().hex);out.mkdir()
native=r/'Tools/Artifacts/CombatC2h2/NativeTimedCallbacks/function-004085d0.txt'
vm=r/'Ported Game/Assets/Scripts/Sys4Vm.cs';timer=r/'Ported Game/Assets/Scripts/Sys4TimerState.cs'
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())
assembly=native.read_text().split('DISASSEMBLY',1)[1].split('DECOMPILATION',1)[0]
anchors=['00408633  CALL 0x0044ca10','00408644  MOV EDI,EAX','00408664  CMP EAX,0x32','00408672  CALL dword ptr [0x005740b8]','004086a8  SUB EDX,EDI','00408795  PUSH 0x1']
assert all(x in assembly for x in anchors)
assert assembly.count('CALL 0x0044ca10')==1
body=vm.read_text().split('private bool TryWaitTimedBranch(',1)[1].split('private bool TryToggleMessageControl',1)[0]
assert body.index('var elapsed =')<body.index('if (delay > 0)')<body.index('var nextRecordIsOverdue')
assert 'nextInstructionPointer = instruction.ByteOffset;' in body.split('if (delay > 0)',1)[1].split('var nextRecordIsOverdue',1)[0]
projections=[];different=0;cases=0
for delay in range(1,50):
    for spacing in range(1,34):
        for overshoot in range(41):
            # Ordinary monotonic sorted timestamps only, no wrap/failure or host behavior assertion.
            current=delay;following=delay+spacing;sampleBeforeSleep=0;sampleAfterYield=delay+overshoot
            nativeOverdue=following-sampleBeforeSleep<0
            managedOverdue=following-sampleAfterYield<0
            cases+=1;different+=nativeOverdue!=managedOverdue
            if delay==16 and spacing==16 and overshoot in [0,16,17]:
                projections.append(dict(current=current,next=following,initialElapsed=sampleBeforeSleep,wakeElapsed=sampleAfterYield,nativeOverdue=nativeOverdue,managedOverdue=managedOverdue))
result=dict(status='SOURCE_ORDER_GAP_ARITHMETIC_PROJECTION',sources=[pin(p) for p in [native,vm,timer]],anchors=anchors,cases=cases,divergentProjections=different,examples=projections,
    verified='Retained manager export samples elapsed once, keeps EDI through short positive Sleep and uses that old sample for next-record overdue choice. At delay>=50 it requests Sleep1 and returns. Managed positive delay requests whole delay and reenters D5 before callback selection; elapsed then comes from current VM time.',
    limits='Projection is root-authored arithmetic, not an independently executed native oracle. No original execution, host sleeps, clock injection, source modification, graphics/media/device work or new Ghidra job. No proof that this gap caused any observed battle mismatch; full host callback/control/graphics order remains to be composed. Wrap, exceptional arithmetic and parked investigations excluded.',
    next='After the frozen551route completes, run a focused current-VM fixture for short-positive-delay wake overshoot. Recover existing host order around manager invocation before choosing a correction; preserve instant publication, legitimate native Sleep and recorded clock purposes. Do not tune durations or widen comparator thresholds.')
(out/'result.json').write_text(json.dumps(result,indent=2)+'\n')
# Pin current implementation source copies, so subsequent fixes do not stale the research observation.
for p in [vm,timer]:(out/p.name).write_bytes(p.read_bytes())
print(out.relative_to(r));print('SOURCE_ORDER_GAP; arithmetic projection only; '+str(cases)+' bounded cases')
