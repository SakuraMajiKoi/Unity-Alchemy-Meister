using System.Reflection;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

// One genuine save through the complete private restoration: counts only.
internal static class History950SessionTests
{
    internal static bool Requested{get;private set;}
    private static bool registryOnly;
    internal static void Registry(string root,string output,string fixture)
    {registryOnly=true;try{RestoreSession788Tests.Run(root,output,true,true,fixture907:fixture);}finally{registryOnly=false;}}
    //Every constructed continuation: the saved graphics registry is still exact.
    internal static bool AfterConstruction(Sys4NativeLoadPreparation733 preparation,Sys4CanonicalSession session,string output)
    {
        var d=Difference(session.Core);bool blank=session.Core.Vm.NativeSavedRecordGraph723!.Input is var saved&&!Enumerable.Range(0,saved.Count).Any(n=>saved.IdAt(n) is 0 or 1);
        string report=JsonSerializer.Serialize(new{mode=preparation.SavedMode834,saved=saved.Count,live=session.Core.Registry.Count,savedLacksRecords0And1=blank,d.Added,d.Removed,d.Changed});
        File.WriteAllText(Path.Combine(output,"history950-registry.json"),report);
        if(d.Added.Length+d.Removed.Length+d.Changed.Length!=0)throw new InvalidDataException("History950 registry: construction changed the saved graphics records "+report);
        if(registryOnly)Console.WriteLine("PASS950 registry "+report);
        return registryOnly;
    }
    private static (int[] Added,int[] Removed,int[] Changed) Difference(Sys4CanonicalSessionCore core)
    {
        var saved=core.Vm.NativeSavedRecordGraph723!.Input;var registry=core.Registry;
        var before=Enumerable.Range(0,saved.Count).ToDictionary(saved.IdAt);var after=Enumerable.Range(0,registry.Count).Select(registry.IdAt).ToHashSet();
        var a=new uint[Sys4NativeSavedRecords723.RecordWords];var b=new uint[a.Length];
        return(after.Where(id=>!before.ContainsKey(id)).Order().ToArray(),before.Keys.Where(id=>!after.Contains(id)).Order().ToArray(),
            before.Keys.Where(after.Contains).Where(id=>{saved.CopyRow(before[id],a);registry.RequireExisting(id).CopyWordsTo(b);return !a.AsSpan().SequenceEqual(b);}).Order().ToArray());
    }
    // Repeated loads in one process: Workshop19 again after other sessions, and
    // the guarded story, must give the same history facts as the first load.
    internal static void All(string root,string output)
    {
        string? first19=null;
        foreach(var (name,slot,story) in new[]{("workshop19","19",false),("workshop63","63",false),("map02","02",false),("story66","66",true),("workshop19again","19",false)})
        {
            string dir=Path.Combine(output,name);Directory.CreateDirectory(dir);
            Start(root,dir,"Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE"+slot+".DAT",story);
            string facts=File.ReadAllText(Path.Combine(dir,"history950-session.json"));
            if(slot!="19")continue;
            if(first19!=null&&facts!=first19)throw new InvalidDataException("History950 session: a repeated load differs from the first one.");
            first19=facts;
        }
        Console.WriteLine("PASS950 sessions: Workshop19/63, Map02, guarded story66, Workshop19 repeated");
    }
    internal static void Start(string root,string output,string fixture,bool story)
    {Requested=true;try{RestoreSession788Tests.Run(root,output,true,true,owned832:true,story879:story,fixture907:fixture,admitted946:!story);}finally{Requested=false;}}
    internal static void Run(Sys4NativeLoadPreparation733 preparation,Sys4NativeRestoreCaller788 caller,Sys4NativeBgmFadeManager.Snapshot730 music,
        Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,Sys4CanonicalFonts.CatalogInputs catalog,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("History950 session: "+why);}
        bool story=preparation.SavedMode834==Sys4CanonicalStoryRestoreProfile891.Mode;
        var saved=preparation.SavedHistory950;var loaded=saved.AfterNativeLoad();
        using var client=Sys4CanonicalRestoreClient832.Prepare(preparation,caller,music,sound,files,catalog,story897:story);
        var vm=client.Session.Core.Vm;var layouts=client.Session.Cold.AdvLayouts;
        int restored=0;while(restored<layouts.TextHistoryCount&&layouts.TextHistoryAt(restored).Restored950!=null)restored++;
        int live=layouts.TextHistoryCount-restored,groups=layouts.HistoryCount,cleared=vm.RenderQueueCommitCount;
        bool guarded=vm.OpaqueNativePresentation698?.Invoke()==true;
        Check(guarded==story,"story restoration is guarded, other modes are not");
        Check(cleared>0?restored==0:restored==loaded.Records.Length,"the candidate holds the trimmed history unless authored85 cleared it");
        //Records written by the authored restore scripts up to the first frame.
        var graphics=Difference(client.Session.Core);string Zero(int id)=>graphics.Added.Contains(id)?"added":graphics.Removed.Contains(id)?"removed":client.Session.Core.Registry.QueryColor(id)!=uint.MaxValue||before950(id)?"saved":"absent";
        bool before950(int id){var s=vm.NativeSavedRecordGraph723!.Input;return Enumerable.Range(0,s.Count).Any(n=>s.IdAt(n)==id);}
        string? refusal=null;int written=-1;
        try{written=Sys4NativeHistory950.Read(vm.CaptureNativeHistory950().Write(),1<<24).Records.Length;}catch(InvalidDataException e)when(e.Message.StartsWith(Sys4NativeHistoryRefusal950.Prefix)){refusal=e.Message;}
        Check(guarded&&live>0?refusal!=null:written==restored+live,"a guarded session with placeholder messages refuses, any other writes every record");
        //The next checks change the private candidate, which is then retired.
        var flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var run=typeof(Sys4Vm).GetMethod("TryExecuteServiceInstruction",flags)!;var script=(Sys4Script)typeof(Sys4Vm).GetField("_activeScript",flags)!.GetValue(vm)!;
        (bool Ok,string? Error) Execute(Sys4Instruction i){var a=new object?[]{script,i,null,null};bool ok=(bool)run.Invoke(vm,a)!;return(ok,(string?)a[3]);}
        int hidden=layouts.HiddenRestoredHistoryQueries950;
        if(restored>0)
        {
            Check(layouts.QueryHistoryVoice(0)==(-1,-1)&&layouts.HiddenRestoredHistoryQueries950==hidden+1,"restored voices stay hidden");
            bool refused=false;try{client.Session.Adv!.Text.RenderHistory(1,0,0);}catch(NotSupportedException e){refused=e.Message.Contains("no display admission");}
            Check(refused,"the backlog renderer refuses a restored message");
        }
        layouts.AddTextHistory(1,0,0,0,0,0,1,0,0,0,0,"A");int cursor=layouts.ReadHistoryCursor();int before=vm.RenderQueueCommitCount;
        var result=Execute(new Sys4Instruction(0,0x85,"clear-message-history",Array.Empty<Sys4Argument>()));
        Check(result.Ok&&layouts.TextHistoryCount==0&&layouts.HistoryCount==0&&layouts.ReadHistoryCursor()==cursor&&vm.RenderQueueCommitCount==before+1,"ordinary opcode85 clears both vectors, keeps the cursor and the counter");
        layouts.ResetPristineBlock(1,0,0,client.Session.Core.Registry);
        var after=vm.CaptureNativeHistory950();
        Check(after.Groups.Length==1&&after.Groups[0].Slot==1&&after.Groups[0].RecordIndex==0&&after.Records.Length==0&&after.Write().Length is >=20 and <=22,"then the real layout reset gives one group and no records");
        string report=JsonSerializer.Serialize(new{status="PASS",checks,mode=preparation.SavedMode834,guarded,savedRecords=saved.Records.Length,savedGroups=saved.Groups.Length,trimmedRecords=loaded.Records.Length,
            restoredRecords=restored,liveRecords=live,groups,authoredClears=cleared,writtenRecords=written,captureRefusal=refusal,record0=Zero(0),record1=Zero(1),recordsAdded=graphics.Added.Length,recordsRemoved=graphics.Removed.Length,recordsChanged=graphics.Changed.Length,hiddenQueriesDuringRestore=hidden,
            scope="Private headless restoration to its first complete frame; no public adoption, normal player or native comparison."});
        File.WriteAllText(Path.Combine(output,"history950-session.json"),report);Console.WriteLine("PASS950 session "+report);
    }
}
