using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
internal static class RestoreStoryOwned897Tests
{
    internal static void Run(Sys4NativeLoadPreparation733 preparation,Sys4NativeRestoreCaller788 caller,Sys4NativeBgmFadeManager.Snapshot730 music,Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,Sys4CanonicalFonts.CatalogInputs catalog,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Story897: "+why);}
        using var client=Sys4CanonicalRestoreClient832.Prepare(preparation,caller,music,sound,files,catalog,beforeFirst834:s=>{
            var field=s.Closure[Sys4CanonicalSaveListingGuard.Field].Script;var save=Sys4CanonicalSaveListingGuard.ValidateSource(field,s.Closure[Sys4CanonicalSaveListingGuard.Save]);
            s.RestoreInputBridge834!.EnableFieldGuard(s.Core.Vm,field);s.RestoreInputBridge834.EnableSaveListing(save);s.RestoreInputBridge834.SuppressEnteringConfirm834();
        },prepareHostInput834:true,story897:true,observedFirst855:r=>File.WriteAllText(Path.Combine(output,"story897-first.json"),JsonSerializer.Serialize(new{
            r.CompleteFrameCount,r.MaximumFrameMilliseconds,r.Milliseconds,frames=r.CompleteFrames.Select(s=>new{s.Poll,s.Milliseconds,s.Presents,s.AutomaticDraw,source=s.Trace.ActiveScriptName,s.Trace.StopOpcode,s.Trace.StopByteOffset,s.Trace.StopLabel}),scope="Every exported first64/allslow complete private first-frame costs,including failure;not normalUnity/native/2s/C3acceptance."})));
        var session=client.Session;var vm=session.Core.Vm;
        Check(client.Game.HasCanonicalSession&&ReferenceEquals(client.Game.ActiveVm,vm)&&client.Game.NativeInputOrdinal==0,"same single canonical GameSession with unused host input epoch");
        var receipt=new Sys4CanonicalRestoreOutcome834(client);long frames=vm.FrameCount;uint random=vm.RandomState;ulong time=session.Clock!.Time;
        receipt.RequireReady();receipt.RequireReady();
        Check(vm.FrameCount==frames&&vm.RandomState==random&&session.Clock.Time==time,"raw mode/day/ready receipt is nonmutating");
        bool refused=false;try{vm.StepFrame();}catch(InvalidOperationException){refused=true;}Check(refused,"public candidate guard remains enabled");
        var r=Sys4CanonicalRestoreStoryAction896.Run(session,client.First,r=>File.WriteAllText(Path.Combine(output,"story897-costs.json"),JsonSerializer.Serialize(new{r.CompleteFrameCount,r.MaximumFrameMilliseconds,r.Milliseconds,frames=r.Samples.Select(s=>new{s.Poll,s.Milliseconds,s.Presents,s.AutomaticDraw,source=s.Trace.ActiveScriptName,s.Trace.StopOpcode,s.Trace.StopByteOffset,s.Trace.StopLabel}),scope="Owned private GameSession costs;not normalUnity/native/2s/C3 acceptance."})),client.Game);
        Check(r.After==r.Before+1&&r.Settled&&client.Game.NativeInputOrdinal>0,"one GameSession native input acknowledgement reaches authored next wait");
        refused=false;try{receipt.RequireReady();}catch(InvalidOperationException){refused=true;}Check(refused,"advanced candidate cannot use stale pre-replacement receipt");
        client.Dispose();Check(client.Lifetime.Complete&&!client.Game.HasCanonicalSession&&client.Sound.Retired729&&vm.NativeRestoreFaulted817,"same composite GameSession/Session/Sound/Timing owner retired");
        File.WriteAllText(Path.Combine(output,"story897-owned.json"),JsonSerializer.Serialize(new{status="PASS_PRIVATE_GUARDED_STORY_GAMESESSION",checks,r.Before,r.After,r.Outcome,ordinal=client.Game.NativeInputOrdinal,retirement=client.Lifetime.Stages,scope="Original66/synthetic caller;normalGameSessionTick/Present/productioninputbridge/guard/receipt-before-progression/one ack/choice/retirement. ActualTitleUnityadoption/user/native/2s/persistence separate."}));
        Console.WriteLine($"PASS897 owned guarded story GameSession/receipt/input/choice/retirement:{checks}checks");
    }
}
