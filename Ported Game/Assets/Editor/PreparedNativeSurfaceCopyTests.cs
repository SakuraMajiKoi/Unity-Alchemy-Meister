using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using Kamidori.Scripting;
internal static class PreparedNativeSurfaceCopyTests
{
 internal static void Run(string output,Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedNativeSurfaceWriter writer,
  Sys4PreparedTargetRaster raster,Sys4PreparedRecordRasterHost host,Sys4NativeRecordMatrices record,Func<bool> render,Action<int,Sys4Argument[]> command,byte[] frame,byte[] referenceFrame,int width,int height,Sys4PreparedCachedImageLoader loader)
 {
  var checks=0;void Check(bool yes,string label){checks++;if(!yes)throw new InvalidOperationException("Physical native copy: "+label);}
  var first=new byte[width*height*4];var second=new byte[first.Length];
  for(var n=0;n<first.Length;n++){first[n]=(byte)(n*73+n/4*17);second[n]=(byte)(n*41+19);}
  raster.PrepareSource(300, width,height,0,first);raster.PrepareSource(301,width,height,0,second);
  var initial=raster.PreparedSource(300);var other=raster.PreparedSource(301);
  var tokens=new Sys4PreparedTargetRaster.SourceToken[4];var geometry=new Sys4NativeSurfaceGeometry[4];
  var bounds=new Sys4NativeSourceRectangle(2,1,width-1,height-1);
  for(var n=0;n<4;n++)
  {
   raster.PrepareMutableSource((ulong)(302+n),width,height,n%2==0?first:second);tokens[n]=raster.PreparedSource((ulong)(302+n));
   geometry[n]=sources.CaptureForSetup(70+n,width,height,bounds);geometry[n].InitializeCreated(width,height,0);geometry[n].SetBounds(bounds);
   var payload=host.PrepareSourcePayload((ulong)(302+n),tokens[n],Math.Max(width,height));host.BindSourcePayload(70+n,payload,geometry[n]);writer.BindForSetup(70+n,geometry[n],payload);
  }
  sources.PrepareCopier(writer);var rng=vm.RandomState;var legacy=vm.FieldRenderState.BlitCount;var pixels=0;var nonempty=0;
  var actual=new byte[first.Length];var expected=new byte[first.Length];var reference=new byte[first.Length];
  uint random=290;int Next(int max){random=unchecked(random*1664525+1013904223);return (int)(random%(uint)max);}
  Sys4Argument L(int value)=>new Sys4Argument(0,unchecked((uint)value));
  void Reset(){for(var n=0;n<4;n++)raster.CopySourceToPrivate((ulong)(302+n),tokens[n],(ulong)(300+n%2),n%2==0?initial:other);}
  for(var n=0;n<512;n++)
  {
   Reset();var alias=n%2==0;var target=alias?0:1;var refTarget=alias?2:3;
   var x=Next(width*2)-width/2;var y=Next(height*2)-height/2;var dx=Next(width*2)-width/2;var dy=Next(height*2)-height/2;
   var w=1+Next(width*2);var h=1+Next(height*2);var s=new Sys4NativeSourceRectangle(x,y,x+w,y+h);var d=new Sys4NativeSourceRectangle(dx,dy,dx+w,dy+h);
   var live=Sys4NativeSurfaceCopy.Clip(ref s,ref d,bounds,bounds);
   Buffer.BlockCopy(alias?first:second,0,expected,0,expected.Length);
   var before=tokens[target].ContentVersion;var uploads=raster.SourcePreparationCount;var grids=host.PreparedPayloadCount;
   command(0x207,new[]{L(70),L(70+target),L(x),L(y),L(w),L(h),L(dx),L(dy)});
   if(live)
   {
    nonempty++;
    raster.CopySourceRectangle((ulong)(302+refTarget),tokens[refTarget],304,tokens[2],s,d,true);
    for(var row=0;row<s.Bottom-s.Top;row++)Buffer.BlockCopy(first,((s.Top+row)*width+s.Left)*4,expected,((d.Top+row)*width+d.Left)*4,(s.Right-s.Left)*4);
   }
   raster.ReadSource((ulong)(302+target),tokens[target],actual);raster.ReadSource((ulong)(302+refTarget),tokens[refTarget],reference);
   for(var at=0;at<actual.Length;at+=4){pixels++;Check(actual.AsSpan(at,4).SequenceEqual(reference.AsSpan(at,4))&&actual.AsSpan(at,4).SequenceEqual(expected.AsSpan(at,4)),"D3DX/independent raw-byte source equality including hidden RGB/alpha");}
   Check(tokens[target].ContentVersion==before+(live?1ul:0ul)&&raster.SourcePreparationCount==uploads&&host.PreparedPayloadCount==grids,"single content publication without active texture/grid preparation");
   record.SetDraw(70+target,0,0,width,height,0,0,0);raster.Clear(2);Check(render(),"actual copy canonical frame");raster.Read(2,frame);
   record.SetDraw(70+refTarget,0,0,width,height,0,0,0);raster.Clear(2);Check(render(),"reference canonical frame");raster.Read(2,referenceFrame);Check(frame.AsSpan().SequenceEqual(referenceFrame),"complete physical framebuffer equality");
  }
  Check(nonempty>0&&nonempty<512&&vm.RandomState==rng&&vm.FieldRenderState.BlitCount==legacy,"empty/live/RNG/legacy preservation");
  //Warm synchronous actual copy plus complete canonical range. Reference D3DX/staging/readback excluded.
  Reset();var warmSource=new Sys4NativeSourceRectangle(2,1,width-1,height-1);var warmDestination=warmSource;
  record.SetDraw(71,0,0,width,height,0,0,0);
  void Warm(){if(!sources.CopyForCommand(70,71,warmSource,warmDestination)||!render())throw new InvalidOperationException("Warm native copy frame failed.");}
  for(var n=0;n<100;n++)Warm();var times=new double[4096];var preparation=raster.SourcePreparationCount;var payloads=host.PreparedPayloadCount;var allocation=GC.GetAllocatedBytesForCurrentThread();
  for(var n=0;n<times.Length;n++){var start=Stopwatch.GetTimestamp();Warm();times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
  allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);
  Check(allocation==0&&raster.SourcePreparationCount==preparation&&host.PreparedPayloadCount==payloads&&times[times.Length-1]<=16.67,$"warm native copy/range no allocation/preparation/stall (allocation={allocation},preparation={raster.SourcePreparationCount-preparation},payloads={host.PreparedPayloadCount-payloads},maxMs={times[times.Length-1]:F3},p99Ms={times[times.Length*99/100]:F3})");
  var stale=sources.CaptureForSetup(71,width,height,bounds);stale.InitializeCreated(width,height,0);stale.SetBounds(bounds);var rejected=false;
  try{sources.CopyForCommand(70,71,warmSource,warmDestination);}catch(InvalidOperationException){rejected=true;}Check(rejected,"stale physical binding rejects before pixel mutation");
  record.SetDraw(64,0,0,width,height,0,0,0);
  ReadOnlyLoadedCopy(output,vm,sources,writer,raster,host,record,render,command,frame,referenceFrame,width,height,loader);
  FreshPartialCopy(output,vm,sources,writer,raster,host,command,width,height,loader);
  FreshGlyphCopy(output,vm,sources,writer,raster,host,command,width,height,record,render,frame,referenceFrame);
  FreshOccurrences(output,vm,sources,writer,raster,host,command,width,height);
  File.WriteAllText(Path.Combine(output,"native-surface-copy-physical-tests.json"),"{\"status\":\"PASS\",\"cases\":512,\"checks\":"+checks+",\"sourcePixels\":"+pixels+",\"renderedComparisons\":512,\"nonempty\":"+nonempty+",\"aliasCases\":256,\"allocationBytes\":"+allocation+",\"samples\":4096,\"frameP95Ms\":"+times[3891].ToString("R",CultureInfo.InvariantCulture)+",\"frameMaxMs\":"+times[times.Length-1].ToString("R",CultureInfo.InvariantCulture)+",\"activeUploadDelta\":0,\"activeGridDelta\":0,\"scope\":\"Actual207 kind0/managed/A8R8G8B8 paired clip/raw-byte copy and aliases against system D3DX9_24 plus independent snapshot pixels/full frames. Other kinds/undefined partial/error/save/factory/video/full gameplay acceptance separate.\"}");
 }
 private static void ReadOnlyLoadedCopy(string output,Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedNativeSurfaceWriter writer,Sys4PreparedTargetRaster raster,Sys4PreparedRecordRasterHost host,Sys4NativeRecordMatrices record,Func<bool> render,Action<int,Sys4Argument[]> command,byte[] frame,byte[] referenceFrame,int width,int height,Sys4PreparedCachedImageLoader loader)
 {
  int checks=0;void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Readonly native copy311: "+label);}
  Sys4Argument L(int v)=>new Sys4Argument(0,unchecked((uint)v));
  var bytes=new byte[width*height*4];for(int n=0;n<bytes.Length;n++)bytes[n]=(byte)(n*73+n/4*17);
  raster.PrepareSource(9401,width,height,Math.Max(width,height),bytes);var input=raster.PreparedSource(9401);var payload=host.PrepareSourcePayload(9401,input,Math.Max(width,height));
  string sha;using(var digest=System.Security.Cryptography.SHA256.Create())sha=BitConverter.ToString(digest.ComputeHash(bytes)).Replace("-","");loader.PrepareImage(998877,0,false,width,height,sha,payload);
  command(0x1f9,new[]{L(998877),L(874),L(-1)});Check(sources.TryReadTextSource(874,out var geometry)&&geometry!=null&&geometry.NativeKind418==0,"actual cached ordinary load provides readonly source");
  raster.PrepareMutableSource(9402,width,height,new byte[bytes.Length]);var destination=raster.PreparedSource(9402);var bounds=new Sys4NativeSourceRectangle(0,0,width,height);var outGeometry=sources.CaptureForSetup(875,width,height,bounds);outGeometry.InitializeCreated(width,height,0);
  var outPayload=host.PrepareSourcePayload(9402,destination,Math.Max(width,height));host.BindSourcePayload(875,outPayload,outGeometry);writer.BindForSetup(875,outGeometry,outPayload);
  var before=input.ContentVersion;var rng=vm.RandomState;var sourceBytes=new byte[bytes.Length];var result=new byte[bytes.Length];
  command(0x207,new[]{L(874),L(875),L(0),L(0),L(width),L(height),L(0),L(0)});
  raster.ReadSource(9401,input,sourceBytes);raster.ReadSource(9402,destination,result);for(int n=0;n<bytes.Length;n++)Check(sourceBytes[n]==bytes[n]&&result[n]==bytes[n],"raw RGB/alpha copies without mutating cached source");
  record.SetDraw(874,0,0,width,height,0,0,0);raster.Clear(2);Check(render(),"loaded source frame");raster.Read(2,frame);record.SetDraw(875,0,0,width,height,0,0,0);raster.Clear(2);Check(render(),"copied destination frame");raster.Read(2,referenceFrame);Check(frame.AsSpan().SequenceEqual(referenceFrame),"readonly copy complete frame equality");
  var rectangle=new Sys4NativeSourceRectangle(0,0,width,height);void Warm(){if(!sources.CopyForCommand(874,875,rectangle,rectangle)||!render())throw new InvalidOperationException("Readonly copy warm frame failed");}
  for(int n=0;n<32;n++)Warm();var times=new double[128];var allocated=GC.GetAllocatedBytesForCurrentThread();var uploads=raster.SourcePreparationCount;var grids=host.PreparedPayloadCount;
  for(int n=0;n<128;n++){var start=Stopwatch.GetTimestamp();Warm();times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Array.Sort(times);
  Check(allocated==0&&raster.SourcePreparationCount==uploads&&host.PreparedPayloadCount==grids&&times[127]<=16.67,"readonly copy/full frame zero allocations/uploads/grids");
  Check(!input.Mutable&&input.ContentVersion==before&&vm.RandomState==rng,"input remains immutable and RNG unchanged");
  command(0x1fa,new[]{L(874)});bool rejected=false;try{writer.Copy(874,geometry!,rectangle,875,outGeometry,rectangle);}catch(InvalidOperationException){rejected=true;}Check(rejected,"retired loaded input epoch rejects");
  record.SetDraw(64,0,0,width,height,0,0,0);
  File.WriteAllText(Path.Combine(output,"native-readonly-loaded-copy311-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"pixels\":"+(width*height)+",\"renderedComparisons\":1,\"warmFrames\":128,\"allocationBytes\":"+allocated+",\"activeUploadDelta\":0,\"activeGridDelta\":0,\"frameMaxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Actual1F9 immutable ordinary loaded input to actual207 private destination, exact RGB/alpha/full frame and source epoch retirement. Reached inventory64-to67/68 supports scope; full bootstrap/save/factory/video/gameplay remain gates\"}");
 }
 private static void FreshPartialCopy(string output,Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedNativeSurfaceWriter writer,Sys4PreparedTargetRaster raster,Sys4PreparedRecordRasterHost host,Action<int,Sys4Argument[]> command,int width,int height,Sys4PreparedCachedImageLoader loader)
 {
  var checks=0;void Check(bool value,string label){checks++;if(!value)throw new InvalidOperationException("Fresh partial copy314: "+label);}
  Sys4Argument L(int value)=>new Sys4Argument(0,unchecked((uint)value));
  Check(width>4&&height>4,"fixture supports strict interior rectangle");
  var bytes=new byte[width*height*4];for(int n=0;n<bytes.Length;n++)bytes[n]=(byte)(n*29+7);
  raster.PrepareSource(9410,width,height,Math.Max(width,height),bytes);var input=raster.PreparedSource(9410);
  string hash;using(var sha=System.Security.Cryptography.SHA256.Create())hash=BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","");
  loader.PrepareImage(998876,0,false,width,height,hash,host.PrepareSourcePayload(9410,input,Math.Max(width,height)));
  sources.CaptureReleaseFactsForSetup(876,-1,0,null,null);sources.CaptureReleaseFactsForSetup(877,-1,0,null,null);
  command(0x1f9,new[]{L(998876),L(876),L(-1)});
  var creator=new Sys4PreparedNativeSurfaceCreation(sources,host,raster,writer);creator.Prepare(877,width,height,9411);sources.PrepareCreator(creator);
  var destination=raster.PreparedSource(9411);var before=new byte[bytes.Length];var after=new byte[bytes.Length];var expected=new byte[bytes.Length];
  var rng=vm.RandomState;var pixels=0;
  for(int test=0;test<16;test++)
  {
   command(0x1f8,new[]{L(877),L(width),L(height),L(0)});Check(!destination.PixelsDefined,"fresh native source remains undefined");
   raster.ReadAllocatedSourceForSetup(9411,destination,before);Buffer.BlockCopy(before,0,expected,0,before.Length);
   var x=test%(width-3);var y=test%(height-3);var dx=1+test%(width-3);var dy=1+test%(height-3);const int w=2,h=2;
   for(int row=0;row<h;row++)Buffer.BlockCopy(bytes,((y+row)*width+x)*4,expected,((dy+row)*width+dx)*4,w*4);
   var version=destination.ContentVersion;var uploads=raster.SourcePreparationCount;var grids=host.PreparedPayloadCount;
   command(0x207,new[]{L(876),L(877),L(x),L(y),L(w),L(h),L(dx),L(dy)});
   raster.ReadAllocatedSourceForSetup(9411,destination,after);
   for(int n=0;n<bytes.Length;n++){Check(after[n]==expected[n],"copied channels and untouched allocation bytes");if(n%4==0)pixels++;}
   Check(!destination.PixelsDefined&&destination.ContentVersion==version+1&&raster.SourcePreparationCount==uploads&&host.PreparedPayloadCount==grids,"partial copy publishes once without defining untouched contents or preparing GPU resources");
   var rejected=false;try{raster.ReadSource(9411,destination,after);}catch(NotSupportedException){rejected=true;}Check(rejected,"ordinary full-content read remains gated");
  }
  command(0x207,new[]{L(876),L(877),L(0),L(0),L(width),L(height),L(0),L(0)});
  raster.ReadSource(9411,destination,after);Check(destination.PixelsDefined&&after.AsSpan().SequenceEqual(bytes),"complete native copy defines contents");
  Check(input.ContentVersion==0&&vm.RandomState==rng,"immutable source and RNG unchanged");
  command(0x1fa,new[]{L(876)});command(0x1fa,new[]{L(877)});
  File.WriteAllText(Path.Combine(output,"native-fresh-partial-copy314-tests.json"),"{\"status\":\"PASS\",\"cases\":16,\"checks\":"+checks+",\"pixels\":"+pixels+",\"activeUploadDelta\":0,\"activeGridDelta\":0,\"scope\":\"Actual1F9/1F8/207 native partial copies into undefined ordinary destinations. Diagnostic snapshots compare preserved allocation bytes only; no initial pixels fabricated or adopted. Full-prefix/font/clock/save/factory/video/gameplay remain gates\"}");
 }
 private static void FreshOccurrences(string output,Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedNativeSurfaceWriter writer,Sys4PreparedTargetRaster raster,Sys4PreparedRecordRasterHost host,Action<int,Sys4Argument[]> command,int width,int height)
 {
  int checks=0;void Check(bool value,string label){checks++;if(!value)throw new InvalidOperationException("Fresh allocation occurrences322: "+label);}
  Sys4Argument L(int value)=>new Sys4Argument(0,unchecked((uint)value));
  Check(sources.TryReadTextSource(880,out var unused)&&unused==null,"fresh occurrence fixture slot");
  var creator=new Sys4PreparedNativeSurfaceCreation(sources,host,raster,writer);creator.PrepareOccurrence32(880,width,height,0,9430,false);creator.PrepareOccurrence32(880,width,height,0,9431,false);sources.PrepareCreator(creator);
  var first=raster.PreparedSource(9430);var second=raster.PreparedSource(9431);var baseline=new byte[width*height*4];var actual=new byte[baseline.Length];raster.ReadAllocatedSourceForSetup(9431,second,baseline);
  var uploads=raster.SourcePreparationCount;var grids=host.PreparedPayloadCount;var rng=vm.RandomState;
  command(0x1f8,new[]{L(880),L(width),L(height),L(0)});sources.TryReadTextSource(880,out var oldGeometry);var oldPayload=host.RequireCurrentSourceForRead(880,oldGeometry!);
  Check(oldPayload.Key==9430&&ReferenceEquals(oldPayload.Token,first)&&!first.PixelsDefined,"first FIFO allocation bound without initialization");
  command(0x20b,new[]{L(880),L(0),L(0),L(width),L(height),L(173),L(0x123456)});raster.ReadSource(9430,first,actual);
  for(int n=0;n<actual.Length;n++)Check(actual[n]==(n%4==0?0x12:n%4==1?0x34:n%4==2?0x56:173),"first allocation actually written");
  command(0x1f8,new[]{L(880),L(width),L(height),L(0)});sources.TryReadTextSource(880,out var newGeometry);var newPayload=host.RequireCurrentSourceForRead(880,newGeometry!);
  Check(newPayload.Key==9431&&ReferenceEquals(newPayload.Token,second)&&!ReferenceEquals(oldGeometry,newGeometry)&&!second.PixelsDefined,"second creation selects separate untouched allocation and fresh geometry");
  raster.ReadAllocatedSourceForSetup(9431,second,actual);for(int n=0;n<actual.Length;n++)Check(actual[n]==baseline[n],"second allocation preserves its own initial bytes, not previous texture writes");
  var rejected=false;try{host.RequireCurrentSourceForRead(880,oldGeometry!);}catch(InvalidOperationException){rejected=true;}Check(rejected,"retired geometry cannot resolve first physical payload");
  //Retirement physically re-creates the first occurrence (0047D980 release+driver CreateTexture) and returns it to the pool:
  //the third creation binds key9430 again with unspecified content,never a reused texture object.
  var recreated0=raster.RecreatedOccurrenceCount;var version0=first.ContentVersion;
  Check(sources.CreateForCommand(880,width,height,0),"third creation binds the physically re-created first occurrence");sources.TryReadTextSource(880,out var thirdGeometry);var thirdPayload=host.RequireCurrentSourceForRead(880,thirdGeometry!);
  Check(thirdPayload.Key==9430&&ReferenceEquals(thirdPayload.Token,first)&&!first.PixelsDefined&&first.ContentVersion!=version0&&raster.RecreatedOccurrenceCount==recreated0+1&&creator.RecycledOccurrenceCount==2,"re-created occurrence content unspecified with a new content version");
  Check(creator.PreparedOccurrenceCount==2&&creator.ConsumedOccurrenceCount==3,"exact prepared/consumed occurrence cursors");
  Check(raster.SourcePreparationCount==uploads&&host.PreparedPayloadCount==grids&&vm.RandomState==rng,"no active upload/grid/RNG change");sources.ReleaseForCommand(880);
  File.WriteAllText(Path.Combine(output,"native-fresh-occurrence322-tests.json"),"{\"status\":\"PASS\",\"occurrences\":2,\"checks\":"+checks+",\"pixels\":"+(width*height*2)+",\"activeUploadDelta\":0,\"activeGridDelta\":0,\"scope\":\"Actual1F8/20B same canonical slot selects two distinct cold-created ordinary allocations; second preserves independent unspecified baseline, retired geometry rejects and pool exhaustion never reuses. Full reached occurrence/text/cache/clock/save/factory/video/gameplay remain separate\"}");
 }
 private static void FreshGlyphCopy(string output,Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedNativeSurfaceWriter writer,Sys4PreparedTargetRaster raster,Sys4PreparedRecordRasterHost host,Action<int,Sys4Argument[]> command,int width,int height,Sys4NativeRecordMatrices record,Func<bool> render,byte[] frame,byte[] referenceFrame)
 {
  int checks=0,pixels=0;void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException("Fresh native glyph317: "+message);}
  Sys4Argument L(int value)=>new Sys4Argument(0,unchecked((uint)value));
  Check(sources.TryReadTextSource(878,out var prior)&&prior==null,"fresh fixture source slot");sources.CaptureReleaseFactsForSetup(878,-1,0,null,null);
  var creator=new Sys4PreparedNativeSurfaceCreation(sources,host,raster,writer);creator.Prepare(878,width,height,9412);sources.PrepareCreator(creator);var token=raster.PreparedSource(9412);
  var before=new byte[width*height*4];var expected=new byte[before.Length];var after=new byte[before.Length];var rng=vm.RandomState;
  int rendered=0,renderChecks=0,framePixels=0;
  void CompareFrame(){
   //Only the reference source is seeded. Actual created source retains its
   //physical allocation bytes and undefined-content metadata throughout.
   raster.PrepareSource(9413,width,height,Math.Max(width,height),expected);var reference=raster.PreparedSource(9413);var payload=host.PrepareSourcePayload(9413,reference,Math.Max(width,height));
   var geometry=sources.CaptureForSetup(879,width,height,new Sys4NativeSourceRectangle(0,0,width,height));host.BindSourcePayload(879,payload,geometry);
   var uploads=raster.SourcePreparationCount;var grids=host.PreparedPayloadCount;var version=token.ContentVersion;
   record.SetDraw(878,0,0,width,height,0,0,0);raster.Clear(2);if(!render())throw new InvalidOperationException("Fresh native sampling320 actual frame");raster.Read(2,frame);
   record.SetDraw(879,0,0,width,height,0,0,0);raster.Clear(2);if(!render())throw new InvalidOperationException("Fresh native sampling320 reference frame");raster.Read(2,referenceFrame);
   for(int n=0;n<frame.Length;n++){renderChecks++;if(frame[n]!=referenceFrame[n])throw new InvalidOperationException("Fresh native sampling320 full frame differs");if(n%4==0)framePixels++;}
   renderChecks++;if(token.PixelsDefined||token.ContentVersion!=version||raster.SourcePreparationCount!=uploads||host.PreparedPayloadCount!=grids)throw new InvalidOperationException("Fresh sampling changed contents/knownness or prepared resources");rendered++;
  }
  foreach(var format in new[]{1,5,6})for(int test=0;test<16;test++)
  {
   command(0x1f8,new[]{L(878),L(width),L(height),L(0)});Check(!token.PixelsDefined,"fresh glyph destination remains undefined");sources.TryReadTextSource(878,out var geometry);var bounds=geometry!.Bounds;
   raster.ReadAllocatedSourceForSetup(9412,token,before);Buffer.BlockCopy(before,0,expected,0,before.Length);
   CompareFrame();
   const int gw=9,gh=7;var stride=format==1?4:12;var bitmap=new byte[stride*gh];
   for(int y=0;y<gh;y++)for(int x=0;x<gw;x++){if(format==1){if((x+y+test)%3!=0)bitmap[y*stride+x/8]|=(byte)(1<<(7-x%8));}else bitmap[y*stride+x]=(byte)((x*7+y*11+test)%(format==5?17:65));}
   var ox=test%5-2;var oy=3;var px=test%4-1;var baseline=4+test%3;var version=token.ContentVersion;var uploads=raster.SourcePreparationCount;var grids=host.PreparedPayloadCount;
   Check(sources.BeginTextureWriteForCommand(878,out var pitch)&&pitch>=width*4,"canonical successful B610 lock");Check(sources.TryReadLockedSourceB610(out var locked)&&locked==878,"native B610 stores source");
   foreach(var color in new uint[]{0x123456,0xfedcba}){
    var packet=new Sys4NativeGlyphPacket(format,stride,gw,gh,ox,oy,px,baseline,bounds);
    writer.DrawGlyph(878,geometry,packet,bitmap,color);
    Sys4NativeGlyphRaster.Draw(expected,width,height,bounds,gw,gh,ox,oy,px,baseline,format,stride,bitmap,color);
   }
   Check(sources.EndTextureWriteForCommand(878)&&sources.TryReadLockedSourceB610(out locked)&&locked==-1,"native unlock clears B610");raster.ReadAllocatedSourceForSetup(9412,token,after);
   for(int n=0;n<after.Length;n++){Check(after[n]==expected[n],"physical glyph/overlap/clipping and untouched allocation bytes");if(n%4==0)pixels++;}
   Check(!token.PixelsDefined&&token.ContentVersion==version+1&&raster.SourcePreparationCount==uploads&&host.PreparedPayloadCount==grids,"glyph writes publish once without defining untouched contents or preparing GPU resources");
   var rejected=false;try{raster.ReadSource(9412,token,after);}catch(NotSupportedException){rejected=true;}Check(rejected,"full-content read still gated after partial glyphs");
   CompareFrame();
  }
  Check(vm.RandomState==rng,"RNG unchanged");command(0x1fa,new[]{L(878)});
  File.WriteAllText(Path.Combine(output,"native-fresh-glyph317-tests.json"),"{\"status\":\"PASS\",\"cases\":48,\"formats\":3,\"checks\":"+checks+",\"pixels\":"+pixels+",\"activeUploadDelta\":0,\"activeGridDelta\":0,\"scope\":\"Actual1F8/B610/private glyph kernels mono/gray4/gray8 into undefined ordinary destination, independent accepted CPU blend/clip/overlap and inactive allocation preservation snapshots. No initial bytes fabricated or declared defined; full font/text/bootstrap/save/factory/video/gameplay remain gates\"}");
  File.WriteAllText(Path.Combine(output,"native-fresh-sampling320-tests.json"),"{\"status\":\"PASS\",\"renderedComparisons\":"+rendered+",\"checks\":"+renderChecks+",\"pixels\":"+framePixels+",\"activeUploadDelta\":0,\"activeGridDelta\":0,\"scope\":\"Same canonical1F8 source and native range draw before and after partial glyph writes, compared with independent CPU expected RGBA seeded from actual inactive allocation snapshot. Sampling preserves undefined knownness/version; no invented initialization or native video/startup/save/factory/gameplay acceptance\"}");
 }
}
