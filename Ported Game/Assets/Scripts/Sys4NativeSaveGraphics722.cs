#nullable enable
using System;

namespace Kamidori.Scripting
{
//Explicit development window/device profile only, not recovered SYS4REG display
//policy. Own actual canonical backbuffer and shared native D16; no copied live
//session owner, asset resolution, presentation or guessed fresh pixel content.
internal sealed class Sys4NativeSaveGraphics722 : IDisposable
{
    internal readonly Sys4NativeGraphicsWaitState Manager;
    internal readonly Sys4NativeRecordRegistry Registry;
    internal readonly Sys4PreparedNativeRenderTargets Targets;
    private readonly Sys4PreparedTargetRaster raster;
    private readonly Sys4PreparedTargetRaster.TargetToken backbuffer;
    private const ulong BackbufferKey=Sys4CanonicalDeviceStack.BackbufferKey;
    private bool disposed,faulted;
    private readonly bool ownsRaster=true;
    internal bool Live=>!disposed&&!faulted&&Registry.Surfaces.SourceSetupAllowed;
    internal bool BackbufferClearKnown {get;private set;}
    internal int? SelectedTarget=>Targets.SelectedSourceId;
    internal int SelectCount {get;private set;}
    internal int ClearCount {get;private set;}
    internal int Width=>backbuffer.Width;
    internal int Height=>backbuffer.Height;
    internal uint Format=>backbuffer.BackbufferFormat;
    internal Sys4NativeDeviceParameters CapturedParameters {get;}
    private Sys4NativeSaveGraphics722(Sys4CanonicalSessionCore core,Sys4CanonicalDeviceStack device)
    {
        Manager=core.Manager;Registry=core.Registry;Targets=device.Targets;
        raster=device.Raster;backbuffer=device.InitialTarget;ownsRaster=false;
        CapturedParameters=raster.CaptureNativeParametersForSetup();
    }
    internal static Sys4NativeSaveGraphics722 FromCanonical788(Sys4Vm vm,Sys4CanonicalSessionCore core,Sys4CanonicalDeviceStack device)
    {
        if(vm==null||core==null||device==null||!ReferenceEquals(core.Vm,vm)||
            !ReferenceEquals(core.Registry,vm.NativeSavedRecordGraph723?.Registry)||
            !ReferenceEquals(device.Range.NativeRecordRegistry,core.Registry)||!device.Range.IsOwnedBy(vm.RenderState,core.Manager))
            throw new InvalidOperationException("Restore graphics adapter requires the exact canonical device graph.");
        return new Sys4NativeSaveGraphics722(core,device);
    }
    private Sys4NativeSaveGraphics722(Sys4Vm vm,Sys4NativeDeviceParameters parameters)
    {
        var saved=vm.NativeSavedRecordGraph723;
        Manager=saved?.Manager??new Sys4NativeGraphicsWaitState(vm.TransitionState);
        Registry=saved?.Registry??new Sys4NativeRecordRegistry(Manager);
        //Only source ownership metadata; native pointer/descriptor fields stay
        //unknown, and no source-slot selection is admitted by this profile.
        if(saved==null)Registry.Surfaces.InitializeFreshNativeOwnership();
        raster=new Sys4PreparedTargetRaster(parameters);
        try
        {
            CapturedParameters=raster.CaptureNativeParametersForSetup();
            if(CapturedParameters.Width!=parameters.Width||CapturedParameters.Height!=parameters.Height||
               CapturedParameters.AutoDepth!=1||CapturedParameters.DepthFormat!=80)
                throw new InvalidOperationException("Native restore device/backbuffer/depth parameters differ.");
            backbuffer=raster.PrepareDeviceBackbufferForSetup(BackbufferKey);
            Targets=Sys4PreparedNativeRenderTargets.CreateBackbufferOnly722(Registry.Surfaces,raster);
            Targets.BindBackbufferForSetup(BackbufferKey,backbuffer);
            //No implicit select or clear: native B548 and fresh pixels remain
            //unclaimed until the authored operations actually succeed.
        }
        catch{raster.Dispose();throw;}
    }
    internal static Sys4NativeSaveGraphics722 CreateDevelopmentModeZero(Sys4Vm vm,Sys4NativeDeviceParameters parameters,int explicitMode48C)
    {
        if(vm==null||!vm.NativeSaveCandidateIncomplete712)
            throw new InvalidOperationException("Restore graphics requires a fresh blocked candidate.");
        if(explicitMode48C!=0||parameters.Windowed!=1)
            throw new NotSupportedException("Restore development graphics admits only explicit windowed mode0; native INI/mode1 policy is not reconstructed.");
        return new Sys4NativeSaveGraphics722(vm,parameters);
    }
    internal bool CanSelect(int operand)=>Live&&unchecked((uint)operand)>=1000u;
    internal bool CanClear=>Live&&SelectedTarget==-1;
    internal void SelectBackbuffer(int operand)
    {
        if(!CanSelect(operand))throw new InvalidOperationException("Restore source target is unadmitted.");
        try{Targets.SelectCurrent(-1);SelectCount++;}
        catch{faulted=true;throw;}
    }
    internal void ClearBackbuffer()
    {
        if(!CanClear)throw new InvalidOperationException("Restore backbuffer clear lacks selected live ownership.");
        try{Targets.ClearSelected();BackbufferClearKnown=true;ClearCount++;}
        catch{faulted=true;throw;}
    }
    internal void ReadClearedBackbuffer(byte[] rgba)
    {
        if(!CanClear||!BackbufferClearKnown)throw new InvalidOperationException("Undefined or foreign restore backbuffer cannot be read.");
        raster.Read(BackbufferKey,rgba);
    }
    public void Dispose(){if(disposed)return;if(ownsRaster)raster.Dispose();disposed=true;}
}
}
