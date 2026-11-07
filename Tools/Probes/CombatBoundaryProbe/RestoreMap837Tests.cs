using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;
using Kamidori.Vfs;
internal static class RestoreMap837Tests
{
    internal static void Run(Sys4NativeLoadPreparation733 preparation,Sys4NativeRestoreCaller788 caller,Sys4NativeBgmFadeManager.Snapshot730 music,
        Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,Sys4CanonicalFonts.CatalogInputs catalog,string output)
    {
        int checks=0;void Check(bool c,string why){checks++;if(!c)throw new InvalidDataException("Map837: "+why);}
        void Refuse(Action a,string why){bool refused=false;try{a();}catch(InvalidOperationException){refused=true;}Check(refused,why);}
        Check(preparation.SavedMode834==Sys4CanonicalRestoreModes837.Map&&Sys4CanonicalRestoreModes837.RequireSaved(preparation)==2,"independent raw Map mode/source admission");
        Check(!Sys4CanonicalRestoreModes837.Supported(0)&&Sys4CanonicalRestoreModes837.Supported(Sys4CanonicalStoryRestoreProfile891.Mode)&&!Sys4CanonicalRestoreModes837.Supported(5)&&Sys4CanonicalRestoreModes837.Supported(4),"only explicit source-proven modes admitted;mode1also requires the separate pinned profile");
        using var c=Sys4CanonicalRestoreClient832.Prepare(preparation,caller,music,sound,files,catalog);
        var vm=c.Session.Core.Vm;int savedDays=preparation.SavedDays834!.Value;
        Check(c.Game.HasCanonicalSession&&ReferenceEquals(c.Game.ActiveVm,vm)&&c.Game.NativeInputOrdinal==0,"one canonical Map owner, unused input epoch");
        Check(Sys4CanonicalRestoreModes837.Ready(2,c.First.Trace)&&!Sys4CanonicalRestoreModes837.Ready(3,c.First.Trace),"complete first Map frame at its authored idle");
        var receipt=new Sys4CanonicalRestoreOutcome834(c);receipt.RequireReady();checks++;
        vm.SetGlobalInteger(0,3);Refuse(receipt.RequireReady,"changed Map mode refuses before handover");vm.SetGlobalInteger(0,2);
        vm.SetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,savedDays+1);Refuse(receipt.RequireReady,"changed Map day refuses before handover");vm.SetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,savedDays);
        Check(preparation.SavedMode834==2&&preparation.SavedDays834==savedDays,"raw witnesses do not alias reconstructed VM");receipt.RequireReady();checks++;
        Refuse(c.Game.ValidateNativeSavePolicy,"Map writer remains refused");Refuse(()=>vm.StepFrame(),"public incomplete-candidate execution remains refused");
        string hash=Convert.ToHexString(SHA256.HashData(c.Session.RestoreFirstFrame828.Span)).ToLowerInvariant();
        File.WriteAllText(Path.Combine(output,"restore-map839-first.json"),JsonSerializer.Serialize(new{c.First.CompleteFrameCount,c.First.MaximumFrameMilliseconds,
            frames=c.First.CompleteFrames.Select(f=>new{f.Poll,f.Presents,f.Milliseconds,source=f.Trace.ActiveScriptName,f.Trace.StopOpcode,f.Trace.StopByteOffset})},new JsonSerializerOptions{WriteIndented=true}));
        var selection=c.Session.RestoreFontSelection838!;int preparedExtensions=selection.Extensions.Count;
        int initialOccurrences=c.Session.Creator.ConsumedOccurrenceCount;
        Check(c.Session.RestoreLiteralTargets842>0,"restored literal transition target planner joined before action");
        var selector=c.Session.Closure.Values.Single(s=>s.LogicalId=="SELSTAGE.BIN").Script;
        Check(selector.TryGetInstruction(0x4D8C,out var preview),"authenticated selector preview site");
        var previewResources=c.Session.Closure.Values.SelectMany(s=>s.Script.Instructions).Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(0).RawValue==preview.Argument(1).RawValue&&i.Argument(1).Type==0&&i.Argument(1).RawValue!=0).Select(i=>unchecked((int)i.Argument(1).RawValue)).Distinct().ToArray();
        Check(previewResources.Length>0&&previewResources.All(id=>c.Session.Cold.Loader!.HasVariant(id,0,false)),"every authored Town-selector preview variant is cold-prepared without requiring future SIINIT writes");
        Check(preparedExtensions>0,"cold preparation extends the reached font region before ordinary input");
        Check(c.TransitionMusic851 is {Started:>0}&&c.RetainedTransitionSe851>0,"source-derived transition music and literal menu SE prepare on the same Sound owner before input");
        int adopted851=c.Sound.Streams.Adopted,rebuilt853=c.Sound.Streams.Rebuilt;
        var input=Sys4InputSnapshot.AvailableIdle;var run=System.Diagnostics.Stopwatch.StartNew();int passes=0,complete=0;double maximum=0;
        var samples=new List<object>();bool settled=false,armed=false;int mark=0;
        object? last=null;List<string>? events=null;
        var flow=new List<object>();int? rootResume=vm.NativeSavedResumeByte717(0);
        int I(uint cell)=>vm.ReadReplayOperand698(new Sys4Argument(3,cell));
        var beforeState=new{mode=I(0),townPermission=I(0x3614),townPermissionWritten=vm.TryGetGlobalInteger(0x3614,out _),townType=I(0x13E93D),currentTown=I(0x3612),region=I(0x428E)};
        vm.ObserveScriptOnManagedPath(selector);
        var rootScript=preparation.ReadPinnedSource788("SYSTEM4.BIN");
        object? rootInstruction=rootResume.HasValue&&rootScript.TryGetInstruction(rootResume.Value,out var ri)?new{ri.ByteOffset,ri.Opcode,args=ri.Arguments.Select(a=>new{a.Type,a.RawValue})}:null;
        int continuation=Sys4Vm.SavedCallerContinuation848(rootScript,rootResume!.Value,17567,3);
        Check(continuation>rootResume.Value&&rootScript.TryGetInstruction(continuation,out _),"saved root call consumes decoded opcode and operand words on child return");
        Refuse(()=>Sys4Vm.SavedCallerContinuation848(rootScript,rootResume.Value,17568,3),"foreign saved child refused");
        Refuse(()=>Sys4Vm.SavedCallerContinuation848(rootScript,rootResume.Value,17567,0),"unreached dispatch progress refused");
        Refuse(()=>Sys4Vm.SavedCallerContinuation848(rootScript,continuation,17567,3),"non-call saved continuation refused");
        vm.ManagedInstruction+=(source,i)=>{
            bool modeWrite=i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(0).RawValue==0;
            var id=c.Session.Closure.Values.FirstOrDefault(s=>ReferenceEquals(s.Script,source));
            if(flow.Count<256&&(modeWrite||i.Opcode==3||i.Opcode==2))
                flow.Add(new{source=id?.LogicalId,at=i.ByteOffset,opcode=i.Opcode,modeWrite,beforeMode=vm.TryGetGlobalInteger(0,out int m)?m:-1,args=i.Arguments.Select(a=>new{a.Type,a.RawValue}).ToArray()});
        };
        var reads850=new System.Collections.Concurrent.ConcurrentQueue<object>();
        Action<VfsEntry> observer850=e=>reads850.Enqueue(new{pass=passes,elapsedMs=run.Elapsed.TotalMilliseconds,e.LogicalId,e.Length,thread=System.Threading.Thread.CurrentThread.ManagedThreadId});
        if(VfsEntry.DiagnosticReadObserver850!=null)throw new InvalidOperationException("VFS diagnostic observer already owned.");
        VfsEntry.DiagnosticReadObserver850=observer850;
        c.Sound.EnableLoadTrace(()=>(passes,0));
        try
        {
            using var tour=new CanonicalMap681(vm,snapshot=>input=snapshot,_=>{},_=>{},startsInMap:true){TraceClicks847=true};
            events=tour.Events;
            while(run.Elapsed.TotalSeconds<15)
            {
                var watch=System.Diagnostics.Stopwatch.StartNew();var tick=c.Game.Tick(c.Game.CanonicalWorkPending?default:input);var t=tick.Trace;passes++;
                last=new{source=t.ActiveScriptName,t.StopByteOffset,t.StopOpcode,t.StopLabel,flags=vm.NativeHostFlagsA5198,gate=vm.NativeHostField635D8,mode=I(0),townPermission=I(0x3614),region=I(0x428E),returnDepth=vm.NativeRestoreCallerDepth815};
                if(tick.Status!=GameTickStatus.Advanced)throw new InvalidOperationException("Map838ordinary action stopped: "+t.ActiveScriptName+"/"+t.StopByteOffset+"/"+t.StopOpcode+"/"+t.StopLabel);
                var gate=c.Game.CanonicalWorkPending?(Sys4CanonicalFrameHost.GatedResult?)null:c.Game.PresentCanonicalFrame();
                if(gate.HasValue){double ms=watch.Elapsed.TotalMilliseconds;complete++;maximum=Math.Max(maximum,ms);if(complete<=64||ms>16.67)samples.Add(new{ms,source=t.ActiveScriptName,t.StopOpcode,t.StopByteOffset,complete=true});}
                if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||Sys4CanonicalFrameHost.IsBlockedHostPass(t)){System.Threading.Thread.Sleep(1);continue;}
                tour.Step(t);
                if(t.FrameExecutedInstructionCount==0&&t.StopLabel=="native-short-sleep-pending")System.Threading.Thread.Sleep(1);
                if(!tour.Completed)continue;
                if(!armed){c.Session.BeginNextNativeRestoreWitness829();mark=c.Session.RestoreNativePresents827;armed=true;continue;}
                if(!Sys4CanonicalRestoreModes837.Ready(3,t)||c.Session.RestoreNativePresents827<=mark||c.Session.RestoreFirstFrame828.Length==0)continue;
                settled=true;break;
            }
        }
        finally
        {
            if(ReferenceEquals(VfsEntry.DiagnosticReadObserver850,observer850))VfsEntry.DiagnosticReadObserver850=null;
            File.WriteAllText(Path.Combine(output,"restore-map838-action.json"),JsonSerializer.Serialize(new{settled,passes,complete,maximum,preparedExtensions,afterExtensions=selection.Extensions.Count,beforeState,rootResume,rootInstruction,flow,last,events,samples},new JsonSerializerOptions{WriteIndented=true}));
            File.WriteAllText(Path.Combine(output,"restore-map850-reads.json"),JsonSerializer.Serialize(new{reads=reads850.ToArray(),sound=c.Sound.LoadSamples,adoptedBefore=adopted851,adoptedAfter=c.Sound.Streams.Adopted,rebuiltBefore=rebuilt853,rebuiltAfter=c.Sound.Streams.Rebuilt,outcomes=c.Sound.Streams.Outcomes.ToArray(),preparedMusicIds=c.TransitionMusicIds851},new JsonSerializerOptions{WriteIndented=true,IncludeFields=true}));
        }
        Check(settled,"ordinary source-proven Map navigation reaches a fresh settled Town frame");
        Check(vm.TryGetGlobalInteger(0,out int afterMode)&&afterMode==3&&vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out int afterDays)&&afterDays==savedDays,"authored Map→Town action preserves saved day");
        Check(selection.Extensions.Count==preparedExtensions,"ordinary Map navigation requires no deferred font graph extension");
        Check(c.Session.Creator.ConsumedOccurrenceCount>initialOccurrences,"authored selector/transition consumes this restored fresh occurrence allocator");
        Check(vm.DevelopmentMapSavePolicyBound849,"conditional automatic-save pre-IO refusal policy is bound;selected action need not trigger it");
        Check(reads850.IsEmpty,"ordinary Map-to-Town action performs no deferred VFS entry reads");
        Check(c.Sound.Streams.Adopted>adopted851&&c.Sound.Streams.Rebuilt==rebuilt853,"authored Town music adopts its prepared owned stream without codec-worker reconstruction in the action");
        var first=new {source=c.First.Trace.ActiveScriptName,c.First.Trace.StopOpcode,c.First.Trace.StopByteOffset,c.First.Polls,c.First.CompleteFrameCount,c.First.Milliseconds,c.First.MaximumFrameMilliseconds,
            sha256=hash,frames=c.First.CompleteFrames.Select(f=>new{f.Poll,f.Presents,f.Milliseconds,source=f.Trace.ActiveScriptName,f.Trace.StopOpcode,f.Trace.StopByteOffset,f.AutomaticDraw})};
        c.Dispose();Check(c.Lifetime.Complete&&!c.Game.HasCanonicalSession&&c.Sound.Retired729,"Map graph/Sound/Timing retirement");
        File.WriteAllText(Path.Combine(output,"restore-map837.json"),JsonSerializer.Serialize(new{status="PASS_PRIVATE_MAP_CONSTRUCTION_AND_OUTCOME",checks,mode=preparation.SavedMode834,days=savedDays,c.SourceInstructions,first,retirement=c.Lifetime.Stages,
            scope="Genuine pinned Map02 with synthetic constructor/music/shared-map caller; independent raw mode/day receipt, same canonical first frame/GameSession, changed-outcome/public-step/writer refusal and retirement. Actual Title/Unity/ordinary action/native/persistence/performance acceptance remains separate."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS837 Map Mode raw outcome/same canonical owner/first frame/guards/retirement: {checks} checks");
    }
}
