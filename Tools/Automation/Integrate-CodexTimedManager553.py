"""Preserve exact before sources; recorded-clock manager sleep/sample correction only."""
from pathlib import Path
import json,hashlib,uuid
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated'/('CodexTimedManager553Integration-'+uuid.uuid4().hex);out.mkdir();changes=[]
def edit(rel,pairs):
    p=r/rel;b=p.read_bytes();s=b.decode();nl='\r\n' if '\r\n' in s else '\n';backup=out/rel;backup.parent.mkdir(parents=True,exist_ok=True);backup.write_bytes(b)
    for old,new in pairs:
        old=old.replace('\n',nl);new=new.replace('\n',nl);assert s.count(old)==1,(rel,old[:60]);s=s.replace(old,new)
    p.write_bytes(s.encode());changes.append(dict(path=rel,before=hashlib.sha256(b).hexdigest(),after=hashlib.sha256(p.read_bytes()).hexdigest()))
edit('Ported Game/Assets/Scripts/ISys4RecordedHostClock.cs',[
    ('ModalSleep=25 }','ModalSleep=25, TimedBranchSleep=28 }')])
edit('Ported Game/Assets/Scripts/WorkspaceHostClockJournal.cs',[
    ('RawMouseHeld, SuppressMouseEvent, ModalSleep, SoundQueryChannel, SoundQueryResult }','RawMouseHeld, SuppressMouseEvent, ModalSleep, SoundQueryChannel, SoundQueryResult, TimedBranchSleep }'),
    ('Purpose.ShortSleep or Purpose.CompletionTail or Purpose.ModalSleep))','Purpose.ShortSleep or Purpose.CompletionTail or Purpose.ModalSleep or Purpose.TimedBranchSleep))'),
    ('purpose==Purpose.ModalSleep&&milliseconds!=0)','purpose==Purpose.ModalSleep&&milliseconds!=0||\n                purpose==Purpose.TimedBranchSleep&&(milliseconds<0||milliseconds>=50))'),
    ('observation.Purpose>Purpose.SoundQueryResult||','observation.Purpose>Purpose.TimedBranchSleep||'),
    ('observation.Purpose==Purpose.ShortSleep&&observation.Value>=10||','observation.Purpose==Purpose.ShortSleep&&observation.Value>=10||\n            observation.Purpose==Purpose.TimedBranchSleep&&observation.Value>=50||')])
edit('Ported Game/Assets/Scripts/Sys4TimerState.cs',[
    ('    internal void SleepNativeModalZero()',
'''    // 004085D0: Sleep1 for a far record, Sleep(delay<50) before dispatch, Sleep0 after dispatch.
    // Sleep itself does not observe the clock; caller retains its pre-sleep elapsed sample.
    internal void SleepNativeTimedBranch(int milliseconds,bool yield)
    {
        if(_nativeClock==null||NativeSleepPending||NativeShortSleepPending||milliseconds is <0 or >=50)
            throw new System.InvalidOperationException("Timed manager sleep requires an idle recorded clock and duration0..49.");
        _nativeClock.Sleep(Sys4ClockOperation.TimedBranchSleep,milliseconds);
        LastSleepDuration=(uint)milliseconds;SleepRequestCount++;
        if(yield)_yieldRequested=true;
    }
    internal void SleepNativeModalZero()''')])
edit('Ported Game/Assets/Scripts/Sys4Vm.cs',[
    ('''            // Native polls this manager with Sleep(1) until the record enters its final
            // 50 ms window. One Unity StepFrame is a rendered frame, not a 1 ms engine
            // manager pass, so schedule the equivalent remaining interval atomically.
            TimerState.RequestSleep((int)Math.Min(delay, int.MaxValue));''',
'''            // Native manager returns after Sleep1; it does not schedule a C8 deadline for the whole delay.
            if(TimerState.NativeClockEnabled){TimerState.SleepNativeTimedBranch(1,true);_timedBranchHostPassYield=true;}
            else TimerState.RequestSleep((int)Math.Min(delay, int.MaxValue));'''),
    ('''            TimerState.RequestSleep((int)delay);
            nextInstructionPointer = instruction.ByteOffset;
            return true;''',
'''            if(TimerState.NativeClockEnabled)TimerState.SleepNativeTimedBranch(delay,false);
            else{
                // Legacy synthetic-clock compatibility retains its existing scheduled reentry.
                TimerState.RequestSleep(delay);
                nextInstructionPointer = instruction.ByteOffset;
                return true;
            }'''),
    ('        TimerState.RequestSleep(0);_timedBranchHostPassYield=true;',
'''        if(TimerState.NativeClockEnabled)TimerState.SleepNativeTimedBranch(0,true);
        else TimerState.RequestSleep(0);
        _timedBranchHostPassYield=true;''')])
edit('Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs',[
    ('// Modal Sleep(0) and the TITLE authored short sleep(1..9) run as real sleeps; any other duration is outside the driven profiles and fails closed.',
     '// Modal zero, authored short sleeps and manager-validated timed-branch sleeps0..49 run as real sleeps; no clock is sampled by Sleep.'),
    ('if(duration is >0 and <10){report.shortSleeps++;','if(duration is >0 and <50){report.shortSleeps++;')])
(out/'result.json').write_text(json.dumps(dict(status='INTEGRATED_NOT_TESTED',changes=changes,scope='Recorded-clock D5 manager only. Explicit journal purpose28 retains all old tag values; no format/golden/synthetic-clock behavior changes. Positive sleep retains earlier elapsed, far record Sleep1 ends host pass, dispatch Sleep0 ends host pass. Actual Unity/frame/native comparison still mandatory; exceptional arithmetic and parked paths untouched.'),indent=2)+'\n')
print(out.relative_to(r))
