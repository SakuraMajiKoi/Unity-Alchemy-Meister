using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Kamidori.Runtime;
using Kamidori.Scripting;
using UnityEditor;
using UnityEngine;

namespace Kamidori.Editor
{
public static class CanonicalClockUnity558Probe
{
    [Serializable] private sealed class Result
    {
        public string status="PASS",failure="",unity=Application.unityVersion;
        public int checks;
        public bool actualWorker=true,publicClockSample=true,synchronousSleepsInjected=true,productionActivated=false;
        public string scope="Unity Mono actual timing worker readiness, purpose-specific journal callbacks, binary replay/resume and joined retirement. Injected synchronous callback, no GPU/game route/native cadence/performance acceptance.";
    }
    public static void Run()
    {
        var result=new Result();var output="";Sys4NativeTimingHost host=null;
        try
        {
            var args=Environment.GetCommandLineArgs();var at=Array.IndexOf(args,"-liveClock558Artifacts");
            if(at<0||at+1>=args.Length)throw new InvalidOperationException("Owned artifact path required");
            output=Path.GetFullPath(args[at+1]);var root=Directory.GetParent(Application.dataPath).Parent.FullName;
            if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Output outside workspace");
            void Check(bool yes,string name){result.checks++;if(!yes)throw new InvalidOperationException("UnityClock558: "+name);}
            var calls=new List<int>();host=new Sys4NativeTimingHost(calls.Add);Check(host.Ready.Wait(3000),"worker ready at loading boundary");
            var record=host.Record(0,77);var bound=record.Clock.Bind(()=>0);
            bound.Sleep(Sys4ClockOperation.ModalSleep,0);bound.Sleep(Sys4ClockOperation.TimedBranchSleep,16);bound.Sleep(Sys4ClockOperation.CompletionTail,2);
            Check(calls.Count==3&&calls[0]==0&&calls[1]==16&&calls[2]==2&&host.ShortSleepCompleted(),"purpose-specific synchronous operations never occupy async worker");
            bound.Sleep(Sys4ClockOperation.ShortSleep,0);
            Check(SpinWait.SpinUntil(host.ShortSleepCompleted,3000)&&bound.ShortSleepCompleted(),"real async short request completes");
            Check(calls.Count==3&&bound.Time==77,"short worker separate and no fabricated clock advance");
            using(var bytes=new MemoryStream())
            {
                using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))record.Journal.Write(writer,0);
                bytes.Position=0;WorkspaceHostClockJournal fresh;using(var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true))fresh=WorkspaceHostClockJournal.Read(reader,0);
                var replay=fresh.Replay();var replayBound=replay.Bind(()=>0);var before=calls.Count;
                replayBound.Sleep(Sys4ClockOperation.ModalSleep,0);replayBound.Sleep(Sys4ClockOperation.TimedBranchSleep,16);replayBound.Sleep(Sys4ClockOperation.CompletionTail,2);replayBound.Sleep(Sys4ClockOperation.ShortSleep,0);
                Check(replayBound.ShortSleepCompleted(),"recorded short completion consumed");replay.RequireConsumed(0);
                Check(calls.Count==before&&replayBound.Time==77,"binary replay no host sleeps/time injection");
                var resume=replay.Resume(0,host.Sample,host.StartShortSleep,host.ShortSleepCompleted,host.SleepTail,host.SleepModal,host.SleepTimedBranch);
                resume.Bind(()=>0).Sleep(Sys4ClockOperation.TimedBranchSleep,49);
                Check(calls.Count==before+1&&calls[calls.Count-1]==49&&resume.Time==77,"resumed manager callback separate, pause excluded");
            }
            Check(host.RetireAsync().Wait(3000),"owned worker retired");
        }
        catch(Exception e){result.status="FAIL";result.failure=e.ToString();Debug.LogException(e);}
        finally
        {
            try{if(host!=null&&!host.RetireAsync().Wait(3000))throw new TimeoutException("Owned timing worker retirement");}
            catch(Exception e){result.status="FAIL";result.failure+=Environment.NewLine+e;Debug.LogException(e);}
            if(output.Length>0)File.WriteAllText(Path.Combine(output,"live-clock-unity558.json"),JsonUtility.ToJson(result,true));
            EditorApplication.Exit(result.status=="PASS"?0:1);
        }
    }
}
}
