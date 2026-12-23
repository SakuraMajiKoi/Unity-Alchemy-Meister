using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Kamidori.Vfs;
using S=NativeSharedSave952Tests;
using Saves=Kamidori.Runtime.Sys4DevelopmentSaves956;
using Store=Kamidori.Runtime.Sys4NativeSaveStore949;

// 959: the notice of a failed save. The view is replaced by a list; the texts
// are compared by hash with the reviewed engine file, never printed.
internal static partial class NativeSaveReload954Tests
{
    private static void Notice959(S.Checks c,Play956 play,Saves saves,string folder,IReadOnlyVfs vfs,Action<Action<Store.Step,string>?> set,Action<Sys4CanonicalSaveOwner956.Attempt?,int,bool> saved)
    {
        var shown=new List<Sys4SaveNotice959>();bool answer=false;int asked=0;var vm=play.Vm;var bridge=play.Live.RestoreInputBridge834!;
        void Full(Store.Step s,string p){if(s==Store.Step.DataChunk)throw new IOException("Injected disk error",unchecked((int)0x80070070));}
        // Without a view, as in every test: the save fails at once and only the log has the notice.
        set(Full);var quiet=play.Save(0);set(null);c.Check(quiet is{Result:4}&&play.Route.Idle=="SAVE.BIN"&&shown.Count==0,"without a view nothing waits");

        saves.ShowNotice959=n=>{shown.Add(n);answer=false;return()=>{asked++;return answer;};};
        int done=vm.NativeSaveCompletions956,held=play.HeldPasses;set(Full);play.Route.Save(0);play.Until(()=>shown.Count==1,"disk full notice");set(null);
        for(int n=0;n<40;n++)play.Route.Step(play.Pass());
        c.Check(asked>=40&&play.HeldPasses>=held+40&&vm.NativeSaveCompletions956==done&&play.Owner.Saving,"the command stays held while the notice is open: "+asked);
        c.Check(play.Owner.Attempts[^1] is{Result:4,Slot:0}&&!File.Exists(Path.Combine(folder,"SAVE00.DAT")),"the save has failed and wrote nothing");
        // The answer is pressed over the free row 1 and held; neither the press nor its release may reach the menu.
        int L(uint key)=>vm.TryGetLocalInteger(key,out int n)?n:vm.ReadReplayOperand698(new Sys4Argument(9,key));int[] row=CanonicalWorkshop674.Point(L,1,7,0x6F,0x0B,0x3D,0x137);
        play.Input(new Sys4InputSnapshot(true,false,false,false,row[0],row[1]));for(int n=0;n<10;n++)play.Pass();c.Check(bridge.SaveHit()==1,"the pointer is on row 1: "+bridge.SaveHit());
        int before=play.Owner.Attempts.Count,shows=shown.Count;play.Input(new Sys4InputSnapshot(true,true,false,false,row[0],row[1]));answer=true;
        void Passes(int count){int mark=play.Live.RestoreNativePresents827;play.Drive(()=>play.Live.RestoreNativePresents827>=mark+count||play.Owner.Attempts.Count!=before,_=>{},"presents after the notice");}
        Passes(20);c.Check(vm.NativeSaveCompletions956==done+1&&!play.Owner.Saving,"after the answer the script gets its one result");
        play.Input(new Sys4InputSnapshot(true,false,false,false,row[0],row[1]));Passes(20);
        c.Check(play.Owner.Attempts.Count==before&&shown.Count==shows&&vm.IsExecutingScript(play.Live.Closure[Sys4CanonicalSaveListingGuard.Save].Script),"the press on the notice selects no row");
        play.Input(Sys4InputSnapshot.AvailableIdle);play.Until(()=>play.Route.Completed,"after the notice");c.Check(play.Route.Idle=="SAVE.BIN","the authored menu stays open: "+play.Route.Idle);
        var native=shown[0];byte[] image=vfs.Resolve(Sys4NativeEngineIdentity954.ImageName).ReadAllBytes();string Raw(int at)=>S.Sha(image.AsSpan(at,Array.IndexOf(image,(byte)0,at)-at).ToArray());
        c.Check(native.Native&&Raw(0x174490)==Text959[0]&&Raw(0x1740C0)==Text959[1]&&Raw(0x174158)==Text959[2],"the texts are the reviewed bytes of 575C90, 5758C0 and 575958");
        c.Check(S.Sha(Sys4TextEncoding.ShiftJis.GetBytes(native.Caption))==Text959[2]&&!native.Body.Contains('%')&&!native.Body.Contains('\r')&&native.Body.Split('\n').Length==8,"caption and body are complete: "+native.Body.Split('\n').Length+" lines");
        c.Check(native.Note.Contains("Slot 0 was not saved.")&&native.Note.Contains("The disk is full.")&&native.Note.StartsWith("Note of the port",StringComparison.Ordinal),"the port's own words are marked");

        saved(play.Save(0),0,false);
        // Replacing: the earlier save stays, and the note says so.
        saves.ShowNotice959=n=>{shown.Add(n);return()=>true;};
        set((s,p)=>{if(s==Store.Step.DataChunk&&Path.GetFileName(p).StartsWith("SAVE00.DAT.",StringComparison.Ordinal))throw new UnauthorizedAccessException("injected");});
        string old=S.Sha(S.Read(Path.Combine(folder,"SAVE00.DAT")));var denied=play.Save(0);set(null);
        c.Check(denied is{Result:4,Existed:true}&&shown[^1].Native&&shown[^1].Note.Contains("earlier save is unchanged")&&S.Sha(S.Read(Path.Combine(folder,"SAVE00.DAT")))==old,"replacing refused by the system: "+shown[^1].Kind);
        // A problem that only the port has: no native words.
        play.Leave();File.WriteAllBytes(Path.Combine(folder,"SAVE44.DAT"),new byte[]{1});int count=shown.Count;var foreign=play.Save(44);
        c.Check(foreign is{Result:4}&&shown.Count==count+1&&!shown[^1].Native&&shown[^1].Caption==Sys4SaveNotice959.DevelopmentCaption&&shown[^1].Note.Length==0&&shown[^1].Body.StartsWith("Slot 44 was not saved.",StringComparison.Ordinal),"a foreign file gives the marked development notice: "+foreign?.Refusal);
        c.Check(new FileInfo(Path.Combine(folder,"SAVE44.DAT")).Length==1,"the foreign file is kept");File.Delete(Path.Combine(folder,"SAVE44.DAT"));
        // Another engine file has no reviewed text.
        var other=(byte[])image.Clone();other[^1]^=1;c.Throws<NotSupportedException>(()=>Sys4SaveNotice959.NativeTexts.FromImage(other),"another engine image gives no native text");
        c.Check(Sys4SaveNotice959.For(denied!,null) is{Native:false,Caption:Sys4SaveNotice959.DevelopmentCaption},"without the native text the notice is marked as development");
        // A broken view must not hold the game.
        saves.ShowNotice959=_=>throw new InvalidOperationException("injected view error");play.Leave();set(Full);var broken=play.Save(3);set(null);c.Check(broken is{Result:4}&&play.Route.Idle=="SAVE.BIN","a broken view does not stop the game");
        play.Leave();saved(play.Save(3),3,false);play.Leave();
        // Closing the game while the notice is open.
        saves.ShowNotice959=n=>{shown.Add(n);return()=>false;};count=shown.Count;set(Full);play.Route.Save(4);play.Until(()=>shown.Count>count,"last notice");set(null);
        var clock=System.Diagnostics.Stopwatch.StartNew();saves.Close();c.Check(clock.Elapsed.TotalSeconds<3&&play.Owner.Attempts[^1] is{Retired:true,Result:4}&&!File.Exists(Path.Combine(folder,"SAVE04.DAT")),"closing with an open notice ends at once: "+clock.ElapsedMilliseconds+" ms");
        c.Check(saves.LastClosing is{State:Store.State.Saved},"and still writes the shared files: "+saves.LastClosing?.State);
    }
    // SHA-256 of the three strings in age.exe 977923a7..., without their end byte.
    private static readonly string[] Text959={"f5a02922ff86e066ea8ffb2dd2364c77cbcbbe625c857eff6c37244306b5552b","dd80bd40233ae49118d145dd928921fe91d671d8bc111d485dbce6f25030e2af","b15e5959eecf13b95fae33031e70528ee0e24965684c19ae874bba4029beaf75"};
}
