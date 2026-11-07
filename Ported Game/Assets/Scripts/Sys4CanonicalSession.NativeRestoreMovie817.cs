#nullable enable
using System;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4CanonicalSession
{
    private bool restoreMovieRetired817;
    internal bool RestoreMovieFrameLive817=>RestoreGraphics788!=null&&Movies is {RestoreFrameOnly817:true}&&!restoreMovieRetired817&&
        !Core.Vm.NativeRestoreFaulted817&&Core.Vm.MovieRuntime==null;
    internal void AttachNativeRestoreMovieFrame817(Sys4NativeLoadPreparation733 preparation,Sys4CanonicalRuntimeFiles files)
    {
        if(preparation==null||files==null||!ReferenceEquals(preparation.Candidate,Core.Vm)||Movies!=null||failedMovieConstruction!=null||
            (preparation.SavedResources764.PrimaryReloadCount!=0||preparation.SavedResources764.SecondaryReloadCount!=0)&&!RestoreStoryPrepared899||
            preparation.StoredSound738==null||preparation.StoredSound738.Sound.Retired729)
            throw new InvalidOperationException("Restore movie-frame construction requires its unused admitted resource graph and private Sound.");
        Core.Vm.RequireNativeRestoreMovieFrame817(this);
        try
        {
            Movies=Sys4CanonicalMovieStack.CreateRestoreFrameOnly817(Core,Device!,seams.Vfs,files);
            preparation.StoredSound738.BindRestoreRuntime817(this);
        }
        catch(Sys4CanonicalMovieStack.ConstructionCleanupFailure failure)
        {Core.Vm.FaultNativeRestoreConstruction790();RetainFailedMovieConstruction(failure);failedConstructionRetirements.Add(this);throw;}
        catch{Core.Vm.FaultNativeRestoreConstruction790();throw;}
    }
    private void RetireNativeRestoreMovie817()
    {
        if(Movies is not {RestoreFrameOnly817:true}||restoreMovieRetired817)return;
        try{Movies.Dispose();restoreMovieRetired817=true;}
        catch(Exception cleanup)
        {
            var failure=new Sys4CanonicalMovieStack.ConstructionCleanupFailure(Movies.Runtime,new InvalidOperationException("Restore movie frame retirement failed before device release."),cleanup);
            RetainFailedMovieConstruction(failure);failedConstructionRetirements.Add(this);throw failure;
        }
    }
}
}
