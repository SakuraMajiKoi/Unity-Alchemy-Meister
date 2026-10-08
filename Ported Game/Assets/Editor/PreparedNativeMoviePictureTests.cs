using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using Kamidori.Scripting;
using Kamidori.Runtime;
internal static class PreparedNativeMoviePictureTests
{
 internal static void Run(string output,Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedNativeSurfaceWriter writer,
  Sys4PreparedTargetRaster raster,Sys4PreparedRecordRasterHost host,Sys4NativeRecordMatrices record,Func<bool> render,byte[] frame,byte[] referenceFrame,int restoreWidth,int restoreHeight)
 {
  var root=new DirectoryInfo(output);while(root!=null&&!File.Exists(Path.Combine(root.FullName,"Tools/Automation/Prepare-NativeMoviePicture291.py")))root=root.Parent;
  if(root==null)throw new InvalidOperationException("Movie picture workspace missing.");
  NativeMoviePictureStateTests.Run(root.FullName,output);
  var fixture=Path.Combine(root.FullName,"Tools/Artifacts/CombatC3Animated/NativeMoviePicture291Prepared");var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"oracle.bin"));
  var checks=0;void Check(bool yes,string label){checks++;if(!yes)throw new InvalidOperationException("Native movie picture: "+label);}
  Check(BitConverter.ToInt32(input,0)==128&&BitConverter.ToInt32(oracle,0)==128,"complete fixture count");
  var textures=vm.RenderState.Textures.Count;var revision=vm.RenderState.MoviePixelRevision;var rng=vm.RandomState;var inputAt=4;var oracleAt=4;var pixels=0;
  Sys4PreparedNativeMoviePicture previous=null;Sys4PreparedMovieFrames.Identity previousKey=null;
  byte[] warmSample=null;Sys4PreparedNativeMoviePicture warm=null;Sys4PreparedMovieFrames.Identity warmKey=null;Sys4PreparedTargetRaster.SourceToken warmToken=null;Sys4NativeSurfaceGeometry warmGeometry=null;
  for(var n=0;n<128;n++)
  {
   int I(int offset)=>BitConverter.ToInt32(input,inputAt+offset*4);var dw=I(0);var dh=I(1);var sw=I(2);var sh=I(3);var bounds=new Sys4NativeSourceRectangle(I(4),I(5),I(6),I(7));inputAt+=32;
   var sample=new byte[sw*sh*4];Buffer.BlockCopy(input,inputAt,sample,0,sample.Length);inputAt+=sample.Length;
   var initial=new byte[dw*dh*4];Buffer.BlockCopy(input,inputAt,initial,0,initial.Length);inputAt+=initial.Length;
   var expected=new byte[initial.Length];Buffer.BlockCopy(oracle,oracleAt,expected,0,expected.Length);oracleAt+=expected.Length;
   var actual=new byte[initial.Length];var sourceKey=(ulong)(4000+n*2);var referenceKey=sourceKey+1;
   raster.PrepareMutableSource(sourceKey,dw,dh,initial);var token=raster.PreparedSource(sourceKey);var geometry=sources.CaptureForSetup(80,dw,dh,bounds);geometry.InitializeCreated(dw,dh,0);geometry.SetBounds(bounds);
   var payload=host.PrepareSourcePayload(sourceKey,token,Math.Max(dw,dh));host.BindSourcePayload(80,payload,geometry);writer.BindForSetup(80,geometry,payload);
   if(previous!=null){var version=token.ContentVersion;Check(!previous.IsCurrent&&!previous.PublishRgb24(previousKey,sample)&&token.ContentVersion==version,"old source binding rejects without mutation");}
   var owner=vm.BindPreparedCanonicalMovie(sources,80,geometry,1000+n);
   var key=new Sys4PreparedMovieFrames.Identity("MoviePictureFixture",new string('A',64),1000+n,80,owner.SourceEpoch,dw,dh);
   var picture=new Sys4PreparedNativeMoviePicture(vm,owner,sources,geometry,writer,key,sw,sh);
   Check(!picture.ConsumeNewPicture()&&!picture.QueryCopyInterlocked(),"fresh native renderer flags are zero");
   var before=token.ContentVersion;var uploads=raster.SourcePreparationCount;var grids=host.PreparedPayloadCount;
   Check(picture.PublishRgb24(key,sample),"current prepared callback accepted");Check(picture.ConsumeNewPicture()&&!picture.ConsumeNewPicture()&&!picture.QueryCopyInterlocked(),"successful/empty sample marks then consumes5B4 once and releases5B8");raster.ReadSource(sourceKey,token,actual);
   for(var at=0;at<actual.Length;at+=4){pixels++;Check(actual.AsSpan(at,4).SequenceEqual(expected.AsSpan(at,4)),"native bottom-up BGR24 oracle/opaque alpha/outside preservation");}
   var live=Math.Min(sw,bounds.Right)>Math.Max(0,bounds.Left)&&Math.Min(sh,bounds.Bottom)>Math.Max(0,bounds.Top);
   Check(token.ContentVersion==before+(live?1ul:0ul)&&raster.SourcePreparationCount==uploads&&host.PreparedPayloadCount==grids,"once complete content publication/no active upload/grid creation");
   raster.PrepareSource(referenceKey,dw,dh,Math.Max(dw,dh),expected);var referenceToken=raster.PreparedSource(referenceKey);var referenceGeometry=sources.CaptureForSetup(81,dw,dh,bounds);var referencePayload=host.PrepareSourcePayload(referenceKey,referenceToken,Math.Max(dw,dh));host.BindSourcePayload(81,referencePayload,referenceGeometry);
   record.SetDraw(80,0,0,dw,dh,0,0,0);raster.Clear(2);Check(render(),"actual movie canonical frame");raster.Read(2,frame);
   record.SetDraw(81,0,0,dw,dh,0,0,0);raster.Clear(2);Check(render(),"expected movie canonical frame");raster.Read(2,referenceFrame);Check(frame.AsSpan().SequenceEqual(referenceFrame),"complete canonical framebuffer equality");
   previous=picture;previousKey=key;warm=picture;warmKey=key;warmSample=sample;warmToken=token;warmGeometry=geometry;
  }
  Check(inputAt==input.Length&&oracleAt==oracle.Length,"every fixture byte consumed");
  record.SetDraw(80,0,0,304,304,0,0,0); //Fixture127 explicitly reproduces native368-to304 dimensions.
  void Warm(){if(!warm.PublishRgb24(warmKey,warmSample)||!render())throw new InvalidOperationException("Warm movie picture failed.");}
  for(var n=0;n<100;n++)Warm();var times=new double[4096];var preparation=raster.SourcePreparationCount;var gridsBefore=host.PreparedPayloadCount;var allocation=GC.GetAllocatedBytesForCurrentThread();
  for(var n=0;n<4096;n++){var start=Stopwatch.GetTimestamp();Warm();times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
  allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);
  if(allocation!=0||raster.SourcePreparationCount!=preparation||host.PreparedPayloadCount!=gridsBefore||times[4095]>16.67)
   File.WriteAllText(Path.Combine(output,"native-movie-picture-warm-failure.json"),"{\"status\":\"FAIL\",\"samples\":4096,\"allocationBytes\":"+allocation+",\"activeUploadDelta\":"+(raster.SourcePreparationCount-preparation)+",\"activeGridDelta\":"+(host.PreparedPayloadCount-gridsBefore)+",\"frameP95Ms\":"+times[3891].ToString("R",CultureInfo.InvariantCulture)+",\"frameMaxMs\":"+times[4095].ToString("R",CultureInfo.InvariantCulture)+"}");
  Check(allocation==0&&raster.SourcePreparationCount==preparation&&host.PreparedPayloadCount==gridsBefore&&times[4095]<=16.67,"warm304 frame no allocation/preparation/stall");
  var beforeReject=warmToken.ContentVersion;var foreignKey=new Sys4PreparedMovieFrames.Identity("OtherFixture",new string('B',64),1127,80,warmKey.SurfaceGeneration,304,304);Check(!warm.PublishRgb24(foreignKey,warmSample)&&warmToken.ContentVersion==beforeReject,"foreign source identity rejected before mutation");
  vm.BindPreparedCanonicalMovie(sources,80,warmGeometry,9999);Check(!warm.IsCurrent&&!warm.PublishRgb24(warmKey,warmSample)&&warmToken.ContentVersion==beforeReject,"same geometry/new movie epoch invalidates old callback");
  Check(vm.RenderState.Textures.Count==textures&&vm.RenderState.MoviePixelRevision==revision&&vm.RandomState==rng,"canonical picture avoids legacy textures/pixel snapshots and RNG changes");
  vm.RenderState.MovieState.Retire(80);
  record.SetDraw(64,0,0,restoreWidth,restoreHeight,0,0,0);
  File.WriteAllText(Path.Combine(output,"native-movie-picture-physical-tests.json"),"{\"status\":\"PASS\",\"cases\":128,\"checks\":"+checks+",\"sourcePixels\":"+pixels+",\"renderedComparisons\":128,\"samples\":4096,\"allocationBytes\":"+allocation+",\"activeUploadDelta\":0,\"activeGridDelta\":0,\"frameP95Ms\":"+times[3891].ToString("R",CultureInfo.InvariantCulture)+",\"frameMaxMs\":"+times[4095].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Captured unmaskedRGB24/native68230 sample geometry/canonical source and same movie bank epoch, including368-to304. No real movie callback/lifecycle/ready flag/audio/time/factory/save/video/full gameplay acceptance.\"}");
 }
}
