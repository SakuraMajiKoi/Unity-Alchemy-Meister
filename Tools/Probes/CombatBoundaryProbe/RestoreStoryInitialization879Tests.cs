using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
internal static class RestoreStoryInitialization879Tests
{
    internal static void Run(Sys4NativeLoadPreparation733 preparation,Sys4CanonicalSession session,Sys4CanonicalSoundHost sound,string output)
    {
        var vm=preparation.Candidate;int checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Story879: "+why);}
        Sys4CanonicalStoryRestoreProfile891.Demand(preparation);
        Check(preparation.Sources.Count==3&&preparation.Sources[0].LogicalId=="CALLBACK_LOAD.BIN"&&preparation.Cutoff==1,
            "actual preparation has callback plus two saved frames, not two source identities");
        // Only the bounded initialization interpreter is used. It cannot run
        // ordinary text/voice/frame instructions; all source admission remains.
        vm.OpaqueNativePresentation698=()=>true;
        session.Host.SuppressPhysicalRecords691=()=>true;
        Check(vm.NativeRestoreMessageAlphaKnown882&&vm.MessageWindowAlpha==16,"observed nondefault caller window alpha bound before callback");
        var source=preparation.Sources.Last();var script=preparation.ReadPinnedSource788(source.LogicalId);
        object Numeric(Sys4Instruction i)=>new{i.ByteOffset,i.Opcode,args=Enumerable.Range(0,i.ArgumentCount).Select(n=>new{i.Argument(n).Type,i.Argument(n).RawValue})};
        File.WriteAllText(Path.Combine(output,"story879-source-metadata.json"),JsonSerializer.Serialize(new{source.Id,source.LogicalId,source.Sha256,
            entry=script.Instructions.Take(16).Select(Numeric),markers=script.Instructions.Where(i=>i.Opcode==0xAE).Select(Numeric),
            initializerOpcodes=script.Instructions.TakeWhile(i=>i.Opcode!=0xAE).GroupBy(i=>i.Opcode).Select(g=>new{opcode=g.Key,count=g.Count(),first=g.Min(i=>i.ByteOffset)}),
            scope="Numeric control metadata only; no string evaluation or content output."},new JsonSerializerOptions{WriteIndented=true}));
        var prefix=preparation.RunAdmittedPrefix(sound,session.RestoreGraphics788!,64,4096);
        Check(prefix.Stop==Sys4NativeInitializationStop718.UnadmittedAudio&&prefix.Opcode==0xB7,"default audio prefix refusal");
        var callback=vm.RunNativeRestoreCalls791(session,preparation,1024,4096);
        var callbackSource=vm.NativeSavedSource716(0)!.Script;
        File.WriteAllText(Path.Combine(output,"story879-callback-stop.json"),JsonSerializer.Serialize(new{stop=callback.Stop.ToString(),callback.ByteOffset,callback.Opcode,callback.Executed,
            next=callbackSource.TryGetInstruction(callback.ByteOffset,out var stopped)?Numeric(stopped):null,vm.EntryControlState.Progress,vm.FrameCount,vm.NativeIndexedOwnerResets881,
            vm.NativeRestoreMessageAlphaKnown882,vm.MessageWindowAlpha,alphaResult=vm.TryGetGlobalInteger(0x4FD,out int alpha)?(int?)alpha:null},new JsonSerializerOptions{WriteIndented=true}));
        Check(callback.Stop==Sys4NativeInitializationStop718.ReturnBoundary&&callback.Opcode==2,"authored callback return: "+callback.ByteOffset+"/"+callback.Opcode+"/"+callback.Stop);
        preparation.CompleteCallback788(vm.TimerState.RecordedClock!);
        var entry=vm.RunNativeRestoreSequence806(session,preparation,1024,4096);int total=entry.Executed;
        while(entry.Stop==Sys4NativeInitializationStop718.Budget&&total<1000000)
        {entry=vm.RunNativeRestoreSequence806(session,preparation,1024,4096);total+=entry.Executed;}
        File.WriteAllText(Path.Combine(output,"story879-initialization.json"),JsonSerializer.Serialize(new{checks,total,stop=entry.Stop.ToString(),entry.ByteOffset,entry.Opcode,
            active=vm.NativeRestoreActiveSource857,vm.NativeRestoreMarkers806,vm.FrameCount,resume=Enumerable.Range(0,preparation.Cutoff+1).Select(n=>new{slot=n,byteOffset=vm.NativeSavedResumeByte717(n)}),
            vm.NativeRestoreMouseResetKnown886,vm.NativeRestorePointerKnown886,regions=vm.MouseRegionState.Count,vm.MouseRegionState.ActiveRegionIndex,vm.MouseRegionState.TrackingBeginCount,
            next=vm.NativeSavedSource716(vm.ActiveNativeContextId!.Value)!.Script.TryGetInstruction(entry.ByteOffset,out var next)?Numeric(next):null,
            scope="Private canonical saved-resource/callback/sequential-source initialization only. No ordinary frame, gameplay input, scene content output, adoption or acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Check(entry.Stop==Sys4NativeInitializationStop718.SequenceComplete806,"all saved source initialization markers reached: "+vm.NativeRestoreActiveSource857+"/"+entry.ByteOffset+"/"+entry.Opcode+"/"+entry.Stop);
        Check(vm.FrameCount==0&&vm.NativeRestoreMarkers806==preparation.Cutoff+1,"source complete without any ordinary frame");
        Check(session.SavedImageReload877 is {Completed:true,AppliedCount:1},"same owned saved image transaction remains complete");
        try{vm.StageNativeRestoreCallers815(session);}
        finally
        {
            var parent=preparation.ReadPinnedSource788("SYSTEM4.BIN");int saved=vm.NativeSavedResumeByte717(0)!.Value;
            bool hasCall=parent.TryGetInstruction(saved,out var call);
            int? resolvedGlobal=hasCall&&call.ArgumentCount==1&&call.Argument(0).Type==3&&vm.TryGetGlobalInteger(call.Argument(0).RawValue,out int target)?target:(int?)null;
            File.WriteAllText(Path.Combine(output,"story885-caller-stage.json"),JsonSerializer.Serialize(new{vm.NativeRestoreCallerDepth815,
                savedParentCall=hasCall?Numeric(call):null,resolvedGlobal,
                expectedChild=source.Id,vm.EntryControlState.Progress,vm.FrameCount},new JsonSerializerOptions{WriteIndented=true}));
        }
        Check(vm.NativeRestoreCallerDepth815==preparation.Cutoff,"source graph has its ordinary saved caller stack");
        Console.WriteLine($"PASS879 saved story callback/source markers:{checks}checks;no frame/content output");
    }
}
