using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;

internal static class PreparedTargetRasterTests
{
    private sealed class Host : ISys4NativeRangeRenderHost
    {
        internal readonly Sys4PreparedTargetRaster Raster;
        internal Dictionary<int,Sys4PreparedTargetRaster.Draw[]> Draws=new();
        internal Host(Sys4PreparedTargetRaster raster)=>Raster=raster;
        public int SelectedTargetB548=>197;
        public int OuterCompositeB61C=>0;
        public int DeviceMode48C=>0;
        public int OverlayB634=>0;
        public int PhysicalBeginScene()=>Raster.BeginScene();
        public int PhysicalEndScene()=>Raster.EndScene();
        public void SelectTarget(int id)=>throw new InvalidOperationException("Unreviewed target redirect in isolated gauge fixture");
        public void SaveAndResetOuterMatrix(){}
        public void UpdateConfiguredView(){}
        public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState manager){}
        public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState manager)=>Raster.Render(2,Draws[id]);
        public void DrawOverlay()=>throw new InvalidOperationException("Unreviewed overlay in isolated gauge fixture");
        public void PublishTarget38()=>throw new InvalidOperationException("Unreviewed publication38 in isolated gauge fixture");
        public void PresentBackbuffer()=>throw new InvalidOperationException("No backbuffer in isolated gauge fixture");
        public void RestoreOuterMatrix(){}
        public void ClearQueuedWork(){}
    }
    private static int I(JsonElement e,string name)=>e.GetProperty(name).GetInt32();
    private static float F(JsonElement e,string name)=>e.GetProperty(name).GetSingle();
    internal static void Run(string root,string output)
    {
        var artifacts=Path.Combine(root,"Tools/Artifacts/CombatC3Animated");
        var trace=Path.Combine(artifacts,"NativeRangePass183Reached/trace");
        var physical=Path.Combine(artifacts,"NativeIncrementalTargets183Physical");
        using var manifest=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(trace,"native-range-source-pixels.json")));
        var source=manifest.RootElement.GetProperty("sources")[0];
        var rgba=File.ReadAllBytes(Path.Combine(trace,source.GetProperty("filename").GetString()!));
        if(Convert.ToHexString(SHA256.HashData(rgba))!=source.GetProperty("pixelsSha256").GetString())
            throw new InvalidOperationException("Prepared source pixels changed");
        using var captures=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(trace,"native-range-presentation-inputs.json")));
        var frames=captures.RootElement.GetProperty("captures").EnumerateArray().ToArray();
        var packed=File.ReadAllBytes(Path.Combine(artifacts,"NativeRangePass183Reached/range-replay.bin"));
        using var physicalIdentity=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(physical,"range-replay.json")));
        if(Convert.ToHexString(SHA256.HashData(packed))!=physicalIdentity.RootElement.GetProperty("packet_sha256").GetString())
            throw new InvalidOperationException("Physical source/input identity mismatch");
        var draws=frames.Select(frame=>frame.GetProperty("records").EnumerateArray().ToDictionary(r=>I(r,"ObjectId"),r=>
            r.GetProperty("divided").EnumerateArray().Select(fragment=>new Sys4PreparedTargetRaster.Draw{
                Source=1,Tile=I(fragment,"TileIndex"),X=I(fragment,"X"),Y=I(fragment,"Y"),
                Width=I(fragment,"Width"),Height=I(fragment,"Height"),
                Left=F(r,"Left")+I(fragment,"OffsetX")*F(r,"m11")+I(fragment,"OffsetY")*F(r,"m21"),
                Top=F(r,"Top")+I(fragment,"OffsetX")*F(r,"m12")+I(fragment,"OffsetY")*F(r,"m22"),
                M11=F(r,"m11"),M12=F(r,"m12"),M21=F(r,"m21"),M22=F(r,"m22"),
                Argb=r.GetProperty("Argb").GetUInt32(),Blend=I(r,"BlendMode")}).ToArray())).ToArray();
        var expected=Enumerable.Range(0,frames.Length).Select(index=>File.ReadAllBytes(Path.Combine(physical,$"x86/repeat-0/range-native-{index}.rgba"))).ToArray();
        var results=new List<object>();var timings=new List<double>();var timer=Stopwatch.StartNew();
        using var raster=new Sys4PreparedTargetRaster();
        raster.PrepareSource(1,I(source,"Width"),I(source,"Height"),frames[0].GetProperty("divisionSize").GetInt32(),rgba);
        var width=I(frames[0],"Width");var height=I(frames[0],"Height");raster.PrepareTarget(2,width,height);
        var render=new Sys4RenderState();render.CreateTexture(197,width,height,1);
        var bank=new Sys4NativeTargetPixelBank(render);bank.PrepareTransparentClear(bank.Acquire(197));
        var host=new Host(raster);var manager=new Sys4NativeGraphicsWaitState();
        var pass=new Sys4NativeRangeRenderPass(render,new Sys4NativeDeviceSceneState(0,0,0),manager,host);
        var destination=new byte[checked(width*height*4)];var preparationMs=timer.Elapsed.TotalMilliseconds;
        if(bank.TryReadCurrent(197,out _))throw new InvalidOperationException("Preparation published undefined pixels");
        for(var repeat=0;repeat<2;repeat++)for(var index=0;index<frames.Length;index++)
        {
            render.InvalidateLayers(90000,4);host.Draws=draws[index];
            foreach(var id in host.Draws.Keys)render.Draw(id,192,0,0,1,1,0,0);
            var clock=frames[index].GetProperty("clock").GetUInt32();manager.ObserveClock(clock);
            timer.Restart();raster.Clear(2);
            if(!bank.PublishExplicitTransparentClear(bank.Acquire(197))||!pass.Execute(90000,4,clock))
                throw new InvalidOperationException("Prepared range pass failed");
            raster.Read(2,destination);
            if(!bank.Publish(bank.Acquire(197),destination))throw new InvalidOperationException("Target result publication rejected");
            if(!bank.PublishToRenderer(bank.Acquire(197)))throw new InvalidOperationException("Immutable renderer handoff rejected");
            var elapsed=timer.Elapsed.TotalMilliseconds;timings.Add(elapsed);
            var errors=destination.Zip(expected[index]).Count(pair=>pair.First!=pair.Second);
            if(destination.Length!=expected[index].Length||errors!=0)
                throw new InvalidOperationException($"Prepared raster differs from native-shaped oracle: repeat{repeat}/frame{index}/{errors} channels");
            if(!bank.TryReadCurrent(197,out var published)||!published!.Bytes.SequenceEqual(destination))
                throw new InvalidOperationException("Published target pixels differ from GPU output");
            if(!render.TryGetTexture(197,out var target)||!ReferenceEquals(target.NativeTargetPixels,published))
                throw new InvalidOperationException("Renderer record does not retain published immutable pixels");
            results.Add(new{repeat,frame=index,pixels=width*height,differentChannels=errors,backendMs=elapsed});
        }
        var retained=destination.ToArray();raster.Render(2,Array.Empty<Sys4PreparedTargetRaster.Draw>());raster.Read(2,destination);
        if(!destination.SequenceEqual(retained))throw new InvalidOperationException("Empty prepared range cleared pixels");
        var rejected=false;try{raster.Render(2,new[]{new Sys4PreparedTargetRaster.Draw{Source=ulong.MaxValue,Width=1,Height=1,Blend=0}});}catch(InvalidOperationException){rejected=true;}
        raster.Read(2,destination);if(!rejected||!destination.SequenceEqual(retained))throw new InvalidOperationException("Invalid draw mutated target");
        File.WriteAllText(Path.Combine(output,"prepared-target-raster.json"),JsonSerializer.Serialize(new{
            status="PASS",scope="Prepared owned x64 D3D9 raster + actual retained source97 inputs + isolated recovered range host and immutable target publication; view exclusion proved, queued/shader/window/session/Unity gameplay activation unproved",
            frames=frames.Length,repeats=2,pixels=frames.Length*2*width*height,preparationMs,maxBackendMs=timings.Max(),
            packetSha256=Convert.ToHexString(SHA256.HashData(packed)),sourcePixelsSha256=Convert.ToHexString(SHA256.HashData(rgba)),results},new JsonSerializerOptions{WriteIndented=true}));
    }
}
