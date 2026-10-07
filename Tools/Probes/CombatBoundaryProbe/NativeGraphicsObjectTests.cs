using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeGraphicsObjectTests
{
    internal static void Run(Sys4Header header,string output)
    {
        var checks=0;
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Native graphics object: "+name);}
        static Sys4Argument L(int value)=>new(0,unchecked((uint)value));
        var script=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0x1FB,"draw",new[]{L(42),L(3),L(1),L(2),L(30),L(40),L(50),L(60)}),
            new Sys4Instruction(128,0x220,"translate",new[]{L(42),L(100),L(200),L(0),L(0),L(0)}),
            new Sys4Instruction(180,0xC8,"wait",new[]{L(16)}),
            new Sys4Instruction(192,0x1FB,"rebind",new[]{L(42),L(4),L(3),L(4),L(50),L(60),L(70),L(80)}),
            new Sys4Instruction(260,2,"end",Array.Empty<Sys4Argument>())},264);
        var vm=new Sys4Vm();vm.StartRootScript(script,"GRAPHICS_TEST.BIN");
        vm.SceneEntityState.ApplyPresentation1FF(42,new Sys4RawVector3(BitConverter.SingleToInt32Bits(-1024),0,0));
        vm.SceneEntityState.SetScalar(42,1); // Scalar alone must not activate a graphics record.
        Check(!vm.SceneEntityState.ApplyTransform220(42,0,200,default),"inactive graphics object rejects channel despite nonzero scalar");
        var trace=vm.StepFrame();
        Check(trace.StopReason==Sys4VmStopReason.Waiting,"actual draw/channel opcodes reach authored wait");
        Check(vm.RenderState.TryGetLayer(42,out var layer)&&(layer.NativeFlags&1)!=0,"draw activates retained object");
        Check(vm.SceneEntityState.TryGetTransform(42,out var transform)&&transform.NativeFlag2,"220 accepts drawn object without scalar activation join");
        vm.SceneEntityState.UpdateAnimations(1000);vm.SceneEntityState.UpdateAnimations(1099);
        vm.SceneEntityState.TryGetEffectiveTranslation(42,out var before);
        Check(BitConverter.Int32BitsToSingle(before.X)==-1024,"authored delay preserves offscreen base");
        vm.SceneEntityState.UpdateAnimations(1200);vm.SceneEntityState.TryGetEffectiveTranslation(42,out var middle);
        Check(BitConverter.Int32BitsToSingle(middle.X)==-512,"midpoint uses authored base/target and delay/duration");
        vm.SceneEntityState.UpdateAnimations(1300);vm.SceneEntityState.TryGetEffectiveTranslation(42,out var settled);
        Check(BitConverter.Int32BitsToSingle(settled.X)==0&&!transform.NativeFlag2,"native completion stores target and clears active channel");
        vm.RenderState.ApplyLayerProperty203(42,1,80,0x123456);
        vm.RenderState.ApplyLayerProperty202(42,30,200,180,0xABCDEF);
        var flags=layer.NativeFlags;var color=layer.NativeField60Argb;var target=layer.NativeField64Argb;
        vm.RenderState.Draw(42,4,3,4,50,60,70,80);vm.RenderState.TryGetLayer(42,out var rebound);
        Check(ReferenceEquals(layer,rebound)&&rebound.NativeFlags==flags,"rebind preserves object identity and active animation flags");
        Check(rebound.NativeColorAnimationActive&&rebound.NativeField60Argb==color&&rebound.NativeField64Argb==target&&rebound.NativeField30==1,
            "rebind preserves color/blend/target channel");
        Check(rebound.TextureId==4&&rebound.X==3&&rebound.Y==4&&rebound.Width==50&&rebound.Height==60&&rebound.OffsetX==70&&rebound.OffsetY==80,
            "rebind changes only native binding/rectangle/position");
        var copy=new Sys4Vm();copy.RenderState.Draw(1,3,0,0,10,10,0,0);copy.RenderState.CopyLayer(1,2);
        Check(copy.SceneEntityState.ApplyTransform220(2,0,100,default),"copied active graphics object owns animation gate");
        copy.RenderState.InvalidateLayers(2,1);
        Check(!copy.SceneEntityState.ApplyTransform220(2,0,100,default),"retired graphics object rejects later channel");
        var coupled=new Sys4Vm();coupled.RenderState.Draw(3,2,0,0,10,10,0,0);
        coupled.SceneEntityState.ApplyPresentation1FF(3,new Sys4RawVector3(BitConverter.SingleToInt32Bits(-100),0,0));
        coupled.SceneEntityState.ApplyTransform220(3,0,200,default);
        coupled.RenderState.UpdateAnimations(1000);coupled.SceneEntityState.UpdateAnimations(1000);
        coupled.RenderState.TryGetLayer(3,out var coupledLayer);coupled.SceneEntityState.TryGetTransform(3,out var coupledTransform);
        Check(coupledLayer.NativeField34==1000&&coupledTransform.NativeField34==1000&&(coupledLayer.NativeFlags&2)!=0,"translation owns same record clock and finite bit");
        coupled.RenderState.ApplyLayerProperty202(3,0,50,0,0xFFFFFF);
        Check(coupledTransform.NativeField34==0,"starting color resets pending translation timestamp");
        coupled.RenderState.UpdateAnimations(1100);coupled.SceneEntityState.UpdateAnimations(1100);
        coupled.RenderState.UpdateAnimations(1150);coupled.SceneEntityState.UpdateAnimations(1150);
        coupled.SceneEntityState.TryGetEffectiveTranslation(3,out var quarter);
        Check(!coupledLayer.NativeColorAnimationActive&&coupledTransform.NativeFlag2&&coupledLayer.NativeField34==1100&&
            BitConverter.Int32BitsToSingle(quarter.X)==-75,"short color completion preserves longer movement clock");
        coupled.RenderState.ApplyLayerProperty239(3,0,400,4,2,3);
        coupled.RenderState.UpdateAnimations(1200);coupled.SceneEntityState.UpdateAnimations(1200);
        coupled.RenderState.UpdateAnimations(1400);coupled.SceneEntityState.UpdateAnimations(1400);
        Check(!coupledTransform.NativeFlag2&&coupledLayer.NativeAtlasAnimationActive&&coupledLayer.NativeField34==1200&&
            (coupledLayer.NativeFlags&2)!=0,"short movement completion preserves longer atlas clock");
        coupled.RenderState.UpdateAnimations(1600);coupled.SceneEntityState.UpdateAnimations(1600);
        Check(coupledLayer.NativeField34==0&&(coupledLayer.NativeFlags&2)==0,"last finite channel clears shared start and flag");
        coupled.SceneEntityState.ApplyTransform220(3,0,400,default);
        coupled.SceneEntityState.ApplyPresentation1FD(3,new Sys4RawVector3(BitConverter.SingleToInt32Bits(50),0,0));
        coupled.SceneEntityState.ApplyPresentation1FE(3,default,0,0);
        coupled.SceneEntityState.WriteNativeField2D0(3,1);
        coupled.SceneEntityState.WriteVector(3,default,true);
        coupled.RenderState.InvalidateLayers(3,1);coupled.SceneEntityState.InvalidateLayerScaleRange(3,1);
        coupled.RenderState.Draw(3,2,0,0,10,10,0,0);
        Check(!coupled.SceneEntityState.TryGetTransform(3,out _)&&!coupled.SceneEntityState.TryGetNativeField2D0(3,out _)&&
            !coupled.SceneEntityState.TryGetWrittenSecondaryVector(3,out _),"whole native record retirement removes channels, detach word and written position");
        coupled.SceneEntityState.TryGetEffectiveTranslation(3,out var newBase);
        Check(newBase.X==0&&newBase.Y==0&&newBase.Z==0,"reused object does not inherit old entrance base");
        foreach(var first in new[]{0,52000,int.MaxValue-2,int.MinValue})
        foreach(var count in new[]{-3,0,1,2,10,100000})
        {
            var nativeCount=count>1?count:1;
            var ids=new[]{unchecked(first-1),first,unchecked(first+1),unchecked(first+nativeCount-1),unchecked(first+nativeCount),42}.Distinct().ToArray();
            var sparse=new Sys4SceneEntityState();
            foreach(var id in ids)
            {
                sparse.SetScalar(id,1);sparse.WriteVector(id,default,true);sparse.WriteNativeField2D0(id,1);
                sparse.ApplyPresentation1FF(id,new Sys4RawVector3(BitConverter.SingleToInt32Bits(100),0,0));
                sparse.ApplyTransform220(id,0,500,default);
            }
            sparse.PrepareRetirementStorage();
            var allocatedBefore=GC.GetAllocatedBytesForCurrentThread();sparse.InvalidateLayerScaleRange(first,count);
            Check(GC.GetAllocatedBytesForCurrentThread()==allocatedBefore,"prepared sparse/dense retirement allocates no arrays or key views");
            foreach(var id in ids)
            {
                //843C0 compares signed32 first against wrapping signed32 end.
                // Independent widened arithmetic spells out that exact wrap.
                var end=(int)((uint)((long)first+count)&0xffffffffL);
                var removed=count<=1?id==first:first<end&&id>=first&&id<end;
                Check(sparse.TryGet(id,out _)==!removed&&sparse.TryGetTransform(id,out _)==!removed&&
                    sparse.TryGetNativeField2D0(id,out _)==!removed&&sparse.TryGetWrittenSecondaryVector(id,out _)==!removed,
                    "optimized retirement matches independent signed native end comparison");
                sparse.TryGetEffectiveTranslation(id,out var retained);
                Check(retained.X==(removed?0:BitConverter.SingleToInt32Bits(100)),"optimized range preserves outside bases and clears selected bases");
            }
        }
        File.WriteAllText(Path.Combine(output,"native-graphics-object-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,scope="Kamidori004855E0 retained binding and00485A40 graphics active-bit gate; authored entrance delay/midpoint/settled state",
            nativeVisualParity=false,remaining="temporal rendered/native comparison, graphics record copies, detached/ambient managers and full native wait policy"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
