using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeStaticRangeCaptureTests
{
    internal static void Run(Sys4Script document,string output)
    {
        var checks=0;
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Native static range: "+name);}
        static int F(float value)=>BitConverter.SingleToInt32Bits(value);
        var authored=document.Instructions.Where(i=>i.Opcode==0x222).ToArray();
        Check(authored.Length==1&&authored[0].ByteOffset==0x9CC8&&
            authored[0].Argument(0).RawValue==90000&&authored[0].Argument(1).RawValue==4,
            "actual reached BTL range operand identity");
        var vm=new Sys4Vm();var render=vm.RenderState;var entities=vm.SceneEntityState;
        render.CreateTexture(197,64,512,1);render.BindRenderTarget(197);
        render.LoadTexture(13366,192,-1,1100,950,1);
        render.TiledSurfaceEdgeLength=128;
        // Reverse insertion proves native map ordering, not dictionary ordering.
        foreach(var id in new[]{90004,90003,90002,90001,90000,89999})
            render.Draw(id,192,635,201,56,112,8,8);
        var owner=new Sys4NativeGraphicsWaitState();owner.ObserveClock(1234);
        var beforeRevision=render.Revision;var beforeRng=vm.RandomState;
        Check(Sys4NativeStaticRangeCapture.Capture(render,entities,owner,1234,90000,4)==null,
            "no capture without a successful native device begin");
        Check(!owner.BeginManager(false),"failed device begin");
        Check(Sys4NativeStaticRangeCapture.Capture(render,entities,owner,1234,90000,4)==null,
            "failed begin does not acquire target pixels");
        Check(owner.BeginManager(true),"successful device begin");
        Check(Sys4NativeStaticRangeCapture.Capture(render,entities,owner,1235,90000,4)==null,
            "capture uses the exact manager clock");
        var result=Sys4NativeStaticRangeCapture.Capture(render,entities,owner,1234,90000,4)!;
        Check(result.Draws.Select(d=>d.ObjectId).SequenceEqual(new[]{90000,90001,90002,90003}),
            "ascending signed half-open range");
        Check(result.TargetId==197&&result.TargetKind==1&&result.Width==64&&result.Height==512&&
            result.Clock==1234,"selected alpha target and captured native clock");
        Check(result.Sources.Count==1&&result.Sources[0].SourceId==13366,"retained source deduplicated by slot");
        Check(result.DivisionSize==128&&result.Draws[0].DividedFragments.Select(f=>f.TileIndex)
            .SequenceEqual(new[]{13,14,22,23}),"authored live division frozen at submission");
        render.TiledSurfaceEdgeLength=64;
        Check(result.DivisionSize==128&&result.Draws[0].DividedFragments.Count==4,
            "later248 cannot change retained geometry");
        render.TiledSurfaceEdgeLength=128;
        foreach(var flags in new uint[]{0,1,2,3,0x10000,0x10001,0x10002,0x10003})
        {
            render.TryGetLayer(90000,out var layer);layer.NativeFlags=flags;
            var supported=(flags&0x10001)==1&&(flags&2)==0;
            if((flags&0x10001)==1&&(flags&2)!=0)
            {
                try{Sys4NativeStaticRangeCapture.Capture(render,entities,owner,1234,90000,1);
                    throw new Exception("Unsupported finite record accepted");}
                catch(InvalidOperationException){checks++;}
            }
            else Check(Sys4NativeStaticRangeCapture.Capture(render,entities,owner,1234,90000,1)!.Draws.Count==
                (supported?1:0),"native active/suppressed flags");
            Check(layer.NativeFlags==flags,"input capture does not impersonate whole-manager suppression cleanup");
        }
        render.TryGetLayer(90000,out var rotated);rotated.NativeFlags=1;
        entities.WriteVector(90000,new Sys4RawVector3(F(64),F(64),0),false);
        entities.ApplyPresentation1FE(90000,new Sys4RawVector3(0,0,F(1)),F(90),F(MathF.PI/2));
        var pivot=Sys4NativeStaticRangeCapture.Capture(render,entities,owner,1234,90000,1)!;
        Check(Math.Abs(pivot.Draws[0].Left-120)<0.0001&&Math.Abs(pivot.Draws[0].Top-8)<0.0001,
            "rotation around authored217 anchor rather than draw top-left");
        Check(Math.Abs(pivot.Draws[0].Matrix.M12-1)<0.0001&&Math.Abs(pivot.Draws[0].Matrix.M21+1)<0.0001,
            "native row-vector Z rotation projection");
        foreach(var range in new[]{(90000,0,0),(90000,-1,0),(int.MaxValue,1,0),(int.MinValue,-1,6)})
            Check(Sys4NativeStaticRangeCapture.Capture(render,entities,owner,1234,range.Item1,range.Item2)!.Draws.Count==range.Item3,
                "signed ADD wrap is not a wrapped membership range");
        // Temporary objects and source slots may disappear immediately after222.
        render.Draw(90000,192,0,0,1,1,0,0);
        entities.ApplyPresentation1FE(90000,new Sys4RawVector3(0,0,F(1)),0,0);
        render.InvalidateLayers(90000,4);entities.InvalidateLayerScaleRange(90000,4);render.ReleaseTexture(192);
        render.ReleaseTexture(197);render.CreateTexture(197,1,1,0);
        render.LoadTexture(13367,192,-1,904,540,0);render.TiledSurfaceEdgeLength=64;
        Check(pivot.Draws[0].X==635&&pivot.Draws[0].Y==201&&pivot.Draws[0].Width==56&&
            Math.Abs(pivot.Draws[0].Left-120)<0.0001,"immutable record/matrix survives mutation and retirement");
        Check(pivot.Sources[0].SourceId==13366&&pivot.Sources[0].Width==1100,
            "source identity survives slot retirement");
        render.TryGetTexture(197,out var replacement);
        Check(pivot.Target.Width==64&&pivot.Target.Height==512&&
            !ReferenceEquals(pivot.Target.Lifetime,replacement.Lifetime),
            "retained target identity cannot publish into reused slot");
        Check(pivot.DivisionSize==128&&pivot.Draws[0].DividedFragments.Count==4&&
            pivot.Sources[0].LoadMode==1,"source reload cannot replace submitted child geometry");
        Check(vm.RandomState==beforeRng&&owner.ClockB56C==1234&&owner.ManagerPassActive,
            "capture adds no RNG/time and does not consume manager force/pending");
        Check(beforeRevision<render.Revision,"fixture mutation occurred independently of capture");
        File.WriteAllText(Path.Combine(output,"native-static-range-capture.json"),JsonSerializer.Serialize(
            new{status="PASS",checks,scope="immutable static selected-target inputs; not raster/full manager/production activation",
                authoredOffset="0x9CC8",target=197,clearArgb=0,source=13366},new JsonSerializerOptions{WriteIndented=true}));
    }
}
