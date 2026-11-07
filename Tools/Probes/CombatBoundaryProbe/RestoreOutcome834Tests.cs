using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
internal static class RestoreOutcome834Tests
{
    internal static void Run(Sys4CanonicalRestoreClient832 client,string output)
    {
        int checks=0;void Check(bool c,string why){checks++;if(!c)throw new InvalidDataException("Outcome834: "+why);}
        void Refuse(Action a,string why){bool no=false;try{a();}catch(InvalidOperationException){no=true;}Check(no,why);}
        var vm=client.Session.Core.Vm;var p=client.Preparation834;
        Check(p.SavedMode834==3&&p.SavedDays834==0,"independent admitted original raw-word mode/day witnesses");
        var receipt=new Sys4CanonicalRestoreOutcome834(client);var second=new Sys4CanonicalRestoreOutcome834(client);
        long frames=vm.FrameCount;uint random=vm.RandomState;ulong time=client.Session.Clock!.Time;
        receipt.RequireReady();receipt.RequireReady();
        Check(vm.FrameCount==frames&&vm.RandomState==random&&client.Session.Clock.Time==time&&client.Game.NativeInputOrdinal==0,"validation performs no VM/input/clock/RNG progression");
        Exception? other=null;var thread=new Thread(()=>{try{receipt.RequireReady();}catch(Exception error){other=error;}});thread.Start();thread.Join();
        Check(other is InvalidOperationException,"foreign-thread receipt use rejected");
        other=null;thread=new Thread(()=>{try{new Sys4CanonicalRestoreOutcome834(client);}catch(Exception error){other=error;}});thread.Start();thread.Join();
        Check(other is InvalidOperationException,"foreign-thread receipt construction rejected");
        // Fixture-owned mutation/reset only. Never production state rollback.
        vm.SetGlobalInteger(0,4);Check(p.SavedMode834==3,"raw saved witness never aliases mutable VM cells");Refuse(receipt.RequireReady,"changed candidate mode refuses");vm.SetGlobalInteger(0,3);
        vm.SetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,1);Check(p.SavedDays834==0,"raw saved day remains immutable");Refuse(receipt.RequireReady,"changed candidate day refuses");vm.SetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,0);
        receipt.RequireReady();receipt.Claim();Check(receipt.Claimed&&client.HandoffClaimed834,"claim consumes shared client authority");
        Refuse(receipt.Claim,"same receipt cannot claim twice");Refuse(second.Claim,"a second receipt cannot claim same client twice");
        Refuse(()=>new Sys4CanonicalRestoreOutcome834(client),"claimed client cannot mint another valid receipt");
        Refuse(()=>vm.StepFrame(),"receipt never clears public candidate execution guard");Refuse(client.Game.ValidateNativeSavePolicy,"receipt never enables writing");
        File.WriteAllText(Path.Combine(output,"restore-outcome834.json"),JsonSerializer.Serialize(new{status="PASS_SELECTED_RAW_OUTCOME_RECEIPT",checks,mode=p.SavedMode834,days=p.SavedDays834,receipt.Claimed,
            scope="Genuine Town05/synthetic caller;rawpayload witnesses vs independently owned VM,nonmutating readiness,foreignthread/changedstate/duplicateclientclaim refusal;publicexecution/save guards retained. Positive continued input/retirement follows in same owned test. Not native/fulloutcome/activeUnityadoption proof."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS834 independent raw mode/day outcome receipt and unchanged/one-shot/thread/save guards");
    }
}
