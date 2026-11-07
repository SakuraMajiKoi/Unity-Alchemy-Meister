using System.Diagnostics;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

internal static class PersistentWorkshop919Tests
{
    internal static void Inspect(Sys4NativeLoadPreparation733 prep,Sys4NativeRestoreCaller788 caller,Sys4NativeBgmFadeManager.Snapshot730 music,Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,Sys4CanonicalFonts.CatalogInputs catalog,byte[] original,Dictionary<uint,int> sharedIntegers,Dictionary<uint,string> sharedStrings,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Persistent919: "+why);}
        var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(original,64*1024*1024));
        using var client=Sys4CanonicalRestoreClient832.Prepare(prep,caller,music,sound,files,catalog,prepareHostInput834:true,observedFirst855:r=>
            File.WriteAllText(Path.Combine(output,"first-costs919.json"),JsonSerializer.Serialize(new{r.CompleteFrameCount,r.MaximumFrameMilliseconds,r.Milliseconds,frames=r.CompleteFrames.Select(f=>new{f.Poll,f.Milliseconds,f.Presents,source=f.Trace.ActiveScriptName,f.Trace.StopOpcode,f.Trace.StopByteOffset}),scope="Private reconstruction completepasses first64plusallslow;not normalUnity/native performance."})));
        var session=client.Session;var vm=session.Core.Vm;
        Check(prep.SavedMode834==6&&Sys4CanonicalRestoreModes837.Ready(6,client.First.Trace),"genuine32 canonical Workshop firstframe");
        new Sys4CanonicalRestoreOutcome834(client).RequireReady();checks++;
        int G(uint key)=>vm.TryGetGlobalInteger(key,out int value)?value:throw new InvalidDataException("Required canonical field missing "+key.ToString("X"));
        var initial=new int[2000];
        for(uint item=0;item<2000;item++){initial[item]=slot.Integer(0x7EA4Fu+item);Check(client.Game.TryReadCanonicalItemQuantity((int)item,out int actual)&&actual==initial[item],"original stock before input");}
        int initialMoney=G(0x7EA39),initialRecipes=Enumerable.Range(0,2000).Count(i=>G(0x8115Fu+(uint)i)!=0);
        var sharedDifferences=new List<string>();
        foreach(var p in sharedIntegers)if(!vm.TryReadNativeSharedInteger762(p.Key,out int value)||value!=p.Value)sharedDifferences.Add("integer:"+p.Key.ToString("X"));
        foreach(var p in sharedStrings)if(!vm.TryReadNativeSharedString762(p.Key,out string value)||!string.Equals(value,p.Value,StringComparison.Ordinal))sharedDifferences.Add("string:"+p.Key.ToString("X"));
        File.WriteAllText(Path.Combine(output,"shared-owner919.json"),JsonSerializer.Serialize(new{originalIntegerEntries=sharedIntegers.Count,originalStringEntries=sharedStrings.Count,actualIntegerEntries=vm.NativeSharedIntegerCount762,actualStringEntries=vm.NativeSharedStringCount762,sharedDifferences,
            scope="All imported original shared entries versus actual canonical current-data owners after genuine numbered32 callbacks/sourceinitialization/firstframe. No catalog application, semantic ending/NG+ proof, repeated live load/newgame/writer/restart lifetime inferred."},new JsonSerializerOptions{WriteIndented=true}));
        Check(sharedDifferences.Count==0,"original shared maps retained through genuine numbered reconstruction");
        var input=Sys4InputSnapshot.AvailableIdle;var stages=new List<string>();var samples=new List<object>();int complete=0,passes=0;double maximum=0;object? last=null;
        var reveal=new CanonicalDevelopmentReveal651(down=>session.RestoreDeviceInput788!.QueueMouseMessage(0,down));
        var messages=new CanonicalMessageInput586(down=>session.RestoreDeviceInput788!.QueueMouseMessage(0,down));
        Sys4Script Source(string name)=>session.Closure.Values.Single(s=>s.LogicalId==name).Script;
        using var action=new CanonicalWorkshopCraft676(vm,s=>input=s,stage=>stages.Add(stage),()=>session.RestoreNativePresents827,
            Source("SALE.BIN"),Source("ALCHEMY.BIN"),Source("STUDIO.BIN"),source=>session.Closure.Values.FirstOrDefault(s=>ReferenceEquals(s.Script,source))?.LogicalId??"",
            pass=>{if(vm.NativeAdvText is Sys4NativeAdvText adv)reveal.Observe(pass.StopLabel,pass.StopOpcode,adv.TimedShowCount,adv.Native59394,vm.NativeHostFlagsA5198,session.RestoreDeviceInput788!.MouseBinding(0));messages.Observe(pass);},
            synthesize:true,requireTutorialConsumption:false);
        var watch=Stopwatch.StartNew();
        try
        {
            action.Begin(client.First.Trace);
            while(watch.Elapsed.TotalSeconds<25&&!action.Completed)
            {
                var frame=Stopwatch.StartNew();bool pending=client.Game.CanonicalWorkPending;
                var snapshot=pending?default:session.RestoreInputBridge834!.Observe(input);
                var tick=client.Game.Tick(snapshot);passes++;var t=tick.Trace;last=new{source=t.ActiveScriptName,t.StopOpcode,t.StopByteOffset,t.StopLabel};
                if(tick.Status!=GameTickStatus.Advanced)throw new InvalidOperationException("Original Workshop craft stopped: "+t.ActiveScriptName+"/"+t.StopByteOffset+"/"+t.StopOpcode+"/"+t.StopLabel);
                var gate=client.Game.CanonicalWorkPending?(Sys4CanonicalFrameHost.GatedResult?)null:client.Game.PresentCanonicalFrame();
                if(gate.HasValue){double ms=frame.Elapsed.TotalMilliseconds;complete++;maximum=Math.Max(maximum,ms);if(complete<=64||ms>16.67)samples.Add(new{ms,source=t.ActiveScriptName,t.StopOpcode,t.StopByteOffset,t.StopLabel});}
                if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||Sys4CanonicalFrameHost.IsBlockedHostPass(t)){Thread.Sleep(1);continue;}
                action.Step(t);if(t.FrameExecutedInstructionCount==0&&t.StopLabel=="native-short-sleep-pending")Thread.Sleep(1);
            }
            Check(action.Completed&&action.CommitCount919>0,"actual original-state input-only synthesis and Workshop return: "+action.ReturnReadiness919);
            var changed=Enumerable.Range(0,2000).Where(i=>G(0x7EA4Fu+(uint)i)!=initial[i]).Select(i=>new{id=i,before=initial[i],after=G(0x7EA4Fu+(uint)i)}).ToArray();
            Check(changed.Length>0,"real stock effect from original restored quantities");
            Check(G(0x7EA39)==initialMoney,"source-accounted original currency preserved");
            File.WriteAllText(Path.Combine(output,"persistent-effects919.json"),JsonSerializer.Serialize(new{status="PASS_ORIGINAL_WORKSHOP_INPUT_EFFECT",checks,initialMoney,afterMoney=G(0x7EA39),initialRecipes,afterRecipes=Enumerable.Range(0,2000).Count(i=>G(0x8115Fu+(uint)i)!=0),changed,action.CommitCount919,action.TutorialConsumptions919,action.Events,stages,
                originalRestored=true,valuesVerified=true,gameplayEffectsVerified=true,newSaveWritten=false,processRestartRoundtrip=false,
                scope="Genuine numbered32 real canonical GameSession/input bridge/Sale/Alchemy/positive native quantity/craft/notification/Workshopreturn;full2000stock accounting reuses676/619, observed authored packets and source-verified optional tutorial consumption. Synthetic constructor caller;not actual Title/Unity/native effects/full gameplay/persistence acceptance. Shared all-entry firstframe comparison is separate."},new JsonSerializerOptions{WriteIndented=true}));
        }
        finally{File.WriteAllText(Path.Combine(output,"action-costs919.json"),JsonSerializer.Serialize(new{settled=action.Completed,passes,complete,maximum,samples,last,action.LastImageSource919,action.LastImageByte919,action.ReturnReadiness919,events=action.Events,stages,scope="All first64plusallslow complete private input/effect passes;no images/text/voices exported;not normalUnity/native performance."},new JsonSerializerOptions{WriteIndented=true}));}
        client.Dispose();Check(client.Lifetime.Complete&&client.Sound.Retired729&&!client.Game.HasCanonicalSession,"all owners retired");
        Console.WriteLine($"PASS919 original Workshop quantities/craft effect and shared-owner retention:{checks}checks");
    }
    internal static void Run(string root,string output)=>RestoreSession788Tests.Run(root,output,true,true,owned832:true,fixture907:"Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE32.DAT",workshopEffect919:true);
}
