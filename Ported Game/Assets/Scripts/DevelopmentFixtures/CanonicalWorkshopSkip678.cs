#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Opt-in input-only diagnostic. Never captures a dialogue frame or its text.
internal sealed class CanonicalWorkshopSkip678:IDisposable
{
    private readonly Sys4Vm vm;private readonly Sys4NativeDeviceInput device;private readonly Action<Sys4InputSnapshot> stage;
    private readonly Func<Sys4Script,string> name;private readonly Dictionary<string,Sys4Script> scripts=new(StringComparer.OrdinalIgnoreCase);
    private readonly Action<Sys4Script,Sys4Instruction> observer;private int phase,passes,callbacksBefore,readQueriesBefore,readQueriesAfter,skipsBefore;private int x,y;
    internal bool Completed{get;private set;}internal readonly List<string> Events=new();
    internal CanonicalWorkshopSkip678(Sys4Vm vm,Sys4NativeDeviceInput device,Action<Sys4InputSnapshot> stage,Func<Sys4Script,string> name)
    {
        this.vm=vm;this.device=device;this.stage=stage;this.name=name;
        observer=(s,i)=>{var n=name(s);if(!scripts.ContainsKey(n))scripts.Add(n,s);};vm.ManagedInstruction+=observer;
    }
    internal bool Observe(Sys4VmTrace t)
    {
        if(Completed)return false;
        if(phase==0)
        {
            if(t.ActiveScriptName!="SC1020.BIN"||t.StopLabel!="native-message-wait-pending")return false;
            if(!scripts.TryGetValue(t.ActiveScriptName,out var script)||!vm.MouseRegionState.LifecycleLatch)throw new InvalidOperationException("Skip678 missing authored region owner");
            bool SkipRegion(Sys4MouseRegion r)
            {
                var start=Sys4Header.Size+r.TertiaryTargetWordOffset*4;var body=script.Instructions.Where(i=>i.ByteOffset>=start).TakeWhile(i=>i.Opcode!=5).ToArray();
                return body.Any(i=>i.Opcode==0x1cb)&&body.Any(i=>i.Opcode==0x1ca);
            }
            var region=vm.MouseRegionState.Regions.Single(SkipRegion);
            x=region.X+(region.Right-region.X)/2;y=region.Y+(region.Bottom-region.Y)/2;
            if(vm.TextState.ReadTextSkipEnabled)throw new InvalidOperationException("Skip678 requires authored initial read-skip off");
            callbacksBefore=vm.NativeMessageRegionCallbacks;readQueriesBefore=vm.ReadTextSkipQueryCount;
            phase=1;Events.Add("source-derived Skip rectangle selected; no scene capture");
        }
        if(++passes>10000)throw new InvalidOperationException("Skip678 exceeded callback bound phase="+phase+" stop="+t.StopLabel);
        stage(new Sys4InputSnapshot(true,false,false,false,x,y));
        if(phase==1&&t.StopLabel=="native-message-wait-pending")
        {device.QueueMouseMessage(0,true);device.QueueMouseMessage(0,false);phase=2;Events.Add("Skip on click queued");return true;}
        if(phase==2&&vm.TextState.ReadTextSkipEnabled&&t.StopLabel=="native-message-wait-pending")
        {
            if(vm.NativeMessageRegionCallbacks<=callbacksBefore||vm.ReadTextSkipQueryCount<=readQueriesBefore)throw new InvalidOperationException("Skip678 on did not traverse native callback/query");
            readQueriesAfter=vm.ReadTextSkipQueryCount;device.QueueMouseMessage(0,true);device.QueueMouseMessage(0,false);phase=3;Events.Add("Skip on PASS; Skip off click queued");return true;
        }
        if(phase==3&&!vm.TextState.ReadTextSkipEnabled&&t.StopLabel=="native-message-wait-pending")
        {
            if(vm.ReadTextSkipQueryCount<=readQueriesAfter)throw new InvalidOperationException("Skip678 off did not query authored setting");
            // Native held action6 (0x40) uses the device test hook, not OS input.
            skipsBefore=vm.NativeMessageWaitSkips;device.CaptureKeyboard(0x40,0x40);phase=4;Events.Add("Skip off PASS; held native skip action queued");return true;
        }
        if(phase==4&&vm.NativeMessageWaitSkips>skipsBefore)
        {
            device.CaptureKeyboard(0,0);stage(Sys4InputSnapshot.AvailableIdle);Completed=true;vm.ManagedInstruction-=observer;
            Events.Add("native held skip bypassed a subsequent0x72; released; callbacks="+vm.NativeMessageRegionCallbacks);return false;
        }
        return true;
    }
    public void Dispose(){device.CaptureKeyboard(0,0);vm.ManagedInstruction-=observer;}
}
}
