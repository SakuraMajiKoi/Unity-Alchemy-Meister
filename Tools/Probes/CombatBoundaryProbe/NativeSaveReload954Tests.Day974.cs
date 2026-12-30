using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using S=NativeSharedSave952Tests;
using Saves=Kamidori.Runtime.Sys4DevelopmentSaves956;

// 974: saves of the days after the thirtieth. Town: two rests of three days by input (day 26 to 32), save, load from the menu, the script's own
// "no more rest" (TOWN@1CCC), then the way home, where CHECKREWARD@BF0 settles and begins again at 0. Field and story: the day is planted, then the
// production save and load. selection: town (original 106), field (1) or story (67). Numbers and script names only.
internal static partial class NativeSaveReload954Tests
{
    internal static void Day974(string root,string output,string selection)
    {
        var c=new S.Checks();checks.Clear();failures.Clear();Directory.CreateDirectory(output);string inputs=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA");
        var vfs=Vfs952(root,output);byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();bool town=selection=="town",story=selection=="story";
        var saves=new Saves(new Saves.Request(Path.Combine(output,"Tools","Artifacts","day974"),Saves.Test.Save,7),vfs,index,inputs,output,Console.WriteLine);Play956? p=null;
        try
        {
            p=new Play956(root,output,"day-"+selection,S.Read(Path.Combine(inputs,"SAVE",Sys4NativeSaveListing.SlotFileName(town?106:story?67:1))),saves,index,true,menuLoad970:true);
            void Wait(string what){if(story)Waiting971(p!);else{int ready=0;p!.Drive(()=>ready>=20,t=>{if(Ready970(p,t))ready++;},what);}}
            // One press on a Town row; true when the day changed within the passes that a rest needs.
            int Rest(int entry)
            {
                var vm=p!.Vm;int L(uint at)=>vm.TryGetLocalInteger(at,out int v)?v:throw new InvalidOperationException("Town geometry missing.");Wait("rest");Away974(p);
                var trace=new RouteTrace(vm);var click=new RouteTableClick("Day974 rest",CanonicalWorkshop674.Point(L,entry,0xB,0xF,0x19F,0x203,0x267),entry,1,p.Input);int passes=0,after=0;click.Step(vm,trace,0,false);
                p.Drive(()=>after>=60,t=>{if(Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t))return;if(!click.Complete)click.Step(vm,trace,++passes);else if(Ready970(p,t))after++;},"rest");trace.Detach();return p.Session.G(Day);
            }
            Wait("start");int before=p.Session.G(Day),day=31;
            if(town){int one=Rest(1),two=Rest(1);day=two;c.Check(before==26&&one==29&&two==32,"two rests of three days: "+before+">"+one+">"+two);}
            else p.Vm.SetGlobalInteger(Day,day);
            if(town){int more=Rest(0);c.Check(more==day,"no rest above 30: "+more);}
            var a=p.Save(7);c.Check(a is{Result:0}&&!a.Existed,"day "+day+" is saved: "+a?.Outcome?.State+" "+a?.Refusal);if(a is not{Result:0})throw new InvalidOperationException("no save");
            int[] held=p.AtSave;p.Leave();var old=p.Session.Client;
            bool handed=p.LoadSlot970(7);c.Check(handed,"day "+day+" loads from the menu");if(!handed)throw new InvalidOperationException("no handoff");
            Console.WriteLine("LOAD974 day="+day+" buildMs="+p.BuildMs970.ToString("F0"));p.Commit970();var loaded=p.Session.Loaded!.Integers;
            var differ=Enumerable.Range(0,held.Length).Where(n=>held[n]!=loaded[n]).ToArray();c.Check(old.Lifetime.Complete&&held.Length==p.Session.SavedIntegers&&differ.Length==0,"all "+held.Length+" saved integers return; different: "+differ.Length);
            Wait("loaded");c.Check(p.Session.G(Day)==day&&saves.Admission(7)?.Day==day,"the loaded day: "+p.Session.G(Day));
            if(story)for(int n=0;n<2;n++){var t=On971(p);Console.WriteLine("PLAYED974 "+t.ActiveScriptName+"@"+t.StopByteOffset.ToString("X"));}
            if(town)
            {
                int more=Rest(0);c.Check(more==day,"after the load no rest above 30 either: "+more);
                Home974(p);c.Check(p.Session.G(0)==Sys4CanonicalRestoreModes837.Workshop871&&p.Session.G(Day)==0,"at home the days are settled and begin again: mode="+p.Session.G(0)+" day="+p.Session.G(Day));
            }
        }
        catch(Exception e){c.Check(false,selection+": "+e);}
        finally{try{saves.Close();}finally{p?.Dispose();}}
        c.Count+=checks.Count;c.Failures.AddRange(failures);foreach(string f in c.Failures)Console.WriteLine("FAIL974 "+f);
        Console.WriteLine((c.Failures.Count==0?"PASS":"FAIL")+"974 day "+selection+" checks="+c.Count+" failures="+c.Failures.Count);if(c.Failures.Count!=0)Environment.ExitCode=1;
    }
    // The script asks for a row only after the pointer has moved.
    private static void Away974(Play956 p){p.Input(new Sys4InputSnapshot(true,false,false,false,4,4));for(int n=0;n<20;n++)p.Pass();}
    // The Town row of the Workshop (list entry 2), then the last row of every choice and a click on every message until STUDIO waits.
    private static void Home974(Play956 p)
    {
        var vm=p.Vm;int L(uint at)=>vm.TryGetLocalInteger(at,out int v)?v:throw new InvalidOperationException("Town geometry missing.");int row=2+L(0x297+2);Away974(p);
        var trace=new RouteTrace(vm);var click=new RouteTableClick("Day974 home",CanonicalWorkshop674.Point(L,row,0xB,0xF,0x19F,0x203,0x267),row,1,p.Input);int passes=0,quiet=0;string last="";var seen=new List<string>();click.Step(vm,trace,0,false);var press=new CanonicalPress964(p.Input);
        try
        {
            p.Drive(()=>quiet>=20,t=>
            {
                if(Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t))return;string at=t.ActiveScriptName??"";last=at+"@"+t.StopByteOffset.ToString("X");if(seen.Count==0||seen[^1]!=at)seen.Add(at);
                if(!click.Complete){click.Step(vm,trace,++passes);return;}
                if(at=="STUDIO.BIN"&&t.StopByteOffset==0x10C0){quiet++;return;}
                quiet=0;if(press.Settled(t))press.Start(false);
            },"home");
        }
        finally{trace.Detach();Console.WriteLine("HOME974 "+string.Join(">",seen.TakeLast(30))+" at "+last);}
    }
}
