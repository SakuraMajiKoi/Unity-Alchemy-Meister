#nullable enable
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4CanonicalSession
{
    internal Sys4CanonicalGameSessionOwner CreatePrivateRestoreOwner824(Sys4NativeLoadPreparation733 preparation,System.Action? retireOwnedResources832=null)
    {
        var step=Core.Vm.CreateNativeRestoreFrameStep824(this,preparation);
        return new Sys4CanonicalGameSessionOwner(this,new Sys4CanonicalHostInput(Core.Vm).ApplySnapshot,retireOwnedResources832??Dispose,step);
    }
}
}
