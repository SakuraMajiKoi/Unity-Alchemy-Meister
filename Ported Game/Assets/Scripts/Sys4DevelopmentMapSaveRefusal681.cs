#nullable enable
using System;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
 private Sys4Script? developmentMapSaveRefusal681;
 internal int DevelopmentMapSaveRefusals681 {get;private set;}
 internal bool DevelopmentMapSavePolicyBound849=>developmentMapSaveRefusal681!=null;
 //Explicit opt-in development divergence, not a native save implementation.
 //Native428610 opens SAVE%2.2d.DAT CREATE_ALWAYS; failure428721..428738
 //writes result1 through426750. This policy refuses before path/IO effects.
 internal void AttachDevelopmentMapSaveRefusal681(Sys4Script map)
 {
  if(developmentMapSaveRefusal681!=null)throw new InvalidOperationException("Map development save refusal already attached");
  bool Arg(Sys4Instruction i,int n,int type,uint value)=>i.Argument(n).Type==type&&i.Argument(n).RawValue==value;
  if(!map.TryGetInstruction(0x12E4,out var save)||save.Opcode!=0x19E||save.ArgumentCount!=2||!Arg(save,0,3,0x4F8)||!Arg(save,1,3,0xFD42D)||
     !map.TryGetInstruction(0x12F8,out var compare)||compare.Opcode!=0x5A||!Arg(compare,0,9,0xD33)||!Arg(compare,1,3,0x4F8)||!Arg(compare,2,0,0)||
     !map.TryGetInstruction(0x1314,out var branch)||branch.Opcode!=0xA0||!Arg(branch,0,9,0xD33)||!Arg(branch,1,0,uint.MaxValue)||!Arg(branch,2,0,0x6CC))
   throw new InvalidOperationException("ALLMAP native-save/refusal branch source changed");
  developmentMapSaveRefusal681=map;
 }
 private bool TryDevelopmentMapSaveRefusal681(Sys4Instruction i,out string? error)
 {
  error=null;if(i.ByteOffset!=0x12E4||i.ArgumentCount!=2){error="Development Map save refusal outside admitted authored site";return false;}
  EntryControlState.SetProgress(5);
  //Operand2 is still evaluated; policy deliberately omits native root lookup,
  //dialogs, headers and serialization. Never report this refusal as a save.
  Read(i.Argument(1),out error);if(error!=null)return false;
  if(!TryWrite(i.Argument(0),1,ref error))return false;
  DevelopmentMapSaveRefusals681++;return true;
 }
}
}
