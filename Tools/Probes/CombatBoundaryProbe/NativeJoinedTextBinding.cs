using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Joined explicit-fixture producer. Original strings remain internal; CPU
// comparison model owns a separate residency dictionary and pixel buffer.
internal sealed class NativeJoinedTextBinding
{
    private sealed class Profile
    {
        internal readonly Sys4PreparedNativeFontNode Node;
        internal readonly HashSet<uint> Characters=new();
        internal Sys4PreparedNativeFont? Metrics;
        internal readonly Dictionary<uint,Sys4PreparedNativeDirectGlyph> Glyphs=new();
        internal Profile(Sys4PreparedNativeFontNode node)=>Node=node;
    }
    private readonly Sys4Vm vm;private readonly Sys4NativeSurfaceGeometryRegistry sources;
    private readonly NativeReachedFontPreparation.PreparedProfile prepared;
    private readonly NativeReachedTextRecipes.Captured captured;
    private readonly Dictionary<(int Node,int Effect),Profile> profiles=new();
    private readonly Dictionary<long,int> drawNodes=new();
    private readonly Dictionary<(int,int),Sys4PreparedNativeTextEllipse> ellipses=new();
    private readonly Dictionary<(int Length,ulong Value),Sys4PreparedNativeDirectGlyph> expectedCache=new();
    private readonly Sys4PreparedNativeDirectTextState shared;
    private readonly Sys4PreparedNativeFontSession owner;
    private int fontAt,layoutAt;private readonly byte[] formatted=new byte[32],scratch=new byte[32];
    internal int DrawCount {get;private set;}internal int Checks {get;private set;}internal long ComparedBytes {get;private set;}
    internal int LayoutCount=>layoutAt;
    internal int GdiPreparationCalls {get;private set;}
    internal NativeJoinedTextBinding(string root,IReadOnlyVfs vfs,JsonElement[] events,Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedNativeSurfaceWriter writer)
    {
        this.vm=vm;this.sources=sources;captured=NativeReachedTextRecipes.Capture(root,vfs);prepared=NativeReachedFontPreparation.Prepare(events,"ＭＳ 明朝");
        var graph=prepared.Graph;var node=0;var step=0;
        foreach(var e in events){
            var boundary=e.GetProperty("boundary").GetString();var op=e.GetProperty("opcode").GetInt32();
            if(boundary=="after-font"){node=prepared.Steps[step++].Node;continue;}
            if(boundary!="after-text"||op is not (0x204 or 0x205))continue;
            var at=e.GetProperty("ExecutedInstructionCount").GetInt64();var draw=captured.Draws[at];
            Check(Hash(Encoding.UTF8.GetBytes(draw.Text))==e.GetProperty("draw").GetProperty("textSha256").GetString(),"pinned original direct text hash");
            drawNodes.Add(at,node);var key=(node,draw.NativeField55C);
            if(!profiles.TryGetValue(key,out var profile)){profile=new Profile(graph.Node(node));profiles.Add(key,profile);}
            foreach(var c in Characters(Ansi(draw)))profile.Characters.Add(c);
            profile.Characters.Add(0x20);profile.Characters.Add(0x8140);
            if(draw.NativeField55C==3&&!ellipses.ContainsKey((draw.LayoutFirst,draw.LayoutSecond)))ellipses.Add((draw.LayoutFirst,draw.LayoutSecond),Sys4PreparedNativeTextEllipse.Prepare(draw.LayoutFirst,draw.LayoutSecond,Sys4NativeWindowPrecision.Single24));
        }
        var packets=new List<Sys4PreparedNativeDirectGlyph>();var queries=new Dictionary<string,Sys4PreparedNativeDirectGlyph>();
        var metricProfiles=new Dictionary<string,Sys4PreparedNativeFont>();
        foreach(var profile in profiles.Values){
            var font=profile.Node;var raw=font.Layout.CopyRecord(0);var signature=Hash(raw)+":"+font.Size+":"+font.CatalogIndex+":"+font.CatalogPitch+":"+font.Layout.ReadIntReferenceBox();
            if(!metricProfiles.TryGetValue(signature,out var metrics)){metrics=Sys4PreparedNativeFont.Prepare(raw,new uint[]{0x20,0x8140},new[]{0});metricProfiles.Add(signature,metrics);GdiPreparationCalls+=metrics.NativeCallCount;}profile.Metrics=metrics;
            var gm=Enumerable.Range(0,20).Select(b=>font.Layout.ReadByte(336+b)).ToArray();
            foreach(var c in profile.Characters.Where(c=>!Blank(c)).Order()){
                var query=signature+":"+c;if(!queries.TryGetValue(query,out var packet)){packet=Sys4PreparedNativeDirectGlyph.Prepare(raw,font.Size,0,font.Weight,font.CatalogIndex,font.CatalogPitch,unchecked((uint)font.Layout.ReadIntReferenceBox()),0,c,5,gm);queries.Add(query,packet);packets.Add(packet);GdiPreparationCalls+=packet.NativeCallCount;}profile.Glyphs.Add(c,packet);
            }
        }
        vm.TextState.SetFontSize(24);vm.TextState.SetFontFace("ＭＳ 明朝");
        var initial=prepared.Layout;var reference=Enumerable.Range(0,20).Select(b=>initial.ReadByte(336+b)).ToArray();
        shared=new Sys4PreparedNativeDirectTextState(vm,sources,packets.ToArray(),reference,0,0);owner=new Sys4PreparedNativeFontSession(vm,sources,shared,graph);
        foreach(var entry in profiles){
            var font=entry.Value.Node;var family=font.History.FindPrimary(Sys4TextEncoding.ShiftJis.GetBytes(font.Face));
            var producer=new Sys4PreparedNativeDirectText(vm,sources,writer,shared,entry.Value.Metrics!,font.Size,0,family,1,font.Layout.ReferenceAdvance,font.Layout.ReferenceAscent,owner,entry.Key.Node,entry.Key.Effect);
            foreach(var ellipse in ellipses.Values)if(entry.Key.Effect==3)producer.PrepareEllipseProfile(ellipse);
            foreach(var draw in captured.Draws){if(drawNodes[draw.Key]==entry.Key.Node&&draw.Value.NativeField55C==entry.Key.Effect&&!draw.Value.Numeric)producer.PrepareString(draw.Value.Text);}
            owner.PrepareTextProfile(entry.Key.Node,entry.Key.Effect,producer);
        }
        owner.SealTextProfiles();
    }
    internal void AdvanceLayouts(long at)
    {while(layoutAt<captured.Layouts.Count&&captured.Layouts[layoutAt].At<=at){var l=captured.Layouts[layoutAt++];vm.TextState.SetLayoutPair(l.First,l.Second);}}
    internal void Font(int op,int[] args)
    {
        var step=prepared.Steps[fontAt++];Check(step.Op==op,"exact font callback order");bool success;
        if(op==0x1a5)success=owner.SelectFaceAndRebuild(step.Face);
        else{
            Check(args[0]==step.Value,"exact native font argument");
            if(op==0x75)vm.TextState.SetFontSize(args[0]);else if(op is 0x76 or 0x77)vm.TextState.SetColor(op==0x77,args[0]);else if(op==0x78)vm.TextState.SetNativeField55C(args[0]);else vm.TextState.SetFontWeightEnabled(args[0]);
            success=op==0x75?owner.SetSizeAndRebuild(args[0]):owner.Rebuild();
        }
        Check(success&&owner.EpochCurrent&&owner.CurrentNode==step.Node,"joined same owner native font transition");
    }
    internal void Draw(JsonElement e,int[] args,byte[] expected,int width,int height,Sys4NativeSourceRectangle bounds)
    {
        AdvanceLayouts(DrawCount);
        var at=checked(e.GetProperty("ExecutedInstructionCount").GetInt64()+1);var draw=captured.Draws[at];var op=e.GetProperty("opcode").GetInt32();var node=drawNodes[at];
        Check(owner.CurrentNode==node&&vm.TextState.NativeField55C==draw.NativeField55C&&vm.TextState.LayoutFirst==draw.LayoutFirst&&vm.TextState.LayoutSecond==draw.LayoutSecond,$"exact current node/effect/ordered layout at text at={at} node={owner.CurrentNode}/{node} effect={vm.TextState.NativeField55C}/{draw.NativeField55C} layout={vm.TextState.LayoutFirst},{vm.TextState.LayoutSecond}/{draw.LayoutFirst},{draw.LayoutSecond}");
        var profile=profiles[(node,draw.NativeField55C)];var font=profile.Node;var x=args[1];var y=args[2];byte[] ansi;
        if(op==0x204){ansi=Sys4TextEncoding.ShiftJis.GetBytes(draw.Text);Check(owner.DrawText(args[0],x,y,draw.Text),"same source/font owner text write");}
        else{
            Check(owner.FormatNumeric(args[3],args[4],unchecked((uint)args[5]),ref x,formatted,out var length)&&owner.DrawAnsi(args[0],x,y,formatted,length),"native numeric formatting and same owner glyph write");
            var modelX=args[1];var extent=(args[5]&0x10000)!=0?profile.Metrics!.GetGlyph(0x20,0).TextExtent.Width*2:profile.Metrics!.GetGlyph(0x8140,0).TextExtent.Width;
            var modelLength=Sys4NativeNumericText.Format(args[3],args[4],unchecked((uint)args[5]),extent,ref modelX,formatted,scratch);Check(modelX==x,"configured native numeric origin");ansi=formatted.AsSpan(0,modelLength).ToArray();
        }
        var baseline=unchecked(y+profile.Metrics!.Ascent);var family=font.History.FindPrimary(Sys4TextEncoding.ShiftJis.GetBytes(font.Face));
        foreach(var character in Characters(ansi)){
            if(Blank(character)){x=unchecked(x+profile.Metrics.GetGlyph(character,0).TextExtent.Width);continue;}
            var packet=profile.Glyphs[character];if(draw.NativeField55C!=0){var key=Sys4NativeDecoratedGlyphKey.Create(BitConverter.ToInt32(font.Layout.CopyRecord(0),0),font.Weight,family,(ushort)character);var identity=(key.Length,key.Value);if(expectedCache.TryGetValue(identity,out var resident))packet=resident;else expectedCache.Add(identity,packet);}
            var glyph=packet.Glyph;
            void Glyph(int px,int py,byte[] bitmap,uint color)=>Sys4NativeGlyphRaster.Draw(expected,width,height,bounds,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,px,py,5,glyph.Stride,bitmap,color);
            if(glyph.HasBitmap){
                if(draw.NativeField55C==1)Glyph(unchecked(x+draw.LayoutFirst),unchecked(baseline+draw.LayoutSecond),glyph.CopyBitmap(),vm.TextState.SecondaryColorBgr);
                if(draw.NativeField55C==3){var ellipse=ellipses[(draw.LayoutFirst,draw.LayoutSecond)];for(var n=0;n<ellipse.Count;n++){var p=ellipse.Get(n);Glyph(unchecked(x+p.X),unchecked(baseline+p.Y),glyph.CopyBitmap(),vm.TextState.SecondaryColorBgr);}}
                Glyph(x,baseline,glyph.CopyBitmap(),vm.TextState.PrimaryColorBgr);if(draw.NativeField55C==2)Glyph(x,baseline,glyph.CopyArithmeticShiftBitmap939(),vm.TextState.PrimaryColorBgr);
            }
            x=unchecked(x+(short)glyph.AdvanceX);
        }
        Check(shared.Cache.HistoricalInsertCount==expectedCache.Count&&shared.Cache.NextSlot==expectedCache.Count*2&&sources.TryReadLockedSourceB610(out var locked)&&locked==-1&&shared.Native35598==0,"native residency and B610 completion versus independent dictionary");DrawCount++;
    }
    internal void Compared(int bytes){ComparedBytes+=bytes;Checks++;}
    internal void Finish(){AdvanceLayouts(long.MaxValue);Check(fontAt==1049&&DrawCount==345&&layoutAt==captured.Layouts.Count,"complete font/direct text/layout replay");}
    private void Check(bool ok,string why){Checks++;if(!ok)throw new InvalidOperationException("Joined native text323: "+why);}
    private static bool Blank(uint c)=>c<=0x20||c==0x7f||c==0x8140;
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes));
    private static byte[] Ansi(Sys4TextDrawCommand draw)
    {if(!draw.Numeric)return Sys4TextEncoding.ShiftJis.GetBytes(draw.Text);var bytes=new byte[32];var scratch=new byte[32];var x=draw.X;var length=Sys4NativeNumericText.Format(draw.NumericValue,draw.NumericWidth,unchecked((uint)draw.NumericFlags),0,ref x,bytes,scratch);return bytes.AsSpan(0,length).ToArray();}
    private static IEnumerable<uint> Characters(byte[] ansi)
    {for(int at=0;at<ansi.Length&&ansi[at]!=0;){var c=ansi[at++];if(c<0x80||c>=0xa0&&c<=0xdf)yield return c;else{if(at==ansi.Length)throw new NotSupportedException("Incomplete native CP932 word");yield return ((uint)c<<8)|ansi[at++];}}}
}

