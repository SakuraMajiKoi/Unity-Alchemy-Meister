using Kamidori.Runtime;
using Kamidori.Scripting;
using S=NativeSharedSave952Tests;
using Live=NativeSaveLive948Tests;
using Saves=Kamidori.Runtime.Sys4DevelopmentSaves956;
using Store=Kamidori.Runtime.Sys4NativeSaveStore949;

// 964: an error inside a pass ends the session. Synthetic faults in a restored
// session with the production owners; the Unity view itself is not in this test.
internal static partial class NativeSaveReload954Tests
{
    private sealed class Fault964:Exception{internal Fault964():base("QUOTED GAME TEXT"){}}
    private static void Stop964(S.Checks c,Play956 play,Saves saves,Store store,string folder,string kind,Action<Action<Store.Step,string>?> set,Action<Sys4CanonicalSaveOwner956.Attempt?,int,bool> saved)
    {
        var vm=play.Vm;var game=play.Session.Client.Game;
        long Executed()=>Convert.ToInt64(Live.Get<object>(vm,"_cumulativeExecuted"));
        // Published files. The unfinished file of a running save is removed when the game closes.
        string Files()=>string.Join("\n",Directory.GetFiles(folder).Where(p=>!p.EndsWith("owner949",StringComparison.Ordinal)&&!p.EndsWith(".partial952",StringComparison.Ordinal)).OrderBy(p=>p,StringComparer.Ordinal).Select(p=>Path.GetFileName(p)+" "+S.Sha(S.Read(p))+" "+File.GetLastWriteTimeUtc(p).Ticks));
        saved(play.Save(7),7,false);play.Leave();
        Exception? cause=null;Sys4SessionStop964 stop;string place="";
        using var held=new ManualResetEventSlim(false);using var arrived=new ManualResetEventSlim(false);string before;
        if(kind=="stop-save")
        {
            // The worker has the numbered file ready and needs the session for the shared files.
            set((s,p)=>{if(!arrived.IsSet&&s==Store.Step.DataFlushed){arrived.Set();held.Wait(30000);}});
            play.Route.Save(5);play.Until(()=>arrived.IsSet,"worker did not reach the step");c.Check(play.Owner.Saving&&vm.NativeSaveCapturePending945,"the save runs");
            before=Files();stop=Sys4SessionStop964.Latch(vm,cause=new Fault964());held.Set();
        }
        else
        {
            int countdown=200;void Fail(Sys4Script source,Sys4Instruction i)
            {if(--countdown>0)return;place=vm.NativeRestoreActiveSource857+" @"+i.ByteOffset.ToString("X")+", opcode "+i.Opcode.ToString("X3");throw new Fault964();}
            vm.ManagedInstruction+=Fail;try{for(int n=0;n<2000;n++)play.Pass();}catch(Exception e){cause=e;}vm.ManagedInstruction-=Fail;
            c.Check(cause is Fault964,"the fault leaves the pass: "+cause?.GetType().Name);
            before=Files();stop=Sys4SessionStop964.Latch(vm,new AggregateException("observer",cause!,new InvalidOperationException("observer")));
            c.Check(stop.Code=="Code: "+place+", Fault964","the code names the faulted instruction: "+stop.Code+" expected "+place);
        }
        c.Check(!(stop.Code+stop.Marker+Sys4SessionStop964.Body).Contains("QUOTED",StringComparison.Ordinal),"no message of the exception is shown");
        long executed=Executed();int frames=vm.FrameCount,attempts=play.Owner.Attempts.Count;uint random=vm.RandomState;
        c.Throws<InvalidOperationException>(()=>game.Tick(Sys4InputSnapshot.AvailableIdle),"no further pass");
        c.Throws<InvalidOperationException>(()=>game.Tick(Sys4InputSnapshot.AvailableIdle),"no further pass, again");
        c.Throws<InvalidOperationException>(()=>game.PresentCanonicalFrame(),"no further frame");
        c.Check(vm.Stopped964&&Executed()==executed&&vm.FrameCount==frames&&vm.RandomState==random&&play.Owner.Attempts.Count==attempts,"no instruction, pass, draw or save attempt after the stop");
        c.Throws<InvalidOperationException>(()=>vm.CaptureNativeSharedOwners952(),"no numbered save can begin");
        c.Throws<InvalidOperationException>(()=>vm.CaptureNativeSharedRestart952(64*1024*1024),"its shared state cannot reach a next session");
        saves.Close();set(null);
        c.Check(saves.LastClosing==null,"closing the game writes no shared file: "+saves.LastClosing?.State);
        if(kind=="stop-save")
        {
            var a=play.Owner.Attempts[^1];c.Check(a.Retired&&a.Result==4&&a.Outcome?.State is Store.State.Cancelled or Store.State.Failed,"the running save ends unpublished: "+a.Outcome?.State+"/"+a.Outcome?.Reason+" "+a.Refusal);
            c.Check(!File.Exists(Path.Combine(folder,"SAVE05.DAT"))&&!File.Exists(Path.Combine(folder,"SAVE05.STH")),"no file of the running save");
        }
        string after=Files();c.Check(after==before,"every published file is unchanged:\n"+before+"\n--\n"+after);
        c.Check(vm.RandomState==random&&Executed()==executed,"closing changes nothing in the session");
    }
    // Without a session: what the notice says after a failed handover, and names it must not show.
    private static void StopWords964(S.Checks c)
    {
        var gone=Sys4SessionStop964.Latch(null,new AggregateException(new IOException("QUOTED GAME TEXT")));
        c.Check(gone.Code=="Code: no active script, IOException","without a session: "+gone.Code);
        c.Check(Sys4SessionStop964.Latch(null,new List<Exception>{new Generic964<int>()}[0]).Code.EndsWith(", Generic964`1",StringComparison.Ordinal),"a generic error type");
        c.Throws<ArgumentNullException>(()=>Sys4SessionStop964.Latch(null,null!),"a stop has a cause");
    }
    private sealed class Generic964<T>:Exception{}
}
