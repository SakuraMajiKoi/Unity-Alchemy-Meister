#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Read-only semantic evidence, deliberately has no parser or restore API.
internal static class CanonicalFieldReference642
{
    internal static void Write(string directory,Sys4CanonicalBootstrapClient client,Sys4VmTrace trace,Sys4CanonicalUnityPresenter presenter,bool reference,double elapsed)
    {
        string Hash(byte[] bytes){using var hash=SHA256.Create();return BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();}
        var vm=client.Prepared.Core.Vm;var globals=vm.CaptureGlobalDataSnapshot();
        using(var stream=new FileStream(Path.Combine(directory,"field-globals.tsv"),FileMode.CreateNew))
        using(var writer=new StreamWriter(stream,new UTF8Encoding(false)))
        {
            foreach(var p in globals.Integers.OrderBy(x=>x.Key))writer.WriteLine("i\t"+p.Key.ToString("X8")+"\t"+p.Value);
            foreach(var p in globals.Floats.OrderBy(x=>x.Key))writer.WriteLine("f\t"+p.Key.ToString("X8")+"\t"+BitConverter.ToUInt32(BitConverter.GetBytes(p.Value),0).ToString("X8"));
            foreach(var p in globals.Strings.OrderBy(x=>x.Key))writer.WriteLine("s\t"+p.Key.ToString("X8")+"\t"+p.Value.Length+"\t"+Hash(Encoding.UTF8.GetBytes(p.Value)));
        }
        var bytes=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];
        client.Prepared.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,bytes);
        using var output=new StreamWriter(new FileStream(Path.Combine(directory,"field-readiness.txt"),FileMode.CreateNew),new UTF8Encoding(false));
        output.WriteLine("profile="+(reference?"reference":"accelerated"));output.WriteLine("elapsedMs="+elapsed.ToString("R",System.Globalization.CultureInfo.InvariantCulture));
        output.WriteLine("globalsSha256="+Hash(File.ReadAllBytes(Path.Combine(directory,"field-globals.tsv"))));
        output.WriteLine("fieldPixelsSha256="+Hash(bytes));
        output.WriteLine("script="+trace.ActiveScriptId+" stop="+trace.StopOpcode.ToString("X")+"@"+trace.StopByteOffset.ToString("X")+" resume="+trace.ResumeByteOffset.ToString("X"));
        output.WriteLine("depth="+trace.ExternalScriptDepth+"/"+vm.CurrentCallDepth+" context="+vm.ActiveNativeContextId);
        output.WriteLine("rng="+vm.RandomState+"/"+vm.RandomModuloCount+"/"+vm.RandomPhase+"/"+vm.LastRandomValue);
        output.WriteLine("inputCallback="+vm.NativeHostCallbackActive+" queue="+vm.NativeHostCallbackQueueCount+" slot="+vm.NativeInputSlot+" pending="+vm.NativeInputCallbacks!.PendingMask);
        output.WriteLine("clock="+vm.TimerState.VirtualTimeMilliseconds+" callback="+vm.TimerState.CallbackTargetWordOffset+"/"+vm.TimerState.CallbackDuration+"/"+vm.TimerState.NativeCallbackOrigin);
        output.WriteLine("timerPending=yield:"+vm.TimerState.HasYieldRequest+" sleep:"+vm.TimerState.NativeSleepPending+" short:"+vm.TimerState.NativeShortSleepPending);
        output.WriteLine("bgm="+vm.AudioState.BgmSoundId+"/"+vm.AudioState.BgmLoopMode);
        output.WriteLine("advLatch="+vm.NativeAdvText?.Native59394+" timedShows="+vm.NativeAdvText?.TimedShowCount+" messageAcknowledgments="+vm.NativeMessageWaitCompletions);
        output.WriteLine("moviePending="+client.Prepared.Movies!.Runtime.HasPendingHostWork+" modalFlags="+vm.NativeHostFlagsA5198.ToString("X"));
        output.WriteLine("closure="+client.Prepared.Closure.Count+" partySources="+client.Prepared.PartyImages!.Prepared+" publications="+presenter.Publication.PublishedFrames);
        output.WriteLine("limitations=Complete caller/context PC graph and per-resource graph still require focused observation; clock/update/allocation chronology deliberately differs. No restoration or acceptance claim.");
    }
}
}
#endif
