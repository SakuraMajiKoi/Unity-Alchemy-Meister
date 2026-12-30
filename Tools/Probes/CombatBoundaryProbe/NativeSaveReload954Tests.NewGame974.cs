using System.Diagnostics;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Live=NativeSaveLive948Tests;
using S=NativeSharedSave952Tests;
using Saves=Kamidori.Runtime.Sys4DevelopmentSaves956;

// 974: a New Game session (START on the Title) that saves and loads. The session is the bootstrap client of the player,
// headless; its route from the opening to the first message is the canonical one (642/587), by input only.
// Numbers, hashes and script names only.
internal static partial class NativeSaveReload954Tests
{
    private sealed class Idle974:ISys4NativeBgmFadeBackend
    {
        public int ReadStoredBaseVolume()=>0;public bool IsPlaying()=>false;public void SetBaseAndPhysicalVolume(int v)=>throw new InvalidOperationException();public void StoreBaseVolume(int v)=>throw new InvalidOperationException();
        public void ApplyPhysicalVolume(int v)=>throw new InvalidOperationException();public void Start(int id,int l)=>throw new InvalidOperationException();public void Stop()=>throw new InvalidOperationException();
    }
    private sealed class Fresh974:IDisposable
    {
        internal readonly Sys4CanonicalBootstrapClient Client;internal readonly Sys4NativeDeviceInput Device=new(false,false);internal readonly Sys4CanonicalDevelopmentInput Bridge;
        internal Sys4InputSnapshot Staged=Sys4InputSnapshot.AvailableIdle;internal Sys4CanonicalSession Session=>Client.Prepared;internal Sys4Vm Vm=>Session.Core.Vm;
        internal CanonicalFieldInitialization642? Route;internal int Published;internal Action<Sys4Script,Sys4Instruction,int>? Loads;
        internal Fresh974(string root,Kamidori.Vfs.IReadOnlyVfs vfs,Saves saves,bool again=false)
        {
            Bridge=new(Device);string queue=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeQueueEffectPayload188Final");
            var host=new Sys4CanonicalBootstrapClient.Host {
                DeviceInput=Bridge,FallbackBgm=new Idle974(),RangeHost=Sys4CanonicalSetupRange.Create,
                QueueAlpha201=File.ReadAllBytes(Path.Combine(queue,"rcdata-201-1041.bin")),QueueBlur203=File.ReadAllBytes(Path.Combine(queue,"rcdata-203-1041.bin")),
                OriginProvenance="Explicit development constructor0/pass16; New Game save test only",InputProvenance="Injected snapshots; no physical/global input",RangeProvenance="Canonical setup-only range",
                AllowHiddenSoundFixtureWindow=true,DiagnosticMute=true,MainThreadPrecision=Sys4NativePcmPrecision.Single24,PresentHooks=new Sys4CanonicalDeviceStack.PresentHooks{Presented=(_,_)=>Published++},
                Development=new Sys4CanonicalDevelopmentProfile(0,16,true,"New Game save test; not native timing acceptance",recordInitializationObservations:false){PrepareTownTransition=true,PrepareMapTransition=true,PrepareWorkshopTransition=true,UseNativeType3=true,DeferImages963=true,EngineResetRestart=again},
                StoredSoundInput739=Sys4NativeSoundInput724.Read(Sys4NativeSettings710.Read(saves.CopyIni())),SharedProfile952=saves.TakeProfile()
            };
            Sys4CanonicalRuntimeFiles.LoadMovieVideo657(Path.Combine(root,"Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32Movie657")).Configure(host);
            Client=Sys4CanonicalBootstrapClient.Prepare(vfs,host,Sys4CanonicalBootstrapClient.Profile.FieldDevelopment,250000,int.MaxValue);Client.Game.UseInteractiveCanonicalLifetime();
        }
        internal Sys4VmTrace Pass()
        {
            var game=Client.Game;if(Client.DevelopmentTiming!.IsInitializing)Client.DevelopmentTiming.BeginInitializationPass(game.CanonicalWorkPending,Session.Movies!.Runtime.HasPendingHostWork);
            var tick=game.Tick(game.CanonicalWorkPending?default:Bridge.Observe(Staged));var t=tick.Trace;
            if(tick.Status!=GameTickStatus.Advanced)throw new InvalidOperationException("New Game stopped: "+tick.Status+" "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X")+"/"+t.StopOpcode.ToString("X")+"/"+t.StopLabel);
            if(!game.CanonicalWorkPending)game.PresentCanonicalFrame();
            if(!Client.DevelopmentTiming.IsInitializing&&(t.FrameExecutedInstructionCount==0||Sys4CanonicalFrameHost.IsBlockedHostPass(t)))Thread.Sleep(1);
            return t;
        }
        public void Dispose(){Route?.Dispose();Client.Dispose();}
    }
    // What Finish966 of the player binds for a start with --canonical-native-save956 and the own folder.
    private static Sys4Script Host974(Fresh974 f,Saves saves,byte[] index)
    {
        var s=f.Session;var vm=f.Vm;var field=s.Closure[Sys4CanonicalSaveListingGuard.Field].Script;var save=Sys4CanonicalSaveListingGuard.ValidateSource(field,s.Closure[Sys4CanonicalSaveListingGuard.Save]);
        vm.AttachNativeSaveListing(new Sys4NativeSaveMetadataListing734(saves.DirectoryPath,Sys4NativeGameAdmission711.FromIndex(index)));
#if NEWGAME974_BASE
        vm.AttachNativeSaveThumbnail735(Sys4CanonicalSaveCaller956.Thumbnails(s,saves,f.Client.Inputs.DrawMode,false));
        f.Bridge.EnableFieldGuard(vm,field);f.Bridge.EnableSaveListing(save);f.Bridge.EnableOwnLoads956(vm,save,slot=>saves.Admission(slot)!=null);
#else
        vm.AttachNativeSaveThumbnail735(Sys4CanonicalSaveCaller956.Thumbnails(s,saves,f.Client.Inputs.DrawMode,true));
        f.Bridge.EnableFieldGuard(vm,field);f.Bridge.EnableSaveListing(save);Sys4CanonicalSaveFresh974.Attach(s,save,saves,f.Bridge,(source,at,slot)=>f.Loads?.Invoke(source,at,slot));
#endif
        return save;
    }
    // From the opening to the first waiting message of the first story, by input.
    private static Sys4VmTrace FirstMessage974(Fresh974 f)
    {
        f.Route=new CanonicalFieldInitialization642(f.Client,f.Device,s=>f.Staged=s,true);var watch=Stopwatch.StartNew();
        while(true)
        {
            if(watch.Elapsed.TotalSeconds>90)throw new TimeoutException("New Game did not reach its first message.");
            var t=f.Pass();if(t.ActiveScriptName=="SC0000.BIN"&&t.StopOpcode==0x72&&t.StopLabel=="native-message-wait-pending"){f.Route.Dispose();f.Route=null;f.Staged=Sys4InputSnapshot.AvailableIdle;return t;}
            f.Route.Observe(t);
        }
    }
    // The question of the task: what a pressed row of the Save list does in a New Game. Right click, Save tab, one row; then what the player gets.
    private static void Row974(S.Checks c,Fresh974 f,string folder,List<string> notices)
    {
        var vm=f.Vm;int L(uint key)=>vm.TryGetLocalInteger(key,out int n)?n:vm.ReadReplayOperand698(new Sys4Argument(9,key));
        using var trace=new Detach974(vm);RouteTableClick? click=null;string step="message";int published=0,idle=0,denied=f.Bridge.DeniedGestures;bool asked=false;var watch=Stopwatch.StartNew();
        while(watch.Elapsed.TotalSeconds<60)
        {
            var t=f.Pass();if(Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))continue;
            if(click!=null&&!click.Complete){try{click.Step(vm,trace.Trace,0);}catch(InvalidOperationException e)when(step=="pressed"){Console.WriteLine("ROW974 "+e.Message);click=null;f.Staged=Sys4InputSnapshot.AvailableIdle;}if(step!="pressed"||idle++<400)continue;}
            bool At(string name,int at)=>t.ActiveScriptName==name&&CanonicalRoutePass570.IsAuthoredShortSleep(t,at);
            if(step=="message"&&t.StopLabel=="native-message-wait-pending"){f.Device.QueueMouseMessage(1,true);f.Device.QueueMouseMessage(1,false);step="menu";published=f.Published;}
            else if(step=="menu"&&At("FELLOW.BIN",0xEC0)&&f.Published>published+1){click=new RouteTableClick("Save tab",CanonicalWorkshop674.Point(L,2,1,5,0x195,0x1F9,0),2,1,s=>f.Staged=s);click.Step(vm,trace.Trace,0,false);step="list";published=f.Published;}
            else if(step=="list"&&At("SAVE.BIN",0xB0C)&&f.Published>published+1)
            {
                c.Check(vm.TryGetGlobalInteger(0xFD40F,out int side)&&side==0,"the list is on its Save side: "+side);
                click=new RouteTableClick("Save row",CanonicalWorkshop674.Point(L,7,7,0x6F,0x0B,0x3D,0x137),7,1,s=>f.Staged=s);click.Step(vm,trace.Trace,0,false);step="pressed";
            }
            else if(step=="pressed"){if(t.ActiveScriptName=="SBUNKI.BIN"||f.Session.SaveOwner956?.Attempts.Count>0){asked=true;break;}if(notices.Count!=0||idle++>600)break;}
        }
        Console.WriteLine("ROW974 step="+step+" asked="+asked+" denied="+(f.Bridge.DeniedGestures-denied)+" notices="+notices.Count+" files="+Directory.GetFiles(folder,"SAVE0*.DAT").Length+" owner="+(f.Session.SaveOwner956!=null)+" script="+vm.ReplayActiveScript698);
        c.Check(step=="pressed"&&(asked||notices.Count==1),"a pressed Save row in a New Game reaches the script or a notice: asked="+asked+" denied="+(f.Bridge.DeniedGestures-denied)+" notices="+notices.Count);
    }
    private sealed class Detach974:IDisposable{internal readonly RouteTrace Trace;internal Detach974(Sys4Vm vm)=>Trace=new(vm);public void Dispose()=>Trace.Detach();}
    internal static void NewGame974(string root,string output,string selection)
    {
        timeBeginPeriod(1);var c=new S.Checks();checks.Clear();failures.Clear();string inputs=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA"),folder=Path.Combine(output,"Tools","Artifacts","new974");Directory.CreateDirectory(output);
        var vfs=Vfs952(root,output);byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();var watch=Stopwatch.StartNew();var log=new List<string>();
        var saves=new Saves(new Saves.Request(folder,Saves.Test.Save,7),vfs,index,inputs,output,line=>{lock(log)log.Add(line);Console.WriteLine(line);});Fresh974? f=null;
        try
        {
            if(selection=="row")
            {
                var notices=new List<string>();saves.ShowNotice959=n=>{notices.Add(n.Slot+"|"+n.Kind+"|"+n.Body.Replace('\n','/'));return ()=>true;};
                f=new Fresh974(root,vfs,saves);Host974(f,saves,index);FirstMessage974(f);Row974(c,f,folder,notices);foreach(string n in notices)Console.WriteLine("NOTICE974 "+n);
            }
#if !NEWGAME974_BASE
            else if(selection.StartsWith("read:",StringComparison.Ordinal)){saves.Close();Read974(c,root,output,selection[5..],vfs,index,inputs,line=>{lock(log)log.Add(line);Console.WriteLine(line);});}
            else Run974(c,root,output,selection,folder,vfs,index,inputs,saves,ref f);
#endif
        }
        catch(Exception e){c.Check(false,selection+": "+e);}
        finally{try{saves.Close();}finally{f?.Dispose();File.WriteAllLines(Path.Combine(output,"log.txt"),log);}}
        c.Count+=checks.Count;c.Failures.AddRange(failures);foreach(string x in c.Failures)Console.WriteLine("FAIL974 "+x);
        Console.WriteLine((c.Failures.Count==0?"PASS":"FAIL")+"974 new-game "+selection+" checks="+c.Count+" failures="+c.Failures.Count+" seconds="+watch.Elapsed.TotalSeconds.ToString("F0"));if(c.Failures.Count!=0)Environment.ExitCode=1;
    }
}
