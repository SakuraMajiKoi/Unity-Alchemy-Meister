#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
// Mandatory Gallery quarantine in the explicit Room development profile. The
// active canonical VM/state remains authoritative. No real Gallery pixel source
// enters the VFS pixel decoder; metadata-only reads use a separate bounded API.
internal sealed class Sys4CanonicalGallery693
{
 private readonly Sys4Vm vm;private readonly Sys4Script room;private readonly Sys4PreparedCachedImageLoader loader;
 private readonly Sys4CanonicalGallerySources693 plan;private readonly Sys4PreparedTargetRaster raster;private readonly Sys4PreparedRecordRasterHost host;private readonly Sys4HostKeyCursor keys;private readonly IReadOnlyVfs vfs;
 private readonly Func<int,bool,Sys4NativeImageRgba> prepareSafe;private readonly bool quarantine;
 private readonly Dictionary<(int Width,int Height),Sys4PreparedRecordRasterHost.PreparedSourcePayload> blacks=new();
 internal IReadOnlyList<int> DevelopmentClothing704{get;private set;}=Array.Empty<int>();
 internal bool LivePrepared{get;private set;}internal int RawMouseSamples{get;private set;}internal int LiveSafeSources{get;private set;}
 internal int ProtectedFullCount=>plan.Full.Count;internal int ProtectedThumbnailCount=>plan.Thumbnails.Count;
 internal bool Guarded{get;private set;}internal int Entries{get;private set;}internal int Returns{get;private set;}
 internal int HeaderBytes{get;private set;}internal int ThumbnailHeaders{get;private set;}
 internal int QuarantinedResolves=>loader.QuarantinedResolves693;
 internal Sys4CanonicalGallery693(Sys4Vm vm,Sys4Script room,Sys4CanonicalGallerySources693 plan,Sys4PreparedNativeImagePreparation images,
  Sys4PreparedCachedImageLoader loader,Sys4PreparedTargetRaster raster,Sys4PreparedRecordRasterHost host,Sys4HostKeyCursor keys,IReadOnlyVfs vfs,Func<int,bool,Sys4NativeImageRgba> prepareSafe,bool quarantine=true)
 {
  this.quarantine=quarantine;this.vm=vm;this.room=room;this.loader=loader;this.plan=plan;this.raster=raster;this.host=host;this.keys=keys;this.vfs=vfs;this.prepareSafe=prepareSafe;
  if(!room.TryGetInstruction(0x1084,out var call)||call.Opcode!=3||call.Argument(0).RawValue!=17716)throw new InvalidOperationException("ROOM Gallery call changed.");
  if(quarantine){loader.RequireNoPreparedProtected693(plan.IsProtected);images.ExcludedPixelSource693=plan.IsProtected;}
  // Black payloads for both protected destinations. Native input/deeper
  // viewer progression remains a separate proof after manual shell entry.
  PrepareProtected();
  foreach(var size in loader.PreparedDimensions693().ToArray())Black(size.Width,size.Height);
  host.BlackenRecord693=id=>quarantine&&Guarded&&(id>=CollectionShellPresentationPolicy.EntryLayerBase&&id<CollectionShellPresentationPolicy.EntryLayerBase+CollectionShellPresentationPolicy.GalleryEntryLayerCount||id==CollectionShellPresentationPolicy.GalleryFullDisplayLayer||id==2000);
  var prior=vm.SuppressVoiceForExternalCallPredicate;vm.SuppressVoiceForExternalCallPredicate=id=>quarantine&&id==17716||prior?.Invoke(id)==true;
  vm.ManagedInstruction+=(script,i)=>{
   if(i.Opcode==0x108&&Guarded)RawMouseSamples++;
   if(!ReferenceEquals(script,room))return;
   if(i.ByteOffset==0x1084){if(Guarded||!LivePrepared)throw new InvalidOperationException("Gallery requires live canonical catalog preparation before entry");Guarded=true;Entries++;}
   else if(i.ByteOffset==0x67C&&Guarded){Guarded=false;Returns++;}
  };
 }
 private Sys4PreparedRecordRasterHost.PreparedSourcePayload Black(int width,int height)
 {
  if(blacks.TryGetValue((width,height),out var known))return known;
  var pixels=new byte[checked(width*height*4)];for(var n=3;n<pixels.Length;n+=4)pixels[n]=255;
  var key=keys.Next();var edge=Math.Max(width,height);raster.PrepareSource(key,width,height,edge,pixels);var payload=host.PrepareSourcePayload(key,raster.PreparedSource(key),edge);
  host.PrepareBlackPayload693(width,height,payload);blacks.Add((width,height),payload);return payload;
 }
 private void PrepareProtected()
 {
  if(!quarantine)return;
  foreach(var id in plan.ProtectedSources695.OrderBy(x=>x))
  {
   if(loader.HasVariant(id,0,false))continue;
   Sys4CollectionHeader693.Fact fact;try{fact=Sys4CollectionHeader693.Read(vfs,id,plan.IsProtected);}catch(System.IO.FileNotFoundException){continue;}
   HeaderBytes=checked(HeaderBytes+fact.BytesRead);ThumbnailHeaders++;loader.PrepareQuarantined693(id,fact.Width,fact.Height,fact.HeaderSha256,Black(fact.Width,fact.Height));
  }
 }
 internal void PrepareOpaqueSource698(int id,uint key)
 {
  if(loader.HasVariant(id,key,false))return;
  var fact=Sys4CollectionHeader693.Read(vfs,id,_=>true);
  loader.PrepareOpaqueVariant698(id,key,fact.Width,fact.Height,fact.HeaderSha256,Black(fact.Width,fact.Height));
 }
 internal void CompleteAtTitle()
 {
  if(LivePrepared)return;if(Guarded)throw new InvalidOperationException("Gallery preparation cannot cross active origin");
  plan.IncludeLive(vm);if(quarantine)loader.RequireNoPreparedProtected693(plan.IsProtected);
  PrepareProtected();
  foreach(var id in plan.LiveSafeImages(vm).OrderBy(x=>x))
  {
   if(quarantine&&(plan.Presentation695.Contains(id)||plan.Replay696?.IsProtected(id)==true))continue; // Explicit conservative shared-source black lease.
   if(quarantine&&plan.IsProtected(id))throw new InvalidOperationException("Gallery live safe/protected source ownership overlaps: resource="+id);
   if(!loader.HasVariant(id,0,false)){prepareSafe(id,false);LiveSafeSources++;}
  }
  foreach(var size in loader.PreparedDimensions693().ToArray())Black(size.Width,size.Height);
  DevelopmentClothing704=Sys4DevelopmentGalleryClothing704.Apply(vm,plan.Categories);
  LivePrepared=true;
 }
}
}
