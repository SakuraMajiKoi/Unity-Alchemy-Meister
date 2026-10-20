using System.Diagnostics;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Guarded real resources, diagnostic-muted shared owner graph. No scene VM
// execution, content logging, frame capture or display beyond first LOGO.
internal static class ScenarioPreparation612Tests
{
    private const int ObservedScenario=11543; //599 retained numeric scenario sample
    private sealed class Bgm : ISys4NativeBgmFadeBackend
    {
        public int ReadStoredBaseVolume()=>0;public bool IsPlaying()=>false;
        public void SetBaseAndPhysicalVolume(int value)=>throw new InvalidOperationException("Unexpected fallback BGM");
        public void StoreBaseVolume(int value)=>throw new InvalidOperationException("Unexpected fallback BGM");
        public void ApplyPhysicalVolume(int value)=>throw new InvalidOperationException("Unexpected fallback BGM");
        public void Start(int id,int loop)=>throw new InvalidOperationException("Unexpected fallback BGM");public void Stop()=>throw new InvalidOperationException("Unexpected fallback BGM");
    }
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);var checks=0;var publications=0;var rows=new List<object>();var durations=new List<double>();var callbackCount=0;var caseNumber=0;
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("ScenarioPreparation612: "+name);}
        Sys4CanonicalBootstrapClient? client=null;Sys4CanonicalSoundHost? sound=null;Exception? setupFailure=null;Exception? cleanupFailure=null;
        var setup=Stopwatch.StartNew();double? setupMs=null,tickMs=null;var retired=false;var soundRetired=false;var functional=false;int boundaryNode=-1;Sys4VmTrace? trace=null;
        bool? activeGameAfterDisposeAttempt=null,streamsRetired=null,poolRetired=null,bankRetired=null;
        try
        {
            var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
            var host=new Sys4CanonicalBootstrapClient.Host{DeviceInput=new Sys4NativeDeviceInput(false,false),FallbackBgm=new Bgm(),RangeHost=Sys4CanonicalSetupRange.Create,
                InitialHostTimeAdvance=0,OriginProvenance="Explicit development projection0; live native constructor/journal; absolute epoch unproved",
                InputProvenance="Pure idle native device; no physical input",RangeProvenance="Shared setup-only range replaced by canonical device owner",
                AllowHiddenSoundFixtureWindow=true,DiagnosticMute=true,MainThreadPrecision=Sys4NativePcmPrecision.Single24,
                PresentHooks=new Sys4CanonicalDeviceStack.PresentHooks{Presented=(_,_)=>publications++},
                ScenarioLoaded=load=>{
                    callbackCount++;
                    rows.Add(new{caseNumber,id=load.Id,load.BoundaryNode,textNodes=load.TextNodes.Length,added=load.Added.ToArray(),packets=load.Packets,
                        images=load.Images.Select(x=>x.Resource).ToArray(),load.Reused,load.Pixels,load.Shows,load.Refused,load.Ruby,load.RubyRefused,
                        directAdded=load.DirectAdded.Length,load.DirectAssignments,load.DirectNonLiteral,load.CallTableQueries,load.LiteralWriteScriptsIndexed,load.LiteralWriteInstructionsIndexed,load.LiteralWritesIndexed,
                        admissionMs=load.AdmissionMilliseconds,closureMs=load.ClosureMilliseconds,fontNodeMs=load.FontNodeMilliseconds,textMs=load.TextMilliseconds,
                        directMs=load.DirectMilliseconds,imageMs=load.ImageMilliseconds,preparedMs=load.Milliseconds,beforeCallbackMs=load.BeforeCallbackMilliseconds,
                        preloadMs=load.PreloadMilliseconds,musicMs=load.MusicMilliseconds,outerVmFrameMs=(double?)null});
                    foreach(var t in new[]{load.AdmissionMilliseconds,load.ClosureMilliseconds,load.FontNodeMilliseconds,load.TextMilliseconds,load.DirectMilliseconds,load.ImageMilliseconds,load.Milliseconds,load.BeforeCallbackMilliseconds,load.PreloadMilliseconds,load.MusicMilliseconds})
                        Check(double.IsFinite(t)&&t>=0,"finite numeric elapsed scope");
                    Check(load.BeforeCallbackMilliseconds>=load.Milliseconds,"overlapping before-callback scope includes inner interval");
                }};
            Sys4CanonicalRuntimeFiles.Load(Path.Combine(root,"Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32")).Configure(host);
            client=Sys4CanonicalBootstrapClient.Prepare(vfs,host,Sys4CanonicalBootstrapClient.Profile.FirstBattle,250000,10);
            setupMs=setup.Elapsed.TotalMilliseconds;sound=client.Sound;
            Check(sound!=null&&client.RegisteredSources!=null&&client.Prepared.Adv!=null&&client.Prepared.Fonts!=null,"guarded same-owner FirstBattle setup");
            var tick=Stopwatch.StartNew();var result=client.Game.Tick(Sys4InputSnapshot.AvailableIdle);trace=result.Trace;
            var frame=client.Game.PresentCanonicalFrame();tickMs=tick.Elapsed.TotalMilliseconds;
            Check(result.Status==GameTickStatus.Advanced&&trace.ActiveScriptId==17731&&trace.StopByteOffset==652&&trace.StopOpcode==0x21c,"one actual LOGO wait boundary");
            Check(frame.HasValue&&publications==1&&client.Game.NativeInputOrdinal==1&&client.Game.CanonicalContinuationCount==0,"one complete native publication/input with no extra passes");
            var vm=client.Prepared.Core.Vm;Check(ReferenceEquals(vm,client.Game.ActiveVm),"same canonical GameSession VM");
            var rng=vm.RandomState;var randomCount=vm.RandomModuloCount;var journal=client.Journal.Count;var virtualTime=vm.TimerState.VirtualTimeMilliseconds;
            boundaryNode=client.Prepared.Fonts!.Session.CurrentNode;var callbacksBefore=callbackCount;
            for(caseNumber=1;caseNumber<=2;caseNumber++)
            {
                var outer=Stopwatch.StartNew();var admitted=client.Prepared.Adv!.PrepareScenario(ObservedScenario);durations.Add(outer.Elapsed.TotalMilliseconds);
                Check(admitted?.NumericId==ObservedScenario,"scenario admitted under existing event and registered-source guards");
                Check(callbackCount==callbacksBefore+caseNumber,"one preload/music/external observer chain per direct load");
                Check(client.Game.NativeInputOrdinal==1&&publications==1&&client.Game.CanonicalContinuationCount==0,"preparation adds no input/update/presentation");
                Check(vm.RandomState==rng&&vm.RandomModuloCount==randomCount&&vm.TimerState.VirtualTimeMilliseconds==virtualTime&&client.Journal.Count==journal,"preparation does not advance RNG or recorded VM clock");
                Check(client.Prepared.Fonts.Session.CurrentNode==boundaryNode,"cold font boundary node remains selected");
            }
            functional=true;
        }
        catch(Exception failure){setupFailure=failure;}
        finally
        {
            if(client!=null)
            {
                try{client.Dispose();}
                catch(Exception failure){cleanupFailure=failure;}
                finally
                {
                    try
                    {
                        activeGameAfterDisposeAttempt=client.Game.HasCanonicalSession;retired=!activeGameAfterDisposeAttempt.Value;
                        if(sound!=null){streamsRetired=sound.Streams.RetirementCompleted;poolRetired=sound.Workers.RetirementCompleted;bankRetired=!sound.Bank.WorkerAlive&&sound.Bank.Device408==IntPtr.Zero;soundRetired=streamsRetired.Value&&poolRetired.Value&&bankRetired.Value;}
                    }
                    catch(Exception observationFailure){cleanupFailure=cleanupFailure==null?observationFailure:new AggregateException(cleanupFailure,observationFailure);}
                }
            }
        }
        var frameFailure=tickMs.HasValue&&tickMs.Value>=33;var success=functional&&retired&&soundRetired&&setupFailure==null&&cleanupFailure==null;
        File.WriteAllText(Path.Combine(output,"scenario-preparation612.json"),JsonSerializer.Serialize(new{status=frameFailure?"FAIL_RAW_FRAME":success?"PASS_SCOPED_DIAGNOSTIC":"FAIL",
            functional,preparationAndRetirementVerified=success,checks,retired,soundRetired,activeGameAfterDisposeAttempt,streamsRetired,poolRetired,bankRetired,publications,boundaryNode,setupMs,gameSessionUpdateAndPresentMs=tickMs,frameFailure=tickMs.HasValue?(bool?)frameFailure:null,
            frameScope="One native GameSession Tick plus PresentCanonicalFrame; excludes Unity/OnGUI/full-display overhead, cannot close performance gate",
            terminal=trace==null?null:new{trace.ActiveScriptId,trace.StopByteOffset,trace.StopOpcode},directCallMilliseconds=durations,rows,
            failure=setupFailure?.ToString(),cleanupFailure=cleanupFailure?.ToString(),
            scope="Guarded diagnostic-muted same-owner real scenario11543 preparation twice after first LOGO, no additional VM execution/input/display/content output. Cold font/globals/direct-bank context differs from authentic11543phase; stages do not reproduce or attribute599stall by themselves. No native/Unity/save/frame acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        if(setupFailure!=null&&cleanupFailure!=null)throw new AggregateException(setupFailure,cleanupFailure);
        if(setupFailure!=null)throw setupFailure;if(cleanupFailure!=null)throw cleanupFailure;
        if(!success)throw new InvalidOperationException("612 graph/Sound retirement was not verified; retained result describes the boundary.");
        if(frameFailure)throw new InvalidOperationException($"612 focused preparation functional; raw first LOGO GameSession Tick+Present failed33ms gate at {tickMs:R}ms; failed sample retained.");
        Console.WriteLine($"PASS {checks} scoped scenario-preparation checks; no performance/native acceptance");
    }
}
