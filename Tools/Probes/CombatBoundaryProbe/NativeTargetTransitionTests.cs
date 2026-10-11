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
        internal bool CreateResult=true,FillResult=true,ReleaseResult=true;
        public bool CreateTarget(int id,int w,int h){Calls.Add($"create{id}:{w}x{h}");return CreateResult;}
        public bool FillTarget(int id,Sys4NativeSourceRectangle r,uint rgb,int alpha){Calls.Add($"fill{id}:{r.Left},{r.Top},{r.Right},{r.Bottom}:{rgb:X6}/{alpha:X2}");return FillResult;}
        public bool ReleaseTarget(int id){Calls.Add("release"+id);return ReleaseResult;}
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

        // 0043A780 cases1/3 (0x22 black / 0x24 white): opaque source frame, then
        // create source0x20 at 2018/201C and fill it; 0043B180 blends 0x20 and
        // releases it (0047B6B0) after the opaque completion frame.
        foreach(var (mode,rgb) in new[]{(1,"000000"),(3,"FFFFFF")})
        {
            host.Calls.Clear();host.Sizes[5]=(1024,576);
            var fade=new Sys4NativeTargetTransition(host,1024,576);fade.StartFade(5,mode,80,0);
            Check(fade.Timer.Duration==5&&fade.Step2028==1&&fade.Alpha1FB8==1&&fade.Mode1FBC==mode&&fade.Source1FC0==5&&fade.Destination1FC4==-1&&fade.FrameCount==1,$"mode{mode} setup state (duration80 -> interval5 step1)");
            Check(string.Join("|",host.Calls)==$"size5|begin|save|draw5:0,0,1024,576@0,0:FFFFFFFF|restore|end|present|create32:1024x576|fill32:0,0,1024,576:{rgb}/FF","mode"+mode+" 0043A780 order:source dims,opaque source frame,create0x20,fill");
            var drawn=new List<int>();
            for(var n=0;n<512;n++)
            {
                host.Calls.Clear();var before=fade.Alpha1FB8;var pending=fade.Advance(0);var a=Math.Min(before,0xFF);drawn.Add(a);
                Check(host.Calls.Take(7).SequenceEqual(new[]{"begin","save","draw5:0,0,1024,576@0,0:FFFFFFFF",$"draw32:0,0,1024,576@0,0:{(uint)(a<<24)|0xFFFFFFu:X8}","restore","end","present"}),$"mode{mode} frame blends source0x20");
                if(!pending)
                {
                    Check(host.Calls.Skip(7).SequenceEqual(new[]{"begin","save","draw32:0,0,1024,576@0,0:FFFFFFFF","restore","end","present","release32"}),$"mode{mode} completion draws 0x20 opaque then releases it");
                    break;
                }
                Check(host.Calls.Count==7,$"mode{mode} pending frame has no completion/release");
            }
            Check(drawn.SequenceEqual(Enumerable.Range(1,255).Append(255))&&fade.Alpha1FB8==0x101&&fade.FrameCount==258,$"mode{mode} step1 alphas 1..255,255 then completion");
        }
        host.Calls.Clear();var small=new Sys4NativeTargetTransition(host,1024,576);host.Sizes[6]=(640,800);small.StartFade(6,3,30,0);
        Check(host.Calls.Contains("create32:640x576")&&host.Calls.Contains("fill32:0,0,640,576:FFFFFF/FF")&&small.Step2028==16,"fade target dims are min(region,source)");
        foreach(var which in new[]{"create","fill"})
        {
            var h=new Host{CreateResult=which!="create",FillResult=which!="fill"};h.Sizes[5]=(4,4);
            threw=false;try{new Sys4NativeTargetTransition(h,4,4).StartFade(5,3,30,0);}catch(NotSupportedException){threw=true;}
            Check(threw&&h.Calls.Contains("present"),$"{which} failure after the source present fails closed (native logging path)");
        }
        {
            var h=new Host{ReleaseResult=false};h.Sizes[5]=(4,4);var f=new Sys4NativeTargetTransition(h,4,4);f.StartFade(5,1,30,0);
            threw=false;try{f.Advance(100);}catch(NotSupportedException){threw=true;}
            Check(threw&&h.Calls[^1]=="release32","uncaptured 0x20 release ownership fails closed");
        }
        threw=false;try{new Sys4NativeTargetTransition(host,4,4).StartFade(5,2,30,0);}catch(ArgumentOutOfRangeException){threw=true;}Check(threw,"fade modes other than1/3 rejected");

        foreach(var (device,outer,selected) in new[]{(0,1,-1),(1,0,-1),(1,1,2)})
        {
            var h=new Host{Device9D738=device,OuterCompositeB61C=outer,SelectedTargetB548=selected};h.Sizes[1]=(4,4);h.Sizes[2]=(4,4);
            threw=false;try{new Sys4NativeTargetTransition(h,4,4).Start(1,2,30,0);}catch(NotSupportedException){threw=true;}
            Check(threw&&h.Calls.Count==0,$"unmodelled device {device}/{outer}/{selected} fails closed before any native call");
            threw=false;try{new Sys4NativeTargetTransition(h,4,4).StartFade(1,3,30,0);}catch(NotSupportedException){threw=true;}
            Check(threw&&h.Calls.Count==0,$"unmodelled device {device}/{outer}/{selected} fade fails closed before any native call");
        }
        File.WriteAllText(Path.Combine(output,"native-target-transition-tests.json"),JsonSerializer.Serialize(new{status="PASS",checks,
            scope="Synthetic transcription of 0041AE80/0041AB80/0041AD80 interval/step, 0043A780 case1/3/4 setup (source0x20 create/fill), 0043B180 alpha frames/clamp/wrap and 0x20 release, 0043A3D0 skip and fail-closed device/failure branches; no physical device or pixel claim"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
