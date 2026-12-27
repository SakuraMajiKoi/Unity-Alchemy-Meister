#nullable enable
using System;
namespace Kamidori.Scripting
{
// 972: the text object (engine+14938) belongs to the process, not to a save. SAVE.BIN@26D0..277C sets size, colours, face, weight, line spacing
// and edge before it asks for the load (1A1 @2D28); the load 0040FAA0, CALLBACK_LOAD.BIN and the setup that SYSTEM4.BIN repeats up to its 0AE @938
// write only effect 55C, aspect 313D0, edge colour and edge radii. The first message after a load is therefore drawn with the state of the calling
// session. The message logs of original saves say the same: size 22, fill FFFFFF, effect 3 (Tools/Artifacts/Save972Text).
// The ten layouts (44EE10) are part of the same object. The repeated setup defines them again (070, 00453CD0 writes 0C..18, 24, 28, 7C, 80 only) and
// starts a block in each (071 @1FC..25C, 00454A80: pen from 1C/20, erases the records of 68/6C) before it writes their cursors (079 @33C..470) and
// ranges (213 @4A0..628) anew. So the pen of the name (layout 9), which no later command moves, comes from the calling session as well.
internal sealed class Sys4NativeTextCaller972:IEquatable<Sys4NativeTextCaller972>
{
    internal readonly int Size,Weight,Aspect313D0,Effect55C,Spacing564,Secondary355D8,Radius568,Radius56C;internal readonly uint Fill550,Edge554;internal readonly string Face;
    internal Sys4NativeAdvLayouts.Caller972? Layouts {get;set;} // null: unknown, the layouts stay as constructed
    internal Sys4NativeTextCaller972(int size,string face,int weight,int aspect,int effect,uint fill,uint edge,int spacing,int secondary,int radius568,int radius56C)
    {
        Size=size;Face=face??throw new ArgumentNullException(nameof(face));Weight=weight;Aspect313D0=aspect;Effect55C=effect;Fill550=fill;Edge554=edge;
        Spacing564=spacing;Secondary355D8=secondary;Radius568=radius568;Radius56C=radius56C;
    }
    internal static Sys4NativeTextCaller972 Of(Sys4TextState s,Sys4NativeAdvLayouts? layouts)=>new Sys4NativeTextCaller972(s.FontSize,s.FontFace,s.FontWeight,s.NativeField313D0,s.NativeField55C,
        s.PrimaryColorBgr,s.SecondaryColorBgr,s.NativeField564,s.SecondaryFontSize,s.LayoutFirst,s.LayoutSecond){Layouts=layouts?.Capture972()};
    public bool Equals(Sys4NativeTextCaller972? o)=>o!=null&&Size==o.Size&&Weight==o.Weight&&Aspect313D0==o.Aspect313D0&&Effect55C==o.Effect55C&&Spacing564==o.Spacing564&&
        Secondary355D8==o.Secondary355D8&&Radius568==o.Radius568&&Radius56C==o.Radius56C&&Fill550==o.Fill550&&Edge554==o.Edge554&&string.Equals(Face,o.Face,StringComparison.Ordinal)&&Equals(Layouts,o.Layouts);
    public override bool Equals(object? o)=>o is Sys4NativeTextCaller972 other&&Equals(other);
    public override int GetHashCode()=>HashCode.Combine(Size,Weight,Aspect313D0,Effect55C,Fill550,Edge554,Spacing564,Face);
    private static int Authored(uint bgr)=>unchecked((int)(((bgr&0xff)<<16)|(bgr&0xff00)|((bgr>>16)&0xff))); // operand order of 76 and 77

    // A font node is reached by commands only. These are the commands of a start in their order (78, 2DB, 75, 76, 77, 1A5, 2BD, 78, 75), so that
    // the state of an ordinary caller is a node that the prepared graph already has. Kind as in the graph: 0 rebuild, 1 size, 2 face.
    private const int Steps=9;
    private (int Kind,int Size,int Weight,int Aspect) Step(int n,int size,int aspect)=>n switch
    {
        0=>(0,size,0,aspect),1=>(0,size,0,Aspect313D0),2=>(1,Size,0,Aspect313D0),3=>(0,Size,0,Aspect313D0),4=>(0,Size,0,Aspect313D0),
        5=>(2,Size,0,Aspect313D0),6=>(0,Size,Weight,Aspect313D0),7=>(0,Size,Weight,Aspect313D0),_=>(1,Size,Weight,Aspect313D0)
    };
    // The same way through a graph alone, for the preparation ahead of a load. missing prepares an edge like the font selection of the load does.
    internal int Walk(Sys4PreparedNativeFontGraph graph,Action<Sys4NativeFontTransitionKey> missing)
    {
        int at=0;var first=graph.Node(0);
        for(int n=0;n<Steps;n++)
        {
            var s=Step(n,first.Size,first.Aspect);var key=new Sys4NativeFontTransitionKey(at,s.Kind,s.Size,s.Weight,s.Aspect,s.Kind==2?Face:graph.Node(at).Face);
            if(!graph.TryNext(key,out int next)){missing(key);if(!graph.TryNext(key,out next))throw new InvalidOperationException("Caller font state has no prepared step.");}
            at=next;
        }
        return at;
    }
    // Before the callback and the repeated setup run. The session is fresh: its text object is at the constructor values of 58C10.
    internal void Apply(Sys4Vm vm,Sys4PreparedNativeFontSession fonts,Sys4NativeAdvLayouts layouts)
    {
        var text=vm.TextState;if(fonts.CurrentNode!=0||!fonts.EpochCurrent)throw new InvalidOperationException("Caller text state needs a fresh font session.");
        void Need(bool ok,string what){if(!ok)throw new NotSupportedException("Caller text state remains unprepared: "+what);}
        text.SetNativeField55C(Effect55C);Need(fonts.Rebuild(),"effect");
        text.SetNativeField313D0(Aspect313D0);Need(fonts.Rebuild(),"aspect");
        text.SetFontSize(Size);Need(fonts.SetSizeAndRebuild(Size),"size");
        text.SetColor(false,Authored(Fill550));Need(fonts.Rebuild(),"fill");
        text.SetColor(true,Authored(Edge554));Need(fonts.Rebuild(),"edge");
        Need(fonts.SelectFaceAndRebuild(Face),"face");
        text.SetFontWeightEnabled(Weight);Need(fonts.Rebuild(),"weight");
        text.SetNativeField55C(Effect55C);Need(fonts.Rebuild(),"effect");
        text.SetFontSize(Size);Need(fonts.SetSizeAndRebuild(Size),"size");
        text.SetSecondaryFontSize(Secondary355D8);Need(fonts.RebuildSecondary(Secondary355D8),"secondary size");
        text.SetNativeField564(Spacing564);text.SetLayoutPair(Radius568,Radius56C);
        if(Layouts!=null)layouts.Adopt972(Layouts);
        if(!Equals(Of(text,Layouts==null?null:layouts)))throw new InvalidOperationException("Caller text state differs after its commands.");
    }
}
internal sealed partial class Sys4NativeAdvLayouts
{
    // The words of the ten layouts and which of them have a known write. The repeated setup starts a new block in the layouts 1 to 9, so their glyphs are not carried.
    internal sealed class Caller972:IEquatable<Caller972>
    {
        internal readonly uint[][] Words;internal readonly bool[][] Known;
        internal Caller972(uint[][] words,bool[][] known){Words=words;Known=known;}
        public bool Equals(Caller972? o)
        {
            if(o==null||o.Words.Length!=Words.Length)return false;
            for(int n=0;n<Words.Length;n++)if(!Words[n].AsSpan().SequenceEqual(o.Words[n])||!Known[n].AsSpan().SequenceEqual(o.Known[n]))return false;
            return true;
        }
        public override bool Equals(object? o)=>o is Caller972 other&&Equals(other);
        public override int GetHashCode()=>Words.Length;
    }
    internal sealed partial class Layout
    {
        internal (uint[] Words,bool[] Known) Copy972()=>((uint[])words.Clone(),(bool[])known.Clone());
        internal void Adopt972(uint[] from,bool[] mask)
        {if(from.Length!=words.Length||mask.Length!=known.Length)throw new ArgumentException("Layout words of another size.");from.CopyTo(words,0);mask.CopyTo(known,0);}
    }
    internal Caller972 Capture972(){var all=Array.ConvertAll(layouts,l=>l.Copy972());return new Caller972(Array.ConvertAll(all,x=>x.Words),Array.ConvertAll(all,x=>x.Known));}
    internal void Adopt972(Caller972 caller)
    {
        if(BlockResetCount!=0||caller.Words.Length!=layouts.Length)throw new InvalidOperationException("Caller layouts need fresh layouts.");
        for(int n=0;n<layouts.Length;n++)layouts[n].Adopt972(caller.Words[n],caller.Known[n]);
    }
}
}
