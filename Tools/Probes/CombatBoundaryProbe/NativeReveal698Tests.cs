using System.Text.Json;
using Kamidori.Scripting;
internal static class NativeReveal698Tests
{
 private sealed class Host:ISys4NativeTargetTransitionHost
 {
  internal readonly List<string> Calls=new();internal readonly List<uint> ScratchAlpha=new();
  public int Device9D738=>1;public int OuterCompositeB61C=>1;public int SelectedTargetB548=>-1;
  public (int Width,int Height) ReadSourceSize(int id){Calls.Add("size"+id);return(800,600);}
  public void BeginDevice()=>Calls.Add("begin");public void SaveAndResetOuterMatrix()=>Calls.Add("save");
  public void Draw(int id,Sys4NativeSourceRectangle r,float x,float y,uint argb){Calls.Add("draw"+id+":"+argb.ToString("X8"));if(id==32)ScratchAlpha.Add(argb>>24);if(r.Left!=0||r.Top!=0||r.Right!=800||r.Bottom!=576||x!=0||y!=0)throw new Exception("Native reveal rectangle/origin");}
  public void RestoreOuterMatrix()=>Calls.Add("restore");public void EndDevice()=>Calls.Add("end");public void Present()=>Calls.Add("present");
  public void ReportSizeMismatch(int s,int sw,int sh,int d,int dw,int dh)=>throw new Exception("No second-source lookup in mode0");
  public bool CreateTarget(int id,int w,int h){Calls.Add("create"+id);return id==32&&w==800&&h==576;}
  public bool FillTarget(int id,Sys4NativeSourceRectangle r,uint rgb,int alpha){Calls.Add("fill"+id);return id==32&&rgb==0&&alpha==255;}
  public bool ReleaseTarget(int id){Calls.Add("release"+id);return id==32;}
 }
 internal static void Run(string root,string output)
 {
  int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception("NativeReveal698: "+why);}
  var h=new Host();var t=new Sys4NativeTargetTransition(h,1024,576);bool refused=false;try{t.Advance(0);}catch(InvalidOperationException){refused=true;}Check(refused,"default mode word does not admit unprepared reveal");
  t.SetupReveal698(2,16);Check(t.Mode1FBC==0&&t.Source1FC0==2&&t.Destination1FC4==-1&&t.Alpha1FB8==255&&t.FrameCount==1,"mode0 distinct from context progress5");
  Check(string.Join("|",h.Calls)=="size2|begin|save|create32|fill32|draw32:FFFFFFFF|restore|end|present","native setup ordering: black scratch before first Present");
  h.ScratchAlpha.Clear();int frames=0;bool pending;
  do{h.Calls.Clear();pending=t.Advance(0);frames++;Check(h.Calls.Take(7).SequenceEqual(new[]{"begin","save","draw2:FFFFFFFF","draw32:"+((uint)(Math.Max(0,255-(frames-1)*16))<<24|0xFFFFFFu).ToString("X8"),"restore","end","present"}),"draw order and alpha");}while(pending&&frames<32);
  Check(frames==16&&t.FrameCount==18&&t.Alpha1FB8==-1,"native subtract-after-draw and completion frames");
  Check(h.ScratchAlpha.SequenceEqual(Enumerable.Range(0,16).Select(i=>(uint)(255-16*i))),"descending alpha transcript255..15");
  Check(h.Calls.Skip(7).SequenceEqual(new[]{"begin","save","draw2:FFFFFFFF","restore","end","present","release32"}),"opaque completion and scratch retirement");
  h=new Host();t=new Sys4NativeTargetTransition(h,1024,576);t.SetupReveal698(2,16);Check(t.Advance(3)&&t.Alpha1FB8==191,"ticks3 subtract48 then16");Check(!t.Advance(100)&&t.Alpha1FB8==-16,"clamped0 then step decrement completion");
  h=new Host();t=new Sys4NativeTargetTransition(h,1024,576);t.SetupReveal698(2,1);Check(!t.Advance(0x10000000)&&t.Alpha1FB8==-1,"native large effect-skip ticks step1");
  h=new Host();t=new Sys4NativeTargetTransition(h,1024,576);t.SetupReveal698(2,16);Check(t.Advance(0x10000000)&&t.Alpha1FB8==239,"native int32 tick multiplication wrap step16");
  File.WriteAllText(Path.Combine(output,"native-reveal.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Synthetic transcription of pinned41AA70/43A780 mode0/43B180 success path, rectangle/ordering/alpha/completion/wrap. No original runtime oracle, software/window path or full opcode acceptance."},new JsonSerializerOptions{WriteIndented=true}));
 }
}
