#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
internal static partial class Sys4CanonicalFieldDevelopment
{
    private static Sys4NativeInitializationResult718 ContinueOwnedRestore832(Sys4NativeLoadBoundary737 boundary,
        Func<Sys4CanonicalSoundHost> createSound,Sys4CanonicalRuntimeFiles files)
    {
        boundary.RequireCallerUnchanged();
        using var owned=Sys4CanonicalRestoreClient832.Prepare(boundary.Preparation,boundary.Runtime788,boundary.CallerAudio,createSound,files,
            client.Catalog?.CreateInputs()??throw new InvalidOperationException("Actual Title catalogue inputs unavailable."),
            client.Prepared.Fonts?.Catalog.Capture794(64*1024*1024)??throw new InvalidOperationException("Actual Title catalogue unavailable."));
        var session=owned.Session;var vm=session.Core.Vm;var first=owned.First;
        string N(double value)=>value.ToString("R",System.Globalization.CultureInfo.InvariantCulture);
        string Capture(string name)
        {
            var pixels=session.RestoreFirstFrame828.ToArray();string hash;
            using(var sha=System.Security.Cryptography.SHA256.Create())hash=BitConverter.ToString(sha.ComputeHash(pixels)).Replace("-","").ToLowerInvariant();
            if(reportDirectory.Length!=0)
            {
                using var file=new System.IO.FileStream(System.IO.Path.Combine(reportDirectory,name),System.IO.FileMode.CreateNew);
                file.Write(pixels,0,pixels.Length);
            }
            return hash;
        }
        void Costs(string phase,System.Collections.Generic.IEnumerable<Sys4CanonicalRestoreProbe828.FrameSample> samples)
        {
            foreach(var s in samples)UnityEngine.Debug.Log("CANONICAL_RESTORE"+phase+"_COST poll="+s.Poll+" milliseconds="+N(s.Milliseconds)+
                " presents="+s.Presents+" autoDraw="+s.AutomaticDraw+" source="+s.Trace.ActiveScriptName+" opcode="+s.Trace.StopOpcode.ToString("X")+
                " byte="+s.Trace.StopByteOffset+" complete=True guarded=True adoption=False");
        }
        boundary.RequireCallerUnchanged();
        UnityEngine.Debug.Log("CANONICAL_RESTORE832_READY executed="+owned.SourceInstructions+" savedDay="+owned.ExpectedDays+
            " sameVm="+ReferenceEquals(owned.Game.ActiveVm,vm)+" allHostsOwned=True guarded=True adoption=False shippingLoad=False");
        string firstHash=Capture("restore828.rgba");
        UnityEngine.Debug.Log("CANONICAL_RESTORE828_FRAME presents="+session.RestoreNativePresents827+" polls="+first.Polls+" complete="+first.CompleteFrameCount+
            " source="+first.Trace.ActiveScriptName+" opcode="+first.Trace.StopOpcode.ToString("X")+" byte="+first.Trace.StopByteOffset+" sha256="+firstHash+
            " width="+Sys4CanonicalDeviceStack.Width+" height="+Sys4CanonicalDeviceStack.Height+" milliseconds="+N(first.Milliseconds)+" guarded=True adoption=False shippingLoad=False");
        Costs("828",first.CompleteFrames);
        var action=Sys4CanonicalRestoreAction829.AdvanceOneDay(session,first,owned.Game);boundary.RequireCallerUnchanged();
        string actionHash=Capture("restore829.rgba");
        UnityEngine.Debug.Log("CANONICAL_RESTORE829_ACTION before="+action.BeforeDays+" after="+action.AfterDays+" click="+action.ClickComplete+" settled="+action.Settled+
            " presents="+action.NewPresents+" hit="+action.HitEntry+" x="+action.Point[0]+" y="+action.Point[1]+" sha256="+actionHash+
            " source="+action.Trace.ActiveScriptName+" opcode="+action.Trace.StopOpcode.ToString("X")+" byte="+action.Trace.StopByteOffset+
            " milliseconds="+N(action.Milliseconds)+" completePasses="+action.CompleteFrameCount+" callerUnchanged=True guarded=True adoption=False shippingLoad=False");
        Costs("829",action.CompleteFrames);
        UnityEngine.Debug.Log("CANONICAL_RESTORE831_GAME inputOrdinals="+action.InputOrdinals831+" continuations="+action.Continuations831+
            " sameVm="+ReferenceEquals(owned.Game.ActiveVm,vm)+" gameBacked="+action.GameBacked831+" interactive="+owned.Game.CanonicalInteractiveLifetime+
            " callerUnchanged=True guarded=True adoption=False shippingLoad=False");
        var entry=owned.Entry;owned.Dispose();boundary.RequireCallerUnchanged();
        if(!owned.Lifetime.Complete||!owned.Sound.Retired729||owned.Game.HasCanonicalSession)
            throw new InvalidOperationException("Owned restored physical hosts did not retire through GameSession.");
        UnityEngine.Debug.Log("CANONICAL_RESTORE832_RETIRED gameEnded=True soundRetired=True timingRetired=True stages="+
            string.Join(",",owned.Lifetime.Stages)+" guarded=True adoption=False shippingLoad=False");
        return entry;
    }
}
}
#endif
