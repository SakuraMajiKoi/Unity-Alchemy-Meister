using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using Kamidori.Scripting;
internal static class PreparedNativeDirectTextTests
{
 internal static void Run(string fixture,string output,Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,
  Sys4PreparedNativeSurfaceWriter writer,Sys4PreparedTargetRaster raster,Sys4PreparedRecordRasterHost host,
  Sys4NativeRecordMatrices record,Func<bool> compose,Action<int,Sys4Argument[]> command,byte[] frame,byte[] expectedFrame)
 {
  var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var capture=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
  var draws=File.ReadAllBytes(Path.Combine(fixture,"draw-input.bin"));var pixels=File.ReadAllBytes(Path.Combine(fixture,"draw-oracle.bin"));var states=File.ReadAllBytes(Path.Combine(fixture,"state-oracle.bin"));
  if(input.Length!=14852||!capture.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin")))||draws.Length!=4+2048*48||pixels.Length!=4+2048*16384||states.Length!=4+2048*32)throw new InvalidOperationException("Complete independent direct text fixture required.");
  var checks=0;var pixelChecks=0;var rendered=0;var captureAt=4;var row=0;var calls=0;var rng=vm.RandomState;
  var oldDirect=vm.TextState.DirectDrawCount;var oldNumeric=vm.TextState.NumericDrawCount;var oldScene=vm.RenderState.TextDrawCommands.Count;
  var bounds=new Sys4NativeSourceRectangle(3,2,61,62);var seed=new byte[16384];var actual=new byte[16384];var times=new double[128*128];var timeAt=0;
  var slowProfile=-1;var slowSample=-1;var slowTotalTicks=0L;var slowTextTicks=0L;var slowNumericTicks=0L;var slowComposeTicks=0L;
  void Check(bool yes,string why){checks++;if(!yes)throw new InvalidOperationException("Prepared native direct text: "+why);}
  Sys4Argument L(int value)=>new Sys4Argument(0,unchecked((uint)value));
  void ResetSeed(){for(var p=0;p<4096;p++){seed[p*4]=(byte)(p*29);seed[p*4+1]=(byte)(p*13);seed[p*4+2]=(byte)(p*7);seed[p*4+3]=(byte)(p%4==0?0:p%4==1?1:p%4==2?127:255);}}
  for(var profile=0;profile<128;profile++)
  {
   var start=4+profile*116;int I(int offset)=>BitConverter.ToInt32(input,start+offset);
   var raw=new byte[60];var previous=new byte[20];Buffer.BlockCopy(input,start,raw,0,60);Buffer.BlockCopy(input,start+96,previous,0,20);
   var baseAscent=BitConverter.ToInt32(capture,captureAt);var referenceAscent=BitConverter.ToInt32(capture,captureAt+4);var referenceAdvance=BitConverter.ToInt32(capture,captureAt+8);
   var space=BitConverter.ToInt32(capture,captureAt+12);var full=BitConverter.ToInt32(capture,captureAt+16);captureAt+=20;
   var baseFont=Sys4PreparedNativeFont.Prepare(raw,new uint[]{0x20,0x8140},new[]{0});calls+=baseFont.NativeCallCount;
   Check(baseFont.Ascent==baseAscent&&baseFont.GetGlyph(0x20,0).TextExtent.Width==space&&baseFont.GetGlyph(0x8140,0).TextExtent.Width==full,"independent base ascent/blank extents");
   var referenceRaw=new byte[60];Buffer.BlockCopy(BitConverter.GetBytes(-I(60)),0,referenceRaw,0,4);Buffer.BlockCopy(BitConverter.GetBytes(-(I(60)/2)),0,referenceRaw,4,4);Buffer.BlockCopy(BitConverter.GetBytes(I(68)),0,referenceRaw,16,4);referenceRaw[23]=1;
   var referenceFace=Sys4TextEncoding.ShiftJis.GetBytes("ＭＳ ゴシック");Buffer.BlockCopy(referenceFace,0,referenceRaw,28,referenceFace.Length);
   var refFont=Sys4PreparedNativeFont.Prepare(referenceRaw,new uint[]{0x8c83},new[]{0});calls+=refFont.NativeCallCount;
   Check(refFont.Ascent==referenceAscent&&refFont.GetGlyph(0x8c83,0).AdvanceX==referenceAdvance,"independent reference ascent/advance");
   var packets=new Sys4PreparedNativeDirectGlyph[3];var chars=new uint[]{unchecked((uint)I(88)),0x30,0x8c83};
   for(var n=0;n<3;n++)
   {
    var branch=BitConverter.ToInt32(capture,captureAt);captureAt+=4;
    var packet=Sys4PreparedNativeDirectGlyph.Prepare(raw,I(60),I(64),I(68),I(72),I(76),unchecked((uint)I(80)),0,chars[n],I(92),previous);packets[n]=packet;calls+=packet.NativeCallCount;
    Check(packet.Character==chars[n]&&packet.MatchesBase(raw,I(60),I(64),0)&&packet.WritesCurrentReference==(I(64)==2&&branch==3),"prepared identity/current31424 write ownership");
    for(var b=0;b<80;b++)Check(packet.ReadByte(b)==capture[captureAt++],"independent selected raw/current geometry");
    var gm=packet.Glyph.CopyMetrics();for(var b=0;b<20;b++)Check(gm[b]==capture[captureAt++],"independent GGO metrics");
    Check((packet.Calibrated?1:0)==BitConverter.ToInt32(capture,captureAt),"native temporary calibration");captureAt+=4;
    var length=BitConverter.ToInt32(capture,captureAt);captureAt+=4;Check(packet.Glyph.BitmapLength939==length,"native bitmap length");
    for(var b=0;b<length;b++)Check(packet.Glyph.ReadBitmapByte939(b)==capture[captureAt++],"native bitmap");for(var b=0;b<length;b++)Check(packet.Glyph.ReadBitmapByte939(b,true)==capture[captureAt++],"native signed SAR bitmap");
   }
   vm.TextState.SetFontSize(I(60));var faceLength=Array.IndexOf(raw,(byte)0,28,32)-28;vm.TextState.SetFontFace(Sys4TextEncoding.ShiftJis.GetString(raw,28,faceLength));vm.TextState.SetFontWeightEnabled(I(68)==0?0:1);vm.TextState.SetNativeField313D0(I(64));vm.TextState.SetColor(false,0xca722f);vm.TextState.SetColor(true,0x17c593);
   var selectedFaceBytes=new byte[faceLength];Buffer.BlockCopy(raw,28,selectedFaceBytes,0,faceLength);var history=Sys4PreparedNativeFontFamilyHistory.PrepareBootstrap(selectedFaceBytes);var familyIndex=history.FindPrimary(selectedFaceBytes);Check(familyIndex==2,"native bootstrap face history resolves initial selected index");
   var shared=new Sys4PreparedNativeDirectTextState(vm,sources,packets,previous,99,99);Sys4PreparedNativeDirectText producer=null;string warmText=null;
   for(var effect=0;effect<4;effect++)for(var extent=0;extent<2;extent++)
   {
    vm.TextState.SetNativeField55C(effect);command(0x1a4,new[]{L(1),L(1)});
    producer=new Sys4PreparedNativeDirectText(vm,sources,writer,shared,baseFont,I(60),I(64),familyIndex,extent,(short)referenceAdvance,referenceAscent);
    if(effect==3)producer.PrepareEllipseProfile(Sys4PreparedNativeTextEllipse.Prepare(1,1,Sys4NativeWindowPrecision.Single24));vm.PrepareNativeTextCommands(producer);
    for(var opIndex=0;opIndex<2;opIndex++,row++)
    {
     var drawAt=4+row*48;int D(int field)=>BitConverter.ToInt32(draws,drawAt+field*4);
     Check(D(0)==profile&&D(1)==effect&&D(2)==extent&&D(3)==(opIndex==0?0x204:0x205),"complete ordered actual opcode fixture");
     ResetSeed();raster.PrepareMutableSource(92,64,64,seed);var token=raster.PreparedSource(92);var payload=host.PrepareSourcePayload(92,token,64);var geometry=sources.CaptureForSetup(64,64,64,bounds);host.BindSourcePayload(64,payload,geometry);writer.BindForSetup(64,geometry,payload);
     if(opIndex==0){var length=Array.IndexOf(draws,(byte)0,drawAt+16,32)-(drawAt+16);warmText=Sys4TextEncoding.ShiftJis.GetString(draws,drawAt+16,length);producer.PrepareString(warmText);vm.SetGlobalString(519,warmText);command(0x204,new[]{L(64),L(9),L(9),new Sys4Argument(5,519)});}
     else command(0x205,new[]{L(64),L(9),L(9),L(0),L(2),L(0x10001)});
     Check(shared.Native35598==0&&sources.TryReadLockedSourceB610(out var locked)&&locked==-1&&!token.WriteLocked,"whole source text unlock before publication");
     var stateAt=4+row*32;for(var b=0;b<20;b++)Check(shared.ReferenceByte(b)==states[stateAt+b],"live current31424 is updated only by native miss/ordinary tall branch");
     Check(shared.Native3147C==BitConverter.ToInt32(states,stateAt+20)&&shared.Cache.HistoricalInsertCount==BitConverter.ToInt32(states,stateAt+24)&&shared.Cache.NextSlot==BitConverter.ToInt32(states,stateAt+28),"shared native flag/cache miss/hit sequencing");
     raster.ReadSource(92,token,actual);for(var p=0;p<4096;p++){pixelChecks++;Check(actual.AsSpan(p*4,4).SequenceEqual(pixels.AsSpan(4+row*16384+p*4,4)),"exact source case="+row+" pixel="+p);}
     Buffer.BlockCopy(pixels,4+row*16384,seed,0,16384);raster.PrepareSource(93,64,64,64,seed);var referencePayload=host.PrepareSourcePayload(93,raster.PreparedSource(93),64);var referenceGeometry=sources.CaptureForSetup(65,64,64,bounds);host.BindSourcePayload(65,referencePayload,referenceGeometry);
     record.SetDraw(64,0,0,64,64,0,0,0);raster.Clear(2);Check(compose(),"actual text canonical range");raster.Read(2,frame);
     record.SetDraw(65,0,0,64,64,0,0,0);raster.Clear(2);Check(compose(),"oracle canonical range");raster.Read(2,expectedFrame);Check(frame.AsSpan().SequenceEqual(expectedFrame),"complete independent rendered frame");rendered++;
    }
   }
   Check(producer.DrawText(998,9,9,warmText)&&producer.DrawText(64,9,9,"")&&!producer.DrawText(64,9,9,"unprepared"),"missing/empty/unprepared paths retain bounded ownership");
   if(I(64)<=1)
   {
    var controlVersion=raster.PreparedSource(92).ContentVersion;var rejected=false;
    try{producer.DrawAnsi(64,9,9,new byte[]{9,0x30},2);}catch(NotSupportedException){rejected=true;}
    Check(rejected&&controlVersion==raster.PreparedSource(92).ContentVersion&&sources.TryReadLockedSourceB610(out var controlLock)&&controlLock==-1,"unrecovered configured controls gate before source/lock mutation");
   }
   if(profile==6)
   {
    var emptyPacket=Sys4PreparedNativeDirectGlyph.Prepare(raw,I(60),I(64),I(68),I(72),I(76),unchecked((uint)I(80)),0,0x82a0,I(92),previous);calls+=emptyPacket.NativeCallCount;
    Check(!emptyPacket.Glyph.HasBitmap,"retained native zero-bitmap failure fixture");
    var emptyState=new Sys4PreparedNativeDirectTextState(vm,sources,new[]{emptyPacket},previous,99,99);
    var emptyProducer=new Sys4PreparedNativeDirectText(vm,sources,writer,emptyState,baseFont,I(60),I(64),familyIndex,1,(short)referenceAdvance,referenceAscent);
    var beforeEmpty=raster.PreparedSource(92).ContentVersion;var emptyRejected=false;
    try{emptyProducer.DrawAnsi(64,9,9,new byte[]{0x82,0xa0},2);}catch(NotSupportedException){emptyRejected=true;}
    Check(emptyRejected&&beforeEmpty==raster.PreparedSource(92).ContentVersion&&emptyState.Native35598==99&&emptyState.Cache.HistoricalInsertCount==0,"zero-bitmap cache allocation gates before shared/source ownership changes");
   }
   var numeric=new byte[32];record.SetDraw(64,0,0,64,64,0,0,0);
   void Warm(){var x=9;if(!producer.DrawText(64,9,9,warmText)||!producer.FormatNumeric(0,2,0x10001,ref x,numeric,out var length)||!producer.DrawAnsi(64,x,9,numeric,length)||!compose())throw new InvalidOperationException("Direct prepared frame failed.");}
   for(var n=0;n<16;n++)Warm();var prepared=raster.SourcePreparationCount;var grids=host.PreparedPayloadCount;var allocated=GC.GetAllocatedBytesForCurrentThread();
   for(var n=0;n<128;n++){
    var before=Stopwatch.GetTimestamp();var x=9;
    if(!producer.DrawText(64,9,9,warmText))throw new InvalidOperationException("Direct prepared text failed.");
    var textDone=Stopwatch.GetTimestamp();
    if(!producer.FormatNumeric(0,2,0x10001,ref x,numeric,out var length)||!producer.DrawAnsi(64,x,9,numeric,length))throw new InvalidOperationException("Direct prepared numeric failed.");
    var numericDone=Stopwatch.GetTimestamp();
    if(!compose())throw new InvalidOperationException("Direct prepared composition failed.");
    var done=Stopwatch.GetTimestamp();var total=done-before;times[timeAt++]=total*1000.0/Stopwatch.Frequency;
    if(total>slowTotalTicks){slowTotalTicks=total;slowProfile=profile;slowSample=n;slowTextTicks=textDone-before;slowNumericTicks=numericDone-textDone;slowComposeTicks=done-numericDone;}
   }
   allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0&&prepared==raster.SourcePreparationCount&&grids==host.PreparedPayloadCount,"warm shared text/cache/formatter/source/range has zero allocation/upload/grid work");
   var version=raster.PreparedSource(92).ContentVersion;vm.TextState.SetFontSize(I(60)+1);Check(!producer.DrawText(64,9,9,warmText)&&version==raster.PreparedSource(92).ContentVersion,"changed raw profile gates before write");vm.TextState.SetFontSize(I(60));Check(!producer.DrawText(64,9,9,warmText),"restored value cannot revive stale epoch");
  }
  Array.Sort(times);
  if(times[times.Length-1]>16.67)
   File.WriteAllText(Path.Combine(output,"native-direct-text-stall-phases358.json"),"{\"profile\":"+slowProfile+",\"sample\":"+slowSample+",\"stopwatchFrequency\":"+Stopwatch.Frequency+",\"totalTicks\":"+slowTotalTicks+",\"textTicks\":"+slowTextTicks+",\"numericTicks\":"+slowNumericTicks+",\"composeTicks\":"+slowComposeTicks+"}");
  if(captureAt!=capture.Length||row!=2048||rendered!=2048||times[times.Length-1]>16.67)
   File.WriteAllText(Path.Combine(output,"native-direct-text-budget-failure322.json"),"{\"status\":\"FAIL\",\"captureBytes\":"+captureAt+",\"expectedCaptureBytes\":"+capture.Length+",\"rows\":"+row+",\"rendered\":"+rendered+",\"samples\":"+timeAt+",\"frameP95Ms\":"+times[(int)(times.Length*.95)].ToString("R",CultureInfo.InvariantCulture)+",\"frameMaxMs\":"+times[times.Length-1].ToString("R",CultureInfo.InvariantCulture)+",\"sortedFrameMs\":["+string.Join(",",Array.ConvertAll(times,t=>t.ToString("R",CultureInfo.InvariantCulture)))+"]}");
  Check(captureAt==capture.Length&&row==2048&&rendered==2048&&times[times.Length-1]<=16.67,"all native bytes/rendered cases and warm frame budgets covered");
  Check(vm.RandomState==rng&&vm.TextState.DirectDrawCount==oldDirect&&vm.TextState.NumericDrawCount==oldNumeric&&vm.RenderState.TextDrawCommands.Count==oldScene,"RNG and legacy text ownership preserved");
  File.WriteAllText(Path.Combine(output,"native-direct-text-tests.json"),"{\"status\":\"PASS\",\"cases\":2048,\"profiles\":128,\"checks\":"+checks+",\"pixels\":"+pixelChecks+",\"renderedComparisons\":"+rendered+",\"preparationGdiCalls\":"+calls+",\"samples\":"+timeAt+",\"allocationBytes\":0,\"activeGdiCalls\":0,\"activeUploadDelta\":0,\"activeGridDelta\":0,\"frameP95Ms\":"+times[(int)(times.Length*.95)].ToString("R",CultureInfo.InvariantCulture)+",\"frameMaxMs\":"+times[times.Length-1].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Actual204/205 captured direct modes0/1/2 effects0-3/base/reference baseline/blank spacing/shared geometry/flag/decorated cache/private GPU/full range frames versus independent owned x86/Python. Dynamic font startup/config/save/factory/native video/full gameplay acceptance remains separate.\"}");
 }
}
