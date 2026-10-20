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
public static class CanonicalRetirement580Probe
{
    private sealed class Vfs:IReadOnlyVfs
    {
        public VfsEntry ResolveNumeric(int id)=>throw new Exception("No fixture asset IO");
        public VfsEntry Resolve(string id)=>throw new Exception("No fixture asset IO");
        public bool TryResolve(string id,out VfsEntry entry){entry=null;return false;}
        public byte[] ReadAllBytes(string id)=>throw new Exception("No fixture asset IO");
    }
    private sealed class Owner:ICanonicalGameSessionOwner
    {
        public IReadOnlyVfs Vfs{get;}public Sys4Vm Vm{get;}
        internal int Frames,Retired;
        internal Owner(IReadOnlyVfs vfs,Sys4Vm vm){Vfs=vfs;Vm=vm;}
        public void ApplyInput(Sys4InputSnapshot input){Check(gated,"native input only under canonical authority");Vm.InputState.ApplyHostSnapshot(input);}
        public Sys4VmTrace StepFrame(int budget)=>Vm.StepFrame(budget);
        public Sys4CanonicalFrameHost.GatedResult? PresentFrame(){Check(gated,"publication only under canonical authority");Frames++;presenter.BeforePresent();presenter.Presented(0,0);return null;}
        public void Dispose(){Retired++;order.Add("native");if(phase==6)throw new InvalidOperationException("EXPECTED owned native retirement failure580");}
    }
    private sealed class Client:IDisposable
    {
        public void Dispose(){clients++;order.Add("client");Check(owner.Retired==1&&!game.HasCanonicalSession&&presenter.CurrentFrame==null,"client follows native and presenter retirement");if(phase==3)throw new InvalidOperationException("EXPECTED owned client retirement failure574");}
    }
    [Serializable] private sealed class Result
    {
        public string status="PASS",failure="",scope="580actual Unity numeric native-retirement failure/destroy fixture plus574six-phase regression; no production frontend selection, shared bootstrap native graph, assets, audio/window, physical input, OnGUI, timing or native acceptance.";
        public int checks,phases,updates,inputs,publications,nativeFailureRetirementAttempts;public List<string> expectedFailures=new();
    }
    private static Result result;private static string output;private static Stopwatch elapsed;
    private static GameObject instance;private static Sys4CanonicalUnityActivation activation;
    private static Sys4CanonicalUnityPresenter presenter;private static GameSession game;private static Owner owner;
    private static int phase,captures,clients,borrowed,resumes,prepares,suspends;private static bool gated;
    private static List<string> order;
    public static void Run()
    {
        try
        {
            result=new Result();var args=Environment.GetCommandLineArgs();var at=Array.IndexOf(args,"-canonicalRetirement580Artifacts");
            if(at<0||at+1>=args.Length)throw new InvalidOperationException("Owned artifact path required");
            output=Path.GetFullPath(args[at+1]);var root=Directory.GetParent(Application.dataPath).Parent.FullName;
            if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Output outside workspace");
            phase=0;elapsed=Stopwatch.StartNew();Prepare();EditorApplication.update+=Poll;EditorApplication.QueuePlayerLoopUpdate();
        }
        catch(Exception e){Fail(e);}
    }
    private static void Check(bool yes,string name){result.checks++;if(!yes)throw new InvalidOperationException("Activation574: "+name);}
    private static void Expected(Action action,string text)
    {
        try{action();throw new Exception("Missing expected failure: "+text);}
        catch(InvalidOperationException e){Check(e.ToString().Contains(text),"expected failure preserved: "+text);result.expectedFailures.Add(e.ToString());}
    }
    private static Sys4CanonicalUnityActivation.Prepared Build()
    {
        prepares++;Check(gated&&activation.HoldsFrontendAuthority,"legacy gate precedes preparation");
        if(phase==2)throw new InvalidOperationException("EXPECTED owned preparation failure574");
        var bytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);bytes[0x20]=0x1c;
        var script=new Sys4Script(Sys4Header.Parse(bytes),new[]{new Sys4Instruction(60,0x55,"first",new[]{new Sys4Argument(3,77),new Sys4Argument(0,10)}),new Sys4Instruction(80,0x50,"second",new[]{new Sys4Argument(3,77),new Sys4Argument(3,77),new Sys4Argument(0,32)}),new Sys4Instruction(108,2,"return",Array.Empty<Sys4Argument>())},112);
        var vm=new Sys4Vm();vm.StartRootScript(script,"OWNED_ACTIVATION574.BIN");var vfs=new Vfs();game=new GameSession(vfs,1){InstructionLimitPerFrame=1,FrameLimit=10};
        owner=new Owner(vfs,vm);game.AttachCanonicalOwner(owner);presenter=new Sys4CanonicalUnityPresenter(2,3,raw=>{for(var i=0;i<raw.Length;i++)raw[i]=42;});
        return new Sys4CanonicalUnityActivation.Prepared(game,presenter,new Client(),()=>{captures++;Check(gated,"capture only under canonical authority");return Sys4InputSnapshot.AvailableIdle;},()=>{
            borrowed++;order.Add("borrowed");Check(clients==1&&owner.Retired==1&&presenter.CurrentFrame==null,"borrowed dependencies outlive native/Sound/presentation");
            if(phase==4)throw new InvalidOperationException("EXPECTED owned borrowed retirement failure574");
        },_=>Check(gated&&activation.HoldsFrontendAuthority,"terminal view does not automatically restore legacy authority"));
    }
    private static void Prepare()
    {
        captures=clients=borrowed=resumes=prepares=suspends=0;gated=false;order=new List<string>();
        instance=new GameObject("Owned activation574 fixture"){hideFlags=HideFlags.HideAndDontSave};activation=instance.AddComponent<Sys4CanonicalUnityActivation>();activation.runInEditMode=true;
        Action init=()=>activation.Initialize(()=>{suspends++;gated=true;order.Add("suspend");if(phase==5)throw new InvalidOperationException("EXPECTED owned suspension failure574");},Build,()=>{resumes++;order.Add("resume");Check(borrowed==1&&gated,"legacy authority restored only after dependency release");gated=false;});
        if(phase==2||phase==5)
        {
            Expected(init,phase==2?"EXPECTED owned preparation failure574":"EXPECTED owned suspension failure574");
            Check(activation.HoldsFrontendAuthority&&activation.Failure!=null&&gated&&resumes==0&&borrowed==0,"setup failure retains authority without fallback");
            Expected(()=>activation.Dispose(),"previously failed");
            Check(prepares==(phase==2?1:0)&&suspends==1,"failed setup never reenters factory or authority acquisition");
        }
        else
        {
            init();activation.View.runInEditMode=true;
            Check(activation.HoldsFrontendAuthority&&gated&&prepares==1&&suspends==1,"single prepared canonical authority");
            Expected(init,"one-shot");Check(prepares==1&&suspends==1,"second activation cannot start another owner");
        }
    }
    private static void Poll()
    {
        try
        {
            if(elapsed.Elapsed.TotalSeconds>30)throw new TimeoutException("Owned activation fixture deadline");
            if(phase==0||phase==3||phase==4||phase==6)
            {
                if(activation.View.IsRunning){EditorApplication.QueuePlayerLoopUpdate();return;}
                Check(activation.View.HostUpdates==3&&captures==1&&game.RecordedInputs.Count==1&&owner.Frames==1,"one input and complete publication across actual Update continuations");
                result.updates+=activation.View.HostUpdates;result.inputs+=game.RecordedInputs.Count;result.publications+=owner.Frames;
                if(phase==0)
                {
                    activation.Dispose();activation.Dispose();Check(!activation.HoldsFrontendAuthority&&!gated&&clients==1&&borrowed==1&&resumes==1,"normal teardown single and idempotent");
                    Check(activation.View.RetirementCompleted&&activation.View.RetirementFailure==null,"normal view retirement proved");
                    Check(string.Join(",",order)=="suspend,native,client,borrowed,resume","complete retirement ordering");
                }
                else
                {
                    Expected(()=>activation.Dispose(),phase==6?"EXPECTED owned native retirement failure580":phase==3?"EXPECTED owned client retirement failure574":"EXPECTED owned borrowed retirement failure574");
                    Check(activation.HoldsFrontendAuthority&&gated&&resumes==0&&clients==(phase==6?0:1)&&borrowed==(phase==4?1:0),"retirement failure retains authority and later dependencies");
                    if(phase==6)
                    {
                        Check(owner.Retired==1&&game.HasCanonicalSession&&presenter.CurrentFrame!=null,"native failure retains graph and presenter before destruction");
                        Check(ReferenceEquals(activation.Failure,activation.View.RetirementFailure)&&!activation.View.RetirementCompleted,"view retains exact original failure and incomplete retirement");
                        Expected(()=>activation.View.Release(),"previously failed");
                        Check(owner.Retired==1,"explicit repeated view release cannot retry owner");
                        Expected(()=>activation.View.Attach(game,presenter,()=>Sys4InputSnapshot.AvailableIdle,_=>{}),"retirement has already started");
                    }
                    Expected(()=>activation.Dispose(),"previously failed");
                }
            }
            else if(phase==1)
            {
                // Destruction may follow one or more editor-scheduled updates;
                // the invariant is retirement, not a guessed zero-update count.
                Check(activation.HoldsFrontendAuthority&&gated,"destroy path begins under canonical authority");
            }
            UnityEngine.Object.DestroyImmediate(instance);instance=null;
            if(phase==0||phase==1)Check(owner.Retired==1&&clients==1&&borrowed==1&&resumes==1&&!gated,"destroy joins owners once before releasing authority");
            else Check(gated&&resumes==0,"destroy cannot retry failure or fall back");
            if(phase==6){result.nativeFailureRetirementAttempts=owner.Retired;Check(owner.Retired==1&&game.HasCanonicalSession&&clients==0&&borrowed==0,"destroy must not retry failed native retirement or release downstream resources");}
            result.phases++;if(++phase<7){Prepare();EditorApplication.QueuePlayerLoopUpdate();return;}Finish();
        }
        catch(Exception e){Fail(e);}
    }
    private static void Fail(Exception e){if(result==null)result=new Result();result.status="FAIL";result.failure+=e.ToString();UnityEngine.Debug.LogException(e);Finish();}
    private static void Finish()
    {
        EditorApplication.update-=Poll;
        try{if(instance!=null){UnityEngine.Object.DestroyImmediate(instance);instance=null;}}catch(Exception e){result.status="FAIL";result.failure+=Environment.NewLine+e;UnityEngine.Debug.LogException(e);}
        if(!string.IsNullOrEmpty(output))File.WriteAllText(Path.Combine(output,"canonical-retirement580.json"),JsonUtility.ToJson(result,true));
        EditorApplication.Exit(result.status=="PASS"?0:1);
    }
}
}
