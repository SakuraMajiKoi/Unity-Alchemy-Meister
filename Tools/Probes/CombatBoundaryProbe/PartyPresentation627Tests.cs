using System.Text.Json;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

internal static class PartyPresentation627Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);int checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("PartyPresentation627: "+why);}
        var traces=new CanonicalStartup583Tests.Harness();
        var wait=traces.Trace("FELLOW.BIN",0xEC0);
        var drawn=new Sys4CanonicalFrameHost.GatedResult(true,true,true,false);
        Check(!CanonicalPartyPresentation627.IsDrawn(false,wait,drawn),"draw before verified authored entry rejected");
        Check(!CanonicalPartyPresentation627.IsDrawn(true,wait,null),"blocked frame cannot reuse prior publication");
        Check(!CanonicalPartyPresentation627.IsDrawn(true,wait,new(true,true,false,true)),"requested dirty but undrawn frame cannot freeze prior FIELD image");
        Check(!CanonicalPartyPresentation627.IsDrawn(true,traces.Trace("FIELD.BIN",0x5284),drawn),"draw of preceding FIELD rejected");
        Check(!CanonicalPartyPresentation627.IsDrawn(true,traces.Trace("FELLOW.BIN",0xF08),drawn),"other input boundary rejected");
        Check(!CanonicalPartyPresentation627.IsDrawn(true,traces.Trace("FELLOW.BIN",0xEC0,op:0xA0),drawn),"offset alone is insufficient");
        Check(!CanonicalPartyPresentation627.IsDrawn(true,traces.Trace("FELLOW.BIN",0xEC0,reason:Sys4VmStopReason.Completed),drawn),"terminal pass rejected");
        Check(!CanonicalPartyPresentation627.IsDrawn(true,traces.Trace("FELLOW.BIN",0xEC0,label:"step-limit"),drawn),"instruction budget is not a native wait");
        Check(CanonicalPartyPresentation627.IsDrawn(true,wait,drawn),"actual draw at completed native wait admitted");
        Check(CanonicalPartyPresentation627.IsDrawn(true,traces.Trace("FELLOW.BIN",0xEC0,reason:Sys4VmStopReason.Waiting,label:"native-short-sleep-pending",executed:0),drawn),"actual frame draw while pending native wait admitted without extra VM instructions");
        Check(CanonicalPartyPresentation627.IsDrawn(true,wait,new(false,false,true,true)),"actual drew result is authoritative rather than inferred from request/dirty flags");
        File.WriteAllText(Path.Combine(output,"party-presentation627.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Synthetic observation predicate only: rejects stale/blocked/nondrawing/wrong script and waits for actual returned native draw. Does not prove complete Party pixels, GUI display or performance."}));
        Console.WriteLine($"PASS {checks} Party presentation observation checks");
    }
}
