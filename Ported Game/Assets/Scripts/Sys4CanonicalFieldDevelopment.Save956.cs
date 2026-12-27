#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.IO;
using Kamidori.Scripting;
using Kamidori.Vfs;
namespace Kamidori.Runtime
{
// Real saving in the Title development profile, only with --canonical-native-save956.
// The owner of the save folder lives as long as the process: through the load of
// a slot, the return to the Title by opcode 009 and the next load.
internal static partial class Sys4CanonicalFieldDevelopment
{
    private static Sys4DevelopmentSaves956.Request? request956; // Null: nothing in this file has an effect.
    private static Sys4DevelopmentSaves956? saves956;
    private static int ownSlot956=-1; // Own slot whose load is admitted.
    // The Title lists the own folder, except at a start from an imported slot.
    private static bool OwnSlots956=>request956!=null&&!originalSlot946.HasValue;
    private static Sys4DevelopmentSaves956 Saves956=>saves956??throw new InvalidOperationException("The development saves are not open.");

    private static void ReadSaves956(string[] args)
    {
        request956=Sys4DevelopmentSaves956.ReadRequest(args);if(request956==null)return;
        if(request956.Test==Sys4DevelopmentSaves956.Test.Load)ownSlot956=request956.Slot;
        UnityEngine.Application.quitting+=CloseSaves956; // Before Unity destroys the session.
    }
    private static void OpenSaves956(string root,IReadOnlyVfs vfs,Sys4CanonicalBootstrapClient.Host host)
    {
        saves956??=new Sys4DevelopmentSaves956(request956!,vfs,vfs.Resolve("SYS4INI.BIN").ReadAllBytes(),Path.Combine(root,"Saves","NativeImport710","InputsA"),
            Path.GetFullPath(Path.Combine(root,"..")),message=>UnityEngine.Debug.Log(message));
        // Only for the player: a test never waits for an answer; its log has the notice.
        if(request956!.Test==Sys4DevelopmentSaves956.Test.None)saves956.ShowNotice959=Sys4SaveNoticeView959.Show;
        host.SharedProfile952=saves956.TakeProfile();
    }
    private static void RequireProfile956(Sys4CanonicalBootstrapClient.Host host)
    {
        var profile=host.SharedProfile952??throw new InvalidOperationException("The development saves lost their shared start profile.");var vm=client.Prepared.Core.Vm;
        var direct=client.Prepared.Direct??throw new InvalidOperationException("The development saves require the canonical direct-text owner.");
        if(host.SharedStartup767!=null||vm.NativeSharedOrigin952==null||!ReferenceEquals(vm.NativeCatalogUse952,profile.Catalog)||direct.SharedStringInputs768!=profile.StringCount)
            throw new InvalidOperationException("The shared start profile did not reach its session and text owners.");
        UnityEngine.Debug.Log("CANONICAL_SAVE956_PROFILE_BOUND strings="+profile.StringCount+" added="+direct.SharedStringAdded768+" readTextScripts="+profile.ReadTextScripts+" beforeFrames=True shippingLoad=False");
    }
    // At a guarded effect of the Title's Load menu: the row that the script chose.
    private static void SelectOwnSlot956(Sys4Vm vm)
    {
        if(OwnSlots956)ownSlot956=Sys4CanonicalSaveCaller956.LoadSlot(vm,slot=>Saves956.Admission(slot)!=null);
    }
    private static (byte[] Dat,byte[] Ini) ReadLoadInputs956(string imported)
    {
        if(!OwnSlots956)return(File.ReadAllBytes(Path.Combine(imported,"SAVE",Sys4NativeSaveListing.SlotFileName(RestoreSlot837))),File.ReadAllBytes(Path.Combine(imported,"SYS4REG.INI")));
        admission946=Saves956.Admission(ownSlot956)??throw new InvalidOperationException("The own slot reached its load without an inspection.");
        return(Saves956.ReadSlot(ownSlot956)??throw new IOException("The own slot disappeared before its load."),Saves956.CopyIni());
    }
    // 966: the same files for the trial preparation, while the load dialog closes. It admits nothing and changes nothing here; the load
    // command reads them again.
    private static (byte[] Dat,byte[] Ini)? ReadLoadAhead966(string imported)
    {
        if(!OwnSlots956)return(File.ReadAllBytes(Path.Combine(imported,"SAVE",Sys4NativeSaveListing.SlotFileName(RestoreSlot837))),File.ReadAllBytes(Path.Combine(imported,"SYS4REG.INI")));
        return ownSlot956>=0&&Saves956.ReadSlot(ownSlot956) is {} dat?(dat,Saves956.CopyIni()):((byte[],byte[])?)null;
    }
    // The restored session: its save menu, and in a test its driver.
    private static Action<Sys4CanonicalSession,Sys4Script>? AttachSaves956()=>request956==null?null:(session,save)=>
    {
        var hosts=loadHost970??throw new InvalidOperationException("The hosts of this load are not known.");
        Sys4CanonicalSaveCaller956.Attach(session,save,Saves956,hosts.DrawMode,hosts.CopySettings(),(source,at,slot)=>LoadInPlay970(session,source,at,slot));
    };
    // 970: the load command of the System menu's Load side, by the same handoff as the Title's.
    private static void LoadInPlay970(Sys4CanonicalSession session,Sys4Script source,Sys4Instruction at,int slot)
    {
        var hosts=loadHost970!;var current=running970?.Outcome.Client;
        if(current==null||!ReferenceEquals(current.Session,session))throw new InvalidOperationException("Only the running restored session can load.");
        Saves956.LoadInPlay970(current,source,at,slot,load=>PrepareHandoff834(load.Boundary,()=>hosts.Sound(load.Boundary.Preparation),hosts.Files,hosts.SaveRoot,session.Core.Vm,null,load));
    }
    private static Sys4CanonicalDrive964.Route Drive964=>Sys4CanonicalDrive964.Read(Environment.GetCommandLineArgs());
    private static ISys4CanonicalRestoreDriver932? Driver956()=>request956==null||request956.Test==Sys4DevelopmentSaves956.Test.None?null:
        Sys4CanonicalDrive972.Read(Environment.GetCommandLineArgs()) is var route972&&route972!=Sys4CanonicalDrive972.Route.None?new Sys4CanonicalDrive972(route972,request956,Saves956,reportDirectory):
        request956.Test==Sys4DevelopmentSaves956.Test.Menu?new Sys4CanonicalMenuDriver970(request956,Saves956,reportDirectory,handoffs970):
        Drive964==Sys4CanonicalDrive964.Route.Stop?new Sys4CanonicalDrive964(Drive964,reportDirectory):new Sys4CanonicalSaveDriver956(request956,Saves956,reportDirectory,request956.Test==Sys4DevelopmentSaves956.Test.Load||engineResets!=0);
    // Opcode 009. The shared files are written and the running state is kept for
    // the next Title, which then lists the own folder. 964: a restored session
    // without development saves restarts to the same Title that it came from.
    internal static bool Restart956(GameTickResult tick,Sys4Vm vm,bool restored)
    {
        if(request956==null&&!restored||!vm.EngineResetRequested||tick.Trace.StopLabel!="native-engine-reset")return false;
        if(request956!=null){Saves956.Restart(vm);originalSlot946=null;ownSlot956=request956.Test==Sys4DevelopmentSaves956.Test.Title?request956.Slot:-1;}
        else restoreStartupReady836=false; // the new Title is waited for again
        admission946=null;
        if(restored)
        {
            UnityEngine.Debug.Log("CANONICAL_ENGINE_RESET_REQUESTED script="+tick.Trace.ActiveScriptId+" offset="+tick.Trace.StopByteOffset.ToString("X")+" resets="+(engineResets+1)+" restored=True");
            running970=null;restoreMenu970=null;restartPending=true;
        }
        return true;
    }
    // Also before a driver retires its session. Repeatable; needs the live session.
    internal static void CloseSaves956()=>saves956?.Close();
}
}
#endif
