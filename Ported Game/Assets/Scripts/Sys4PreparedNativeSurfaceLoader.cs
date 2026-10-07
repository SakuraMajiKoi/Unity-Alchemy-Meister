#nullable enable
using System;
namespace Kamidori.Scripting
{
//Resolved prepared archive lease. Actual loader owns decoding, partial native
//field publication, device upload and immutable cached payload identity.
internal abstract class Sys4NativeResolvedImage
{
    internal readonly int SourceId;
    protected Sys4NativeResolvedImage(int sourceId)=>SourceId=sourceId;
}
internal interface ISys4PreparedNativeSurfaceLoader
{
    bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry sources);
    Sys4NativeResolvedImage Resolve(int sourceId);
    Sys4NativeCreatedSurface Construct(int slot,bool divided);
    bool Initialize(Sys4NativeCreatedSurface source,Sys4NativeResolvedImage image,uint key,bool divided);
    void Bind(int slot,Sys4NativeCreatedSurface source);
    void Release(Sys4NativeResolvedImage image);
}
}
