using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class VisualNovel679ControlTests
{
 internal static void Run(string root,string output)
 {
  Directory.CreateDirectory(output);int checks=0;void C(bool ok,string why){checks++;if(!ok)throw new Exception("VN679: "+why);}
  var raw=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var vfs=Sys4CanonicalRegisteredSources.Read(raw).Guard(raw);var header=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SC0000.BIN")).Header;
  static Sys4Argument L(int v)=>new(0,unchecked((uint)v));static Sys4Argument G(uint v)=>new(3,v);
  foreach(var value in new[]{0,1,-1,int.MinValue,int.MaxValue})
  {
   var vm=new Sys4Vm();var device=new Sys4NativeDeviceInput(false,false);using var lease=device.BindSkipLevel(()=>vm.TextState.NativeField13DC!=0);
   var script=new Sys4Script(header,new[]{new Sys4Instruction(60,0x88,"set",new[]{L(value)}),new Sys4Instruction(72,0x19a,"query",new[]{G(77)})},84);
   vm.NativeHostFlagsA5198=0x08000201;vm.StartRootScript(script,"CONTROL679.BIN");vm.StepFrame(2);
   C(vm.TextState.NativeField13DC==value&&vm.TextState.NativeField59388==value&&vm.TryGetGlobalInteger(77,out var got)&&got==value,"88/19A raw signed setting");
   C(vm.EntryControlState.Progress==3&&vm.TextState.NativeField71F20==(value==0?0:1),"88 progress and nonzero latch");
   C((vm.NativeHostFlagsA5198&0x08000000u)==(value==0?0u:0x08000000u),"zero clears skip flag only");
   C(device.ReadHeldActionMask()==0&&device.ReadConsumingActionMask()==(value==0?0u:0x40u)&&device.ReadFlaggedActionMask()==(value==0?0u:0x40u),"FD4 alias affects consuming and flagged families, not held family");
   vm.TextState.NativeField13DC=0;C(device.ReadConsumingActionMask()==0,"live VM clear observed without cached input shadow");
   bool refused=false;try{device.BindSkipLevel(()=>false);}catch(InvalidOperationException){refused=true;}C(refused,"second owner refused");
   lease.Dispose();lease.Dispose();using var rebound=device.BindSkipLevel(()=>true);C(device.ReadConsumingActionMask()==0x40,"retired session permits fresh binding");
  }
  foreach(var flags in new[]{0u,0x80000000u,0xc0000000u,0x12345u})
  {
   var context=new Sys4EntryControlState();var transfer=new Sys4ControlTransferState();var live=flags;
   C(transfer.TryNativeRoute(context,64,"ROOT",ref live,out var target,out _)&&!target.HasValue&&context.Progress==1&&live==flags,"missing first target preserves flags and publishes progress1");
   context.Register(128,256);
   C(transfer.TryNativeRoute(context,64,"ROOT",ref live,out target,out _)&&target==128&&live==0&&context.Progress==0&&transfer.TransferFlags==(flags|0x06000000u),"first transfer saves live flags and clears wait");
   C(transfer.TryNativeRoute(context,132,"ROOT",ref live,out target,out _)&&target==256&&transfer.TransferFlags==((flags|0x02000000u)&~0x04000000u),"second transfer retains original return record");
   C(transfer.TryComplete(context,"ROOT",out target,out _)&&target==64&&transfer.SavedControlFlags==(flags&~0x06000000u)&&transfer.TransferFlags==0,"07C restores original flags after second route");
  }
  NativeDeadlineTimerTests.Run(output);
  {
   var vm=new Sys4Vm();vm.TextState.InitializeNativeAutoMessageTimes();C(vm.TextState.VoicedAutoMessageTime==500&&vm.TextState.UnvoicedAutoMessageTime==2000,"native first-run delay defaults");
   uint now=1000;var (_,clock)=WorkspaceHostClockJournal.Record(0,0,()=>now,_=>throw new Exception("unexpected sleep"));vm.TimerState.AttachNativeClock(clock.Bind(()=>0));
   void Auto(int value){vm.StartRootScript(new Sys4Script(header,new[]{new Sys4Instruction(60,0x1b7,"auto",new[]{L(value)})},72),"AUTO679.BIN");vm.StepFrame(1);}
   var poll=typeof(Sys4Vm).GetMethod("PollNativeAutoMessage",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!;
   Auto(1);vm.VoiceTextPlaybackState.SetNativeFields(0,0,0,0,1);
   C((string?)poll.Invoke(vm,null)=="native-auto-voice-delay"&&vm.VoiceTextPlaybackState.NativeField7208C==0&&vm.NativeAutoTimer63784.Origin==0&&vm.NativeAutoTimer63784.Duration==500,"absent voice manager clears voice flag then arms dedicated voiced timer in recorded virtual time");
   now=1100;C(poll.Invoke(vm,null)==null&&vm.NativeAutoMessageCompletions==0,"voiced timer remains pending before deadline");
   vm.TextState.TrySetAutoMessageTime(0,0);vm.VoiceTextPlaybackState.SetNativeFields(0,0,0,0,1);poll.Invoke(vm,null);
   C(vm.NativeAutoTimer63784.Duration==100&&vm.NativeAutoTimer63784.Origin==100,"zero message delay selects native100ms fallback before timer1ms coercion");
   vm.VoiceTextPlaybackState.SetNativeFields(1,0,0,0,1);bool refused=false;
   try{poll.Invoke(vm,null);}catch(System.Reflection.TargetInvocationException e)when(e.InnerException is NotSupportedException){refused=true;}
   C(refused&&vm.VoiceTextPlaybackState.NativeField7208C==1,"present voice manager without shared recorded query refuses before clearing");
   Auto(0);C(poll.Invoke(vm,null)==null&&vm.VoiceTextPlaybackState.NativeField7208C==1,"disabled Auto does not mutate voice phase");
  }
  File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Native88/19A signed values and alias lifetime;199/07C numeric route flags; existing deadline arithmetic. No player or native pixel acceptance."}));
  Console.WriteLine("VN679 controls PASS checks="+checks);
 }
}
