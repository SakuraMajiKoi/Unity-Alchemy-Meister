#nullable enable
using System;
using System.IO;
using Kamidori.Scripting;
internal static class PreparedNativeTargetBootstrapTests
{
    internal static void Run(string output)
    {
        int checks=0,pixels=0;void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Native target bootstrap306: "+label);}
        foreach(uint version in new[]{0u,0xffff00ffu,0xffff0100u,0xffff01ffu,0xffff0200u,0xffff0300u})
        foreach(int requested in new[]{int.MinValue,-2,-1,0,1,2,3,int.MaxValue})
        {
            var profile=new Sys4NativeDeviceProfile(version,22,1,0);var expected=requested>=0&&requested<=2?requested:version<0xffff0100u?0:version<0xffff0200u?1:2;
            Check(profile.ResolveShaderLevel(requested)==expected,"native requested/automatic shader level boundaries");
            foreach(int mode in new[]{0,1,2}){var plan=new Sys4NativeTargetBootstrap(profile,requested,64,32,80,40,mode);Check(plan.ShaderLevelB614==expected&&plan.ScratchKind==(expected<2?2:1)&&plan.CreatesWindow38==(mode==1)&&plan.LogicalWidth44C==64&&plan.LogicalHeight450==32&&plan.WindowWidth470==80&&plan.WindowHeight474==40,"native scratch/window kind and independent geometry");}
        }
        foreach(int result in new[]{int.MinValue,-1,0,1,int.MaxValue})Check(new Sys4NativeDeviceProfile(0,22,1,result).OpaqueCapability464==(result>=0),"native SETNS capability accepts all nonnegative HRESULTs");
        uint observedVersion,format,type;int opaqueResult;
        using(var raster=new Sys4PreparedTargetRaster())
        {
            format=raster.CaptureDeviceDisplayFormatForSetup();var profile=raster.CaptureNativeDeviceProfileForSetup(format);var again=raster.CaptureNativeDeviceProfileForSetup(format);
            observedVersion=profile.PixelShaderVersion;type=profile.DeviceType454;opaqueResult=profile.OpaqueTextureResult;
            Check(profile.AdapterFormat41C==format&&profile.PixelShaderVersion==again.PixelShaderVersion&&profile.DeviceType454==again.DeviceType454&&profile.OpaqueTextureResult==again.OpaqueTextureResult,"repeat actual device query retains exact facts");
            raster.PrepareNativeDepth(80,40);
            for(int level=0;level<=2;level++)
            {
                var plan=new Sys4NativeTargetBootstrap(profile,level,64,32,80,40,1);
                foreach(int slot in new[]{Sys4NativeTargetBootstrap.FirstScratch,Sys4NativeTargetBootstrap.SecondScratch,Sys4NativeTargetBootstrap.WindowTarget})
                {
                    var key=(ulong)(1000+level*100+slot);var window=slot==Sys4NativeTargetBootstrap.WindowTarget;var width=window?plan.WindowWidth470:plan.LogicalWidth44C;var height=window?plan.WindowHeight474:plan.LogicalHeight450;var kind=window?2:plan.ScratchKind;
                    raster.PrepareCreatedRenderTargetSource32(key,width,height,kind,profile.OpaqueCapability464);var source=raster.PreparedSource(key);var target=raster.PreparedTarget(key);
                    Check(!source.PixelsDefined&&source.NativeRenderTargetKind==kind&&source.OpaqueRenderTarget==(kind==2&&profile.OpaqueCapability464),"prepared format follows native live capability and scratch shader policy");
                    raster.SelectNativeTarget(key,target);raster.ClearNative(key,target);var bytes=new byte[width*height*4];raster.ReadSource(key,source,bytes);
                    for(int n=0;n<bytes.Length;n++)Check(bytes[n]==(n%4==3&&source.OpaqueRenderTarget?255:0),"native bootstrap target clear sampling alpha");pixels+=width*height;
                }
            }
            Check(raster.BeginScene()==0,"owned setup scene begins");bool rejected=false;try{raster.CaptureNativeDeviceProfileForSetup(format);}catch(InvalidOperationException){rejected=true;}Check(rejected,"native device query rejected during active frame");Check(raster.EndScene()==0,"owned setup scene ends");
        }
        File.WriteAllText(Path.Combine(output,"prepared-native-target-bootstrap306-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"pixels\":"+pixels+",\"profiles\":9,\"pixelShaderVersion\":"+observedVersion+",\"adapterFormat41C\":"+format+",\"deviceType454\":"+type+",\"opaqueResult\":"+opaqueResult+",\"scope\":\"Native scratch/window allocation plan and exact live owned CheckDeviceFormat usage0/TEXTURE/X8, selected kind/clear alpha. Native context startup/window/backbuffer/reset/save/factory/video/gameplay remain gates\"}");
    }
}
