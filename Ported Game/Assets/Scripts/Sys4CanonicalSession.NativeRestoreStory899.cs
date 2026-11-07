#nullable enable
using System;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4CanonicalSession
{
    internal bool RestoreUserStoryPrepared899{get;private set;}
    internal bool RestoreStoryPrepared899=>RestoreStoryGuard892?.Owns(this)==true||RestoreUserStoryPrepared899;
    internal void PrepareNativeRestoreUserStory899(Sys4NativeLoadPreparation733 preparation,bool explicitUserProfile)
    {
        Sys4CanonicalStoryRestoreProfile891.Demand(preparation);
        if(!explicitUserProfile||RestoreStoryGuard892!=null||RestoreUserStoryPrepared899||Core.Vm.FrameCount!=0||
            !ReferenceEquals(preparation.Candidate,Core.Vm)||!RestoreTextPrepared820||Adv==null||Core.Vm.OpaqueNativePresentation698!=null)
            throw new InvalidOperationException("User story presentation requires a fresh separate pre-frame owner;guard toggling is forbidden.");
        if(Adv.PrepareScenario(Sys4CanonicalStoryRestoreProfile891.SourceId)==null)
            throw new InvalidOperationException("User story source is outside ordinary unregistered event admission.");
        RestoreUserStoryPrepared899=true;
    }
}
}
