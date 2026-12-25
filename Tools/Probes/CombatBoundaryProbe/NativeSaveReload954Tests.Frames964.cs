using System.Diagnostics;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Saves=Kamidori.Runtime.Sys4DevelopmentSaves956;
using S=NativeSharedSave952Tests;
using Store=Kamidori.Runtime.Sys4NativeSaveStore949;

// 964: a save after the loaded session went back to SYSTEM4 and SYSTEM4 called
// the next screen itself. Two processes: play and save, then load and compare.
// Prints numeric ids, offsets, counts and states only. Never the User form.
internal static partial class NativeSaveReload954Tests
{
    private sealed record Kept964(string[] Failures,int Checks,string Position,string Frames,int[] Values,string Integers,string DatSha,string Note);
    private static void Frames964(string root,string output,string part,S.Checks c,Dictionary<string,object?> report)
    {
        string folder=Path.Combine(output,"Tools","Artifacts",part);
        var a=Process964(root,output,part+"-write",folder,c);if(a==null)return;report["write"]=a with{Values=a.Values.Take(4).ToArray()};
        var b=Process964(root,output,part+"-again",folder,c);if(b==null)return;report["again"]=b with{Values=b.Values.Take(4).ToArray()};
        c.Check(b.Position==a.Position,"position: "+b.Position+" expected "+a.Position);
        c.Check(b.Frames==a.Frames,"frames: "+b.Frames+" expected "+a.Frames);
        c.Check(b.Integers==a.Integers,"every saved integer returns");
        c.Check(b.Values.SequenceEqual(a.Values),"mode, day, money and "+Items+" item counts return: "+string.Join("/",b.Values.Take(3))+" expected "+string.Join("/",a.Values.Take(3)));
    }
    private static Kept964? Process964(string root,string output,string kind,string folder,S.Checks c)
    {
        string work=Path.Combine(output,"Children",kind),result=Path.Combine(work,"result.json");Directory.CreateDirectory(work);
        var info=new ProcessStartInfo(Environment.ProcessPath!){UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true,RedirectStandardOutput=true};
        if(!Path.GetFileNameWithoutExtension(Environment.ProcessPath!).Equals("CombatBoundaryProbe",StringComparison.OrdinalIgnoreCase))info.ArgumentList.Add(typeof(NativeSaveReload954Tests).Assembly.Location); // started through dotnet by the milestone runner
        foreach(var x in new[]{root,work,Mode956+":"+kind,folder,result})info.ArgumentList.Add(x);
        using var child=Process.Start(info)!;var error=child.StandardError.ReadToEndAsync();var text=child.StandardOutput.ReadToEndAsync();
        if(!child.WaitForExit(200000)){child.Kill(true);child.WaitForExit();c.Check(false,kind+" timed out\n"+error.Result+text.Result);return null;}
        File.WriteAllText(Path.Combine(work,"stdout.log"),text.Result);File.WriteAllText(Path.Combine(work,"stderr.log"),error.Result);
        if(!File.Exists(result)){c.Check(false,kind+" exit="+child.ExitCode+"\n"+error.Result+text.Result);return null;}
        var seen=JsonSerializer.Deserialize<Kept964>(File.ReadAllText(result))!;c.Count+=seen.Checks;c.Failures.AddRange(seen.Failures.Select(f=>kind+": "+f));
        c.Check(child.ExitCode==0,kind+" exit="+child.ExitCode+"\n"+error.Result);return seen;
    }
    private static string Shape964(Sys4NativeSaveSlot710 slot)=>string.Join(" ",slot.Frames.Select(f=>"p"+f.Parent+":s"+f.ScriptId+":b"+f.BlockIndex+":c"+f.CodeIndex+":r"+string.Join(",",f.ReturnIndices)));
    private static int[] Values964(Func<uint,int> g)=>new[]{g(0),g(Day),g(Money)}.Concat(Enumerable.Range(0,Items).Select(n=>g(Stock+(uint)n))).ToArray();
    private static void FramesChild964(string root,string output,string kind,string folder,string result)
    {
        var c=new S.Checks();checks.Clear();failures.Clear();var log=new List<string>();bool again=kind.EndsWith("-again",StringComparison.Ordinal),story=kind.Contains("-story");string to=kind.Contains("-map")?"ALLMAP.BIN":kind.Contains("-field")?"FIELD.BIN":""; // 968: into Map or Field in play.
        var vfs=Vfs952(root,output);byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();string inputs=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA");
        var saves=new Saves(new Saves.Request(folder,again?Saves.Test.Load:Saves.Test.Save,7),vfs,index,inputs,Path.GetFullPath(Path.Combine(folder,"..","..","..")),line=>{lock(log)log.Add(line);});
        byte[] file=again?saves.ReadSlot(7)??throw new InvalidDataException("Frames964: process 1 wrote no slot 7."):S.Read(Path.Combine(inputs,"SAVE","SAVE05.DAT"));
        if(again)c.Check(saves.Admission(7)!=null,"the new file is admitted from its own bytes");
        using var play=new Play956(root,output,kind,file,saves,index,true);
        var vm=play.Vm;var hands=new MenuEntries957Tests.Player(play.Session.Client);string position="",note="";
        Sys4CanonicalSaveOwner956.Attempt Save(int slot)=>play.Save(slot)??throw new InvalidDataException("Frames964: no save attempt.");
        string Say(Sys4CanonicalSaveOwner956.Attempt a)=>a.Outcome?.State+"/"+a.Outcome?.Reason+" "+a.Refusal;
        if(again)
        {
            play.Reroute964();position=hands.Settle();var back=play.Session.Loaded!;hands.Detach();
            var kept=new Kept964(Array.Empty<string>(),0,position,Shape964(Read(file)),Values964(k=>back.Integers[k]),HashOf(back.Integers.Take((int)play.Session.SavedIntegers)),S.Sha(file),"");
            c.Check(Values964(k=>play.Session.G(k)).SequenceEqual(kept.Values),"the running session holds the loaded values");
            // The restored callers of the new file are proved in their turn: the next save has the same frames.
            var a=Save(8);c.Check(a.Outcome?.State==Store.State.Saved&&Shape964(Read(saves.ReadSlot(8)!))==kept.Frames,"the loaded session saves the same frames: "+Say(a));
            Finish(kept);return;
        }
        int visits=0;string way="",prior="";void Watch(Sys4Script source,Sys4Instruction i)
        {string now=vm.NativeRestoreActiveSource857;if(now==prior)return;prior=now;if(now=="SYSTEM4.BIN")visits++;if(way.Length<900&&!now.StartsWith("$"))way+=(way==""?"":">")+now;}
        hands.Settle();vm.ManagedInstruction+=Watch;
        if(story)note=RestoredStory964Tests.Play(play.Session.Client,hands,0);
        else if(to.Length!=0)note=Travel968(hands,play,to);
        else Plain964(hands,play);
        for(int n=0;to.Length==0&&n<5&&hands.last!="TOWN.BIN"&&hands.last!="STUDIO.BIN";n++){hands.Press(true);position=hands.Settle();}
        vm.ManagedInstruction-=Watch;Console.WriteLine("WAY visits="+visits+" "+way);
        c.Check(hands.last==(to.Length!=0?to:story?"TOWN.BIN":"STUDIO.BIN"),"in the main menu: "+position);c.Check(visits>0,"the session was in SYSTEM4: "+visits);
        position=hands.Settle();hands.Detach();
        // The save route reads the current screen; the caller of the restore was a Town.
        play.Reroute964();Unproved964(c,play,vm,Save,folder);
        var made=Save(7);Console.WriteLine("SAVE "+Say(made));
        if(made.Outcome?.State!=Store.State.Saved)throw new InvalidDataException("Frames964 save: "+Say(made));
        if(to=="ALLMAP.BIN")c.Check(vm.DevelopmentMapSaveRefusals681>0&&Directory.GetFiles(folder,"SAVE*.DAT").Select(Path.GetFileName).OrderBy(n=>n,StringComparer.Ordinal).SequenceEqual(new[]{"SAVE.DAT","SAVE07.DAT"}),"the automatic save at the way to the Map stays refused, no file: "+vm.DevelopmentMapSaveRefusals681);
        file=saves.ReadSlot(7)!;c.Check(!made.Black,"the picture is the game's, also after a story"); // user decision 2026-12-24
        var slot7=Read(file);
        // The oracle: the original engine's own save of the same screen.
        string genuine=Shape964(Read(S.Read(Path.Combine(inputs,"SAVE",to=="ALLMAP.BIN"?"SAVE02.DAT":to=="FIELD.BIN"?"SAVE01.DAT":story?"SAVE05.DAT":"SAVE32.DAT"))));c.Check(Shape964(slot7)==genuine,"frames "+Shape964(slot7)+", original save "+genuine);
        Finish(new Kept964(Array.Empty<string>(),0,position,Shape964(slot7),Values964(k=>play.AtSave[k]),HashOf(play.AtSave),S.Sha(file),note));
        void Finish(Kept964 kept)
        {
            saves.Close();c.Check(saves.LastClosing is{State:Store.State.Saved},"quitting writes the shared files: "+saves.LastClosing?.State);
            c.Count+=checks.Count;c.Failures.AddRange(failures);File.WriteAllLines(Path.Combine(output,"log.txt"),log);File.WriteAllText(result,JsonSerializer.Serialize(kept with{Checks=c.Count,Failures=c.Failures.ToArray()}));
        }
    }
    // The same session with the call byte of its live SYSTEM4 frame made unknown,
    // then pointed at an instruction that is no call: refused, nothing written.
    private static void Unproved964(S.Checks c,Play956 play,Sys4Vm vm,Func<int,Sys4CanonicalSaveOwner956.Attempt> save,string folder)
    {
        var frames=(System.Collections.IEnumerable)typeof(Sys4Vm).GetField("_externalFrames",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(vm)!;
        object root=frames.Cast<object>().Last();var field=root.GetType().GetField("<NativeCallByte944>k__BackingField",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!;
        var known=(int?)field.GetValue(root);c.Check(known.HasValue&&!(bool)root.GetType().GetProperty("IsRestoredSource815")!.GetValue(root)!,"SYSTEM4 waits at a live call: "+known?.ToString("X"));
        foreach(int? wrong in new int?[]{null,Sys4Header.Size})
        {
            field.SetValue(root,wrong);Sys4CanonicalSaveOwner956.Attempt a;try{a=save(9);}finally{field.SetValue(root,known);}
            c.Check(a.Result!=0&&a.Outcome==null&&(a.Refusal??"").Contains("lacks its separately authenticated callsite")&&!vm.NativeRestoreFaulted817,"unproved call "+wrong+" is refused: "+a.Result+" "+a.Refusal);
        }
        c.Check(!File.Exists(Path.Combine(folder,Sys4NativeSaveListing.SlotFileName(9))),"no file after a refusal");
    }
    // No story: the row of the Town that opens the Workshop.
    private static void Plain964(MenuEntries957Tests.Player hands,Play956 play)
    {
        var at=CanonicalWorkshop674.Point(hands.L,2+5,0xB,0xF,0x19F,0x203,0x267);hands.Hover(at);hands.Press(false,at);string place=hands.Settle();
        for(int n=0;n<8&&hands.last=="MES.BIN";n++){hands.Press(false);place=hands.Settle();}
        if(hands.last!="STUDIO.BIN")throw new InvalidDataException("Frames964: the Workshop did not open: "+place);
    }
}
