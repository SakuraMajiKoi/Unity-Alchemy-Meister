using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

// Permanent regression test, taken from the independent review of 954: a restored
// Town under the live player's own listing guard, right click, then each of the
// tabs 1..4 of the menu and back. Prints script names, IDs and times only.
internal static class TownMenuTabs954Tests
{
    // The script that owns each tab, observed after the click.
    private static readonly Dictionary<int,string[]> Expected=new(){[1]=new[]{"INFO"},[2]=new[]{"SAVE"},[3]=new[]{"LOAD","SAVE"},[4]=new[]{"CONFIG"}};
    // One failing save does not hide the next one; the run still fails.
    internal static void Run(string root,string output)
    {
        var failures=new List<string>();int passed=0;
        foreach(int slot in new[]{5,8,31,144,146,147})
        {
            string folder=Path.Combine(output,"Save"+slot.ToString("000"));Directory.CreateDirectory(folder);var clock=System.Diagnostics.Stopwatch.StartNew();
            try{Tabs(root,folder,slot);passed++;Console.WriteLine("PASS save "+slot+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1"));}
            catch(Exception e){failures.Add("save "+slot+": "+e);Console.WriteLine("FAIL save "+slot+" "+e.GetType().Name+": "+e.Message);}
        }
        Console.WriteLine((failures.Count==0?"PASS":"FAIL")+"954_TOWN_TABS saves="+passed+" failures="+failures.Count);
        if(failures.Count!=0)throw new InvalidDataException("Town menu tabs 954:\n"+string.Join("\n",failures));
    }
    private static void Tabs(string root,string output,int slot)
    {
        string fixture="Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE"+slot.ToString("00")+".DAT";
        RestoreSession788Tests.Run(root,output,true,true,owned832:true,fixture907:fixture,live946:(prep,caller,music,sound,files,catalog,_)=>
        {
            string empty=Path.Combine(output,"Listing");Directory.CreateDirectory(empty);var watch=System.Diagnostics.Stopwatch.StartNew();
            var costs=new Kamidori.Scripting.Sys4CanonicalLoadCosts934();
            using var client=Sys4CanonicalRestoreClient832.Prepare(prep,caller,music,sound,files,catalog,beforeFirst834:s=>
            {
                var v=s.Core.Vm;var field=s.Closure[Sys4CanonicalSaveListingGuard.Field].Script;var save=Sys4CanonicalSaveListingGuard.ValidateSource(field,s.Closure[Sys4CanonicalSaveListingGuard.Save]);
                var b=s.RestoreInputBridge834!;b.EnableFieldGuard(v,field);b.EnableSaveListing(save);b.SuppressEnteringConfirm834();v.AttachNativeSaveListing(new Sys4NativeSaveListing(empty));
                v.ManagedInstruction+=(source,i)=>{if(ReferenceEquals(source,save)&&Sys4CanonicalSaveListingGuard.Forbidden(i))throw new InvalidOperationException("T954 live listing guard refused "+i.Opcode.ToString("X")+"@"+i.ByteOffset.ToString("X"));};
            },prepareHostInput834:true,costs934:costs);
            Console.WriteLine("T954 slot "+slot+" load ms="+watch.ElapsedMilliseconds+" partyImages="+(client.Session.PartyImages?.Prepared.ToString()??"none")+" capturePending="+client.Session.Core.Vm.NativeSaveCapturePending945);
            foreach(var c in costs.Stages)Console.WriteLine("STAGE "+c.Name+" "+c.Milliseconds.ToString("F0"));
            var vm=client.Session.Core.Vm;var bridge=client.Session.RestoreInputBridge834!;var input=Sys4InputSnapshot.AvailableIdle;var trace=new RouteTrace(vm);string last="";
            int L(uint key)=>vm.TryGetLocalInteger(key,out int n)?n:vm.ReadReplayOperand698(new Sys4Argument(9,key));
            Sys4VmTrace Step()
            {
                var tick=client.Game.Tick(client.Game.CanonicalWorkPending?default:bridge.Observe(input));var t=tick.Trace;
                if(tick.Status!=GameTickStatus.Advanced)throw new InvalidOperationException("T954 stopped: "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X")+"/"+t.StopLabel);
                if(!client.Game.CanonicalWorkPending)client.Game.PresentCanonicalFrame();
                if(t.FrameExecutedInstructionCount==0||Sys4CanonicalFrameHost.IsBlockedHostPass(t))Thread.Sleep(1);
                string at=t.ActiveScriptName??"";if(at!=last){last=at;Console.WriteLine("  script "+at);}
                return t;
            }
            bool Quiet(Sys4VmTrace t)=>!(Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t));
            foreach(int tab in new[]{1,2,3,4})
            {
                Console.WriteLine("TAB "+tab);
                int held=0;var clock=System.Diagnostics.Stopwatch.StartNew();Sys4VmTrace t;
                // Right click from Town until FELLOW idles.
                while(true)
                {
                    if(clock.Elapsed.TotalSeconds>30)throw new TimeoutException("right click at "+last);
                    t=Step();if(!Quiet(t))continue;
                    if(t.ActiveScriptName=="TOWN.BIN"){held++;input=new Sys4InputSnapshot(true,false,held%24>=8&&held%24<16,false,4,4);continue;}
                    input=Sys4InputSnapshot.AvailableIdle;
                    if(t.ActiveScriptName=="FELLOW.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0xEC0))break;
                }
                Console.WriteLine("  menu open");
                int passes=0,mark=client.Session.RestoreNativePresents827;while(client.Session.RestoreNativePresents827<mark+3)Step();
                var click=new RouteTableClick("T954 tab",CanonicalWorkshop674.Point(L,tab,1,5,0x195,0x1F9,0),tab,1,s=>input=s,0,0);click.Step(vm,trace,passes,false);
                clock.Restart();int quiet=0;
                while(clock.Elapsed.TotalSeconds<30&&quiet<400){t=Step();if(!Quiet(t))continue;passes++;quiet++;if(!click.Complete)click.Step(vm,trace,passes);}
                Console.WriteLine("  settled in "+last+" at "+t.StopByteOffset.ToString("X"));
                if(quiet<400||!click.Complete||!Expected[tab].Any(last.StartsWith))throw new InvalidDataException("Tab "+tab+" settled in "+last+", quiet passes="+quiet+", click complete="+click.Complete);
                // Back to Town by right click.
                clock.Restart();held=0;
                while(last!="TOWN.BIN"){if(clock.Elapsed.TotalSeconds>30)throw new TimeoutException("return from "+last);t=Step();if(!Quiet(t))continue;held++;input=new Sys4InputSnapshot(true,false,held%60>=8&&held%60<16,false,4,4);}
                input=Sys4InputSnapshot.AvailableIdle;for(int n=0;n<80;n++)Step();
                Console.WriteLine("  returned to Town");
            }
            trace.Detach();if(Directory.EnumerateFileSystemEntries(empty).Any())throw new InvalidDataException("A file was written to the listing folder.");
        });
    }
}
