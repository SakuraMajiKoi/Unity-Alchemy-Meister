using System;
using System.IO;
using Kamidori.Scripting;
internal static class NativeSurfaceCopyTests
{
 private sealed class Copier:ISys4PreparedNativeSurfaceCopier
 {
  internal readonly Sys4NativeSurfaceGeometryRegistry Sources;
  internal int Calls;internal bool Result=true;
  internal Sys4NativeSourceRectangle Source,Destination;
  internal Copier(Sys4NativeSurfaceGeometryRegistry sources)=>Sources=sources;
  public bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry sources)=>ReferenceEquals(Sources,sources);
  public bool Copy(int sourceSlot,Sys4NativeSurfaceGeometry source,Sys4NativeSourceRectangle sourceRectangle,int destinationSlot,Sys4NativeSurfaceGeometry destination,Sys4NativeSourceRectangle destinationRectangle)
  {
   if(sourceSlot!=70||destinationSlot!=71||!Sources.IsCurrent(70,source)||!Sources.IsCurrent(71,destination)||!Sources.TryReadCreatedFlag728(71,out var flag)||flag!=1)
    throw new InvalidOperationException("Native copy owner/metadata ordering differs.");
   Calls++;Source=sourceRectangle;Destination=destinationRectangle;return Result;
  }
 }
 internal static void Run(Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,string output,Func<int,Sys4Argument[],Sys4VmTrace> execute)
 {
  var root=new DirectoryInfo(output);while(root!=null&&!File.Exists(Path.Combine(root.FullName,"Tools/Automation/Prepare-NativeSurfaceCopy289.py")))root=root.Parent;
  if(root==null)throw new InvalidOperationException("Copy fixture workspace missing.");
  var fixture=Path.Combine(root.FullName,"Tools/Artifacts/CombatC3Animated/NativeSurfaceCopy289Prepared");
  var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"oracle.bin"));
  if(input.Length!=229380||oracle.Length!=147460||BitConverter.ToInt32(input,0)!=4096||BitConverter.ToInt32(oracle,0)!=4096)throw new InvalidOperationException("Copy oracle incomplete.");
  var checks=0;void Check(bool yes,string label){checks++;if(!yes)throw new InvalidOperationException("Native copy: "+label);}
  Sys4Argument L(int value)=>new Sys4Argument(0,unchecked((uint)value));
  int[] Rect(Sys4NativeSourceRectangle rectangle)=>new[]{rectangle.Left,rectangle.Top,rectangle.Right,rectangle.Bottom};
  var copier=new Copier(sources);sources.PrepareCopier(copier);var rng=vm.RandomState;var beforeBlit=vm.FieldRenderState.BlitCount;
  var live=0;
  for(var n=0;n<4096;n++)
  {
   var at=4+56*n;int I(int offset)=>BitConverter.ToInt32(input,at+offset*4);
   sources.CaptureForSetup(70,64,64,new Sys4NativeSourceRectangle(I(6),I(7),I(8),I(9)));
   sources.CaptureForSetup(71,64,64,new Sys4NativeSourceRectangle(I(10),I(11),I(12),I(13)));
   var source=new Sys4NativeSourceRectangle(I(0),I(1),unchecked(I(0)+I(2)),unchecked(I(1)+I(3)));
   var destination=new Sys4NativeSourceRectangle(I(4),I(5),unchecked(I(4)+I(2)),unchecked(I(5)+I(3)));
   var available=Sys4NativeSurfaceCopy.Clip(ref source,ref destination,new Sys4NativeSourceRectangle(I(6),I(7),I(8),I(9)),new Sys4NativeSourceRectangle(I(10),I(11),I(12),I(13)));
   var expected=BitConverter.ToInt32(oracle,4+36*n)!=0;Check(available==expected,"empty predicate "+n);
   var s=Rect(source);var d=Rect(destination);
   for(var b=0;b<4;b++){Check(s[b]==BitConverter.ToInt32(oracle,8+36*n+4*b),"source paired clip");Check(d[b]==BitConverter.ToInt32(oracle,24+36*n+4*b),"destination paired clip");}
   var calls=copier.Calls;
   var trace=execute(0x207,new[]{L(70),L(71),L(I(0)),L(I(1)),L(I(2)),L(I(3)),L(I(4)),L(I(5))});
   Check(trace.StopReason!=Sys4VmStopReason.InvalidOperand&&trace.StopReason!=Sys4VmStopReason.UnsupportedOpcode&&vm.EntryControlState.Progress==17,"actual207 executes native progress");
   Check(copier.Calls==calls+(expected?1:0),"empty skips physical worker");
   Check(sources.TryReadCreatedFlag728(71,out var flag)&&flag==1,"destination728 on empty/live");
   if(expected){live++;var actualS=Rect(copier.Source);var actualD=Rect(copier.Destination);for(var b=0;b<4;b++){Check(actualS[b]==s[b],"actual source");Check(actualD[b]==d[b],"actual destination");}}
  }
  Check(live>0&&live<4096,"both empty and physical routes exercised");
  var noCalls=copier.Calls;
  var bad=execute(0x207,new[]{new Sys4Argument(99,0),L(71),new Sys4Argument(98,0),L(0),L(1),L(1),L(0),L(0)});
  Check(bad.StopReason==Sys4VmStopReason.InvalidOperand&&bad.StopLabel.Contains("0x62")&&vm.EntryControlState.Progress==17&&copier.Calls==noCalls,"source X precedes late ID error");
  var malformed=execute(0x207,new[]{L(70)});Check(malformed.StopReason==Sys4VmStopReason.InvalidOperand&&vm.EntryControlState.Progress==0,"arity before progress");
  bad=execute(0x207,new[]{L(998),L(997),L(0),L(0),L(1),L(1),L(0),L(0)});
  Check(bad.StopReason==Sys4VmStopReason.InvalidOperand&&sources.TryReadCreatedFlag728(997,out var missing)&&missing==1&&copier.Calls==noCalls,"missing source preserves destination metadata before internal error gate");
  sources.CaptureForSetup(70,64,64,new Sys4NativeSourceRectangle(0,0,64,64));sources.CaptureForSetup(71,64,64,new Sys4NativeSourceRectangle(0,0,64,64));copier.Result=false;
  bad=execute(0x207,new[]{L(70),L(71),L(0),L(0),L(1),L(1),L(0),L(0)});Check(bad.StopReason==Sys4VmStopReason.InvalidOperand&&copier.Calls==noCalls+1,"unprepared physical failure remains internal gate");copier.Result=true;
  Check(vm.RandomState==rng&&vm.FieldRenderState.BlitCount==beforeBlit,"no RNG/legacy blit changes");
  var sWarm=new Sys4NativeSourceRectangle(-3,-4,60,50);var dWarm=new Sys4NativeSourceRectangle(-2,-1,61,53);var bounds=new Sys4NativeSourceRectangle(0,0,64,64);
  for(var n=0;n<100;n++){var s=sWarm;var d=dWarm;Sys4NativeSurfaceCopy.Clip(ref s,ref d,bounds,bounds);}
  var allocated=GC.GetAllocatedBytesForCurrentThread();for(var n=0;n<4096;n++){var s=sWarm;var d=dWarm;if(!sources.CopyForCommand(70,71,s,d))throw new InvalidOperationException("Warm copy dispatch failed.");}allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;
  Check(allocated==0,"warm geometry/dispatch allocation free");
  File.WriteAllText(Path.Combine(output,"native-surface-copy-tests.json"),"{\"status\":\"PASS\",\"cases\":4096,\"checks\":"+checks+",\"nonempty\":"+live+",\"allocationBytes\":"+allocated+",\"scope\":\"Actual207 paired clipping, metadata and captured worker ownership; no physical copy pixels/native error policy/factory/video/gameplay acceptance\"}");
 }
}
