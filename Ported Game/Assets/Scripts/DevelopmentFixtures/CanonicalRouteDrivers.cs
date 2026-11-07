using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;

namespace Kamidori.Runtime.Fixtures
{
// Milestone 538: the Unity driver's in-player route drivers from the first controllable FIELD wait to the first battle and the FIELD return. They port the probe's
// route drivers (Tools/Probes/CombatBoundaryProbe FieldKeyDriver.cs / TableClickDriver.cs and the NativeJoinedRawBinding continuation chain of mode
// --native-field-turns527, milestones 523/526/527/528) rule for rule. Inputs go only through Sys4InputSnapshot (mouse) and Sys4NativeDeviceInput virtual-key levels
// (keyboard); no desktop input. The one difference is the trace: the probe observes every instruction (BeforeInstruction, which disables the native integer kernel);
// these drivers observe the managed path only (Sys4Vm.ManagedInstruction). Every opcode/script a rule waits for (0x100, 0x108, 0x12E, 0x135, 0x3, script entries)
// runs on the managed path, so the rules see the same events; the probe's "400 instructions after the release" fallbacks count managed instructions here.
internal sealed class RouteTrace
{
    private const int RingBits=16,OpcodeLimit=0x1000;
    private readonly long[] lastAt=Enumerable.Repeat(-1L,OpcodeLimit).ToArray();
    private readonly int[] ringOffsets=new int[1<<RingBits];private readonly ushort[] ringOpcodes=new ushort[1<<RingBits];
    private readonly Dictionary<Sys4Script,long> scriptLast=new(new Identity());private Sys4Script? current;
    private readonly Sys4Vm vm;private readonly Action<Sys4Script,Sys4Instruction> observer;
    internal long Count{get;private set;}
    // The last authored call-script instruction (opcode 3, one literal operand) per literal resource (BUNKI's caller policy, resource 53).
    internal readonly Dictionary<long,Sys4Instruction> LastCall=new();
    internal RouteTrace(Sys4Vm vm)
    {
        this.vm=vm;
        observer=(script,i)=>{
            if(!ReferenceEquals(script,current)){if(current!=null)scriptLast[current]=Count-1;current=script;}
            if(i.Opcode<OpcodeLimit)lastAt[i.Opcode]=Count;
            var slot=(int)(Count&((1<<RingBits)-1));ringOffsets[slot]=i.ByteOffset;ringOpcodes[slot]=(ushort)Math.Min(i.Opcode,0xFFFF);
            if(i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==0)LastCall[i.Argument(0).RawValue]=i;
            Count++;};
        vm.ManagedInstruction+=observer;
    }
    private sealed class Identity:IEqualityComparer<Sys4Script>{public bool Equals(Sys4Script? x,Sys4Script? y)=>ReferenceEquals(x,y);public int GetHashCode(Sys4Script s)=>System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(s);}
    internal void Detach()=>vm.ManagedInstruction-=observer;
    internal bool Since(long mark,uint opcode)=>opcode<OpcodeLimit&&lastAt[opcode]>=mark;
    internal bool SampleThenDispatch(long mark)=>lastAt[0xFF]>=mark&&lastAt[0x100]>lastAt[0xFF];
    internal bool Ran(Sys4Script? script,long from)
    {
        if(script==null||from<0||from>Count)return false;
        if(ReferenceEquals(script,current)&&Count-1>=from)return true;
        return scriptLast.TryGetValue(script,out var at)&&at>=from;
    }
    // Diagnostics only: (offset, opcode) entries since mark while they are still in the ring; null when the window has been overwritten.
    internal IEnumerable<(int Offset,int Opcode)>? Window(long mark)
    {
        if(Count-mark>(1<<RingBits))return null;
        return Enumerable.Range(0,(int)Math.Max(0,Count-mark)).Select(k=>{var slot=(int)((mark+k)&((1<<RingBits)-1));return (ringOffsets[slot],(int)ringOpcodes[slot]);});
    }
    internal int CountSince(long mark,uint opcode)=>Window(mark)?.Count(x=>x.Opcode==opcode)??-1;
}

internal static class RouteKeys
{
    internal static int Bound(Sys4NativeDeviceInput keys,int action,string label)
    {
        for(var k=0;k<256;k++)if(keys.VirtualKeyBinding(k)==action)return k;
        throw new InvalidOperationException(label+" no virtual key is bound to action "+action);
    }
}

// Probe TableClickDriver: move to the point, wait until the script's own 0x12E sampled exactly that point and reported the expected entry, press, release after a
// 0x108 read, press again only after a further 0x108 read sampled the release. Bounded.
internal sealed class RouteTableClick
{
    private readonly int expected,clicks,offsetX,offsetY;private readonly int[] point;private readonly string label;
    private readonly Action<Sys4InputSnapshot>? applySnapshot;
    private int stage,passes,done;private long mark;
    internal readonly List<string> Events=new();
    internal bool Complete=>stage==4;
    // offsetX/offsetY: the script hit-tests cursor minus a panel origin (e.g. SELFONT 0x12E operands L411/L412 = cursor - G[FD493]/G[FD494]).
    internal RouteTableClick(string label,int[] point,int expectedEntry,int clickCount,Action<Sys4InputSnapshot>? applySnapshot=null,int offsetX=0,int offsetY=0){this.label=label;this.point=point;expected=expectedEntry;clicks=clickCount;this.applySnapshot=applySnapshot;this.offsetX=offsetX;this.offsetY=offsetY;}
    internal void Step(Sys4Vm vm,RouteTrace trace,int n,bool countAdministrativePass=true)
    {
        if(Complete)return;
        if(countAdministrativePass&&++passes>4000)throw new InvalidOperationException(label+" click stage "+stage+" not advanced within 4000 passes");
        void Snap(bool down)
        {
            var value=new Sys4InputSnapshot(true,down,false,false,point[0],point[1]);
            if(applySnapshot==null)vm.InputState.ApplyHostSnapshot(value);else applySnapshot(value);
        }
        switch(stage)
        {
            case 0:Snap(false);mark=trace.Count;stage=1;Events.Add(n+":move:"+point[0]+","+point[1]+":"+expected);break;
            case 1:
                if(trace.Since(mark,0x12e)&&vm.LastRectangleHitX==point[0]-offsetX&&vm.LastRectangleHitY==point[1]-offsetY)
                {
                    if(vm.LastRectangleHitResult!=expected)throw new InvalidOperationException(label+" 0x12E reports entry "+vm.LastRectangleHitResult+" instead of "+expected);
                    Snap(true);mark=trace.Count;stage=2;Events.Add(n+":press:"+(done+1));
                }
                break;
            case 2:if(trace.Since(mark,0x108)){Snap(false);mark=trace.Count;stage=3;done++;Events.Add(n+":release:"+done);}break;
            case 3:
                if(trace.Since(mark,0x108))
                {
                    if(done<clicks){Snap(true);mark=trace.Count;stage=2;Events.Add(n+":press:"+(done+1));}
                    else{stage=4;Events.Add(n+":done");}
                }
                break;
        }
    }
}

// Probe FieldKeySequence: fixed key actions, each pressed while the owner's lock local is 0, held until its own 0x100 dispatch ran, released, then one further 0x100
// (or 400 managed instructions, for a confirm that leaves the loop) before the next. Bounded.
internal sealed class RouteKeySequence
{
    private readonly string label;private readonly int[] actions;private readonly Sys4NativeDeviceInput keys;private readonly uint lockLocal;private readonly bool freshHeldPoll;
    private int at,passes,stage;private long mark;
    internal readonly List<string> Events=new();
    internal bool Complete=>at>=actions.Length;
    internal RouteKeySequence(string label,int[] actions,Sys4NativeDeviceInput keys,uint lockLocal=0x2F5A,bool freshHeldPoll=false){this.label=label;this.actions=actions;this.keys=keys;this.lockLocal=lockLocal;this.freshHeldPoll=freshHeldPoll;}
    internal void Step(Sys4Vm vm,RouteTrace trace,int n,bool countAdministrativePass=true)
    {
        if(Complete)return;
        if(countAdministrativePass&&++passes>20000)throw new InvalidOperationException(label+" action "+at+" not dispatched within 20000 passes");
        int L(uint k)=>vm.TryGetLocalInteger(k,out var v)?v:int.MinValue;
        if(stage==0)
        {
            if(L(lockLocal)!=0)return;
            var vk=RouteKeys.Bound(keys,actions[at],label);
            keys.CaptureVirtualKeyLevels(k=>k==vk);keys.QueueKeyDown(vk,false);mark=trace.Count;stage=1;
            Events.Add(n+":press:"+actions[at]+":vk"+vk+":focus"+L(0x2F57));return;
        }
        if(stage==1){if(freshHeldPoll?!trace.SampleThenDispatch(mark):!trace.Since(mark,0x100))return;keys.CaptureVirtualKeyLevels(_=>false);mark=trace.Count;stage=2;Events.Add(n+":release:"+actions[at]+":freshHeldPoll"+freshHeldPoll);return;}
        // Intermediate held actions must publish the release through FF/100
        // before a new press. Final confirms can leave the owner's loop, so
        // retain the established callback/managed-work completion rule there.
        if(freshHeldPoll&&at+1<actions.Length&&!trace.SampleThenDispatch(mark))return;
        if(!trace.Since(mark,0x100)&&trace.Count-mark<=400)return;
        Events.Add(n+":done:"+actions[at]+":focus"+L(0x2F57)+":cursor"+L(0x2F77)+","+L(0x2F78));
        at++;stage=0;
    }
}

// Probe MenuFocusDriver: move a script menu's focus local to the target entry by keys (directions 2,1,0,3 tried in that order, a direction kept while it moves the
// focus), then Enter (action 4). Bounded at 24 presses.
internal sealed class RouteMenuFocus
{
    private readonly string label;private readonly int target;private readonly uint focusLocal,lockLocal;private readonly Sys4NativeDeviceInput keys;
    private RouteKeySequence? current;private bool confirming;private int tried,presses,before;
    private readonly int[] order={2,1,0,3};
    internal readonly List<string> Events=new();
    internal bool Complete{get;private set;}
    internal RouteMenuFocus(string label,int target,uint focusLocal,uint lockLocal,Sys4NativeDeviceInput keys){this.label=label;this.target=target;this.focusLocal=focusLocal;this.lockLocal=lockLocal;this.keys=keys;}
    internal void Step(Sys4Vm vm,RouteTrace trace,int n,bool countAdministrativePass=true)
    {
        if(Complete)return;
        int L(uint k)=>vm.TryGetLocalInteger(k,out var v)?v:int.MinValue;
        if(current!=null&&!current.Complete){current.Step(vm,trace,n,countAdministrativePass);if(!current.Complete)return;}
        if(current!=null)
        {
            var focus=L(focusLocal);Events.Add(n+":"+(confirming?"confirm":"move")+":"+(confirming?4:order[tried%4])+":"+before+"->"+focus);
            current=null;
            if(confirming){Complete=true;return;}
            if(focus==before)tried++;
        }
        if(++presses>24)throw new InvalidOperationException(label+" focus "+L(focusLocal)+" did not reach "+target+" within 24 presses");
        before=L(focusLocal);confirming=before==target;
        current=new RouteKeySequence(label,new[]{confirming?4:order[tried%4]},keys,lockLocal);
        current.Step(vm,trace,n,countAdministrativePass);
    }
}

// Probe FieldKeyDriver: FIELD's keyboard cursor approach. Directions are learned from one press each (the free cell cursor locals 0x2F77/0x2F78), the cursor is
// stepped greedily (Manhattan distance) to the target entry's cell and Enter confirms; a refused confirm or an unreachable target moves on to the next candidate.
// Acceptance is judged by the actor's participant cell; Enter on an attackable enemy opens SELACT instead (attackEntered). Bounded.
internal sealed class RouteFieldKeys
{
    private readonly string label;private readonly IReadOnlyList<int> targets;private readonly IReadOnlyDictionary<int,int[]> cells;private readonly Sys4NativeDeviceInput keys;private readonly Func<Sys4Vm,int[]> actorCell;
    private int targetAt;private int Target=>targets[targetAt];
    private readonly Dictionary<int,int[]> learned=new();
    private int stage,passes,pending=-1,presses,stalls,settle;private bool released;private long mark,dispatchMark;private int[]? before,settleFrom;
    internal readonly List<string> Events=new();
    internal bool Complete=>stage==3;
    internal long ConfirmTraceIndex{get;private set;}=-1;
    internal int AcceptedTarget{get;private set;}=-1;
    internal bool AttackEntered{get;private set;}
    internal Func<long,bool>? attackEntered;
    internal readonly List<int> RefusedTargets=new();
    internal RouteFieldKeys(string label,IReadOnlyList<int> targets,IReadOnlyDictionary<int,int[]> cells,Sys4NativeDeviceInput keys,Func<Sys4Vm,int[]> actorCell)
    {if(targets.Count==0)throw new ArgumentException("no candidate");this.label=label;this.targets=targets;this.cells=cells;this.keys=keys;this.actorCell=actorCell;}
    private void NextTarget(string why)
    {
        RefusedTargets.Add(Target);Events.Add("skip:"+Target+":"+why);
        if(++targetAt>=targets.Count)throw new InvalidOperationException(label+" no candidate accepted ("+why+"; refused "+string.Join(",",RefusedTargets)+")");
        stage=1;stalls=0;presses=0;
    }
    private static int Focus(Sys4Vm vm)=>vm.TryGetLocalInteger(0x2F57,out var f)?f:int.MinValue;
    private static int[] Cursor(Sys4Vm vm)=>new[]{vm.TryGetLocalInteger(0x2F77,out var x)?x:int.MinValue,vm.TryGetLocalInteger(0x2F78,out var y)?y:int.MinValue};
    internal void Step(Sys4Vm vm,RouteTrace trace,int n,bool countAdministrativePass=true)
    {
        if(Complete)return;
        if(countAdministrativePass&&++passes>20000)throw new InvalidOperationException(label+" stage "+stage+" not advanced within 20000 passes");
        if(pending>=0)
        {
            if(!released){if(!trace.Since(mark,0x100))return;keys.CaptureVirtualKeyLevels(_=>false);released=true;dispatchMark=trace.Count;return;}
            if(!trace.Since(dispatchMark,0x100)&&!(pending==4&&trace.Count-dispatchMark>400))return;
            var focus=Focus(vm);var cell=Cursor(vm);
            Events.Add(n+":"+(pending==4?"confirm":"step")+":"+Target+":a"+pending+":focus"+focus+":cell"+cell[0]+","+cell[1]+":cd"+trace.CountSince(mark,0xCD)+":dispatch"+trace.CountSince(mark,0x100));
            if(pending!=4&&before!=null&&!learned.ContainsKey(pending))learned[pending]=new[]{cell[0]-before[0],cell[1]-before[1]};
            pending=-1;
            if(stage==2)
            {
                var moved=actorCell(vm);var want=cells[Target];
                if(moved[0]==want[0]&&moved[1]==want[1]){AcceptedTarget=Target;stage=3;}
                else{stage=4;settle=0;settleFrom=moved;}
            }
            return;
        }
        if(stage==4)
        {
            var moved=actorCell(vm);var want=cells[Target];
            if(moved[0]==want[0]&&moved[1]==want[1]){AcceptedTarget=Target;stage=3;Events.Add(n+":settled:"+Target+":after"+settle);return;}
            if(attackEntered!=null&&attackEntered(ConfirmTraceIndex)){AcceptedTarget=Target;AttackEntered=true;stage=3;Events.Add(n+":attack:"+Target+":after"+settle);return;}
            if(countAdministrativePass&&++settle>3000)NextTarget("actor did not reach the target within 3000 passes (at "+moved[0]+","+moved[1]+", started at "+settleFrom![0]+","+settleFrom[1]+")");
            return;
        }
        if(vm.TryGetLocalInteger(0x2F5A,out var lockValue)&&lockValue!=0)return;
        var now=Focus(vm);var at=Cursor(vm);var goal=cells[Target];
        if(stage==0)
        {
            var untried=Enumerable.Range(0,4).Where(a=>!learned.ContainsKey(a)).DefaultIfEmpty(-1).First();
            if(untried>=0){Press(trace,untried,at);return;}
            stage=1;
        }
        if(stage==1)
        {
            if(now==Target){stage=2;Press(trace,4,at);ConfirmTraceIndex=trace.Count;return;}
            int Dist(int[] c)=>Math.Abs(c[0]-goal[0])+Math.Abs(c[1]-goal[1]);
            var best=learned.Where(p=>p.Value[0]!=0||p.Value[1]!=0).Select(p=>(Action:p.Key,Next:Dist(new[]{at[0]+p.Value[0],at[1]+p.Value[1]})))
                .OrderBy(p=>p.Next).ThenBy(p=>p.Action).DefaultIfEmpty((Action:-1,Next:int.MaxValue)).First();
            if(best.Action<0||best.Next>=Dist(at)){if(++stalls>4){NextTarget("no learned action approaches it from focus "+now);return;}}
            if(++presses>64){NextTarget("not reached within 64 presses");return;}
            Press(trace,best.Action<0?0:best.Action,at);
        }
    }
    private void Press(RouteTrace trace,int action,int[] cell)
    {
        var vk=RouteKeys.Bound(keys,action,label);
        keys.CaptureVirtualKeyLevels(k=>k==vk);keys.QueueKeyDown(vk,false);
        mark=trace.Count;pending=action;before=cell;released=false;
    }
}
}
