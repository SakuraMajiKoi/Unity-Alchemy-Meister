#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using Kamidori.Scripting;
using Kamidori.Vfs;
using Store=Kamidori.Runtime.Sys4NativeSaveStore949;

namespace Kamidori.Runtime
{
// Real saving for the opt-in development session: one save folder per process,
// from start to exit. It owns the store, the shared state between sessions and
// the decision which own slot may be loaded. Without the flag nothing here runs.
//
// Folder: a new one below Ported Game/Saves for the user, or an explicit folder
// below Tools/Artifacts for tests. A new folder first gets copies of the user's
// imported SAVE.DAT and RT.DAT; the import itself is only read.
//
// Shared files: a numbered save writes them before SAVE stores the slot's labels
// (the authored order). Native writes them once more when the window closes
// (48E0D2). This owner does it at quit, and also before a restart by opcode 009.
internal sealed class Sys4DevelopmentSaves956
{
    internal const string Flag="--canonical-native-save956",RootFlag=Flag+"-root=",TestFlag=Flag+"-test=",PicturesFlag=Flag+"-user-pictures",Profile="manual956";
    private const int Budget=64*1024*1024; // Host allocation ceiling, not a native constant.
    internal enum Test{None,Save,Load,Title,Menu,New} // New (974): a New Game from the empty own folder saves and loads. Title (958): save, the authored return to the Title by 009, load, in one process. Menu (970): save and load twice from the System menu.
    internal sealed class Request
    {
        internal readonly string? IsolatedRoot;internal readonly Test Test;internal readonly int Slot; //Slot only with a test.
        internal readonly bool SceneSafety; // the player's optional filter: the save list shows only pictures proved free of registered scenes
        internal Request(string? root,Test test,int slot,bool sceneSafety=false)
        {
            IsolatedRoot=root;Test=test;Slot=slot;SceneSafety=sceneSafety;
        }
    }
    // Null without the flag. Every other combination is explicit or refused.
    internal static Request? ReadRequest(string[] args)
    {
        if(args==null)throw new ArgumentNullException(nameof(args));
        bool user=false,pictures=false;string? root=null;Test test=Test.None;int slot=-1;
        foreach(string arg in args)
        {
            if(!arg.StartsWith(Flag,StringComparison.Ordinal))continue;
            if(arg==Flag&&!user)user=true;
            else if(arg==PicturesFlag&&!pictures)pictures=true; // every run shows the pictures now; older launchers still pass it
            else if(arg.StartsWith(RootFlag,StringComparison.Ordinal)&&arg.Length>RootFlag.Length&&root==null)root=arg.Substring(RootFlag.Length);
            else if(arg.StartsWith(TestFlag,StringComparison.Ordinal)&&test==Test.None)
            {
                string value=arg.Substring(TestFlag.Length);test=value.StartsWith("new:",StringComparison.Ordinal)?Test.New:value.StartsWith("save:",StringComparison.Ordinal)?Test.Save:value.StartsWith("load:",StringComparison.Ordinal)?Test.Load:value.StartsWith("title:",StringComparison.Ordinal)?Test.Title:value.StartsWith("menu:",StringComparison.Ordinal)?Test.Menu:Test.None;
                if(test==Test.None||!int.TryParse(value.Substring(value.IndexOf(':')+1),NumberStyles.None,CultureInfo.InvariantCulture,out slot)||slot>=Store.SlotCount)throw new ArgumentException("Save956 test needs save:<slot>, load:<slot>, title:<slot>, menu:<slot> or new:<slot>, slot 0 to 199.");
            }
            else throw new ArgumentException("Unknown or repeated Save956 option: "+arg);
        }
        if(!user&&root==null){if(test!=Test.None)throw new ArgumentException("A Save956 test needs its explicit isolated root.");return null;}
        if(user&&root!=null)throw new ArgumentException("Save956 uses the user folder or one isolated folder, not both.");
        bool Has(string flag)=>Array.IndexOf(args,flag)>=0;
        bool manual=Has("--canonical-title-restore835-manual"),guarded=Has("--canonical-title-restore836-startup-test");
        if(!Has("--canonical-title-development")||!manual&&!guarded)throw new ArgumentException("Save956 requires the Title manual startup or its guarded startup test.");
        if(user&&(guarded||Has("-batchmode")||test!=Test.None))throw new ArgumentException("The user save folder is only for the manual startup.");
        if(guarded&&test==Test.None)throw new ArgumentException("The guarded Save956 startup needs a save or load test.");
        if(!guarded&&test!=Test.None)throw new ArgumentException("A Save956 test needs the guarded startup test.");
        bool original=false;
        foreach(string arg in args)
        {
            if(arg.StartsWith("--canonical-original-slot=",StringComparison.Ordinal)){original=true;continue;}
            if(arg.StartsWith("--canonical-original-",StringComparison.Ordinal)||arg.StartsWith("--canonical-restore-",StringComparison.Ordinal)||
                arg.StartsWith("--canonical-user-",StringComparison.Ordinal)||arg.StartsWith("--user-",StringComparison.Ordinal)||
                arg is "--canonical-title-restore836-legacy-repro" or "--canonical-shared-title926-test" or "--canonical-workshop919-effects" or
                    "--canonical-workshop-save-capture945" or "--canonical-load-preparation-cost934")
                throw new ArgumentException("Save956 cannot share another original-save, repeat or observation profile: "+arg);
        }
        if((test==Test.Save||test==Test.Title||test==Test.Menu)&&!original||(test==Test.Load||test==Test.New)&&original)throw new ArgumentException("The save test starts from --canonical-original-slot; the load test starts from its own slot, the New Game test from none.");
        return new Request(root,test,slot,Sys4CanonicalSceneSafety964.Read(args));
    }

    private readonly Store store;private readonly IReadOnlyVfs vfs;private readonly byte[] index,ini;private readonly Sys4NativeCatalogKey952 key;
    private readonly Action<string> log;private readonly Func<ushort[]> localTime;
    internal Sys4SaveListAhead974 Ahead974{get;}
    private readonly Dictionary<int,Sys4CanonicalLoadAdmission946?> admissions=new Dictionary<int,Sys4CanonicalLoadAdmission946?>();
    // 959: slot -> STH hash of a picture that this process took from a proved
    // ordinary scene. Not stored: after a restart the origin of a file is unknown.
    private readonly Dictionary<int,string> pictures959=new Dictionary<int,string>();private readonly Func<int,string?> shown959;
    internal string? ShownPicture959(int slot)=>shown959(slot);
    // The one rule for every save list: each picture is shown; with the player's
    // filter only what proved names, by the hash of the file.
    internal static Func<int,string?> PictureRule959(Request request,Func<int,string?> proved)=>request.SceneSafety?proved:_=>Sys4NativeSaveThumbnail735.AnyPicture959;
    // 959: shows a notice about a failed save; null in tests, where it is only
    // logged. Returns the question whether the player has answered.
    internal Func<Sys4SaveNotice959,Func<bool>>? ShowNotice959;
    private Sys4SaveNotice959.NativeTexts? texts959;private bool textsRead959;
    private Func<bool>? Notify959(Sys4CanonicalSaveOwner956.Attempt attempt)
    {
        if(!textsRead959){textsRead959=true;texts959=Sys4SaveNotice959.NativeTexts.FromInstallation(vfs);}
        var notice=Sys4SaveNotice959.For(attempt,texts959);
        log("CANONICAL_SAVE956_NOTICE slot="+notice.Slot+" kind="+notice.Kind+" nativeText="+notice.Native+" shown="+(ShowNotice959!=null));
        return ShowNotice959?.Invoke(notice);
    }
    private Sys4NativeSharedProfile952? running;private Sys4CanonicalSession? session;private Sys4CanonicalSession? candidate970; // The second one: built by a load in play, not yet the running game.
    private readonly Dictionary<int,string> refusals970=new Dictionary<int,string>();
    private bool profileTaken,closed;
    internal string DirectoryPath=>store.DirectoryPath;
    internal string IniSha256{get;}
    internal bool Seeded{get;}
    internal Sys4CanonicalSaveOwner956? Owner=>session?.SaveOwner956;
    internal Store.Outcome? LastClosing{get;private set;}
    internal byte[] CopyIni()=>(byte[])ini.Clone();

    // Process start, on the main thread. importRoot is NativeImport710/InputsA:
    // SYS4REG.INI holds the settings of the player's installation. The port writes
    // no INI yet, so every load of an own slot reads this file again.
    internal Sys4DevelopmentSaves956(Request request,IReadOnlyVfs vfs,byte[] index,string importRoot,string workspace,Action<string> log,Func<ushort[]>? localTime=null,Action<Store.Step,string>? observe=null)
    {
        if(request==null)throw new ArgumentNullException(nameof(request));
        this.vfs=vfs??throw new ArgumentNullException(nameof(vfs));this.index=(byte[])(index??throw new ArgumentNullException(nameof(index))).Clone();
        shown959=PictureRule959(request,slot=>pictures959.TryGetValue(slot,out var sha)?sha:null);
        this.log=log??throw new ArgumentNullException(nameof(log));this.localTime=localTime??ReadLocalTime;
        string iniPath=Path.Combine(importRoot,"SYS4REG.INI");
        if(!File.Exists(iniPath))throw new FileNotFoundException("Save956 needs the imported settings file SYS4REG.INI.",iniPath);
        ini=File.ReadAllBytes(iniPath);IniSha256=Hash(ini);
        key=Sys4NativeCatalogKey952.Generate(unchecked((uint)Environment.TickCount));
        if(request.IsolatedRoot is {} isolated)
        {
            string allowed=Path.GetFullPath(Path.Combine(workspace,"Tools","Artifacts"))+Path.DirectorySeparatorChar;
            isolated=Path.GetFullPath(Path.IsPathRooted(isolated)?isolated:Path.Combine(workspace,isolated)); // A relative path starts at the workspace.
            if(!isolated.StartsWith(allowed,StringComparison.OrdinalIgnoreCase))throw new IOException("The Save956 test folder must be below Tools/Artifacts.");
            store=Store.OpenIsolatedTest(true,isolated,observe);
        }
        else store=Store.OpenWorkspace(true,Profile);
        try
        {
            foreach(var x in store.Recover())log("CANONICAL_SAVE956_RECOVERED slot="+x.Slot+" action="+x.Action);
            if(store.ReadFile956("SAVE.DAT")==null&&store.ReadFile956("SAVE.BAK")==null)
            {
                string saves=Path.Combine(importRoot,"SAVE");
                Seeded=store.SeedShared956(File.ReadAllBytes(Path.Combine(saves,"SAVE.DAT")),File.ReadAllBytes(Path.Combine(saves,"RT.DAT")));
            }
        }
        catch{store.Close(0);throw;}
        Ahead974=new Sys4SaveListAhead974(store.DirectoryPath,vfs,ini,ReadSlot,!request.SceneSafety);
        int slots=0;for(int n=0;n<Store.SlotCount;n++)if(File.Exists(Path.Combine(store.DirectoryPath,Sys4NativeSaveListing.SlotFileName(n))))slots++;
        log("CANONICAL_SAVE956_OPEN userFolder="+(request.IsolatedRoot==null)+" seededFromImport="+Seeded+" slots="+slots+" iniSha256="+IniSha256+" iniSource=NativeImport710/InputsA/SYS4REG.INI shippingSave=False");
    }

    // The start state of the next session: files at process start (40CBB0 order),
    // the running state after opcode 009.
    internal Sys4NativeSharedProfile952 TakeProfile()
    {
        if(closed)throw new InvalidOperationException("The development saves are closed.");
        if(running is {} kept){running=null;log("CANONICAL_SAVE956_PROFILE source=running");return kept;}
        if(profileTaken)throw new InvalidOperationException("Only opcode 009 starts a second session in this process.");
        profileTaken=true;
        if(vfs is not LegacyGameVfs installed)throw new NotSupportedException("The catalog flags need the installed file system.");
        byte[]? shared=store.ReadFile956("SAVE.DAT"),text=store.ReadFile956("RT.DAT");
        var profile=Sys4NativeSharedProfile952.Prepare(shared,shared==null?store.ReadFile956("SAVE.BAK"):null,text,
            Sys4NativeCatalogUse952.FromInstallation(installed,index,key),Sys4NativeGameAdmission711.FromIndex(index).GameIdentity.Span,Budget,Budget,Budget);
        log("CANONICAL_SAVE956_PROFILE source=files shared="+profile.Origin.Shared+" readText="+profile.Origin.ReadText+" integers="+(profile.Maps?.IntegerCount??0)+" strings="+(profile.Maps?.StringCount??0)+" scripts="+profile.ReadTextScripts);
        return profile;
    }

    // An own slot is loadable when its file passes the 946 inspection. Asked only
    // for a pressed row; the answer holds until this process saves that slot.
    internal Sys4CanonicalLoadAdmission946? Admission(int slot)
    {
        if(slot<0||slot>=Store.SlotCount)return null;
        if(admissions.TryGetValue(slot,out var known))return known;
        Sys4CanonicalLoadAdmission946? result=null;var clock=Stopwatch.StartNew();
        try
        {
            if(ReadSlot(slot) is {} file)
            {
                result=Ahead974.Take(slot,file)??Sys4CanonicalLoadAdmission946.Inspect(vfs,slot,file,ini,Ahead974.Sources()); // 974
                log("CANONICAL_SAVE956_SLOT_ADMITTED slot="+slot+" mode="+result.Mode+" day="+result.Day+" datSha256="+result.DatSha+" iniSha256="+result.IniSha+" milliseconds="+clock.Elapsed.TotalMilliseconds.ToString("F1",CultureInfo.InvariantCulture));
            }
        }
        catch(Exception e)when(e is IOException or InvalidDataException or NotSupportedException or InvalidOperationException or ArgumentException or UnauthorizedAccessException)
        {refusals970[slot]=e.Message;log("CANONICAL_SAVE956_SLOT_REFUSED slot="+slot+" "+e.GetType().Name+": "+e.Message);}
        admissions[slot]=result;return result;
    }
    internal byte[]? ReadSlot(int slot)=>store.ReadFile956(Sys4NativeSaveListing.SlotFileName(slot));

    // 970: a pressed row of the Load side of a running game that is not admitted. The next press looks at the file again.
    internal Func<bool>? RefusedRow970(Sys4Vm vm,int slot,bool title974=false)
    {
        bool known=refusals970.Remove(slot,out var why);admissions.Remove(slot);
        return Refuse970(slot,!title974&&(!vm.TryGetGlobalInteger(0,out int mode)||!Sys4Vm.LoadModeOpen973(mode))?"Loading is not possible here yet.":known?why!:"The file cannot be read.");
    }
    private Func<bool>? Refuse970(int slot,string why)
    {
        log("CANONICAL_LOAD970_REFUSED slot="+slot+" shown="+(ShowNotice959!=null)+" reason="+why);
        return ShowNotice959?.Invoke(Sys4SaveNotice959.ForLoad970(slot,why));
    }
    // 974: a pressed row of the Save side where this menu does not save.
    internal Func<bool>? RefusedSave974(int slot,string why)
    {
        log("CANONICAL_SAVE974_REFUSED slot="+slot+" shown="+(ShowNotice959!=null)+" reason="+why);
        return ShowNotice959?.Invoke(Sys4SaveNotice959.ForSave974(slot,why));
    }
    // 974: 1A1 of the started session: from its Title, or out of the New Game. handOver is the host's Title handover; what 970 says
    // below about refusals holds here too. undone: called after a refusal, for what the host remembered of this attempt.
    internal bool LoadsFromStarted974(Sys4Vm vm)=>!closed&&session?.SaveInput974!=null&&ReferenceEquals(session.Core.Vm,vm);
    internal void LoadFromStarted974(Sys4Script source,Sys4Instruction at,int slot,Action handOver,Action? undone=null)
    {
        if(handOver==null)throw new ArgumentNullException(nameof(handOver));
        var current=session;if(closed||current?.SaveInput974==null||candidate970!=null)throw new InvalidOperationException("This load needs the one started session of this save folder.");
        var vm=current.Core.Vm;var clock=Stopwatch.StartNew();
        try
        {
            handOver();
            if(!vm.NativeLoadHandoffPending834||candidate970==null)throw new InvalidOperationException("The load ended without its verified candidate.");
            log("CANONICAL_LOAD974_VERIFIED slot="+slot+" beforeReplacement=True milliseconds="+clock.Elapsed.TotalMilliseconds.ToString("F1",CultureInfo.InvariantCulture));
        }
        catch(Exception e)when(!vm.NativeLoadHandoffPending834&&Refusable970(e))
        {
            candidate970=null;admissions.Remove(slot);vm.RefuseNativeLoad970(source,at);undone?.Invoke();
            log("CANONICAL_LOAD970_FAILED slot="+slot+" "+e.GetType().Name+": "+e.Message);
            current.SaveInput974.HoldForNotice970(Refuse970(slot,e.Message));
        }
    }
    // The verified candidate waits beside the running session of this folder.
    internal bool LoadWaits974=>candidate970!=null;
    // 970: 1A1 of the running session current. handOver builds the complete candidate, checks it and requests the handoff as its last step.
    // Until then nothing of the running game has changed, so every refusal leaves it as it was: the script goes on as after its own
    // question answered with No (RefuseNativeLoad970) and its list stays open. Two problems still end the session: no memory, and owners that could not retire.
    // No file is written: a numbered native load (428A70, 40FAA0) writes none.
    internal void LoadInPlay970(Sys4CanonicalRestoreClient832 current,Sys4Script source,Sys4Instruction at,int slot,Action<Sys4CanonicalLiveLoad970> handOver)
    {
        if(current==null||handOver==null)throw new ArgumentNullException();
        if(closed||!ReferenceEquals(session,current.Session)||candidate970!=null)throw new InvalidOperationException("A load in play needs the one running session of this save folder.");
        var vm=current.Session.Core.Vm;Sys4CanonicalLiveLoad970? load=null;var clock=Stopwatch.StartNew();
        try
        {
            var admission=Admission(slot)??throw new InvalidDataException("The save was not admitted.");
            load=Sys4CanonicalLiveLoad970.Prepare(current,source,at,vfs,ReadSlot(slot)??throw new FileNotFoundException("The save file is missing."),CopyIni(),slot,admission);
            handOver(load);
            if(!vm.NativeLoadHandoffPending834||candidate970==null)throw new InvalidOperationException("The load in play ended without its verified candidate.");
            log("CANONICAL_LOAD970_VERIFIED slot="+slot+" mode="+admission.Mode+" day="+admission.Day+" datSha256="+admission.DatSha+" beforeReplacement=True milliseconds="+clock.Elapsed.TotalMilliseconds.ToString("F1",CultureInfo.InvariantCulture));
        }
        catch(Exception e)when(!vm.NativeLoadHandoffPending834&&Refusable970(e))
        {
            candidate970=null;admissions.Remove(slot);load?.Boundary.RequireCallerUnchanged();vm.RefuseNativeLoad970(source,at);
            log("CANONICAL_LOAD970_FAILED slot="+slot+" "+e.GetType().Name+": "+e.Message);
            current.Session.RestoreInputBridge834!.HoldForNotice970(Refuse970(slot,e.Message));
        }
    }
    private static bool Refusable970(Exception e)=>e is not OutOfMemoryException&&e is not Sys4CanonicalRestoreClient832.IncompleteRetirement&&!(e is AggregateException{InnerExceptions:{Count:>1}});
    // The verified candidate takes over. Retire before the old session's owners do, Commit after it.
    internal void RetireForLoad970()
    {
        if(candidate970==null)throw new InvalidOperationException("No verified candidate waits for the running session.");
        session!.SaveOwner956!.Retire();
    }
    internal void CommitLoad970()
    {
        session=candidate970??throw new InvalidOperationException("No verified candidate waits for the running session.");candidate970=null;
        log("CANONICAL_LOAD970_SAVES_BOUND saveOwner=next sharedFilesWritten=False");
    }

    // A restored session gets its own save menu, and so does a started one (974). The first one is the running
    // game at once; one that a load in play builds beside it waits for CommitLoad970.
    internal void Bind(Sys4CanonicalSession value)
    {
        if(closed||value==null)throw new InvalidOperationException("The development saves need an open folder and a session.");
        var owner=new Sys4CanonicalSaveOwner956(value,store,localTime,slot=>{admissions.Remove(slot);pictures959.Remove(slot);Ahead974.Drop(slot);},log){PictureProved959=(slot,sha)=>pictures959[slot]=sha,Notify959=Notify959};
        (value.Clock??throw new InvalidOperationException("The development saves need the session clock.")).AllowUnrecordedDataSaves956();value.AttachNativeSaves956(owner);
        if(session==null)session=value;else if(candidate970==null)candidate970=value;else throw new InvalidOperationException("One candidate at a time.");
    }
    // Between two passes, before the session's owners retire. restart: opcode 009,
    // whose next session continues with the running shared state.
    internal void Finish(bool restart)
    {
        var s=session;session=null;if(s==null)return;
        s.SaveOwner956!.Retire();WriteShared(s);
        if(restart)running=s.Core.Vm.CaptureNativeSharedRestart952(Budget)??throw new InvalidOperationException("The session lost its shared start profile.");
    }
    // Opcode 009 of this session, or of a Title session without a save owner (a start from an imported slot):
    // then its shared state only continues in this process.
    internal void Restart(Sys4Vm vm)
    {
        if(session!=null){Finish(true);return;}
        running=vm.CaptureNativeSharedRestart952(Budget)??throw new InvalidOperationException("The session lost its shared start profile.");
    }
    private void WriteShared(Sys4CanonicalSession s)
    {
        var clock=Stopwatch.StartNew();LastClosing=null;
        try
        {
            if(store.Poll() is {}||store.Unfinished956)foreach(var x in store.Recover())log("CANONICAL_SAVE956_RECOVERED slot="+x.Slot+" action="+x.Action);
            var admission=s.BeginNativeSharedClose956(store,localTime);
            if(admission!=Store.Admission.Accepted){log("CANONICAL_SAVE956_SHARED state=None admission="+admission);return;}
            Store.Outcome? done;while((done=store.Poll())==null&&clock.ElapsedMilliseconds<10000)Thread.Sleep(1); // Host limit for a stuck disk.
            LastClosing=done;
            if(done!=null&&done.State is Store.State.Saved or Store.State.SavedUnverified or Store.State.Pending)s.Core.Vm.AcceptNativeSharedSave952(done.SharedSha256,done.ReadTextSha256);
            log("CANONICAL_SAVE956_SHARED state="+(done==null?"TimedOut":done.State.ToString())+" reason="+(done==null?"None":done.Reason.ToString())+" sharedSha256="+(done==null||done.SharedSha256.Length==0?"none":done.SharedSha256)+
                " readTextSha256="+(done==null||done.ReadTextSha256.Length==0?"none":done.ReadTextSha256)+" milliseconds="+clock.Elapsed.TotalMilliseconds.ToString("F1",CultureInfo.InvariantCulture)+(done?.Error==null?"":" error="+(done.Error.InnerException??done.Error).Message));
        }
        // The game still closes; the files of the last numbered save stay valid.
        catch(Exception e)when(e is not OutOfMemoryException){log("CANONICAL_SAVE956_SHARED state=None refusal="+e.GetType().Name+": "+e.Message);}
    }
    // Window close. Repeatable.
    internal void Close()
    {
        if(closed)return;
        try{Finish(false);}finally{closed=true;log("CANONICAL_SAVE956_CLOSED stopped="+store.Close(10000));}
    }
    private static string Hash(byte[] bytes)
    =>BitConverter.ToString(Sys4Sha256Bytes961.Hash(bytes)).Replace("-","").ToLowerInvariant();
    // GetLocalTime: year, month, day of week, day, hour, minute, second, millisecond.
    private static ushort[] ReadLocalTime()
    {
        var t=DateTime.Now;
        return new[]{(ushort)t.Year,(ushort)t.Month,(ushort)t.DayOfWeek,(ushort)t.Day,(ushort)t.Hour,(ushort)t.Minute,(ushort)t.Second,(ushort)t.Millisecond};
    }
}
}
