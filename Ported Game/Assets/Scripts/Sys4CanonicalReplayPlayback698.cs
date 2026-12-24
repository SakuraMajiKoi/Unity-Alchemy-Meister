#nullable enable
using System;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
// Entry state of the Room's Replay. Ordinary presentation is the default; the guarded
// form belongs to the player's optional filter (user decision 2026-12-24).
// Pure presentation policy and per-session capability state; no gameplay writes.
internal sealed class Sys4ReplayPlaybackPolicy698
{
 internal const int FirstScene=0x432E,CallOffset=0x3ACC,MenuIdle=0x75C;
 internal bool Protected{get;private set;}internal int Entries{get;private set;}internal int Returns{get;private set;}
 internal int SceneId{get;private set;}
 internal void Arm(int id){if(Protected||!Sys4ReplayAdmission704.Contains(id))throw new InvalidOperationException("Replay entry requires reviewed source capability");SceneId=id;Protected=true;Entries++;}
 internal void ReturnToMenu(){if(!Protected)return;Protected=false;Returns++;}
}
internal sealed class Sys4CanonicalReplayPlayback698
{
 private readonly Sys4Vm vm;private readonly Sys4CanonicalReplay696 shell;private readonly Sys4CanonicalSession session;
 internal readonly Sys4ReplayPlaybackPolicy698 Policy=new();
 internal bool UserPresentation700{get;}
 internal bool GuardedPreparation702{get;set;}
 internal bool Quarantine700=>Protected&&!UserPresentation700;
 internal bool Protected=>Policy.Protected;internal int SceneInstructions{get;private set;}internal int ImagePreparations{get;private set;}
 internal int SourceReads{get;private set;}internal int Captures{get;private set;}
 internal bool EntryYieldProven{get;private set;}
 private readonly byte[] black;
 private Sys4ResolvedScript? admittedRoot702;
 internal static bool AllowsPreparedMusic702(bool live,bool enabled,Sys4ResolvedScript? admitted,Sys4ResolvedScript candidate)
  =>live&&enabled&&Sys4ReplayAdmission704.Contains(candidate.NumericId)&&ReferenceEquals(admitted,candidate);
 internal bool OwnsPreparedMusic702(Sys4Vm candidate,Sys4ResolvedScript source)
  =>AllowsPreparedMusic702(Owns(candidate),UserPresentation700||GuardedPreparation702,admittedRoot702,source);
 internal Sys4CanonicalReplayPlayback698(Sys4CanonicalSession session,Sys4CanonicalRegisteredSources admission,bool userPresentation700=false)
 {
  UserPresentation700=userPresentation700;this.session=session;vm=session.Core.Vm;shell=session.Replay696??throw new InvalidOperationException("Replay shell required");
  var hmode=session.Closure[17717].Script;
  if(!hmode.TryGetInstruction(Sys4ReplayPlaybackPolicy698.CallOffset,out var call)||call.Opcode!=3||call.Argument(0).Type!=12||call.Argument(0).RawValue!=2)throw new InvalidOperationException("HMODE registered call changed");
  black=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];for(int n=3;n<black.Length;n+=4)black[n]=255;
  vm.OpaqueNativePresentation698=()=>Quarantine700;
  var priorRecords=session.Host.SuppressPhysicalRecords691;session.Host.SuppressPhysicalRecords691=()=>Quarantine700||priorRecords?.Invoke()==true;
  var priorPixels=session.Cold.Images!.ExcludedPixelSource693;session.Cold.Images.ExcludedPixelSource693=id=>Quarantine700||priorPixels?.Invoke(id)==true;
  var priorYield=vm.YieldAfterExternalCallPredicate;vm.YieldAfterExternalCallPredicate=id=>Protected&&id==Policy.SceneId||priorYield?.Invoke(id)==true;
  var priorInteractive=vm.InteractiveExternalCallPredicate;vm.InteractiveExternalCallPredicate=id=>Protected&&id==Policy.SceneId||priorInteractive?.Invoke(id)==true;
  var priorResolve=vm.ExternalScriptResolver!;
  vm.ExternalScriptResolver=id=>
  {
   if(!Protected)return priorResolve(id);
   if(id==Policy.SceneId)
   {
    if(!shell.Guarded||vm.ReplayActiveScript698!=17717||SourceReads!=Policy.Entries-1)throw new InvalidOperationException("Replay source capability origin/reuse refused");
    var resolved=admission.ReadFirstReplay698(id,vm,this,session.ScriptIdentities698);SourceReads++;admittedRoot702=resolved;
    return UserPresentation700?session.Adv!.PrepareReplayForUser700(resolved,this):GuardedPreparation702?session.Adv!.PrepareReplayGuarded702(resolved,this):resolved;
   }
   // A protected child can reuse an already prepared ordinary helper, but must
   // never enter normal scenario text/image preparation at this boundary.
   if(UserPresentation700)return priorResolve(id); // the ordinary boundary: prepared scripts, events and registered scenes
   admission.DemandNumeric(id);
   if(!session.Closure.TryGetValue(id,out var known))throw new NotSupportedException("Guarded Replay child is not prepared: resource="+id);
   return known;
  };
  vm.ManagedInstruction+=(script,i)=>
  {
   if(ReferenceEquals(script,hmode))
   {
    if(i.ByteOffset==Sys4ReplayPlaybackPolicy698.CallOffset)
    {
     if(!shell.Guarded||!session.Gallery693!.LivePrepared)throw new InvalidOperationException("Replay origin/preparation absent");
     var id=vm.ReadReplayOperand698(i.Argument(0));
     var category=vm.ReadReplayOperand698(new Sys4Argument(9,Sys4ReplayAdmission703.CategoryLocal));var slot=vm.ReadReplayOperand698(new Sys4Argument(9,Sys4ReplayAdmission703.SlotLocal));
     if(!Sys4ReplayAdmission704.MatchesEntry(category,slot,id)||!vm.TryGetGlobalInteger(ReplaySceneCatalog.TableBase+unchecked((uint)(category*ReplaySceneCatalog.CategoryStride+slot)),out var cell)||id!=cell)throw new InvalidOperationException("Replay selected authored cell is outside reviewed capability");
     EntryYieldProven=false;Policy.Arm(id);
    }
    else if(i.ByteOffset==Sys4ReplayPlaybackPolicy698.MenuIdle&&Protected)
    {
     if(vm.TryFindActiveScriptId(id=>id==Policy.SceneId,out _))throw new InvalidOperationException("Replay menu before scene retirement");
     Policy.ReturnToMenu();
    }
   }
   if(!Protected)return;
   if(vm.ReplayActiveScript698==Policy.SceneId)
   {
    if(!EntryYieldProven)
    {
     if(vm.LastExternalCallYieldScriptId!=Policy.SceneId||vm.ExternalCallYieldCount<Policy.Entries)
      throw new InvalidOperationException("Replay child executed before protected external-call yield");
     EntryYieldProven=true;
    }
    SceneInstructions++;
   }
   if(!UserPresentation700&&i.Opcode==0x1F9)
   {
    var id=vm.ReadReplayOperand698(i.Argument(0));var key=Sys4NativeImagePreparation701.PackKey(vm.ReadReplayOperand698(i.Argument(2)));
    session.Gallery693!.PrepareOpaqueSource698(id,key);ImagePreparations++;
   }
  };
 }
 internal bool Owns(Sys4Vm candidate)=>ReferenceEquals(candidate,vm)&&Protected&&shell.Guarded;
 internal void PrepareOpaqueImage702(int id)
 {
  if(!GuardedPreparation702||!Quarantine700||!Owns(vm))throw new InvalidOperationException("Guarded preparation capability absent");
  session.Gallery693!.PrepareOpaqueSource698(id,0);
 }
 internal bool TryCapture(byte[] destination)
 {
  if(!Quarantine700)return false;if(destination.Length!=black.Length)throw new ArgumentException("Replay publication geometry changed");Buffer.BlockCopy(black,0,destination,0,black.Length);Captures++;return true;
 }
}
}
