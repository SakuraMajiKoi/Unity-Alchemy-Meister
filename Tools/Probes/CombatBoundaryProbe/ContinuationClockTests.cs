using Kamidori.Scripting;

internal static class ContinuationClockTests
{
    internal static void Run(Sys4Header header,string output)
    {
        var instructions=new List<Sys4Instruction>();var offset=0x3C;
        for(var n=0;n<700;n++)
        {instructions.Add(new Sys4Instruction(offset,0x55,"synthetic-move",new[]{new Sys4Argument(9,0),new Sys4Argument(0,(uint)n)}));offset+=20;}
        instructions.Add(new Sys4Instruction(offset,0xC8,"synthetic-authored-wait",new[]{new Sys4Argument(0,1)}));offset+=12;
        instructions.Add(new Sys4Instruction(offset,2,"synthetic-terminal",Array.Empty<Sys4Argument>()));
        var script=new Sys4Script(header,instructions,offset+4);
        Sys4Vm Ready()
        {
            var vm=new Sys4Vm();vm.StartRootScript(script,"continuation-clock");
            vm.RenderState.Draw(1,2,0,0,10,10,0,0);vm.RenderState.ApplyLayerProperty203(1,0,0,0xffffff);
            vm.RenderState.ApplyLayerProperty202(1,0,1000,255,0xffffff);
            vm.FieldRenderState.SetTimedDirectVector(0,1000,100,200,0);
            vm.RenderState.Draw(3,2,0,0,10,10,0,0);vm.SceneEntityState.ApplyPresentation1FF(3,default);
            vm.SceneEntityState.ApplyTransform220(3,0,1000,new Sys4RawVector3(BitConverter.SingleToInt32Bits(100),0,0));
            return vm;
        }
        var full=Ready();var sliced=Ready();var expected=full.StepFrame(1000);
        var first=sliced.StepFrame(500);sliced.RenderState.TryGetLayer(1,out var firstLayer);
        var firstArgb=firstLayer.PresentationArgb;var firstX=sliced.FieldRenderState.DirectXRaw;
        if(first.StopReason!=Sys4VmStopReason.StepLimit)throw new InvalidOperationException("Continuation fixture did not exhaust budget");
        var second=sliced.StepFrame(500);sliced.RenderState.TryGetLayer(1,out var secondLayer);
        full.RenderState.TryGetLayer(1,out var fullLayer);
        full.SceneEntityState.TryGetTransform(3,out var fullTransform);
        sliced.SceneEntityState.TryGetTransform(3,out var slicedTransform);
        if(second.StopReason!=Sys4VmStopReason.Waiting||expected.StopReason!=second.StopReason||
            second.StopByteOffset!=expected.StopByteOffset||second.ExecutedInstructionCount!=expected.ExecutedInstructionCount||
            secondLayer.PresentationArgb!=firstArgb||firstArgb!=fullLayer.PresentationArgb||
            sliced.FieldRenderState.DirectXRaw!=firstX||firstX!=full.FieldRenderState.DirectXRaw||
            fullTransform.NativeField34!=slicedTransform.NativeField34||slicedTransform.NativeField34!=0||
            sliced.TimerState.VirtualTimeMilliseconds!=full.TimerState.VirtualTimeMilliseconds||sliced.RandomState!=full.RandomState)
            throw new InvalidOperationException("Instruction continuation advanced animation or changed authored state");
        sliced.StepFrame(500); // First nonzero clock initializes native zero-sentinel start.
        sliced.TimerState.AdvanceHostTime(16);
        sliced.StepFrame(500);sliced.RenderState.TryGetLayer(1,out var nextLayer);
        if(nextLayer.PresentationArgb==firstArgb)throw new InvalidOperationException("Ordinary subsequent wait frame stopped animation");
        var field = new Sys4FieldRenderState();
        field.SetTimedDirectVector(0,100,100,200,0);
        field.UpdateAnimations(100);field.UpdateAnimations(150);
        if(BitConverter.Int32BitsToSingle(field.DirectXRaw)!=50f)throw new InvalidOperationException("FIELD midpoint clock mismatch");
        var writes=field.DirectVectorWriteCount;field.UpdateAnimations(150);
        if(field.DirectVectorWriteCount!=writes)throw new InvalidOperationException("Same-clock FIELD update dirtied projection");
        field.SetTimedNormalizedVector(0,100,200,200,100); // Resets shared timestamp, including pending direct channel.
        field.UpdateAnimations(175);field.UpdateAnimations(200);
        if(BitConverter.Int32BitsToSingle(field.DirectXRaw)!=25f)throw new InvalidOperationException("FIELD shared start reset mismatch");
        field.UpdateAnimations(275);
        if(BitConverter.Int32BitsToSingle(field.DirectXRaw)!=100f)throw new InvalidOperationException("FIELD completion mismatch");
        field.SetTimedDirectVector(0,0,999,999,0);field.UpdateAnimations(300);
        if(BitConverter.Int32BitsToSingle(field.DirectXRaw)!=100f)throw new InvalidOperationException("Zero duration incorrectly committed target");
        field.SetTimedDirectVector(-400,1000,999,999,0);field.UpdateAnimations(300);field.UpdateAnimations(350);
        if(BitConverter.Int32BitsToSingle(field.DirectXRaw)!=100f)throw new InvalidOperationException("Unsigned delayed clock wrap mismatch");
        var colors=new Sys4RenderState();colors.Draw(1,2,0,0,10,10,0,0);
        colors.ApplyLayerProperty203(1,0,255,0xffffff);colors.ApplyLayerProperty202(1,0,100,0,0xffffff);
        colors.UpdateAnimations(100);colors.UpdateAnimations(125);colors.TryGetLayer(1,out var descending);
        if((descending.PresentationArgb>>24)!=191)throw new InvalidOperationException("Native descending color weighted rounding mismatch");
        var atlas = new Sys4RenderState();atlas.Draw(5,2,10,20,8,6,0,0);
        atlas.ApplyLayerProperty239(5,20,100,4,2,3);
        atlas.UpdateAnimations(100);atlas.TryGetLayer(5,out var sprite);
        if(sprite.PresentationWidth!=8||sprite.PresentationX!=10)throw new InvalidOperationException("Atlas delayed first-frame retention mismatch");
        atlas.UpdateAnimations(145);
        if(sprite.PresentationX!=18||sprite.PresentationY!=20)throw new InvalidOperationException("Atlas frame-one crop mismatch");
        atlas.UpdateAnimations(195);
        if(sprite.PresentationX!=18||sprite.PresentationY!=26)throw new InvalidOperationException("Atlas frame-three crop mismatch");
        atlas.UpdateAnimations(220);
        if(sprite.X!=18||sprite.Y!=26||sprite.NativeAtlasAnimationActive)throw new InvalidOperationException("Atlas retained final base mismatch");
        atlas.Draw(6,2,0,0,8,6,0,0);atlas.ApplyLayerProperty239(6,20,100,4,2,0);
        atlas.UpdateAnimations(100);atlas.TryGetLayer(6,out var hidden);
        if(hidden.PresentationWidth!=0)throw new InvalidOperationException("Atlas pre-delay visibility mismatch");
        atlas.UpdateAnimations(220);
        if(hidden.Width!=0||hidden.Height!=0)throw new InvalidOperationException("Atlas completed zero-area crop mismatch");
        atlas.Draw(7,2,0,0,8,6,0,0);atlas.ApplyLayerProperty239(7,0,200,4,2,3);
        atlas.ApplyLayerProperty202(7,0,100,0,0xffffff);atlas.UpdateAnimations(100);atlas.UpdateAnimations(200);
        atlas.TryGetLayer(7,out var mixed);
        if(mixed.NativeColorAnimationActive||!mixed.NativeAtlasAnimationActive||mixed.NativeField34!=100)
            throw new InvalidOperationException("Atlas/color shared clock ownership mismatch");
        File.WriteAllText(Path.Combine(output,"continuation-clock.txt"),
            "PASS: sliced/unsliced700-instruction burst identical at authored wait; fade/scene/FIELD transforms unchanged during continuation; next ordinary tick still advances; absolute host clock advances projection; budget slices consume no time.\n");
    }
}

