#nullable enable
using System;
namespace Kamidori.Scripting
{
//Native successful creation bridge. Backend owns prepared device allocation;
//no inferred device format, zero pixels, upload padding or native error policy.
internal interface ISys4PreparedNativeSurfaceCreator
{
    bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry sources);
    Sys4NativeCreatedSurface Construct(int slot,bool divided);
    int Initialize(Sys4NativeCreatedSurface source,int width,int height,int kind);
    void Bind(int slot,Sys4NativeCreatedSurface source);
}
internal sealed class Sys4NativeCreatedSurface
{
    internal readonly Sys4NativeSurfaceGeometry Geometry=new Sys4NativeSurfaceGeometry();
    internal readonly Action Retire;
    internal object? BackendBinding;
    internal Sys4NativeCreatedSurface(Action retire)=>Retire=retire??throw new ArgumentNullException(nameof(retire));
}
}
