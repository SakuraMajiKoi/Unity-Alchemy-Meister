#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
internal static class CanonicalWorkshopState675
{
    internal static void Finish(Sys4CanonicalBootstrapClient client,Sys4VmTrace trace,Sys4CanonicalUnityPresenter presenter,Sys4NativeDeviceInput device,string root,string slot,bool write,string report)
    {
        var vm=client.Prepared.Core.Vm;var timer=vm.TimerState;
        if(trace.ActiveScriptName!="STUDIO.BIN"||trace.StopOpcode!=0xC8||trace.StopByteOffset!=0x10C0||client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||vm.NativeHostCallbackActive||timer.HasYieldRequest||timer.NativeSleepPending||timer.NativeShortSleepPending||presenter.CurrentFrame==null)
            throw new InvalidOperationException("Workshop reconstruction lacks complete input/publication readiness.");
        var actual=vm.WorkshopOutcome675();
        actual.Add("profile",Sys4WorkshopRecipe675.Recipe+"/constructor="+client.ConstructorMilliseconds+"/accelerated-pass16");
        actual.Add("runtime",typeof(Sys4Vm).Assembly.ManifestModule.ModuleVersionId.ToString());
        actual.Add("mountedNamespaces",string.Join(",",client.RegisteredSources!.MountedNamespaces.OrderBy(x=>x)));
        actual.Add("stop",trace.ActiveScriptId+"/"+trace.StopByteOffset+"/"+trace.ResumeByteOffset+"/"+trace.ExternalScriptDepth+"/"+vm.CurrentCallDepth);
        actual.Add("sound",vm.AudioState.BgmSoundId+"/"+vm.AudioState.BgmLoopMode);
        actual.Add("inputReady",vm.NativeHostCallbackQueueCount+"/"+vm.NativeInputCallbacks!.PendingMask+"/"+vm.NativeInputSlot);
        using(var bytes=new MemoryStream()){using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))device.WriteWorkspaceState(writer);using var hash=SHA256.Create();actual.Add("deviceInput",BitConverter.ToString(hash.ComputeHash(bytes.ToArray())).Replace("-","").ToLowerInvariant());}
        foreach(var source in client.Inputs.Identities)actual["bootstrap/"+source.LogicalId]=source.Sha256;
        foreach(var source in client.Prepared.Closure.OrderBy(p=>p.Key))actual.Add("source/"+source.Key,client.Inputs.Scripts.Require(source.Value.Script).Identity.Sha256);
        var pixels=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];client.Prepared.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,pixels);
        using(var h=SHA256.Create())actual.Add("frame",BitConverter.ToString(h.ComputeHash(pixels)).Replace("-","").ToLowerInvariant());
        // Candidate remains under diagnostic ownership until all checks pass. No active owner is replaced.
        if(write)Sys4WorkshopRecipe675.Write(root,slot,actual);
        else
        {
            var expected=Sys4WorkshopRecipe675.Read(root,slot);var differences=Sys4WorkshopRecipe675.Differences(expected,actual);
            using(var evidence=new StreamWriter(new FileStream(Path.Combine(report,"workshop675-comparison.tsv"),FileMode.CreateNew)))
                foreach(var k in differences)evidence.WriteLine(k+"\t"+(expected.TryGetValue(k,out var a)?a:"<absent>")+"\t"+(actual.TryGetValue(k,out var b)?b:"<absent>"));
            if(differences.Length!=0)throw new InvalidOperationException("Workshop reconstruction refused before local control: "+differences.Length+" differing outcome fields; see opaque comparison evidence.");
        }
        File.WriteAllText(Path.Combine(report,"workshop675-result.txt"),"PASS\nrecipe="+Sys4WorkshopRecipe675.Recipe+"\naction="+(write?"write":"verified-reconstruct")+"\nfields="+actual.Count+"\nshipping-save-load=disabled\nactive-session-replacement=unsupported\n");
    }
}
}
#endif
