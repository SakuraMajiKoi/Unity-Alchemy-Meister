#nullable enable
using System;
using System.Linq;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4CanonicalSession
{
    // The ordinary form: the source of the save, prepared by the owner of every story (964).
    internal string? RestoreUserStorySource965{get;private set;}
    internal bool RestoreUserStoryPrepared899=>RestoreUserStorySource965!=null;
    internal bool RestoreStoryPrepared899=>RestoreStoryGuard892?.Owns(this)==true||RestoreUserStoryPrepared899;
    internal void PrepareNativeRestoreUserStory899(Sys4NativeLoadPreparation733 preparation)
    {
        var source=Sys4CanonicalStoryRestoreProfile907.Demand(preparation).Source;
        if(RestoreStoryGuard892!=null||RestoreUserStoryPrepared899||Core.Vm.FrameCount!=0||
            !ReferenceEquals(preparation.Candidate,Core.Vm)||!RestoreTextPrepared820||Adv==null||Core.Vm.OpaqueNativePresentation698!=null)
            throw new InvalidOperationException("User story presentation requires a fresh separate pre-frame owner;guard toggling is forbidden.");
        if(!Adv.EventScenarios946.Contains(unchecked((int)source.Id)))
            throw new InvalidOperationException("Saved story source is outside the event table of this session.");
        RestoreUserStorySource965=source.Name;
    }
}
}
