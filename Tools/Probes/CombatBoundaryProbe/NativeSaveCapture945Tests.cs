using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;

internal static class NativeSaveCapture945Tests
{
    internal static readonly Sys4ValueOwnerCheckpoint.Limits Limits=new(new Sys4IntegerFrameCheckpoint.Limits(1<<24,1<<22,4096,1<<22),4096,4096,1<<22,1<<20,1<<26);
    internal static void Workshop(Sys4NativeLoadPreparation733 preparation,Sys4NativeRestoreCaller788 caller,Sys4NativeBgmFadeManager.Snapshot730 music,
        Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,Sys4CanonicalFonts.CatalogInputs catalog,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("WorkshopCapture945: "+why);}
        void Refuse(Action a,string why){bool refused=false;try{a();}catch(InvalidOperationException){refused=true;}Check(refused,why);}
        string empty=Path.Combine(output,"EmptyListing");Directory.CreateDirectory(empty);
        var costs=new List<object>();void First(Sys4CanonicalRestoreProbe828.Result r)=>File.WriteAllText(Path.Combine(output,"capture945-first-costs.json"),JsonSerializer.Serialize(new{r.CompleteFrameCount,r.MaximumFrameMilliseconds,
            frames=r.CompleteFrames.Select(f=>new{f.Milliseconds,source=f.Trace.ActiveScriptName,f.Trace.StopOpcode,f.Trace.StopByteOffset})}));
        using var client=Sys4CanonicalRestoreClient832.Prepare(preparation,caller,music,sound,files,catalog,
            beforeFirst834:s=>Sys4CanonicalSaveCaller945.Attach(s,empty),prepareHostInput834:true,observedFirst855:First);
        var vm=client.Session.Core.Vm;var bridge=client.Session.RestoreInputBridge834!;var input=Sys4InputSnapshot.AvailableIdle;
        Check(Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Workshop871,client.First.Trace),"original Workshop32 first outcome remains ready");
        Refuse(()=>vm.StageNativeSaveCapture945(Limits),"idle cutoff alone cannot authorize capture");
        int synchronous=0;long callerBytes=-1;
        vm.ManagedInstruction+=(s,i)=>{
            if(i.Opcode==0x216&&i.ByteOffset==0x2FA4)
            {
                bool known=vm.TryGetGlobalInteger(0xFD437,out int slot);var records=client.Session.Core.Registry;
                File.WriteAllText(Path.Combine(output,"capture945-resource-query.json"),JsonSerializer.Serialize(new{known,slot,activeSource=records.QueryActiveSource(52010),copiedWord=records.CopiedRecord.Word(0x2D4),
                    captured=records.TryReadSourceIdentity945(slot,out int identity),identity}));
            }
            if(i.Opcode!=0x19E)return;synchronous++;
            using var bytes=new MemoryStream();using var writer=new BinaryWriter(bytes);
            Refuse(()=>vm.WriteValueOwnerCheckpoint(writer,Limits),"pre-effect observer still cannot capture inside execution");callerBytes=bytes.Length;
        };
        var watch=Stopwatch.StartNew();bool reached=false;object? last=null;
        try
        {
            using var route=new CanonicalSaveCapture945(client.Session,s=>input=s,()=>client.Session.RestoreNativePresents827);
            while(watch.Elapsed.TotalSeconds<30)
            {
                var frame=Stopwatch.StartNew();var tick=client.Game.Tick(client.Game.CanonicalWorkPending?default:bridge.Observe(input));var t=tick.Trace;
                last=new{source=t.ActiveScriptName,t.StopOpcode,t.StopByteOffset,t.StopLabel};
                if(tick.Status!=GameTickStatus.Advanced)throw new InvalidOperationException("Save945 route stopped: "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X")+"/"+t.StopLabel);
                var gate=client.Game.CanonicalWorkPending?(Sys4CanonicalFrameHost.GatedResult?)null:client.Game.PresentCanonicalFrame();
                if(gate.HasValue)costs.Add(new{Milliseconds=frame.Elapsed.TotalMilliseconds,source=t.ActiveScriptName,t.StopOpcode,t.StopByteOffset});
                route.Step(t);if(route.Reached){reached=true;break;}
                if(t.FrameExecutedInstructionCount==0||Sys4CanonicalFrameHost.IsBlockedHostPass(t))System.Threading.Thread.Sleep(1);
            }
        }
        finally{File.WriteAllText(Path.Combine(output,"capture945-action-costs.json"),JsonSerializer.Serialize(new{reached,last,frames=costs},new JsonSerializerOptions{WriteIndented=true}));}
        Check(reached&&vm.NativeSaveCapturePending945&&synchronous==1&&callerBytes==0,"real guarded Save UI reaches19E,zero synchronous caller bytes");
        int frameCount=vm.FrameCount,presents=client.Session.RestoreNativePresents827;ulong time=vm.TimerState.VirtualTimeMilliseconds;
        var held=client.First.Owner.StepFrame(100000);
        Check(held.StopLabel==Sys4Vm.NativeSaveCaptureLabel945&&vm.FrameCount==frameCount&&vm.TimerState.VirtualTimeMilliseconds==time&&client.Session.RestoreNativePresents827==presents,"repeated hold cannot advance instruction/frame/clock/presentation");
        var staging=Stopwatch.StartNew();var stage=vm.StageNativeSaveCapture945(Limits);double stageMs=staging.Elapsed.TotalMilliseconds;
        using var reader=new BinaryReader(new MemoryStream(stage.CopyValuesForVerification(),false));var graph=Sys4ValueOwnerCheckpoint.Read(reader,Limits);
        Check(reader.BaseStream.Position==reader.BaseStream.Length,"independent full value subset decode");
        Check(stage.Cutoff<vm.NativeInputSlot&&graph.Integer.ActiveNativeContext==stage.Cutoff&&graph.Integer.Contexts.Length==stage.Cutoff+1&&graph.Integer.Callers.Length==stage.Cutoff,"SAVE/System children omitted and active role rebound to parent cutoff");
        Check(stage.Frames.Length==stage.Cutoff+1&&stage.Frames[^1].ScriptId==17736&&stage.Frames[^1].CodeIndex==-1,"native cutoff is Workshop,not SAVE child");
        foreach(var f in stage.Frames)Sys4NativeSaveFrame710.Resolve(f,preparation.CopyPinnedSource944(f.ScriptId));checks++;
        Check(graph.Integer.Cells[graph.Integer.GlobalCells].TryGetValue(Sys4CanonicalRestoreAction829.ElapsedDays,out int days)&&days==preparation.SavedDays834,"actual current day captured");
        Refuse(()=>vm.StageNativeSaveCapture945(Limits),"duplicate stage refused");Refuse(stage.RequireCompletePacket,"subset cannot claim complete packet");
        Refuse(()=>vm.ReleaseNativeSaveCapture945(stage),"unsupported SAVE commit never resumes");Refuse(client.Game.ValidateNativeSavePolicy,"canonical writer remains refused");
        Check(vm.QuarantinedSaveCopies945==1&&!Directory.EnumerateFileSystemEntries(empty).Any(),"thumbnail pixels never copied/exported;listing root remains empty");
        client.Dispose();Check(client.Lifetime.Complete,"paused owner/Sound/Timing retire completely");
        File.WriteAllText(Path.Combine(output,"capture945-result.json"),JsonSerializer.Serialize(new{status="PASS_AUTHORED_WORKSHOP_SAVE19E_CAPTURE_SUBSET",checks,synchronous,callerBytes,stage.Cutoff,inputSlot=vm.NativeInputSlot,stage.Slot,stage.Frame,stage.ValueBytes,stage.ValuesSha256,stageMilliseconds=stageMs,days,
            frames=stage.Frames.Select(f=>new{f.Parent,f.ScriptId,f.BlockIndex,f.CodeIndex,returns=f.ReturnIndices}),retired=client.Lifetime.Complete,completePacket=false,stateFileWritten=false,
            scope="OriginalWorkshop32/private canonical GameSession and production guarded input bridge. Authored System/Save/page0/empty row/confirmation/19E. Generated-black thumbnail substitution;no protected readback. Cutoff frame/value subset,not complete packet/writer/Unity/restart/gameplay persistence acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS945 "+checks+" actual Workshop Save19E capture/child-exclusion/refusal/retirement checks");
    }
    internal static void Run(Sys4NativeLoadPreparation733 preparation,Sys4NativeRestoreCaller788 caller,Sys4NativeBgmFadeManager.Snapshot730 music,
        Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,Sys4CanonicalFonts.CatalogInputs catalog,string output)
    {
        int checks=0,held=0,synchronous=0;long leaked=-1;object? metadata=null;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Capture945: "+why);}
        void Refuse(Action a,string why){bool refused=false;try{a();}catch(InvalidOperationException){refused=true;}Check(refused,why);}
        Check(preparation.SavedMode834==Sys4CanonicalRestoreModes837.Map,"genuine original Map02 selected");
        void First(Sys4CanonicalRestoreProbe828.Result r)=>File.WriteAllText(Path.Combine(output,"capture945-first-costs.json"),JsonSerializer.Serialize(new{r.CompleteFrameCount,r.MaximumFrameMilliseconds,
            frames=r.CompleteFrames.Select(f=>new{f.Milliseconds,source=f.Trace.ActiveScriptName,f.Trace.StopOpcode,f.Trace.StopByteOffset})}));
        using var client=Sys4CanonicalRestoreClient832.Prepare(preparation,caller,music,sound,files,catalog,beforeFirst834:s=>{
            var vm=s.Core.Vm;var source=s.Closure.Values.Single(x=>x.LogicalId=="ALLMAP.BIN").Script;
            Refuse(()=>vm.StageNativeSaveCapture945(Limits),"idle metadata cannot authorize staging");
            vm.ArmNativeMapSaveCapture945(source);
            Refuse(()=>vm.ArmNativeMapSaveCapture945(source),"duplicate attachment refuses");
            vm.ManagedInstruction+=(actual,i)=>{
                if(!ReferenceEquals(actual,source)||i.Opcode!=0x19E)return;
                using var stream=new MemoryStream();using var writer=new BinaryWriter(stream);
                Refuse(()=>vm.WriteValueOwnerCheckpoint(writer,Limits),"synchronous instruction observer cannot weaken capture exclusion");
                leaked=stream.Length;synchronous++;
            };
        },observedFirst855:First,heldSave945:vm=>{
            held++;Check(held==1&&vm.NativeSaveCapturePending945,"one authenticated pre-effect hold");
            int refusedBefore=vm.DevelopmentMapSaveRefusals681,frame=vm.FrameCount;ulong clock=vm.TimerState.VirtualTimeMilliseconds;
            var watch=Stopwatch.StartNew();var stage=vm.StageNativeSaveCapture945(Limits);double ms=watch.Elapsed.TotalMilliseconds;
            Check(vm.DevelopmentMapSaveRefusals681==refusedBefore&&vm.FrameCount==frame&&vm.TimerState.VirtualTimeMilliseconds==clock,"staging executes no19E effect,frame or clock poll");
            Refuse(()=>vm.StageNativeSaveCapture945(Limits),"duplicate stage refuses");Refuse(stage.RequireCompletePacket,"incomplete owners cannot become a complete writer packet");
            byte[] bytes=stage.CopyValuesForVerification();using var reader=new BinaryReader(new MemoryStream(bytes,false));var graph=Sys4ValueOwnerCheckpoint.Read(reader,Limits);
            Check(reader.BaseStream.Position==bytes.Length&&Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==stage.ValuesSha256,"independent complete value-graph decode and hash");
            Check(graph.Integer.Cells[graph.Integer.GlobalCells].TryGetValue(Sys4CanonicalRestoreAction829.ElapsedDays,out int days)&&days==preparation.SavedDays834,"captured actual saved day");
            Check(stage.Frames.Length==stage.Cutoff+1&&stage.Frames[^1].CodeIndex==-1&&graph.Integer.ActiveNativeContext==stage.Cutoff,"one cutoff frame/value graph captured together");
            foreach(var f in stage.Frames)Sys4NativeSaveFrame710.Resolve(f,preparation.CopyPinnedSource944(f.ScriptId));checks++;
            vm.ReleaseNativeSaveCapture945(stage);Check(!vm.NativeSaveCapturePending945,"release returns only to existing development refusal");
            Refuse(()=>vm.ReleaseNativeSaveCapture945(stage),"duplicate release refuses");
            metadata=new{stage.Cutoff,stage.Slot,stage.Frame,stage.ValueBytes,stage.ValuesSha256,milliseconds=ms,days,nativeFrames=stage.Frames.Select(f=>new{f.Parent,f.ScriptId,f.BlockIndex,f.CodeIndex,returns=f.ReturnIndices}),completePacket=false,stateFileWritten=false};
            File.WriteAllText(Path.Combine(output,"capture945-stage.json"),JsonSerializer.Serialize(metadata,new JsonSerializerOptions{WriteIndented=true}));
        });
        Check(held==1&&synchronous==1&&leaked==0,"real authored19E reached; synchronous capture emitted zero bytes");
        Check(client.Session.Core.Vm.DevelopmentMapSaveRefusals681==1&&Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Map,client.First.Trace),"same held command resumed through old refusal to controllable Map");
        Refuse(client.Game.ValidateNativeSavePolicy,"canonical writer remains disabled");client.Dispose();Check(client.Lifetime.Complete,"all private owners retire");
        File.WriteAllText(Path.Combine(output,"capture945-result.json"),JsonSerializer.Serialize(new{status="PASS_AUTHORED_MAP19E_CAPTURE_SUBSET",checks,held,synchronous,leaked,stage=metadata,retired=client.Lifetime.Complete,
            scope="OriginalMap02/private canonical restored caller. Authored automatic19E hold,existing exclusive capture reused after unwind and same command resumes via681refusal. No SAVE child/screenshot route,complete packet,writer,Title/Unity/native/restart/gameplay persistence acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS945 "+checks+" authenticated Map19E in-memory staging/refusal/retirement checks");
    }
}
