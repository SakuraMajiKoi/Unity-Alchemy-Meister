using System.Diagnostics;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Kamidori.Vfs;
// Story boundary of property-admitted restores. User decision 2026-12-24: the
// 946 refusal of the event stories, of SC5300 and of the registered scenes is
// withdrawn, so this test now expects every one of them to be admitted and the
// scheduled call to run. Its former partition of the corpus into refused and
// ordinary scripts has no object any more. Numeric IDs, names and counts only.
internal static class StoryRefusal946Tests
{
    private const uint Mode=0,EventRow=0xFEC10,EventTable=0x1372DD;
    private static string Save(int slot)=>Path.Combine(LoadAdmission946Tests.Inputs.Replace('/','\\'),"SAVE",Sys4NativeSaveListing.SlotFileName(slot));
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("StoryRefusal946: "+why);}
        var vfs=LoadAdmission946Tests.Vfs(root,output);var admission=Sys4CanonicalRegisteredSources.Read(vfs);
        var scripts=new Dictionary<int,Sys4ResolvedScript>();var registered=new List<int>();
        void Add(int id)
        {
            string name;try{name=vfs.GetNumericLogicalId(id);}catch(Exception e)when(e is IOException or InvalidDataException or KeyNotFoundException or ArgumentException){return;}
            if(!name.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase))return;
            if(!admission.CanPrepareCold(id)){registered.Add(id);return;}
            scripts.Add(id,new Sys4ResolvedScript(id,name,Sys4ScriptParser.Parse(vfs.ResolveNumeric(id).ReadAllBytes())));
        }
        int entries=Sys4IndexReader.Read(vfs.Resolve("SYS4INI.BIN").ReadAllBytes()).Entries.Count;
        for(int n=0;n<entries;n++)Add(n);
        foreach(int ns in vfs.MountedAppendNamespaces)for(int n=0;n<4096;n++)Add(ns<<24|n);
        var system4=scripts[0].Script;Check(scripts[0].LogicalId=="SYSTEM4.BIN","root script identity");
        // Independent table oracle: literal writes of SCINIT and its mounted appends.
        var table=scripts.Values.Where(s=>s.LogicalId=="SCINIT.BIN"||s.LogicalId.EndsWith("$SCINIT.BIN",StringComparison.Ordinal)).SelectMany(s=>s.Script.Instructions)
            .Where(i=>i.Opcode==0x55&&i.Argument(0).Type==3&&i.Argument(0).RawValue is >=0x1372DD and <0x3D4180&&i.Argument(1).Type==0).Select(i=>unchecked((int)i.Argument(1).RawValue)).ToHashSet();

        // Every event story, SC5300 and every registered scene passes the source admission, by number.
        foreach(int id in table.Concat(registered)){admission.DemandNumeric(id);Check(true,"admitted "+id);}
        Check(table.Contains(11911)&&table.Count>200&&registered.Count>40&&registered.All(admission.IsRegistered),"corpus counts: events="+table.Count+" registered="+registered.Count);

        // Stories with the unimplemented opcode 0x24F still stop there.
        var stops=scripts.Where(s=>s.Value.Script.Instructions.Any(i=>i.Opcode==0x24F)).Select(s=>s.Key).OrderBy(id=>id).ToArray();
        Console.WriteLine("OP24F scripts="+string.Join(",",stops)+" events="+string.Join(",",stops.Where(table.Contains))+" registered="+registered.Count(id=>Sys4ScriptParser.Parse(vfs.ResolveNumeric(id).ReadAllBytes()).Instructions.Any(i=>i.Opcode==0x24F)));

        // Real Town and SYSTEM4 scripts, one ordinary destination click. The saves'
        // own choice comes first; then only that event's table cell is changed.
        var live=new List<object>();int rows103=0;
        void Live(int slot,int? cell,string why)
        {
            string dir=Path.Combine(output,$"live{slot:000}-{cell?.ToString()??"authored"}");Directory.CreateDirectory(dir);
            RestoreSession788Tests.Run(root,dir,true,true,owned832:true,fixture907:Save(slot),live946:(prep,packet,music,sound,files,catalog,counting)=>
            {var (row,receipt)=Attempt(prep,packet,music,sound,files,catalog,counting,slot,rows103,cell,why,Check);if(slot==103)rows103=row;live.Add(receipt);});
        }
        Live(103,null,"the save's own authored event");
        Live(103,870,"story script already in the prepared closure");
        Live(103,registered.Min(),"registered scene named by a changed table cell");
        Live(103,-1,"unprepared script that is no story, named by a changed table cell");
        File.WriteAllText(Path.Combine(output,"story-refusal946.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,eventTable=table.Count,registered=registered.Count,live,
            scope="Source admission of the whole event table and registry; four scheduled calls in genuine restored Town sessions with a synthetic constructor caller, up to the first message. The first changes nothing; the others change one event-table cell. No Unity, native or gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS story-refusal946: {checks} checks; {table.Count} events and {registered.Count} registered scenes admitted, {live.Count} live scheduled calls.");
    }
    private static (int Row,object Receipt) Attempt(Sys4NativeLoadPreparation733 prep,Sys4NativeRestoreCaller788 packet,Sys4NativeBgmFadeManager.Snapshot730 music,Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,
        Sys4CanonicalFonts.CatalogInputs catalog,LoadAdmission946Tests.CountingVfs counting,int slot,int row,int? cell,string why,Action<bool,string> check)
    {
        void Check(bool ok,string what)=>check(ok,"slot"+slot+" "+why+": "+what);
        using var client=Sys4CanonicalRestoreClient832.Prepare(prep,packet,music,sound,files,catalog);
        var session=client.Session;var vm=session.Core.Vm;var story=session.RestoredStory964!;
        Check(story is {Running:false,Admitted.Count:0}&&prep.PropertyAdmitted946,"story owner of the restored session");
        int G(uint at)=>vm.TryGetGlobalInteger(at,out int v)?v:throw new InvalidDataException("global "+at.ToString("X"));
        int L(uint at)=>vm.TryGetLocalInteger(at,out int v)?v:throw new InvalidDataException("local "+at.ToString("X"));
        bool technical=cell==-1;
        if(technical)
        {
            var names=(IReadOnlyVfsResourceCatalog)session.Vfs;
            cell=Enumerable.Range(1,20000).First(id=>{try{return names.GetNumericLogicalId(id).EndsWith(".BIN",StringComparison.OrdinalIgnoreCase)&&!session.Closure.ContainsKey(id)&&!session.Adv!.IsStory964(id);}catch(FileNotFoundException){return false;}});
        }
        if(cell is int changed){Check(session.Closure.ContainsKey(changed)==(changed==870),"case precondition");Check(G(EventTable+(uint)row)!=changed,"the cell really changes");vm.SetGlobalInteger(EventTable+(uint)row,changed);}
        var town=session.Closure.Values.Single(s=>s.LogicalId=="TOWN.BIN").Script;vm.ObserveScriptOnManagedPath(town);
        int presentations=0,storySteps=0,observed=0,closure=session.Closure.Count;
        vm.ManagedInstruction+=(source,i)=>{
            observed++;if(!story.Running)return;storySteps++;
            if(i.Opcode is 0x6e or 0x196 or 0xc4)presentations++;
        };
        var input=Sys4InputSnapshot.AvailableIdle;var point=CanonicalWorkshop674.Point(L,2,0xB,0xF,0x19F,0x203,0x267); // First destination row; rows0/1 advance days.
        var trace=new RouteTrace(vm);var click=new RouteTableClick("Restored Town first destination",point,2,1,s=>input=s);
        client.Session.Clock!.StopRecordingForDevelopmentLive();
        var watch=Stopwatch.StartNew();int poll=0;string label="";
        try
        {
            counting.Clear();click.Step(vm,trace,0,false);
            while(label.Length==0&&presentations==0)
            {
                if(watch.Elapsed.TotalSeconds>40)throw new TimeoutException("Story attempt deadline at "+vm.NativeRestoreActiveSource857+"/"+vm.NativeSavedInstructionByte716.ToString("X"));
                var tick=client.Game.Tick(client.Game.CanonicalWorkPending?default:input);poll++;
                if(tick.Trace.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit)){label=tick.Trace.StopLabel??"";Check(tick.Status==GameTickStatus.Terminal&&label.Length>0,"refusal is terminal, status "+tick.Status);break;}
                if(!Sys4CanonicalFrameHost.IsInstructionBudgetPass(tick.Trace)&&!Sys4CanonicalFrameHost.IsBlockedHostPass(tick.Trace)&&!(tick.Trace.FrameExecutedInstructionCount==0&&tick.Trace.StopLabel=="native-short-sleep-pending"))
                {client.Game.PresentCanonicalFrame();if(!click.Complete)click.Step(vm,trace,poll);}
            }
        }
        finally{trace.Detach();}
        int id=G(0x4F6);
        Check(G(Mode)==1&&(cell==null||id==cell&&G(EventRow)==row)&&G(EventTable+(uint)G(EventRow))==id,$"ordinary Town choice reached SYSTEM4's scheduled call; mode={G(Mode)} row={G(EventRow)}/{row} scheduled={id} at {vm.NativeRestoreActiveSource857}/{vm.NativeSavedInstructionByte716:X} label={label}");
        if(technical)
        {
            Check(label.Contains("unprepared")&&vm.NativeRestoreActiveSource857=="SYSTEM4.BIN"&&vm.NativeSavedInstructionByte716==0x13E0,"technical refusal at the call, actual: "+label);
            Check(storySteps==0&&observed>0&&session.Closure.Count==closure&&!counting.Numbers.Contains(id),"nothing ran and no source was added or read");
        }
        else
        {
            // Script 870 stops at opcode 0x24F, which the VM does not implement yet: a technical refusal that stays (user decision 2026-12-24).
            bool unknown=cell==870&&label=="op_24F"&&vm.NativeRestoreActiveSource857!="SYSTEM4.BIN";
            Check((label.Length==0&&presentations>0||unknown)&&storySteps>0&&story.Running&&story.Admitted.Contains(id),"the story runs to its first message, actual label: "+label);
            Check(session.Closure.ContainsKey(id)&&session.Adv!.IsStory964(id)&&vm.OpaqueNativeTextReads698==0,"prepared in the ordinary form");
        }
        client.Dispose();Check(client.Lifetime.Complete&&client.Sound.Retired729,"owners retired");
        return (G(EventRow),new{slot,id,why,row=G(EventRow),label,polls=poll,resolutionsAfterChoice=counting.Total,seconds=watch.Elapsed.TotalSeconds});
    }
    // The existing ordinary-action tests, unchanged, on property-admitted preparations.
    internal static void Play(string root,string output)
    {
        void Case(string name,Action<string> run)
        {string dir=Path.Combine(output,name);Directory.CreateDirectory(dir);var watch=Stopwatch.StartNew();run(dir);Console.WriteLine($"PLAY946 {name} seconds={watch.Elapsed.TotalSeconds:F1}");}
        Case("town-day",dir=>RestoreSession788Tests.Run(root,dir,true,true,false,true,true,true,false,true,admitted946:true));
        Case("map-town",dir=>RestoreSession788Tests.Run(root,dir,true,true,owned832:true,map837:true,admitted946:true));
        Case("field-minimap",dir=>RestoreSession788Tests.Run(root,dir,true,true,owned832:true,field855:true,admitted946:true));
        Case("workshop-return",dir=>RestoreSession788Tests.Run(root,dir,true,true,owned832:true,workshop871:true,admitted946:true));
        Console.WriteLine("PASS admitted-play946: Town day, Map to Town, Field minimap and Workshop return with the story owner attached.");
    }
}
