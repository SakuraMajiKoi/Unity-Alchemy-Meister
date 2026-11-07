#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Globalization;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
// Existing guarded934 diagnostic only; absent from every user/shipping role.
// Emits numeric frame indices, never state payloads, source bytes or pixels.
internal static class Sys4CanonicalFrameCapture944Probe
{
    internal static bool Requested=>Sys4CanonicalLoadCostRequest934.Read(Environment.GetCommandLineArgs());
    internal static void Record(Sys4CanonicalRestoreClient832 client,string report,string stage,int expectedDays)
    {
        if(!Requested)throw new InvalidOperationException("944 requires the existing guarded934 role.");
        if(string.IsNullOrEmpty(report)||stage is not ("before" or "after"))throw new ArgumentException("944 requires an owned report and internal stage.");
        var vm=client.Session.Core.Vm;
        if(!vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out int days)||days!=expectedDays)
            throw new InvalidOperationException("944 current day witness differs from the ordinary route.");
        var frames=vm.CaptureQuiescentNativeFrames944();
        if(frames.Length==0||frames[frames.Length-1].CodeIndex!=-1)throw new InvalidOperationException("944 native cutoff code was not omitted.");
        bool refused=false;try{client.Game.ValidateNativeSavePolicy();}catch(InvalidOperationException){refused=true;}
        if(!refused)throw new InvalidOperationException("944 must not enable canonical saving.");
        using(var file=new StreamWriter(new FileStream(Path.Combine(report,"native-frames944-"+stage+".txt"),FileMode.CreateNew)))
        {
            file.WriteLine("schema=1\nstage="+stage+"\nday="+days+"\nframes="+frames.Length+"\ncutoff="+(frames.Length-1)+"\ncutoffCode=-1\nwriterRefused=True\ncompletePacket=False\nstateFileWritten=False\nguarded=True");
            for(int slot=0;slot<frames.Length;slot++)
            {
                var f=frames[slot];
                file.WriteLine("slot="+slot+" parent="+f.Parent+" source="+f.ScriptId+" block="+f.BlockIndex+" code="+f.CodeIndex+" returns="+string.Join(",",f.ReturnIndices.Select(v=>v.ToString(CultureInfo.InvariantCulture))));
            }
        }
        UnityEngine.Debug.Log("CANONICAL_CAPTURE944 stage="+stage+" frames="+frames.Length+" day="+days+" cutoff="+(frames.Length-1)+
            " cutoffCode=-1 currentCallsite=True writerRefused=True completePacket=False stateFileWritten=False guarded=True beforeReplacement="+(stage=="before")+" ordinaryUnityUpdate="+(stage=="after"));
    }
}
}
#endif
