#nullable enable
using System;
using System.Diagnostics;
using System.Globalization;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Input only, for the New Game run of --canonical-drive972=newgame; the headless probe runs the same class (--new-game974 drive).
// From the idle Title of a started session: START, the authored opening as it is, the first message of the first story, a save there in an
// empty slot, one refused save, and a load of the first slot. The load ends the session, so this never completes. Numbers and hashes only.
internal sealed class CanonicalNewGame974:IDisposable
{
    private const string FirstStory="SC0000.BIN";private const int SettleMs=600,DeadlineSeconds=240; // A test choice and the bound of a broken route, not native values.
    internal static string State{get;private set;}="";internal static string Message{get;private set;}=""; // Of the saved message, for the session that the load makes.
    private readonly Sys4CanonicalSession session;private readonly Sys4Vm vm;private readonly CanonicalFieldInitialization642 start;private readonly Sys4NativeDeviceInput device;private readonly Action<Sys4InputSnapshot> input;
    private readonly Func<int> publications;private readonly Func<int,string> fileHash;private readonly Action<string> log;private readonly int slot;
    private readonly Stopwatch clock=Stopwatch.StartNew(),still=new Stopwatch();private CanonicalSave956? menu;private long pressed;private bool dayKnown;private int day;
    internal string Part{get;private set;}="title";
    // fileHash: SHA-256 of a slot file, "" for none.
    internal CanonicalNewGame974(Sys4CanonicalBootstrapClient client,Sys4NativeDeviceInput device,Action<Sys4InputSnapshot> stage,Func<int> publications,int slot,Func<int,string> fileHash,Action<string> log)
    {
        session=client.Prepared;vm=session.Core.Vm;this.device=device;this.publications=publications;this.slot=slot;this.fileHash=fileHash;this.log=log;State=Message="";
        if(slot<0||slot+1>=Sys4NativeSaveStore949.SlotCount||fileHash(slot).Length!=0||fileHash(slot+1).Length!=0)throw new InvalidOperationException("NewGame974 needs two empty slots.");
        var watched=CanonicalInputTimes963.Watch(stage);input=value=>{watched(value);if(value.PhysicalLeftButtonDown&&pressed==0){pressed=CanonicalInputTimes963.LastPress;Part="opening";}};
        start=new CanonicalFieldInitialization642(client,device,input,false,null,true);
    }
    internal void Step(Sys4VmTrace t)
    {
        if(clock.Elapsed.TotalSeconds>DeadlineSeconds)throw new TimeoutException("NewGame974 deadline at "+Part+" "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X")+"/"+t.StopLabel);
        if(menu==null)
        {
            if(still.IsRunning){if(still.ElapsedMilliseconds>=SettleMs)Save();return;}
            if(t.ActiveScriptName!=FirstStory||!CanonicalStoryLoad972.Waits(t)){start.Observe(t);return;}
            log("CANONICAL_DRIVE974_FIRST startToMessageMs="+Ms(CanonicalInputTimes963.Since(pressed))+" script="+t.ActiveScriptName);
            input(Sys4InputSnapshot.AvailableIdle);start.Dispose();still.Start();return;
        }
        menu.Step(t);if(!menu.Completed)return;
        var tries=session.SaveOwner956!.Attempts;var last=tries[^1];
        if(Part=="save")
        {
            string file=fileHash(slot);if(tries.Count!=1||last.Result!=0||last.Picture!=0||last.Slot!=slot||file.Length==0||last.Outcome?.DataSha256!=file)throw new InvalidOperationException("NewGame974 did not save slot "+slot+": "+last.Refusal);
            log("CANONICAL_DRIVE974_SAVED slot="+slot+" clickToControllableMs="+Ms(CanonicalInputTimes963.Since(CanonicalInputTimes963.LastPress))+" beginMs="+Ms(last.BeginMs)+" datSha256="+file);
            // One refusal: a day that no save can have, only for this one row. The load below replaces the session anyway.
            dayKnown=vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out day);vm.SetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,-1);menu.Save(slot+1);Part="refusal";
        }
        else if(Part=="refusal")
        {
            vm.SetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,dayKnown?day:0);if(tries.Count!=2||last.Result==0||fileHash(slot+1).Length!=0)throw new InvalidOperationException("NewGame974 saved at a refused place.");
            log("CANONICAL_DRIVE974_REFUSED slot="+(slot+1)+" result="+last.Result+" file=False plantedDay=True menu="+menu.Idle);menu.Load(slot);Part="load";
        }
        else throw new InvalidOperationException("NewGame974 could not load slot "+slot+".");
    }
    private void Save()
    {
        State=CanonicalStoryLoad972.State(session);Message=CanonicalStoryLoad972.Message(session);log("CANONICAL_DRIVE974_MESSAGE state="+State+" message="+Message);
        menu=new CanonicalSave956(session,input,publications,device);menu.Save(slot);Part="save";
    }
    private static string Ms(double value)=>value.ToString("F1",CultureInfo.InvariantCulture);
    public void Dispose(){start.Dispose();menu?.Dispose();}
}
}
