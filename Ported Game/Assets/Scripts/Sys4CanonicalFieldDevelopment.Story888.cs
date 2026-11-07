#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
internal static partial class Sys4CanonicalFieldDevelopment
{
    private static bool storyContinuation896;
    private sealed class StoryConstructionOwner888 : IDisposable
    {
        private static readonly System.Collections.Generic.List<StoryConstructionOwner888> retained=new();
        internal Sys4CanonicalSession? Session;
        internal Sys4CanonicalSoundHost? Sound;
        internal Sys4CanonicalGameSessionOwner? FrameOwner;
        private Sys4NativeTimingHost? timing;
        internal readonly Sys4CanonicalRestoreClient832.Retirement Lifetime;
        private StoryConstructionOwner888()
        {
            Lifetime=new Sys4CanonicalRestoreClient832.Retirement(()=>{if(FrameOwner!=null)FrameOwner.Dispose();else Session?.Dispose();},()=>Sound?.Dispose(),()=>{
                if(timing==null)return;var task=timing.RetireAsync();
                if(!task.Wait(5000))throw new TimeoutException("Story construction Timing retirement.");task.GetAwaiter().GetResult();});
        }
        internal static StoryConstructionOwner888 Prepare(Sys4NativeLoadBoundary737 boundary,Func<Sys4CanonicalSoundHost> createSound)
        {
            var r=new StoryConstructionOwner888();
            try
            {
                r.timing=new Sys4NativeTimingHost();if(!r.timing.Ready.Wait(5000))throw new TimeoutException("Story construction Timing readiness.");
                var clock=r.timing.RecordRawData770(0,boundary.Runtime788.Time);
                r.Sound=createSound()??throw new InvalidOperationException("Story construction requires its private Sound owner.");
                r.Session=Sys4CanonicalSession.CreateNativeRestore788(boundary.Preparation,boundary.Runtime788,clock.Clock,r.Sound,boundary.CallerAudio,()=>0,
                    catalog793:client.Catalog?.CreateInputs()??throw new InvalidOperationException("Actual Title catalogue inputs unavailable."),
                    observedCatalog794:client.Prepared.Fonts?.Catalog.Capture794(64*1024*1024)??throw new InvalidOperationException("Actual Title catalogue unavailable."),prepareContinuation820:true);
                return r;
            }
            catch(Sys4CanonicalSession.ConstructionCleanupFailure failure)
            {r.Session=failure.PartialOwner;r.Lifetime.RetainPriorFailure(failure);retained.Add(r);throw new InvalidOperationException("Story session cleanup failed;all dependencies retained.",failure);}
            catch(Sys4CanonicalSoundHost.ConstructionCleanupFailure failure)
            {r.Sound=failure.PartialOwner;r.Lifetime.RetainPriorFailure(failure);retained.Add(r);throw new InvalidOperationException("Story Sound cleanup failed;all dependencies retained.",failure);}
            catch(Exception setup)
            {try{r.Dispose();}catch(Exception cleanup){throw new AggregateException(setup,cleanup);}throw;}
        }
        public void Dispose(){try{Lifetime.Run();}catch{retained.Add(this);throw;}}
    }
    //Default actualTitle construction stops before frames. Explicit896 adds
    //guarded private continuation,never GameSession/adoption or scene readback.
    private static Sys4NativeInitializationResult718 ContinueStoryConstruction888(Sys4NativeLoadBoundary737 boundary,Func<Sys4CanonicalSoundHost> createSound,Sys4CanonicalRuntimeFiles files)
    {
        if(!restoreStory888)throw new InvalidOperationException("Story construction diagnostic capability is absent.");
        boundary.RequireCallerUnchanged();var preparation=boundary.Preparation;var vm=preparation.Candidate;
        Sys4CanonicalStoryRestoreProfile891.Demand(preparation);
        var owned=StoryConstructionOwner888.Prepare(boundary,createSound);Sys4NativeInitializationResult718 result;
        try
        {
            var session=owned.Session!;var sound=owned.Sound!;
            {
                vm.OpaqueNativePresentation698=()=>true;session.Host.SuppressPhysicalRecords691=()=>true;
                if(session.SavedImageReload877 is not {Completed:true,AppliedCount:1}||
                    !session.Core.Registry.Surfaces.TryReadResourceIdentity(4,out int resource)||resource!=68||
                    !session.Core.Registry.Surfaces.TryReadColorKey71C(4,out uint key)||key!=0||
                    !session.Core.Registry.Surfaces.TryReadTextSource(4,out var geometry)||geometry==null||
                    !session.Host.RequireCurrentSourceForRead(4,geometry).Token.PixelsDefined)
                    throw new InvalidOperationException("ActualTitle story saved image owner is incomplete.");
                var prefix=preparation.RunAdmittedPrefix(sound,session.RestoreGraphics788!,64,4096);
                if(prefix.Stop!=Sys4NativeInitializationStop718.UnadmittedAudio||prefix.Opcode!=0xB7)throw new InvalidOperationException("DefaultB7guard changed.");
                var callback=vm.RunNativeRestoreCalls791(session,preparation,1024,4096);
                if(callback.Stop!=Sys4NativeInitializationStop718.ReturnBoundary||callback.Opcode!=2)throw new InvalidOperationException("Story callback stopped: "+callback.ByteOffset+"/"+callback.Opcode+"/"+callback.Stop);
                preparation.CompleteCallback788(vm.TimerState.RecordedClock!);
                var entry=vm.RunNativeRestoreSequence806(session,preparation,1024,4096);int instructions=entry.Executed;
                while(entry.Stop==Sys4NativeInitializationStop718.Budget&&instructions<1000000)
                {entry=vm.RunNativeRestoreSequence806(session,preparation,1024,4096);instructions+=entry.Executed;}
                if(entry.Stop!=Sys4NativeInitializationStop718.SequenceComplete806)throw new InvalidOperationException("Story source stopped: "+vm.NativeRestoreActiveSource857+"/"+entry.ByteOffset+"/"+entry.Opcode+"/"+entry.Stop);
                vm.StageNativeRestoreCallers815(session);boundary.RequireCallerUnchanged();
                if(vm.FrameCount!=0||vm.NativeRestoreMarkers806!=2||vm.NativeRestoreCallerDepth815!=1||
                    vm.NativeRestoreActiveSource857!="SC1150.BIN"||entry.Opcode!=0x71||entry.ByteOffset!=84728||vm.NativeIndexedOwnerResets881!=1||
                    !vm.NativeRestoreMessageAlphaKnown882||!vm.NativeRestoreHost59390Known883||!vm.NativeRestoreMessageCloseKnown884||
                    !vm.NativeRestoreMouseResetKnown886||!vm.NativeRestorePointerKnown886||session.Movies!=null||session.RestoreFirstFrame828.Length!=0)
                    throw new InvalidOperationException("Story construction crossed or lost its pre-frame owner boundary.");
                UnityEngine.Debug.Log("CANONICAL_STORY888_CONSTRUCTION status=PASS slot=66 mode=1 days=0 resourceSlot=4 resource=68 packedKey=0 callback="+callback.Executed+
                    " sourceInstructions="+instructions+" markers="+vm.NativeRestoreMarkers806+" callers="+vm.NativeRestoreCallerDepth815+
                    " nextOpcode=71 nextByte="+entry.ByteOffset+" regions="+vm.MouseRegionState.Count+" tracking="+vm.MouseRegionState.TrackingBeginCount+
                    " alpha="+vm.MessageWindowAlpha+" ordinaryFrames=0 actualTitleCaller=True callerUnchanged=True guarded=True sceneCapture=False adoption=False shippingLoad=False");
                result=entry;
                if(storyContinuation896)
                {
                    session.PrepareNativeRestoreStory892(preparation);
                    session.AttachNativeRestoreMovieFrame817(preparation,files);session.PrepareNativeRestoreFontRegion838();
                    var first=Sys4CanonicalRestoreProbe828.FirstFrame(session,preparation,observed855:r=>{
                        owned.FrameOwner=r.Owner;
                        foreach(var s in r.CompleteFrames)UnityEngine.Debug.Log("CANONICAL_STORY896_COST phase=first milliseconds="+s.Milliseconds.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+" source="+s.Trace.ActiveScriptName+" opcode="+s.Trace.StopOpcode.ToString("X")+" byte="+s.Trace.StopByteOffset+" complete=True guarded=True");
                    });
                    var action=Sys4CanonicalRestoreStoryAction896.Run(session,first,r=>{
                        foreach(var s in r.Samples)UnityEngine.Debug.Log("CANONICAL_STORY896_COST phase=action milliseconds="+s.Milliseconds.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+" source="+s.Trace.ActiveScriptName+" opcode="+s.Trace.StopOpcode.ToString("X")+" byte="+s.Trace.StopByteOffset+" complete=True guarded=True");
                    });
                    UnityEngine.Debug.Log("CANONICAL_STORY896_CONTINUATION status=PASS firstOpcode="+first.Trace.StopOpcode.ToString("X")+" firstByte="+first.Trace.StopByteOffset+
                        " before="+action.Before+" after="+action.After+" outcome="+action.Outcome+" source="+action.Trace.ActiveScriptName+" opcode="+action.Trace.StopOpcode.ToString("X")+" byte="+action.Trace.StopByteOffset+
                        " complete="+action.CompleteFrameCount+" captures="+session.RestoreStoryGuard892!.Captures+" guarded=True blackEvidence=True sceneReadback=False adoption=False shippingLoad=False");
                }
            }
        }
        catch(Exception operation){try{owned.Dispose();}catch(Exception cleanup){throw new AggregateException(operation,cleanup);}throw;}
        owned.Dispose();
        boundary.RequireCallerUnchanged();
        if(!owned.Lifetime.Complete||!owned.Sound!.Retired729||vm.ReadNativeIndexedOwner881(0) is not {Retired:true}||!vm.NativeRestoreFaulted817)
            throw new InvalidOperationException("Story construction session retirement is incomplete.");
        UnityEngine.Debug.Log("CANONICAL_STORY888_SESSION_RETIRED session=True sound=True timing=True indexedOwner=True callerUnchanged=True guarded=True sceneCapture=False adoption=False shippingLoad=False");
        if(storyContinuation896)
        {
            bool refused=false;try{owned.FrameOwner!.StepFrame(1);}catch(ObjectDisposedException){refused=true;}
            if(!refused)throw new InvalidOperationException("Retired private story frame owner remained executable.");
            UnityEngine.Debug.Log("CANONICAL_STORY896_OWNER_RETIRED frameOwner=True session=True sound=True timing=True callerUnchanged=True guarded=True adoption=False shippingLoad=False");
        }
        return result;
    }
}
}
#endif
