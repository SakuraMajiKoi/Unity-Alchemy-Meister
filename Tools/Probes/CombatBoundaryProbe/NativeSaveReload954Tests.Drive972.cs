using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using S=NativeSharedSave952Tests;
using Saves=Kamidori.Runtime.Sys4DevelopmentSaves956;

// The input routes of the 972 player runs without Unity: the same fixture classes, one pass per step. Numbers and hashes only.
internal static partial class NativeSaveReload954Tests
{
    // The player runs with a 1 ms host timer; without it a press can be too short here (964).
    [System.Runtime.InteropServices.DllImport("winmm.dll")]private static extern uint timeBeginPeriod(uint milliseconds);
    // selection: story:<original slot>, or map:<path of a copied Town save>.
    internal static void Drive972(string root,string output,string selection)
    {
        timeBeginPeriod(1);Directory.CreateDirectory(output);
        if(selection.StartsWith("map:",StringComparison.Ordinal))Map972(root,output,selection[4..]);else if(selection.StartsWith("story:",StringComparison.Ordinal))Story972(root,output,int.Parse(selection[6..]));else throw new ArgumentException("drive972: "+selection);
        Console.WriteLine("PASS972_DRIVE "+selection);
    }
    private static void Story972(string root,string output,int slot)
    {
        var c=new S.Checks();checks.Clear();failures.Clear();string inputs=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA"),folder=Path.Combine(output,"Tools","Artifacts","drive");var vfs=Vfs952(root,output);byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();var log=new List<string>();
        var saves=new Saves(new Saves.Request(folder,Saves.Test.Title,7),vfs,index,inputs,output,line=>{lock(log)log.Add(line);});var clock=System.Diagnostics.Stopwatch.StartNew();
        try
        {
            var seen=new List<string>();
            void Run(Play956 p,int to)
            {
                var story=new CanonicalStoryLoad972(p.Live,p.Input,name=>{string line=CanonicalStoryLoad972.State(p.Live)+" "+CanonicalStoryLoad972.Message(p.Live);seen.Add(line);Console.WriteLine("LOOK "+name+" "+line);},to){Saved=()=>Console.WriteLine("SAVED "+p.Owner.Attempts[^1].Result+" "+p.Owner.Attempts[^1].Refusal)};
                var last=new List<string>();using(story)try{p.Drive(()=>story.Completed||p.Reset!=null,t=>{string at=t.ActiveScriptName+"@"+t.StopByteOffset.ToString("X")+":"+t.StopLabel;if(!last.TakeLast(8).Contains(at))last.Add(at);story.Step(t);},"route of story "+slot);}catch{Console.WriteLine("LAST "+string.Join(" ",last.TakeLast(24)));throw;}
            }
            var first=new Play956(root,output,"story",S.Read(Path.Combine(inputs,"SAVE",Sys4NativeSaveListing.SlotFileName(slot))),saves,index,true);var vm=first.Vm;
            Run(first,7);c.Check(first.Reset is{} stop&&vm.EngineResetRequested&&stop.StopLabel=="native-engine-reset","the Title entry of the story menu reaches 009: "+first.Reset?.ActiveScriptName+"@"+first.Reset?.StopByteOffset.ToString("X"));
            c.Check(first.Owner.Attempts.Count==1&&first.Owner.Attempts[0].Result==0,"saved once");
            saves.Restart(vm);first.Dispose();string saved=seen[^1];int before=seen.Count;c.Check(before==2,"two messages were seen: "+before);
            var second=new Play956(root,output,"next",saves.ReadSlot(7)!,saves,index,true);Run(second,-1);c.Check(seen[before]==saved,"the loaded message is the saved one: "+seen[before]+" expected "+saved);c.Check(seen.All(x=>x.StartsWith("size=22;weight=700;fill=FFFFFF;",StringComparison.Ordinal)&&x.Contains(";spacing=10;",StringComparison.Ordinal)&&x.Contains(";namePen=1,1 ",StringComparison.Ordinal)),"text state of every message");
            saves.Close();second.Dispose();
        }
        finally{saves.Close();}
        c.Count+=checks.Count;c.Failures.AddRange(failures);foreach(string f in c.Failures)Console.WriteLine("FAIL972 "+f);
        Console.WriteLine("DRIVE972 story "+slot+" checks="+c.Count+" failures="+c.Failures.Count+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1"));if(c.Failures.Count!=0)throw new InvalidDataException("drive972 story: "+c.Failures.Count+" failures");
    }
    private static void Map972(string root,string output,string copy)
    {
        ThreadPool.GetMaxThreads(out int maxWorkers,out int maxIo);ThreadPool.SetMinThreads(Math.Min(256,maxWorkers),Math.Min(256,maxIo));
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Load"),1,(client,mode)=>
        {
            var s=client.Session;var vm=s.Core.Vm;var input=Sys4InputSnapshot.AvailableIdle;var clock=System.Diagnostics.Stopwatch.StartNew();string part="";var pages=new List<string>();
            Sys4VmTrace Pass()
            {
                if(clock.Elapsed.TotalSeconds>150)throw new TimeoutException("Drive972 map at "+part);
                var tick=client.Game.Tick(client.Game.CanonicalWorkPending?default:s.RestoreInputBridge834!.Observe(input));
                if(tick.Status!=GameTickStatus.Advanced)throw new InvalidDataException("Drive972 "+part+" stopped "+tick.Trace.ActiveScriptName+"/"+tick.Trace.StopByteOffset.ToString("X")+"/"+tick.Trace.StopLabel);
                if(!client.Game.CanonicalWorkPending)client.Game.PresentCanonicalFrame();
                if(tick.Trace.FrameExecutedInstructionCount==0||Sys4CanonicalFrameHost.IsBlockedHostPass(tick.Trace))Thread.Sleep(1);return tick.Trace;
            }
            while(!Sys4CanonicalRestoreModes837.Ready(mode,Pass())){}
            using var map=new CanonicalMapParty972(s,value=>input=value,pages.Add);
            while(!map.Completed){map.Step(Pass());if(map.Part!=part){part=map.Part;Console.WriteLine("PART "+part+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1"));}}
            foreach(string note in map.Notes)Console.WriteLine("MAP stage="+map.StageNumber+" "+note);
            Console.WriteLine("OPENED "+string.Join("/",map.OpenMs.Select(x=>x.ToString("F1")))+" pages="+string.Join(",",pages)+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1"));
            if(vm.NativeRestoreFaulted817||map.OpenMs.Count!=2||pages.Count!=2)throw new InvalidDataException("Drive972 map: opened "+map.OpenMs.Count);
        },fixture972:Path.GetFullPath(copy));
    }
}
