using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class CurrentSaveBoundary943Tests
{
    internal static void Run(Sys4NativeLoadPreparation733 preparation,Sys4NativeRestoreCaller788 caller,Sys4NativeBgmFadeManager.Snapshot730 music,
        Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,Sys4CanonicalFonts.CatalogInputs catalog,string output,bool frames944=false)
    {
        if(preparation.SavedMode834!=Sys4CanonicalRestoreModes837.Town)throw new InvalidDataException("943 requires the admitted genuine Town05.");
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Boundary943: "+why);}
        using var client=Sys4CanonicalRestoreClient832.Prepare(preparation,caller,music,sound,files,catalog);
        var vm=client.Session.Core.Vm;
        // Persist complete frame costs before a subsequent capture can refuse.
        // A failed metadata experiment must not discard measured slow passes.
        File.WriteAllText(Path.Combine(output,"capture-first-costs944.json"),JsonSerializer.Serialize(new{client.First.CompleteFrameCount,client.First.MaximumFrameMilliseconds,
            frames=client.First.CompleteFrames.Select(f=>new{f.Milliseconds,source=f.Trace.ActiveScriptName,f.Trace.StopOpcode,f.Trace.StopByteOffset}),scope="Private first-outcome complete passes;first64 plus every slow exported pass. No native/Unity/performance acceptance."}));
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
        object Frames(Sys4ValueOwnerCheckpoint.Graph graph)
        {
            var frames=vm.CaptureQuiescentNativeFrames944();
            Check(frames.Length==vm.NativeSaveBoundary709.RequireCutoff(vm.NativeInputSlot)+1&&frames[^1].CodeIndex==-1,"captured only native cutoff chain and omitted cutoff code");
            foreach(var frame in frames.Select((f,i)=>(f,i)))
            {
                byte[] bytes=preparation.CopyPinnedSource944(frame.f.ScriptId);
                string expected=preparation.Sources.Single(s=>s.Id==frame.f.ScriptId).Sha256;
                Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==expected,"independent reader uses exact pinned original source");
                var decoded=Sys4NativeSaveFrame710.Resolve(frame.f,bytes);
                int currentBlock=vm.NativeContextBlockWord5800C(frame.i);
                Check(decoded.BlockWord==(currentBlock<0?(uint?)null:(uint)currentBlock),"reader reconstructs actual authoritative block register");
                if(frame.i<frames.Length-1)
                {
                    int? observed=vm.NativeSavedCodeWord716(frame.i);
                    Check(observed.HasValue&&decoded.CodeWord==(observed.Value<0?(uint?)null:(uint)observed.Value),"captured restored callsite agrees with independently staged native caller register in this profile");
                }
                var role=graph.Integer.Contexts.Single(c=>c.Key==frame.i).Value;var returns=graph.Integer.Returns[role.Returns];
                Check(decoded.ReturnWords.Select(w=>checked(Sys4Header.Size+(int)w*4)).SequenceEqual(returns.NativeItems.Take(returns.Count)),"reader reconstructs return bytes from independent captured owner graph");
            }
            return frames.Select(f=>new{f.Parent,f.ScriptId,f.BlockIndex,f.CodeIndex,returns=f.ReturnIndices.ToArray()}).ToArray();
        }
        object? beforeFrames=frames944?Frames(before.Graph):null;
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
        File.WriteAllText(Path.Combine(output,"capture-action-costs944.json"),JsonSerializer.Serialize(new{action.CompleteFrameCount,action.MaximumFrameMilliseconds,
            frames=action.CompleteFrames.Select(f=>new{f.Milliseconds,source=f.Trace.ActiveScriptName,f.Trace.StopOpcode,f.Trace.StopByteOffset}),scope="Private ordinary GameSession one-day action complete passes;first64 plus every slow exported pass. No actualUnity/native/performance acceptance."}));
        var afterCensus=vm.InspectCurrentSaveCensus943();watch.Restart();var afterBytes=Capture();double afterMs=watch.Elapsed.TotalMilliseconds;
        var after=Decode(afterBytes);
        object? afterFrames=frames944?Frames(after.Graph):null;
        Check(before.Days==action.BeforeDays&&after.Days==action.AfterDays&&before.Hash!=after.Hash,"captured progress follows real day change rather than initial recipe");
        Check(before.Graph.Integer.Cells[before.Graph.Integer.GlobalCells].TryGetValue(Sys4CanonicalRestoreAction829.ElapsedDays,out int retainedDay)&&retainedDay==before.Days,"earlier captured graph remains independent of later gameplay");
        client.Dispose();Check(client.Lifetime.Complete&&!client.Game.HasCanonicalSession&&client.Sound.Retired729,"all private session/Sound/Timing owners retire");
        File.WriteAllText(Path.Combine(output,"current-save-boundary943.json"),JsonSerializer.Serialize(new{status="PASS943_CURRENT_VALUE_OWNER_CAPTURE_ONLY",checks,
            before=new{before.Days,before.Hash,bytes=beforeBytes.Length,captureMilliseconds=beforeMs,census=Census(beforeCensus),nativeFrames=beforeFrames},
            after=new{after.Days,after.Hash,bytes=afterBytes.Length,captureMilliseconds=afterMs,census=Census(afterCensus),nativeFrames=afterFrames},
            firstCompleteFrameCount=client.First.CompleteFrameCount,firstMaximumFrameMilliseconds=client.First.MaximumFrameMilliseconds,frames944,
            firstFrames=client.First.CompleteFrames.Select(f=>new{f.Milliseconds,source=f.Trace.ActiveScriptName,f.Trace.StopOpcode,f.Trace.StopByteOffset}),
            actionFrames=action.CompleteFrames.Select(f=>new{f.Milliseconds,source=f.Trace.ActiveScriptName,f.Trace.StopOpcode,f.Trace.StopByteOffset}),
            action.CompleteFrameCount,action.MaximumFrameMilliseconds,nestedRefused,canonicalWriterRefused=policyRefused,retired=client.Lifetime.Complete,
            scope="Genuine Town05 with original shared maps,synthetic constructor caller;existing value-owner checkpoint in memory. Actual ordinary GameSession day0→1 captured and independently decoded/re-encoded. Optional944frame-index subset uses actual block owner/current suspended callers and original pinned raw-source reader,not imported PC fields. No complete state packet/file/writer/actual19E/Title/Unity/restart/gameplay-save acceptance. No text/CG/voices/pixels exported."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS943 "+checks+" real Town current-value capture/day-change checks;complete-packet and writer gates remain refused");
    }
}
