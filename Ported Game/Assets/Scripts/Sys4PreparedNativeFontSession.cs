#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
// Prepared successful raw-font transitions. No live GDI/encoding/graph growth or startup guesses.
// Explicit catalog/config/raw roots required. Text delegation and persistence are separate gates.
internal sealed class Sys4PreparedNativeFontNode
{
 internal readonly Sys4PreparedNativeFontLayout Layout;
 internal readonly Sys4PreparedNativeFontRebuild Gdi;
 internal readonly Sys4PreparedNativeFontFamilyHistory History;
 internal readonly Sys4PreparedNativeFontFamilyHistory PrimaryHistory;
 internal readonly string Face;
 internal readonly int Size,Weight,Aspect,CatalogIndex,CatalogPitch;
 private readonly bool[] recordKnown;
 internal bool[] CopyRecordKnownness()=>(bool[])recordKnown.Clone();
 internal byte ReadKnownLayoutByte(int offset)=>offset>=240||recordKnown[offset]?Layout.ReadByte(offset):throw new NotSupportedException("Native font record byte has no reached write");
 internal Sys4PreparedNativeFontNode(Sys4PreparedNativeFontLayout layout,Sys4PreparedNativeFontRebuild gdi,Sys4PreparedNativeFontFamilyHistory history,string face,int size,int weight,int aspect,int index,int pitch,Sys4PreparedNativeFontFamilyHistory? primaryHistory=null,bool[]? recordKnownness=null)
 {Layout=layout;Gdi=gdi;History=history;PrimaryHistory=primaryHistory??history;Face=face;Size=size;Weight=weight;Aspect=aspect;CatalogIndex=index;CatalogPitch=pitch;
  if(recordKnownness!=null&&recordKnownness.Length!=240)throw new ArgumentException("Four explicit font record masks required");recordKnown=recordKnownness==null?new bool[240]:(bool[])recordKnownness.Clone();if(recordKnownness==null)Array.Fill(recordKnown,true);}
}
internal readonly struct Sys4NativeFontTransitionKey:IEquatable<Sys4NativeFontTransitionKey>
{
 internal readonly int From,Kind,Size,Weight,Aspect;internal readonly string Face;
 internal Sys4NativeFontTransitionKey(int from,int kind,int size,int weight,int aspect,string face)
 {From=from;Kind=kind;Size=size;Weight=weight;Aspect=aspect;Face=face;}
 public bool Equals(Sys4NativeFontTransitionKey other)=>From==other.From&&Kind==other.Kind&&Size==other.Size&&Weight==other.Weight&&Aspect==other.Aspect&&string.Equals(Face,other.Face,StringComparison.Ordinal);
 public override bool Equals(object? obj)=>obj is Sys4NativeFontTransitionKey other&&Equals(other);
 public override int GetHashCode()=>unchecked((((((From*31+Kind)*31+Size)*31+Weight)*31+Aspect)*31)+StringComparer.Ordinal.GetHashCode(Face));
}
internal sealed class Sys4PreparedNativeFontGraph
{
 private readonly List<Sys4PreparedNativeFontNode> nodes=new List<Sys4PreparedNativeFontNode>();
 private readonly Dictionary<Sys4NativeFontTransitionKey,int> edges=new Dictionary<Sys4NativeFontTransitionKey,int>();
 private readonly Sys4PreparedNativeFontCatalog catalog;
 private readonly int sourceB61C,displayAspect;
 private readonly float scaleX,scaleY;
 private bool sealedGraph;
 internal int NativeCallCount {get;private set;}
 internal int Count=>nodes.Count;
 internal Sys4PreparedNativeFontNode Node(int index)=>nodes[index];
 internal Sys4PreparedNativeFontGraph(Sys4PreparedNativeFontNode initial,Sys4PreparedNativeFontCatalog catalog,int sourceB61C,float scaleX,float scaleY,int displayAspect)
 {if(initial==null||catalog==null)throw new ArgumentNullException();nodes.Add(initial);this.catalog=catalog;this.sourceB61C=sourceB61C;this.scaleX=scaleX;this.scaleY=scaleY;this.displayAspect=displayAspect;}
 internal int PrepareTransition(int from,int kind,int size,int weight,int aspect,string face)
 {
  if(sealedGraph||kind<0||kind>2||(uint)from>=(uint)nodes.Count||size<1||size>4096||(weight!=0&&weight!=700)||(uint)aspect>2)
   throw new InvalidOperationException("Inactive bounded prepared font graph required.");
  var previous=nodes[from];var key=new Sys4NativeFontTransitionKey(from,kind,size,weight,aspect,face);if(edges.TryGetValue(key,out var found))return found;
  if(kind!=1&&size!=previous.Size)throw new ArgumentException("Only163D0 changes requested size.");
  if(kind!=2&&!string.Equals(previous.Face,face,StringComparison.Ordinal))throw new ArgumentException("Only2C080 changes selected face.");
  var ansi=Sys4TextEncoding.ShiftJis.GetBytes(face);if(ansi.Length==0||ansi.Length>30||ansi[0]=='@'||Array.IndexOf(ansi,(byte)0)>=0)
   throw new NotSupportedException("Native empty/vertical/invalid family policy remains unrecovered.");
  var index=catalog.FindAnsi(ansi,ansi.Length);if(index<0&&kind==2)throw new NotSupportedException("Native absent-family logging/selection policy requires explicit prepared error owner.");
  //423A50 returns-1 for the reached constructor-empty catalog;52080 has
  //an explicit index<0 path. Pitch is not read by that branch.
  var pitch=index<0?0:catalog.Pitch(index);
  var p=previous.Layout.CopyRecord(0);var r=previous.Layout.CopyRecord(1);Put(p,16,weight);var current=new byte[20];for(var b=0;b<20;b++)current[b]=previous.Layout.ReadByte(336+b);
  var preceding=new byte[4][];for(var n=0;n<4;n++)preceding[n]=previous.Layout.CopyRecord(n);
  // 664: layout/GDI preparation is a deterministic function of exactly these inputs (never of the family history), and the prepared
  // objects are immutable, so a byte-identical input reuses them (history variants of one font state share one GDI preparation).
  var memoKey=MemoKey(kind,size,weight,aspect,index,pitch,ansi,preceding,current,previous.Layout.ReadIntReferenceBox());
  Sys4PreparedNativeFontLayout layout;Sys4PreparedNativeFontRebuild gdi;
  if(preparedMemo.TryGetValue(memoKey,out var memo)){layout=memo.Layout;gdi=memo.Gdi;MemoHits++;}
  else
  {
  if(kind==1)
  {
   var prepared=Sys4PreparedNativeFontSizeTransition.Prepare(p,r,size,sourceB61C,scaleX,scaleY,displayAspect,aspect,weight,index,pitch,unchecked((uint)previous.Layout.ReadIntReferenceBox()),current);
   layout=prepared.Layout;NativeCallCount+=prepared.NativeCallCount;
  }
  else
  {
   if(kind==2)
   {
    Put(p,0,-size);Put(r,0,-size);Put(p,4,-(size/2));Put(r,4,-(size/2));
    Buffer.BlockCopy(ansi,0,p,28,ansi.Length);p[28+ansi.Length]=0;r[28]=(byte)'@';Buffer.BlockCopy(ansi,0,r,29,ansi.Length);r[29+ansi.Length]=0;
   }
   layout=Sys4PreparedNativeFontLayout.Prepare(p,r,size,false,sourceB61C,scaleX,scaleY,displayAspect,aspect,weight,index,pitch);NativeCallCount+=layout.NativeCallCount;
  }
  gdi=Sys4PreparedNativeFontRebuild.Prepare(15,preceding,layout);NativeCallCount+=gdi.NativeCallCount;
  preparedMemo.Add(memoKey,(layout,gdi));
  }
  var primaryHistory=kind==2?previous.History.PreparePrimaryAfterRebuild(ansi):previous.History;
  var history=kind==2?primaryHistory.PrepareRotatedAfterRebuild(ansi):previous.History;
  var known=previous.CopyRecordKnownness();if(kind==2){Array.Fill(known,true,28,ansi.Length+1);Array.Fill(known,true,88,ansi.Length+2);Array.Fill(known,true,208,ansi.Length+1);}
  var next=nodes.Count;nodes.Add(new Sys4PreparedNativeFontNode(layout,gdi,history,face,size,weight,aspect,index,pitch,primaryHistory,known));edges.Add(key,next);return next;
 }
 // Same verified rebuild as PrepareTransition;when the resulting node is byte-identical (raw layout,GDI metrics,both family histories,scalars,
 // record knownness) to an already prepared node,the edge targets that node (generalizes the self-edge proof so repeated authored sequences close).
 internal int PrepareCanonicalTransition(int from,int kind,int size,int weight,int aspect,string face)
 {
  var key=new Sys4NativeFontTransitionKey(from,kind,size,weight,aspect,face);if(edges.TryGetValue(key,out var found))return found;
  var next=PrepareTransition(from,kind,size,weight,aspect,face);if(next!=nodes.Count-1)return next;
  // 664: candidates come from a content-hash index (every field SameContent compares); ids ascend in each bucket, so the lowest
  // byte-identical node still wins, exactly as the former full scan. Nodes added before the index existed are indexed lazily.
  IndexUpTo(next);var hash=ContentHash(nodes[next]);
  if(contentIndex.TryGetValue(hash,out var bucket))foreach(var n in bucket)if(SameContent(nodes[n],nodes[next])){nodes.RemoveAt(next);edges[key]=n;CanonicalMergeCount++;return n;}
  if(bucket==null)contentIndex.Add(hash,bucket=new List<int>());bucket.Add(next);indexed=next+1;
  return next;
 }
 private readonly Dictionary<ulong,List<int>> contentIndex=new Dictionary<ulong,List<int>>();private int indexed;
 private void IndexUpTo(int end)
 {
  for(;indexed<end;indexed++){var h=ContentHash(nodes[indexed]);if(!contentIndex.TryGetValue(h,out var b))contentIndex.Add(h,b=new List<int>());b.Add(indexed);}
 }
 private static ulong ContentHash(Sys4PreparedNativeFontNode a)
 {
  var h=14695981039346656037UL;void Mix(int v){unchecked{h^=(uint)v;h*=1099511628211UL;}}
  Mix(a.Size);Mix(a.Weight);Mix(a.Aspect);Mix(a.CatalogIndex);Mix(a.CatalogPitch);foreach(var c in a.Face)Mix(c);
  for(var n=0;n<356;n++)Mix(a.Layout.ReadByte(n));for(var n=0;n<444;n++)Mix(a.Gdi.ReadByte(n));
  foreach(var k in a.CopyRecordKnownness())Mix(k?1:0);
  void History(Sys4PreparedNativeFontFamilyHistory x){Mix(x.PrimaryCount);Mix(x.RotatedCount);for(var n=0;n<x.PrimaryCount;n++)foreach(var b in x.CopyPrimary(n))Mix(b);for(var n=0;n<x.RotatedCount;n++)foreach(var b in x.CopyRotated(n))Mix(b);}
  History(a.History);History(a.PrimaryHistory);
  return h;
 }
 internal int CanonicalMergeCount {get;private set;}
 internal int MemoHits {get;private set;}
 private readonly Dictionary<string,(Sys4PreparedNativeFontLayout Layout,Sys4PreparedNativeFontRebuild Gdi)> preparedMemo=new Dictionary<string,(Sys4PreparedNativeFontLayout,Sys4PreparedNativeFontRebuild)>();
 private static string MemoKey(int kind,int size,int weight,int aspect,int index,int pitch,byte[] face,byte[][] preceding,byte[] current,int referenceBox)
 {
  var sb=new System.Text.StringBuilder();sb.Append(kind).Append('|').Append(size).Append('|').Append(weight).Append('|').Append(aspect).Append('|').Append(index).Append('|').Append(pitch).Append('|').Append(referenceBox).Append('|');
  sb.Append(Convert.ToBase64String(face)).Append('|');foreach(var record in preceding)sb.Append(Convert.ToBase64String(record)).Append('|');sb.Append(Convert.ToBase64String(current));
  return sb.ToString();
 }
 private static bool SameContent(Sys4PreparedNativeFontNode a,Sys4PreparedNativeFontNode b)
 {
  if(a.Size!=b.Size||a.Weight!=b.Weight||a.Aspect!=b.Aspect||a.CatalogIndex!=b.CatalogIndex||a.CatalogPitch!=b.CatalogPitch||!string.Equals(a.Face,b.Face,StringComparison.Ordinal))return false;
  for(var n=0;n<356;n++)if(a.Layout.ReadByte(n)!=b.Layout.ReadByte(n))return false;
  for(var n=0;n<444;n++)if(a.Gdi.ReadByte(n)!=b.Gdi.ReadByte(n))return false;
  if(!a.CopyRecordKnownness().AsSpan().SequenceEqual(b.CopyRecordKnownness()))return false;
  return SameHistory(a.History,b.History)&&SameHistory(a.PrimaryHistory,b.PrimaryHistory);
 }
 private static bool SameHistory(Sys4PreparedNativeFontFamilyHistory a,Sys4PreparedNativeFontFamilyHistory b)
 {
  if(a.PrimaryCount!=b.PrimaryCount||a.RotatedCount!=b.RotatedCount)return false;
  for(var n=0;n<a.PrimaryCount;n++)if(!a.CopyPrimary(n).AsSpan().SequenceEqual(b.CopyPrimary(n)))return false;
  for(var n=0;n<a.RotatedCount;n++)if(!a.CopyRotated(n).AsSpan().SequenceEqual(b.CopyRotated(n)))return false;
  return true;
 }
 internal void PrepareRepeatedRebuild(int at)=>PrepareSelfTransition(at,0);
 // 163D0 re-selecting the node's own size (kind1) when it is proven not to change raw/GDI state.
 internal void PrepareRepeatedSizeRebuild(int at)=>PrepareSelfTransition(at,1);
 private void PrepareSelfTransition(int at,int kind)
 {
  if(sealedGraph)throw new InvalidOperationException("Font graph sealed.");var node=nodes[at];
  //Use a separately proved successful rebuild to establish an exact self edge; no skipped rebuild.
  var next=PrepareTransition(at,kind,node.Size,node.Weight,node.Aspect,node.Face);var candidate=nodes[next];
  for(var b=0;b<356;b++)if(node.Layout.ReadByte(b)!=candidate.Layout.ReadByte(b))throw new NotSupportedException("Native repeated rebuild changes raw profile; prepare its explicit next state.");
  for(var b=0;b<444;b++)if(node.Gdi.ReadByte(b)!=candidate.Gdi.ReadByte(b))throw new NotSupportedException("Native repeated rebuild changes GDI ownership metrics; prepare its explicit next state.");
  edges[new Sys4NativeFontTransitionKey(at,kind,node.Size,node.Weight,node.Aspect,node.Face)]=at;
 }
 internal void Seal()=>sealedGraph=true;
 // 664 (development font selection): reopen a sealed graph to append prepared nodes/edges with the same verified
 // transitions; existing nodes and edges are never changed. Returns the first appended node id. Seal() closes it again.
 internal int BeginExtension(){if(!sealedGraph)throw new InvalidOperationException("Only a sealed prepared font graph can be extended.");sealedGraph=false;ExtensionCount++;return nodes.Count;}
 internal int ExtensionCount {get;private set;}
 internal Sys4PreparedNativeFontCatalog Catalog=>catalog;
 internal bool IsSealed=>sealedGraph;
 internal int SourceB61C=>sourceB61C;
 internal float ScaleX=>scaleX;
 internal float ScaleY=>scaleY;
 internal bool TryNext(Sys4NativeFontTransitionKey key,out int next)=>edges.TryGetValue(key,out next);
 private static void Put(byte[] raw,int at,int value){var v=unchecked((uint)value);for(var b=0;b<4;b++)raw[at+b]=(byte)(v>>(8*b));}
}
internal sealed class Sys4PreparedNativeFontSession:ISys4PreparedNativeFontSelectionCommands,ISys4PreparedNativeSecondaryFontCommands,ISys4PreparedNativeTextCommands
{
 private int? native355CC,native355D0,native355D4;
 internal int SecondaryRebuildCount {get;private set;}
 internal int Native355CC=>native355CC??throw new NotSupportedException("Native 355CC has no reached write");
 internal int Native355D0=>native355D0??throw new NotSupportedException("Native 355D0 has no reached write");
 internal int Native355D4=>native355D4??throw new NotSupportedException("Native 355D4 has no reached write");
 private byte[]? secondaryRecord;
 // Secondary LOGFONT text+50C as left by 58C10 (52320 layout record2 is its own reference font, not50C).
 internal void PrepareSecondaryRecord(byte[] record)
 {
  if(secondaryRecord!=null||changing||!sources.SourceSetupAllowed||record==null||record.Length!=60||
     BitConverter.ToInt32(record,0)!=vm.TextState.SecondaryFontHeight||BitConverter.ToInt32(record,4)!=vm.TextState.SecondaryFontWidth)
   throw new InvalidOperationException("Inactive secondary LOGFONT matching logical 50C/510 required.");
  secondaryRecord=(byte[])record.Clone();
 }
 //58C10 @00458ECC zeroes355DC;its other writers 0x2BE (00423320) and 4596F0 are not modelled and fail closed.
 internal int Native355DC=>0;
 //Secondary font448 = CreateFontIndirectA(50C) by 44EFE0 (58C10 startup or a byte-identical RebuildSecondary);
 //logical50C/510 must still match the prepared record.
 internal byte[] RequireSecondaryFont448()
 {
  if(secondaryRecord==null||BitConverter.ToInt32(secondaryRecord,0)!=vm.TextState.SecondaryFontHeight||BitConverter.ToInt32(secondaryRecord,4)!=vm.TextState.SecondaryFontWidth)
   throw new NotSupportedException("Native secondary font448 requires a 44EFE0 rebuild of the current logical 50C/510 LOGFONT");
  return (byte[])secondaryRecord.Clone();
 }
 // 662: ruby font355C8 = 44EFE0 copy of 50C with lfHeight=trunc(355D8*355E4+0.5), lfWidth=lfHeight/2 (B61C==0, unit scale:
 // the 574DF0 aspect query only matters when 355E0!=355E4). Prepared from the current secondary size; the draw requires the
 // reached 355D4/355D0 to equal it.
 internal byte[] RubyFont355C8Record()
 {
  if(secondaryRecord==null)throw new NotSupportedException("Native ruby font355C8 requires the prepared secondary LOGFONT.");
  if(graph.SourceB61C!=0||graph.ScaleX!=1f||graph.ScaleY!=1f)throw new NotSupportedException("Native ruby font355C8 outside B61C==0 unit scale remains unrecovered.");
  var height=checked((int)Math.Truncate((double)((float)vm.TextState.SecondaryFontSize*graph.ScaleY)+0.5));
  var record=(byte[])secondaryRecord.Clone();Buffer.BlockCopy(BitConverter.GetBytes(height),0,record,0,4);Buffer.BlockCopy(BitConverter.GetBytes(height/2),0,record,4,4);
  return record;
 }
 internal bool RubyFont355C8Current(byte[] record)=>native355D4 is int h&&native355D0 is int w&&BitConverter.ToInt32(record,0)==h&&BitConverter.ToInt32(record,4)==w&&
  secondaryRecord!=null&&record.AsSpan(8).SequenceEqual(secondaryRecord.AsSpan(8));
 // 44EFE0 after 0041D500 wrote 355D8/50C/18E90/510/18E94 (TextState). Only 58C10/0041D500/4596F0
 // write 50C/510, always paired with 18E90/18E94. A byte-identical secondary LOGFONT recreates identical
 // secondary/rotated GDI fonts and TEXTMETRIC490; a changed one needs separately prepared secondary GDI
 // ownership and fails closed.
 public bool RebuildSecondary(int requestedSize)
 {
  if(changing||!sources.SourceSetupAllowed||!EpochCurrent||secondaryRecord==null||requestedSize!=vm.TextState.SecondaryFontSize)return false;
  if(secondaryRecord[28]==0)return false; //528 empty face skips 44EFE0;that branch is not modelled.
  if(BitConverter.ToInt32(secondaryRecord,0)!=vm.TextState.SecondaryFontHeight||BitConverter.ToInt32(secondaryRecord,4)!=vm.TextState.SecondaryFontWidth)return false;
  //410->B61C==0 and unit 355E0==355E4 make the 5C9BC8/574DF0 aspect query irrelevant (both paths keep trunc(h/2)).
  if(graph.SourceB61C!=0||graph.ScaleX!=1f||graph.ScaleY!=1f)return false;
  //FILD355D8,FMUL355E4,FADD 0.5(574620),557C30 truncation.
  var height=checked((int)Math.Truncate((double)((float)requestedSize*graph.ScaleY)+0.5));
  native355CC=vm.TextState.SecondaryFontWidth;native355D0=height/2;native355D4=height;SecondaryRebuildCount++;return true;
 }
 private readonly Sys4Vm vm;private readonly Sys4NativeSurfaceGeometryRegistry sources;private readonly Sys4PreparedNativeDirectTextState shared;private readonly Sys4PreparedNativeFontGraph graph;
 private int style,face,weight,effect,aspect;private bool changing;
 private Sys4PreparedNativeDirectText?[] textProfiles;
 private bool textProfilesSealed;
 internal int CurrentNode {get;private set;}
 internal int RebuildGeneration {get;private set;}
 internal Sys4PreparedNativeFontNode Current=>graph.Node(CurrentNode);
 internal Sys4PreparedNativeFontFamilyHistory CurrentHistory {get;private set;}
 internal Sys4PreparedNativeFontSession(Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedNativeDirectTextState shared,Sys4PreparedNativeFontGraph graph)
 {
  if(!sources.SourceSetupAllowed||!shared.IsOwnedBy(vm,sources)||!graph.IsSealed)throw new ArgumentException("Same inactive VM/source/shared state and sealed native graph required.");
  this.vm=vm;this.sources=sources;this.shared=shared;this.graph=graph;textProfiles=new Sys4PreparedNativeDirectText?[graph.Count*4];
  if(!LogicalMatches(Current))throw new ArgumentException("Explicit initial native font node must match logical VM state.");CurrentHistory=Current.History;CaptureEpoch();shared.ApplyFontRebuild(Current.Layout);
 }
 public bool IsOwnedBy(Sys4Vm owner,Sys4NativeSurfaceGeometryRegistry table)=>ReferenceEquals(owner,vm)&&ReferenceEquals(table,sources);
 internal bool UsesSharedState(Sys4PreparedNativeDirectTextState state)=>ReferenceEquals(state,shared);
 internal Sys4PreparedNativeDirectTextState Shared=>shared;
 internal Sys4PreparedNativeFontGraph Graph=>graph;
 internal bool IsCurrentNode(int id)=>!changing&&EpochCurrent&&id==CurrentNode;
 internal bool RebuildSameNode()
 {
  //45B710 per single-byte glyph:SelectObject(43C) then52320 on unchanged logical state.
  //Only a proven self edge (PrepareRepeatedRebuild) may stand for that rebuild.
  if(changing||!sources.SourceSetupAllowed||!EpochCurrent)return false;var node=Current;
  if(!graph.TryNext(new Sys4NativeFontTransitionKey(CurrentNode,0,node.Size,node.Weight,node.Aspect,node.Face),out var next)||next!=CurrentNode)return false;
  shared.ApplyFontRebuild(node.Layout);RebuildGeneration++;return true;
 }
 internal Sys4PreparedNativeFontNode PreparedNode(int id)=>graph.Node(id);
 internal bool KnowsTextProfile(int id,int nativeEffect,byte[] raw,int size,int nativeAspect,int nativeWeight,string selectedFace)
 {
  if((uint)id>=(uint)graph.Count||(uint)nativeEffect>3)return false;var node=graph.Node(id);
  if(node.Size!=size||node.Weight!=nativeWeight||node.Aspect!=nativeAspect||!string.Equals(node.Face,selectedFace,StringComparison.Ordinal))return false;
  for(var b=0;b<60;b++)if(node.Layout.ReadByte(b)!=raw[b])return false;return true;
 }
 internal bool IsCurrentTextProfile(int id,int nativeEffect)=>!changing&&EpochCurrent&&id==CurrentNode&&nativeEffect==vm.TextState.NativeField55C;
 internal void PrepareTextProfile(int id,int nativeEffect,Sys4PreparedNativeDirectText profile)
 {
  if(textProfilesSealed||changing||!sources.SourceSetupAllowed||!profile.IsBoundToFontSession(this,id,nativeEffect)||(uint)id>=(uint)graph.Count||(uint)nativeEffect>3)
   throw new InvalidOperationException("Inactive same native font node/effect/text profile required.");
  var at=id*4+nativeEffect;if(textProfiles[at]!=null)throw new InvalidOperationException("Prepared native text profile already bound.");textProfiles[at]=profile;
 }
 // 664: after a graph extension, grow the profile table for the appended nodes and accept their profiles until resealed.
 internal void BeginProfileExtension()
 {
  if(!textProfilesSealed||!graph.IsSealed||changing||!sources.SourceSetupAllowed)throw new InvalidOperationException("Inactive sealed text profiles and graph required for extension.");
  if(textProfiles.Length<graph.Count*4)Array.Resize(ref textProfiles,graph.Count*4);textProfilesSealed=false;
 }
 // 664 (development font selection only): called on a missing prepared transition before Change fails; it may extend the
 // sealed graph and text owners (never the current node or logical state) and return true to retry the lookup once.
 internal Func<Sys4NativeFontTransitionKey,bool>? MissingTransition {get;set;}
 internal void SealTextProfiles(){if(changing||!sources.SourceSetupAllowed)throw new InvalidOperationException("Inactive native text preparation required.");textProfilesSealed=true;}
 // Opaque diagnostic: a profile is registered for the live node/effect (no state change).
 internal bool HasCurrentTextProfile=>CurrentText!=null;
 internal int CurrentTextDrawFailure=>CurrentText?.LastDrawFailure??-1;
 private Sys4PreparedNativeDirectText? CurrentText=>textProfilesSealed&&EpochCurrent&&(uint)vm.TextState.NativeField55C<=3?textProfiles[CurrentNode*4+vm.TextState.NativeField55C]:null;
 public bool DrawText(int slot,int x,int y,string text)
 {if(!sources.TryReadTextSource(slot,out var geometry))return false;if(geometry==null||text.Length==0||text[0]=='\0')return true;var producer=CurrentText;return producer!=null&&producer.DrawText(slot,x,y,text);}
 public bool DrawAnsi(int slot,int x,int y,byte[] text,int length)
 {if(text==null||(uint)length>(uint)text.Length)return false;if(!sources.TryReadTextSource(slot,out var geometry))return false;if(geometry==null||length==0||text[0]==0)return true;var producer=CurrentText;return producer!=null&&producer.DrawAnsi(slot,x,y,text,length);}
 public bool FormatNumeric(int value,int width,uint flags,ref int x,byte[] output,out int length)
 {var producer=CurrentText;if(producer==null){length=0;return false;}return producer.FormatNumeric(value,width,flags,ref x,output,out length);}
 private bool LogicalMatches(Sys4PreparedNativeFontNode node)=>vm.TextState.FontSize==node.Size&&vm.TextState.FontWeight==node.Weight&&vm.TextState.NativeField313D0==node.Aspect&&string.Equals(vm.TextState.FontFace,node.Face,StringComparison.Ordinal);
 private void CaptureEpoch(){style=vm.TextState.StyleChangeCount;face=vm.TextState.FontFaceSetCount;weight=vm.TextState.FontWeightSetCount;effect=vm.TextState.NativeField55CSetCount;aspect=vm.TextState.NativeField313D0SetCount;}
 internal bool EpochCurrent=>style==vm.TextState.StyleChangeCount&&face==vm.TextState.FontFaceSetCount&&weight==vm.TextState.FontWeightSetCount&&effect==vm.TextState.NativeField55CSetCount&&aspect==vm.TextState.NativeField313D0SetCount&&LogicalMatches(Current);
 private bool ExpectedChange(int kind)
 {
  var s=vm.TextState.StyleChangeCount-style;var f=vm.TextState.FontFaceSetCount-face;var w=vm.TextState.FontWeightSetCount-weight;var e=vm.TextState.NativeField55CSetCount-effect;var a=vm.TextState.NativeField313D0SetCount-aspect;
  if(kind==2)return s==0&&f==0&&w==0&&e==0&&a==0&&LogicalMatches(Current);
  if(f!=0||s<0||w<0||e<0||a<0||s+w+e+a!=1||!string.Equals(vm.TextState.FontFace,Current.Face,StringComparison.Ordinal))return false;
  return kind==1?s==1&&w==0&&e==0&&a==0:vm.TextState.FontSize==Current.Size;
 }
 private bool Change(int kind,int requested,string selected)
 {
  if(changing||!sources.SourceSetupAllowed||!ExpectedChange(kind)||requested!=vm.TextState.FontSize)return false;
  var key=new Sys4NativeFontTransitionKey(CurrentNode,kind,requested,vm.TextState.FontWeight,vm.TextState.NativeField313D0,selected);
  if(!graph.TryNext(key,out var next)&&(MissingTransition==null||!MissingTransition(key)||!graph.TryNext(key,out next)))return false;changing=true;
  try
  {
   var node=graph.Node(next);shared.ApplyFontRebuild(node.Layout);CurrentNode=next;CurrentHistory=node.PrimaryHistory;
   //Successful prepared2C080 includes raw/GDI rebuild before355AC logical face assignment.
   if(kind==2)vm.TextState.SetFontFace(selected);
   CurrentHistory=node.History;RebuildGeneration++;CaptureEpoch();return true;
  }
  finally{changing=false;}
 }
 public bool SetSizeAndRebuild(int requestedSize)=>Change(1,requestedSize,Current.Face);
 //Query only:a prepared 4163D0 size-set edge from the current node back to itself (no mutation).
 internal bool HasSelfSizeEdge(int requestedSize)=>!changing&&EpochCurrent&&
  graph.TryNext(new Sys4NativeFontTransitionKey(CurrentNode,1,requestedSize,vm.TextState.FontWeight,vm.TextState.NativeField313D0,Current.Face),out var next)&&next==CurrentNode;
 public bool Rebuild()=>Change(0,vm.TextState.FontSize,Current.Face);
 public bool SelectFaceAndRebuild(string selected)=>Change(2,vm.TextState.FontSize,selected);
}
}
