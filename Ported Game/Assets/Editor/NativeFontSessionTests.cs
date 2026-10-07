using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using Kamidori.Scripting;
internal static class NativeFontSessionTests
{
 internal static void Run(string fixture,string output,Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,Func<int,Sys4Argument[],Sys4VmTrace> execute,NativeFontSessionTextContext textContext=null)
 {
  var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
  if(input.Length!=4100||oracle.Length!=193668||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin"))))throw new InvalidOperationException("Complete raw font session fixture required.");
  var faces=new[]{"ＭＳ 明朝","ＭＳ ゴシック"};var faceBytes=Sys4TextEncoding.ShiftJis.GetBytes(faces[0]);
  var bootstrap=Sys4PreparedNativeFontBootstrap.Prepare(new byte[60],faceBytes);var p=bootstrap.CopyRecord(0);var r=bootstrap.CopyRecord(2);
  var catalog=Sys4PreparedNativeFontCatalog.Prepare(p,1,Array.Empty<byte[]>(),Array.Empty<uint>());var index=catalog.FindAnsi(faceBytes,faceBytes.Length);if(index<0)throw new InvalidOperationException("Known initial catalog family absent.");
  var layout=Sys4PreparedNativeFontLayout.Prepare(p,r,24,false,1,1,1,0,0,0,index,catalog.Pitch(index));
  var startupRecords=new byte[4][];for(var n=0;n<4;n++)startupRecords[n]=layout.CopyRecord(n);var initialGdi=Sys4PreparedNativeFontRebuild.Prepare(0,startupRecords,layout);
  var root=new Sys4PreparedNativeFontNode(layout,initialGdi,Sys4PreparedNativeFontFamilyHistory.PrepareBootstrap(faceBytes),faces[0],24,0,0,index,catalog.Pitch(index));
  var initialGM=new byte[20];for(var b=0;b<20;b++)initialGM[b]=layout.ReadByte(336+b);
  var packet=Sys4PreparedNativeDirectGlyph.Prepare(layout.CopyRecord(0),24,0,0,index,catalog.Pitch(index),unchecked((uint)layout.ReadIntReferenceBox()),0,0x30,5,initialGM);
  var checks=0;var operations=0;var calls=catalog.NativeCallCount+layout.NativeCallCount+packet.NativeCallCount+initialGdi.NativeCallCount;var rng=vm.RandomState;var times=new double[32*128];var timeAt=0;
  void Check(bool yes,string message){checks++;if(!yes)throw new InvalidOperationException("Native font session: "+message);}
  Sys4Argument L(int value)=>new Sys4Argument(0,unchecked((uint)value));
  void Verify(Sys4PreparedNativeFontSession owner,Sys4PreparedNativeDirectTextState shared,int sequence,int stage)
  {
   var at=4+(sequence*17+stage)*356;for(var b=0;b<356;b++)Check(owner.Current.Layout.ReadByte(b)==oracle[at+b],"owned x86 callback raw/field/reference/current state sequence="+sequence+" stage="+stage+" byte="+b);
   for(var b=0;b<20;b++)Check(shared.ReferenceByte(b)==oracle[at+336+b],"shared current31424 published by same callback owner");
   Check(owner.EpochCurrent&&owner.Current.Face==vm.TextState.FontFace,"completed callback preserves current native/logical ownership");
  }
  for(var sequence=0;sequence<32;sequence++)
  {
   var graph=new Sys4PreparedNativeFontGraph(root,catalog,1,1,1,0);var node=0;var size=24;var weight=0;var aspect=0;var face=faces[0];
   for(var step=0;step<16;step++)
   {
    var at=4+(sequence*16+step)*8;var op=BitConverter.ToInt32(input,at);var value=BitConverter.ToInt32(input,at+4);
    if(op==0x75)size=value;if(op==0x2bd)weight=value==0?0:700;if(op==0x2db)aspect=value;if(op==0x1a5)face=faces[value];
    node=graph.PrepareTransition(node,op==0x75?1:op==0x1a5?2:0,size,weight,aspect,face);
   }
   graph.PrepareRepeatedRebuild(node);graph.Seal();calls+=graph.NativeCallCount;
   vm.TextState.SetFontSize(24);vm.TextState.SetFontFace(faces[0]);vm.TextState.SetFontWeightEnabled(0);vm.TextState.SetNativeField313D0(0);vm.TextState.SetNativeField55C(1);
   if(textContext!=null){vm.TextState.SetColor(false,0xffffff);vm.TextState.SetColor(true,0);vm.TextState.SetLayoutPair(1,1);}
   var shared=new Sys4PreparedNativeDirectTextState(vm,sources,textContext==null?new[]{packet}:textContext.PreparePackets(graph),initialGM,99,99);var key=Sys4NativeDecoratedGlyphKey.Create(-24,0,2,0x30);if(textContext==null){shared.Cache.BeginMiss();shared.Cache.CompleteMiss(key,1);}
   var owner=new Sys4PreparedNativeFontSession(vm,sources,shared,graph);vm.PrepareNativeFontCommands(owner);Verify(owner,shared,sequence,0);
   if(textContext!=null){textContext.Bind(graph,owner,shared);textContext.Draw(owner,shared,sequence,0);}
   for(var step=0;step<16;step++)
   {
    var at=4+(sequence*16+step)*8;var op=BitConverter.ToInt32(input,at);var value=BitConverter.ToInt32(input,at+4);
    if(op==0x1a5)vm.SetGlobalString(709,faces[value]);var trace=execute(op,new[]{op==0x1a5?new Sys4Argument(5,709):L(value)});
    Check(trace.StopReason!=Sys4VmStopReason.InvalidOperand&&trace.StopReason!=Sys4VmStopReason.UnsupportedOpcode&&vm.EntryControlState.Progress==3,"actual canonical font opcode succeeds at native progress3");operations++;Verify(owner,shared,sequence,step+1);
    if(textContext==null)Check(shared.Native35598==99&&shared.Native3147C==99&&shared.Cache.TryFind(key,out var slot,out var resident)&&slot==0&&resident==1&&shared.Cache.HistoricalInsertCount==1,"all rebuilds/face selections preserve native cache and unrelated fields");
    else{textContext.Draw(owner,shared,sequence,step+1);Check(shared.Cache.TryFind(key,out _,out var resident)&&resident>0,"initial glyph remains resident across native raw font changes");}
    Check(owner.CurrentHistory.PrimaryCount==(step>=9?5:3)&&owner.CurrentHistory.RotatedCount==(step>=9?5:3),"native family history repeated/return selection preserves exact appended blanks");
   }
   Check(owner.RebuildGeneration==16,"effect/color/repeated family still rebuild");
   if(textContext!=null)textContext.Warm(owner);
   void Warm(){vm.TextState.SetColor(false,0xffffff);if(!owner.Rebuild()||!owner.EpochCurrent)throw new InvalidOperationException("Prepared native callback failed.");}
   for(var n=0;n<16;n++)Warm();var allocation=GC.GetAllocatedBytesForCurrentThread();
   for(var n=0;n<128;n++){var before=Stopwatch.GetTimestamp();Warm();times[timeAt++]=(Stopwatch.GetTimestamp()-before)*1000.0/Stopwatch.Frequency;}
   allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Check(allocation==0,"active raw callback allocates no graph/GDI/encoding work");
   var beforeNode=owner.CurrentNode;var beforeGeneration=owner.RebuildGeneration;var beforeFace=vm.TextState.FontFace;vm.SetGlobalString(709,"UNPREPARED_FONT_FIXTURE");var missing=execute(0x1a5,new[]{new Sys4Argument(5,709)});
   Check(missing.StopReason==Sys4VmStopReason.InvalidOperand&&owner.CurrentNode==beforeNode&&owner.RebuildGeneration==beforeGeneration&&vm.TextState.FontFace==beforeFace&&owner.EpochCurrent,"unprepared family gates before raw/logical changes");
   var missingSize=execute(0x75,new[]{L(23)});Check(missingSize.StopReason==Sys4VmStopReason.InvalidOperand&&vm.TextState.FontSize==23&&!owner.EpochCurrent&&owner.CurrentNode==beforeNode,"late unprepared size retains VM logical assignment and preceding raw owner");
   vm.TextState.SetFontSize(24);Check(!owner.EpochCurrent&&!owner.Rebuild(),"same logical values cannot revive an unaccepted epoch");
  }
  Array.Sort(times);Check(operations==512&&vm.RandomState==rng&&times[times.Length-1]<=16.67,"actual font callbacks preserve RNG and warm budget");
  if(textContext!=null)textContext.Finish();
  File.WriteAllText(Path.Combine(output,textContext==null?"native-font-session-tests.json":"native-font-session-bound-tests.json"),"{\"status\":\"PASS\",\"sequences\":32,\"operations\":512,\"states\":544,\"checks\":"+checks+",\"bytes\":193668,\"preparationGdiCalls\":"+calls+",\"allocationBytes\":0,\"activeGdiCalls\":0,\"samples\":"+timeAt+",\"p95Ms\":"+times[(int)(times.Length*.95)].ToString("R",CultureInfo.InvariantCulture)+",\"maxMs\":"+times[times.Length-1].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Same VM/source/shared geometry/cache successful sealed raw-font callback graph versus owned x86 sequence; actual075/076/077/078/2BD/2DB/1A5. Explicit catalog/config/raw root; text delegation/startup/GDI error/format reset/save/factory/video/gameplay remain required.\"}");
 }
}
