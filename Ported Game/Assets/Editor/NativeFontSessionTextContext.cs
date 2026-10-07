using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using Kamidori.Scripting;
// Captures only owned GPU sources/targets. Never displays unknown text or imagery.
internal sealed class NativeFontSessionTextContext
{
 private readonly Sys4Vm vm;private readonly Sys4NativeSurfaceGeometryRegistry sources;private readonly Sys4PreparedNativeSurfaceWriter writer;
 private readonly Sys4PreparedTargetRaster raster;private readonly Sys4PreparedRecordRasterHost host;private readonly Sys4NativeRecordMatrices record;private readonly Func<bool> compose;
 private readonly Func<int,Sys4Argument[],Sys4VmTrace> execute;private readonly byte[] frame,referenceFrame,pixels,states,seed=new byte[16384],actual=new byte[16384];
 private readonly string output;private readonly Sys4NativeSourceRectangle bounds=new Sys4NativeSourceRectangle(3,2,61,62);
 private int rows,checks,pixelChecks,calls;private readonly double[] times=new double[32*128];private int timeAt;
 internal NativeFontSessionTextContext(string fixture,string output,Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedNativeSurfaceWriter writer,Sys4PreparedTargetRaster raster,Sys4PreparedRecordRasterHost host,Sys4NativeRecordMatrices record,Func<bool> compose,Func<int,Sys4Argument[],Sys4VmTrace> execute,byte[] frame,byte[] referenceFrame)
 {
  this.vm=vm;this.sources=sources;this.writer=writer;this.raster=raster;this.host=host;this.record=record;this.compose=compose;this.execute=execute;this.frame=frame;this.referenceFrame=referenceFrame;this.output=output;
  pixels=File.ReadAllBytes(Path.Combine(fixture,"draw-oracle.bin"));states=File.ReadAllBytes(Path.Combine(fixture,"state-oracle.bin"));
  if(pixels.Length!=4+1088*16384||states.Length!=4+1088*32)throw new InvalidOperationException("Complete font-transition rendered oracle required.");
 }
 private void Check(bool value,string label){checks++;if(!value)throw new InvalidOperationException("Native font/text binding: "+label);}
 internal Sys4PreparedNativeDirectGlyph[] PreparePackets(Sys4PreparedNativeFontGraph graph)
 {
  var result=new Sys4PreparedNativeDirectGlyph[graph.Count];
  for(var n=0;n<graph.Count;n++)
  {
   var node=graph.Node(n);var gm=new byte[20];for(var b=0;b<20;b++)gm[b]=node.Layout.ReadByte(336+b);
   result[n]=Sys4PreparedNativeDirectGlyph.Prepare(node.Layout.CopyRecord(0),node.Size,node.Aspect,node.Weight,node.CatalogIndex,node.CatalogPitch,unchecked((uint)node.Layout.ReadIntReferenceBox()),0,0x30,5,gm);calls+=result[n].NativeCallCount;
  }
  return result;
 }
 internal void Bind(Sys4PreparedNativeFontGraph graph,Sys4PreparedNativeFontSession owner,Sys4PreparedNativeDirectTextState shared)
 {
  for(var n=0;n<graph.Count;n++)
  {
   var node=graph.Node(n);var font=Sys4PreparedNativeFont.Prepare(node.Layout.CopyRecord(0),new uint[]{0x20,0x8140},new[]{0});calls+=font.NativeCallCount;
   var family=node.History.FindPrimary(Sys4TextEncoding.ShiftJis.GetBytes(node.Face));
   for(var effect=0;effect<4;effect++)
   {
    var profile=new Sys4PreparedNativeDirectText(vm,sources,writer,shared,font,node.Size,node.Aspect,family,0,node.Layout.ReferenceAdvance,node.Layout.ReferenceAscent,owner,n,effect);
    profile.PrepareString("00");if(effect==3)profile.PrepareEllipseProfile(Sys4PreparedNativeTextEllipse.Prepare(1,1,Sys4NativeWindowPrecision.Single24));owner.PrepareTextProfile(n,effect,profile);
   }
  }
  owner.SealTextProfiles();vm.PrepareNativeTextCommands(owner);
 }
 internal void Draw(Sys4PreparedNativeFontSession owner,Sys4PreparedNativeDirectTextState shared,int sequence,int stage)
 {
  for(var opIndex=0;opIndex<2;opIndex++,rows++)
  {
   Check(rows==(sequence*17+stage)*2+opIndex,"complete ordered native callback/draw sequence");
   for(var p=0;p<4096;p++){seed[p*4]=(byte)(p*29);seed[p*4+1]=(byte)(p*13);seed[p*4+2]=(byte)(p*7);seed[p*4+3]=(byte)(p%4==0?0:p%4==1?1:p%4==2?127:255);}
   raster.PrepareMutableSource(92,64,64,seed);var token=raster.PreparedSource(92);var payload=host.PrepareSourcePayload(92,token,64);var geometry=sources.CaptureForSetup(64,64,64,bounds);host.BindSourcePayload(64,payload,geometry);writer.BindForSetup(64,geometry,payload);
   Sys4Argument L(int value)=>new Sys4Argument(0,unchecked((uint)value));vm.SetGlobalString(519,"00");
   var trace=opIndex==0?execute(0x204,new[]{L(64),L(9),L(9),new Sys4Argument(5,519)}):execute(0x205,new[]{L(64),L(9),L(9),L(0),L(2),L(0x10001)});
   Check(trace.StopReason!=Sys4VmStopReason.InvalidOperand&&trace.StopReason!=Sys4VmStopReason.UnsupportedOpcode&&owner.EpochCurrent,"actual204/205 follows completed same font callback without VM rebinding");
   Check(shared.Native35598==0&&sources.TryReadLockedSourceB610(out var locked)&&locked==-1&&!token.WriteLocked,"native source unlock and atomic text publication");
   var stateAt=4+rows*32;for(var b=0;b<20;b++)Check(shared.ReferenceByte(b)==states[stateAt+b],"live shared geometry after ordinary/miss/hit");
   Check(shared.Native3147C==BitConverter.ToInt32(states,stateAt+20)&&shared.Cache.HistoricalInsertCount==BitConverter.ToInt32(states,stateAt+24)&&shared.Cache.NextSlot==BitConverter.ToInt32(states,stateAt+28),"native residency retained across color/aspect/weight/face transitions");
   raster.ReadSource(92,token,actual);for(var p=0;p<4096;p++){pixelChecks++;Check(actual.AsSpan(p*4,4).SequenceEqual(pixels.AsSpan(4+rows*16384+p*4,4)),"exact transition/draw source row="+rows+" pixel="+p);}
   Buffer.BlockCopy(pixels,4+rows*16384,seed,0,16384);raster.PrepareSource(93,64,64,64,seed);var referencePayload=host.PrepareSourcePayload(93,raster.PreparedSource(93),64);var referenceGeometry=sources.CaptureForSetup(65,64,64,bounds);host.BindSourcePayload(65,referencePayload,referenceGeometry);
   record.SetDraw(64,0,0,64,64,0,0,0);raster.Clear(2);Check(compose(),"actual font transition frame");raster.Read(2,frame);
   record.SetDraw(65,0,0,64,64,0,0,0);raster.Clear(2);Check(compose(),"independent native source frame");raster.Read(2,referenceFrame);Check(frame.AsSpan().SequenceEqual(referenceFrame),"complete rendered frame after native font callback");
  }
 }
 internal void Warm(Sys4PreparedNativeFontSession owner)
 {
  var numeric=new byte[32];record.SetDraw(64,0,0,64,64,0,0,0);
  void Run(){vm.TextState.SetColor(false,0xffffff);var x=9;if(!owner.Rebuild()||!owner.DrawText(64,9,9,"00")||!owner.FormatNumeric(0,2,0x10001,ref x,numeric,out var length)||!owner.DrawAnsi(64,x,9,numeric,length)||!compose())throw new InvalidOperationException("Same native font/text/frame owner failed.");}
  for(var n=0;n<16;n++)Run();var prepared=raster.SourcePreparationCount;var grids=host.PreparedPayloadCount;var allocation=GC.GetAllocatedBytesForCurrentThread();
  for(var n=0;n<128;n++){var before=Stopwatch.GetTimestamp();Run();times[timeAt++]=(Stopwatch.GetTimestamp()-before)*1000.0/Stopwatch.Frequency;}
  allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Check(allocation==0&&prepared==raster.SourcePreparationCount&&grids==host.PreparedPayloadCount,"authorized rebuild/text/numeric/range is allocation/GDI/upload/grid free");
 }
 internal void Finish()
 {
  Array.Sort(times);Check(rows==1088&&timeAt==4096&&times[times.Length-1]<=16.67,"complete native callback/text/frame scope and budget");
  File.WriteAllText(Path.Combine(output,"native-font-session-text-tests.json"),"{\"status\":\"PASS\",\"draws\":"+rows+",\"pixels\":"+pixelChecks+",\"renderedComparisons\":"+rows+",\"checks\":"+checks+",\"preparationGdiCalls\":"+calls+",\"samples\":"+timeAt+",\"allocationBytes\":0,\"activeGdiCalls\":0,\"activeUploadDelta\":0,\"activeGridDelta\":0,\"frameP95Ms\":"+times[(int)(times.Length*.95)].ToString("R",CultureInfo.InvariantCulture)+",\"frameMaxMs\":"+times[times.Length-1].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Actual raw-font callback and204/205 share owned profiles/cache/geometry/GPU/full range frames, exact independent x86/Python pixels/state across changes. Known fonts/config/root and synthetic00; startup/format reset/new save/factory/native video/full gameplay acceptance remains separate.\"}");
 }
}
