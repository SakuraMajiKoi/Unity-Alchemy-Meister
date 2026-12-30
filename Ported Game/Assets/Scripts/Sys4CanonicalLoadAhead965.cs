#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{
// 965: work of a first load that is the same for every save, done by helpers while the Title and its load dialog are shown. The original
// has that time free; the port stood still after it. Every result only enters the stores that later loads already use (font stages 963,
// checked scripts 953, decoded pictures 963), each under its complete input. The load itself is unchanged: it asks the stores, computes
// what they do not have, and checks its candidate as before. So a cancelled dialog, a failed helper or a save with other fonts costs
// time only.
// 966: it starts when the Title is ready: one helper of low priority first waits for the music of the start and then does one part after
// the other. When a save is chosen, everything that is left starts at once, and the chosen file is prepared once on trial.
// Ownership: the owner thread copies its inputs first; a helper then reads immutable scripts, bytes and font nodes only. It never sees the
// running VM, a device, a sound owner or a session.
internal static class Sys4CanonicalLoadAhead965
{
    private const int JoinDeadlineMilliseconds=10000; // host bound
    [ThreadStatic] private static bool helper;
    internal static int Failures;internal static double FontMilliseconds,WaitMilliseconds; // diagnostics
    internal static bool DiagnosticOff965,DiagnosticNoTitle966;internal static string? DiagnosticFail966; // the part that a test lets fail
    internal static string Done966=>round is {} r?string.Join(" ",r.Parts.Select(p=>p.Name+"="+(p.Finished?p.Milliseconds.ToString("F0",System.Globalization.CultureInfo.InvariantCulture):p.Claimed?"running":"open"))):"none";

    // One piece of work. Whoever claims it does it, once.
    private sealed class Part
    {
        internal readonly string Name;private readonly Action work;private int claimed;private volatile bool finished;private readonly ManualResetEventSlim done=new ManualResetEventSlim();
        internal double Milliseconds;internal bool Failed;
        internal Part(string name,Action work){Name=name;this.work=work;}
        internal bool Claimed=>Volatile.Read(ref claimed)!=0;internal bool Finished=>finished;
        internal bool Working=>Claimed&&!finished;
        // Nobody does an unclaimed part any more. False: somebody did or does it.
        internal bool Skip(){if(Interlocked.Exchange(ref claimed,1)!=0)return false;finished=true;done.Set();return true;}
        internal void Run()
        {
            if(Interlocked.Exchange(ref claimed,1)!=0)return;
            bool outer=helper;helper=true;var watch=System.Diagnostics.Stopwatch.StartNew();
            try{if(DiagnosticFail966==Name)throw new InvalidOperationException("diagnostic failure");work();}
            catch(Exception e){Failed=true;Failure(Name,e);} // the load does this work itself and reports its own error
            finally{helper=outer;Milliseconds=watch.Elapsed.TotalMilliseconds;finished=true;done.Set();}
        }
        internal bool Wait()=>done.Wait(JoinDeadlineMilliseconds);
    }
    // A list of files or pictures. The low helper works on it alone; more lanes join when a save was chosen.
    private sealed class Lanes
    {
        private readonly int[] ids;private readonly Action<int> one;private int next=-1;
        internal Lanes(int[] ids,Action<int> one){this.ids=ids;this.one=one;}
        internal void Work(){for(int at;(at=Interlocked.Increment(ref next))<ids.Length;)one(ids[at]);}
    }
    // The inputs, as copied by the owner thread, and the parts made from them.
    private sealed class Round
    {
        internal Sys4CanonicalFonts Fonts=null!;internal string[] Configured=Array.Empty<string>(),Text=Array.Empty<string>();internal int Scripts;internal IReadOnlyVfs Vfs=null!;
        internal Part FontPart=null!;internal Part? PlanPart;internal Part[] Parts=Array.Empty<Part>();
        internal Action? Last974; // after the parts: a load does not wait for it
        internal volatile bool Urgent;private readonly List<Lanes> open=new List<Lanes>();
        internal bool Same(Sys4CanonicalFonts fonts,string[] configured,string[] text,int scripts,IReadOnlyVfs vfs)=>ReferenceEquals(Fonts,fonts)&&ReferenceEquals(Vfs,vfs)&&Scripts==scripts&&
            Configured.SequenceEqual(configured,StringComparer.Ordinal)&&Text.SequenceEqual(text,StringComparer.Ordinal);
        internal void Work(int[] ids,Action<int> one)
        {
            var lanes=new Lanes(ids,one);lock(open){open.Add(lanes);if(Urgent)More(lanes);}
            lanes.Work();
        }
        private static void More(Lanes lanes){for(int n=1;n<Math.Max(1,Math.Min(3,Environment.ProcessorCount/4));n++)Start(lanes.Work);}
        // Owner thread: a save was chosen.
        internal void Hurry()
        {
            if(Urgent)return;
            lock(open){Urgent=true;foreach(var lanes in open)More(lanes);}
            foreach(var part in Parts)if(!part.Claimed)Start(part.Run);
        }
    }
    private static Round? round;
    // Below the priority of the main thread, which shows frames meanwhile. While the load waits for a part, the main thread is idle.
    private static void Start(Action work)=>new Thread(()=>
    {
        try{work();}catch(Exception e)when(e is not OutOfMemoryException){Failure("helper",e);} // nothing here is needed
    }){IsBackground=true,Priority=System.Threading.ThreadPriority.BelowNormal,Name="Load ahead"}.Start();


    // Owner thread, once the Title takes input. startMusic waits for the music that the start still prepares.
    internal static void TitleReady966(Sys4CanonicalSession title,Sys4Script system4,IReadOnlyVfs vfs,int maximumNativeWords,Action startMusic)
    {
        if(DiagnosticOff965||DiagnosticNoTitle966)return;
        try
        {
            if(Create(title,system4,vfs,maximumNativeWords) is not {} next)return;
            var old=round;if(old!=null)foreach(var part in old.Parts)part.Skip();
            round=next;
            Start(()=>
            {
                if(old!=null&&old.FontPart.Working)old.FontPart.Wait(); // one font store
                try{if(!next.Urgent)startMusic();}catch(Exception e){Failure("start-music",e);}
                foreach(var part in next.Parts)part.Run();
                next.Last974?.Invoke();
            });
        }
        catch(Exception e)when(e is not OutOfMemoryException){Failure("title",e);} // the running Title goes on
    }
    // Owner thread, when a save was chosen in the Title. saved: its files, or null. What the Title's round did or does already is not done again.
    internal static void Begin(Sys4CanonicalSession title,Sys4Script system4,IReadOnlyVfs vfs,int maximumNativeWords,Func<(byte[] Dat,byte[] Ini)?>? saved=null)
    {
        if(DiagnosticOff965)return;
        try
        {
            var next=Create(title,system4,vfs,maximumNativeWords);if(next==null)return;
            // Another round is still at work: its fonts have the store, so no second one starts beside it.
            if(round is {} old&&(old.Same(next.Fonts,next.Configured,next.Text,next.Scripts,next.Vfs)||old.FontPart.Working))next=old;
            else{if(round is {} other)foreach(var part in other.Parts)part.Skip();round=next;}
            bool ready=next.Parts.All(p=>p.Finished);next.Hurry();
            // Only when the Title's parts are done: beside them it cost pauses of the picture (Tools/Artifacts/Review966/warm/stages.md).
            if(ready&&vfs is IReadOnlyVfsConcurrentReads953{ConcurrentReads953:true}&&saved?.Invoke() is {} file)Start(new Part("save",()=>Trial(vfs,file.Dat,file.Ini)).Run);
        }
        catch(Exception e)when(e is not OutOfMemoryException){Failure("start",e);} // the running Title goes on
    }
    private static Round? Create(Sys4CanonicalSession title,Sys4Script system4,IReadOnlyVfs vfs,int maximumNativeWords)
    {
        if(title.Fonts is not {ClosurePrepared:true} source)return null;
        var r=new Round{Fonts=source,Vfs=vfs,Scripts=title.Closure.Count,Configured=Sys4CanonicalFontSelection.Configured965(title.Core.Vm),Text=title.Core.Vm.ReadNativeSharedText965(Sys4CanonicalDirectText.TextBudget965)};
        var observed=source.Catalog.Capture794(64*1024*1024);var scripts=new Dictionary<int,Sys4ResolvedScript>(title.Closure);
        // A load's closure has the root script too.
        var loaded=scripts.Values.Append(new Sys4ResolvedScript(0,"SYSTEM4.BIN",system4)).ToArray();
        var parts=new List<Part>{new Part("code",()=>Sys4LoadCodeWarm966.Run())};
        // 974: what the Save/Load list itself needs comes first: it opens before a save can be chosen.
        if(title.Core.Vm.NativeSaveThumbnail735?.Ahead974 is {} list)
        {
            int page=title.Core.Vm.TryGetGlobalInteger(0x4F1,out int shown)?shown:0; // G4F1: the page that SAVE opens
            parts.Add(new Part("saves",()=>list.PreparePage(page,()=>r.Urgent)));r.Last974=()=>list.OpenAll(()=>r.Urgent);
        }
        parts.Add(new Part("menu-code",Sys4MenuCodeWarm974.Run));
        r.FontPart=new Part("fonts",()=>{var watch=System.Diagnostics.Stopwatch.StartNew();source.PrepareLoadAhead965(observed,loaded,r.Configured);FontMilliseconds=watch.Elapsed.TotalMilliseconds;});
        if(vfs is IReadOnlyVfsConcurrentReads953{ConcurrentReads953:true})
        {
            Dictionary<int,Sys4ResolvedScript>? closure=null;
            var sources=new Part("sources",()=>closure=Closure(vfs,maximumNativeWords));
            Dictionary<int,Sys4ResolvedScript>? Loaded(){sources.Run();return sources.Wait()?closure:null;}
            parts.Add(sources);
            parts.Add(r.PlanPart=new Part("plans",()=>{if(Loaded() is {} c)Sys4CanonicalDirectText.PlanFor965(c,r.Text);}));
            parts.Add(r.FontPart);
            if(title.SceneSafety964==null)parts.Add(new Part("pictures",()=>Pictures(r,vfs,scripts)));
            parts.Add(new Part("files",()=>{if(Loaded() is {} c)MenuFiles(r,vfs,c);}));
        }
        else parts.Add(r.FontPart);
        parts.Add(new Part("play-code",Sys4PlayCodeWarm971.Run)); // last: a load needs the others
        r.Parts=parts.ToArray();return r;
    }
    // Before a preparation that checks every font: the store belongs to the helper until it is done. Waiting is never longer than doing its
    // rest; a font helper that has not begun does not begin any more.
    internal static void JoinFonts()
    {
        if(helper||round?.FontPart is not {} part||part.Skip()||!part.Working)return;
        var watch=System.Diagnostics.Stopwatch.StartNew();
        part.Wait(); // later than that the load takes a store of its own and builds its fonts itself
        WaitMilliseconds=watch.Elapsed.TotalMilliseconds;
    }
    // 972: true if JoinFonts would have to wait now. The helper that has not begun does not begin any more, as there.
    internal static bool FontsBusy972=>helper||round?.FontPart is {} part&&!part.Skip()&&part.Working;
    // The load's own planning helper: rather wait for the same plans than make them twice. An unfinished helper is left alone.
    internal static void JoinPlans(){if(!helper&&round?.PlanPart is {Working:true} running)running.Wait();}
    private static void Failure(string part,Exception e)
    {
        Interlocked.Increment(ref Failures);
        Sys4HostNotice964.Write("LOAD965_AHEAD_FAILED part="+part+" reason="+e.GetBaseException().Message);
    }
    // The preparation of the chosen file as the load command will do it, on private objects that are dropped. It compiles that path and
    // fills the script store; it admits nothing: the load command reads the file again and decides for itself.
    private static void Trial(IReadOnlyVfs vfs,byte[] dat,byte[] ini)
    {
        const int budget=64*1024*1024; // as PrivateLoadBudget737
        Kamidori.Runtime.Sys4NativeLoadPreparation733.Prepare(vfs,dat,ini,op=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:(int?)null,
            budget,budget,null,(slot,names)=>Kamidori.Runtime.Sys4CanonicalLoadAdmission946.CheckFrames(slot,names));
    }
    // The script closure of a load, in its order: the same planner, seeds and options as RestoreNative788 and
    // PrepareNativeRestoreContinuation820. The VM here is private and empty; the planner only puts its resolver there.
    private static Dictionary<int,Sys4ResolvedScript> Closure(IReadOnlyVfs vfs,int maximumNativeWords)
    {
        var admission=Kamidori.Runtime.Sys4CanonicalRegisteredSources.Read(vfs);var guarded=admission.Guard(vfs);var catalogue=(IReadOnlyVfsResourceCatalog)guarded;
        Sys4ResolvedScript Read(int id)
        {
            var source=Sys4ScriptSources953.Auxiliary(id,catalogue.GetNumericLogicalId(id),guarded.ResolveNumeric(id).ReadAllBytes(),maximumNativeWords).Resolved;
            Sys4ScriptSources953.Calls(source.Script);return source;
        }
        var root=Read(0);var system4=root.Script;var closure=new Dictionary<int,Sys4ResolvedScript>{{0,root}}; // resource 0 is SYSTEM4
        foreach(int id in new[]{Sys4CanonicalFonts.InitConfigResource,Sys4CanonicalFonts.CheckConfigResource})closure.Add(id,Read(id));
        Sys4CanonicalScriptClosure.Prepare(new Sys4Vm(),guarded,system4,closure,new SortedSet<int>(),new SortedSet<int>(),null,_=>null,new Sys4CanonicalScriptClosure.Options{
            PrepareScriptSlots=false,PrepareSharedCanvas=true,FollowInit2=true,PrepareTitleImages=true,
            PrepareTownTransition=true,PrepareMapTransition=true,PrepareWorkshopTransition=true,FollowConfig=true,
            TitleResource=Sys4CanonicalScriptClosure.LiteralCall(system4,Sys4CanonicalScriptClosure.RootTitleCallOffset820),
            ScriptAdmission=admission.DemandNumeric,ColdScriptAllowed=admission.CanPrepareCold,ReadScript820=Read});
        return closure;
    }
    // The picture files of the menus, which every restored session keeps for later use; read here, not decoded. A Field's own units add a few.
    private static void MenuFiles(Round round,IReadOnlyVfs vfs,Dictionary<int,Sys4ResolvedScript> closure)
        =>round.Work(Sys4CanonicalMenuImages957.Plan(closure,Array.Empty<Sys4CanonicalMapImages.Fact>()).Order.ToArray(),id=>
        {
            try{vfs.ResolveNumeric(id).ReadSharedBytes963();}
            catch(Exception e)when(e is not OutOfMemoryException){} // as in the load: the command that asks for this picture reports it
        });
    // The literal pictures of Town, map, shop, arena and Workshop, as PrepareNativeRestoreContinuation820 asks for them.
    // 968: and the two of the message log. A restored story asks for them in the frame that first opens the log (Sys4CanonicalStoryPictures964).
    private static void Pictures(Round round,IReadOnlyVfs vfs,Dictionary<int,Sys4ResolvedScript> scripts)
        =>round.Work(PlanPictures971(scripts,1).Select(p=>p.Resource).Distinct().ToArray(),id=>Sys4NativeImageRgba.DecodeKept963(vfs.ResolveNumeric(id),32));
    internal static Sys4RasterDevices971.Picture[] PlanPictures971(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,int division)
    {
        var whole=Array.Empty<int>()
            .Concat(Sys4CanonicalShopPreparation682.PlanImages(scripts.Values.Single(s=>s.LogicalId=="SHOP.BIN").Script))
            .Concat(Sys4CanonicalArenaPreparation683.PlanImages(scripts.Values.Single(s=>s.LogicalId=="ARENA.BIN").Script))
            .Concat(Sys4CanonicalWorkshopPreparation674.PlanImages(scripts))
            .Concat(scripts.TryGetValue(Sys4CanonicalHistoryImages679.History,out var log)?Sys4CanonicalHistoryImages679.Plan(log.Script):Array.Empty<int>());
        return Sys4CanonicalTownTransition673.PlanImages(scripts).Concat(Sys4CanonicalMapPreparation681.PlanImages(scripts)).Concat(whole.Select(id=>(Resource:id,Divided:false)))
            .Where(i=>!Sys4CanonicalScriptClosure.AppendUnmounted(i.Resource,scripts)).Select(i=>new Sys4RasterDevices971.Picture(i.Resource,0,i.Divided?division:0)).Distinct().ToArray();
    }
}
}
