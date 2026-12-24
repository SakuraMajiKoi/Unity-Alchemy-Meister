#nullable enable
using System;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4CanonicalSession
{
    private Sys4CanonicalFramePublication? restorePublication828;
    private byte[]? restoreFirstFrame828;
    private Sys4CanonicalDeviceStack.PresentHooks? restorePresenter834;
    internal void BindRestorePresenter834(Sys4CanonicalDeviceStack.PresentHooks hooks)
    {
        Core.Vm.RequireNativeRestoreMovieFrame817(this);
        if(hooks==null||hooks.BeforePresent==null||hooks.Presented==null)throw new ArgumentNullException(nameof(hooks));
        if(restorePresenter834!=null||RestoreNativePresents827!=0)throw new InvalidOperationException("Restore presentation must bind once before first Present.");
        restorePresenter834=hooks;
    }
    internal ReadOnlyMemory<byte> RestoreFirstFrame828=>restoreFirstFrame828==null?ReadOnlyMemory<byte>.Empty:restoreFirstFrame828;
    internal void BeginNativeRestoreWitness828()
    {
        Core.Vm.RequireNativeRestoreMovieFrame817(this);
        if(restorePublication828!=null||RestoreNativePresents827!=0||!RestoreTextPrepared820||!RestoreModeImagesPrepared823)
            throw new InvalidOperationException("Restore frame witness requires the unused selected prepared private graph.");
        // Exact canonical capture-before-Present/commit-after-success service.
        // Copy is owned; no active caller framebuffer or desktop input exists.
        CreateRestorePublication828();
    }
    internal void BeginNextNativeRestoreWitness829()
    {
        if(!RestoreMovieFrameLive817||Core.Vm.FrameCount==0||restorePublication828 is not {PublishedFrames:1}||restoreFirstFrame828==null)
            throw new InvalidOperationException("Next private witness requires the completed live first native publication.");
        restorePublication828.Dispose();restoreFirstFrame828=null;CreateRestorePublication828();
    }
    private void CreateRestorePublication828()
    {
        restorePublication828=new Sys4CanonicalFramePublication(Sys4CanonicalDeviceStack.Width,Sys4CanonicalDeviceStack.Height,
            CaptureNativeRestorePresentation897,bytes=>restoreFirstFrame828=(byte[])bytes.Clone());
    }
    internal void CaptureNativeRestorePresentation897(byte[] bytes)
    {if(RestoreStoryGuard892!=null)RestoreStoryGuard892.Capture(bytes);else if(SceneSafety964?.TryCapture(bytes)!=true)Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,bytes);}
    private void BeforeRestorePresent828()
    {if(restorePublication828 is {PublishedFrames:0})restorePublication828.BeforePresent();restorePresenter834?.BeforePresent?.Invoke();}
    private void AfterRestorePresent828()
    {if(restorePublication828 is {PublishedFrames:0})restorePublication828.Presented();}
    private void RetireRestoreWitness828()=>restorePublication828?.Dispose();
}
}
