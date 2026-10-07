#nullable enable
namespace Kamidori.Scripting
{
//481D70/481C60 and477C20. Captured device facts are distinct from user
//requested shader policy and logical/window geometry; no defaults invented.
internal readonly struct Sys4NativeDeviceProfile
{
    internal readonly uint PixelShaderVersion,AdapterFormat41C,DeviceType454;
    internal readonly int OpaqueTextureResult;
    internal bool OpaqueCapability464=>OpaqueTextureResult>=0;
    internal Sys4NativeDeviceProfile(uint shaderVersion,uint adapterFormat,uint deviceType,int opaqueResult)
    {PixelShaderVersion=shaderVersion;AdapterFormat41C=adapterFormat;DeviceType454=deviceType;OpaqueTextureResult=opaqueResult;}
    internal int ResolveShaderLevel(int requested)=>requested>=0&&requested<=2?requested:PixelShaderVersion>=0xffff0200u?2:PixelShaderVersion>=0xffff0100u?1:0;
}
internal readonly struct Sys4NativeTargetBootstrap
{
    internal readonly int ShaderLevelB614,LogicalWidth44C,LogicalHeight450,WindowWidth470,WindowHeight474,DeviceMode48C;
    internal int ScratchKind=>ShaderLevelB614<2?2:1;
    internal bool CreatesWindow38=>DeviceMode48C==1;
    internal const int FirstScratch=36,SecondScratch=37,WindowTarget=38;
    internal Sys4NativeTargetBootstrap(Sys4NativeDeviceProfile profile,int requestedShaderLevel,int width,int height,int windowWidth,int windowHeight,int mode)
    {
        if(width<=0||height<=0||windowWidth<=0||windowHeight<=0)throw new System.ArgumentOutOfRangeException(nameof(width),"Native geometry must be captured before target preparation.");
        ShaderLevelB614=profile.ResolveShaderLevel(requestedShaderLevel);LogicalWidth44C=width;LogicalHeight450=height;WindowWidth470=windowWidth;WindowHeight474=windowHeight;DeviceMode48C=mode;
    }
}
}
