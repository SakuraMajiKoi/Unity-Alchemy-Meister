#nullable enable
using System;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Input only, for tests in a restored session: the routes of the 964 player
// runs, which the headless probe runs too (--drive-route964). None of them
// writes a global value except the lost map, which says so.

// One click or right click without a table: moved, held, released, six deciding
// passes each. An idle place is one authored short sleep that repeats.
// STUDIO, TOWN and FIELD read the buttons only in their 50 ms callback (0xCC). In the player six passes last about 17 ms,
// so a press is held for a time as well. Without it the script never sees most of these presses.
internal sealed class CanonicalPress964
{
    private const int Hold=6;internal const double HoldMs=120;private readonly System.Diagnostics.Stopwatch part=new System.Diagnostics.Stopwatch();
    internal const int Idle=60;
    private readonly Action<Sys4InputSnapshot> input;private int left,x,y,same;private bool right;private string place="";
    internal CanonicalPress964(Action<Sys4InputSnapshot> input){this.input=CanonicalInputTimes963.Watch(input);}
    internal bool Busy=>left>0;internal int Same=>same;
    internal void Start(bool rightButton,int atX=4,int atY=4){right=rightButton;x=atX;y=atY;left=3*Hold;same=0;part.Restart();Show();}
    private void Show()=>input(left==0?Sys4InputSnapshot.AvailableIdle:new Sys4InputSnapshot(true,!right&&left>Hold&&left<=2*Hold,right&&left>Hold&&left<=2*Hold,false,x,y));
    // True after Idle passes at one place without a press of its own.
    internal bool Settled(Sys4VmTrace t)
    {
        if(left>0)
        {
            if(left%Hold==1){if(part.Elapsed.TotalMilliseconds<HoldMs)return false;part.Restart();} // The last pass of each of the three parts: before, down, after.
            left--;Show();return false;
        }
        string now=t.StopOpcode==0xC8?t.ActiveScriptName+"@"+t.StopByteOffset.ToString("X"):"";
        if(now.Length==0||now!=place){place=now;same=0;return false;}
        return ++same>=Idle;
    }
    internal static bool Deciding(Sys4VmTrace t)=>!(Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t));
}
// The repeated right click of the Party (963) and save (956) routes: before, down, after; each part eight passes and the time above.
// Without the time a click can count twice: once in the page that it closes and once in the Town behind it, which opens the page again.
internal sealed class CanonicalRightClick964
{
    private const int Part=8;private readonly Action<Sys4InputSnapshot> input;private readonly System.Diagnostics.Stopwatch part=new System.Diagnostics.Stopwatch();private int held;
    internal CanonicalRightClick964(Action<Sys4InputSnapshot> input){this.input=input;}
    internal bool Busy=>held!=0;internal void Reset()=>held=0;
    internal void Step()
    {
        if(held%Part==Part-1){if(part.Elapsed.TotalMilliseconds<CanonicalPress964.HoldMs)return;part.Restart();}else if(held==0)part.Restart();
        held=(held+1)%(3*Part);input(new Sys4InputSnapshot(true,false,held/Part==1,false,4,4));
    }
}
// 966: one turn of the wheel upwards at a waiting story line opens the message log; a right click closes it, and the same line waits again.
// The host delivers a turn once: Once() gives the snapshot of the next pass.
internal sealed class CanonicalStoryWheel966
{
    private const string Log="HISTORY.BIN",Waiting="native-message-wait-pending";
    private readonly Sys4Vm vm;private readonly CanonicalPress964 press;private readonly System.Diagnostics.Stopwatch clock=new System.Diagnostics.Stopwatch();
    private Sys4InputSnapshot input=Sys4InputSnapshot.AvailableIdle;private int stage,completions,offset;private string script="";
    internal double OpenMs{get;private set;}=-1;internal bool Completed=>stage==4;
    internal CanonicalStoryWheel966(Sys4CanonicalSession session){vm=session.Core.Vm;press=new CanonicalPress964(snapshot=>input=snapshot);}
    internal Sys4InputSnapshot Once(){var now=input;if(now.WheelDelta!=0)input=Sys4InputSnapshot.AvailableIdle;return now;}
    internal void Step(Sys4VmTrace t)
    {
        if(Completed)return;
        if(stage>0&&vm.NativeMessageWaitCompletions!=completions)throw new InvalidOperationException("The message advanced under its log.");
        if(stage==0)
        {
            if(t.StopLabel!=Waiting)return;
            completions=vm.NativeMessageWaitCompletions;offset=t.StopByteOffset;script=t.ActiveScriptName??"";
            input=new Sys4InputSnapshot(true,false,false,false,4,4,wheelDelta:120);clock.Restart();stage=1;return;
        }
        if(stage==1)
        {
            if(OpenMs<0&&t.ActiveScriptName==Log&&t.StopOpcode==0xC8)OpenMs=clock.Elapsed.TotalMilliseconds;
            if(!CanonicalPress964.Deciding(t)||!press.Settled(t))return;
            if(t.ActiveScriptName!=Log)throw new InvalidOperationException("The wheel opened "+t.ActiveScriptName+", not the message log.");
            press.Start(true);stage=2;return;
        }
        press.Settled(t);if(press.Busy||t.StopLabel!=Waiting)return;
        if(t.StopByteOffset!=offset||t.ActiveScriptName!=script)throw new InvalidOperationException("Another line waits after the log.");
        stage=4;
    }
}
// Every message of a story is acknowledged once, by one owned mouse event pair as the live window delivers it.
internal sealed class CanonicalMessages964
{
    private readonly Sys4CanonicalSession session;private int answered=-1;internal int Count{get;private set;}
    internal CanonicalMessages964(Sys4CanonicalSession session){this.session=session;}
    internal void Observe(Sys4VmTrace t)
    {
        var vm=session.Core.Vm;if(t.StopLabel!="native-message-wait-pending"||vm.NativeMessageWaitCompletions==answered)return;
        answered=vm.NativeMessageWaitCompletions;Count++;session.RestoreDeviceInput788!.QueueMouseMessage(0,true);session.RestoreDeviceInput788.QueueMouseMessage(0,false);
    }
}
// 971, test state and no input: SYSTEM4.BIN@13E0 calls this scene with this event (FEC10) in place of the one of the Town's row. For sections
// that no known offer reaches, like SC1010 1016 and 1019. Afterwards it only watches: the first line that the message text wraps.
internal sealed class CanonicalStoryEvent971
{
    internal const string Flag="--canonical-story-event971=";internal readonly int Scene,Event;private Sys4Vm? vm;private string show="";private int size;
    internal bool Called{get;private set;}internal string FirstWrap{get;private set;}="none";internal int FirstSize{get;private set;}
    internal CanonicalStoryEvent971(string value){var part=value.Split(':');if(part.Length!=2)throw new ArgumentException("Story event 971 is <scene>:<event>.");Scene=int.Parse(part[0],System.Globalization.CultureInfo.InvariantCulture);Event=int.Parse(part[1],System.Globalization.CultureInfo.InvariantCulture);}
    internal static CanonicalStoryEvent971? Read(string[] args){var all=args.Where(x=>x.StartsWith(Flag,StringComparison.Ordinal)).ToArray();return all.Length==0?null:new CanonicalStoryEvent971(all.Single().Substring(Flag.Length));}
    internal int Wraps=>((Sys4NativeAdvText)vm!.NativeAdvText!).WrapCount;internal int StepsBehindUnits=>((Sys4NativeAdvText)vm!.NativeAdvText!).FontStepsBehindUnits971;
    internal void Attach(Sys4Vm value){vm=value;vm.ManagedInstruction+=Observe;}internal void Detach(){if(vm!=null)vm.ManagedInstruction-=Observe;}
    private void Observe(Sys4Script script,Sys4Instruction i)
    {
        if(!Called&&i.ByteOffset==0x13E0&&i.Opcode==3&&vm!.NativeRestoreActiveSource857=="SYSTEM4.BIN"){Called=true;vm.SetGlobalInteger(i.Argument(0).RawValue,Scene);vm.SetGlobalInteger(0xFEC10,Event);}
        else if(i.Opcode==0x6E&&FirstWrap=="none"){Watch();show=vm!.NativeRestoreActiveSource857+"@"+i.ByteOffset.ToString("X");size=vm.TextState.FontSize;}
    }
    internal void Watch(){if(FirstWrap=="none"&&show.Length>0&&Wraps>0){FirstWrap=show;FirstSize=size;}}
}
// From the idle Town: one of its rows. Row 5 returns to SYSTEM4, which opens the
// Workshop. Row 0 of original save 5 calls story 10175; its messages are
// acknowledged, a place that it opens is left by a right click, and the route
// ends in the idle Town behind it.
internal sealed class CanonicalTravel964:IDisposable
{
    internal const int StoryRow=0,WorkshopRow=5;private const int PassLimit=60000,PressLimit=16; // Bounds of a broken route, not native times.
    private readonly Sys4CanonicalSession session;private readonly Sys4Vm vm;private readonly RouteTrace trace;private readonly RouteTableClick click;
    private readonly CanonicalPress964 press;private readonly CanonicalMessages964 messages;private readonly bool story;private readonly CanonicalStoryEvent971? event971;private int passes,presses;
    internal bool Completed{get;private set;}internal int Messages=>messages.Count;internal int Presses=>presses;internal int Passes=>passes;
    internal CanonicalTravel964(Sys4CanonicalSession session,Action<Sys4InputSnapshot> input,bool story,CanonicalStoryEvent971? event971=null)
    {
        this.session=session;vm=session.Core.Vm;this.event971=event971;event971?.Attach(vm);this.story=story;trace=new RouteTrace(vm);press=new CanonicalPress964(input);messages=new CanonicalMessages964(session);
        if(!vm.TryGetGlobalInteger(0,out int mode)||mode!=Sys4CanonicalRestoreModes837.Town)throw new InvalidOperationException("Travel964 starts in a Town.");
        int row=2+(story?StoryRow:WorkshopRow);click=new RouteTableClick("Travel964",CanonicalWorkshop674.Point(L,row,0xB,0xF,0x19F,0x203,0x267),row,1,CanonicalInputTimes963.Watch(input));
        click.Step(vm,trace,0,false);
    }
    private int L(uint key)=>vm.TryGetLocalInteger(key,out int n)?n:vm.ReadReplayOperand698(new Sys4Argument(9,key));
    internal void Step(Sys4VmTrace t)
    {
        if(Completed)return;
        event971?.Watch();messages.Observe(t);if(!CanonicalPress964.Deciding(t))return;
        if(++passes>PassLimit)throw new InvalidOperationException("Travel964 did not finish: story="+story+" messages="+Messages+" presses="+presses+" at "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X"));
        if(!click.Complete){click.Step(vm,trace,passes);return;}
        if(!press.Settled(t))return;
        string at=t.ActiveScriptName??"";var stories=session.RestoredStory964;bool running=stories?.Running==true;
        if(at=="SYSTEM4.BIN")return;
        if(!running&&(story?stories?.Admitted.Count>0&&Sys4CanonicalRestoreModes837.Ready(event971==null?Sys4CanonicalRestoreModes837.Town:Sys4CanonicalRestoreModes837.Workshop871,t):Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Workshop871,t))){Completed=true;return;}
        if(++presses>PressLimit)throw new InvalidOperationException("Travel964 cannot leave "+at+"/"+t.StopByteOffset.ToString("X")+": story="+story);
        press.Start(at!="MES.BIN");
    }
    public void Dispose(){trace.Detach();event971?.Detach();}
}
// From the idle FIELD: its Party button (entry 10), the page with its text, and back by a right click.
internal sealed class CanonicalFieldPage964:IDisposable
{
    private const int PassLimit=6000;private readonly Sys4Vm vm;private readonly RouteTrace trace;private readonly RouteTableClick click;private readonly CanonicalPress964 press;private int passes,presses;
    internal bool Completed{get;private set;}internal bool Opened=>OpenMs>0;internal double OpenMs{get;private set;}
    internal CanonicalFieldPage964(Sys4CanonicalSession session,Action<Sys4InputSnapshot> input)
    {
        vm=session.Core.Vm;trace=new RouteTrace(vm);press=new CanonicalPress964(input);
        click=new RouteTableClick("FieldPage964",CanonicalPartyEntry623.ReadFieldPoint(vm,10),10,1,CanonicalInputTimes963.Watch(input));click.Step(vm,trace,0,false);
    }
    internal void Step(Sys4VmTrace t)
    {
        if(Completed||!CanonicalPress964.Deciding(t))return;
        if(++passes>PassLimit)throw new InvalidOperationException("FieldPage964 did not finish at "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X"));
        bool page=t.ActiveScriptName=="FELLOW.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0xEC0);
        if(page&&!Opened)OpenMs=CanonicalInputTimes963.Since(CanonicalInputTimes963.LastPress);
        if(!click.Complete){click.Step(vm,trace,passes);return;}
        if(!press.Settled(t))return;
        if(Opened&&t.ActiveScriptName=="FIELD.BIN"){Completed=true;return;}
        if(++presses>8)throw new InvalidOperationException("FieldPage964 cannot leave "+t.ActiveScriptName);
        press.Start(t.ActiveScriptName!="MES.BIN");
    }
    public void Dispose()=>trace.Detach();
}
// A lost map in a restored FIELD, up to scenario 11911 and SYSTEM4's opcode 009.
// Test state, as in --restored-play963 24:lost: the party is handed to the other
// side, which the stage counts as lost, and the opponents get the rules of one
// that walks to its nearest enemy. FIELD's own AI and scripts do the rest.
internal sealed class CanonicalLostMap964:IDisposable
{
    internal const int Scenario=11911;
    private const uint Active=0x53C16,Category=0x60CAE,Rule=0x61ED8,Methods=0x14D09E;private const int Units=48,Rules=400,RuleLength=50,NearestEnemy=6,PageEvery=40;
    private readonly Sys4CanonicalSession session;private readonly Sys4Vm vm;private readonly Action<Sys4InputSnapshot> input;private readonly CanonicalPress964 press;private readonly CanonicalMessages964 messages;
    private Sys4Script? live;private Sys4ResolvedScript? field;private CanonicalDebugAutoPlay670? auto;private int pages;
    internal bool InScenario=>session.RestoredStory964?.Running==true;internal bool Reached=>session.RestoredStory964?.Admitted.Contains(Scenario)==true;internal int Messages=>messages.Count;
    internal CanonicalLostMap964(Sys4CanonicalSession session,Action<Sys4InputSnapshot> input){this.session=session;vm=session.Core.Vm;this.input=input;press=new CanonicalPress964(input);messages=new CanonicalMessages964(session);vm.ManagedInstruction+=Find;}
    private void Find(Sys4Script source,Sys4Instruction i){if(i.ByteOffset!=0x5284||i.Opcode!=0xC8)return;live=source;vm.ManagedInstruction-=Find;}
    private int G(uint k)=>vm.TryGetGlobalInteger(k,out int n)?n:0;
    private bool Walks(int row){for(int e=0;e<RuleLength;e++){int m=G(Methods+(uint)(row*RuleLength+e));if(m==0)return false;if(m==NearestEnemy)return true;}return false;}
    internal void Step(Sys4VmTrace t)
    {
        if(InScenario){messages.Observe(t);return;}
        if(auto==null)
        {
            if(live==null||!Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Field855,t))return;
            var own=session.Closure[17735];field=ReferenceEquals(live,own.Script)?own:new Sys4ResolvedScript(own.NumericId,own.LogicalId,live);
            int walks=Enumerable.Range(0,Rules).First(Walks);
            foreach(int n in Enumerable.Range(1,Units).Where(n=>(G(Active+(uint)n)&1)!=0&&G(Category+(uint)n)==2))vm.SetGlobalInteger(Rule+(uint)n*3,walks);
            auto=new CanonicalDebugAutoPlay670(vm,field,3,3,true,input,_=>{},_=>{});auto.Begin(t);return;
        }
        if(!auto.Completed)auto.Step(t);
        // The pages of the raised values and of the reward wait for a click.
        if(t.ActiveScriptName is "SHOWGROW.BIN" or "REWARD.BIN"){if(!CanonicalPress964.Deciding(t))return;if(press.Busy)press.Settled(t);else if(++pages%PageEvery==0)press.Start(false);}
    }
    public void Dispose(){vm.ManagedInstruction-=Find;auto?.Dispose();}
}
}
