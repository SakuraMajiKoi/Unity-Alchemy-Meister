using System.Diagnostics;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Kamidori.Vfs;
// Story boundary of property-admitted restores. Numeric IDs, catalogue names,
// opcode counts and counting stubs only: no story string, image or voice is read,
// and no refused script is ever supplied to a VM.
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

        // Counting inner resolver: a refused ID must never reach it.
        var asked=new List<int>();
        (Sys4Vm Vm,Sys4CanonicalStoryRefusal946 Refusal) Guarded(IReadOnlyCollection<int> events,Sys4Script? sys=null)
        {var vm=new Sys4Vm{ExternalScriptResolver=id=>{asked.Add(id);return scripts[17652];}};return(vm,new Sys4CanonicalStoryRefusal946(vm,admission,sys??system4,events,scripts));}
        var (testVm,refusal)=Guarded(table);
        Check(refusal.Installed&&refusal.Refusals==0&&asked.Count==0,"construction resolves nothing");
        foreach(int id in refusal.Refused.OrderBy(i=>i))
        {
            Sys4CanonicalStoryRefusal946.StoryScriptRefused? seen=null;try{testVm.ExternalScriptResolver!(id);}catch(Sys4CanonicalStoryRefusal946.StoryScriptRefused e){seen=e;}
            Check(seen?.Resource==id&&seen.Message.StartsWith("Slot946 refuses story script "+id+":",StringComparison.Ordinal)&&asked.Count==0,"named refusal before the inner resolver: "+id);
        }
        Check(refusal.Refusals==refusal.Refused.Count,"every refusal counted");
        foreach(int id in registered)
        {bool own=false;try{testVm.ExternalScriptResolver!(id);}catch(Sys4CanonicalRegisteredSources.AdmissionFailure){own=true;}Check(own&&asked.Count==0,"registered scene keeps its own earlier refusal");}
        // Negative control: the same stub does answer once the ID is ordinary.
        foreach(int id in new[]{17734,17567,17735,17736,17652}){asked.Clear();testVm.ExternalScriptResolver!(id);Check(asked.SequenceEqual(new[]{id}),"ordinary script passes unchanged "+id);}
        var guardedResolver=testVm.ExternalScriptResolver;testVm.ExternalScriptResolver=id=>scripts[17652];Check(!refusal.Installed,"replaced resolver is no longer installed");
        testVm.ExternalScriptResolver=guardedResolver;Check(refusal.Installed,"same resolver is installed");
        void Unsupported(Func<object> make,string why){bool no=false;try{make();}catch(NotSupportedException){no=true;}Check(no,why);}
        Unsupported(()=>Guarded(table.Where(i=>i!=109).ToArray()),"table without SYSTEM4's own scenario");
        Unsupported(()=>Guarded(Array.Empty<int>()),"empty event table");
        Unsupported(()=>Guarded(table,new Sys4Script(system4.Header,system4.Instructions.Where(i=>i.Opcode!=3||i.Argument(0).Type!=3).ToArray(),system4.InstructionDataEnd)),"SYSTEM4 without its scheduled call");

        // Partition of the whole effective unregistered corpus: every script with
        // message, ruby, voice or picture-routine sites is refused, or is one of
        // these reviewed ordinary UI/help/battle owners, or cannot be reached.
        var ordinary=new HashSet<string>{"HISTORY.BIN","CIMES.BIN","DIMES.BIN","FAMES.BIN","ITMES.BIN","SKMES.BIN","VIMES.BIN","SHOWGROW.BIN","BTL.BIN","FIELD.BIN","CONFIG1.BIN","CONFIG2.BIN","CONFIG3.BIN","CONFIG4.BIN","CONFIG5.BIN","GSMES.BIN","CGMODE.BIN","HOSOKU.BIN","EUSHMES.BIN","ROOM.BIN"};
        var callers=scripts.Values.SelectMany(s=>s.Script.Instructions.Where(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==0).Select(i=>(Target:unchecked((int)i.Argument(0).RawValue),Caller:s.NumericId))).ToLookup(p=>p.Target,p=>p.Caller);
        bool Presents(Sys4Script s)=>s.Instructions.Any(i=>i.Opcode is 0x6e or 0x196 or 0xc4||i.Opcode==0x1f9&&i.Argument(0).Type==3&&i.Argument(0).RawValue==0xFD41B);
        string Base(string name)=>name.StartsWith('$')?name[(name.LastIndexOf('$')+1)..]:name;
        int presenting=0,story=0;var unreachable=new List<object>();
        foreach(var s in scripts.Values.Where(s=>Presents(s.Script)))
        {
            presenting++;if(refusal.Refused.Contains(s.NumericId)){story++;continue;}
            if(ordinary.Contains(Base(s.LogicalId)))continue;
            Check(callers[s.NumericId].All(refusal.Refused.Contains),"unlisted presenting script has only refused callers: "+s.NumericId);
            unreachable.Add(new{s.NumericId,s.LogicalId,refusedCallers=callers[s.NumericId].Count()});
        }
        Check(story>200&&unreachable.Count==4,"partition counts story="+story+" unreachable="+unreachable.Count);
        Check(!refusal.Refused.Any(id=>callers[id].Any(c=>!refusal.Refused.Contains(c))),"no ordinary script calls a refused script by literal");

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
        Live(103,17652,"unlisted ordinary script named by a changed table cell");
        File.WriteAllText(Path.Combine(output,"story-refusal946.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,refused=refusal.Refused.Count,eventTable=table.Count,presenting,story,unreachable,registered=registered.Count,live,
            scope="Script-resolution refusal in genuine restored Town sessions with a synthetic constructor caller. The first attempt changes nothing; the other two change one event-table cell. No story content, Unity, native or gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS story-refusal946: {checks} checks; {refusal.Refused.Count} refused, {story} of {presenting} presenting scripts are story, {live.Count} live attempts exposed nothing.");
    }
    private static (int Row,object Receipt) Attempt(Sys4NativeLoadPreparation733 prep,Sys4NativeRestoreCaller788 packet,Sys4NativeBgmFadeManager.Snapshot730 music,Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,
        Sys4CanonicalFonts.CatalogInputs catalog,LoadAdmission946Tests.CountingVfs counting,int slot,int row,int? cell,string why,Action<bool,string> check)
    {
        void Check(bool ok,string what)=>check(ok,"slot"+slot+" "+why+": "+what);
        using var client=Sys4CanonicalRestoreClient832.Prepare(prep,packet,music,sound,files,catalog);
        var session=client.Session;var vm=session.Core.Vm;var refusal=session.StoryRefusal946!;
        Check(refusal is {Installed:true,Refusals:0}&&ReferenceEquals(prep.StoryRefusal946,refusal),"installed on the restored session");
        int G(uint at)=>vm.TryGetGlobalInteger(at,out int v)?v:throw new InvalidDataException("global "+at.ToString("X"));
        int L(uint at)=>vm.TryGetLocalInteger(at,out int v)?v:throw new InvalidDataException("local "+at.ToString("X"));
        if(cell is int changed){Check(refusal.Refused.Contains(changed)==(changed==870)&&session.Closure.ContainsKey(changed),"case precondition");Check(G(EventTable+(uint)row)!=changed,"the cell really changes");vm.SetGlobalInteger(EventTable+(uint)row,changed);}
        var town=session.Closure.Values.Single(s=>s.LogicalId=="TOWN.BIN").Script;vm.ObserveScriptOnManagedPath(town);
        int presentations=0,storySteps=0,observed=0,closure=session.Closure.Count;
        vm.ManagedInstruction+=(source,i)=>{
            observed++;if(vm.ReplayActiveScript698 is int active&&refusal.Refused.Contains(active))storySteps++;
            if(i.Opcode is 0x6e or 0x196 or 0xc4)presentations++;
        };
        var input=Sys4InputSnapshot.AvailableIdle;var point=CanonicalWorkshop674.Point(L,2,0xB,0xF,0x19F,0x203,0x267); // First destination row; rows0/1 advance days.
        var trace=new RouteTrace(vm);var click=new RouteTableClick("Restored Town first destination",point,2,1,s=>input=s);
        client.Session.Clock!.StopRecordingForDevelopmentLive();
        var watch=Stopwatch.StartNew();int poll=0;string label="";
        try
        {
            counting.Clear();click.Step(vm,trace,0,false);
            while(label.Length==0)
            {
                if(watch.Elapsed.TotalSeconds>20)throw new TimeoutException("Story attempt deadline at "+vm.NativeRestoreActiveSource857+"/"+vm.NativeSavedInstructionByte716.ToString("X"));
                var tick=client.Game.Tick(client.Game.CanonicalWorkPending?default:input);poll++;
                if(tick.Trace.StopReason is not (Sys4VmStopReason.Waiting or Sys4VmStopReason.StepLimit)){label=tick.Trace.StopLabel??"";Check(tick.Status==GameTickStatus.Terminal&&label.Length>0,"refusal is terminal, status "+tick.Status);break;}
                if(!Sys4CanonicalFrameHost.IsInstructionBudgetPass(tick.Trace)&&!Sys4CanonicalFrameHost.IsBlockedHostPass(tick.Trace)&&!(tick.Trace.FrameExecutedInstructionCount==0&&tick.Trace.StopLabel=="native-short-sleep-pending"))
                {client.Game.PresentCanonicalFrame();if(!click.Complete)click.Step(vm,trace,poll);}
            }
        }
        finally{trace.Detach();}
        int id=G(refusal.ScheduledGlobal);
        Check(G(Mode)==1&&(cell==null||id==cell&&G(EventRow)==row)&&G(EventTable+(uint)G(EventRow))==id&&vm.NativeRestoreActiveSource857=="SYSTEM4.BIN"&&vm.NativeSavedInstructionByte716==0x13E0,
            $"ordinary Town choice reached SYSTEM4's scheduled call; mode={G(Mode)} row={G(EventRow)}/{row} scheduled={id} at {vm.NativeRestoreActiveSource857}/{vm.NativeSavedInstructionByte716:X} label={label}");
        if(cell==null)Check(refusal.Refused.Contains(id)&&!session.Closure.ContainsKey(id),"authored event is an unprepared story script");
        Check(label.Contains("Slot946 refuses story script "+id+" at the SYSTEM4 scheduled scenario call",StringComparison.Ordinal),"named reason, actual: "+label);
        Check(refusal.Installed&&refusal.Refusals==1&&vm.ReplayActiveScript698==0&&storySteps==0&&observed>0,"no story instruction executed");
        Check(presentations==0&&session.Closure.Count==closure,"no message, ruby or voice instruction and no added source");
        Check(!counting.Numbers.Any(n=>n==id||refusal.Refused.Contains(n)),"no refused resource reached the VFS");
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
        Console.WriteLine("PASS admitted-play946: Town day, Map to Town, Field minimap and Workshop return with the story refusal live and unmet.");
    }
}
