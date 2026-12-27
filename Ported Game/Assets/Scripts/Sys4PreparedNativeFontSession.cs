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
 // 963: everything the graph grows. A finished stage (see Stage963) is kept for the process and never written
 // again; a graph that uses it and has to grow continues on its own copy.
 private sealed class Tables
 {
  internal readonly List<Sys4PreparedNativeFontNode> Nodes;internal readonly Dictionary<Sys4NativeFontTransitionKey,int> Edges;
  internal readonly Dictionary<string,FaceFacts> Faces;internal readonly Dictionary<string,int> Classes;
  internal readonly Dictionary<object,(int Input,int All)> LayoutClasses;internal readonly Dictionary<object,int> ObjectClasses;
  internal readonly Dictionary<NodeContent,int> ContentIndex;internal readonly List<int> NodeKnown;internal readonly Dictionary<int,bool[]> KnownMasks;internal readonly Dictionary<(int,int),int> KnownAfter;
  internal readonly Dictionary<(int,string),(Sys4PreparedNativeFontFamilyHistory Primary,Sys4PreparedNativeFontFamilyHistory History)> Histories;
  internal readonly Dictionary<MemoInput,(Sys4PreparedNativeFontLayout Layout,Sys4PreparedNativeFontRebuild Gdi)> Memo;
  internal int Indexed,NativeCalls,Merges,MemoHits;
  internal Tables()
  {Nodes=new();Edges=new();Faces=new(StringComparer.Ordinal);Classes=new(StringComparer.Ordinal);LayoutClasses=new(ByReference.Instance);ObjectClasses=new(ByReference.Instance);ContentIndex=new();NodeKnown=new();KnownMasks=new();KnownAfter=new();Histories=new();Memo=new();}
  internal Tables(Tables o)
  {Nodes=new(o.Nodes);Edges=new(o.Edges);Faces=new(o.Faces,StringComparer.Ordinal);Classes=new(o.Classes,StringComparer.Ordinal);LayoutClasses=new(o.LayoutClasses,ByReference.Instance);ObjectClasses=new(o.ObjectClasses,ByReference.Instance);
   ContentIndex=new(o.ContentIndex);NodeKnown=new(o.NodeKnown);KnownMasks=new(o.KnownMasks);KnownAfter=new(o.KnownAfter);Histories=new(o.Histories);Memo=new(o.Memo);Indexed=o.Indexed;NativeCalls=o.NativeCalls;Merges=o.Merges;MemoHits=o.MemoHits;}
 }
 private Tables tables=new Tables();
 private bool sharedTables;private long stage963; // 0: these tables are not the exact result of a kept stage
 private List<Sys4PreparedNativeFontNode> nodes=>tables.Nodes;
 private Dictionary<Sys4NativeFontTransitionKey,int> edges=>tables.Edges;
 private void Own(){stage963=0;if(!sharedTables)return;tables=new Tables(tables);sharedTables=false;}

 // 963: one stage of growth, kept with its result. The same stage on the same tables gives the same tables, because a
 // transition reads only the graph and GDI answers. So a kept stage holds for the same start (all bytes of the initial
 // node and the catalogue), the same stage inputs (key, written out by the caller) and the same GDI facts: same store,
 // every font checked again in this scope, none discarded since. The result arrays are never handed out for writing.
 private sealed class Kept{internal Tables? Tables;internal long Id,Generation;internal Sys4GdiFontFacts953 Facts=null!;internal int[][] Result=Array.Empty<int[]>();}
 private const int KeptStages=8; // host bound
 private static readonly Dictionary<(long From,string Key),Kept> kept963=new Dictionary<(long,string),Kept>();private static long lastStage963;
 internal static long KeptHits963{get;private set;}internal static long KeptBuilds963{get;private set;}
 internal static bool DiagnosticOriginal963;
 internal static void ForgetKept963(){lock(kept963)kept963.Clear();}
 private long Generation963()=>DiagnosticOriginal963?-1:Sys4GdiFontFacts953.Current?.Settled()??-1;
 internal int[][] Stage963(string key,Func<int[][]> build)
 {
  var facts=Sys4GdiFontFacts953.Current;long generation=Generation963();
  if(generation<0){Own();return build();}
  if(stage963==0&&nodes.Count==1&&edges.Count==0)key=StartKey963()+key;
  else if(stage963==0){Own();return build();}
  long from=stage963;
  lock(kept963)
   if(kept963.TryGetValue((from,key),out var known))
   {
    if(ReferenceEquals(known.Facts,facts)&&known.Generation==generation){tables=known.Tables!;sharedTables=true;stage963=known.Id;KeptHits963++;return known.Result;}
    kept963.Clear();
   }
  Own();var result=build();KeptBuilds963++;
  lock(kept963)
  {
   if(facts!.Settled()!=generation)return result;
   if(kept963.Count>=KeptStages)kept963.Clear();
   var made=new Kept{Tables=tables,Id=++lastStage963,Generation=generation,Facts=facts,Result=result};
   kept963[(from,key)]=made;sharedTables=true;stage963=made.Id;
  }
  return result;
 }
 private string StartKey963()
 {
  var s=new System.Text.StringBuilder("S");void Byte(int b)=>s.Append((char)(0x100|b));void Int(int v){s.Append(v.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append(';');}
  void Text(string v){Int(v.Length);foreach(var c in v)Int(c);}
  var n=nodes[0];for(var i=0;i<356;i++)Byte(n.Layout.ReadByte(i));for(var i=0;i<444;i++)Byte(n.Gdi.ReadByte(i));foreach(var k in n.CopyRecordKnownness())s.Append(k?'1':'0');
  foreach(var h in new[]{n.History,n.PrimaryHistory}){Int(h.PrimaryCount);for(var i=0;i<h.PrimaryCount;i++){var f=h.CopyPrimary(i);Int(f.Length);foreach(var b in f)Byte(b);}Int(h.RotatedCount);for(var i=0;i<h.RotatedCount;i++){var f=h.CopyRotated(i);Int(f.Length);foreach(var b in f)Byte(b);}}
  Text(n.Face);Int(n.Size);Int(n.Weight);Int(n.Aspect);Int(n.CatalogIndex);Int(n.CatalogPitch);Int(sourceB61C);Int(displayAspect);Int(BitConverter.ToInt32(BitConverter.GetBytes(scaleX),0));Int(BitConverter.ToInt32(BitConverter.GetBytes(scaleY),0));
  Int(catalog.NativeCount);Int(catalog.Count);for(var i=0;i<catalog.Count;i++){var f=catalog.CopyFace(i);Int(f.Length);foreach(var b in f)Byte(b);Int(catalog.Pitch(i));}
  return s.Append('|').ToString();
 }
 private readonly Sys4PreparedNativeFontCatalog catalog;
 private readonly int sourceB61C,displayAspect;
 private readonly float scaleX,scaleY;
 private bool sealedGraph;
 internal int NativeCallCount {get=>tables.NativeCalls;private set=>tables.NativeCalls=value;}
 internal int Count=>nodes.Count;
 internal Sys4PreparedNativeFontNode Node(int index)=>nodes[index];
 internal Sys4PreparedNativeFontGraph(Sys4PreparedNativeFontNode initial,Sys4PreparedNativeFontCatalog catalog,int sourceB61C,float scaleX,float scaleY,int displayAspect)
 {if(initial==null||catalog==null)throw new ArgumentNullException();nodes.Add(initial);this.catalog=catalog;this.sourceB61C=sourceB61C;this.scaleX=scaleX;this.scaleY=scaleY;this.displayAspect=displayAspect;}
 internal int PrepareTransition(int from,int kind,int size,int weight,int aspect,string face)
 {
  var key=Admit(from,kind,size,weight,aspect,face);if(edges.TryGetValue(key,out var found))return found;Own();
  var next=nodes.Count;nodes.Add(Make(nodes[from],key,Resolve(nodes[from],key)));edges.Add(key,next);return next;
 }
 private Sys4NativeFontTransitionKey Admit(int from,int kind,int size,int weight,int aspect,string face)
 {
  if(sealedGraph||kind<0||kind>2||(uint)from>=(uint)nodes.Count||size<1||size>4096||(weight!=0&&weight!=700)||(uint)aspect>2)
   throw new InvalidOperationException("Inactive bounded prepared font graph required.");
  return new Sys4NativeFontTransitionKey(from,kind,size,weight,aspect,face);
 }
 // 953: one face name's fixed facts (CP932 bytes and catalog row); the catalog never changes.
 private readonly struct FaceFacts{internal readonly byte[] Ansi;internal readonly int Index,Pitch;internal FaceFacts(byte[] ansi,int index,int pitch){Ansi=ansi;Index=index;Pitch=pitch;}}
 private Dictionary<string,FaceFacts> faceFacts=>tables.Faces;
 private FaceFacts Face(string face)
 {
  if(faceFacts.TryGetValue(face,out var known))return known;
  var ansi=Sys4TextEncoding.ShiftJis.GetBytes(face);if(ansi.Length==0||ansi.Length>30||ansi[0]=='@'||Array.IndexOf(ansi,(byte)0)>=0)
   throw new NotSupportedException("Native empty/vertical/invalid family policy remains unrecovered.");
  var index=catalog.FindAnsi(ansi,ansi.Length);
  //423A50 returns-1 for the reached constructor-empty catalog;52080 has
  //an explicit index<0 path. Pitch is not read by that branch.
  known=new FaceFacts(ansi,index,index<0?0:catalog.Pitch(index));faceFacts.Add(face,known);return known;
 }
 // Everything a transition produces, before a node exists for it.
 private struct Result{internal Sys4PreparedNativeFontLayout Layout;internal Sys4PreparedNativeFontRebuild Gdi;internal Sys4PreparedNativeFontFamilyHistory History,Primary;internal FaceFacts Face;}
 private static Sys4PreparedNativeFontNode Make(Sys4PreparedNativeFontNode previous,Sys4NativeFontTransitionKey key,Result r)
 {
  var known=previous.CopyRecordKnownness();var ansi=r.Face.Ansi;if(key.Kind==2){Array.Fill(known,true,28,ansi.Length+1);Array.Fill(known,true,88,ansi.Length+2);Array.Fill(known,true,208,ansi.Length+1);}
  return new Sys4PreparedNativeFontNode(r.Layout,r.Gdi,r.History,key.Face,key.Size,key.Weight,key.Aspect,r.Face.Index,r.Face.Pitch,r.Primary,known);
 }
 private Result Resolve(Sys4PreparedNativeFontNode previous,Sys4NativeFontTransitionKey key)
 {
  int kind=key.Kind,size=key.Size,weight=key.Weight,aspect=key.Aspect;var face=key.Face;
  if(kind!=1&&size!=previous.Size)throw new ArgumentException("Only163D0 changes requested size.");
  if(kind!=2&&!string.Equals(previous.Face,face,StringComparison.Ordinal))throw new ArgumentException("Only2C080 changes selected face.");
  var r=new Result{Face=Face(face)};var ansi=r.Face.Ansi;var index=r.Face.Index;var pitch=r.Face.Pitch;
  if(index<0&&kind==2)throw new NotSupportedException("Native absent-family logging/selection policy requires explicit prepared error owner.");
  // 664: layout/GDI preparation is a deterministic function of exactly these inputs (never of the family history), and the prepared
  // objects are immutable, so a byte-identical input reuses them (history variants of one font state share one GDI preparation).
  // 953: the preceding layout enters by the class of its bytes instead of a text copy of them.
  var memoKey=new MemoInput(LayoutClass(previous.Layout).Input,kind,size,weight,aspect,index,pitch,face);
  if(preparedMemo.TryGetValue(memoKey,out var memo)){r.Layout=memo.Layout;r.Gdi=memo.Gdi;MemoHits++;}
  else
  {
   var p=previous.Layout.CopyRecord(0);var rotated=previous.Layout.CopyRecord(1);Put(p,16,weight);var current=new byte[20];for(var b=0;b<20;b++)current[b]=previous.Layout.ReadByte(336+b);
   var preceding=new byte[4][];for(var n=0;n<4;n++)preceding[n]=previous.Layout.CopyRecord(n);
   if(kind==1)
   {
    var prepared=Sys4PreparedNativeFontSizeTransition.Prepare(p,rotated,size,sourceB61C,scaleX,scaleY,displayAspect,aspect,weight,index,pitch,unchecked((uint)previous.Layout.ReadIntReferenceBox()),current);
    r.Layout=prepared.Layout;NativeCallCount+=prepared.NativeCallCount;
   }
   else
   {
    if(kind==2)
    {
     Put(p,0,-size);Put(rotated,0,-size);Put(p,4,-(size/2));Put(rotated,4,-(size/2));
     Buffer.BlockCopy(ansi,0,p,28,ansi.Length);p[28+ansi.Length]=0;rotated[28]=(byte)'@';Buffer.BlockCopy(ansi,0,rotated,29,ansi.Length);rotated[29+ansi.Length]=0;
    }
    r.Layout=Sys4PreparedNativeFontLayout.Prepare(p,rotated,size,false,sourceB61C,scaleX,scaleY,displayAspect,aspect,weight,index,pitch);NativeCallCount+=r.Layout.NativeCallCount;
   }
   r.Gdi=Sys4PreparedNativeFontRebuild.Prepare(15,preceding,r.Layout);NativeCallCount+=r.Gdi.NativeCallCount;
   preparedMemo.Add(memoKey,(r.Layout,r.Gdi));
  }
  if(kind!=2){r.Primary=r.History=previous.History;return r;}
  var historyKey=(HistoryClass(previous.History),face);
  if(!histories.TryGetValue(historyKey,out var after))
  {var primary=previous.History.PreparePrimaryAfterRebuild(ansi);histories.Add(historyKey,after=(primary,primary.PrepareRotatedAfterRebuild(ansi)));}
  r.Primary=after.Primary;r.History=after.History;return r;
 }
 // Same verified rebuild as PrepareTransition;when the resulting node is byte-identical (raw layout,GDI metrics,both family histories,scalars,
 // record knownness) to an already prepared node,the edge targets that node (generalizes the self-edge proof so repeated authored sequences close).
 internal int PrepareCanonicalTransition(int from,int kind,int size,int weight,int aspect,string face)
 {
  var key=new Sys4NativeFontTransitionKey(from,kind,size,weight,aspect,face);if(edges.TryGetValue(key,out var found))return found;
  Admit(from,kind,size,weight,aspect,face);Own();var result=Resolve(nodes[from],key);
  // 664: the lowest byte-identical node wins, exactly as the former full scan. 953: every compared field is first reduced to the
  // class of its bytes, so equal keys mean equal content, and a duplicate is recognized before a node is built for it.
  IndexUpTo(nodes.Count);
  var known=KnownAfter(nodeKnown[from],kind==2?result.Face.Ansi.Length:-1);
  var content=Content(result.Layout,result.Gdi,result.History,result.Primary,face,size,weight,aspect,result.Face.Index,result.Face.Pitch,known);
  if(contentIndex.TryGetValue(content,out var same)){edges.Add(key,same);CanonicalMergeCount++;return same;}
  var next=nodes.Count;nodes.Add(Make(nodes[from],key,result));nodeKnown.Add(known);contentIndex.Add(content,next);indexed=next+1;edges.Add(key,next);return next;
 }
 // Byte classes: one number per distinct content. Objects are immutable, so an object's class is found once.
 private readonly struct MemoInput:IEquatable<MemoInput>
 {
  private readonly int layout,kind,size,weight,aspect,index,pitch;private readonly string face;
  internal MemoInput(int layout,int kind,int size,int weight,int aspect,int index,int pitch,string face){this.layout=layout;this.kind=kind;this.size=size;this.weight=weight;this.aspect=aspect;this.index=index;this.pitch=pitch;this.face=face;}
  public bool Equals(MemoInput o)=>layout==o.layout&&kind==o.kind&&size==o.size&&weight==o.weight&&aspect==o.aspect&&index==o.index&&pitch==o.pitch&&string.Equals(face,o.face,StringComparison.Ordinal);
  public override bool Equals(object? o)=>o is MemoInput m&&Equals(m);
  public override int GetHashCode()=>unchecked(((((layout*31+kind)*31+size)*31+weight)*31+aspect)*31+index);
 }
 private readonly struct NodeContent:IEquatable<NodeContent>
 {
  private readonly int layout,gdi,history,primary,size,weight,aspect,index,pitch,known;private readonly string face;
  internal NodeContent(int layout,int gdi,int history,int primary,int size,int weight,int aspect,int index,int pitch,int known,string face)
  {this.layout=layout;this.gdi=gdi;this.history=history;this.primary=primary;this.size=size;this.weight=weight;this.aspect=aspect;this.index=index;this.pitch=pitch;this.known=known;this.face=face;}
  public bool Equals(NodeContent o)=>layout==o.layout&&gdi==o.gdi&&history==o.history&&primary==o.primary&&size==o.size&&weight==o.weight&&aspect==o.aspect&&index==o.index&&pitch==o.pitch&&known==o.known&&string.Equals(face,o.face,StringComparison.Ordinal);
  public override bool Equals(object? o)=>o is NodeContent n&&Equals(n);
  public override int GetHashCode()=>unchecked((((((layout*31+gdi)*31+history)*31+primary)*31+known)*31+size)*31+weight+aspect*7);
 }
 private sealed class ByReference:IEqualityComparer<object>
 {
  internal static readonly ByReference Instance=new ByReference();
  bool IEqualityComparer<object>.Equals(object? x,object? y)=>ReferenceEquals(x,y);
  int IEqualityComparer<object>.GetHashCode(object value)=>System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(value);
 }
 private Dictionary<string,int> classes=>tables.Classes;
 private Dictionary<object,(int Input,int All)> layoutClasses=>tables.LayoutClasses;
 private Dictionary<object,int> objectClasses=>tables.ObjectClasses;
 private readonly System.Text.StringBuilder content953=new System.Text.StringBuilder();
 // The builder holds one tagged content, one character per byte. 961: never a zero character, because the string hash of
 // Unity's Mono stops at the first one and most font bytes are zero; all contents would then share a few hash values.
 private int TakeClass(){var text=content953.ToString();content953.Clear();if(!classes.TryGetValue(text,out var id))classes.Add(text,id=classes.Count+1);return id;}
 private (int Input,int All) LayoutClass(Sys4PreparedNativeFontLayout layout)
 {
  if(layoutClasses.TryGetValue(layout,out var known))return known;
  content953.Append('L');for(var n=0;n<356;n++)content953.Append((char)(0x100|layout.ReadByte(n)));var all=TakeClass();
  // What a transition reads: the four records, the live geometry (336..355) and the reference box (316..319).
  content953.Append('I');for(var n=0;n<240;n++)content953.Append((char)(0x100|layout.ReadByte(n)));for(var n=336;n<356;n++)content953.Append((char)(0x100|layout.ReadByte(n)));for(var n=316;n<320;n++)content953.Append((char)(0x100|layout.ReadByte(n)));
  known=(TakeClass(),all);layoutClasses.Add(layout,known);return known;
 }
 private int GdiClass(Sys4PreparedNativeFontRebuild gdi)
 {
  if(objectClasses.TryGetValue(gdi,out var known))return known;
  content953.Append('G');for(var n=0;n<444;n++)content953.Append((char)(0x100|gdi.ReadByte(n)));known=TakeClass();objectClasses.Add(gdi,known);return known;
 }
 private int HistoryClass(Sys4PreparedNativeFontFamilyHistory history)
 {
  if(objectClasses.TryGetValue(history,out var known))return known;
  void Face(byte[] face){content953.Append((char)(face.Length+0x100));foreach(var b in face)content953.Append((char)(0x100|b));}
  content953.Append('H').Append((char)(history.PrimaryCount+0x100));for(var n=0;n<history.PrimaryCount;n++)Face(history.CopyPrimary(n));
  content953.Append((char)(history.RotatedCount+0x100));for(var n=0;n<history.RotatedCount;n++)Face(history.CopyRotated(n));
  known=TakeClass();objectClasses.Add(history,known);return known;
 }
 private int KnownClass(bool[] mask){content953.Append('K');foreach(var known in mask)content953.Append(known?'1':'0');var id=TakeClass();if(!knownMasks.ContainsKey(id))knownMasks.Add(id,(bool[])mask.Clone());return id;}
 private int KnownAfter(int before,int ansiLength)
 {
  if(ansiLength<0)return before;if(knownAfter.TryGetValue((before,ansiLength),out var id))return id;
  var known=(bool[])knownMasks[before].Clone();Array.Fill(known,true,28,ansiLength+1);Array.Fill(known,true,88,ansiLength+2);Array.Fill(known,true,208,ansiLength+1);
  id=KnownClass(known);knownAfter.Add((before,ansiLength),id);return id;
 }
 private NodeContent Content(Sys4PreparedNativeFontLayout layout,Sys4PreparedNativeFontRebuild gdi,Sys4PreparedNativeFontFamilyHistory history,Sys4PreparedNativeFontFamilyHistory primary,string face,int size,int weight,int aspect,int index,int pitch,int known)
  =>new NodeContent(LayoutClass(layout).All,GdiClass(gdi),HistoryClass(history),HistoryClass(primary),size,weight,aspect,index,pitch,known,face);
 private Dictionary<NodeContent,int> contentIndex=>tables.ContentIndex;private int indexed{get=>tables.Indexed;set=>tables.Indexed=value;}
 private List<int> nodeKnown=>tables.NodeKnown;
 private Dictionary<int,bool[]> knownMasks=>tables.KnownMasks;
 private Dictionary<(int,int),int> knownAfter=>tables.KnownAfter;
 private Dictionary<(int,string),(Sys4PreparedNativeFontFamilyHistory Primary,Sys4PreparedNativeFontFamilyHistory History)> histories=>tables.Histories;
 // Nodes added by PrepareTransition are indexed lazily, in id order, so the lowest id of a content is the one kept.
 private void IndexUpTo(int end)
 {
  for(;indexed<end;indexed++)
  {
   var a=nodes[indexed];nodeKnown.Add(KnownClass(a.CopyRecordKnownness()));
   var content=Content(a.Layout,a.Gdi,a.History,a.PrimaryHistory,a.Face,a.Size,a.Weight,a.Aspect,a.CatalogIndex,a.CatalogPitch,nodeKnown[indexed]);
   if(!contentIndex.ContainsKey(content))contentIndex.Add(content,indexed);
  }
 }
 internal int CanonicalMergeCount {get=>tables.Merges;private set=>tables.Merges=value;}
 internal int MemoHits {get=>tables.MemoHits;private set=>tables.MemoHits=value;}
 private Dictionary<MemoInput,(Sys4PreparedNativeFontLayout Layout,Sys4PreparedNativeFontRebuild Gdi)> preparedMemo=>tables.Memo;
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
  Own();edges[new Sys4NativeFontTransitionKey(at,kind,node.Size,node.Weight,node.Aspect,node.Face)]=at;
 }
 internal void Seal()=>sealedGraph=true;
 // 664 (development font selection): reopen a sealed graph to append prepared nodes/edges with the same verified
 // transitions; existing nodes and edges are never changed. Returns the first appended node id. Seal() closes it again.
 internal int BeginExtension(){if(!sealedGraph)throw new InvalidOperationException("Only a sealed prepared font graph can be extended.");sealedGraph=false;ExtensionCount++;return nodes.Count;}
 internal int ExtensionCount {get;private set;}
 // 966: this sealed graph continues with the tables of a larger one that begins with exactly its states: every byte of every node and
 // every transition of this graph is compared first, and nothing changes when one differs.
 internal void Adopt966(Sys4PreparedNativeFontGraph larger)
 {
  if(!sealedGraph||!larger.sealedGraph||ReferenceEquals(this,larger)||sourceB61C!=larger.sourceB61C||scaleX!=larger.scaleX||scaleY!=larger.scaleY||displayAspect!=larger.displayAspect||larger.nodes.Count<nodes.Count)
   throw new InvalidOperationException("Two sealed font graphs of the same scale required.");
  for(var n=0;n<nodes.Count;n++)if(!Same966(nodes[n],larger.nodes[n]))throw new InvalidOperationException("Font state "+n+" differs in the complete graph.");
  foreach(var e in edges)if(!larger.edges.TryGetValue(e.Key,out var to)||to!=e.Value)throw new InvalidOperationException("Font transition from state "+e.Key.From+" differs in the complete graph.");
  tables=larger.tables;sharedTables=larger.sharedTables;stage963=larger.stage963;
 }
 private static bool Same966(Sys4PreparedNativeFontNode a,Sys4PreparedNativeFontNode b)
 {
  if(ReferenceEquals(a,b))return true;
  if(a.Size!=b.Size||a.Weight!=b.Weight||a.Aspect!=b.Aspect||a.CatalogIndex!=b.CatalogIndex||a.CatalogPitch!=b.CatalogPitch||!string.Equals(a.Face,b.Face,StringComparison.Ordinal))return false;
  for(var n=0;n<356;n++)if(a.Layout.ReadByte(n)!=b.Layout.ReadByte(n))return false;
  for(var n=0;n<444;n++)if(a.Gdi.ReadByte(n)!=b.Gdi.ReadByte(n))return false;
  return a.CopyRecordKnownness().AsSpan().SequenceEqual(b.CopyRecordKnownness())&&Same966(a.History,b.History)&&Same966(a.PrimaryHistory,b.PrimaryHistory);
 }
 private static bool Same966(Sys4PreparedNativeFontFamilyHistory a,Sys4PreparedNativeFontFamilyHistory b)
 {
  if(ReferenceEquals(a,b))return true;if(a.PrimaryCount!=b.PrimaryCount||a.RotatedCount!=b.RotatedCount)return false;
  for(var n=0;n<a.PrimaryCount;n++)if(!a.CopyPrimary(n).AsSpan().SequenceEqual(b.CopyPrimary(n)))return false;
  for(var n=0;n<a.RotatedCount;n++)if(!a.CopyRotated(n).AsSpan().SequenceEqual(b.CopyRotated(n)))return false;
  return true;
 }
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
  //58C10 writes 355D8 @00458D9C, then runs 44EFE0 @00458E5F at the constructor's unit scale (588D0 @00458A05): 355CC/355D0/355D4
  //exist from the start of the engine, so also in a loaded session that has not reached a 0x197.
  if(secondaryRecord[28]!=0&&graph.SourceB61C==0&&graph.ScaleX==1f&&graph.ScaleY==1f)
  {native355CC=vm.TextState.SecondaryFontWidth;native355D4=vm.TextState.SecondaryFontSize;native355D0=native355D4/2;}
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
 // 0045BF6A, 0045749F: 00452320 on unchanged logical state where the prepared step leads to another state. The caller has planned it.
 internal bool RebuildToNode971(int expected)
 {
  if(changing||!sources.SourceSetupAllowed||!EpochCurrent)return false;var from=Current;
  if(!graph.TryNext(new Sys4NativeFontTransitionKey(CurrentNode,0,from.Size,from.Weight,from.Aspect,from.Face),out var next)||next!=expected)return false;
  var node=graph.Node(next);if(!LogicalMatches(node))return false;
  shared.ApplyFontRebuild(node.Layout);CurrentNode=next;CurrentHistory=node.History;RebuildGeneration++;return true;
 }
 internal Sys4PreparedNativeFontNode PreparedNode(int id)=>graph.Node(id);
 // 971 proven: the layout that these raw bytes were last found equal to; layouts never change.
 internal bool KnowsTextProfile(int id,int nativeEffect,byte[] raw,int size,int nativeAspect,int nativeWeight,string selectedFace,ref Sys4PreparedNativeFontLayout? proven)
 {
  if((uint)id>=(uint)graph.Count||(uint)nativeEffect>3)return false;var node=graph.Node(id);
  if(node.Size!=size||node.Weight!=nativeWeight||node.Aspect!=nativeAspect||!string.Equals(node.Face,selectedFace,StringComparison.Ordinal))return false;
  if(ReferenceEquals(node.Layout,proven))return true;
  for(var b=0;b<60;b++)if(node.Layout.ReadByte(b)!=raw[b])return false;proven=node.Layout;return true;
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
 // 966: see Sys4PreparedNativeFontGraph.Adopt966. Before the first text profile; the state in use stays the same node with the same bytes.
 internal void AdoptGraph966(Sys4PreparedNativeFontGraph larger)
 {
  if(textProfilesSealed||changing||!sources.SourceSetupAllowed||!EpochCurrent)throw new InvalidOperationException("Inactive font session without text profiles required.");
  graph.Adopt966(larger);Array.Resize(ref textProfiles,graph.Count*4);CurrentHistory=Current.History;
 }
 // 664 (development font selection only): called on a missing prepared transition before Change fails; it may extend the
 // sealed graph and text owners (never the current node or logical state) and return true to retry the lookup once.
 internal Func<Sys4NativeFontTransitionKey,bool>? MissingTransition {get;set;}
 internal void SealTextProfiles(){if(changing||!sources.SourceSetupAllowed)throw new InvalidOperationException("Inactive native text preparation required.");textProfilesSealed=true;}
 // Opaque diagnostic: a profile is registered for the live node/effect (no state change).
 internal bool HasCurrentTextProfile=>CurrentText!=null;
 internal int CurrentTextDrawFailure=>CurrentText?.LastDrawFailure??-1;
 private Sys4PreparedNativeDirectText? CurrentText=>textProfilesSealed&&EpochCurrent&&(uint)vm.TextState.NativeField55C<=3?textProfiles[CurrentNode*4+vm.TextState.NativeField55C]:null;
 // 965: a text that a script puts together while it runs (0x193, 0x1C8) and that the planner could not list, for example the unit name and
 // title of SHOWCC (names times titles exceeds the planner's bound). The owner prepares it like the restored strings of 957; the draw is then
 // tried once more. The first try refused it before any change.
 internal Func<Sys4PreparedNativeDirectText,string,bool>? MissingText965 {get;set;}
 public bool DrawText(int slot,int x,int y,string text)
 {if(!sources.TryReadTextSource(slot,out var geometry))return false;if(geometry==null||text.Length==0||text[0]=='\0')return true;var producer=CurrentText;if(producer==null)return false;if(producer.DrawText(slot,x,y,text))return true;return producer.LastDrawFailure==1&&MissingText965?.Invoke(producer,text)==true&&producer.DrawText(slot,x,y,text);}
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
