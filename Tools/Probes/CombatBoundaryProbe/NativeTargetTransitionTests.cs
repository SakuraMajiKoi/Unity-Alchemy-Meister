using System.Text.Json;
using Kamidori.Scripting;

// Synthetic transcription checks for the native case4 transition owner
// (0041AE80 interval/step, 0043A780 setup, 0043B180 frames, 0043A3D0 skip).
internal static class NativeTargetTransitionTests
{
    private sealed class Host : ISys4NativeTargetTransitionHost
    {
        internal readonly List<string> Calls=new();
        internal readonly Dictionary<int,(int,int)> Sizes=new();
        public int Device9D738 {get;set;}=1;
        public int OuterCompositeB61C {get;set;}=1;
        public int SelectedTargetB548 {get;set;}=-1;
        public (int Width,int Height) ReadSourceSize(int id){Calls.Add("size"+id);return Sizes[id];}
        public void BeginDevice()=>Calls.Add("begin");
        public void SaveAndResetOuterMatrix()=>Calls.Add("save");
        public void Draw(int id,Sys4NativeSourceRectangle r,float x,float y,uint argb)=>Calls.Add($"draw{id}:{r.Left},{r.Top},{r.Right},{r.Bottom}@{x},{y}:{argb:X8}");
        public void RestoreOuterMatrix()=>Calls.Add("restore");
        public void EndDevice()=>Calls.Add("end");
        public void Present()=>Calls.Add("present");
        public void ReportSizeMismatch(int s,int sw,int sh,int d,int dw,int dh)=>Calls.Add($"mismatch{s}:{sw}x{sh}/{d}:{dw}x{dh}");
    }

    internal static void Run(string output)
    {
        var checks=0;void Check(bool value,string label){checks++;if(!value)throw new InvalidOperationException("Native target transition: "+label);}
        // 0041AE80: arg3<0x41 keeps the raw (signed) duration and step16; otherwise signed /16 and step1.
        foreach(var (d,i,s) in new[]{(0,0,16),(30,30,16),(64,64,16),(65,4,1),(0x50,5,1),(-17,-17,16),(int.MinValue,int.MinValue,16),(int.MaxValue,0x7FFFFFF,1)})
            Check(Sys4NativeTargetTransition.Interval(d)==i&&Sys4NativeTargetTransition.StepFor(d)==s,$"interval/step for {d}");

        var host=new Host();host.Sizes[1]=(1024,576);host.Sizes[2]=(1024,576);
        var t=new Sys4NativeTargetTransition(host,1024,576);
        t.Start(1,2,30,1000);
        Check(t.Timer.Duration==30&&t.Step2028==16&&t.Alpha1FB8==1&&t.Mode1FBC==4&&t.Source1FC0==1&&t.Destination1FC4==2&&t.FrameCount==1,"setup state");
        Check(string.Join("|",host.Calls)=="size1|size2|begin|save|draw1:0,0,1024,576@0,0:FFFFFFFF|restore|end|present","0043A780 setup order:source dims,destination dims,opaque source frame");
        var alphas=new List<int>();
        for(var n=0;n<64;n++)
        {
            host.Calls.Clear();var before=t.Alpha1FB8;
            var pending=t.Advance(0);
            var drawAlpha=Math.Min(before,0xFF);
            Check(host.Calls.Take(7).SequenceEqual(new[]{"begin","save","draw1:0,0,1024,576@0,0:FFFFFFFF",$"draw2:0,0,1024,576@0,0:{(uint)(drawAlpha<<24)|0xFFFFFFu:X8}","restore","end","present"}),"0043B180 cross-fade frame order");
            alphas.Add(drawAlpha);
            if(!pending)
            {
                Check(host.Calls.Skip(7).SequenceEqual(new[]{"begin","save","draw2:0,0,1024,576@0,0:FFFFFFFF","restore","end","present"}),"completion frame draws opaque destination");
                break;
            }
            Check(host.Calls.Count==7,"pending frame has no completion draw");
        }
        Check(alphas.SequenceEqual(Enumerable.Range(0,16).Select(k=>1+16*k))&&t.Alpha1FB8==257&&t.FrameCount==18,"step16 alpha 1..241 then opaque completion (18 frames)");

        // Ticks scale the alpha before drawing; >0x100 clamps to 0x100 (draw 0xFF).
        host.Calls.Clear();var late=new Sys4NativeTargetTransition(host,1024,576);late.Start(1,2,30,0);
        Check(late.Advance(3)&&late.Alpha1FB8==65,"ticks3 draws alpha49 then stores65");
        Check(!late.Advance(100)&&late.Alpha1FB8==0x110,"clamp to 0x100 then +16 completes");
        // EffectSkipOnClick forces 0x10000000 ticks: step16 wraps (1+16*2^28 == 1), step1 clamps.
        host.Calls.Clear();var wrap=new Sys4NativeTargetTransition(host,1024,576);wrap.Start(1,2,30,0);
        Check(wrap.Advance(0x10000000)&&wrap.Alpha1FB8==17,"step16 skip ticks wrap to alpha1 (native 32-bit) and stay pending");
        host.Calls.Clear();var slow=new Sys4NativeTargetTransition(host,1024,576);slow.Start(1,2,0x80,0);
        Check(slow.Step2028==1&&slow.Timer.Duration==8&&!slow.Advance(0x10000000)&&slow.Alpha1FB8==0x101,"step1 skip ticks clamp and complete");

        // Size mismatch is reported and setup continues; rectangle uses the source dims clipped by region.
        host.Calls.Clear();host.Sizes[3]=(800,600);host.Sizes[4]=(640,480);
        var mis=new Sys4NativeTargetTransition(host,1024,576);mis.Start(3,4,30,0);
        Check(host.Calls[2]=="mismatch3:800x600/4:640x480"&&host.Calls.Contains("draw3:0,0,800,576@0,0:FFFFFFFF")&&mis.FrameCount==1,"mismatch reported, source rect min(region,size), setup continues");

        // 0043A3D0 skip: destination drawn opaque with destination dims; negative window target fails closed.
        host.Calls.Clear();var skip=new Sys4NativeTargetTransition(host,1024,576);skip.DrawSkipped(2);
        Check(string.Join("|",host.Calls)=="begin|save|size2|draw2:0,0,1024,576@0,0:FFFFFFFF|restore|end|present","0043A3D0 skip order");
        var threw=false;try{skip.DrawSkipped(-1);}catch(NotSupportedException){threw=true;}Check(threw,"skip to window target0x20 fails closed");
        threw=false;try{new Sys4NativeTargetTransition(host,1024,576).Advance(0);}catch(InvalidOperationException){threw=true;}Check(threw,"advance without case4 setup fails closed");

        foreach(var (device,outer,selected) in new[]{(0,1,-1),(1,0,-1),(1,1,2)})
        {
            var h=new Host{Device9D738=device,OuterCompositeB61C=outer,SelectedTargetB548=selected};h.Sizes[1]=(4,4);h.Sizes[2]=(4,4);
            threw=false;try{new Sys4NativeTargetTransition(h,4,4).Start(1,2,30,0);}catch(NotSupportedException){threw=true;}
            Check(threw&&h.Calls.Count==0,$"unmodelled device {device}/{outer}/{selected} fails closed before any native call");
        }
        File.WriteAllText(Path.Combine(output,"native-target-transition-tests.json"),JsonSerializer.Serialize(new{status="PASS",checks,
            scope="Synthetic transcription of 0041AE80 interval/step, 0043A780 case4 setup, 0043B180 alpha frames/clamp/wrap, 0043A3D0 skip and fail-closed device branches; no physical device or pixel claim"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
