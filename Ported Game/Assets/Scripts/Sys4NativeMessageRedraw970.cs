#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeAdvLayouts
{
 //00450410 (0x83): the entry at cursor D70; -1/-1 for an empty list or a cursor behind it. Restored entries count like all others.
 internal (int Slot,int RecordIndex) CurrentHistoryEntry970()
 {
  if(history.Count==0)return(-1,-1);
  if(!cursorKnown)throw new NotSupportedException("Native history cursor D70 is not part of a save and has no reached write");
  if(historyCursor<0)throw new NotSupportedException("Native history cursor before the list reads foreign memory");
  return historyCursor<history.Count?history[historyCursor]:(-1,-1);
 }
 internal byte[] MessageBytes970(int index)
 {
  var r=textHistory[index];if(r.Restored950!=null)return r.Restored950.Text.ToArray();
  var bytes=Sys4TextEncoding.ShiftJis.GetBytes(r.Text);var end=Array.IndexOf(bytes,(byte)0);return end<0?bytes:bytes.AsSpan(0,end).ToArray();
 }
 //004560C2/004560C8: a redraw keeps the new right and bottom edge in the history record, so a later save has them too.
 internal void StoreMessageEdges970(int index,int right,int bottom)
 {
  var r=textHistory[index];if(r.Right==right&&r.Bottom==bottom)return;var s=r.Restored950;
  textHistory[index]=s!=null?new TextHistoryRecord(new Sys4NativeHistory950.Record(s.Slot,s.Left,s.Top,right,bottom,s.Word550,s.Word554,s.Word558,s.Effect,s.Size,s.Flags,s.Text)):
   new TextHistoryRecord(r.Slot,r.Flags,r.Left,r.Top,right,bottom,r.Color550,r.Color554,r.Color558,r.Effect55C,r.Size313D4,r.Text);
 }
}
//0x82 (004553C0): draws one message of the history again, with the face selected now. Contract with addresses:
//Tools/Artifacts/Save970Native82/contract-82-83.md. The first pass over the records plans every step and refuses what is
//not covered; only then the second pass changes something.
internal sealed partial class Sys4NativeAdvText
{
 internal const uint RedrawThrough970=1,RedrawColours970=2,RedrawPixelsOnly970=4,RedrawVoice970=8;
 internal int MessageRedraws970 {get;private set;}
 private enum Step970{Primary,Secondary,Effect,Size,Voice,Draw}
 private readonly struct Plan970
 {
  internal readonly Step970 Step;internal readonly uint Value;internal readonly int Node,Index;internal readonly byte[]? Bytes;
  internal Plan970(Step970 step,uint value,int node,int index=-1,byte[]? bytes=null){Step=step;Value=value;Node=node;Index=index;Bytes=bytes;}
 }
 private static uint SwapRgb970(uint value)=>(value&0xff)<<16|value&0xff00|value>>16&0xff; //4557A0..4557B0: byte 3 is dropped.
 //The font state behind one rebuild, prepared when it is missing exactly as the rebuild itself does it.
 private int NextFont970(int from,int kind,int size)
 {
  var key=new Sys4NativeFontTransitionKey(from,kind,size,vm.TextState.FontWeight,vm.TextState.NativeField313D0,vm.TextState.FontFace);
  if(font.Graph.TryNext(key,out var next)||font.MissingTransition!=null&&font.MissingTransition(key)&&font.Graph.TryNext(key,out next))return next;
  throw new NotSupportedException("Native message redraw needs an unprepared font state (step "+kind+", size "+size+").");
 }
 private void RequireFont970(bool rebuilt,int node)
 {if(!rebuilt||!font.IsCurrentNode(node))throw new InvalidOperationException("Native message redraw font rebuild diverged from its plan.");}
 internal void RedrawMessage970(int slot,int first,uint flags,uint colourA,uint colourB,Action<int,int>? playVoice)
 {
  var total=layouts.TextHistoryCount;if(total<=first||first<0)return; //455421, 455429: nothing is touched.
  var text=vm.TextState;int entryEffect=EffectiveEffect,entrySize=text.FontSize;uint entryPrimary=text.PrimaryColorBgr,entrySecondary=text.SecondaryColorBgr;
  if(!sealedPreparation||!sources.SourceSetupAllowed||Device9D738!=1||Native548==0||text.NativeField313D0!=1||font.Graph.SourceB61C!=0||!font.IsCurrentNode(font.CurrentNode))
   throw new NotSupportedException("Native message redraw requires the sealed current D3D aspect1 prepared font");
  if(entryEffect is <1 or >3)throw new NotSupportedException("Native message redraw without a text effect (45EB30 with 4D4) remains unrecovered");
  Sys4PreparedNativeTextEllipse? ellipse=null;
  if(entryEffect==3&&!ellipses.TryGetValue(EllipseKey(text.LayoutFirst,text.LayoutSecond),out ellipse))throw new NotSupportedException("Native message redraw ellipse unprepared");
  var layout=layouts.RequireDirectSlot(slot);var fixedColours=(flags&RedrawColours970)!=0;
  _=layout.Word(0xc);_=layout.Word(0x10);var rows=checked((int)layout.Word(0x18));
  if(!sources.TryReadTextSource(unchecked(slot+20),out var geometry)||geometry==null)throw new NotSupportedException("Native message redraw target absent");

  //Plan. A size step whose font draws nothing is left out: 004163D0 makes the next state from the face and the new size alone
  //(records of a line end have size 0, readings the size of the small font, which has fonts of its own).
  var plan=new List<Plan970>();var node=NextFont970(font.CurrentNode,2,entrySize);var faceNode=node;var fontSize=entrySize;var current55C=entryEffect;var voices=0;
  void Colour(Step970 step,uint bgr)
  {
   if(bgr>0xffffff)throw new NotSupportedException("Native message redraw colour with a fourth byte is outside the reached domain");
   node=NextFont970(node,0,fontSize);plan.Add(new Plan970(step,bgr,node));
  }
  void SizeTo(int size){if(size<1)throw new NotSupportedException("Native message redraw font size "+size+" has no recovered font");node=NextFont970(node,1,size);fontSize=size;plan.Add(new Plan970(Step970.Size,unchecked((uint)size),node));}
  if(fixedColours){Colour(Step970.Primary,SwapRgb970(colourA));Colour(Step970.Secondary,SwapRgb970(colourB));}
  var through=(flags&RedrawThrough970)!=0;var drawn=new List<(int Node,int Index,byte[] Bytes,bool Reading)>();
  uint shadowPrimary=entryPrimary,shadowSecondary=entrySecondary;int shadowSize=entrySize,shadowEffect=entryEffect;
  for(var n=first;n<total;n++)
  {
   var r=layouts.TextHistoryAt(n);
   if((r.Flags&2)!=0&&!through)break; //45585B: ends here, it does not skip.
   if((r.Flags&0x40000000u)!=0)
   {
    if((flags&RedrawVoice970)!=0)
    {
     if(playVoice==null)throw new NotSupportedException("Native message redraw voice owner absent");
     if(++voices>1)throw new NotSupportedException("Native message redraw with several voices needs the queue A51C8 (00408D50), which has no owner");
     plan.Add(new Plan970(Step970.Voice,0,node,n));
    }
   }
   else if((r.Flags&0x20000000u)==0)
   {
    if(r.Color558!=unchecked((uint)Native558))throw new NotSupportedException("Native message redraw colour 558 of a record has no owner");
    var bytes=layouts.MessageBytes970(n);var reading=(r.Flags&4)!=0;
    if(shadowSecondary!=r.Color554&&!fixedColours)Colour(Step970.Secondary,r.Color554);
    if(bytes.Length!=0&&!reading)SizeTo(r.Size313D4); //45598E: with every record, because 31478 is 0 and 313D0 is not.
    if(shadowPrimary!=r.Color550&&!fixedColours)Colour(Step970.Primary,r.Color550);
    shadowPrimary=r.Color550;shadowSecondary=r.Color554;shadowEffect=r.Effect55C;shadowSize=r.Size313D4;
    if(bytes.Length!=0){current55C=reading?0:entryEffect;drawn.Add((node,n,bytes,reading));}
    plan.Add(new Plan970(Step970.Draw,0,node,n,bytes));
   }
   if(n<total-1&&(layouts.TextHistoryAt(n+1).Flags&1)!=0)break; //the next message.
  }
  //4563B7..45643E, in this order.
  if(shadowSecondary!=entrySecondary||fixedColours)Colour(Step970.Secondary,entrySecondary);
  //55C goes by the last record alone, so 0 can stay behind a reading (45563..4563EA); that is kept.
  var leftEffect=shadowEffect!=entryEffect?entryEffect:current55C;
  if(shadowEffect!=entryEffect||leftEffect!=entryEffect){node=NextFont970(node,0,fontSize);plan.Add(new Plan970(Step970.Effect,unchecked((uint)leftEffect),node));}
  if(shadowSize!=entrySize||fontSize!=entrySize)SizeTo(entrySize);
  if(shadowPrimary!=entryPrimary||fixedColours)Colour(Step970.Primary,entryPrimary);
  PrepareRedraw970(drawn);

  shared.Native35598=1;
  RequireFont970(font.SelectFaceAndRebuild(text.FontFace),faceNode); //42C080(355AC): the face of now, not the one of the message.
  layout.Snapshot(text.FontFace,entrySize,entryEffect,entryPrimary,unchecked((uint)Native558),entrySecondary,text.FontWeight,text.LayoutFirst,text.LayoutSecond);
  if(sources.BeginTextureWriteForCommand(slot+20,out _))
  {
   try{if(!sources.ZeroTextureRowsForCommand(slot+20,rows))throw new NotSupportedException("Native message redraw locked clear unavailable");}
   finally{if(!sources.EndTextureWriteForCommand(slot+20))throw new InvalidOperationException("Native message redraw unlock failed");}
  }
  records.EraseRangeForOwner(unchecked((int)layout.Word(0x68)),unchecked((int)layout.Word(0x6c)));
  //4557E9..4557F5 also empties the voice queue A51C8. Nothing fills it here, see the refusal above.
  var recordId=unchecked((int)layout.Word(0x68));current55C=entryEffect;
  foreach(var step in plan)
  {
   switch(step.Step)
   {
    case Step970.Primary:case Step970.Secondary:text.SetColor(step.Step==Step970.Secondary,unchecked((int)SwapRgb970(step.Value)));RequireFont970(font.Rebuild(),step.Node);break;
    case Step970.Effect:text.SetNativeField55C(unchecked((int)step.Value));RequireFont970(font.Rebuild(),step.Node);break;
    case Step970.Size:text.SetFontSize(unchecked((int)step.Value));RequireFont970(font.SetSizeAndRebuild(unchecked((int)step.Value)),step.Node);break;
    case Step970.Voice:{var r=layouts.TextHistoryAt(step.Index);playVoice!(unchecked((int)r.Color550),unchecked((int)r.Color554));break;}
    case Step970.Draw:DrawMessageRecord970(slot,layout,step,entryEffect,ref current55C,ellipse,(flags&RedrawPixelsOnly970)==0,ref recordId);break;
   }
  }
  shared.Native35598=0;MessageRedraws970++;
 }
 //Glyphs of the planned records at their fonts, then every refusal of the drawing itself, before anything changes.
 private void PrepareRedraw970(List<(int Node,int Index,byte[] Bytes,bool Reading)> drawn)
 {
  var texts=new string[drawn.Count];
  for(var n=0;n<texts.Length;n++)
  {
   texts[n]=Sys4TextEncoding.ShiftJis.GetString(drawn[n].Bytes);
   if(!Sys4TextEncoding.ShiftJis.GetBytes(texts[n]).AsSpan().SequenceEqual(drawn[n].Bytes))throw new NotSupportedException("Native message redraw text is not representable in the native code page");
  }
  ReopenAtLoadBoundary();
  try{for(var n=0;n<texts.Length;n++)try{if(drawn[n].Reading)PrepareRuby(texts[n]);else PrepareText(drawn[n].Node,texts[n]);}catch(NotSupportedException){}} //refused below
  finally{Seal();}
  using var asked=new GlyphAnswers964(this);
  foreach(var (id,index,bytes,reading) in drawn)
  {
   if(reading){RubyPreflight(bytes);continue;}
   var node=font.PreparedNode(id);
   if((byte)Ftol(node.Size*(double)f38)!=(byte)unchecked(-BitConverter.ToInt32(node.Layout.CopyRecord(0),0)))throw new NotSupportedException("Native message redraw cache height differs from its prepared font");
   for(var at=0;at<bytes.Length;at++)
   {
    var ch=HistoryUnit(bytes,bytes.Length,ref at,out var nb);if(RubyIsBlank(ch))continue; //20 and 8140 draw nothing and have no packet.
    if(!packetIds.ContainsKey((id,ch)))throw new NotSupportedException("Native message redraw glyph packet unprepared unitBytes="+nb+" record="+index);
    if(nb==2&&node.CatalogIndex>=0&&(node.CatalogPitch&1)==0&&CentringClass(ch)==1)throw new NotSupportedException("Native message redraw opening-bracket alignment (313D8) remains unrecovered");
    asked.Require(id,ch);
   }
  }
 }
 //455945..45635D for one record. current55C is field 55C as the characters leave it; the drawing itself uses the value on entry.
 private void DrawMessageRecord970(int slot,Sys4NativeAdvLayouts.Layout layout,Plan970 step,int effect,ref int current55C,Sys4PreparedNativeTextEllipse? ellipse,bool bind,ref int recordId)
 {
  var r=layouts.TextHistoryAt(step.Index);var bytes=step.Bytes!;var reading=(r.Flags&4)!=0;var shift=vm.TextState.LayoutSecond;
  float scaleX=font.Graph.ScaleX,scaleY=font.Graph.ScaleY;int x=r.Left,bottom=r.Bottom;
  var node=font.Current;var primary=node.Layout.CopyRecord(0);int height=BitConverter.ToInt32(primary,0),weight=BitConverter.ToInt32(primary,16);
  var family=node.History.FindPrimary(Sys4TextEncoding.ShiftJis.GetBytes(node.Face));
  for(var at=0;at<bytes.Length;at++)
  {
   var ch=HistoryUnit(bytes,bytes.Length,ref at,out var nb);
   bottom=unchecked(r.Top+r.Size313D4+(current55C!=0?shift:0)); //455CBC..455CE6, before this character sets 55C.
   if(reading)
   {
    current55C=0;
    if(RubyIsBlank(ch))RubyBlank(unchecked(slot+20));else RubyGlyph(unchecked(slot+20),x,r.Top,rubyGlyphs[ch]);
    x=unchecked(x+vm.TextState.SecondaryFontSize/(ch<0x100?2:1));continue;
   }
   current55C=effect;Sys4PreparedNativeDirectGlyph? packet=null;var ascent=0;
   if(!RubyIsBlank(ch)){packet=shared.Packet(packetIds[(step.Node,ch)]);ascent=packet.Ascent;}
   int gx=Ftol((double)(scaleX*(float)x)+0.5),gy=Ftol((double)(scaleY*(float)r.Top)+0.5);
   if(packet!=null)
   {
    var referenceY=BitConverter.ToInt32(new[]{shared.ReferenceByte(12),shared.ReferenceByte(13),shared.ReferenceByte(14),shared.ReferenceByte(15)},0);
    var a=Ftol(ascent-((double)(node.Layout.ReferenceAscent*scaleY)+0.5));var b=Ftol((double)((float)(ascent-referenceY)-scaleY));
    gy=unchecked(gy-(a!=0&&a<b?b:a));
   }
   Glyph(unchecked(slot+20),gx,gy,ascent,RubyIsBlank(ch)?(ushort)0x20:ch,packet,height,weight,family,node,effect,ellipse); //No rebuild behind a half-width character here.
   x=unchecked(x+(short)node.Layout.ReferenceAdvance/(nb==2?1:2));
  }
  layouts.StoreMessageEdges970(step.Index,x,bottom);
  if(!bind)return;
  int left=Ftol((double)(r.Left*scaleX)+0.5),right=Ftol((double)(x*scaleX)+0.5),top=Ftol((double)(r.Top*scaleY)+0.5),low=Ftol((double)(bottom*scaleY)+0.5);
  float px=(float)((double)(float)unchecked((int)layout.Word(0xc))+(float)r.Left),py=(float)((double)(float)unchecked((int)layout.Word(0x10))+(float)r.Top);
  if(!reading){if(current55C>0)low=unchecked(low+shift);if(current55C==3)low=unchecked(low+shift);}
  else if(Native355E8==0&&current55C==3){top=unchecked(top-shift);low=unchecked(low-shift);py=(float)(py-(double)shift/scaleY);}
  records.EnsureForCommand(recordId++).SetDraw(unchecked(slot+20),left,top,right,low,px,py,0f);
 }
}
public sealed partial class Sys4Vm
{
 //00427EB0: operand 1 = VM+72078, then slot and record of 00450410.
 private bool TryNativeHistoryEntry970(Sys4Instruction i,out string? error)
 {
  error=null;if(i.ArgumentCount!=3){error="Native history entry expects three operands";return false;}
  EntryControlState.SetProgress(7);(int Slot,int RecordIndex) entry;
  try{entry=nativeAdvLayouts!.CurrentHistoryEntry970();}catch(NotSupportedException e){error=e.Message;return false;}
  return TryWrite(i.Argument(0),nativeHistoryNavigation72078,ref error)&&TryWrite(i.Argument(1),entry.Slot,ref error)&&TryWrite(i.Argument(2),entry.RecordIndex,ref error);
 }
 private bool TryNativeMessageRedraw970(Sys4Instruction i,out string? error)
 {
  error=null;if(i.ArgumentCount!=5){error="Native message redraw expects five operands";return false;}
  EntryControlState.SetProgress(11);Span<int> v=stackalloc int[5];
  for(var n=4;n>=0;n--){v[n]=Read(i.Argument(n),out error);if(error!=null)return false;}
  try{nativeAdvText!.RedrawMessage970(v[0],v[1],unchecked((uint)v[2]),unchecked((uint)v[3]),unchecked((uint)v[4]),ReplayVoice970);return true;}
  catch(NotSupportedException e){error=e.Message;return false;}
 }
 //4558C1..4558E2: 00406ED0, then 0048FF60 with the stored resource and mode.
 private void ReplayVoice970(int resource,int mode)
 {VoiceTextPlaybackState.LowerMusic968(AudioState,TransitionState);VoiceTextPlaybackState.DispatchIndexedVoice(resource,mode,false,AudioState);}
}
}
