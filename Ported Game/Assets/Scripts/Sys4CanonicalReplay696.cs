#nullable enable
using System;
namespace Kamidori.Scripting
{
// Shell origin guard. Registered-scene admission remains refused separately.
internal sealed class Sys4CanonicalReplay696
{
 private readonly Sys4CanonicalGallery693 prepared;
 internal bool Guarded{get;private set;}internal int Entries{get;private set;}internal int Returns{get;private set;}internal int RawMouseSamples{get;private set;}
 internal int HeaderBytes=>prepared.HeaderBytes;internal int QuarantinedResolves=>prepared.QuarantinedResolves;
 internal static bool MustBlacken(int id)=>id==2000||id>=CollectionShellPresentationPolicy.EntryLayerBase&&id<CollectionShellPresentationPolicy.EntryLayerBase+CollectionShellPresentationPolicy.ReplayEntryLayerCount;
 internal Sys4CanonicalReplay696(Sys4Vm vm,Sys4Script room,Sys4PreparedRecordRasterHost host,Sys4CanonicalGallery693 prepared,bool quarantine=true)
 {
  this.prepared=prepared;
  if(!room.TryGetInstruction(0x10D4,out var call)||call.Opcode!=3||call.Argument(0).RawValue!=17717)throw new InvalidOperationException("ROOM Replay call changed");
  var priorBlack=host.BlackenRecord693;host.BlackenRecord693=id=>quarantine&&Guarded&&MustBlacken(id)||priorBlack?.Invoke(id)==true;
  var priorVoice=vm.SuppressVoiceForExternalCallPredicate;vm.SuppressVoiceForExternalCallPredicate=id=>quarantine&&id==17717||priorVoice?.Invoke(id)==true;
  vm.ManagedInstruction+=(script,i)=>{
   if(Guarded&&i.Opcode==0x108)RawMouseSamples++;
   if(!ReferenceEquals(script,room))return;
   if(i.ByteOffset==0x10D4){if(Guarded||!prepared.LivePrepared)throw new InvalidOperationException("Replay requires prepared canonical catalog");Guarded=true;Entries++;}
   else if(i.ByteOffset==0x67C&&Guarded){Guarded=false;Returns++;}
  };
 }
}
}
