#nullable enable
using System;
namespace Kamidori.Scripting
{
//Presentation-only quarantine. The authored VM, choices, records, font state and
//input continue normally. No protected frame/text/voice is exported. Guard is
//armed before ROOM's call and retained until its clean idle after child return.
internal sealed class Sys4CanonicalAppendix691
{
 internal const int RoomCallOffset=0x11A4,RoomIdleOffset=0x67C;
 private readonly Sys4Vm vm;private readonly Sys4Script room;private readonly int width,height;
 private readonly byte[] background,black;private readonly bool backgroundOpaque;
 private readonly Func<bool>? nativeBackgroundProvenance;
 internal bool Guarded{get;private set;}internal bool HasBackgroundProvenance{get;private set;}
 internal int Entries{get;private set;}internal int Returns{get;private set;}internal int Captures{get;private set;}internal int BlackCaptures{get;private set;}
 internal Sys4CanonicalAppendix691(Sys4Vm vm,Sys4Script room,int width,int height,int imageWidth,int imageHeight,byte[] pixels,Func<bool>? nativeBackgroundProvenance=null)
 {
  this.vm=vm??throw new ArgumentNullException(nameof(vm));this.room=room??throw new ArgumentNullException(nameof(room));
  if(width<=0||height<=0||pixels==null||pixels.Length!=checked(imageWidth*imageHeight*4))throw new ArgumentException("Explicit prepared background geometry required.");
  if(!room.TryGetInstruction(RoomCallOffset,out var call)||call.Opcode!=3||call.ArgumentCount!=1||call.Argument(0).Type!=0||call.Argument(0).RawValue!=AppendixPresentationPolicy.ScriptId)throw new InvalidOperationException("ROOM Appendix call identity changed.");
  this.width=width;this.height=height;black=new byte[checked(width*height*4)];for(var n=3;n<black.Length;n+=4)black[n]=255;
  this.nativeBackgroundProvenance=nativeBackgroundProvenance;
  background=(byte[])pixels.Clone();backgroundOpaque=imageWidth==width&&imageHeight==height;
  for(var n=3;n<background.Length;n+=4)backgroundOpaque&=background[n]==255;
  vm.ManagedInstruction+=Observe;
  var priorVoiceGuard=vm.SuppressVoiceForExternalCallPredicate;
  vm.SuppressVoiceForExternalCallPredicate=id=>id==AppendixPresentationPolicy.ScriptId||priorVoiceGuard?.Invoke(id)==true;
 }
 private void Observe(Sys4Script script,Sys4Instruction i)
 {
  if(ReferenceEquals(script,room)&&i.ByteOffset==RoomCallOffset)
  {
   Guarded=true;Entries++;
   HasBackgroundProvenance=backgroundOpaque&&(nativeBackgroundProvenance!=null?nativeBackgroundProvenance():
    AppendixPresentationPolicy.TryCreateRoomBackground(vm.RenderState,out var safe)&&safe.TryGetLayer(AppendixPresentationPolicy.RoomBackgroundLayerId,out var layer)&&
    layer.X==0&&layer.Y==0&&layer.OffsetX==0&&layer.OffsetY==0&&layer.Width==width&&layer.Height==height);
  }
  if(Guarded&&ReferenceEquals(script,room)&&i.ByteOffset==RoomIdleOffset&&!AppendixPresentationPolicy.IsActive(vm)){Guarded=false;Returns++;}
 }
 internal static bool NativeBackgroundProvenance(Sys4NativeRecordRegistry records,int width,int height)
 {
  //Same policy identity through the canonical tables, never legacy shadows.
  var slot=AppendixPresentationPolicy.RoomBackgroundTextureId;
  if(records.QueryActiveSource(AppendixPresentationPolicy.RoomBackgroundLayerId)!=slot||
   !records.Surfaces.TryReadResourceIdentity(slot,out var id)||id!=AppendixPresentationPolicy.RoomBackgroundSourceId||
   !records.Surfaces.TryReadTextSource(slot,out var surface)||surface==null||!surface.MetricsKnown||surface.Width!=width||surface.Height!=height)return false;
  var record=records.RequireExisting(AppendixPresentationPolicy.RoomBackgroundLayerId);
  //4855E0 SetDraw: source RECT at8..14, destination FLOAT x/y at24/28.
  return record.Word(8)==0&&record.Word(12)==0&&record.Word(16)==(uint)width&&record.Word(20)==(uint)height&&record.Word(0x24)==0&&record.Word(0x28)==0;
 }
 internal bool TryCapture(byte[] destination)
 {
  if(!Guarded)return false;
  if(destination==null||destination.Length!=black.Length)throw new ArgumentException("Appendix publication geometry changed.");
  Buffer.BlockCopy(HasBackgroundProvenance?background:black,0,destination,0,black.Length);Captures++;if(!HasBackgroundProvenance)BlackCaptures++;return true;
 }
}
}
