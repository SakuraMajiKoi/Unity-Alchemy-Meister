using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
internal static class RestoreWorkshop871Tests
{
    internal static void Run(Sys4NativeLoadPreparation733 prep,Sys4NativeRestoreCaller788 caller,Sys4NativeBgmFadeManager.Snapshot730 music,Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,Sys4CanonicalFonts.CatalogInputs catalog,string output)
    {
        int checks=0;void Check(bool c,string why){checks++;if(!c)throw new InvalidDataException("Workshop871: "+why);}
        Check(prep.SavedMode834==Sys4CanonicalRestoreModes837.Workshop871&&prep.SavedDays834==0,"authenticated originalWorkshop32rawmode/day");
        void Probe(Sys4CanonicalRestoreProbe828.Result r)=>File.WriteAllText(Path.Combine(output,"restore-workshop871-first.json"),JsonSerializer.Serialize(new{r.CompleteFrameCount,r.MaximumFrameMilliseconds,r.Milliseconds,frames=r.CompleteFrames.Select(f=>new{f.Poll,f.Presents,f.Milliseconds,source=f.Trace.ActiveScriptName,f.Trace.StopOpcode,f.Trace.StopByteOffset}),last=r.Trace==null?null:new{source=r.Trace.ActiveScriptName,r.Trace.StopOpcode,r.Trace.StopByteOffset,r.Trace.StopLabel}},new JsonSerializerOptions{WriteIndented=true}));
        using var c=Sys4CanonicalRestoreClient832.Prepare(prep,caller,music,sound,files,catalog,observedFirst855:Probe);
        var vm=c.Session.Core.Vm;Check(Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Workshop871,c.First.Trace),"coherentWorkshopatnativeinputboundary");
        Check(c.Session.RestoreModeImagesPrepared823&&ReferenceEquals(c.Game.ActiveVm,vm)&&c.Game.NativeInputOrdinal==0,"singleWorkshopgraph/preparation/unusedepoch");
        var receipt=new Sys4CanonicalRestoreOutcome834(c);receipt.RequireReady();checks++;
        bool writer=false;try{c.Game.ValidateNativeSavePolicy();}catch(InvalidOperationException){writer=true;}Check(writer,"shipping writer remains refused");
        string firstHash=Convert.ToHexString(SHA256.HashData(c.Session.RestoreFirstFrame828.Span)).ToLowerInvariant();
        File.WriteAllBytes(Path.Combine(output,"restore-workshop871-first.rgba"),c.Session.RestoreFirstFrame828.ToArray());
        var input=Sys4InputSnapshot.AvailableIdle;var watch=System.Diagnostics.Stopwatch.StartNew();int complete=0,passes=0,mark=0;double maximum=0;bool settled=false,armed=false;var samples=new List<object>();object? last=null;
        try
        {
            using var action=new CanonicalRestoreWorkshop871(vm,prep.ReadPinnedSource788("STUDIO.BIN"),s=>input=s,()=>c.Session.RestoreNativePresents827);
            while(watch.Elapsed.TotalSeconds<15)
            {
                var frame=System.Diagnostics.Stopwatch.StartNew();var tick=c.Game.Tick(c.Game.CanonicalWorkPending?default:input);var t=tick.Trace;passes++;
                last=new{source=t.ActiveScriptName,t.StopOpcode,t.StopByteOffset,t.StopLabel};
                if(tick.Status!=GameTickStatus.Advanced)throw new InvalidOperationException("Restored Workshop action stopped: "+t.StopLabel);
                var gate=c.Game.CanonicalWorkPending?(Sys4CanonicalFrameHost.GatedResult?)null:c.Game.PresentCanonicalFrame();
                if(gate.HasValue){double ms=frame.Elapsed.TotalMilliseconds;complete++;maximum=Math.Max(maximum,ms);if(complete<=64||ms>16.67)samples.Add(new{ms,source=t.ActiveScriptName,t.StopOpcode,t.StopByteOffset});}
                if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||Sys4CanonicalFrameHost.IsBlockedHostPass(t)){System.Threading.Thread.Sleep(1);continue;}
                if(!action.Completed)action.Step(t);if(t.FrameExecutedInstructionCount==0&&t.StopLabel=="native-short-sleep-pending")System.Threading.Thread.Sleep(1);
                if(action.Completed&&!armed){c.Session.BeginNextNativeRestoreWitness829();mark=c.Session.RestoreNativePresents827;armed=true;continue;}
                if(armed&&Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Town,t)&&c.Session.RestoreNativePresents827>mark&&c.Session.RestoreFirstFrame828.Length>0){settled=true;break;}
            }
        }
        finally{File.WriteAllText(Path.Combine(output,"restore-workshop871-action.json"),JsonSerializer.Serialize(new{settled,passes,complete,maximum,samples,last},new JsonSerializerOptions{WriteIndented=true}));}
        Check(settled,"ordinaryWorkshopreturn reaches freshTowninput");
        Check(vm.TryGetGlobalInteger(0,out int mode)&&mode==Sys4CanonicalRestoreModes837.Town,"authoredWorkshoptoTownmode transition");
        Check(vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out int days)&&days==prep.SavedDays834,"raw saved day unchanged");
        File.WriteAllBytes(Path.Combine(output,"restore-workshop871-town.rgba"),c.Session.RestoreFirstFrame828.ToArray());
        c.Dispose();Check(c.Lifetime.Complete&&!c.Game.HasCanonicalSession&&c.Sound.Retired729,"allWorkshopownersretirethroughGameSession");
        File.WriteAllText(Path.Combine(output,"restore-workshop871.json"),JsonSerializer.Serialize(new{status="PASS_PRIVATE_WORKSHOP_AND_ACTION",checks,firstHash,mode,days,scope="Selected genuineWorkshop32 with synthetic constructor/music/shared caller;private canonical GameSession/firstframe/ordinaryreturntoTown. No TitleUI/adoption/Unity/physical/native/allprofiles/persistence/writing/performance acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS871 privateWorkshop firstframe/ordinaryTownreturn/guards/retirement:{checks} checks");
    }
}
