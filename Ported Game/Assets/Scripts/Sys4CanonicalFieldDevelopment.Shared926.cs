#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.IO;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;
namespace Kamidori.Runtime
{
internal static partial class Sys4CanonicalFieldDevelopment
{
    private static bool sharedTitle926Requested;
    private static CanonicalSharedMenu926? sharedTitle926;
    private static void ObserveSharedTitle926(Sys4CanonicalUnityView view,Sys4VmTrace trace)
    {
        sharedTitle926??=new CanonicalSharedMenu926(client,snapshot=>staged=snapshot,()=>prepared.Presenter.Publication.PublishedFrames);
        sharedTitle926.Observe(trace);
        if(!sharedTitle926.Completed)return;
        Capture("shared-title926-menu");
        WriteEvents("shared-title927-options.txt",sharedTitle926.OptionEvents927);
        using(var file=new StreamWriter(new FileStream(Path.Combine(reportDirectory,"shared-title926-result.txt"),FileMode.CreateNew)))
            file.Write("schema=1\nsharedC="+sharedTitle926.StoredC+"\nsharedD="+sharedTitle926.StoredD+"\nsharedE="+sharedTitle926.StoredE+"\nsharedMask="+sharedTitle926.StoredMask+"\ncurrentMask="+sharedTitle926.CallerMask+"\nappliedE="+sharedTitle926.ExpectedE+"\nsource=GAMESTART.BIN\nbyte=3124\nmenuOnly=True\nsharedPreserved=True\nstateWritesByProbe=False\nsceneEntered=False\nguarded=True\n");
        frameJournal?.Dispose();frameJournal=null;view.enabled=false;
        var sound=client.Sound??throw new InvalidOperationException("Shared926 missing canonical Sound owner.");
        client.Dispose();
        if(client.Game.HasCanonicalSession||!sound.Retired729)throw new InvalidOperationException("Shared926 menu owner retirement incomplete.");
        UnityEngine.Debug.Log("CANONICAL_SHARED927_OPTIONS operations="+sharedTitle926.OptionEvents927.Count+" masksRestored=True normalInput=True freshPublication=True guarded=True");
        UnityEngine.Debug.Log("CANONICAL_SHARED926_COMPLETE source=GAMESTART.BIN byte=3124 sharedC="+sharedTitle926.StoredC+" sharedD="+sharedTitle926.StoredD+" sharedE="+sharedTitle926.StoredE+" sharedMask="+sharedTitle926.StoredMask+" currentMask="+sharedTitle926.CallerMask+" appliedE="+sharedTitle926.ExpectedE+" sharedPreserved=True sameCanonicalOwner=True sessionRetired=True soundRetired=True sceneEntered=False guarded=True");
    }
}
}
#endif
