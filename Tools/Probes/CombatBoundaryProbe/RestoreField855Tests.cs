using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
internal static class RestoreField855Tests
{
    internal static void Run(Sys4NativeLoadPreparation733 prep,Sys4NativeRestoreCaller788 caller,Sys4NativeBgmFadeManager.Snapshot730 music,Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,Sys4CanonicalFonts.CatalogInputs catalog,string output)
    {
        int checks=0;void Check(bool c,string why){checks++;if(!c)throw new InvalidDataException("Field855: "+why);}
        Check(prep.SavedMode834==Sys4CanonicalRestoreModes837.Field855&&prep.SavedDays834==1,"authenticated original Field rawmode/day");
        void Probe(Sys4CanonicalRestoreProbe828.Result r)=>File.WriteAllText(Path.Combine(output,"restore-field855-first.json"),JsonSerializer.Serialize(new{r.CompleteFrameCount,r.MaximumFrameMilliseconds,r.Milliseconds,frames=r.CompleteFrames.Select(f=>new{f.Poll,f.Presents,f.Milliseconds,source=f.Trace.ActiveScriptName,f.Trace.StopOpcode,f.Trace.StopByteOffset}),last=r.Trace==null?null:new{source=r.Trace.ActiveScriptName,r.Trace.StopOpcode,r.Trace.StopByteOffset,r.Trace.StopLabel}},new JsonSerializerOptions{WriteIndented=true}));
        using var c=Sys4CanonicalRestoreClient832.Prepare(prep,caller,music,sound,files,catalog,observedFirst855:Probe);
        var vm=c.Session.Core.Vm;Check(Sys4CanonicalRestoreModes837.Ready(4,c.First.Trace),"coherent Field at nativeinput boundary");
        Check(c.Session.MapImages is {MapPrepared:true}&&ReferenceEquals(c.Game.ActiveVm,vm)&&c.Game.NativeInputOrdinal==0,"single Field graph/preparation/unusedepoch");
        var receipt=new Sys4CanonicalRestoreOutcome834(c);receipt.RequireReady();checks++;
        bool writer=false;try{c.Game.ValidateNativeSavePolicy();}catch(InvalidOperationException){writer=true;}Check(writer,"shipping writer remains refused");
        string firstHash=Convert.ToHexString(SHA256.HashData(c.Session.RestoreFirstFrame828.Span)).ToLowerInvariant();
        var input=Sys4InputSnapshot.AvailableIdle;var watch=System.Diagnostics.Stopwatch.StartNew();int complete=0,passes=0;double maximum=0;bool settled=false;var samples=new List<object>();object? last=null;
        CanonicalRestoreField855? observedAction=null;
        var field=prep.ReadPinnedSource788("FIELD.BIN");var phases=new List<CanonicalMinimapWitness863.Snapshot>();
        phases.Add(CanonicalMinimapWitness863.Capture(c.Session,field,output,"before"));
        try
        {
            using var action=new CanonicalRestoreField855(vm,field,s=>input=s,()=>c.Session.RestoreNativePresents827,phase=>phases.Add(CanonicalMinimapWitness863.Capture(c.Session,field,output,"phase"+phase)));
            observedAction=action;
            while(watch.Elapsed.TotalSeconds<15)
            {
                var frame=System.Diagnostics.Stopwatch.StartNew();var tick=c.Game.Tick(c.Game.CanonicalWorkPending?default:input);var t=tick.Trace;passes++;
                last=new{source=t.ActiveScriptName,t.StopOpcode,t.StopByteOffset,t.StopLabel};
                if(tick.Status!=GameTickStatus.Advanced)throw new InvalidOperationException("Restored Field action stopped: "+t.StopLabel);
                var gate=c.Game.CanonicalWorkPending?(Sys4CanonicalFrameHost.GatedResult?)null:c.Game.PresentCanonicalFrame();
                if(gate.HasValue){double ms=frame.Elapsed.TotalMilliseconds;complete++;maximum=Math.Max(maximum,ms);if(complete<=64||ms>16.67)samples.Add(new{ms,source=t.ActiveScriptName,t.StopOpcode,t.StopByteOffset});}
                if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||Sys4CanonicalFrameHost.IsBlockedHostPass(t)){System.Threading.Thread.Sleep(1);continue;}
                action.Step(t);if(t.FrameExecutedInstructionCount==0&&t.StopLabel=="native-short-sleep-pending")System.Threading.Thread.Sleep(1);
                if(action.Completed){settled=true;break;}
            }
        }
        finally{File.WriteAllText(Path.Combine(output,"restore-field855-action.json"),JsonSerializer.Serialize(new{settled,passes,complete,maximum,samples,last,phase=observedAction?.Phase,clickComplete=observedAction?.ClickComplete,drawPublication=observedAction?.ObservedDrawPublication},new JsonSerializerOptions{WriteIndented=true}));File.WriteAllText(Path.Combine(output,"minimap863-phases.json"),JsonSerializer.Serialize(phases,new JsonSerializerOptions{WriteIndented=true,IncludeFields=true}));}
        Check(settled,"ordinary minimap toggle and restore reaches fresh Field input");
        Check(phases.Count==3&&!phases[0].Hidden&&phases[1].Hidden&&!phases[2].Hidden,"both intermediate minimap states observed");
        Check(phases.All(p=>p.BackdropPresent&&p.SavedBackdropPresent&&p.CanvasDefined&&p.CanvasAllWhite),"saved background and authored opaque shared canvas survive reset");
        Check(phases[0].ActiveRecords>0&&phases[1].ActiveRecords==0&&phases[2].ActiveRecords==phases[0].ActiveRecords,"authored minimap records disappear and return");
        Check(phases[1].CanCheckUniformBackdrop&&phases[1].UniformBackdrop&&!phases[0].UniformBackdrop&&!phases[2].UniformBackdrop,"published hidden minimap region is the actual opaque background,then visible map returns");
        Check(vm.TryGetGlobalInteger(0,out int mode)&&mode==4,"raw saved Field mode unchanged after action");
        Check(vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out int days)&&days==prep.SavedDays834,"raw saved day unchanged after action");
        c.Dispose();Check(c.Lifetime.Complete&&!c.Game.HasCanonicalSession&&c.Sound.Retired729,"all Field owners retire through GameSession");
        File.WriteAllText(Path.Combine(output,"restore-field855.json"),JsonSerializer.Serialize(new{status="PASS_PRIVATE_FIELD_AND_ACTION",checks,firstHash,mode,days,scope="Selected genuine Field01 with synthetic constructor/music/shared-map caller;private canonical GameSession/frame/minimap toggle/restore. No TitleUI/adoption/Unity/physical/native/allprofiles/persistence/writing/performance acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS855 privateField firstframe/minimap toggle-restore/guards/retirement:{checks} checks");
    }
}
