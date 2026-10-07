using System.Text.Json;
using Kamidori.Scripting;

// Diagnostic capture of an actual VM producer. The isolated successful manager
// fixture is not a claim that production has performed native BeginScene.
internal sealed class NativeRangePresentationReview
{
    private readonly List<object> captures=new();
    private readonly NativeRangeSourcePixels payloads;
    private (Sys4TextureRecord Target,int CountBefore,string Owner,int Offset)? explicitClear;
    internal NativeRangePresentationReview(Kamidori.Vfs.IReadOnlyVfs vfs,string output)
    {payloads=new NativeRangeSourcePixels(vfs,output);}
    internal void Before(Sys4Vm vm,string owner,Sys4VmInstructionEvent item)
    {
        if(item.Instruction.Opcode==0x20E)
        {
            explicitClear=vm.RenderState.CurrentRenderTargetId is int id&&vm.RenderState.TryGetTexture(id,out var texture)
                ? (texture,vm.RenderState.ClearCount,owner,item.Instruction.ByteOffset):null;
            return;
        }
        if(item.Instruction.Opcode!=0x222)return;
        if(owner!="BTL.BIN"){explicitClear=null;return;}
        var instruction=item.Instruction;
        if(instruction.ByteOffset!=0x9CC8||instruction.Argument(0).RawValue!=90000||
            instruction.Argument(1).RawValue!=4)
            throw new InvalidOperationException("Reached BTL range producer changed.");
        var rng=vm.RandomState;var draws=vm.RandomModuloCount;
        var revision=vm.RenderState.Revision;
        var clock=unchecked((uint)vm.TimerState.VirtualTimeMilliseconds);
        var manager=new Sys4NativeGraphicsWaitState();manager.ObserveClock(clock);
        if(!manager.BeginManager(true))throw new InvalidOperationException("Isolated range capture begin failed.");
        var result=Sys4NativeStaticRangeCapture.Capture(vm.RenderState,vm.SceneEntityState,manager,clock,90000,4)!;
        if(result.TargetId!=197||result.Width!=64||result.Height!=512||result.TargetKind!=1||
            result.Sources.Any(s=>s.Id!=192||s.SourceId!=13366))
            throw new InvalidOperationException("Reached BTL gauge source/target differs from authored declarations.");
        var clear=explicitClear??throw new InvalidOperationException("Reached gauge replay requires observed explicit20E;222 does not clear.");
        if(!ReferenceEquals(clear.Target.Lifetime,result.Target.Lifetime)||clear.Target.Generation!=result.Target.Generation||
            vm.RenderState.ClearCount!=clear.CountBefore+1||vm.RenderState.LastClearedRenderTargetId!=result.TargetId)
            throw new InvalidOperationException("Explicit gauge clear belongs to another target/lifetime or was not executed exactly once.");
        explicitClear=null;
        if(vm.RandomState!=rng||vm.RandomModuloCount!=draws||vm.RenderState.Revision!=revision||
            unchecked((uint)vm.TimerState.VirtualTimeMilliseconds)!=clock)
            throw new InvalidOperationException("Diagnostic range capture changed live VM.");
        foreach(var source in result.Sources)payloads.Retain(source);
        captures.Add(new{offset="0x9CC8",clock,target=result.TargetId,result.Width,result.Height,
            result.TargetKind,ClearArgb=(uint)0,
            explicitClear=new{script=clear.Owner,offset=$"0x{clear.Offset:X}",clearCount=vm.RenderState.ClearCount},
            selectedRange=new{first=90000,count=4},
            divisionSize=result.DivisionSize,
            configuredView=new{first=vm.FieldRenderState.ViewFirst,count=vm.FieldRenderState.ViewSecond,
                end=unchecked(vm.FieldRenderState.ViewFirst+vm.FieldRenderState.ViewSecond),
                appliesToCapturedRecords=result.Draws.Any(d=>vm.FieldRenderState.ViewFirst<=d.ObjectId&&
                    d.ObjectId<unchecked(vm.FieldRenderState.ViewFirst+vm.FieldRenderState.ViewSecond))},
            sources=result.Sources.Select(s=>new{s.Id,s.SourceId,s.Width,s.Height,s.LoadMode,s.ColorKey,s.Generation}),
            records=result.Draws.Select(d=>new{d.ObjectId,d.TextureId,d.X,d.Y,d.Width,d.Height,
                d.Argb,d.BlendMode,d.Left,d.Top,m11=d.Matrix.M11,m12=d.Matrix.M12,
                m21=d.Matrix.M21,m22=d.Matrix.M22,
                divided=d.DividedFragments
                    .Select(f=>new{f.TileIndex,f.TileWidth,f.TileHeight,f.X,f.Y,f.Width,f.Height,f.OffsetX,f.OffsetY}).ToArray()
                }).ToArray()});
    }
    internal void Write(string output,bool requireReached)
    {
        if(requireReached&&captures.Count==0)throw new InvalidOperationException("Animated BTL selected-target producer not reached.");
        payloads.Write();
        File.WriteAllText(Path.Combine(output,"native-range-presentation-inputs.json"),
            JsonSerializer.Serialize(new{status=captures.Count>0?"CAPTURED":"NOT_REACHED",
                scope="Actual authored producer; isolated immutable manager fixture, no production raster/timing acceptance",
                count=captures.Count,captures},new JsonSerializerOptions{WriteIndented=true}));
    }
}
