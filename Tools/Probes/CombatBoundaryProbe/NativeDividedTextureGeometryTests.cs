using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeDividedTextureGeometryTests
{
    internal static void Run(Sys4Header header,string output)
    {
        var checks=0;
        void Check(bool condition,string name){checks++;if(!condition)throw new InvalidOperationException("Divided geometry: "+name);}
        foreach(var x in new[]{635,695})
        {
            var result=Sys4NativeDividedTextureGeometry.Split(1100,950,256,x,201,56,112);
            Check(result.Count==2,"authored gauge crosses exactly two native tiles");
            Check(result[0].TileIndex==2&&result[1].TileIndex==7,"native row-major source tile order");
            Check(result[0].X==x-512&&result[0].Y==201&&result[0].Width==56&&result[0].Height==55,
                "first gauge fragment ends at native256 boundary");
            Check(result[1].X==x-512&&result[1].Y==0&&result[1].Width==56&&result[1].Height==57,
                "second gauge fragment starts at next tile origin");
            Check(result[0].OffsetX==0&&result[0].OffsetY==0&&result[1].OffsetX==0&&result[1].OffsetY==55,
                "local position advances before parent matrix, no independent tile pivot");
            Check(result.All(f=>f.TileWidth==256&&f.TileHeight==256),"requested full child tile dimensions");
        }
        var corner=Sys4NativeDividedTextureGeometry.Split(1100,950,256,250,250,20,20);
        Check(corner.Select(f=>f.TileIndex).SequenceEqual(new[]{0,1,5,6}),"cross-corner draw order");
        Check(corner.Select(f=>(f.Width,f.Height)).SequenceEqual(new[]{(6,6),(14,6),(6,14),(14,14)}),"four corner fragments");
        Check(corner.Select(f=>(f.OffsetX,f.OffsetY)).SequenceEqual(new[]{(0,0),(6,0),(0,6),(6,6)}),"corner local advances");
        var edge=Sys4NativeDividedTextureGeometry.Split(1100,950,256,1090,940,10,10).Single();
        Check(edge.TileIndex==19&&edge.TileWidth==76&&edge.TileHeight==182&&edge.X==66&&edge.Y==172,
            "partial final native tile retains requested child dimensions");
        Check(Sys4NativeDividedTextureGeometry.Split(1100,950,256,512,256,256,256).Count==1,
            "exact boundary creates no extra tile");
        Check(Sys4NativeDividedTextureGeometry.Split(1100,950,256,0,0,0,10).Count==0,"empty crop");
        var authoredSp=Sys4NativeDividedTextureGeometry.Split(1100,950,128,635,201,56,112);
        Check(authoredSp.Select(f=>f.TileIndex).SequenceEqual(new[]{13,14,22,23}),"SYSTEM4 edge128 SP row-major children");
        Check(authoredSp.Select(f=>(f.Width,f.Height)).SequenceEqual(new[]{(5,55),(51,55),(5,57),(51,57)}),
            "SYSTEM4 edge128 SP crosses horizontal and vertical boundaries");
        Check(Sys4NativeDividedTextureGeometry.Split(1100,950,128,695,201,56,112).Count==2,
            "SYSTEM4 edge128 FS crosses vertical boundary only");
        var vm=new Sys4Vm();var revision=vm.RenderState.Revision;var rng=vm.RandomState;
        Check(vm.RenderState.TiledSurfaceEdgeLength==256,"native PE initial global");
        foreach(var value in new[]{128,64,0,-1,int.MinValue,int.MaxValue})
        {
            var instruction=new Sys4Instruction(Sys4Header.Size,0x248,"native-division-contract",
                new[]{new Sys4Argument(0,unchecked((uint)value))});
            var trace=vm.Run(new Sys4Script(header,new[]{instruction},Sys4Header.Size+12),1);
            Check(trace.StopReason==Sys4VmStopReason.StepLimit&&vm.RenderState.TiledSurfaceEdgeLength==value,
                "248 writes exact signed operand without clamp");
        }
        Check(vm.RandomState==rng&&vm.RenderState.Revision==revision,"248 adds no RNG or graphics dirtiness");
        foreach(var crop in new[]{(-1,0,1,1),(0,-1,1,1),(1100,0,1,1),(0,950,1,1),(int.MaxValue,0,1,1)})
        {
            try{Sys4NativeDividedTextureGeometry.Split(1100,950,256,crop.Item1,crop.Item2,crop.Item3,crop.Item4);
                throw new Exception("Unrecovered source clipping accepted");}
            catch(InvalidOperationException){checks++;}
        }
        File.WriteAllText(Path.Combine(output,"native-divided-texture-geometry.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,scope="static in-bounds divided source geometry; no pixel/source upload/full manager acceptance",
            native="00431EB0/00433670/00422910",divisionSizeProvenance="PE005B552C default256; authored SYSTEM4@814 opcode248 sets128"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
