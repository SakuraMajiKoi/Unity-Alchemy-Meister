using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEditor;
using UnityEngine;

namespace Kamidori.Editor
{
public static class CanonicalViewObservation573Probe
{
    private sealed class Vfs : IReadOnlyVfs
    {
        public VfsEntry ResolveNumeric(int id)=>throw new Exception("No fixture asset IO");
        public VfsEntry Resolve(string id)=>throw new Exception("No fixture asset IO");
        public bool TryResolve(string id,out VfsEntry entry){entry=null;return false;}
        public byte[] ReadAllBytes(string id)=>throw new Exception("No fixture asset IO");
    }
    private sealed class Owner : ICanonicalGameSessionOwner
    {
        public IReadOnlyVfs Vfs{get;}public Sys4Vm Vm{get;}
        internal Sys4CanonicalUnityPresenter Presenter;internal int Frames,Retired;
        internal Owner(IReadOnlyVfs vfs,Sys4Vm vm){Vfs=vfs;Vm=vm;}
        public void ApplyInput(Sys4InputSnapshot value)=>Vm.InputState.ApplyHostSnapshot(value);
        public Sys4VmTrace StepFrame(int budget)=>Vm.StepFrame(budget);
        public Sys4CanonicalFrameHost.GatedResult? PresentFrame(){Frames++;Presenter.BeforePresent();Presenter.Presented(0,0);return null;}
        public void Dispose(){Retired++;}
    }
    [Serializable] private sealed class Row {public int phase,attempt,completed;public bool failed,hasTick,retired;public double milliseconds,vmMs,frameMs;}
    [Serializable] private sealed class Result
    {
        public string status="PASS",failure="",scope="573 actual Unity Update numeric VM/view diagnostic observation: one callback per entered Update including budget refusal, release inside stopped callback, expected capture failure and expected observer failure. No native graph/assets/clock/audio/bootstrap/player/OnGUI/native or gameplay-performance acceptance. Observer time is diagnostic work after recorded production body; raw existing failed frame gates remain unchanged.";
        public int checks,phases,expectedEngineExceptions=3;public List<Row> rows=new();
    }
    private static Result result;private static string output;private static Stopwatch elapsed;
    private static GameObject instance;private static Sys4CanonicalUnityView view;private static GameSession game;
    private static Sys4CanonicalUnityPresenter presenter;private static Owner owner;
    private static int phase,quiet,captures,stops,observations;private static bool badTiming;
    public static void Run()
    {
        try
        {
            result=new Result();var args=Environment.GetCommandLineArgs();var at=Array.IndexOf(args,"-canonicalView573Artifacts");
            if(at<0||at+1>=args.Length)throw new InvalidOperationException("Owned artifact path required");
            output=Path.GetFullPath(args[at+1]);var root=Directory.GetParent(Application.dataPath).Parent.FullName;
            if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Output outside workspace");
            phase=0;elapsed=Stopwatch.StartNew();Prepare();EditorApplication.update+=Poll;EditorApplication.QueuePlayerLoopUpdate();
        }
        catch(Exception e){Fail(e);}
    }
    private static void Check(bool yes,string name){result.checks++;if(!yes)throw new InvalidOperationException("ViewObservation573: "+name);}
    private static void Prepare()
    {
        var bytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);bytes[0x20]=0x1c;
        var script=new Sys4Script(Sys4Header.Parse(bytes),new[]{new Sys4Instruction(60,0x55,"first",new[]{new Sys4Argument(3,77),new Sys4Argument(0,10)}),new Sys4Instruction(80,0x50,"second",new[]{new Sys4Argument(3,77),new Sys4Argument(3,77),new Sys4Argument(0,32)}),new Sys4Instruction(108,2,"return",Array.Empty<Sys4Argument>())},112);
        var vm=new Sys4Vm();vm.StartRootScript(script,"OWNED_OBSERVER573.BIN");var vfs=new Vfs();
        game=new GameSession(vfs,1){InstructionLimitPerFrame=1,FrameLimit=phase==1?1:10};owner=new Owner(vfs,vm);
        presenter=new Sys4CanonicalUnityPresenter(2,3,raw=>{for(var i=0;i<raw.Length;i++)raw[i]=42;});owner.Presenter=presenter;game.AttachCanonicalOwner(owner);
        captures=stops=observations=quiet=0;badTiming=false;
        instance=new GameObject("Owned view observation573 fixture"){hideFlags=HideFlags.HideAndDontSave};
        view=instance.AddComponent<Sys4CanonicalUnityView>();view.enabled=false;view.runInEditMode=true;
        view.Attach(game,presenter,()=>{
            captures++;if(phase==3||phase==5)throw new InvalidOperationException("EXPECTED owned capture failure573");
            return new Sys4InputSnapshot(true,false,false,false,31,47);
        },_=>{stops++;if(phase==2)view.Release();},v=>{
            observations++;badTiming|=v.UpdateAttempts!=observations||v.LastUpdateMilliseconds<0||v.LastVmMilliseconds<0||v.LastFrameMilliseconds<0||v.LastVmMilliseconds+v.LastFrameMilliseconds>v.LastUpdateMilliseconds+0.001;
            result.rows.Add(new Row{phase=phase,attempt=v.UpdateAttempts,completed=v.HostUpdates,failed=v.LastUpdateFailed,hasTick=v.LastTick.HasValue,retired=!game.HasCanonicalSession,milliseconds=v.LastUpdateMilliseconds,vmMs=v.LastVmMilliseconds,frameMs=v.LastFrameMilliseconds});
            if(phase==4||phase==5)throw new InvalidOperationException("EXPECTED owned observation failure573");
        });view.enabled=true;
    }
    private static void Poll()
    {
        try
        {
            if(elapsed.Elapsed.TotalSeconds>30)throw new TimeoutException("Owned numeric observation fixture deadline");
            if(view.IsRunning){EditorApplication.QueuePlayerLoopUpdate();return;}
            if(++quiet<3){EditorApplication.QueuePlayerLoopUpdate();return;}
            var attempts=phase==1?2:phase>=3?1:3;
            Check(view.UpdateAttempts==attempts&&observations==attempts&&!badTiming,"one ordered observer per entered Update, including stopped/refused/failed attempts");
            Check(captures==1,"budget chunks and inert stopped view do not resample input");
            if(phase==0||phase==2)
            {
                Check(view.HostUpdates==3&&stops==1&&view.LastTick.Value.Status==GameTickStatus.Terminal&&!view.LastUpdateFailed,"normal root completion and terminal metadata");
                Check(owner.Frames==1&&owner.Vm.TryGetGlobalInteger(77,out var n)&&n==42,"one complete publication after immediate continuations");
                if(phase==2)Check(!game.HasCanonicalSession&&owner.Retired==1&&result.rows[result.rows.Count-1].retired,"release inside stopped callback cannot suppress final observation");
            }
            else if(phase==1)
            {
                Check(view.LastTick.Value.Status==GameTickStatus.FrameLimitReached&&stops==1&&!view.LastUpdateFailed,"pass refusal observed as current tick");
                Check(owner.Frames==0&&game.RecordedInputs.Count==1,"refusal cannot publish partial/stale state or add inputs");
            }
            else if(phase==3||phase==5)
            {
                Check(view.LastUpdateFailed&&!view.LastTick.HasValue&&view.HostUpdates==0&&stops==0,"capture failure has no stale/fictional tick and stops view");
                Check(owner.Frames==0&&game.RecordedInputs.Count==0,"capture fault precedes VM/input/frame work");
            }
            else
            {
                Check(view.LastUpdateFailed&&view.LastTick.HasValue&&view.HostUpdates==1&&stops==0,"observer fault stops view and preserves actual current tick");
                Check(owner.Frames==0&&game.RecordedInputs.Count==1,"observer fault after first budget chunk cannot publish partial work");
            }
            Check(result.rows[result.rows.Count-1].attempt==attempts,"last entered Update retained even while stopped");
            view.Release();Check(owner.Retired==1&&!game.HasCanonicalSession&&presenter.CurrentFrame==null,"normal joined teardown after all cases");
            UnityEngine.Object.DestroyImmediate(instance);instance=null;Check(owner.Retired==1,"Unity destruction cannot double-retire owner");
            result.phases++;if(++phase<6){Prepare();EditorApplication.QueuePlayerLoopUpdate();return;}Finish();
        }
        catch(Exception e){Fail(e);}
    }
    private static void Fail(Exception e){if(result==null)result=new Result();result.status="FAIL";result.failure=e.ToString();UnityEngine.Debug.LogException(e);Finish();}
    private static void Finish()
    {
        EditorApplication.update-=Poll;
        try{if(instance!=null){view.Release();UnityEngine.Object.DestroyImmediate(instance);instance=null;}}
        catch(Exception e){result.status="FAIL";result.failure+=Environment.NewLine+e;UnityEngine.Debug.LogException(e);}
        if(!string.IsNullOrEmpty(output))File.WriteAllText(Path.Combine(output,"canonical-view-observation573.json"),JsonUtility.ToJson(result,true));
        EditorApplication.Exit(result.status=="PASS"?0:1);
    }
}
}
