using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Legacy;
using Kamidori.Vfs;
using Kamidori.Scripting;

internal sealed class NativeJoinedRawBinding
{
    private sealed class Input : ISys4NativeFlaggedInputHost
    {
        public uint ReadHeldActionMask()=>0;public uint ReadFlaggedActionMask()=>0;
        public uint ReadConsumingActionMask()=>0;public void ConsumeEdges(){}
    }
    private sealed class Bgm : ISys4NativeBgmFadeBackend
    {
        internal int Calls;
        public int ReadStoredBaseVolume(){Calls++;return 10000;}
        public void SetBaseAndPhysicalVolume(int volume){Calls++;}public void StoreBaseVolume(int volume){Calls++;}
        public void ApplyPhysicalVolume(int volume){Calls++;}public void Start(int soundId,int loopMode){Calls++;}
        public bool IsPlaying(){Calls++;return false;}public void Stop(){Calls++;}
    }
    private sealed class RangeHost : ISys4NativeRangeRenderHost,ISys4NativeConfiguredViewOwner,ISys4NativeRawRecordOwner
    {
        internal readonly Sys4PreparedConfiguredViewHost View;internal readonly Sys4NativeGraphicsWaitState Manager;
        public Sys4NativeConfiguredViewState ConfiguredViewState {get;}
        public Sys4NativeRecordRegistry? NativeRecordRegistry {get;}
        internal int Begins,Visits;
        internal RangeHost(Sys4PreparedConfiguredViewHost view,Sys4NativeGraphicsWaitState manager,Sys4NativeConfiguredViewState state,Sys4NativeRecordRegistry? records=null)
        {View=view;Manager=manager;ConfiguredViewState=state;NativeRecordRegistry=records;}
        public int SelectedTargetB548=>0;public int OuterCompositeB61C=>1;public int DeviceMode48C=>0;public int OverlayB634=>0;
        public int PhysicalBeginScene(){Begins++;return 0;}public int PhysicalEndScene()=>0;
        public void SelectTarget(int id)=>throw new InvalidOperationException("Unexpected synthetic target selection");
        public void SaveAndResetOuterMatrix(){}public void RestoreOuterMatrix(){}
        public void UpdateConfiguredView(){Visits++;View.Update(Manager.ClockB56C);}
        public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState manager){}
        public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState manager)=>throw new InvalidOperationException("Unexpected synthetic record draw");
        public void DrawOverlay()=>throw new InvalidOperationException("Unexpected overlay");
        public void PublishTarget38()=>throw new InvalidOperationException("Unexpected target publication");
        public void PresentBackbuffer()=>throw new InvalidOperationException("Unexpected window presentation");
        public void ClearQueuedWork(){}
    }

 private readonly List<(int Anchor,uint Op,int Offset,int[] Args)> commands=new();
 private readonly Sys4Vm vm;private readonly Sys4NativeRecordRegistry records;private readonly Sys4Script script;
 private int at;internal int CommandCount=>at;internal int Checks {get;private set;}
 private static bool Raw(uint op)=>op is 0x1f6 or 0x1f7 or 0x214 or 0x215 or 0x21d or 0x1fb or 0x1fd or 0x1fe or 0x1ff or 0x217 or 0x219 or 0x21e or 0x21f or 0x202 or 0x203 or 0x220 or 0x230 or 0x231 or 0x232 or 0x233 or 0x234 or 0x235 or 0x239;
 internal NativeJoinedRawBinding(string root,IReadOnlyVfs vfs,JsonElement[] events,Sys4Vm vm,Sys4NativeRecordRegistry records)
 {
  this.vm=vm;this.records=records;records.PrepareRotationCommands();
  script=new Sys4Script(Sys4Header.Parse(vfs.ReadAllBytes("GAMESTART.BIN")),Array.Empty<Sys4Instruction>(),60);
  var boundaries=events.Where(e=>e.GetProperty("boundary").GetString()=="before").ToArray();var selected=boundaries.Select(e=>e.GetProperty("opcode").GetUInt32()).ToHashSet();var anchor=0;
  TitleAssetResolver.WorkspaceRoot=root;var session=new GameSession(vfs){InteractiveMessageWaits=true,TrackNativeInputBanks=true};
  session.PreparedPrologueVmObserver=observed=>observed.BeforeInstruction+=item=>{
   var i=item.Instruction;
   if(selected.Contains(i.Opcode)){
    Check(anchor<boundaries.Length,"bounded captured chronology");var expected=boundaries[anchor];
    Check(expected.GetProperty("opcode").GetUInt32()==i.Opcode&&expected.GetProperty("offset").GetInt32()==i.ByteOffset&&expected.GetProperty("ExecutedInstructionCount").GetInt64()==item.ExecutedInstructionCount,"all existing boundaries align in fresh capture");anchor++;
   }
   if(!Raw(i.Opcode))return;
   var args=i.Arguments.Select(a=>MovieEntryReview.Integer(observed,a).Value??throw new InvalidOperationException("Unresolved cold raw operand")).ToArray();commands.Add((anchor,i.Opcode,i.ByteOffset,args));
  };
  WorkspaceSaveService.LoadQuick(session,vfs);Check(anchor==boundaries.Length&&commands.Count==17482&&session.RecordedInputs.Count==142371&&session.Prologue!.Vm.RandomState==2888055511,$"fresh raw capture exact saved boundary anchors={anchor}/{boundaries.Length} commands={commands.Count}/17482 inputs={session.RecordedInputs.Count}/142371 rng={session.Prologue!.Vm.RandomState}/2888055511");
  var packet=File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeRecordPrefix299Fixture/commands.bin"));Check(Convert.ToHexString(SHA256.HashData(packet))=="D2AEBDECDD48EA3C1D672C8D198249D91F9642F53AB758E5B396C4EF3D6662E4","pinned independent raw fixture");
  using var reader=new BinaryReader(new MemoryStream(packet));Check(System.Text.Encoding.ASCII.GetString(reader.ReadBytes(8))=="NRPF299\0"&&reader.ReadInt32()==10563,"exact fixture envelope");
  foreach(var c in commands.Where(c=>c.Op is not (0x1f6 or 0x1f7 or 0x203 or 0x21d or 0x202 or 0x215 or 0x239))){Check(reader.ReadUInt32()==c.Op&&reader.ReadInt32()==c.Offset&&reader.ReadInt32()==c.Args.Length,"fresh raw opcode/offset/arity versus299");foreach(var a in c.Args)Check(reader.ReadInt32()==a,"fresh resolved numeric argument versus299");}
  Check(reader.BaseStream.Position==reader.BaseStream.Length,"exact raw fixture consumed");
 }
 internal void AdvanceBefore(int anchor)
 {
  while(at<commands.Count&&commands[at].Anchor<=anchor){var c=commands[at++];var args=c.Args.Select(a=>new Sys4Argument(0,unchecked((uint)a))).ToArray();if(c.Op==0x215)args[0]=new Sys4Argument(3,uint.MaxValue);var instruction=new Sys4Instruction(c.Offset,c.Op,"cold-native-numeric",args);Check(vm.ReplayColdRawForOwnedProbe(records,script,instruction,out var error),"canonical raw setter: "+error);}
 }
 internal string Finish()
 {
  AdvanceBefore(int.MaxValue);Check(at==17482,"all raw setters consumed");
  using var stream=new MemoryStream();using(var writer=new BinaryWriter(stream,System.Text.Encoding.UTF8,true)){writer.Write(records.Count);for(int n=0;n<records.Count;n++){var id=records.IdAt(n);var record=records.RequireExisting(id);writer.Write(id);for(int w=0;w<185;w++)writer.Write(record.Word(w*4));Check(record.Word(0x34)==0,"finite channels remain explicitly unaged");}}
  var digest=Convert.ToHexString(SHA256.HashData(stream.ToArray()));Check(records.Count==279,"complete cold registry after witnessed erase/reset commands");
  ValidateSeparateDispatch(digest);return digest;
 }

 private void ValidateSeparateDispatch(string expected)
 {
  var separate=new Sys4Vm();separate.EnableNativeInputBankShadow();separate.StartRootScript(script,"COLD_JOINED_COMPARISON.BIN");
  var manager=new Sys4NativeGraphicsWaitState(separate.TransitionState);var registry=new Sys4NativeRecordRegistry(manager);registry.PrepareRotationCommands();
  var state=new Sys4NativeConfiguredViewState(manager);var identity=new uint[16];for(var n=0;n<16;n++)identity[n]=n%5==0?0x3f800000u:0;
  var pivot=new Sys4PreparedWindowPivotHost(state,manager,()=>1,()=>throw new InvalidOperationException("Cold target query"),()=>throw new InvalidOperationException("Cold window query"));
  var view=Sys4PreparedConfiguredViewHost.CreateWindowAdjusted(state,manager,identity,pivot);var host=new RangeHost(view,manager,state,registry);
  var range=new Sys4NativeRangeRenderPass(separate.RenderState,registry,new Sys4NativeDeviceSceneState(0,0,0),manager,host);var queue=new Sys4NativeSurfaceTransitionQueue(manager);var wait=new Sys4PreparedGraphicsWaitHost(separate,manager,range,()=>0);
  var (_,journal)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new InvalidOperationException("Cold sleep"));
  separate.AttachRecordedNativePresentation(journal.Bind(()=>0),(ISys4NativeFlaggedInputHost)journal.BindInput(()=>0,new Input()),journal.BindBgm(()=>0,new Bgm()),()=>true,wait,queue,_=>{},range);
  var rng=separate.RandomState;
  foreach(var c in commands){var args=c.Args.Select(a=>new Sys4Argument(0,unchecked((uint)a))).ToArray();if(c.Op==0x215)args[0]=new Sys4Argument(3,uint.MaxValue);
   var instruction=new Sys4Instruction(60,c.Op,"cold-independent-dispatch",args);separate.StartRootScript(new Sys4Script(script.Header,new[]{instruction},64+8*args.Length),"COLD_JOINED_COMPARISON.BIN");var trace=separate.StepFrame(1);
   Check(trace.FrameExecutedInstructionCount==1&&trace.StopReason!=Sys4VmStopReason.InvalidOperand&&trace.StopReason!=Sys4VmStopReason.UnsupportedOpcode,"separate full VM dispatch");
  }
  using var stream=new MemoryStream();using(var writer=new BinaryWriter(stream,System.Text.Encoding.UTF8,true)){writer.Write(registry.Count);for(int n=0;n<registry.Count;n++){var id=registry.IdAt(n);writer.Write(id);for(int w=0;w<185;w++)writer.Write(registry.RequireExisting(id).Word(w*4));}}
  Check(Convert.ToHexString(SHA256.HashData(stream.ToArray()))==expected&&host.Begins==0&&host.Visits==0&&separate.RandomState==rng,"complete cold words equal separate full VM dispatch with no aging/RNG/draw");
 }
 private void Check(bool ok,string why){Checks++;if(!ok)throw new InvalidOperationException("Joined raw326: "+why);}
}
// Tools-only access to existing canonical setter; no production dispatch change.
namespace Kamidori.Scripting
{
 public sealed partial class Sys4Vm
 {
  internal bool ReplayColdRawForOwnedProbe(Sys4NativeRecordRegistry records,Sys4Script script,Sys4Instruction instruction,out string? error)=>TryNativeRawRecordInstruction(records,script,instruction,out error);
 }
}
