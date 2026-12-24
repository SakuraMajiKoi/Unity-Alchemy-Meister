using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
// Bounded private first outcomes of saves admitted by properties (965: also of those made inside a story).
// One failing case never hides or stops the remaining safely retired cases.
internal static class RestoreModes946Tests
{
    internal static void First(Sys4NativeLoadPreparation733 preparation,Sys4NativeRestoreCaller788 caller,Sys4NativeBgmFadeManager.Snapshot730 music,Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,Sys4CanonicalFonts.CatalogInputs catalog,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Modes946: "+why);}
        int savedMode=Sys4CanonicalLoadAdmission946.CheckSources(preparation);
        using var client=Sys4CanonicalRestoreClient832.Prepare(preparation,caller,music,sound,files,catalog,observedFirst855:r=>{
            File.WriteAllText(Path.Combine(output,"first-costs946.json"),JsonSerializer.Serialize(new{r.CompleteFrameCount,r.MaximumFrameMilliseconds,r.Milliseconds,
                frames=r.CompleteFrames.Select(s=>new{s.Poll,s.Milliseconds,s.Presents,s.AutomaticDraw,source=s.Trace.ActiveScriptName,s.Trace.StopOpcode,s.Trace.StopByteOffset,s.Trace.StopLabel}),
                scope="Private complete passes, including failure; not normal Unity, native, 2s or C3 acceptance."}));
        });
        var vm=client.Session.Core.Vm;
        Check(client.Game.HasCanonicalSession&&ReferenceEquals(client.Game.ActiveVm,vm)&&client.Game.NativeInputOrdinal==0,"unused same GameSession epoch");
        Check(vm.TryGetGlobalInteger(0,out int mode)&&mode==savedMode&&vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out int day)&&day==preparation.SavedDays834,"saved mode/day preserved");
        bool story=savedMode==Sys4CanonicalStoryRestoreProfile891.Mode; // 965: only a save made inside a story continues one
        Check(client.Session.RestoredStory964 is {} stories&&stories.Running==story&&stories.Admitted.Count==(story?1:0),"story owner attached, and only the saved story in this first outcome");
        var receipt=new Sys4CanonicalRestoreOutcome834(client);long frame=vm.FrameCount;uint rng=vm.RandomState;ulong time=client.Session.Clock!.Time;
        receipt.RequireReady();receipt.RequireReady();Check(vm.FrameCount==frame&&vm.RandomState==rng&&client.Session.Clock.Time==time,"ready receipt is nonmutating");
        string hash=LoadAdmission946Tests.Hash(client.Session.RestoreFirstFrame828.ToArray());
        if(SaveThumbnail955PairTests.Enabled)SaveThumbnail955PairTests.Observe(Environment.GetCommandLineArgs()[1],output,client.Session.RestoreFirstFrame828.ToArray(),savedMode);
        var trace=client.First.Trace;
        client.Dispose();Check(client.Lifetime.Complete&&!client.Game.HasCanonicalSession&&client.Sound.Retired729&&vm.NativeRestoreFaulted817,"entire owned graph retired");
        File.WriteAllText(Path.Combine(output,"first946.json"),JsonSerializer.Serialize(new{status="PASS_PRIVATE_FIRST_OUTCOME",checks,mode=savedMode,day=preparation.SavedDays834,source=trace.ActiveScriptName,trace.StopOpcode,trace.StopByteOffset,
            client.SourceInstructions,firstFrameSha256=hash,retirement=client.Lifetime.Stages,scope="Genuine save with synthetic constructor caller. No Title adoption, input, normal Unity frame, native or gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS946 mode{savedMode}/day{preparation.SavedDays834} first outcome {trace.ActiveScriptName}/receipt/retirement:{checks}checks");
    }
    // request: comma-separated InputsA slots, or "field" for every admitted
    // Field save. Omitted: the automatic selection by saved facts.
    internal static void Run(string root,string output,string? request=null)
    {
        var vfs=new LoadAdmission946Tests.CountingVfs(LoadAdmission946Tests.Vfs(root,output));
        byte[] ini=File.ReadAllBytes(Path.Combine(root,LoadAdmission946Tests.Inputs,"SYS4REG.INI"));
        using var corpus=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/Save783/HeadlessB/corpus783/restore-corpus783.json")));
        var admitted=new List<(LoadAdmission946Tests.Decision Decision,int Records,string DatSha)>();
        foreach(var entry in corpus.RootElement.GetProperty("cases").EnumerateArray().Where(c=>c.GetProperty("Fixture").GetString()!.StartsWith("Ported Game",StringComparison.Ordinal)))
        {
            string fixture=entry.GetProperty("Fixture").GetString()!;byte[] dat=File.ReadAllBytes(Path.Combine(root,fixture));
            var decision=LoadAdmission946Tests.Decide(vfs,fixture,dat,ini);
            if(decision.Result=="admitted")admitted.Add((decision,entry.GetProperty("Records").GetInt32(),LoadAdmission946Tests.Hash(dat)));
        }
        // Selected by saved facts: lowest day, highest day, fewest and most
        // records per mode. Slot106 is the separately requested case.
        var selected=new SortedDictionary<int,(string Fixture,int Mode,int Day,int Records,string DatSha,List<string> Reasons)>();
        void Select((LoadAdmission946Tests.Decision Decision,int Records,string DatSha) c,string reason)
        {
            if(!selected.TryGetValue(c.Decision.Slot,out var row))
                selected.Add(c.Decision.Slot,row=(c.Decision.Fixture,c.Decision.Mode!.Value,c.Decision.Day!.Value,c.Records,c.DatSha,new()));
            row.Reasons.Add(reason);
        }
        if(request=="field")foreach(var c in admitted.Where(c=>c.Decision.Mode==Sys4CanonicalRestoreModes837.Field855))Select(c,"every admitted Field save");
        else if(request!=null)foreach(var text in request.Split(',')){int slot=int.Parse(text);Select(admitted.Single(c=>c.Decision.Slot==slot),"requested slot"+slot);}
        else foreach(var mode in admitted.GroupBy(c=>c.Decision.Mode).OrderBy(g=>g.Key))
        {
            var rows=mode.OrderBy(c=>c.Decision.Slot).ToArray();
            Select(rows.MinBy(c=>c.Decision.Day),"mode"+mode.Key+" lowest day");Select(rows.MaxBy(c=>c.Decision.Day),"mode"+mode.Key+" highest day");
            Select(rows.MinBy(c=>c.Records),"mode"+mode.Key+" fewest records");Select(rows.MaxBy(c=>c.Records),"mode"+mode.Key+" most records");
        }
        if(request==null)Select(admitted.Single(c=>c.Decision.Slot==106),"requested slot106");
        var results=new List<object>();int passed=0;
        void Write(string status)=>File.WriteAllText(Path.Combine(output,"modes946.json"),JsonSerializer.Serialize(new{status,admitted=admitted.Count,selected=selected.Count,passed,results,
            scope="Private first outcomes of selected genuine saves. No Unity, Title adoption, input, native, 2s or gameplay acceptance; unselected saves are not covered."},new JsonSerializerOptions{WriteIndented=true}));
        foreach(var (slot,c) in selected)
        {
            string dir=Path.Combine(output,"slot"+slot.ToString("000"));Directory.CreateDirectory(dir);
            var watch=System.Diagnostics.Stopwatch.StartNew();string? failure=null;Exception? unsafeRetirement=null;
            try{RestoreSession788Tests.Run(root,dir,true,true,owned832:true,fixture907:c.Fixture,modes946:true);}
            catch(Exception e)
            {
                failure=e.ToString();File.WriteAllText(Path.Combine(dir,"failure946.txt"),failure);
                Console.WriteLine("MODES946_FAILURE slot="+slot+" mode="+c.Mode+" day="+c.Day+"\n"+failure);
                // Hosts that did not retire could invalidate every later case.
                if(e is AggregateException or TimeoutException)unsafeRetirement=e;
            }
            if(LoadAdmission946Tests.Hash(File.ReadAllBytes(Path.Combine(root,c.Fixture)))!=c.DatSha)throw new InvalidDataException("Modes946 input changed: "+slot);
            if(failure==null)passed++;
            results.Add(new{slot,c.Mode,c.Day,c.Records,reasons=c.Reasons,seconds=watch.Elapsed.TotalSeconds,status=failure==null?"PASS":"FAILED",failure});
            Write("INCOMPLETE");
            if(unsafeRetirement!=null)throw new InvalidOperationException("Modes946 stopped because private hosts did not retire.",unsafeRetirement);
        }
        Write(passed==selected.Count?"PASS_ALL_SELECTED":"COMPLETED_WITH_RETAINED_FAILURES");
        Console.WriteLine($"MODES946 selected{selected.Count}/passed{passed}/failed{selected.Count-passed} of {admitted.Count} admitted InputsA saves");
        if(passed!=selected.Count)throw new InvalidOperationException("Modes946 has retained failures.");
    }
}
