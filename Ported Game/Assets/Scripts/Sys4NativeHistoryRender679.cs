#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeAdvText
{
 internal int HistoryRenderCount {get;private set;}
 //Numeric, opt-in fixture evidence only; never exports messages or pixels.
 internal string InspectCurrentMessageRecords680()
 {
  var slot=layouts.CurrentSlot;var layout=layouts.RequireDirectSlot(slot);
  var first=unchecked((int)layout.Word(0x68));var count=unchecked((int)layout.Word(0x6c));
  var live=new List<string>();
  for(var n=0;n<records.Count;n++)
  {var id=records.IdAt(n);if(id<first||id>=unchecked(first+Math.Min(unchecked((int)layout.Word(0x84)),layout.GlyphCount-1)))continue;var r=records.RequireExisting(id);if(unchecked((int)r.Word(20))<=unchecked((int)r.Word(12)))throw new InvalidOperationException("Message680 glyph record has empty height");live.Add(id+":"+(r.Word(0)&~0x10000u)+":"+r.Word(4)+":"+r.Word(8)+":"+r.Word(12)+":"+r.Word(16)+":"+r.Word(0x24)+":"+r.Word(0x28));}
  return "slot="+slot+" range="+first+"/"+count+" glyphs="+layout.GlyphCount+" revealed="+layout.Word(0x84)+" records="+string.Join(",",live);
 }
 internal int RedrawCount680 {get;private set;}
 //00450480: reconstruct draw records from the retained glyph vector, not
 //history text or copied pixels. Cursor574 is loaded before the local clamp;
 //the loop includes the clamped pen entry and tests the cursor entry's flag.
 internal void Redraw680(int slot)
 {
  if(slot==0)slot=layouts.CurrentSlot;var l=layouts.RequireDirectSlot(slot);
  var cursor=unchecked((int)l.Word(0x84));reveal574=cursor;
  var last=Math.Min(cursor,l.GlyphCount-1);
  if(last==0||Device9D738!=1)return;
  if(vm.TextState.NativeField313D0!=1||font.Graph.SourceB61C!=0||Native548==0)
   throw new NotSupportedException("Native450480 redraw outside current D3D aspect1 B61C0 Native548nonzero remains unrecovered");
  if(last>=0&&(uint)cursor>=(uint)l.GlyphCount)throw new NotSupportedException("Native450480 cursor flag outside retained glyph vector");
  records.EraseRangeForOwner(unchecked((int)l.Word(0x68)),unchecked((int)l.Word(0x6c)));
  for(var n=0;n<=last;n++)
  {
   var g=l.Glyph(n);var left=Ftol((double)(g[1]*font.Graph.ScaleX)+0.5);var right=Ftol((double)(g[3]*font.Graph.ScaleX)+0.5);
   var top=Ftol((double)(g[2]*font.Graph.ScaleY)+0.5);var bottom=Ftol((double)(g[4]*font.Graph.ScaleY)+0.5);
   var x=(float)unchecked((int)l.Word(0xc)+g[1]);var y=(float)unchecked((int)l.Word(0x10)+g[2]);
   if(l.GlyphWord(cursor,0)==0)
   {if(EffectiveEffect>0){bottom=unchecked(bottom+vm.TextState.LayoutSecond);if(EffectiveEffect==3)bottom=unchecked(bottom+vm.TextState.LayoutSecond);}}
   else if(Native355E8==0&&EffectiveEffect==3)
   {top=unchecked(top-vm.TextState.LayoutSecond);bottom=unchecked(bottom-vm.TextState.LayoutSecond);y=(float)(y-(double)vm.TextState.LayoutSecond/font.Graph.ScaleY);}
   records.EnsureForCommand(unchecked((int)l.Word(0x68)+n)).SetDraw(slot+20,left,top,right,bottom,x,y,0f);
  }
  RedrawCount680++;
 }
 //965: the engine asks for a glyph when the page draws it, at the font of that moment. A line shown before another
 //font was chosen has no packet there yet. What cannot be prepared stays with the check below, which refuses as before.
 private void PrepareHistory965(int nodeId,int first)
 {
  if(!sources.SourceSetupAllowed)return;
  ReopenAtLoadBoundary();
  try
  {
   for(var n=first;n<layouts.TextHistoryCount;n++)
   {
    var r=layouts.TextHistoryAt(n);if(n!=first&&(r.Flags&1)!=0||(r.Flags&2)!=0)break;
    if((r.Flags&0x60000004u)==0)try{PrepareText(nodeId,r.Text);}catch(NotSupportedException){}
   }
  }
  finally{Seal();}
 }
 //456490 ordinary D3D/current prepared aspect1 font, flags0. Unlike45B710,
 //history rendering neither appends history nor builds the per-glyph pen vector.
 internal void RenderHistory(int slot,int first,uint flags)
 {
  if((uint)first>=(uint)layouts.TextHistoryCount)return;
  layouts.DemandDisplayable950(first);
  if(flags!=0)throw new NotSupportedException("Native history render flags outside verified zero domain");
  if(!sealedPreparation||Device9D738!=1||Native548==0||vm.TextState.NativeField313D0!=1||font.Graph.SourceB61C!=0)
   throw new NotSupportedException("Native history render requires sealed current D3D aspect1 prepared font");
  var layout=layouts.RequireDirectSlot(slot);
  if(layout.GlyphCount==0)throw new NotSupportedException("Native history rendering requires reached layout pen");
  var node=font.Current;var nodeId=font.CurrentNode;var effect=EffectiveEffect;var size=vm.TextState.FontSize;
  if(effect is <1 or >3||!font.IsCurrentNode(nodeId)||node.Aspect!=1||!font.HasSelfSizeEdge(size))throw new NotSupportedException("Native history current font/effect outside prepared domain");
  var primary=node.Layout.CopyRecord(0);var height=BitConverter.ToInt32(primary,0);var weight=BitConverter.ToInt32(primary,16);
  if((byte)Ftol(size*(double)f38)!=(byte)unchecked(-height))throw new NotSupportedException("Native history cache height differs from current prepared node");
  var family=node.History.FindPrimary(Sys4TextEncoding.ShiftJis.GetBytes(node.Face));
  Sys4PreparedNativeTextEllipse? ellipse=null;
  if(effect==3&&!ellipses.TryGetValue(EllipseKey(vm.TextState.LayoutFirst,vm.TextState.LayoutSecond),out ellipse))throw new NotSupportedException("Native history ellipse unprepared");
  var selected=new List<(Sys4NativeAdvLayouts.TextHistoryRecord Record,byte[] Bytes)>();
  PrepareHistory965(nodeId,first);
  using(var asked=new GlyphAnswers964(this))for(var n=first;n<layouts.TextHistoryCount;n++)
  {
   var r=layouts.TextHistoryAt(n);if(n!=first&&(r.Flags&1)!=0)break;
   if((r.Flags&2)!=0)break;
   if((r.Flags&0x60000000u)!=0){selected.Add((r,Array.Empty<byte>()));continue;}
   if((r.Flags&4)!=0)throw new NotSupportedException("Native history ruby replay4568D4 remains unrecovered");
   var bytes=Sys4TextEncoding.ShiftJis.GetBytes(r.Text);var end=Array.IndexOf(bytes,(byte)0);if(end<0)end=bytes.Length;
   for(var at=0;at<end;at++)
   {
    var ch=HistoryUnit(bytes,end,ref at,out var nb);
    if(ch!=0x20&&!packetIds.ContainsKey((nodeId,ch)))throw new NotSupportedException("Native history glyph packet unprepared node="+nodeId+" unitBytes="+nb+" record="+n+" control="+(ch<0x20)+" preparedAtOtherNode="+packetIds.Keys.Any(k=>k.Item2==ch));
    if(nb==2&&node.CatalogIndex>=0&&(node.CatalogPitch&1)==0&&CentringClass(ch)==1)throw new NotSupportedException("Native history opener alignment313D8 remains unrecovered");
    if(ch!=0x20)asked.Require(nodeId,ch);
   }
   selected.Add((r,bytes));
  }
  //Preflight above refuses unsupported domains before clearing the target.
  shared.Native35598=1;layout.ResetEmptyGlyphState();
  layout.Snapshot(vm.TextState.FontFace,size,effect,vm.TextState.PrimaryColorBgr,unchecked((uint)Native558),vm.TextState.SecondaryColorBgr,vm.TextState.FontWeight,vm.TextState.LayoutFirst,vm.TextState.LayoutSecond);
  if(sources.BeginTextureWriteForCommand(slot+20,out _))
  {
   try{if(!sources.ZeroTextureRowsForCommand(slot+20,checked((int)layout.Word(0x18))))throw new NotSupportedException("Native history locked clear unavailable");}
   finally{if(!sources.EndTextureWriteForCommand(slot+20))throw new InvalidOperationException("Native history unlock failed");}
  }
  records.EraseRangeForOwner(unchecked((int)layout.Word(0x68)),unchecked((int)layout.Word(0x6c)));
  var x=layout.GlyphWord(layout.GlyphCount-1,1);var y=layout.GlyphWord(layout.GlyphCount-1,2);
  var recordId=unchecked((int)layout.Word(0x68));var count=0;var previousBottom=unchecked((int)layout.Word(0x18));
  foreach(var selectedRecord in selected)
  {
   var r=selectedRecord.Record;
   if((r.Flags&0x60000000u)!=0)continue; //flags0 never replays voice metadata.
   if((r.Flags&8)!=0){x=unchecked((int)layout.Word(0x1c));y=unchecked(y+size+vm.TextState.NativeField564);}
   var bytes=selectedRecord.Bytes;var length=Array.IndexOf(bytes,(byte)0);if(length<0)length=bytes.Length;
   var startX=x;var bottom=previousBottom;
   for(var at=0;at<length;at++)
   {
    var ch=HistoryUnit(bytes,length,ref at,out var nb);Sys4PreparedNativeDirectGlyph? packet=null;var ascent=0;
    if(ch!=0x20){packet=shared.Packet(packetIds[(nodeId,ch)]);ascent=packet.Ascent;}
    var gx=Ftol((double)(font.Graph.ScaleX*(float)x)+0.5);var gy=Ftol((double)(font.Graph.ScaleY*(float)y)+0.5);
    if(packet!=null)
    {
     var referenceY=BitConverter.ToInt32(new[]{shared.ReferenceByte(12),shared.ReferenceByte(13),shared.ReferenceByte(14),shared.ReferenceByte(15)},0);
     var a=Ftol(ascent-((double)(node.Layout.ReferenceAscent*font.Graph.ScaleY)+0.5));
     var b=Ftol((double)((float)(ascent-referenceY)-font.Graph.ScaleY));gy=unchecked(gy-(a!=0&&a<b?b:a));
    }
    Glyph(slot+20,gx,gy,ascent,ch,packet,height,weight,family,node,effect,ellipse);
    if(nb==1){if(!font.RebuildSameNode())throw new NotSupportedException("Native history glyph rebuild requires prepared self edge");SameNodeRebuilds++;}
    x=unchecked(x+(nb==2?(short)node.Layout.ReferenceAdvance:(short)node.Layout.ReferenceAdvance/2));bottom=unchecked(y+size+vm.TextState.LayoutSecond);count++;
   }
   var left=Ftol((double)(startX*font.Graph.ScaleX)+0.5);var top=Ftol((double)(y*font.Graph.ScaleY)+0.5);
   var right=Ftol((double)(x*font.Graph.ScaleX)+0.5);
   var drawBottom=unchecked(Ftol((double)(bottom*font.Graph.ScaleY)+0.5)+vm.TextState.LayoutSecond*(effect==3?2:1));
   records.EnsureForCommand(recordId++).SetDraw(slot+20,left,top,right,drawBottom,unchecked((int)layout.Word(0xc)+startX),unchecked((int)layout.Word(0x10)+y),0f);
   layout.AddRetained(r.Flags,startX,y,x,bottom,size,effect,r.Text,vm.TextState.PrimaryColorBgr,unchecked((uint)Native558),vm.TextState.SecondaryColorBgr,vm.TextState.FontFace,vm.TextState.FontWeight,vm.TextState.LayoutFirst,vm.TextState.LayoutSecond);
   previousBottom=bottom;count++;layout.Set(0x88,count);if(count>unchecked((int)layout.Word(0x84)))layout.Set(0x84,count);
  }
  shared.Native35598=0;HistoryRenderCount++;
 }
 private static ushort HistoryUnit(byte[] bytes,int length,ref int at,out int nb)
 {var ch=Unit(bytes,length,ref at,out nb);return nb==1?RubySingle((byte)ch):ch;}
}
public sealed partial class Sys4Vm
{
 private bool TryNativeRedraw680(Sys4Instruction i,out string? error)
 {
  error=null;if(i.ArgumentCount!=1){error="Native20A redraw requires one operand";return false;}
  EntryControlState.SetProgress(3);var slot=Read(i.Argument(0),out error);if(error!=null)return false;
  try
  {
   nativeAdvText!.Redraw680(slot);
   //Native73D60 selects saved57FAC while a host callback owns execution.
   var flags=NativeHostFlagsA5198;
   if(NativeHostCallbackActive)
   {var found=false;foreach(var caller in _externalFrames)if(caller.IsNativeHostCallback){flags=caller.SavedNativeHostFlags;found=true;break;}if(!found)throw new InvalidOperationException("Native20A callback flags owner absent");}
   if((flags&0x40000000u)!=0){slot=Read(i.Argument(0),out error);if(error!=null)return false;nativeAdvText.DrawWaitIndicator(slot,TextState.NativeField63A00);}
   return true;
  }
  catch(NotSupportedException e){error=e.Message;return false;}
 }
 private bool TryNativeHistoryRender679(Sys4Instruction i,out string? error)
 {
  error=null;if(i.ArgumentCount!=5){error="Native history render expects five operands";return false;}
  EntryControlState.SetProgress(11);Span<int> values=stackalloc int[5];
  for(var n=4;n>=0;n--){values[n]=Read(i.Argument(n),out error);if(error!=null)return false;}
  try{nativeAdvText!.RenderHistory(values[0],values[1],unchecked((uint)values[2]));return true;}
  catch(NotSupportedException e){error=e.Message;return false;}
 }
}
}
