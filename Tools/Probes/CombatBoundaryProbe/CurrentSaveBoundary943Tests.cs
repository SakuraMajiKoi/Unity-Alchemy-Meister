using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class CurrentSaveBoundary943Tests
{
    internal static void Run(Sys4NativeLoadPreparation733 preparation,Sys4NativeRestoreCaller788 caller,Sys4NativeBgmFadeManager.Snapshot730 music,
        Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,Sys4CanonicalFonts.CatalogInputs catalog,string output)
    {
        if(preparation.SavedMode834!=Sys4CanonicalRestoreModes837.Town)throw new InvalidDataException("943 requires the admitted genuine Town05.");
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Boundary943: "+why);}
        using var client=Sys4CanonicalRestoreClient832.Prepare(preparation,caller,music,sound,files,catalog);
        var vm=client.Session.Core.Vm;
        // These are explicit host allocation ceilings, not native defaults.
        var limits=new Sys4ValueOwnerCheckpoint.Limits(new Sys4IntegerFrameCheckpoint.Limits(1<<24,1<<22,4096,1<<22),4096,4096,1<<22,1<<20,1<<26);
        byte[] Capture()
        {using var stream=new MemoryStream();using var writer=new BinaryWriter(stream);vm.WriteValueOwnerCheckpoint(writer,limits);return stream.ToArray();}
        (Sys4ValueOwnerCheckpoint.Graph Graph,int Days,string Hash) Decode(byte[] bytes)
        {
            using var stream=new MemoryStream(bytes,false);using var reader=new BinaryReader(stream);
            var graph=Sys4ValueOwnerCheckpoint.Read(reader,limits);Check(stream.Position==stream.Length,"complete value-owner packet extent");
            Check(graph.Integer.Cells[graph.Integer.GlobalCells].TryGetValue(Sys4CanonicalRestoreAction829.ElapsedDays,out int days),"saved day is actually in captured canonical global owner");
            using var repeated=new MemoryStream();using(var writer=new BinaryWriter(repeated,System.Text.Encoding.UTF8,true))Sys4ValueOwnerCheckpoint.Write(writer,graph,limits);
            Check(repeated.ToArray().AsSpan().SequenceEqual(bytes),"independent decoded graph re-encodes exactly, including owner aliases and knownness");
            return(graph,days,Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant());
        }
        object Census(Sys4Vm.CurrentSaveCensus943 c)=>new{c.Source,c.ActiveContext,c.InstructionByte,c.InputSlot,c.CutoffKnown,c.Cutoff,c.ExternalCallers,c.Callbacks,c.CallbackActive,c.AtomicDepth,c.HostWork,
            contexts=c.Contexts.Select(x=>new{x.Slot,x.Source,x.ImportedCodeWord,x.ImportedResumeByte,x.Parent,x.Progress,x.Returns,x.ActiveValueAliases})};
        var beforeCensus=vm.InspectCurrentSaveCensus943();var watch=Stopwatch.StartNew();var beforeBytes=Capture();double beforeMs=watch.Elapsed.TotalMilliseconds;
        var before=Decode(beforeBytes);
        bool policyRefused=false;try{client.Game.ValidateNativeSavePolicy();}catch(InvalidOperationException){policyRefused=true;}
        Check(policyRefused,"canonical writer gate stays refused after successful value-owner capture");
        bool nestedRefused=false;int nestedBytes=-1;
        Action<Sys4Script,Sys4Instruction> nested=(source,instruction)=>{
            if(nestedRefused)return;using var stream=new MemoryStream();using var writer=new BinaryWriter(stream);
            try{vm.WriteValueOwnerCheckpoint(writer,limits);}catch(InvalidOperationException){nestedRefused=true;nestedBytes=checked((int)stream.Length);}
        };
        vm.ManagedInstruction+=nested;Sys4CanonicalRestoreAction829.Result action;
        try{action=Sys4CanonicalRestoreAction829.AdvanceOneDay(client.Session,client.First,client.Game);}
        finally{vm.ManagedInstruction-=nested;}
        Check(nestedRefused&&nestedBytes==0,"existing owner checkpoint refuses synchronous VM-execution capture before caller I/O");
        Check(action.Settled&&action.ClickComplete&&action.AfterDays==action.BeforeDays+1,"ordinary canonical GameSession action actually changes progress");
        var afterCensus=vm.InspectCurrentSaveCensus943();watch.Restart();var afterBytes=Capture();double afterMs=watch.Elapsed.TotalMilliseconds;
        var after=Decode(afterBytes);
        Check(before.Days==action.BeforeDays&&after.Days==action.AfterDays&&before.Hash!=after.Hash,"captured progress follows real day change rather than initial recipe");
        Check(before.Graph.Integer.Cells[before.Graph.Integer.GlobalCells].TryGetValue(Sys4CanonicalRestoreAction829.ElapsedDays,out int retainedDay)&&retainedDay==before.Days,"earlier captured graph remains independent of later gameplay");
        client.Dispose();Check(client.Lifetime.Complete&&!client.Game.HasCanonicalSession&&client.Sound.Retired729,"all private session/Sound/Timing owners retire");
        File.WriteAllText(Path.Combine(output,"current-save-boundary943.json"),JsonSerializer.Serialize(new{status="PASS943_CURRENT_VALUE_OWNER_CAPTURE_ONLY",checks,
            before=new{before.Days,before.Hash,bytes=beforeBytes.Length,captureMilliseconds=beforeMs,census=Census(beforeCensus)},
            after=new{after.Days,after.Hash,bytes=afterBytes.Length,captureMilliseconds=afterMs,census=Census(afterCensus)},
            firstFrames=client.First.CompleteFrames.Select(f=>new{f.Milliseconds,source=f.Trace.ActiveScriptName,f.Trace.StopOpcode,f.Trace.StopByteOffset}),
            actionFrames=action.CompleteFrames.Select(f=>new{f.Milliseconds,source=f.Trace.ActiveScriptName,f.Trace.StopOpcode,f.Trace.StopByteOffset}),
            action.CompleteFrameCount,action.MaximumFrameMilliseconds,nestedRefused,canonicalWriterRefused=policyRefused,retired=client.Lifetime.Complete,
            scope="Genuine Town05 with original shared maps,synthetic constructor caller;existing value-owner checkpoint only,in memory. Actual ordinary GameSession day0→1 captured and independently decoded/re-encoded. Imported context PC metadata is labelled,not a writer continuation. No state file/current-progress writer/native format/actualTitle/Unity/restart/gameplay-save acceptance. No text/CG/voices/pixels exported."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS943 "+checks+" real Town current-value capture/day-change checks;complete-packet and writer gates remain refused");
    }
}
