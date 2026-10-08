using System;
using System.IO;
using Kamidori.Scripting;
internal static class NativeDisplayBackgroundTests
{
 internal static void Run(string output,Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedRecordRasterHost host,Sys4PreparedTargetRaster raster)
 {
  var workspace=new DirectoryInfo(output);while(workspace!=null&&!File.Exists(Path.Combine(workspace.FullName,"Tools/Automation/Prepare-NativeConstructorCodec349.py")))workspace=workspace.Parent;
  if(workspace==null)throw new InvalidOperationException("Constructor codec test workspace unavailable");
  NativeInitialRootRunTests.Run(workspace.FullName,output);
  NativeConstructorCodecTests.Run(workspace.FullName,output);
  NativeScriptPreloadTests.Run(workspace.FullName,output,vm);
  var checks=0;var pixels=0;void Check(bool yes,string why){checks++;if(!yes)throw new InvalidOperationException("Native private background: "+why);}
  var rng=vm.RandomState;var textures=vm.RenderState.Textures.Count;var key=348000ul;
  var foreign=new Sys4NativeRecordRegistry(new Sys4NativeGraphicsWaitState(vm.TransitionState)).Surfaces;
  var foreignRejected=false;try{new Sys4PreparedNativeDisplayBackground(foreign,host,raster,17,9);}catch(ArgumentException){foreignRejected=true;}Check(foreignRejected,"foreign source bank cannot share private device owner");
  foreach(var modes in new[]{(0,0),(0,1),(1,0),(1,1),(-1,2),(2,-1)})
  foreach(var rgb in new[]{0,0x123456,-1,int.MinValue}){
   var backend=new Sys4PreparedNativeDisplayBackground(sources,host,raster,17,9);
   var owner=new Sys4NativeDisplayBackground(sources,modes.Item1,modes.Item2,backend);
   Check(backend.Current==null&&!owner.ColorWritten,"explicit native private-null constructor and unwritten display words");
   var rejected=false;try{var unused=owner.Color55EAC;}catch(NotSupportedException){rejected=true;}Check(rejected,"unwritten display color stays unknown");
   var count=(modes.Item1==0?1:0)+(modes.Item2==0?1:0);
   for(var n=0;n<count;n++)backend.PrepareOccurrence(key++);
   var preparations=raster.SourcePreparationCount;var before=GC.GetAllocatedBytesForCurrentThread();owner.SetColor(rgb);var allocated=GC.GetAllocatedBytesForCurrentThread()-before;
   Check(owner.Mode55EA8==1&&owner.Color55EAC==unchecked((uint)rgb)&&backend.Consumed==count&&allocated==0&&raster.SourcePreparationCount==preparations,"exact independent branches/raw signed color/no active allocation or upload");
   for(var n=0;n<count;n++){
    var p=backend.PreparedAt(n);var bytes=new byte[17*9*4];raster.ReadSource(p.Key,p.Token,bytes);
    Check(p.Retired==(n<count-1)&&p.Token.PixelsDefined&&!p.Token.WriteLocked&&p.Geometry.NativeKind418==0&&p.Geometry.Width==17&&p.Geometry.Height==9,"private occurrence retirement and exact window geometry");
    for(var at=0;at<bytes.Length;at+=4){pixels++;Check(bytes[at]==(byte)(rgb>>16)&&bytes[at+1]==(byte)(rgb>>8)&&bytes[at+2]==(byte)rgb&&bytes[at+3]==255,"full native fill alpha255 and low24 RGB independent RGBA readback oracle");}
   }
   if(count>0){rejected=false;try{owner.SetColor(rgb);}catch(NotSupportedException){rejected=true;}Check(rejected&&raster.SourcePreparationCount==preparations,"exhausted occurrence pool cannot invent active allocation");}
  }
  Check(vm.RandomState==rng&&vm.RenderState.Textures.Count==textures,"private background cannot mutate RNG or ordinary VM texture bank");
  File.WriteAllText(Path.Combine(output,"native-private-background348-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"pixels\":"+pixels+",\"cases\":24,\"scope\":\"Native private B618 geometry/fill/independent recreation/retirement; no manager drawing, whole boot, save, native timing or gameplay acceptance\"}");
 }
}
