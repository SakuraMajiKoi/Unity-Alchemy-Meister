using System.Text.Json;
using System.Security.Cryptography;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class Appendix691Tests
{
 internal static void Run(string root,string output)
 {
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var bytes=vfs.ReadAllBytes("ROOM.BIN");var real=Sys4ScriptParser.Parse(bytes);var hash=Convert.ToHexString(SHA256.HashData(bytes));
  if(hash!="1B71A7F5F7CB03A187B89B507023DC6AAB2C4F1B62DF896A0F13967D62CFD10D")throw new Exception("ROOM matched source changed");
  var hosokuBytes=vfs.ReadAllBytes("HOSOKU.BIN");var hosoku=Sys4ScriptParser.Parse(hosokuBytes);
  if(Convert.ToHexString(SHA256.HashData(hosokuBytes))!="7A02EA3FCD1C54346FAD23ABCB985979F091757576CDA37EEC7F5173A686459B"||hosoku.Instructions.Any(i=>i.Opcode==0x1F9))throw new Exception("Appendix source/image boundary changed");
  var bunkiBytes=vfs.ReadAllBytes("BUNKI.BIN");var bunki=Sys4ScriptParser.Parse(bunkiBytes);
  File.WriteAllText(Path.Combine(output,"bunki-input-metadata.json"),JsonSerializer.Serialize(new{sha256=Convert.ToHexString(SHA256.HashData(bunkiBytes)),callbacks=bunki.Instructions.Select(i=>new{at=i.ByteOffset,op=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,value=a.Type==2?0:a.RawValue})}),scope="Numeric control flow only; all string operands redacted; no strings, text, media or render output."}));
  var checks=0;void Check(bool yes,string why){checks++;if(!yes)throw new Exception("Appendix691: "+why);}
  Check(bunki.TryGetInstruction(0x1250,out var arm)&&arm.Opcode==0x135&&arm.Argument(0).Type==9&&arm.Argument(0).RawValue==0xB&&arm.Argument(1).Type==0&&arm.Argument(1).RawValue==2,"matched BUNKI neutral-sample arm bit2");
  Check(bunki.TryGetInstruction(0xDF8,out var cancel)&&cancel.Opcode==0x56&&cancel.Argument(1).Type==9&&cancel.Argument(1).RawValue==0x99&&cancel.Argument(2).Type==0&&cancel.Argument(2).RawValue==4,"matched BUNKI cancel requires neutral arm");
  var records=new Sys4NativeRecordRegistry(new Sys4NativeGraphicsWaitState());
  const int slot=AppendixPresentationPolicy.RoomBackgroundTextureId,layerId=AppendixPresentationPolicy.RoomBackgroundLayerId;
  Check(!Sys4CanonicalAppendix691.NativeBackgroundProvenance(records,2,3),"missing canonical background is refused");
  records.Surfaces.CaptureForSetup(slot,2,3,new Sys4NativeSourceRectangle(0,0,2,3));
  records.Surfaces.CaptureReleaseFactsForSetup(slot,AppendixPresentationPolicy.RoomBackgroundSourceId,0,null,null);
  var raw=records.EnsureForCommand(layerId);raw.SetDraw(slot,0,0,2,3,0,0,0);
  Check(Sys4CanonicalAppendix691.NativeBackgroundProvenance(records,2,3),"canonical raw geometry/resource/active record admitted without legacy shadow");
  Check(!Sys4CanonicalAppendix691.NativeBackgroundProvenance(records,3,3),"wrong canonical geometry refused");
  raw.SetPosition(1,0,0);Check(!Sys4CanonicalAppendix691.NativeBackgroundProvenance(records,2,3),"shifted canonical background refused");raw.SetPosition(0,0,0);
  records.Surfaces.CaptureReleaseFactsForSetup(slot,AppendixPresentationPolicy.RoomBackgroundSourceId+1,0,null,null);
  Check(!Sys4CanonicalAppendix691.NativeBackgroundProvenance(records,2,3),"changed canonical resource identity refused");
  foreach(var valid in new[]{true,false})
  {
   Sys4Argument A(int n)=>new(0,unchecked((uint)n));
   Sys4Instruction I(int at,uint op,params Sys4Argument[] args)=>new(at,op,"opaque-fixture",args);
   var room=new Sys4Script(real.Header,new[]{I(0x11A4,3,A(AppendixPresentationPolicy.ScriptId)),I(0x11B0,0x8C,A((0x67C-Sys4Header.Size)/4)),I(0x67C,0xC8,A(1)),I(0x688,2)},0x11BC);
   var child=new Sys4Script(real.Header,new[]{I(60,3,A(53)),I(72,2)},76);
   var choice=new Sys4Script(real.Header,new[]{I(60,0xC8,A(1)),I(72,2)},76);
   var vm=new Sys4Vm();vm.ExternalScriptResolver=id=>id==AppendixPresentationPolicy.ScriptId?new(id,"HOSOKU.BIN",child):id==53?new(id,"BUNKI.BIN",choice):throw new Exception("Unexpected synthetic call");
   vm.SuppressVoiceForExternalCallPredicate=id=>id==999;
   var pixels=Enumerable.Range(0,24).Select(n=>n%4==3?(byte)255:(byte)(n+1)).ToArray();
   var guard=new Sys4CanonicalAppendix691(vm,room,2,3,2,3,pixels);
   Check(vm.SuppressVoiceForExternalCallPredicate(999),"pre-existing voice predicate retained");
   var target=new byte[24];Check(!guard.TryCapture(target),"inactive guard leaves normal capture route");
   var childObserved=false;var returnedOriginObserved=false;
   vm.ManagedInstruction+=(sc,i)=>{
    if(ReferenceEquals(sc,choice)&&i.ByteOffset==60)
    {
     childObserved=true;Check(guard.Guarded&&AppendixPresentationPolicy.IsActive(vm),"child retains Appendix origin");
     Check(vm.AudioState.SuppressVoicePresentationRequests,"voice requests suppressed at child origin");
     vm.AudioState.PlayVoice(1,0);Check(vm.AudioState.LastVoiceRequestSuppressed,"queued request carries suppression bit");
     Check(guard.TryCapture(target),"guard handles capture without framebuffer/VFS access");
     Check(guard.HasBackgroundProvenance==valid,"background provenance classification");
     for(var n=0;n<target.Length;n++)Check(target[n]==(valid?pixels[n]:n%4==3?(byte)255:(byte)0),"exact synthetic known background or opaque black");
    }
    if(ReferenceEquals(sc,room)&&i.ByteOffset==0x11B0){returnedOriginObserved=true;Check(guard.Guarded&&!AppendixPresentationPolicy.IsActive(vm),"guard retained after origin returned until clean idle");Check(vm.AudioState.LastVoiceRequestSuppressed,"request remains suppressed after child return");}
   };
   vm.StartRootScript(room,"ROOM.BIN");
   vm.RenderState.LoadTexture(AppendixPresentationPolicy.RoomBackgroundSourceId,AppendixPresentationPolicy.RoomBackgroundTextureId,-1,2,3);
   vm.RenderState.Draw(AppendixPresentationPolicy.RoomBackgroundLayerId,AppendixPresentationPolicy.RoomBackgroundTextureId,0,0,2,3,valid?0:1,0);
   var rng=vm.RandomState;Sys4VmTrace? trace=null;
   for(var n=0;n<100;n++){vm.TimerState.AdvanceHostTime(2);trace=vm.StepFrame(1);if(trace.StopReason==Sys4VmStopReason.Completed)break;Check(trace.StopReason is Sys4VmStopReason.StepLimit or Sys4VmStopReason.Waiting,"bounded numeric route continues");}
   Check(trace?.StopReason==Sys4VmStopReason.Completed&&childObserved&&returnedOriginObserved,"actual VM call/child/return/idle route completes");
   Check(!guard.Guarded&&guard.Entries==1&&guard.Returns==1,"only clean ROOM idle releases guard");
   Check(!vm.AudioState.SuppressVoicePresentationRequests&&vm.AudioState.LastVoiceRequestSuppressed,"current suppression ends, queued origin remains");
   Array.Fill(target,(byte)17);Check(!guard.TryCapture(target)&&target.All(x=>x==17),"post-return normal route is untouched");Check(vm.RandomState==rng,"presentation guard consumes no RNG");
  }
  File.WriteAllText(Path.Combine(output,"appendix-guard.json"),JsonSerializer.Serialize(new{status="PASS",checks,roomSha256=hash,scope="Real matched ROOM/HOSOKU numeric source checks; synthetic actual VM nested calls, retained origin, voice request tagging, exact known-background/black output and release. No protected frames, media, text projection, native/Unity/performance acceptance."},new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine("Appendix691 guard PASS checks="+checks);
 }
}
