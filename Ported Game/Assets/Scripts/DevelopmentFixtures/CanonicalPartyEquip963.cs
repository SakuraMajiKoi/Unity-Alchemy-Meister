#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Test clocks only: when the Title first took input, and when the button last went down.
internal static class CanonicalInputTimes963
{
    internal static long TitleReady{get;private set;}internal static long LastTitle{get;private set;}internal static long LastPress{get;private set;}
    internal static void Title(){LastTitle=System.Diagnostics.Stopwatch.GetTimestamp();if(TitleReady==0)TitleReady=LastTitle;}
    internal static Action<Sys4InputSnapshot> Watch(Action<Sys4InputSnapshot> input)
    {
        bool down=false;
        return value=>{if(value.PhysicalLeftButtonDown&&!down)LastPress=System.Diagnostics.Stopwatch.GetTimestamp();down=value.PhysicalLeftButtonDown;input(value);};
    }
    internal static double Since(long from)=>from==0?throw new InvalidOperationException("Time963 has no start."):(System.Diagnostics.Stopwatch.GetTimestamp()-from)*1000.0/System.Diagnostics.Stopwatch.Frequency;
}
// Input only. The user's failed route of build 960B in a restored Town: right
// click, Party page, accessory tab, the ring's row, then the worn weapon is
// taken off, and back. The second process puts that weapon on again. Every
// accepted action plays the feedback movie of FELLOW@F2C0 (opcode 0x236).
internal sealed class CanonicalPartyEquip963:IDisposable
{
    internal const string Flag="--canonical-equip963="; // The item number of the accessory; read by the save test driver only.
    private const uint Roster=0x2D2843,Gear=0x63905,Stock=0x7EA4F,Assigned=0x318D48,Type=0x2DD428,Rows=0x3C9BD5;
    private const int FirstRow=26,VisibleRows=18,WeaponTab=16,AccessoryTab=17,WeaponSlot=44,AccessoryType=10,PassLimit=6000; // Bound of a broken route, not a native time.
    internal sealed class Action963
    {
        internal string Name{get;}internal int Item{get;}internal double AcceptedMs{get;}internal double IdleMs{get;}internal int Movies{get;}
        internal Action963(string name,int item,double acceptedMs,double idleMs,int movies){Name=name;Item=item;AcceptedMs=acceptedMs;IdleMs=idleMs;Movies=movies;}
    }
    private readonly Sys4CanonicalSession session;private readonly Sys4Vm vm;private readonly Action<Sys4InputSnapshot> input;private readonly RouteTrace trace;private readonly int ring,weaponOn;
    private RouteTableClick? click;private string pending="";private readonly CanonicalRightClick964 right;private int stage,passes,mark,item,slot,wanted,stock,assigned,movies,presses;private double accepted;private bool arming;
    internal bool Completed{get;private set;}internal List<Action963> Actions{get;}=new();internal byte[] Picture{get;private set;}=Array.Empty<byte>();
    internal int TakenOff{get;private set;}
    internal static int Option(string[] args)
    {
        var found=args.Where(a=>a.StartsWith(Flag,StringComparison.Ordinal)).ToArray();if(found.Length==0)return 0;
        if(found.Length!=1||!int.TryParse(found[0].Substring(Flag.Length),NumberStyles.None,CultureInfo.InvariantCulture,out int id)||id<=0||id>=2000)throw new ArgumentException("Equip963 needs one item number.");
        return id;
    }
    // weaponOn 0: equip the ring and take the weapon off. Otherwise the ring must be worn, and this weapon is put on again.
    internal CanonicalPartyEquip963(Sys4CanonicalSession session,Action<Sys4InputSnapshot> input,int ring,int weaponOn=0)
    {
        this.session=session;vm=session.Core.Vm;this.input=CanonicalInputTimes963.Watch(input);right=new CanonicalRightClick964(this.input);this.ring=ring;this.weaponOn=weaponOn;trace=new RouteTrace(vm);
        if(G(vm,0)!=Sys4CanonicalRestoreModes837.Town)throw new InvalidOperationException("Equip963 starts in a restored Town.");
        if(G(vm,Type+(uint)ring)!=AccessoryType)throw new InvalidOperationException("Equip963 item is no accessory.");
    }
    private static int G(Sys4Vm vm,uint key)=>vm.TryGetGlobalInteger(key,out int n)?n:0;
    private static int Worn(Sys4Vm vm,int slot)=>G(vm,Gear+(uint)(G(vm,Roster)*3+slot));
    // What the first process saves and the second one must find again. No spaces: the milestone runner checks its log text.
    internal static string State(Sys4Vm vm,int ring,int weapon)=>"member="+G(vm,Roster)+";worn="+Worn(vm,0)+","+Worn(vm,1)+","+Worn(vm,2)+";ring="+G(vm,Stock+(uint)ring)+"/"+G(vm,Assigned+(uint)ring)+";weapon="+weapon+":"+G(vm,Stock+(uint)weapon)+"/"+G(vm,Assigned+(uint)weapon);
    // The part that a save keeps. The selected member and the assigned counts belong to the open Party page: 0 after every load, original saves included.
    internal static string Saved(Sys4Vm vm,int member,int ring,int weapon)=>"member="+member+";worn="+string.Join(",",Enumerable.Range(0,3).Select(n=>G(vm,Gear+(uint)(member*3+n))))+";ring="+G(vm,Stock+(uint)ring)+";weapon="+weapon+":"+G(vm,Stock+(uint)weapon);
    internal static int Member(Sys4Vm vm)=>G(vm,Roster);
    private int L(uint key)=>vm.TryGetLocalInteger(key,out int n)?n:vm.ReadReplayOperand698(new Sys4Argument(9,key));
    private void Click(string why,int entry)
    {
        var point=CanonicalWorkshop674.Point(L,entry,1,5,0x195,0x1F9,0);point=new[]{point[0]+presses++%3,point[1]}; // The page hit-tests only after the pointer moved.
        click=new RouteTableClick("Equip963 "+why,point,entry,1,input);mark=session.RestoreNativePresents827;click.Step(vm,trace,passes,false);
    }
    private int Row(int id){int row=0;while(row<VisibleRows&&G(vm,Rows+(uint)row)!=id)row++;if(row==VisibleRows)throw new InvalidOperationException("Equip963 item "+id+" is not in the list.");return FirstRow+row;}
    private void Act(string name,int id,int target,int after,int entry)
    {pending=name;item=id;slot=target;wanted=after;stock=G(vm,Stock+(uint)id);assigned=G(vm,Assigned+(uint)id);movies=session.Movies!.Runtime.LoadCount;accepted=0;Click(name,entry);}
    internal void Step(Sys4VmTrace t)
    {
        if(Completed||Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
        if(++passes>PassLimit)throw new InvalidOperationException("Equip963 route did not finish: stage="+stage+" action="+pending+" worn="+Worn(vm,0)+","+Worn(vm,1)+" at "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X"));
        if(pending.Length!=0&&accepted==0&&Worn(vm,slot)==wanted)accepted=CanonicalInputTimes963.Since(CanonicalInputTimes963.LastPress);
        if(click!=null&&!click.Complete){click.Step(vm,trace,passes);return;}
        bool party=t.ActiveScriptName=="FELLOW.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0xEC0),town=Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Town,t);
        if(stage==0||stage==5) // Open the page by a right click, or leave it.
        {
            if(!right.Busy&&(stage==0?party:town)){input(Sys4InputSnapshot.AvailableIdle);if(stage==5){Completed=true;return;}stage=1;mark=session.RestoreNativePresents827;return;}
            if(right.Busy||party||town)right.Step();
            return;
        }
        if(!party||session.RestoreNativePresents827<=mark)return;
        if(pending.Length!=0)
        {
            int loaded=session.Movies!.Runtime.LoadCount-movies;if(accepted==0||loaded==0)return; // PassLimit ends a click without effect.
            int change=wanted==0?1:-1;
            if(loaded!=1||G(vm,Stock+(uint)item)!=stock+change||G(vm,Assigned+(uint)item)!=assigned-change)throw new InvalidOperationException("Equip963 "+pending+" changed another amount.");
            Actions.Add(new Action963(pending,item,accepted,CanonicalInputTimes963.Since(CanonicalInputTimes963.LastPress),loaded));pending="";
            if(stage==2){session.BeginNextNativeRestoreWitness829();arming=true;mark=session.RestoreNativePresents827;}
            return;
        }
        if(arming){if(session.RestoreFirstFrame828.Length==0)return;Picture=session.RestoreFirstFrame828.ToArray();arming=false;}
        if(weaponOn!=0)
        {
            if(stage==1){if(Worn(vm,1)!=ring||Worn(vm,0)!=0)throw new InvalidOperationException("Equip963 did not find the saved equipment.");Click("weapon tab",WeaponTab);stage=3;}
            else if(stage==3){stage=4;Act("weapon-on",weaponOn,0,weaponOn,Row(weaponOn));}
            else{right.Reset();stage=5;}
            return;
        }
        if(stage==1){if(Worn(vm,1)==ring)throw new InvalidOperationException("Equip963 ring is already worn.");Click("accessory tab",AccessoryTab);stage=6;}
        else if(stage==6){stage=2;Act("ring",ring,1,ring,Row(ring));}
        else if(stage==2){Click("weapon tab",WeaponTab);stage=3;}
        else if(stage==3){TakenOff=Worn(vm,0);if(TakenOff<=0)throw new InvalidOperationException("Equip963 member wears no weapon.");stage=4;Act("weapon-off",TakenOff,0,0,WeaponSlot);}
        else{right.Reset();stage=5;}
    }
    public void Dispose()=>trace.Detach();
}
}
