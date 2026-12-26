#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeAdvText
{
    // What 0045B710 reads of the font state for each unit of a line. A wrap takes one size step 004163D0(313D4) @0045BC40, which may lead to
    // another prepared state: 004163D0 calculates 4D0/4D4 anew (00452080) before 00452320 measures with them. So may the rebuild 00452320 itself
    // @0045BF6A behind each half-width unit. The states follow one another; nothing leads back.
    private readonly struct LineFont971
    {
        internal readonly int Id,Height,Weight,Family,CellY;internal readonly Sys4PreparedNativeFontNode Node;private readonly short whole;
        internal LineFont971(int id,Sys4PreparedNativeFontNode node)
        {
            Id=id;Node=node;var primary=node.Layout.CopyRecord(0);Height=BitConverter.ToInt32(primary,0);Weight=BitConverter.ToInt32(primary,16);
            Family=node.History.FindPrimary(Sys4TextEncoding.ShiftJis.GetBytes(node.Face));CellY=(short)node.Layout.ReferenceCellIncY;whole=(short)node.Layout.ReferenceAdvance;
        }
        internal int Advance(int unitBytes)=>whole/(3-unitBytes); //(short)313E8/(3-nb), toward zero.
    }
    private LineFont971 LineFont(int id,int size)
    {
        var line=new LineFont971(id,font.PreparedNode(id));
        //460250 cache key height byte: (byte)trunc(313D4*(488?1:4E4)) when35598&&B61C==0, else (byte)-4D0. Require both agree.
        if((byte)Ftol(size*(double)f38)!=(byte)unchecked(-line.Height))throw new NotSupportedException("Native ADV cache-key height branches disagree.");
        return line;
    }
    // The state behind one step, before the draw changes anything, with the glyphs of the text from there on: a line is prepared for the state it
    // begins with. A missing state is prepared outside the glyph answers, which hold a font scope of their own. A step that cannot be prepared is
    // refused here, a glyph that cannot by the checks of the draw at its unit.
    private LineFont971 FontAfter(LineFont971 line,int kind,int size,byte[] bytes,int from,int length,GlyphAnswers964 asked)
    {
        if(!font.Graph.TryNext(new Sys4NativeFontTransitionKey(line.Id,kind,size,vm.TextState.FontWeight,vm.TextState.NativeField313D0,vm.TextState.FontFace),out var next)){asked.Dispose();next=NextFont970(line.Id,kind,size);}
        if(next==line.Id)return line;
        var behind=LineFont(next,size);PrepareRest(next,bytes,from,length,asked);return behind;
    }
    private void PrepareRest(int id,byte[] bytes,int from,int length,GlyphAnswers964 asked)
    {
        var missing=false;for(var at=from;at<length&&!missing;at++){var ch=Unit(bytes,length,ref at,out _);missing=!DrawsNothing970(ch)&&!packetIds.ContainsKey((id,ch));}
        if(!missing)return;
        asked.Dispose();ReopenAtLoadBoundary();
        try{PrepareText(id,Sys4TextEncoding.ShiftJis.GetString(bytes,from,length-from));}catch(NotSupportedException){}
        finally{Seal();}
    }
    internal int FontStepsBehindUnits971 {get;private set;}
    // 0045BF6A and 0045749F: 00452320 behind every half-width unit, to the state that the plan has for it.
    private LineFont971 RebuildBehindUnit(LineFont971 line,Queue<LineFont971> steps)
    {
        if(font.RebuildSameNode()){SameNodeRebuilds++;return line;}
        var next=steps.Dequeue();if(!font.RebuildToNode971(next.Id))throw new InvalidOperationException("Native ADV per-glyph 52320 rebuild diverged from its preflight.");
        FontStepsBehindUnits971++;return next;
    }
}
}
