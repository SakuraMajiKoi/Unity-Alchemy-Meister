using System;
using System.IO;
using System.Diagnostics;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEditor;
using UnityEngine;

namespace Kamidori.Editor
{
public static class CanonicalViewUnity559Probe
{
    private sealed class Vfs : IReadOnlyVfs
    {
        public VfsEntry ResolveNumeric(int id)=>throw new Exception("Unexpected fixture resource");
        public VfsEntry Resolve(string id)=>throw new Exception("Unexpected fixture resource");
        public bool TryResolve(string id,out VfsEntry entry){entry=null;return false;}
        public byte[] ReadAllBytes(string id)=>throw new Exception("Unexpected fixture resource");
    }
    private sealed class Owner : ICanonicalGameSessionOwner
    {
        public IReadOnlyVfs Vfs{get;} public Sys4Vm Vm{get;}
        private readonly Sys4CanonicalHostInput pointer;
        internal Sys4CanonicalUnityPresenter Presenter;internal int Frames,Retired;
        internal Owner(IReadOnlyVfs vfs,Sys4Vm vm){Vfs=vfs;Vm=vm;pointer=new Sys4CanonicalHostInput(vm);}
        public void ApplyInput(Sys4InputSnapshot input)=>pointer.ApplySnapshot(input);
        public Sys4VmTrace StepFrame(int budget)=>Vm.StepFrame(budget);
        public Sys4CanonicalFrameHost.GatedResult? PresentFrame(){Frames++;Presenter.BeforePresent();Presenter.Presented(0,0);return null;}
        public void Dispose(){Retired++;}
    }
    [Serializable] private sealed class Result
    {
        public string status="PASS",failure="",unity=Application.unityVersion;
        public int checks,completedUpdates,budgetUpdates;
        public bool actualEngineUpdate=true,physicalInput=false,productionActivated=false;
        public string scope="Unity engine invokes the actual view Update via runInEditMode/queued player loop (not reflection/SendMessage). Numeric VM/GameSession input, frame delegation, terminal/budget stop and owned teardown; real Unity texture, supplied frame owner. No OnGUI/display capture, canonical bootstrap, physical input/audio, native cadence or player acceptance.";
    }
    private static Result result;private static string output;private static Stopwatch elapsed;
    private static GameObject instance;private static Sys4CanonicalUnityView view;private static GameSession game;
    private static Sys4CanonicalUnityPresenter presenter;private static Owner owner;private static int phase,quiet,captures,stops,clockSamples;
    public static void Run()
    {
        try
        {
            result=new Result();var args=Environment.GetCommandLineArgs();var at=Array.IndexOf(args,"-canonicalView559Artifacts");
            if(at<0||at+1>=args.Length)throw new InvalidOperationException("Owned artifact path required");
            output=Path.GetFullPath(args[at+1]);var root=Directory.GetParent(Application.dataPath).Parent.FullName;
            if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Output outside workspace");
            phase=0;elapsed=Stopwatch.StartNew();Prepare(false);EditorApplication.update+=Poll;EditorApplication.QueuePlayerLoopUpdate();
        }
        catch(Exception e){Fail(e);}
    }
    private static void Check(bool yes,string name){result.checks++;if(!yes)throw new InvalidOperationException("UnityView559: "+name);}
    private static void Prepare(bool budget)
    {
        var bytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);bytes[0x20]=0x1c;
        var script=new Sys4Script(Sys4Header.Parse(bytes),new[]{new Sys4Instruction(60,0x55,"numeric",new[]{new Sys4Argument(3,77),new Sys4Argument(0,10)}),new Sys4Instruction(80,0x50,"complete",new[]{new Sys4Argument(3,77),new Sys4Argument(3,77),new Sys4Argument(0,32)}),new Sys4Instruction(108,2,"end",Array.Empty<Sys4Argument>())},112);
        var vm=new Sys4Vm();vm.StartRootScript(script,"NUMERIC559.BIN");var vfs=new Vfs();
        game=new GameSession(vfs,1){InstructionLimitPerFrame=1,FrameLimit=budget?1:10};clockSamples=0;
        var clock=WorkspaceHostClockJournal.Record(0,0,()=>{clockSamples++;return (uint)clockSamples;},_=>throw new Exception("Unexpected fixture sleep"));vm.TimerState.AttachNativeClock(clock.Clock.Bind(()=>game.NativeInputOrdinal));owner=new Owner(vfs,vm);
        presenter=new Sys4CanonicalUnityPresenter(2,3,raw=>{for(var i=0;i<raw.Length;i+=4){raw[i]=42;raw[i+1]=64;raw[i+2]=128;raw[i+3]=255;}});owner.Presenter=presenter;
        game.AttachCanonicalOwner(owner);captures=stops=quiet=0;
        instance=new GameObject("Owned canonical Unity view559 fixture"){hideFlags=HideFlags.HideAndDontSave};
        view=instance.AddComponent<Sys4CanonicalUnityView>();view.enabled=false;view.runInEditMode=true;
        view.Attach(game,presenter,()=>{captures++;return new Sys4InputSnapshot(true,false,false,false,31,47,uint.MaxValue,uint.MaxValue);},_=>stops++);view.enabled=true;
    }
    private static void Poll()
    {
        try
        {
            if(elapsed.Elapsed.TotalSeconds>30)throw new TimeoutException("Owned Unity view559 player-loop fixture did not complete");
            if(view.IsRunning){EditorApplication.QueuePlayerLoopUpdate();return;}
            if(++quiet<3){EditorApplication.QueuePlayerLoopUpdate();return;}
            Check(view.HostUpdates==(phase==0?3:2)&&captures==1&&stops==1,"engine Update ticks exactly twice and stopped view stays inert");
            Check(game.ActiveVm.TryGetGlobalInteger(77,out var value)&&value==(phase==0?42:10),"same adopted VM executes budgeted numeric work");
            Check(game.ActiveVm.InputState.HeldActionMask==0&&game.ActiveVm.InputState.TriggeredActionMask==0&&game.ActiveVm.InputState.CursorX==31,"canonical pointer bridge excludes legacy action stream");
            if(phase==0)
            {
                Check(view.LastTick.Value.Status==GameTickStatus.Terminal&&game.RecordedInputs.Count==1&&game.NativeInputOrdinal==1,"root completion stops without legacy handoff or extra input");
                Check(owner.Frames==1&&presenter.Publication.PublishedFrames==1&&presenter.CurrentFrame!=null,"one complete frame after immediate budget continuations");
                result.completedUpdates=view.HostUpdates;
            }
            else
            {
                Check(view.LastTick.Value.Status==GameTickStatus.FrameLimitReached&&game.RecordedInputs.Count==1&&game.NativeInputOrdinal==1,"host budget refusal records no extra VM input");
                Check(owner.Frames==0&&presenter.Publication.PublishedFrames==0,"incomplete work and budget refusal cannot publish partial/stale pass");
                result.budgetUpdates=view.HostUpdates;
            }
            Check(clockSamples==2,"one native manager observation across budget chunks or budget refusal");
            view.Release();Check(owner.Retired==1&&!game.HasCanonicalSession&&presenter.CurrentFrame==null,"explicit view release joins session and presentation ownership");
            UnityEngine.Object.DestroyImmediate(instance);instance=null;Check(owner.Retired==1,"Unity destruction does not retire twice");
            if(phase++==0){Prepare(true);EditorApplication.QueuePlayerLoopUpdate();return;}
            Finish();
        }
        catch(Exception e){Fail(e);}
    }
    private static void Fail(Exception e)
    {if(result==null)result=new Result();result.status="FAIL";result.failure=e.ToString();UnityEngine.Debug.LogException(e);Finish();}
    private static void Finish()
    {
        EditorApplication.update-=Poll;
        try{if(instance!=null){UnityEngine.Object.DestroyImmediate(instance);instance=null;}}
        catch(Exception e){result.status="FAIL";result.failure+=Environment.NewLine+e;UnityEngine.Debug.LogException(e);}
        if(!string.IsNullOrEmpty(output))File.WriteAllText(Path.Combine(output,"canonical-view-unity559.json"),JsonUtility.ToJson(result,true));
        EditorApplication.Exit(result.status=="PASS"?0:1);
    }
}
}
