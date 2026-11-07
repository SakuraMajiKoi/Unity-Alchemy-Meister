using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
internal static class RestoreOwned832Tests
{
    internal static void Retirement(string output)
    {
        int checks=0;void Check(bool c,string why){checks++;if(!c)throw new InvalidDataException("Retirement832: "+why);}
        void Refuse(Action a,string why){bool no=false;try{a();}catch(InvalidOperationException){no=true;}Check(no,why);}
        for(int failed=-1;failed<3;failed++)
        {
            var calls=new List<int>();Action Step(int stage)=>()=>{calls.Add(stage);if(stage==failed)throw new InvalidOperationException("opaque supplied failure "+stage);};
            var r=new Sys4CanonicalRestoreClient832.Retirement(Step(0),Step(1),Step(2));
            if(failed<0){r.Run();r.Run();Check(r.Complete&&r.Failure==null&&calls.SequenceEqual(new[]{0,1,2}),"success order and no double disposal");}
            else
            {
                Refuse(r.Run,"supplied member failure surfaced");Check(!r.Complete&&r.Failure!=null&&calls.SequenceEqual(Enumerable.Range(0,failed+1)),"failure retains subsequent dependencies");
                int count=calls.Count;Refuse(r.Run,"failed retirement cannot retry");Check(calls.Count==count,"no member action repeated after failure");
            }
        }
        Sys4CanonicalRestoreClient832.Retirement? reentry=null;int after=0;
        reentry=new(()=>reentry!.Run(),()=>after++,()=>after++);Refuse(reentry.Run,"reentry rejected");Check(reentry.Failure!=null&&!reentry.Complete&&after==0,"reentry failure preserves dependent hosts");
        var prior=new Sys4CanonicalRestoreClient832.Retirement(()=>after++,()=>after++,()=>after++);
        prior.RetainPriorFailure(new InvalidOperationException("opaque construction cleanup failure"));Refuse(prior.Run,"known construction failure never retried");Check(after==0,"prior failure touches no members");
        File.WriteAllText(Path.Combine(output,"retirement832.json"),JsonSerializer.Serialize(new{status="PASS_RETIREMENT_ORDER_FAILURE_REENTRY",checks,scope="Pure supplied-action cases for success,every member failure,reentry,prior constructor cleanup failure and no retries. Not physical native device-error injection or rollback proof."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS832 ordered composite retirement/failure/reentry/no-retry guards");
    }
    internal static void Run(Sys4NativeLoadPreparation733 preparation,Sys4NativeRestoreCaller788 caller,Sys4NativeBgmFadeManager.Snapshot730 music,
        Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,Sys4CanonicalFonts.CatalogInputs catalog,string output)
    {
        using var client=Sys4CanonicalRestoreClient832.Prepare(preparation,caller,music,sound,files,catalog);
        // Independent retained same-profile baseline: Save831/VerifiedA/
        // townGame831/restore-session788-boundary.json (also unchanged832
        // default path). Actual Title's304123 belongs to another caller profile.
        const int SyntheticTownSourceInstructions=308311;
        File.WriteAllText(Path.Combine(output,"restore-owned832-observed.json"),JsonSerializer.Serialize(new{client.ExpectedDays,client.SourceInstructions,
            expectedInstructions=SyntheticTownSourceInstructions,hasGame=client.Game.HasCanonicalSession,soundRetired=client.Sound.Retired729,
            expectedProfile="Frozen831same genuine Town05/synthetic constructor+message/shared-map/catalogue caller"},new JsonSerializerOptions{WriteIndented=true}));
        RestoreFrame828Tests.Record(client.Session,preparation,client.First,output);
        if(client.ExpectedDays!=0||client.SourceInstructions!=SyntheticTownSourceInstructions||!client.Game.HasCanonicalSession||client.Sound.Retired729)
            throw new InvalidDataException("Owned832 selected input/initialization/host state mismatch:days="+client.ExpectedDays+" instructions="+client.SourceInstructions+" expected="+SyntheticTownSourceInstructions+" game="+client.Game.HasCanonicalSession+" soundRetired="+client.Sound.Retired729);
        RestoreOutcome834Tests.Run(client,output);
        RestoreGame831Tests.Run(client.Game,client.Session,client.First,output,true);
        client.Dispose();
        if(!client.Lifetime.Complete||client.Lifetime.Failure!=null||client.Game.HasCanonicalSession||!client.Sound.Retired729||!client.Lifetime.Stages.SequenceEqual(new[]{"session","sound","timing"}))
            throw new InvalidDataException("Owned832 physical graph/Sound/Timing retirement incomplete");
        File.WriteAllText(Path.Combine(output,"restore-owned832.json"),JsonSerializer.Serialize(new{status="PASS_OWNED_PRIVATE_RESTORED_GAMESESSION",client.ExpectedDays,client.SourceInstructions,retirement=client.Lifetime.Stages,soundRetired=client.Sound.Retired729,timingRetired=client.Lifetime.Complete,
            scope="Genuine Town05/synthetic constructor caller;single private client owns prepared canonical graph,physical Sound and raw Timing;sameGameSessionTick/Present/day/settledframe and ordered retirement. No activeTitle adoption/normalUnityUpdate/native/allerrorpath/persistence/2s/33ms acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS832 same restored GameSession owns and retires private canonical graph/Sound/Timing");
    }
}
