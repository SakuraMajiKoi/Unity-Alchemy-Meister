using System.Text.Json;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

internal static class CanonicalFirstBattle587Tests
{
    private sealed class Harness:IDisposable
    {
        internal readonly CanonicalGameStart585Tests.Harness H=new();
        internal readonly List<Sys4InputSnapshot> Inputs=new();internal readonly List<string> Order=new();
        internal readonly Sys4NativeDeviceInput Device=new(false,false);
        internal readonly Sys4ResolvedScript Aim;
        internal readonly CanonicalFirstBattleRoute587 Route;
        internal int Frames=1;internal uint Flags=8;internal int Policies;
        internal Sys4Vm Vm=>H.Vm;
        internal Harness(bool stopAtFirstField=false)
        {
            var raw=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(raw,0);raw[0x20]=0x1c;
            var script=new Sys4Script(Sys4Header.Parse(raw),new[]{new Sys4Instruction(0x488,0x135,"owned latch",new[]{new Sys4Argument(3,90),new Sys4Argument(0,0)}),new Sys4Instruction(0x490,2,"return",Array.Empty<Sys4Argument>())},0x494);
            Aim=new(17524,"AIM.BIN",script);
            Route=new(Vm,Device,new[]{Aim},Aim,()=>{Policies++;Order.Add("policy");},value=>{Inputs.Add(value);Order.Add("input");},()=>H.Start.Callbacks,()=>Flags,()=>Frames,stopAtFirstField);
        }
        internal void ToField()
        {
            foreach(uint i in new uint[]{0x31,0x32,0x33,0x35})Vm.SetLocalInteger(i,0);Vm.SetLocalInteger(0x39,21);Vm.SetLocalInteger(0x3a,34);
            Route.BeginFromVerifiedTitleHover(H.Start.Trace(),21,34);H.Start.Callbacks++;Vm.SetLocalInteger(0x35,1);Route.Step(H.Start.Trace());
            H.Start.Callbacks++;Route.Step(H.Start.Transition());Flags=0;Route.Step(H.Start.Idle());H.FillMenu();
            for(int i=0;i<64;i++)Route.Step(H.Start.Idle());
            H.Start.Callbacks++;Vm.SetLocalInteger(0x3ed,Route.Start!.X);Vm.SetLocalInteger(0x3ee,Route.Start.Y);Route.Step(H.Start.Idle());
            H.Start.Callbacks++;Vm.SetLocalInteger(0x3f2,1);Route.Step(H.Start.Idle());Vm.SetLocalInteger(0x3f4,1);Vm.SetLocalInteger(0x3f7,0);
            Route.Step(H.Transition());Flags=0;Route.Step(H.Start.Idle());
            Vm.StartRootScript(Aim.Script,"AIM.BIN");Vm.InputState.ApplyHostSnapshot(new Sys4InputSnapshot(true,false,false,false,71,83));
            Route.Step(H.Start.Trace("AIM.BIN",0x3fc));Vm.StepFrame(1);Route.Step(H.Start.Trace("AIM.BIN",0x3fc));
            Vm.SetLocalInteger(0x2ee4,24);
            for(uint q=0;q<24;q++)
            {
                for(uint k=0;k<4;k++)Vm.SetLocalInteger(0xfa4+4*q+k,k==1||k==3?10:0);
                Vm.SetLocalInteger(4+q,q==22||q==23?100:1000+(int)q*20);Vm.SetLocalInteger(0x7d4+q,q==23?210:200);
            }
            Route.Step(H.Start.Trace("FIELD.BIN",0x5284));
        }
        public void Dispose()=>Route.Dispose();
    }
    internal static void Run(string output)
    {
        int checks=0;var refusals=new List<string>();void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("FirstBattle587: "+name);}
        using var h=new Harness();h.ToField();
        Check(h.Route.Current==CanonicalFirstBattleRoute587.Stage.Battle&&h.Route.Startup.Completed&&h.Route.Start!.Completed&&h.Route.Arrival!.Completed,"sameVM composite traverses all verified startup/Start/arrival controllers");
        Check(h.Policies==1&&h.Order.Take(4).SequenceEqual(new[]{"input","input","policy","input"}),"creation capability enabled exactly between TITLErelease and Start hover");
        Check(h.Inputs.Count==8&&h.Inputs.Select(x=>x.PhysicalLeftButtonDown).SequenceEqual(new[]{true,false,false,true,false,true,false,false}),"TITLE2/Start3/AIM2/FIELDtutorial1 pointer intent sequence retained across phases");
        Check(h.Inputs[^1].CursorX==105&&h.Inputs[^1].CursorY==215&&h.Vm.InputState.CursorX==71&&!h.Vm.InputState.PhysicalLeftButtonDown,"first FIELD route step uses same-pass staged sink without mutating VM input");
        Check(h.Route.Battle!=null&&h.Route.HasSubscription&&!h.Route.Arrival!.SubscriptionActive,"AIM subscription detached before battle route observer takes ownership");
        int before=h.Route.BattlePasses;h.Route.Step(h.H.Start.Empty());h.Route.Step(h.H.Start.Trace(label:"movie-host-work",executed:0));
        Check(h.Route.BattlePasses==before,"composite excludes empty and blocked movie passes from battle decisions");
        int staged=h.Inputs.Count,frames=h.Vm.FrameCount;
        for(int i=0;i<40001;i++)h.Route.Step(h.H.Start.Trace("OWNED.BIN",1,0xc8,label:"native-timed-text-pending",reason:Sys4VmStopReason.Waiting,executed:0));
        Check(h.Route.BattlePasses==before&&h.Inputs.Count==staged&&h.Vm.FrameCount==frames,"passive battle polls retain pointer/input/VM state and do not spend battle guard");
        h.Route.Step(h.H.Start.Trace("OWNED.BIN",1,0xc8,label:"native-message-wait-requested"));
        for(int i=0;i<40;i++)h.Route.Step(h.H.Start.Trace("OWNED.BIN",1,0xc8,label:"native-message-wait-pending"));
        h.Route.Step(h.H.Start.Trace("OWNED.BIN",1,0xc8,label:"native-message-wait-completed"));
        // Native owner stores a bit mask, not a queue length. In this fixture's
        // press-edge profile down sets bit0 and release is intentionally ignored.
        Check(h.Device.QueuedMouseEdges==1u&&h.Route.Arrival!.MessageClicks==1,"shared message state remains live during battle stage with logical left edge bit0");
        try{h.Route.Step(h.H.Start.Trace(reason:Sys4VmStopReason.Completed));throw new Exception("Expected terminal refusal");}catch(InvalidOperationException e){refusals.Add(e.ToString());Check(e.Message.Contains("terminal"),"unexpected terminal pass fails closed");}
        Check(h.Route.Current==CanonicalFirstBattleRoute587.Stage.Failed&&!h.Route.HasSubscription,"composite failure detaches every owned observer");h.Dispose();h.Dispose();
        using var disposed=new Harness();disposed.ToField();disposed.Dispose();Check(!disposed.Route.HasSubscription,"explicit idempotent disposal detaches battle route observer");
        using var prefix=new Harness(true);prefix.ToField();
        Check(prefix.Route.Completed&&prefix.Route.Arrival!.Completed&&prefix.Route.Battle==null,"explicit menu prefix stops at first FIELD without a battle controller");
        Check(prefix.Inputs.Count==7&&!prefix.Route.HasSubscription,"prefix preserves startup inputs and detaches before any tutorial move");
        File.WriteAllText(Path.Combine(output,"firstbattle587.json"),JsonSerializer.Serialize(new{status="PASS",checks,refusals,scope="Synthetic composed startup-to-firstFIELD boundary, actual owned managed AIM bit event and FIELDtutorial sink; ownership/message-state/phase sequencing and detach. Full battle/return/Unity/native assets/timing not exercised."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} composed first-battle controller boundary checks");
    }
}
