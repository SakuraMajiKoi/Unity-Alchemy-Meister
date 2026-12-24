#nullable enable
using System;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
 // Presentation only, explicit development profile. Never filter script string
 // evaluation/assignments/choices, and never read original text for projection.
 internal Func<bool>? OpaqueNativePresentation698;
 internal int OpaqueNativeTextReads698{get;private set;}
 internal int? ReplayActiveScript698=>_activeScriptId;
 internal const string ReplayOpaqueText698="ID 0000432E";
 internal string ReadNativePresentation698(Sys4Script script,Sys4Argument argument,out string? error,bool ruby=false)
 {
  if(OpaqueNativePresentation698?.Invoke()==true){error=null;OpaqueNativeTextReads698++;return ruby?"":ReplayOpaqueText698;}
  return ReadString(script,argument,out error);
 }
 // Quarantine removes ruby presentation entirely; an empty native ruby
 // reading is a different, still-unrecovered contract. Default path retains
 // the existing native1023-byte/first-NUL buffer semantics.
 internal byte[]? NativeRubyPresentation704(string text)
 {
  if(OpaqueNativePresentation698?.Invoke()==true)return null;
  var raw=Sys4TextEncoding.ShiftJis.GetBytes(text);var cut=Array.IndexOf(raw,(byte)0);if(cut<0)cut=raw.Length;if(cut>1023)cut=1023;
  var reading=new byte[cut];Array.Copy(raw,reading,cut);return reading;
 }
 // 964: the text a command is about to read; null when it cannot be read (the command reports that).
 internal string? PeekText964(Sys4Script script,Sys4Argument argument){var text=ReadString(script,argument,out var error);return error==null?text:null;}
 internal int ReadReplayOperand698(Sys4Argument argument)
 {
  var value=Read(argument,out var error);if(error!=null)throw new InvalidOperationException("Replay numeric operand unavailable");return value;
 }
 //0041AA70: progress5 is distinct from renderer mode0. Native reads duration
 //three times, starts63634, flushes input, then sets up the black-to-source fade.
 private bool TryNativeRevealTransition698(Sys4Instruction instruction,out string? error)
 {
  error=null;var transition=_nativeTargetTransition;
  if(transition==null||instruction.ArgumentCount!=2){error="Native0x21 requires canonical transition owner and two operands";return false;}
  EntryControlState.SetProgress(5);
  try
  {
   if((NativeHostFlagsA5198&0x08000000u)!=0){var shown=Read(instruction.Argument(0),out error);if(error!=null)return false;transition.DrawSkipped(shown);return true;}
   TransitionState.SetNativeControlFlag(8);
   var threshold=Read(instruction.Argument(1),out error);if(error!=null)return false;
   var duration=Read(instruction.Argument(1),out error);if(error!=null)return false;
   var interval=threshold<=64?duration:(duration+((duration>>31)&15))>>4;
   transition.Timer.Start(TimerState.ObserveNativeDeadlineOrigin(),interval);
   FlushNativeInput();
   var stepDuration=Read(instruction.Argument(1),out error);if(error!=null)return false;
   var source=Read(instruction.Argument(0),out error);if(error!=null)return false;
   _nativeTargetTransitionByteOffset=instruction.ByteOffset;_nativeTargetTransitionOpcode=0x21;
   transition.SetupReveal698(source,Sys4NativeTargetTransition.StepFor(stepDuration));return true;
  }
  catch(NotSupportedException e){error=e.Message;return false;}
 }
}
}
