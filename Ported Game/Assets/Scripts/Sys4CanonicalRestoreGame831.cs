#nullable enable
using System;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;
namespace Kamidori.Runtime
{
// Selected private development verification only. This never replaces Title,
// clears the public candidate guard or enables any writer.
internal static class Sys4CanonicalRestoreGame831
{
    internal static GameSession Create(Sys4NativeLoadPreparation733 preparation,int instructionBudget)
    {
        if(preparation==null)throw new ArgumentNullException(nameof(preparation));
        if(instructionBudget<=0)throw new ArgumentOutOfRangeException(nameof(instructionBudget));
        // This exact VFS identity is also the restored canonical owner's VFS.
        // Construct before binding clock/input/audio ordinal closures.
        return new GameSession(preparation.GuardedVfs788){InstructionLimitPerFrame=instructionBudget};
    }
    internal static void Attach(GameSession game,Sys4CanonicalSession session,Sys4CanonicalRestoreProbe828.Result first)
    {
        if(game==null||session==null||first==null)throw new ArgumentNullException();
        if(game.HasCanonicalSession||game.NativeInputOrdinal!=0||!ReferenceEquals(first.Owner.Vm,session.Core.Vm)||
            !ReferenceEquals(first.Owner.Vfs,session.Vfs)||!session.Core.Vm.NativeSaveCandidateIncomplete712||
            !session.RestoreMovieFrameLive817||session.RestoreFirstFrame828.Length!=checked(Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4)||
            !session.Core.Vm.TryGetGlobalInteger(0,out int mode)||!Sys4CanonicalRestoreModes837.Ready(mode,first.Trace,session.RestoreStorySource907))
            throw new InvalidOperationException("Private GameSession join requires its selected complete mode owner/frame/input boundary and unused host epoch.");
        game.AttachCanonicalOwner(first.Owner);
        game.UseInteractiveCanonicalLifetime();
        game.StopRecordingCanonicalDevelopmentInputs(); // bounded driver; raw clock/input journal stays recorded
    }
}
}
