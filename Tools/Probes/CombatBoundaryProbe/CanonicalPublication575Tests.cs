using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class CanonicalPublication575Tests
{
    internal static void Run(string output)
    {
        var checks=0;void Check(bool yes,string name){checks++;if(!yes)throw new InvalidOperationException("Publication575: "+name);}
        var order=new List<string>();var old=new Sys4CanonicalDeviceStack.PresentHooks{BeforePresent=()=>order.Add("borrowed-before"),Presented=(_,_)=>order.Add("borrowed-after")};
        var supplied=new Sys4CanonicalDeviceStack.PresentHooks{BeforePresent=()=>order.Add("capture"),Presented=(_,_)=>order.Add("upload")};
        var host=new Sys4CanonicalBootstrapClient.Host{PresentHooks=old,OriginProvenance="explicit projection test"};var copied=host.WithPresentation(supplied);
        Check(!ReferenceEquals(host,copied)&&!ReferenceEquals(old,copied.PresentHooks)&&!ReferenceEquals(supplied,copied.PresentHooks),"fresh outer record and composed hook object");
        Check(ReferenceEquals(host.PresentHooks,old)&&copied.OriginProvenance==host.OriginProvenance,"borrowed metadata intact");
        copied.PresentHooks.BeforePresent!();order.Add("native-present");copied.PresentHooks.Presented!(123,456);
        Check(string.Join(",",order)=="capture,borrowed-before,native-present,borrowed-after,upload","capture/native/publish order and original callbacks preserved");
        var observed=0;old.BeforePresent=()=>observed++;old.Presented=(_,_)=>observed++;order.Clear();copied.PresentHooks.BeforePresent!();copied.PresentHooks.Presented!(0,0);
        Check(observed==0&&string.Join(",",order)=="capture,borrowed-before,borrowed-after,upload","borrowed hook delegates snapshotted, not mutated or rebound during run");
        for(var stage=0;stage<4;stage++)
        {
            order.Clear();var fault=new InvalidOperationException("owned hook fault "+stage);
            void Call(int index,string name){order.Add(name);if(stage==index)throw fault;}
            var h=new Sys4CanonicalBootstrapClient.Host{PresentHooks=new(){BeforePresent=()=>Call(1,"before"),Presented=(_,_)=>Call(2,"after")}};
            var c=h.WithPresentation(new(){BeforePresent=()=>Call(0,"capture"),Presented=(_,_)=>Call(3,"upload")});
            Exception? actual=null;try{c.PresentHooks.BeforePresent!();order.Add("native");c.PresentHooks.Presented!(0,0);}catch(Exception e){actual=e;}
            Check(ReferenceEquals(actual,fault),"exact original failure propagated at hook stage "+stage);
            Check(string.Join(",",order)==new[]{"capture","capture,before","capture,before,native,after","capture,before,native,after,upload"}[stage],"later native/publication work suppressed at fault stage "+stage);
        }
        var bytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);bytes[0x20]=0x1c;
        var script=new Sys4Script(Sys4Header.Parse(bytes),new[]{new Sys4Instruction(60,2,"return",Array.Empty<Sys4Argument>())},64);
        var core=Sys4CanonicalSessionCore.Create(script,"OWNED_SETUP575.BIN",false,true,Sys4CanonicalSetupRange.Create);var range=(Sys4CanonicalSetupRange)core.RangeHost;
        Check(ReferenceEquals(range.ConfiguredViewState,core.ViewState)&&ReferenceEquals(range.NativeRecordRegistry,core.Registry),"setup capability preserves same core owners");
        foreach(var action in new Action[]{()=>range.SelectTarget(1),()=>range.UpdateRecordAndDraw(1,0,core.Manager),range.DrawOverlay,range.PublishTarget38,range.PresentBackbuffer})
        {var refused=false;try{action();}catch(InvalidOperationException){refused=true;}Check(refused,"setup-only capability refuses render/target/publication work");}
        Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"canonical-publication575.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Pure Host clone/composed callback order and fault cutoff, setup-only core identity/refusal; no native assets/device/Unity/performance acceptance."}));
        Console.WriteLine($"PASS {checks} publication composition/setup capability checks");
    }
}
