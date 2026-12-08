#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.IO;
using System.Globalization;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;

namespace Kamidori.Runtime
{
// Agent-only diagnostic: Title32 -> normal Workshop/System/Save -> paused19E.
// No user launcher, packet export, writer permission or incomplete continuation.
internal sealed class Sys4CanonicalWorkshopSaveProbe945:IDisposable
{
    internal const string Flag="--canonical-workshop-save-capture945";
    internal static bool Requested=>Array.IndexOf(Environment.GetCommandLineArgs(),Flag)>=0;
    private readonly string report;private readonly Action<Sys4InputSnapshot> input;
    private CanonicalSaveCapture945? route;private bool finished;
    internal Sys4CanonicalWorkshopSaveProbe945(string report,Action<Sys4InputSnapshot> input)
    {
        var args=Environment.GetCommandLineArgs();
        if(!Requested||!Sys4CanonicalSecondLoadRequest932.Read(args)||!Sys4CanonicalLoadCostRequest934.Read(args)||
            Sys4CanonicalRepeatedLoadRequest933.Read(args)||string.IsNullOrEmpty(report))
            throw new InvalidOperationException("Save945 requires its guarded quiet second-load diagnostic role and private report root.");
        this.report=report;this.input=input;
    }
    internal void Attach(Sys4CanonicalSession session)=>Sys4CanonicalSaveCaller945.Attach(session,Path.Combine(report,"EmptyListing945"));
    internal void Bind(Sys4CanonicalRestoreUnity834 first)=>route=new CanonicalSaveCapture945(first.Outcome.Client.Session,input,()=>first.Prepared.Presenter.Publication.PublishedFrames);
    internal void Updated(Sys4CanonicalUnityView view,Sys4CanonicalUnityActivation activation,Sys4CanonicalRestoreUnity834 first)
    {
        if(finished)return;var c=first.Outcome.Client;var vm=c.Session.Core.Vm;
        var trace=view.LastTick!.Value.Trace;route!.Step(trace);if(!route.Reached)return;
        var limits=new Sys4ValueOwnerCheckpoint.Limits(new Sys4IntegerFrameCheckpoint.Limits(1<<24,1<<22,4096,1<<22),4096,4096,1<<22,1<<20,1<<26); // existing host allocation ceilings
        var watch=System.Diagnostics.Stopwatch.StartNew();var stage=vm.StageNativeSaveCapture945(limits);double ms=watch.Elapsed.TotalMilliseconds;
        using(var reader=new BinaryReader(new MemoryStream(stage.CopyValuesForVerification(),false)))
        {
            var graph=Sys4ValueOwnerCheckpoint.Read(reader,limits);
            if(reader.BaseStream.Position!=reader.BaseStream.Length||graph.Integer.ActiveNativeContext!=stage.Cutoff||
                graph.Integer.Contexts.Length!=stage.Cutoff+1||graph.Integer.Callers.Length!=stage.Cutoff||
                !graph.Integer.Cells[graph.Integer.GlobalCells].TryGetValue(Sys4CanonicalRestoreAction829.ElapsedDays,out int day)||day!=c.ExpectedDays)
                throw new InvalidOperationException("Save945 staged cutoff/value reconstruction differs from current owner.");
        }
        if(stage.Cutoff>=vm.NativeInputSlot||stage.Frames.Length!=stage.Cutoff+1||stage.Frames[stage.Cutoff].ScriptId!=17736||
            stage.Frames[stage.Cutoff].CodeIndex!=-1||vm.QuarantinedSaveCopies945!=1)
            throw new InvalidOperationException("Save945 captured child or lost screenshot quarantine.");
        foreach(var f in stage.Frames)Sys4NativeSaveFrame710.Resolve(f,c.Preparation834.CopyPinnedSource944(f.ScriptId));
        bool packet=false,writer=false;try{stage.RequireCompletePacket();}catch(InvalidOperationException){packet=true;}
        try{c.Game.ValidateNativeSavePolicy();}catch(InvalidOperationException){writer=true;}
        if(!packet||!writer)throw new InvalidOperationException("Save945 writer policy unexpectedly admitted incomplete state.");
        using(var text=new StreamWriter(new FileStream(Path.Combine(report,"save945-stage.txt"),FileMode.CreateNew)))
        {
            text.WriteLine("cutoff="+stage.Cutoff+" inputSlot="+vm.NativeInputSlot+" slot="+stage.Slot+" valueBytes="+stage.ValueBytes+" valueHash="+stage.ValuesSha256+
                " milliseconds="+ms.ToString("R",CultureInfo.InvariantCulture)+" completePacket=False stateFileWritten=False writerRefused=True");
            foreach(var f in stage.Frames)text.WriteLine("source="+f.ScriptId+" parent="+f.Parent+" block="+f.BlockIndex+" code="+f.CodeIndex+" returns="+string.Join(",",f.ReturnIndices));
        }
        File.WriteAllBytes(Path.Combine(report,"save945-first-workshop.rgba"),c.Session.RestoreFirstFrame828.ToArray());
        Sys4CanonicalSecondLoad932.ExportCosts(report,"save945-execution-costs.tsv",vm);
        UnityEngine.Debug.Log("CANONICAL_SAVE945_STAGED source=SAVE.BIN byte=13296 cutoff="+stage.Cutoff+" inputSlot="+vm.NativeInputSlot+
            " slot="+stage.Slot+" frames="+stage.Frames.Length+" valueBytes="+stage.ValueBytes+" hash="+stage.ValuesSha256+
            " childExcluded=True nativeReader=True quarantinedCopy=True writerRefused=True completePacket=False stateFileWritten=False ordinaryUnityUpdate=True guarded=True");
        finished=true;activation.Dispose();
        if(!c.Lifetime.Complete||c.Game.HasCanonicalSession||!c.Sound.Retired729)throw new InvalidOperationException("Save945 paused runtime owners did not retire.");
        UnityEngine.Debug.Log("CANONICAL_SAVE945_COMPLETE ownerRetired=True soundRetired=True timingRetired=True guarded=True");
        UnityEngine.Application.Quit(0);
    }
    public void Dispose()=>route?.Dispose();
}
}
#endif
