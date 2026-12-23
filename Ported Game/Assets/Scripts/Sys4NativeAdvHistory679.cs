#nullable enable
using System;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeAdvLayouts
{
 //Native451F00: query relative toD70; does not publish a new cursor.
 internal (int Slot,int RecordIndex) QueryHistory(int delta)
 {
  var missing=(-1,-1);if(history.Count==0)return missing;
  var index=ReadHistoryCursor();if(index<0)throw new NotSupportedException("Native history negative cursor is outside reached domain");
  if(delta<0)
  {
   var remaining=unchecked(-delta);
   while(remaining>0)
   {
    if(index>=history.Count)throw new NotSupportedException("Native history reverse cursor exceeds group vector");
    var reference=history[index].RecordIndex;if(reference==0||index<=0)return missing;
    while(true)
    {
     if(--index<0)return missing;var record=history[index].RecordIndex;
     if(record!=reference&&(HistoryFlags950(record)&2)==0)break;
     if(index==0)return missing;
    }
    remaining--;
   }
  }
  else if(delta>0)
  {
   while(delta-->0)
   {
    if(index>=history.Count)throw new NotSupportedException("Native history forward cursor exceeds group vector");
    var reference=history[index].RecordIndex;
    while(true)
    {
     if(++index>=history.Count)return missing;var record=history[index].RecordIndex;
     if(record==history[history.Count-1].RecordIndex)return missing;
     if(record!=reference&&(HistoryFlags950(record)&2)==0)break;
    }
   }
  }
  return index<history.Count&&!HideRestored950(history[index].RecordIndex)?history[index]:missing;
 }
 internal void AddHistoryMetadata(int slot,uint flags,int raw14,int raw18)
 {AddTextHistory(Resolve(slot),flags,0,0,0,0,0,0,unchecked((uint)raw14),unchecked((uint)raw18),0,"");}
 internal (bool Found,int Value) QueryHistoryMetadata(int start,int selector)
 {
  bool found=false;int value=0;
  if((uint)start>=(uint)textHistory.Count||HideRestored950(start))return(false,0);
  for(var n=start;n<textHistory.Count;n++)
  {
   if(n!=start&&(textHistory[n].Flags&1)!=0)break;var r=textHistory[n];
   if((r.Flags&0x20000000u)!=0&&unchecked((int)r.Color554)==selector){found=true;value=unchecked((int)r.Color550);}
  }
  return(found,value);
 }
 internal (int Resource,int Loop) QueryHistoryVoice(int start)
 {
  int resource=-1,loop=-1;if((uint)start>=(uint)textHistory.Count||HideRestored950(start))return(resource,loop);
  for(var n=start;n<textHistory.Count;n++)
  {
   if(n!=start&&(textHistory[n].Flags&1)!=0)break;var r=textHistory[n];
   if((r.Flags&0x40000000u)!=0){resource=unchecked((int)r.Color550);loop=unchecked((int)r.Color554);}
  }
  return(resource,loop);
 }
}
public sealed partial class Sys4Vm
{
 private bool TryNativeHistory679(Sys4Instruction i,out string? error)
 {
  error=null;var count=i.Opcode==0x1d0?3:i.Opcode==0x1d2?2:i.Opcode==0x1d3?5:4;
  if(i.ArgumentCount!=count){error="Native history operand count differs";return false;}
  EntryControlState.SetProgress(1+2*count);
  if(i.Opcode==0x1d2)
  {
   if(TbState!=0)return true;
   var payload=Read(i.Argument(1),out error);if(error!=null)return false;var selector=Read(i.Argument(0),out error);if(error!=null)return false;
   nativeAdvLayouts!.AddHistoryMetadata(0,0x20000000u,payload,selector);return true;
  }
  if(i.Opcode==0x1d0)
  {
   var delta=Read(i.Argument(2),out error);if(error!=null)return false;(int Slot,int RecordIndex) pair;
   try{pair=nativeAdvLayouts!.QueryHistory(delta);}catch(NotSupportedException e){error=e.Message;return false;}
   return TryWrite(i.Argument(0),pair.Slot,ref error)&&TryWrite(i.Argument(1),pair.RecordIndex,ref error);
  }
  var kind=0;if(i.Opcode==0x1d3){kind=Read(i.Argument(4),out error);if(error!=null)return false;}
  var start=Read(i.Argument(3),out error);if(error!=null)return false;
  _=Read(i.Argument(2),out error);if(error!=null)return false; //Native evaluates the unused slot.
  if(i.Opcode==0x1d3)
  {var result=nativeAdvLayouts!.QueryHistoryMetadata(start,kind);return TryWrite(i.Argument(0),result.Found?1:0,ref error)&&TryWrite(i.Argument(1),result.Value,ref error);}
  var voice=nativeAdvLayouts!.QueryHistoryVoice(start);return TryWrite(i.Argument(0),voice.Resource,ref error)&&TryWrite(i.Argument(1),voice.Loop,ref error);
 }
}
}
