#nullable enable
using System;
using System.IO;
using Kamidori.Scripting;
internal static class PreparedNativeDeviceParametersTests
{
    internal static void Run(string output)
    {
        int checks=0,pixels=0;void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Native device parameters309: "+label);}
        var adapter=new Sys4NativeWindowSize(1920,1080);
        foreach(int screen in new[]{0,1})foreach(int virtualMode in new[]{0,1,2})foreach(int type in new[]{0,1,2})foreach(int interval in new[]{0,1,2,3,4})
        {
            var state=Sys4NativeWindowInitialization.Initialize(1024,576,new Sys4NativeWindowPreferences(screen,virtualMode,type,0,0,0),Sys4NativeWindowPrecision.Single24,()=>adapter,size=>new Sys4NativeWindowSize(1280,720));
            var p=new Sys4NativeDeviceParameters(state,adapter,22,interval);
            uint ew=screen==1?1024u:virtualMode!=0&&type==1&&virtualMode==1?1920u:state.Word(2);
            uint eh=screen==1?576u:virtualMode!=0&&type==1&&virtualMode==1?1080u:state.Word(3);
            uint windowed=screen!=0||virtualMode!=0?1u:0u;
            Check(p.Width==ew&&p.Height==eh&&p.Windowed==windowed,"native branch order keeps logical/window/adapter dimensions distinct");
            Check(p.Count==1&&p.Format==22&&p.Multisample==0&&p.Quality==0&&p.SwapEffect==(windowed==1?3u:1u),"native backbuffer/copy-versus-discard words");
            Check(p.AutoDepth==1&&p.DepthFormat==80&&p.Flags==1&&p.Refresh==0&&p.Interval==(interval==0?0x80000000u:1u<<(interval-1)),"native D16/non-discard depth/interval words");
        }
        var defaultState=Sys4NativeWindowInitialization.Initialize(1024,576,new Sys4NativeWindowPreferences(1,0,0,0,0,0),Sys4NativeWindowPrecision.Single24,()=>adapter,size=>new Sys4NativeWindowSize(1280,720));
        bool rejected=false;try{_ =new Sys4NativeDeviceParameters(defaultState,adapter,22,-1);}catch(NotSupportedException){rejected=true;}Check(rejected,"unknown native interval requires retained previous word");
        uint format;Sys4NativeWindowSize actualAdapter;
        using(var query=new Sys4PreparedTargetRaster()){actualAdapter=query.CaptureAdapterDisplayForSetup(out format);Check(actualAdapter.Width>0&&actualAdapter.Height>0&&format!=0,"actual adapter0 display captured without preference access");}
        var currentState=Sys4NativeWindowInitialization.Initialize(1024,576,new Sys4NativeWindowPreferences(1,1,1,0,0,0),Sys4NativeWindowPrecision.Single24,()=>actualAdapter,size=>throw new InvalidOperationException("Virtual mode bypasses display selection"));
        var parameters=new Sys4NativeDeviceParameters(currentState,actualAdapter,format,0);
        foreach(int vertex in new[]{0,2})
        using(var raster=new Sys4PreparedTargetRaster(parameters,1,vertex))
        {
            var p=raster.CaptureNativeParametersForSetup();
            Check(p.Width==1024&&p.Height==576&&p.Format==format&&p.Count==1&&p.Multisample==0&&p.Quality==0&&p.SwapEffect==3&&p.Windowed==1&&p.AutoDepth==1&&p.DepthFormat==80&&p.Flags==1&&p.Refresh==0&&p.Interval==0x80000000u,"actual swap-chain parameters retain all native words");
            Check((raster.CreationFlags&0xe0)==(vertex==2?0x20:0x40)&&(raster.CreationFlags&6)==6,"native HW auto / explicit SW mapping, managed FPU preserve");
            var target=raster.PrepareDeviceBackbufferForSetup(1);Check(target.Width==1024&&target.Height==576,"actual retained backbuffer geometry");raster.SelectNativeTarget(1,target);raster.ClearNative(1,target);
            var bytes=new byte[1024*576*4];raster.Read(1,bytes);for(int n=0;n<bytes.Length;n++)Check(bytes[n]==(n%4==3?255:0),"native startup color/depth clear exact X8 bytes");pixels+=1024*576;
            rejected=false;try{raster.PrepareNativeDepth(1024,576);}catch(InvalidOperationException){rejected=true;}Check(rejected,"automatic depth already owned, no replacement allocation");
            Check(raster.BeginScene()==0,"native context scene begins");rejected=false;try{raster.CaptureNativeParametersForSetup();}catch(InvalidOperationException){rejected=true;}Check(rejected,"parameter query excluded from active gameplay scene");Check(raster.EndScene()==0,"native context scene ends");Check(raster.PresentDeviceBackbuffer()==0,"actual native COPY Present succeeds");
            raster.Read(1,bytes);for(int n=0;n<bytes.Length;n++)Check(bytes[n]==(n%4==3?255:0),"COPY preserves backbuffer after Present");pixels+=1024*576;
        }
        var fullscreen=new Sys4NativeDeviceParameters(Sys4NativeWindowInitialization.Initialize(1024,576,new Sys4NativeWindowPreferences(0,0,0,0,0,0),Sys4NativeWindowPrecision.Single24,()=>actualAdapter,size=>new Sys4NativeWindowSize(1280,720)),actualAdapter,format,0);
        rejected=false;try{using var unsupported=new Sys4PreparedTargetRaster(fullscreen);}catch(InvalidOperationException){rejected=true;}Check(rejected,"owned hidden host rejects fullscreen before device creation");
        PreparedWindowPublicationTests.Run(output,parameters);
        foreach(int level in new[]{0,1,2})PreparedWindowPublicationTests.Run(output,parameters,level);
        File.WriteAllText(Path.Combine(output,"prepared-native-device-parameters309-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"pixels\":"+pixels+",\"numericProfiles\":90,\"physicalProfiles\":2,\"width\":1024,\"height\":576,\"scope\":\"Recovered native presentation words and owned windowed physical context, automatic D16/COPY retention/actual adapter, HW/SW policy. No installed settings/full startup/factory/save/native video/gameplay acceptance\"}");
    }
}
