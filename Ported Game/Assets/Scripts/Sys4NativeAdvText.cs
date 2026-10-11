#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
// First-run message configuration (no persisted values; PP3B owns persistence).
// 00471270 registers message_MessageSpeed=5, message_ReadTextSkip=0,
// set:ReDrawTextOnKey=1 and set:AutoLineFeed=1; importer 00473780 maps
// SYS4INI AUTOLINEFEED through atoi to set:AutoLineFeed (no MessageSpeed key).
internal sealed class Sys4NativeMessageConfig
{
    internal int MessageSpeed {get;private set;}=5;
    internal int ReadTextSkip {get;}=0;
    internal int ReDrawTextOnKey {get;}=1;
    internal int AutoLineFeed {get;}
    internal int? AuthoredAutoLineFeed {get;}
    internal int MessageSpeedWriteCount {get;private set;}
    private Sys4NativeMessageConfig(int? autoLineFeed){AuthoredAutoLineFeed=autoLineFeed;AutoLineFeed=autoLineFeed??1;}
    internal static Sys4NativeMessageConfig ResolveFirstRun(byte[] sys4ini)
    {
        if(sys4ini==null)throw new ArgumentNullException(nameof(sys4ini));
        return new Sys4NativeMessageConfig(Sys4IndexReader.ReadStartupInteger(sys4ini,"AUTOLINEFEED"));
    }
    internal void WriteMessageSpeed(int value){MessageSpeed=value;MessageSpeedWriteCount++;} //0041D620 config vtable+0C.
}
// Canonical ADV text owner: 0x6E (0041C410 immediate path:45C1F0 ->45B710 ->
// D3D 462DD0/460250 ->450AC0 reveal) and 0x6F (0041C580 ->45B0A0).
// Glyph packets are prepared outside gameplay at the live font node; drawing
// never creates GDI objects. Wrap (57C==1 overflow), DBCS, aspect0/2, 548==0,
// 55C==0, line-layout mode (L.70==1), delayed reveal and ruby fail closed.
internal sealed class Sys4NativeAdvText
{
    private readonly Sys4Vm vm;
    private readonly Sys4NativeAdvLayouts layouts;
    private readonly Sys4NativeSurfaceGeometryRegistry sources;
    private readonly Sys4PreparedNativeSurfaceWriter writer;
    private readonly Sys4PreparedNativeFontSession font;
    private readonly Sys4PreparedNativeDirectTextState shared;
    private readonly Sys4NativeRecordRegistry records;
    private readonly float f38;
    private readonly Dictionary<(int Node,uint Character),int> packetIds=new Dictionary<(int,uint),int>();
    private readonly Dictionary<long,Sys4PreparedNativeTextEllipse> ellipses=new Dictionary<long,Sys4PreparedNativeTextEllipse>();
    private bool sealedPreparation;
    internal readonly Sys4NativeMessageConfig Config;
    internal int MessageSpeed14E98 {get;private set;}
    private int? field14E9C;
    internal int Field14E9C=>field14E9C??throw new NotSupportedException("Native 14E9C has no reached write");
    internal int Native558 {get;}=0; //58C10.
    private int? reveal574;
    internal int Reveal574=>reveal574??throw new NotSupportedException("Native reveal cursor 574 has no reached write");
    internal int ShowCount {get;private set;}
    internal int LineEndCount {get;private set;}
    internal int RevealedRecords {get;private set;}
    internal int SameNodeRebuilds {get;private set;}
    internal int PreparedPacketCount=>packetIds.Count;
    internal Sys4NativeAdvText(Sys4Vm vm,Sys4NativeAdvLayouts layouts,Sys4PreparedNativeSurfaceWriter writer,Sys4PreparedNativeFontSession font,
        Sys4NativeRecordRegistry records,Sys4NativeMessageConfig config,Sys4NativeWindowGeometry window)
    {
        this.vm=vm??throw new ArgumentNullException(nameof(vm));this.layouts=layouts??throw new ArgumentNullException(nameof(layouts));sources=layouts.Sources;
        this.writer=writer??throw new ArgumentNullException(nameof(writer));this.font=font??throw new ArgumentNullException(nameof(font));
        this.records=records??throw new ArgumentNullException(nameof(records));Config=config??throw new ArgumentNullException(nameof(config));
        if(!sources.SourceSetupAllowed||!font.IsOwnedBy(vm,sources)||!ReferenceEquals(records.Surfaces,sources))
            throw new ArgumentException("ADV text requires one inactive same VM/source/font/record owner.");
        shared=font.Shared;
        if(font.Graph.ScaleX!=1f||font.Graph.ScaleY!=1f)throw new NotSupportedException("Native ADV text requires unit graph scale355E0/355E4.");
        //460250 [40C].488 ? 1 : 4E0.
        f38=window.Flag488!=0?1f:window.Factor4E0;
        MessageSpeed14E98=config.MessageSpeed; //00415EF3 reads message_MessageSpeed at startup.
    }
    internal bool IsOwnedBy(Sys4Vm owner,Sys4NativeAdvLayouts table)=>ReferenceEquals(owner,vm)&&ReferenceEquals(table,layouts);
    private static long EllipseKey(int x,int y)=>((long)(uint)x<<32)|(uint)y;
    internal void PrepareEllipse(Sys4PreparedNativeTextEllipse profile)
    {
        if(sealedPreparation||!sources.SourceSetupAllowed||profile==null)throw new InvalidOperationException("Inactive ADV ellipse preparation required.");
        ellipses[EllipseKey(profile.RadiusX,profile.RadiusY)]=profile;
    }
    // Prepares 51B70(4D0 copy, -35590) glyph packets for every single-byte nonblank
    // character of text at the given prepared font node.
    internal void PrepareText(int nodeId,string text)
    {
        if(sealedPreparation||!sources.SourceSetupAllowed)throw new InvalidOperationException("Inactive ADV text preparation required.");
        var node=font.PreparedNode(nodeId);var bytes=Sys4TextEncoding.ShiftJis.GetBytes(text);
        if(node.Aspect!=1)throw new NotSupportedException("Native ADV aspect0/2 glyph preparation remains unrecovered.");
        var primary=node.Layout.CopyRecord(0);var weight=BitConverter.ToInt32(primary,16);
        var reference=new byte[20];for(var b=0;b<20;b++)reference[b]=node.Layout.ReadByte(336+b);
        for(var at=0;at<bytes.Length&&bytes[at]!=0;at++)
        {
            var ch=bytes[at];
            if(Lead(ch))throw new NotSupportedException("Native ADV double-byte glyph ownership (44C ascent/45C560) remains unrecovered.");
            if(ch==0x20||packetIds.ContainsKey((nodeId,ch)))continue;
            if(ch<0x20||ch==0x7f)throw new NotSupportedException("Native ADV control glyph policy remains unrecovered.");
            var packet=Sys4PreparedNativeDirectGlyph.Prepare(primary,-node.Layout.Field(2),node.Size,node.Aspect,weight,node.CatalogIndex,node.CatalogPitch,
                unchecked((uint)node.Layout.ReadIntReferenceBox()),0,ch,shared.Format,reference);
            if(!packet.Calibrated||packet.WritesCurrentReference||!packet.Glyph.HasBitmap)
                throw new NotSupportedException("Native ADV glyph outside calibrated aspect1 bitmap domain.");
            packetIds.Add((nodeId,ch),shared.AddPreparedPacket(packet));
        }
    }
    internal void Seal()=>sealedPreparation=true;
    private static bool Lead(byte b)=>b>=0x80&&!(b>=0xa0&&b<=0xdf);
    internal void SetMessageSpeed(int value)=>MessageSpeed14E98=value;
    internal void SetField14E9C(int value)=>field14E9C=value; //0041D390.
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static int Ftol(double value)=>checked((int)Math.Truncate(value));
    private int EffectiveEffect=>vm.TextState.NativeField55C;
    private int Native548=>shared.Format==1?0:1; //SelectFormat(548,35584): format1 iff548==0.
    // 45C1F0: 35598=1;45B710;35598=0;repeat 450AC0 until nonzero.
    internal void ShowImmediate(int slot,string text,uint flags5939C)
    {
        if(!sealedPreparation)throw new InvalidOperationException("Sealed ADV text preparation required.");
        shared.Native35598=1;Draw(slot,text,flags5939C);shared.Native35598=0;
        while(Reveal(slot)==0){}
        ShowCount++;
    }
    private int Draw(int slot,string text,uint flags)
    {
        var bytes=Sys4TextEncoding.ShiftJis.GetBytes(text);var length=Array.IndexOf(bytes,(byte)0);if(length<0)length=bytes.Length;
        if(length==0)return 0;
        if(slot==0)slot=layouts.CurrentSlot;var layout=layouts.Require(slot);
        if(layout.Word(0x70)==1)throw new NotSupportedException("Native ADV line-layout mode 45B200 remains unrecovered.");
        if(layout.GlyphCount==0)throw new NotSupportedException("Native ADV empty glyph vector has no recovered policy.");
        var node=font.Current;var nodeId=font.CurrentNode;var text55C=EffectiveEffect;var aspect=vm.TextState.NativeField313D0;
        if(!font.IsCurrentNode(nodeId)||aspect!=node.Aspect||aspect!=1)throw new NotSupportedException("Native ADV text requires current prepared aspect1 font node.");
        if(Native548==0||text55C is < 1 or > 3)throw new NotSupportedException("Native ADV 44F180/45EB30 glyph producers remain unrecovered.");
        var size=vm.TextState.FontSize;var primary=node.Layout.CopyRecord(0);var height=BitConverter.ToInt32(primary,0);var weight=BitConverter.ToInt32(primary,16);
        //460250 cache key height byte: (byte)trunc(313D4*(488?1:4E4)) when35598&&B61C==0, else (byte)-4D0. Require both agree.
        if((byte)Ftol(size*(double)f38)!=(byte)unchecked(-height))throw new NotSupportedException("Native ADV cache-key height branches disagree.");
        var ansiFace=Sys4TextEncoding.ShiftJis.GetBytes(node.Face);var family=node.History.FindPrimary(ansiFace);
        Sys4PreparedNativeTextEllipse? ellipse=null;
        if(text55C==3&&!ellipses.TryGetValue(EllipseKey(vm.TextState.LayoutFirst,vm.TextState.LayoutSecond),out ellipse))throw new NotSupportedException("Native ADV ellipse remains unprepared.");
        var advance=(short)node.Layout.ReferenceAdvance/2; //(short)313E8/(3-nb), nb=1.
        var cellY=(short)node.Layout.ReferenceCellIncY;
        var lineBottom=unchecked(size+(text55C!=0?vm.TextState.LayoutSecond:0));
        //Preflight before any mutation: packets, wrap/overflow flags (4647D0).
        {
            var last=layout.Glyph(layout.GlyphCount-1);var x=last[1];var y=last[2];
            var right=unchecked((int)layout.Word(0x24));var bottom=unchecked((int)layout.Word(0x28));
            for(var at=0;at<length;at++)
            {
                var ch=bytes[at];if(Lead(ch))throw new NotSupportedException("Native ADV double-byte text remains unrecovered.");
                if(ch!=0x20&&!packetIds.ContainsKey((nodeId,ch)))throw new NotSupportedException("Native ADV glyph packet unprepared.");
                var f=(right<unchecked(x+advance)?1:0)|((bottom<unchecked(y+cellY)?1:0)<<1);
                if((f&1)==0){if((f&2)!=0)throw new NotSupportedException("Native ADV vertical overflow error 407AB0 policy remains unrecovered.");}
                else if(Config.AutoLineFeed==1)throw new NotSupportedException("Native ADV auto line-feed wrap path remains unrecovered.");
                x=unchecked(x+advance);
            }
        }
        shared.Native3147C=0;shared.Native35598=1;
        layout.Snapshot(vm.TextState.FontFace,size,text55C,vm.TextState.PrimaryColorBgr,unchecked((uint)Native558),vm.TextState.SecondaryColorBgr,vm.TextState.FontWeight,vm.TextState.LayoutFirst,vm.TextState.LayoutSecond);
        var n=layout.GlyphCount-1;var startX=layout.GlyphWord(n,1);var startY=layout.GlyphWord(n,2);
        reveal574=n;layout.Set(0x84,n);
        for(var at=0;at<length;at++)
        {
            var ch=bytes[at];var pen=layout.Glyph(layout.GlyphCount-1);var saveX=pen[1];var saveY=pen[2];
            pen[3]=unchecked(saveX+advance);pen[4]=unchecked(saveY+lineBottom);
            Sys4PreparedNativeDirectGlyph? packet=null;var ascent=0;
            if(ch!=0x20){packet=shared.Packet(packetIds[(nodeId,ch)]);ascent=packet.Ascent;}
            var gx=Ftol((double)(font.Graph.ScaleX*(float)saveX)+0.5);var gy=Ftol((double)(font.Graph.ScaleY*(float)saveY)+0.5);
            if(packet!=null)
            {
                var referenceY=BitConverter.ToInt32(new[]{shared.ReferenceByte(12),shared.ReferenceByte(13),shared.ReferenceByte(14),shared.ReferenceByte(15)},0);
                var a=Ftol(ascent-((double)(node.Layout.ReferenceAscent*font.Graph.ScaleY)+0.5));
                var bb=Ftol((double)((float)(ascent-referenceY)-font.Graph.ScaleY));
                gy=unchecked(gy-(a!=0&&a<bb?bb:a));
            }
            Glyph(unchecked(slot+20),gx,gy,ascent,ch,packet,height,weight,family,node,text55C,ellipse);
            if(!font.RebuildSameNode())throw new NotSupportedException("Native ADV per-glyph 52320 rebuild requires a proven self edge.");
            SameNodeRebuilds++;
            pen=layout.Glyph(layout.GlyphCount-1);pen[1]=saveX;pen[2]=saveY;pen[4]=unchecked(saveY+lineBottom);
            layout.PushGlyph(0,unchecked(saveX+advance),saveY,0,0);
        }
        if(shared.Native3147C!=0){if(!font.RebuildSameNode())throw new NotSupportedException("Native ADV 3147C rebuild requires a proven self edge.");SameNodeRebuilds++;shared.Native3147C=0;}
        var close=layout.GlyphCount-2;var rectRight=layout.GlyphWord(close,3);var rectBottom=layout.GlyphWord(close,4);
        if(unchecked((int)flags)>=0)
            layouts.AddTextHistory(slot,flags,startX,startY,rectRight,rectBottom,size,text55C,vm.TextState.PrimaryColorBgr,vm.TextState.SecondaryColorBgr,unchecked((uint)Native558),text);
        layout.AddRetained(flags,startX,startY,rectRight,rectBottom,size,text55C,text,vm.TextState.PrimaryColorBgr,unchecked((uint)Native558),vm.TextState.SecondaryColorBgr,vm.TextState.FontFace,vm.TextState.FontWeight,vm.TextState.LayoutFirst,vm.TextState.LayoutSecond);
        shared.Native35598=0;
        return 1;
    }
    // 462DD0 ->460250 for one character at35598=1;31478=0.
    private void Glyph(int source,int x,int y,int ascent,byte ch,Sys4PreparedNativeDirectGlyph? prepared,int height,int weight,int family,
        Sys4PreparedNativeFontNode node,int effect,Sys4PreparedNativeTextEllipse? ellipse)
    {
        if(!sources.TryReadTextSource(source,out var geometry)||geometry==null)throw new NotSupportedException("Native ADV glyph source absent.");
        writer.RequireTextBinding(source,geometry);
        if(geometry.Width==0||geometry.Height==0)return; //47BA80 zero size.
        if(!sources.BeginTextureWriteForCommand(source,out _))throw new NotSupportedException("Native ADV glyph lock failure policy remains unrecovered.");
        try
        {
            y=unchecked(y+ascent);
            if(ch==0x20)return; //Advance only;the per-call pen is discarded by45B710.
            var key=Sys4NativeDecoratedGlyphKey.Create(height,weight,family,ch);Sys4PreparedNativeDirectGlyph packet;
            if(!shared.Cache.TryFind(key,out _,out var resident))
            {shared.Cache.BeginMiss();packet=prepared!;shared.ApplyCalibration(packet);shared.Cache.CompleteMiss(key,packetIds[(font.CurrentNode,ch)]);}
            else packet=shared.Packet(resident);
            var glyph=packet.Glyph;var esi=x;
            if(node.CatalogIndex>=0&&(node.CatalogPitch&1)==0)
            {
                //313D0==1 and ch<=FF: 45C560 returns-1, so the cell-width centring applies.
                var cell=Ftol((double)(vm.TextState.FontSize/4.0f)*f38+0.5);
                esi=unchecked(cell-Ftol((uint)glyph.Width*0.5+0.5)-glyph.OriginX+x);
            }
            if(!glyph.HasBitmap)throw new NotSupportedException("Native zero-bitmap cache allocation policy remains unrecovered.");
            var bounds=geometry.Bounds;
            if(effect==1)writer.DrawGlyph(source,geometry,new Sys4NativeGlyphPacket(shared.Format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,unchecked(esi+vm.TextState.LayoutFirst),unchecked(y+vm.TextState.LayoutSecond),bounds),glyph.Bitmap,vm.TextState.SecondaryColorBgr);
            if(effect==3)for(var n=0;n<ellipse!.Count;n++){var point=ellipse.Get(n);writer.DrawGlyph(source,geometry,new Sys4NativeGlyphPacket(shared.Format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,unchecked(esi+point.X),unchecked(y+point.Y),bounds),glyph.Bitmap,vm.TextState.SecondaryColorBgr);}
            writer.DrawGlyph(source,geometry,new Sys4NativeGlyphPacket(shared.Format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,esi,y,bounds),glyph.Bitmap,vm.TextState.PrimaryColorBgr);
            if(effect==2)writer.DrawGlyph(source,geometry,new Sys4NativeGlyphPacket(shared.Format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,esi,y,bounds),glyph.ArithmeticShiftBitmap,vm.TextState.PrimaryColorBgr);
        }
        finally{if(!sources.EndTextureWriteForCommand(source))throw new InvalidOperationException("Native ADV glyph texture unlock failed.");}
    }
    // 450AC0 D3D draw-mode1 reveal; returns 1 when complete.
    internal int Reveal(int slot)
    {
        if(slot==0)slot=layouts.CurrentSlot;var layout=layouts.Require(slot);
        if(layout.Word(0x70)==1)throw new NotSupportedException("Native ADV line-layout reveal 450760 remains unrecovered.");
        var index=unchecked((int)layout.Word(0x84));reveal574=index;
        if(index>=layout.GlyphCount-1)return 1;
        if(index>=unchecked((int)layout.Word(0x6c)))return 1;
        var aspect=vm.TextState.NativeField313D0;var effect=EffectiveEffect;
        while(true)
        {
            var r=layout.Glyph(index);
            var left=Ftol((double)((float)r[1]*font.Graph.ScaleX)+0.5);var right=Ftol((double)((float)r[3]*font.Graph.ScaleX)+0.5);
            var top=Ftol((double)((float)r[2]*font.Graph.ScaleY)+0.5);var bottom=Ftol((double)((float)r[4]*font.Graph.ScaleY)+0.5);
            if(aspect==0&&r[0]==0)throw new NotSupportedException("Native ADV aspect0 reveal adjustments remain unrecovered.");
            var fx=(float)unchecked((int)layout.Word(0xc)+r[1]);var fy=(float)unchecked((int)layout.Word(0x10)+r[2]);
            if(r[0]==0)
            {
                if(effect>0)
                {
                    bottom=unchecked(bottom+vm.TextState.LayoutSecond);
                    if(effect==3&&Native548==0)throw new NotSupportedException("Native ADV 548==0 ellipse reveal offset remains unrecovered.");
                }
            }
            else throw new NotSupportedException("Native ADV flagged reveal record (355E8) remains unrecovered.");
            records.EnsureForCommand(unchecked((int)layout.Word(0x68)+index)).SetDraw(unchecked(slot+20),left,top,right,bottom,fx,fy,0f);
            RevealedRecords++;
            var flagOld=layout.GlyphWord(index,0);index++;reveal574=index;layout.Set(0x84,index);
            var done=index>=layout.GlyphCount-1;
            if(flagOld!=1||done)return done?1:0;
        }
    }
    // 45B0A0: pen to deferred X, next line;452EF0 snapshot; optional history (flags|8).
    internal void EndLine(int slot,uint flags5939C)
    {
        if(slot==0)slot=layouts.CurrentSlot;var layout=layouts.Require(slot);
        if(layout.Word(0x70)==1)throw new NotSupportedException("Native ADV line-layout end 459670 remains unrecovered.");
        if(layout.GlyphCount==0)throw new NotSupportedException("Native ADV empty glyph vector has no recovered policy.");
        var aspect=vm.TextState.NativeField313D0;int lineHeight;
        if(aspect==0)lineHeight=-BitConverter.ToInt32(font.Current.Layout.CopyRecord(0),0);else lineHeight=vm.TextState.FontSize;
        lineHeight=unchecked(vm.TextState.NativeField564+lineHeight);
        var pen=layout.Glyph(layout.GlyphCount-1);pen[1]=unchecked((int)layout.Word(0x1c));pen[2]=unchecked(pen[2]+lineHeight);
        layout.Snapshot(vm.TextState.FontFace,vm.TextState.FontSize,vm.TextState.NativeField55C,vm.TextState.PrimaryColorBgr,unchecked((uint)Native558),vm.TextState.SecondaryColorBgr,vm.TextState.FontWeight,vm.TextState.LayoutFirst,vm.TextState.LayoutSecond);
        if(unchecked((int)flags5939C)>=0)
            layouts.AddTextHistory(slot,flags5939C|8,0,0,0,0,0,vm.TextState.NativeField55C,vm.TextState.PrimaryColorBgr,vm.TextState.SecondaryColorBgr,unchecked((uint)Native558),"");
        LineEndCount++;
    }
}
public sealed partial class Sys4Vm
{
    private Sys4NativeAdvText? nativeAdvText;
    internal Sys4NativeAdvText? NativeAdvText=>nativeAdvText;
    internal void AttachNativeAdvText(Sys4NativeAdvText owner)
    {
        if(nativeAdvText!=null||owner==null||nativeAdvLayouts==null||!owner.IsOwnedBy(this,nativeAdvLayouts))
            throw new InvalidOperationException("Native ADV text requires one same-VM layout owner.");
        nativeAdvText=owner;
    }
    private bool TryNativeAdvTextInstruction(Sys4Script script,Sys4Instruction instruction,out string? error)
    {
        error=null;var owner=nativeAdvText!;
        switch(instruction.Opcode)
        {
            case 0x7f:
            {
                //00427E80: progress3, write 14E98 into operand1.
                if(instruction.ArgumentCount!=1){error="Native message-speed read operand count differs";return false;}
                EntryControlState.SetProgress(3);
                return TryWrite(instruction.Argument(0),owner.MessageSpeed14E98,ref error);
            }
            case 0x1b5:
            {
                //0041D620: progress3, 14E98=op1, then op1 re-read into message_MessageSpeed.
                if(instruction.ArgumentCount!=1){error="Native message-speed write operand count differs";return false;}
                EntryControlState.SetProgress(3);
                var value=Read(instruction.Argument(0),out error);if(error!=null)return false;owner.SetMessageSpeed(value);
                value=Read(instruction.Argument(0),out error);if(error!=null)return false;owner.Config.WriteMessageSpeed(value);return true;
            }
            case 0x8b:
            {
                //0041D390: progress3, VM14E9C=op1 (not text line spacing564).
                if(instruction.ArgumentCount!=1){error="Native 14E9C operand count differs";return false;}
                EntryControlState.SetProgress(3);
                var value=Read(instruction.Argument(0),out error);if(error!=null)return false;owner.SetField14E9C(value);return true;
            }
            case 0x6e:
            {
                if(instruction.ArgumentCount!=2){error="Native show-text operand count differs";return false;}
                EntryControlState.SetProgress(5);
                if(owner.Config.ReadTextSkip!=0){error="Native ReadTextSkip show-text branch (0046E410/0046EBA0) remains unrecovered";return false;}
                if(TextState.NativeField7207C!=0)TextState.SetNativeField7207C(0);
                if(owner.MessageSpeed14E98!=0){error="Native timed show-text reveal (45B710/44C8C0, A5198) remains unrecovered";return false;}
                var flags=TbState;
                var first=Read(instruction.Argument(0),out error);if(error!=null)return false;TextState.NativeField71F2C=first;
                var text=ReadString(script,instruction.Argument(1),out error);if(error!=null)return false;
                var slot=Read(instruction.Argument(0),out error);if(error!=null)return false;
                owner.ShowImmediate(slot,text,flags);return true;
            }
            case 0x6f:
            {
                if(instruction.ArgumentCount!=1){error="Native end-text-line operand count differs";return false;}
                EntryControlState.SetProgress(3);
                var slot=Read(instruction.Argument(0),out error);if(error!=null)return false;
                owner.EndLine(slot,TbState);return true;
            }
        }
        return false;
    }
}
}
