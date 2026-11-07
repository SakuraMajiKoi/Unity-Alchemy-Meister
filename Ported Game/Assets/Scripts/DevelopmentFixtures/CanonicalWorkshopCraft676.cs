#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Input-only safe Workshop command -> Sale tab -> Alchemy tab -> authored cancel.
// No crafting/stock mutations or Room/Gallery/Replay entry are requested.
internal sealed class CanonicalWorkshopCraft676:IDisposable
{
    private readonly Sys4Vm vm;private readonly Action<Sys4InputSnapshot> stage;private readonly Action<string> capture;private readonly Func<int> publications;private int publicationBefore;private readonly RouteTrace trace;
    private readonly Action<Sys4Script,Sys4Instruction> presentedInstruction;private int salePublish=-1,alchemyPublish=-1,returnPublish=-1,consumptions;
    private readonly Action<Sys4VmTrace> messages;private int initialDepth;
    private RouteTableClick? click;private int phase,passes,rightPasses,messagePasses;private int[] point={0,0};
    private readonly Dictionary<uint,int> stock=new();private int money;
    private readonly bool synthesize;private readonly bool requireTutorialConsumption;private int synthesized;private readonly List<(uint Item,int Before,int Delta)> commits=new();private readonly int firstQuantityEntry;
    internal bool Completed{get;private set;}internal readonly List<string> Events=new();internal Action<string>? Logged;
    internal int CommitCount919=>commits.Count;
    internal int TutorialConsumptions919=>consumptions;
    internal string LastImageSource919{get;private set;}="";
    internal int LastImageByte919{get;private set;}
    private int lastDepth919;
    internal string ReturnReadiness919=>"phase="+phase+" initialDepth="+initialDepth+" lastDepth="+lastDepth919+" returnPublish="+returnPublish+" publications="+publications()+" before="+publicationBefore+" yield="+vm.TimerState.HasYieldRequest+" longSleep="+vm.TimerState.NativeSleepPending+" shortSleep="+vm.TimerState.NativeShortSleepPending+" callback="+vm.NativeHostCallbackActive;
    internal CanonicalWorkshopCraft676(Sys4Vm vm,Action<Sys4InputSnapshot> stage,Action<string> capture,Func<int> publications,Sys4Script sale,Sys4Script alchemy,Sys4Script studio,Func<Sys4Script,string> name,Action<Sys4VmTrace> messages,bool synthesize=false,bool requireTutorialConsumption=true)
    {
        this.vm=vm;this.stage=stage;this.capture=capture;this.publications=publications;this.messages=messages;this.synthesize=synthesize;this.requireTutorialConsumption=requireTutorialConsumption;trace=new RouteTrace(vm);
        if(synthesize)
        {
            // ALCHEMY3DEC splits the minus rows from plus rows; 4318 onward uses modulo19.
            if(!alchemy.TryGetInstruction(0x3DEC,out var first)||first.Opcode!=0x5C||first.ArgumentCount!=3||first.Argument(0).Type!=9||first.Argument(0).RawValue!=35060||first.Argument(1).Type!=9||first.Argument(1).RawValue!=1015||first.Argument(2).Type!=0)
                throw new InvalidOperationException("Synthesis677 quantity-index source changed.");
            firstQuantityEntry=unchecked((int)first.Argument(2).RawValue);
        }
        var names=new Dictionary<Sys4Script,string>();
        presentedInstruction=(script,i)=>{
            if(!names.TryGetValue(script,out var role)){role=name(script);if(role.Length==0&&vm.IsExecutingScript(script))role=vm.NativeRestoreActiveSource857;names.Add(script,role);}
            if(i.Opcode is 0x1F9 or 0x249){LastImageSource919=role;LastImageByte919=i.ByteOffset;}
            if(synthesize&&ReferenceEquals(script,alchemy)&&i.Opcode==3&&i.Argument(0).Type==0&&i.Argument(0).RawValue==93)
            {var item=unchecked((uint)G(0x2D2846));commits.Add((item,G(0x7EA4F+item),G(0x2D2847)));Event("synthesis ADDITEM item="+item+" before="+G(0x7EA4F+item)+" delta="+G(0x2D2847));}
            if(phase==2&&role.StartsWith("SC",StringComparison.OrdinalIgnoreCase))returnPublish=-1;
            if(role.Equals("SC1020.BIN",StringComparison.OrdinalIgnoreCase)&&IsExpectedConsumption(script,i))
            {consumptions++;Event("authored SC1020 item16 consumption observed at1E308");}
            if(i.Opcode!=0x20C)return;
            if(ReferenceEquals(script,sale)&&salePublish<0)salePublish=publications();
            if(ReferenceEquals(script,alchemy)&&alchemyPublish<0)alchemyPublish=publications();
            if(phase==2&&IsStudioPublication920(vm,script,i,studio)&&returnPublish<0)returnPublish=publications();
        };
        vm.ManagedInstruction+=presentedInstruction;
    }
    private void Event(string s){Events.Add(s);Logged?.Invoke(s);}
    internal static bool IsStudioPublication920(Sys4Vm vm,Sys4Script executing,Sys4Instruction instruction,Sys4Script pinnedStudio)
        =>vm.IsExecutingScript(executing)&&vm.NativeRestoreActiveSource857=="STUDIO.BIN"&&instruction.Opcode==0x20C&&instruction.ArgumentCount==0&&
          pinnedStudio.TryGetInstruction(instruction.ByteOffset,out var expected)&&expected.Opcode==instruction.Opcode&&expected.ArgumentCount==0;
    private int L(uint a)=>vm.TryGetLocalInteger(a,out var v)?v:0;
    private int G(uint a)=>vm.TryGetGlobalInteger(a,out var v)?v:0;
    internal static bool IsExpectedConsumption(Sys4Script script,Sys4Instruction call)
    {
        bool Matches(int pc,uint op,params (int,uint)[] args)=>script.TryGetInstruction(pc,out var i)&&i.Opcode==op&&i.ArgumentCount==args.Length&&Enumerable.Range(0,args.Length).All(n=>i.Argument(n).Type==args[n].Item1&&i.Argument(n).RawValue==args[n].Item2);
        return call.ByteOffset==0x1E308&&call.Opcode==3&&call.ArgumentCount==1&&call.Argument(0).Type==0&&call.Argument(0).RawValue==93&&
            Matches(0x1E2D8,0x55,(3,0x2D2846),(0,16))&&Matches(0x1E2EC,0x51,(3,0x2D2847),(0,0),(0,1));
    }
    private static bool Idle(Sys4VmTrace t,string script,int pc)=>t.ActiveScriptName==script&&CanonicalRoutePass570.IsAuthoredShortSleep(t,pc);
    private void Click(int entry,bool studio,string label)
    {
        point=studio?CanonicalWorkshop674.Point(L,entry,0,0xCC,4,0x68,0x25C):CanonicalWorkshop674.Point(L,entry,1,5,405,505,0);
        click=new RouteTableClick(label,point,entry,1,stage);click.Step(vm,trace,passes);Event("click "+label+" entry="+entry);
    }
    internal void Begin(Sys4VmTrace t)
    {
        if(!Idle(t,"STUDIO.BIN",0x10C0))throw new InvalidOperationException("Craft676 must begin at verified Workshop boundary.");
        initialDepth=t.ExternalScriptDepth;
        // Domain2000 from GAMESTART/ALCHEMY item scan, retained619/620 evidence.
        for(uint n=0;n<2000;n++)if(vm.TryGetGlobalInteger(0x7EA4F+n,out var q))stock.Add(n,q);
        if(stock.TryGetValue(16,out var item16)&&(item16<0||item16>999))throw new InvalidOperationException("Craft676 initial item16 quantity is outside the verified ADDITEM consumption range.");
        if(!vm.TryGetGlobalInteger(0x7EA39,out money))throw new InvalidOperationException("Craft676 money owner is absent.");publicationBefore=publications();Click(2,true,"Workshop");
    }
    internal void Step(Sys4VmTrace t)
    {
        if(Completed)return;lastDepth919=t.ExternalScriptDepth;messages(t);
        if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||Sys4CanonicalMovieStack.IsBlockedHostPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
        if(++passes>50000)throw new InvalidOperationException("Craft676 input route exceeded bound phase="+phase+" script="+t.ActiveScriptName);
        if(Idle(t,"MES.BIN",0x1548))
        {
            if(messagePasses++==0)Event("opaque message caller="+(trace.LastCall.TryGetValue(13375,out var call)?call.ByteOffset.ToString("X"):"unknown"));
            var down=messagePasses%24>=8&&messagePasses%24<16;stage(new Sys4InputSnapshot(true,down,false,false,point[0],point[1]));return;
        }
        messagePasses=0;
        if(click!=null){click.Step(vm,trace,passes);if(click.Complete)click=null;return;}
        if(phase==1&&Idle(t,"STUDIO.BIN",0x10C0))throw new InvalidOperationException("Craft676 authored Synthesis entry returned before its interactive boundary.");
        if(phase==0&&Idle(t,"SALE.BIN",0xC2C))
        {if(salePublish<0||publications()<=salePublish||publications()<=publicationBefore)return;capture("workshop676-sale");Event("Sale entry PASS selection="+G(0xFD42F));phase=1;publicationBefore=publications();Click(1,false,"Synthesis tab");return;}
        if(phase==1&&Idle(t,"ALCHEMY.BIN",0xEE0))
        {if(alchemyPublish<0||publications()<=alchemyPublish||publications()<=publicationBefore)return;capture("workshop676-alchemy");Event("Alchemy entry PASS selection="+G(0xFD42F));publicationBefore=publications();phase=synthesize?3:2;return;}
        if(phase==3&&Idle(t,"ALCHEMY.BIN",0xEE0))
        {phase=4;Click(firstQuantityEntry,false,"first recipe quantity plus");return;}
        if(phase==4&&Idle(t,"ALCHEMY.BIN",0xEE0))
        {if(L(35055)<=0)throw new InvalidOperationException("Synthesis677 plus input did not produce positive authored selection total="+L(35055)+" recipe="+L(23051));Event("Synthesis677 selection total="+L(35055)+" recipe="+L(23051));phase=5;Click(4,false,"authored synthesis command");return;}
        if(phase==5&&Idle(t,"ALCHEMY.BIN",0xEE0))
        {if(commits.Count==0)throw new InvalidOperationException("Synthesis677 returned without an authored item commit.");Event("Synthesis677 native commit and notification return PASS count="+commits.Count);synthesized++;phase=2;return;}
        if(phase==2&&Idle(t,"ALCHEMY.BIN",0xEE0))
        {
            // ALCHEMY1158..11FC right press/release ->21F4 ->2214 writes GFD42F=-1.
            // STUDIO3 exits through its authored selector; no globals written by this fixture.
            var down=++rightPasses%24>=8&&rightPasses%24<16;stage(new Sys4InputSnapshot(true,false,down,false,point[0],point[1]));return;
        }
        if(phase==2&&Idle(t,"STUDIO.BIN",0x10C0))
        {
            // The source-proved C8@10C0 short wait is the Workshop input idle
            // (the same837 readiness contract used before session replacement).
            // It may be pending on a live raw clock. Requiring its absence
            // rejected an already returned, freshly published Workshop. Keep
            // long/yield/callback/depth/publication and full stock checks.
            if(t.ExternalScriptDepth!=initialDepth||returnPublish<0||publications()<=returnPublish||publications()<=publicationBefore||vm.TimerState.HasYieldRequest||vm.TimerState.NativeSleepPending||vm.NativeHostCallbackActive)return;
            if(requireTutorialConsumption?consumptions!=1:consumptions>1)throw new InvalidOperationException("Craft676 unexpected source-verified SC1020 item16 consumption count="+consumptions);
            var differences=new List<string>();
            for(uint n=0;n<2000;n++)
            {
                var expectedPresent=stock.TryGetValue(n,out var before);
                foreach(var commit in commits.Where(c=>c.Item==n))
                {
                    if(!expectedPresent||before!=commit.Before)throw new InvalidOperationException("Synthesis677 untracked pre-commit item change id="+n);
                    var sum=unchecked(before+commit.Delta);
                    // ADDITEM619 recovered wrap32/negative clamp/cap999. This fixture excludes
                    // the overflow-to-money branch; it needs its own integration case.
                    if(sum>999)throw new InvalidOperationException("Synthesis677 overflow-conversion case is outside this fixture.");
                    before=Math.Max(0,sum);expectedPresent=true;
                }
                if(n==16&&consumptions!=0){expectedPresent=true;before=Math.Max(0,before-consumptions);}
                var present=vm.TryGetGlobalInteger(0x7EA4F+n,out var q);if(present!=expectedPresent||present&&q!=before)differences.Add(n+":"+expectedPresent+"/"+before+"->"+present+"/"+q);
            }
            if(differences.Count!=0)throw new InvalidOperationException("Craft676 unexpected item changes(expectedPresence/value->actual): "+string.Join(",",differences));
            if(!vm.TryGetGlobalInteger(0x7EA39,out var afterMoney)||afterMoney!=money)throw new InvalidOperationException("Craft676 follow-up changed money.");
            if(synthesize){if(synthesized!=1)throw new InvalidOperationException("Synthesis677 route did not complete.");Event("Synthesis677 exact2000-item packet accounting PASS; money="+money+"->"+afterMoney);}
            stage(new Sys4InputSnapshot(true,false,false,false,point[0],point[1]));Event("Workshop return PASS; synthesized="+synthesize+" authoredCommitPackets="+commits.Count+" sourceVerifiedTutorialConsumptions="+consumptions+"; all2000 quantities/presence and money accounted");capture("workshop676-return");Completed=true;trace.Detach();vm.ManagedInstruction-=presentedInstruction;
        }
    }
    public void Dispose(){if(!Completed){trace.Detach();vm.ManagedInstruction-=presentedInstruction;}}
}
}
