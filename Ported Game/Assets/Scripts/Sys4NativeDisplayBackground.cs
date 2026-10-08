#nullable enable
using System;
namespace Kamidori.Scripting
{
internal interface ISys4PreparedNativeDisplayBackground
{
    bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry sources);
    void RecreateSolid(uint rgb);
}
//423120 owns engine55EA8/55EAC.4803D0 uses device470/474,
//not logical44C/450;47C860 owns a separate private sourceB618.
internal sealed class Sys4NativeDisplayBackground
{
    private readonly Sys4NativeSurfaceGeometryRegistry sources;
    private readonly ISys4PreparedNativeDisplayBackground backend;
    private readonly int displayMode55EA0,screenMode9E740;
    internal bool ColorWritten {get;private set;}
    internal int Mode55EA8=>ColorWritten?1:throw new NotSupportedException("Native background mode not written");
    private uint color;
    internal uint Color55EAC=>ColorWritten?color:throw new NotSupportedException("Native background color not written");
    internal Sys4NativeDisplayBackground(Sys4NativeSurfaceGeometryRegistry sources,int displayMode,int screenMode,ISys4PreparedNativeDisplayBackground backend)
    {
        if(sources==null||backend==null||!sources.SourceSetupAllowed||!backend.IsOwnedBy(sources))
            throw new ArgumentException("Background requires same inactive native source/device owner");
        this.sources=sources;this.backend=backend;displayMode55EA0=displayMode;screenMode9E740=screenMode;
    }
    internal bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry value)=>ReferenceEquals(sources,value);
    internal void SetColor(int rgb)
    {
        if(!sources.SourceSetupAllowed)throw new InvalidOperationException("Background recreation cannot cross active native manager pass");
        color=unchecked((uint)rgb);ColorWritten=true;
        //Both tests execute independently; native can recreate twice.
        if(displayMode55EA0==0)backend.RecreateSolid(color);
        if(screenMode9E740==0)backend.RecreateSolid(color);
    }
}
public sealed partial class Sys4Vm
{
    private Sys4NativeDisplayBackground? nativeDisplayBackground;
    internal void AttachNativeDisplayBackground(Sys4NativeSurfaceGeometryRegistry sources,Sys4NativeDisplayBackground owner)
    {
        if(owner==null||!OwnsNativeSourceTable(sources)||!owner.IsOwnedBy(sources)||nativeDisplayBackground!=null)
            throw new InvalidOperationException("Background requires same VM/source ownership and single attachment");
        nativeDisplayBackground=owner;
    }
    private bool TryNativeDisplayBackground(Sys4Instruction instruction,out string? error)
    {
        error=null;if(instruction.ArgumentCount!=1){error="Native background color expects one argument";return false;}
        EntryControlState.SetProgress(3);
        var color=Read(instruction.Argument(0),out error);if(error!=null)return false;
        nativeDisplayBackground!.SetColor(color);return true;
    }
}
}
