using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class RestoreStoryFamily907Tests
{
    internal static Action<Sys4CanonicalRestoreClient832>? Use964; // another test takes the loaded story session
    internal static void First(Sys4NativeLoadPreparation733 preparation,Sys4NativeRestoreCaller788 caller,Sys4NativeBgmFadeManager.Snapshot730 music,Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,Sys4CanonicalFonts.CatalogInputs catalog,string output,bool action910=false,int? afterDay915=null)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Family907: "+why);}
        var profile=Sys4CanonicalStoryRestoreProfile907.Demand(preparation);
        using var client=Sys4CanonicalRestoreClient832.Prepare(preparation,caller,music,sound,files,catalog,story897:true,observedFirst855:r=>{
            File.WriteAllText(Path.Combine(output,"first-costs907.json"),JsonSerializer.Serialize(new{r.CompleteFrameCount,r.MaximumFrameMilliseconds,r.Milliseconds,
                frames=r.CompleteFrames.Select(s=>new{s.Poll,s.Milliseconds,s.Presents,s.AutomaticDraw,source=s.Trace.ActiveScriptName,s.Trace.StopOpcode,s.Trace.StopByteOffset,s.Trace.StopLabel}),scope="First64plusallslow private completepasses,including failure;not normalUnity/native/2s/C3acceptance."}));
        });
        if(Use964!=null){Use964(client);return;}
        var session=client.Session;var vm=session.Core.Vm;var guard=session.RestoreStoryGuard892;
        Check(guard?.Owns(session)==true&&ReferenceEquals(guard.Profile,profile),"same immutable preparation-bound guarded origin");
        Check(client.Game.HasCanonicalSession&&ReferenceEquals(client.Game.ActiveVm,vm)&&client.Game.NativeInputOrdinal==0,"unused same GameSession epoch");
        Check(vm.TryGetGlobalInteger(0,out int mode)&&mode==1&&vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out int day)&&day==profile.SavedDays,"actual saved day/mode preserved,including nonzero days");
        Check(session.SavedImageReload877 is {Completed:true}&&session.SavedImageReload877.AppliedCount==profile.Source.Secondary,"actual expected saved-image reload count");
        if(profile.Source.Id==50331650)Check(vm.TextState.HalfLengthCount>0,"source-established callback1A6 executed on the formerly refused SC2810 fixture");
        var receipt=new Sys4CanonicalRestoreOutcome834(client);long frame=vm.FrameCount;uint rng=vm.RandomState;ulong time=session.Clock!.Time;
        receipt.RequireReady();receipt.RequireReady();Check(vm.FrameCount==frame&&vm.RandomState==rng&&session.Clock.Time==time,"independent ready receipt is nonmutating");
        bool refused=false;try{vm.StepFrame();}catch(InvalidOperationException){refused=true;}Check(refused,"public incomplete candidate still refused");
        string hash=Convert.ToHexString(SHA256.HashData(session.RestoreFirstFrame828.ToArray())).ToLowerInvariant();
        Check(hash=="e2005a6ab25eeb157251f882b0ca533f335f90a0ce933b09c5307390849916a1"&&guard!.Captures>0,"generated-black capture before actual pixel readback");
        Sys4CanonicalRestoreStoryAction896.Result? action=null;
        if(action910)
        {
            var imageTrace911=new Queue<object>();
            vm.ManagedInstruction+=(source,i)=>{
                if(i.Opcode is not (0x1f9 or 0x249))return;
                int resource=vm.ReadReplayOperand698(i.Argument(0));uint key=Sys4NativeImagePreparation701.PackKey(vm.ReadReplayOperand698(i.Argument(2)));
                if(imageTrace911.Count==32)imageTrace911.Dequeue();
                imageTrace911.Enqueue(new{source=vm.NativeRestoreActiveSource857,i.Opcode,i.ByteOffset,resource,key,headerPreparations=guard!.HeaderPreparations,prepared=session.Cold.Loader!.HasVariant(resource,key,i.Opcode==0x249)});
            };
            try
            {
            action=Sys4CanonicalRestoreStoryAction896.Run(session,client.First,r=>File.WriteAllText(Path.Combine(output,"action-costs910.json"),JsonSerializer.Serialize(new{
                r.CompleteFrameCount,r.MaximumFrameMilliseconds,r.Milliseconds,frames=r.Samples.Select(s=>new{s.Poll,s.Milliseconds,s.Presents,s.AutomaticDraw,source=s.Trace.ActiveScriptName,s.Trace.StopOpcode,s.Trace.StopByteOffset,s.Trace.StopLabel}),scope="Guarded owned private continuation;first64plusallslow including failure. Not normalUnity/native/2s/C3 acceptance."})),client.Game);
            Check(action.After==action.Before+1&&action.Settled&&client.Game.NativeInputOrdinal>0,"one ordinaryGameSession/production bridge ack reaches authored nextwait");
            Check(vm.TryGetGlobalInteger(0,out int nextMode)&&nextMode==preparation.SavedMode834&&vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out int nextDay)&&nextDay==(afterDay915??profile.SavedDays),"bounded dialogue continuation preserves mode and matches the independently retained day witness");
            refused=false;try{receipt.RequireReady();}catch(InvalidOperationException){refused=true;}Check(refused,"advanced candidate rejects stale receipt");
            }
            catch
            {
                File.WriteAllText(Path.Combine(output,"image-trace911.json"),JsonSerializer.Serialize(imageTrace911,new JsonSerializerOptions{WriteIndented=true}));
                // Probe-only numeric observation of the terminal call. The
                // GameSession retains its exact last trace; never export its
                // free-form error or resolve/decode a refused source.
                try
                {
                    var last=(Sys4VmTrace?)typeof(GameSession).GetField("_canonicalTrace",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(client.Game);
                    int? target=null;bool? admitted=null,prepared=null;string? name=null,numericRefusalType=null;
                    if(last?.StopOpcode==3)
                    {
                        var code=last.ActiveScriptName=="SYSTEM4.BIN"?preparation.ReadPinnedSource788("SYSTEM4.BIN"):
                            session.Closure.Values.Single(s=>s.LogicalId==last.ActiveScriptName).Script;
                        if(code.TryGetInstruction(last.StopByteOffset,out var call)&&call.Opcode==3&&call.ArgumentCount==1)
                        {
                            target=vm.ReadReplayOperand698(call.Argument(0));prepared=session.Closure.TryGetValue(target.Value,out var called);name=called?.LogicalId;
                            try{preparation.RegisteredAdmission820.DemandNumeric(target.Value);admitted=true;}
                            catch(Exception refusal){admitted=false;numericRefusalType=refusal.GetType().FullName;}
                        }
                    }
                    File.WriteAllText(Path.Combine(output,"failure-call914.json"),JsonSerializer.Serialize(new{target,admitted,prepared,name,numericRefusalType,vm.NativeInputSlot,
                        source=last?.ActiveScriptName,opcode=last?.StopOpcode,at=last?.StopByteOffset,reason=last?.StopReason,
                        missingPreparedOrigin=last?.StopLabel.Contains("Unprepared guarded restored-story child:")==true,
                        scope="Numeric terminalcall metadata only;no new VFS resolution/content inspection or admission change."},new JsonSerializerOptions{WriteIndented=true}));
                }
                catch(Exception observation){File.WriteAllText(Path.Combine(output,"failure-call914-observer.json"),JsonSerializer.Serialize(new{metadataError=observation.GetType().FullName}));}
                client.Dispose();
                File.WriteAllText(Path.Combine(output,"failure-retirement911.json"),JsonSerializer.Serialize(new{client.Lifetime.Complete,client.Sound.Retired729,vm.NativeRestoreFaulted817,retirement=client.Lifetime.Stages,
                    modeKnown=vm.TryGetGlobalInteger(0,out int failedMode),failedMode,dayKnown=vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out int failedDay),failedDay,source=vm.NativeRestoreActiveSource857}));
                throw;
            }
        }
        client.Dispose();Check(client.Lifetime.Complete&&!client.Game.HasCanonicalSession&&client.Sound.Retired729&&vm.NativeRestoreFaulted817,"entire owned graph retired");
        File.WriteAllText(Path.Combine(output,"first907.json"),JsonSerializer.Serialize(new{status=action910?"PASS_PRIVATE_GUARDED_FAMILY_ORDINARY_CONTINUATION":"PASS_PRIVATE_GUARDED_FAMILY_FIRST_OUTCOME",checks,source=profile.Source.Name,id=profile.Source.Id,savedDay=profile.SavedDays,secondary=profile.Source.Secondary,hash,retirement=client.Lifetime.Stages,
            ordinaryAction=action==null?null:new{action.Before,action.After,action.Outcome,action.Settled,ordinal=client.Game.NativeInputOrdinal,source=action.Trace.ActiveScriptName,action.Trace.StopOpcode,action.Trace.StopByteOffset,expectedAfterDay=afterDay915??profile.SavedDays,dayWitness=afterDay915.HasValue?"Save914failure-retirement911.json numeric witness;not nativeparity":"unchanged savedday"},
            scope="Genuine saved context/synthetic constructor caller;private guarded initialization/firstframe/mode/day/receipt/GameSession/fullretirement. If ordinaryAction present:one real productionbridge/GameSession acknowledgement. No actualTitleadoption/user/native/normalperformance/fullcorpus acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS907 {profile.Source.Name} privatefirstframe/day{profile.SavedDays}/reloads{profile.Source.Secondary}/receipt/allretirement:{checks}checks");
    }
    internal static void Run(string root,string output,bool action910=false)
    {
        using var doc=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/Save783/HeadlessB/corpus783/restore-corpus783.json")));
        var cases=doc.RootElement.GetProperty("cases").EnumerateArray().Where(c=>c.GetProperty("Failure").ValueKind==JsonValueKind.Null&&c.GetProperty("Fixture").GetString()!.StartsWith("Ported Game")&&
            c.GetProperty("Sources").EnumerateArray().Any(s=>s.GetProperty("Id").GetUInt32() is 109 or 7644 or 9776 or 10225 or 10241 or 10306 or 10377 or 50331650 or 50331926 or 50331947))
            .OrderBy(c=>c.GetProperty("Resources").GetInt32()).ThenBy(c=>c.GetProperty("Records").GetInt32()).ThenBy(c=>c.GetProperty("Bytes").GetInt32()).ThenBy(c=>c.GetProperty("Fixture").GetString(),StringComparer.Ordinal)
            .GroupBy(c=>c.GetProperty("LastSource").GetString()).Select(g=>g.First()).ToArray();
        var results=new List<object>();
        foreach(var entry in cases)
        {
            string fixture=entry.GetProperty("Fixture").GetString()!,name=entry.GetProperty("LastSource").GetString()!;
            string dir=Path.Combine(output,"case"+results.Count);Directory.CreateDirectory(dir);
            try
            {
                RestoreSession788Tests.Run(root,dir,true,true,owned832:true,story879:true,fixture907:fixture,firstFamily907:true,actionFamily910:action910);
                results.Add(new{fixture,source=name,status="PASS",failure=(string?)null});
            }
            catch(Sys4CanonicalRestoreClient832.IncompleteRetirement){throw;}
            catch(AggregateException){throw;}
            catch(TimeoutException){throw;}
            catch(Exception e)
            {
                string raw=e.ToString();File.WriteAllText(Path.Combine(dir,"failure907.txt"),raw);
                results.Add(new{fixture,source=name,status="REFUSED_OR_FAILED",failure=raw});
                Console.WriteLine("FAMILY907_FAILURE source="+name+"\n"+raw);
            }
        }
        File.WriteAllText(Path.Combine(output,"families907.json"),JsonSerializer.Serialize(new{status="COMPLETED_BOUNDED_FAMILY_ATTEMPTS",results,scope="Per-family genuine private firstframe attempts;retained failures do not abort other safely retired cases.No fullcorpus/gameplay/Titleadoption acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        if(results.Count!=10||Directory.GetFiles(output,"failure907.txt",SearchOption.AllDirectories).Length!=0)
            throw new InvalidOperationException("Family907 matrix has retained refusals/failures or incomplete family coverage.");
    }
}
