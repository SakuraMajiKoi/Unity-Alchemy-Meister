#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
// First-run message configuration (no persisted values; PP3B owns persistence).
// 00471270 registers the engine defaults: message_MessageSpeed=5, message_ReadTextSkip=0, set:ReDrawTextOnKey=1,
// set:AutoLineFeed=1, set:WheelKeyUp=3, set:WheelKeyDown=1. Importer 00473780 then maps keys of SYS4INI through atoi:
// AUTOLINEFEED, REDRAWTEXTONKEY @00473F70-00473F91, WHEELKEYUP @004743F9-00474420, WHEELKEYDOWN @00474448-00474469
// (the two wheel values also go to message:WheelKey*OnTW). There is no MessageSpeed key. This game: 0, 8 and 9.
// message:RubyShiftMode=0; RUBYSHIFTMODE @00474695-004746BA, this game: 1.
internal sealed partial class Sys4NativeMessageConfig
{
    internal int MessageSpeed {get;private set;}=5;
    internal int ReDrawTextOnKey {get;}
    internal int AutoLineFeed {get;}
    internal int? AuthoredAutoLineFeed {get;}
    internal int MessageSpeedWriteCount {get;private set;}
    // 00471270 registers message:AdvanceMesOnWheel=0 (EBX zero); SYS4INI has no key for it.
    internal int AdvanceMesOnWheel {get;}=0;
    internal int WheelKeyDown {get;} //key 00575404.
    internal int WheelKeyUp {get;} //key 00575EF4.
    internal int RubyShiftMode {get;} //key 005764AC.
    internal int CancelMesSkipOnClick {get;}
    internal int ControlDisibleCursor {get;}
    private Sys4NativeMessageConfig(int? autoLineFeed,int? cancelMesSkipOnClick,int? controlDisibleCursor,int? reDrawTextOnKey,int? wheelKeyUp,int? wheelKeyDown,int? rubyShiftMode)
    {
        AuthoredAutoLineFeed=autoLineFeed;AutoLineFeed=autoLineFeed??1;
        //00471270 registers both set keys0. Importer00473EE5/00473F11
        //passes atoi values to42DD80, keys575EBC/575F04 respectively.
        CancelMesSkipOnClick=cancelMesSkipOnClick??0;ControlDisibleCursor=controlDisibleCursor??0;
        ReDrawTextOnKey=reDrawTextOnKey??1;WheelKeyUp=wheelKeyUp??3;WheelKeyDown=wheelKeyDown??1;RubyShiftMode=rubyShiftMode??0;
    }
    internal static Sys4NativeMessageConfig ResolveFirstRun(byte[] sys4ini)
    {
        if(sys4ini==null)throw new ArgumentNullException(nameof(sys4ini));
        var blob=Sys4IndexReader.ReadStartupBlob(sys4ini);int? Read(string key)=>Sys4IndexReader.ReadStartupIntegerBlob(blob,key);
        return new Sys4NativeMessageConfig(Read("AUTOLINEFEED"),Read("CANCELMESSKIPONCLICK"),Read("CONTROLDISIBLECURSOR"),
            Read("REDRAWTEXTONKEY"),Read("WHEELKEYUP"),Read("WHEELKEYDOWN"),Read("RUBYSHIFTMODE"));
    }
    internal void WriteMessageSpeed(int value){MessageSpeed=value;MessageSpeedWriteCount++;} //0041D620 config vtable+0C.
}
// Canonical ADV text owner: 0x6E (0041C410 immediate path:45C1F0 ->45B710 ->
// D3D 462DD0/460250 ->450AC0 reveal) and 0x6F (0041C580 ->45B0A0).
// Glyph packets are prepared outside gameplay at the live font node; drawing
// never creates GDI objects. Wrap (57C==1 overflow), aspect0/2, 548==0, 55C==0,
// line-layout mode (L.70==1), DBCS openers (45C560==1/313D8) and nonblank/DBCS ruby glyphs fail closed.
// DBCS (45B710 nb=2): SelectObject(44C) instead of51B70, full313E8 advance, no52320 rebuild;460250 GGO on 44C.
// 0x196 (0041D3C0) ruby: 45B710 tail 4590D0 over the base records with the secondary font448.
internal sealed partial class Sys4NativeAdvText
{
    private readonly Sys4Vm vm;
    private readonly Sys4NativeAdvLayouts layouts;
    private readonly Sys4NativeSurfaceGeometryRegistry sources;
    private readonly Sys4PreparedNativeSurfaceWriter writer;
    private readonly Sys4PreparedNativeFontSession font;
    private readonly Sys4PreparedNativeDirectTextState shared;
    private readonly Sys4NativeRecordRegistry records;
    private readonly float f38;
    private readonly Sys4PreparedPacketIds953 packetIds=new Sys4PreparedPacketIds953();
    //45C560 tables:004588D0 strcpy_s 0x80 from age.exe VA57D1A0 into T+31484 (index0) and VA57D184 into T+31504 (index1);
    //raw 00556970 substring search of the {lead,trail} key. Index0 lists closing punctuation, index1 opening brackets.
    private static readonly byte[][] CentringTables={
        new byte[]{0x81,0x76,0x01,0x20,0x81,0x78,0x01,0x81,0x6A,0x01,0x81,0x6E,0x01,0x81,0x6C,0x01,0x81,0x72,0x01,0x81,0x74,0x01,0x81,0x7A,0x01,0x81,0x70,0x01,0x81,0x41,0x01,0x81,0x42,0x01,0x81,0x43,0x01,0x81,0x44,0x01},
        new byte[]{0x81,0x75,0x01,0x81,0x77,0x01,0x81,0x69,0x01,0x81,0x6D,0x01,0x81,0x6B,0x01,0x81,0x71,0x01,0x81,0x73,0x01,0x81,0x79,0x01,0x81,0x6F}};
    //0045C560: codes <0x100 return -1;else the first table containing {lead,trail} as raw bytes,or -1.
    internal static int CentringClass(ushort code)
    {
        if(code<0x100)return -1;
        var lead=(byte)(code>>8);var trail=(byte)code;
        if(trail==0)throw new NotSupportedException("Native 45C560 one-byte strchr key (trail0) is outside the reached domain.");
        for(var t=0;t<2;t++){var table=CentringTables[t];for(var k=0;k+1<table.Length;k++)if(table[k]==lead&&table[k+1]==trail)return t;}
        return -1;
    }
    private readonly Dictionary<long,Sys4PreparedNativeTextEllipse> ellipses=new Dictionary<long,Sys4PreparedNativeTextEllipse>();
    private bool sealedPreparation;
    internal readonly Sys4NativeMessageConfig Config;
    internal int MessageSpeed14E98 {get;private set;}
    internal int Native558 {get;}=0; //58C10.
    private int? reveal574;
    internal int Reveal574=>reveal574??throw new NotSupportedException("Native reveal cursor 574 has no reached write");
    internal int ShowCount {get;private set;}
    internal int TimedShowCount {get;private set;}
    internal int RevealAllCount {get;private set;}
    // 6390C timer object armed by 0044C8C0(14E98) and queried by 0044C9C0.
    internal Sys4NativeDeadlineTimer RevealTimer {get;}=new Sys4NativeDeadlineTimer();
    internal int Native59394 {get;private set;} //00413E50 zero;004070A0 click completion sets1;0041C780 clears.
    internal int Device9D738 {get;}
    internal int LineEndCount {get;private set;}
    internal int RevealedRecords {get;private set;}
    internal int SameNodeRebuilds {get;private set;}
    internal int PreparedPacketCount=>packetIds.Count;
    //4590D0 inputs prepared cold: GetTextExtentPoint32A on font448 (secondary LOGFONT50C) per single-byte reading character.
    private readonly Dictionary<ushort,(int Cx,int Cy)> rubyExtents=new Dictionary<ushort,(int,int)>();
    private byte[]? rubyFont448;
    // 662: whole-reading 448 extents (key: reading bytes as Latin-1), font355C8 record, its nonblank GGO glyphs and tmAscent.
    private readonly Dictionary<string,(int Cx,int Cy)> rubyStrings=new Dictionary<string,(int,int)>();
    private byte[]? rubyFont355C8;private int rubyAscent355C8;
    private readonly Dictionary<ushort,Sys4PreparedNativeFont.Glyph> rubyGlyphs=new Dictionary<ushort,Sys4PreparedNativeFont.Glyph>();
    private static string RubyKey(byte[] reading,int length){var c=new char[length];for(var at=0;at<length;at++)c[at]=(char)reading[at];return new string(c);}
    internal int PreparedRubyExtents=>rubyExtents.Count;
    internal int RubyCalls {get;private set;}
    internal int EmptyReadings966 {get;private set;}
    internal int RubyGlyphs {get;private set;}
    internal int RubyBlankLocks {get;private set;}
    internal int LastRubyB0 {get;private set;}
    internal int LastRubyBc {get;private set;}
    // Font+355E8 is engine+49F20 (font object at engine+14938). Constructor 588D0 @00458A70 clears it, then startup 00415A20
    // stores message:RubyShiftMode there @00415C12-00415C1D. Every native reader (4506BF, 450CBF, 45600B, 456256, 456C7B, 456D2A,
    // 45773E, 45925B, 4593F5, 45A284, 45A453) only skips a shift when it is not 0; none has code of its own for that case.
    private int Native355E8=>Config.RubyShiftMode;
    internal Sys4NativeAdvText(Sys4Vm vm,Sys4NativeAdvLayouts layouts,Sys4PreparedNativeSurfaceWriter writer,Sys4PreparedNativeFontSession font,
        Sys4NativeRecordRegistry records,Sys4NativeMessageConfig config,Sys4NativeWindowGeometry window,int device9D738)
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
        Device9D738=device9D738;
    }
    internal bool IsOwnedBy(Sys4Vm owner,Sys4NativeAdvLayouts table)=>ReferenceEquals(owner,vm)&&ReferenceEquals(table,layouts);
    private static long EllipseKey(int x,int y)=>((long)(uint)x<<32)|(uint)y;
    internal void PrepareEllipse(Sys4PreparedNativeTextEllipse profile)
    {
        if(sealedPreparation||!sources.SourceSetupAllowed||profile==null)throw new InvalidOperationException("Inactive ADV ellipse preparation required.");
        ellipses[EllipseKey(profile.RadiusX,profile.RadiusY)]=profile;
    }
    // One text is prepared for every node in turn: keep its last encoding (read only).
    private string? encodedText953;private byte[] encodedBytes953=Array.Empty<byte>();
    private byte[] Encode953(string text)
    {
        if(text!=null&&ReferenceEquals(text,encodedText953))return encodedBytes953;
        encodedBytes953=Sys4TextEncoding.ShiftJis.GetBytes(text!);encodedText953=text;return encodedBytes953;
    }
    // Prepares 51B70(4D0 copy, -35590) glyph packets for every single-byte nonblank
    // character of text at the given prepared font node.
    internal void PrepareText(int nodeId,string text)
    {
        if(sealedPreparation||!sources.SourceSetupAllowed)throw new InvalidOperationException("Inactive ADV text preparation required.");
        var node=font.PreparedNode(nodeId);var cached=glyphBatch935?.Encode(text);var bytes=cached==null?Encode953(text):cached.Bytes;
        if(node.Aspect!=1)throw new NotSupportedException("Native ADV aspect0/2 glyph preparation remains unrecovered.");
        if(glyphBatch935!=null&&!DiagnosticOriginalTextScan940){PrepareBatchText940(nodeId,node,cached!);return;}
        GlyphInputs935? inputs=null; // Raw immutable inputs are needed only for a missing packet.
        for(var at=0;at<bytes.Length&&bytes[at]!=0;at++)
        {
            var ch=bytes[at];
            if(Lead(ch))
            {
                if(at+1>=bytes.Length||bytes[at+1]==0)throw new NotSupportedException("Native ADV truncated double-byte character remains unrecovered.");
                var code=(uint)(ch<<8|bytes[at+1]);at++;
                if(packetIds.ContainsKey((nodeId,code)))continue;
                if(DrawsNothing970(code))continue;
                //460250 skips51B70 for >=0x100:GGO runs on the selected font44C = 52320 layout record3 (scaled 4D0 copy).
                var current=inputs??=PrepareGlyphInputs935(nodeId,node);
                var wide=PrepareGlyph935(current.Wide,-node.Layout.Field(2),node.Size,node.Aspect,current.Weight,node.CatalogIndex,node.CatalogPitch,
                    unchecked((uint)node.Layout.ReadIntReferenceBox()),0,code,shared.Format,current.Reference);
                if(wide.Calibrated||wide.WritesCurrentReference||wide.KnownWithoutBitmap964)throw new NotSupportedException("Native ADV double-byte glyph outside the uncalibrated bitmap domain.");
                packetIds.Add((nodeId,code),shared.AddPreparedPacket(wide));
                continue;
            }
            if(ch==0x20||packetIds.ContainsKey((nodeId,ch)))continue;
            if(ch<0x20||ch==0x7f)throw new NotSupportedException("Native ADV control glyph policy remains unrecovered.");
            var selected=inputs??=PrepareGlyphInputs935(nodeId,node);
            var packet=PrepareGlyph935(selected.Primary,-node.Layout.Field(2),node.Size,node.Aspect,selected.Weight,node.CatalogIndex,node.CatalogPitch,
                unchecked((uint)node.Layout.ReadIntReferenceBox()),0,ch,shared.Format,selected.Reference);
            if(!packet.Calibrated||packet.WritesCurrentReference||packet.KnownWithoutBitmap964)
                throw new NotSupportedException("Native ADV glyph outside calibrated aspect1 bitmap domain.");
            packetIds.Add((nodeId,ch),shared.AddPreparedPacket(packet));
        }
    }
    // Reading characters of a 0x196 literal: control bytes draw as 0x20 (4590D0);DBCS and string extents of more than
    // one character stay fail-closed at draw time. Measured on the DPI-unaware DISPLAY information DC like 588D0.
    internal void PrepareRuby(string reading)
    {
        if(sealedPreparation||!sources.SourceSetupAllowed)throw new InvalidOperationException("Inactive ADV ruby preparation required.");
        var record=font.RequireSecondaryFont448();
        if(rubyReadings971.Contains(reading)&&rubyFont448.AsSpan().SequenceEqual(record))return; // 971: everything below is there already
        if(rubyFont448!=null&&!rubyFont448.AsSpan().SequenceEqual(record))throw new NotSupportedException("Native ruby font448 changed during preparation.");
        var bytes=Sys4TextEncoding.ShiftJis.GetBytes(reading);var wanted=new List<uint>();
        var units=RubyUnits(bytes,out var mapped);
        foreach(var ch in units)if(!rubyExtents.ContainsKey(ch)&&!wanted.Contains(ch))wanted.Add(ch);
        rubyFont448=record;
        if(wanted.Count!=0)
        {
            var prepared=Sys4PreparedNativeFont.Prepare(record,wanted.ToArray(),new[]{0});
            foreach(var ch in wanted){var e=prepared.GetGlyph(ch,0).TextExtent;rubyExtents.Add((ushort)ch,(e.Width,e.Height));}
        }
        //662: 4590D0 cx = GetTextExtentPoint32A(whole reading) on font448; each nonblank character draws through
        //45EB30->45E4E0 (D3D) as a plain GGO glyph on font355C8 (31478=1 skips 51B70 and centring).
        var length=mapped.Length;if(length==0)return;
        if(length>1){var key=RubyKey(mapped,length);if(!rubyStrings.ContainsKey(key))rubyStrings.Add(key,Sys4PreparedNativeFont.MeasureAnsi(record,mapped));}
        var nonblank=units.Where(c=>!RubyIsBlank(c)).Distinct().Where(c=>!rubyGlyphs.ContainsKey(c)).Select(c=>(uint)c).ToArray();
        if(nonblank.Length==0){rubyReadings971.Add(reading);return;}
        var record355C8=font.RubyFont355C8Record();
        if(rubyFont355C8!=null&&!rubyFont355C8.AsSpan().SequenceEqual(record355C8))throw new NotSupportedException("Native ruby font355C8 changed during preparation.");
        var glyphs=Sys4PreparedNativeFont.Prepare(record355C8,nonblank,new[]{shared.Format});
        foreach(var c in nonblank)rubyGlyphs.Add((ushort)c,glyphs.GetGlyph(c,shared.Format));
        rubyFont355C8=record355C8;rubyAscent355C8=glyphs.Ascent;rubyReadings971.Add(reading);
    }
    private readonly HashSet<string> rubyReadings971=new HashSet<string>(StringComparer.Ordinal); // readings that PrepareRuby has completed for rubyFont448
    //4590D0 single-byte class: printable20..7E and A0..DF keep the byte;other non-lead bytes draw as20.
    private static byte RubySingle(byte b)=>b>=0x20&&b<0x7f||b>=0xa0&&b<=0xdf?b:(byte)0x20;
    //004592C0..0045935B, the same at 00456AA4..00456B31: a lead byte pairs with the next byte as lead<<8|trail. mapped: the bytes measured as a whole.
    private static ushort[] RubyUnits(byte[] reading,out byte[] mapped)
    {
        var end=Array.IndexOf(reading,(byte)0);if(end<0)end=reading.Length;
        mapped=new byte[end];var units=new List<ushort>(end);
        for(var at=0;at<end;at++)
        {
            if(!Lead(reading[at])){units.Add(mapped[at]=RubySingle(reading[at]));continue;}
            if(at+1>=end)throw new NotSupportedException("Native ruby truncated double-byte reading has no defined end.");
            mapped[at]=reading[at];mapped[at+1]=reading[at+1];units.Add((ushort)(reading[at]<<8|reading[at+1]));at++;
        }
        return units.ToArray();
    }
    private static byte[] RubyBytes(ushort unit)=>unit<0x100?new[]{(byte)unit}:new[]{(byte)(unit>>8),(byte)unit};
    //45E4E0 @0045E5F7 and @0045E75E: 20 and 8140 draw nothing.
    private static bool RubyIsBlank(ushort unit)=>unit is 0x20 or 0x8140;
    //00459563..00459582, the same at 00456F5F..00456F81: half of the spread after a single byte, all of it after a double byte.
    private static int RubyStep(ushort unit,int bc)=>unit<0x100?bc/2:bc;
    internal void Seal()
    {
        if(glyphBatch935!=null)throw new InvalidOperationException("ADV glyph batch must finish before sealing.");
        sealedPreparation=true;
    }
    // Script-load boundary (call-script loader 0040E6B0 parses the callee synchronously): a sealed owner with idle sources may
    // append packets/ruby extents for the loaded script. Existing packet IDs, records and extents are unchanged; the caller reseals
    // before the VM continues.
    internal void ReopenAtLoadBoundary()
    {
        if(!sealedPreparation||!sources.SourceSetupAllowed)throw new InvalidOperationException("Sealed idle ADV owner required at a script-load boundary.");
        sealedPreparation=false;LoadBoundaryReopenCount++;
    }
    internal int LoadBoundaryReopenCount{get;private set;}
    // Opaque fail-closed diagnostic of the last unprepared draw unit (font node, 1/2-byte unit); no character content.
    internal int UnpreparedNode{get;private set;}=-1;
    internal int UnpreparedUnitBytes{get;private set;}
    private static bool Lead(byte b)=>b>=0x80&&!(b>=0xa0&&b<=0xdf);
    internal void SetMessageSpeed(int value)=>MessageSpeed14E98=value;
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static int Ftol(double value)=>checked((int)Math.Truncate(value));
    private int EffectiveEffect=>vm.TextState.NativeField55C;
    private int Native548=>shared.Format==1?0:1; //SelectFormat(548,35584): format1 iff548==0.
    // 45C1F0: 35598=1;45B710;35598=0;repeat 450AC0 until nonzero.
    internal void ShowImmediate(int slot,string text,uint flags5939C,byte[]? reading=null)
    {
        if(!sealedPreparation)throw new InvalidOperationException("Sealed ADV text preparation required.");
        shared.Native35598=1;Draw(slot,text,flags5939C,reading);shared.Native35598=0;
        while(Reveal(slot)==0){}
        ShowCount++;
    }
    // 0041C410 timed branch: 45B710 alone (it sets35598 itself after preflight);
    // the caller owns A5198 bit0x20000000, 71F2C and the 44C8C0 timer start.
    internal int ShowTimed(int slot,string text,uint flags5939C,byte[]? reading=null)
    {
        if(!sealedPreparation)throw new InvalidOperationException("Sealed ADV text preparation required.");
        var drawn=Draw(slot,text,flags5939C,reading);
        if(drawn!=0)TimedShowCount++;
        return drawn;
    }
    // 004070A0 completion loops: repeat 450AC0 until nonzero.
    internal void RevealAll(int slot){while(Reveal(slot)==0){}RevealAllCount++;}
    internal void SetNative59394(int value)=>Native59394=value;
    internal int WaitIndicatorFrames63A04 {get;private set;} //0x72 452730(slot,-1,&63A04) writes layout+5C.
    internal int WaitIndicatorDrawCount {get;private set;}
    //Inspection for oracles: record words0..11 (flags,source,rect,anchor,position) or null when absent.
    internal uint[]? InspectRecord(int id)
    {
        Sys4NativeRecordMatrices record;
        try{record=records.RequireExisting(id);}catch(InvalidOperationException){return null;}
        var words=new uint[12];for(var k=0;k<12;k++)words[k]=record.Word(k*4);return words;
    }
    internal int WaitIndicatorEraseCount {get;private set;}
    //00452730 wait indicator,D3D path (9D738==1). slot0 selects engine+4CC;the table is indexed directly.
    //frame-1 publishes layout+5C then still draws cell -1 (C remainder/quotient);frame-2 erases record layout+64.
    internal void DrawWaitIndicator(int slot,int frame)
    {
        if(Device9D738!=1)throw new NotSupportedException("Native wait-indicator GDI path (9D738!=1) is not modelled");
        if(slot==0)slot=layouts.CurrentSlot;
        var layout=layouts.RequireDirectSlot(slot);
        if(layout.Word(0x58)==0)return;
        int x,y;
        var follow=layouts.WaitIndicatorFollowLastGlyph;
        if(follow==1)
        {
            if(layout.GlyphCount==0)throw new NotSupportedException("Native wait-indicator pen read of an empty glyph vector");
            var pen=layout.Glyph(layout.GlyphCount-1);
            x=unchecked((int)layout.Word(0xc)+pen[1]+(int)layout.Word(0x50));y=unchecked((int)layout.Word(0x10)+pen[2]+(int)layout.Word(0x54));
        }
        else if(follow==0){x=unchecked((int)layout.Word(0x50)+(int)layout.Word(0xc));y=unchecked((int)layout.Word(0x54)+(int)layout.Word(0x10));}
        else throw new NotSupportedException("Native wait-indicator anchor outside0/1 leaves position uninitialized");
        var handle=unchecked((int)layout.Word(0x64));
        if(frame==-1)WaitIndicatorFrames63A04=unchecked((int)layout.Word(0x5c));
        else if(frame==-2){records.EraseForCommand(handle);WaitIndicatorEraseCount++;return;}
        var columns=unchecked((int)layout.Word(0x60));
        if(columns==0)throw new NotSupportedException("Native wait-indicator zero column count divides by zero");
        int l40=(int)layout.Word(0x40),l44=(int)layout.Word(0x44),l48=(int)layout.Word(0x48),l4C=(int)layout.Word(0x4c);
        var dx=unchecked((l48-l40)*(frame%columns));var dy=unchecked((l4C-l44)*(frame/columns));
        var left=unchecked(l40+dx);var right=unchecked(l48+dx);
        if(left<0||right<0)return;
        records.EnsureForCommand(handle).SetDraw(unchecked((int)layout.Word(0x3c)),left,unchecked(l44+dy),right,unchecked(l4C+dy),(float)x,(float)y,0f);
        WaitIndicatorDrawCount++;
    }
    private int Draw(int slot,string text,uint flags,byte[]? reading)
    {
        var bytes=Sys4TextEncoding.ShiftJis.GetBytes(text);var length=Array.IndexOf(bytes,(byte)0);if(length<0)length=bytes.Length;
        if(length==0)return 0;
        if(slot==0)slot=layouts.CurrentSlot;var layout=layouts.Require(slot);
        if(layout.Word(0x70)==1)throw new NotSupportedException("Native ADV line-layout mode 45B200 remains unrecovered.");
        if(layout.GlyphCount==0)throw new NotSupportedException("Native ADV empty glyph vector has no recovered policy.");
        var node=font.Current;var nodeId=font.CurrentNode;var text55C=EffectiveEffect;var aspect=vm.TextState.NativeField313D0;
        if(!font.IsCurrentNode(nodeId)||aspect!=node.Aspect||aspect!=1)throw new NotSupportedException("Native ADV text requires current prepared aspect1 font node.");
        if(Native548==0||text55C is < 1 or > 3)throw new NotSupportedException("Native ADV 44F180/45EB30 glyph producers remain unrecovered.");
        var size=vm.TextState.FontSize;var line=LineFont(nodeId,size);var steps=new Queue<LineFont971>(); //The states of the line behind each wrap and each rebuild that leads to another one.
        Sys4PreparedNativeTextEllipse? ellipse=null;
        if(text55C==3&&!ellipses.TryGetValue(EllipseKey(vm.TextState.LayoutFirst,vm.TextState.LayoutSecond),out ellipse))throw new NotSupportedException("Native ADV ellipse remains unprepared.");
        var lineBottom=unchecked(size+(text55C!=0?vm.TextState.LayoutSecond:0));
        //Preflight before any mutation: packets, wrap/overflow flags (4647D0).
        //Vertical overflow (bit2 without bit1, 0045B9DC..0045C013): native formats the engine warning
        //StringCchPrintfA(owner+8,0x400,57D254,fullText) and logs it via [owner+4]->4766D0 (hook or WriteFile,
        //no dialog), then breaks the unit loop: this and later units are not drawn; the normal tail runs.
        var drawLimit=length;
        using(var asked=new GlyphAnswers964(this))
        {
            var last=layout.Glyph(layout.GlyphCount-1);var x=last[1];var y=last[2];
            var right=unchecked((int)layout.Word(0x24));var bottom=unchecked((int)layout.Word(0x28));
            var wraps=0;var drawn=0;var plan=line; //313E8 and 313EA are read again for every unit (0045B9AD, 0045BD0D, 0045BFBB).
            for(var at=0;at<length;at++)
            {
                var ch=Unit(bytes,length,ref at,out var nb);
                var f=(right<unchecked(x+plan.Advance(nb))?1:0)|((bottom<unchecked(y+plan.CellY)?1:0)<<1);
                if((f&1)==0){if((f&2)!=0){drawLimit=at-(nb-1);VerticalOverflowBreaks++;break;}}
                else if(Wraps(ch))
                {
                    //0045B9E4:57C==1 and not 8141/8142/8176:the line so far is closed and 45B0A0 moves the pen (aspect1:size+564).
                    if(layout.GlyphCount+drawn<2)throw new NotSupportedException("Native ADV wrap before any glyph record reads an absent rec[n-2].");
                    plan=FontAfter(plan,1,size,bytes,at-(nb-1),length,asked);steps.Enqueue(plan);
                    x=unchecked((int)layout.Word(0x1c));y=unchecked(y+vm.TextState.NativeField564+vm.TextState.FontSize);wraps++;
                }
                //Only units native actually draws need packets/alignment (the overflowing unit is never drawn).
                if(!DrawsNothing970(ch)&&!packetIds.ContainsKey((plan.Id,ch))){UnpreparedNode=plan.Id;UnpreparedUnitBytes=nb;throw new NotSupportedException("Native ADV glyph packet unprepared.");}
                if(nb==2&&plan.Node.CatalogIndex>=0&&(plan.Node.CatalogPitch&1)==0&&CentringClass(ch)==1)
                    throw new NotSupportedException("Native ADV opening-bracket 45C560==1 alignment (313D8) remains unrecovered.");
                if(!DrawsNothing970(ch))asked.Require(plan.Id,ch);
                if(nb==1){var behind=FontAfter(plan,0,size,bytes,at+1,length,asked);if(behind.Id!=plan.Id)steps.Enqueue(plan=behind);} //0045BF6A before the advance 0045BFBB.
                x=unchecked(x+plan.Advance(nb));drawn++;
            }
            if(reading!=null)
            {
                if(wraps!=0&&RubyLength(reading)!=0)throw new NotSupportedException("Native ADV wrapped ruby split (45BB53 proportional reading at 4590D0) remains unrecovered.");
                RubyPreflight(reading);
            }
        }
        shared.Native3147C=0;shared.Native35598=1;
        layout.Snapshot(vm.TextState.FontFace,size,text55C,vm.TextState.PrimaryColorBgr,unchecked((uint)Native558),vm.TextState.SecondaryColorBgr,vm.TextState.FontWeight,vm.TextState.LayoutFirst,vm.TextState.LayoutSecond);
        var n=layout.GlyphCount-1;var startX=layout.GlyphWord(n,1);var startY=layout.GlyphWord(n,2);
        reveal574=n;layout.Set(0x84,n);var lineStart=0;
        for(var at=0;at<drawLimit;at++)
        {
            var unitStart=at;
            var ch=Unit(bytes,length,ref at,out var nb);
            {
                var last=layout.Glyph(layout.GlyphCount-1);
                var f=(unchecked((int)layout.Word(0x24))<unchecked(last[1]+line.Advance(nb))?1:0)|((unchecked((int)layout.Word(0x28))<unchecked(last[2]+line.CellY)?1:0)<<1);
                if((f&1)!=0&&Wraps(ch))
                {
                    //0045BA18..0045BC4C:line so far -> 459640 history (flags>=0),454E90 retained,4163D0(313D4),45B0A0(slot,flags);restart the line.
                    var lineText=Sys4TextEncoding.ShiftJis.GetString(bytes,lineStart,unitStart-lineStart);
                    var wrapClose=layout.GlyphCount-2;var wrapRight=layout.GlyphWord(wrapClose,3);var wrapBottom=layout.GlyphWord(wrapClose,4);
                    if(unchecked((int)flags)>=0)
                        layouts.AddTextHistory(slot,flags,startX,startY,wrapRight,wrapBottom,size,text55C,vm.TextState.PrimaryColorBgr,vm.TextState.SecondaryColorBgr,unchecked((uint)Native558),lineText);
                    layout.AddRetained(flags,startX,startY,wrapRight,wrapBottom,size,text55C,lineText,vm.TextState.PrimaryColorBgr,unchecked((uint)Native558),vm.TextState.SecondaryColorBgr,vm.TextState.FontFace,vm.TextState.FontWeight,vm.TextState.LayoutFirst,vm.TextState.LayoutSecond);
                    //0045BB53..0045BC1A: 4590D0 for the part of the reading over the closed line; of an empty reading that part is empty.
                    if(reading!=null){layout.Glyph(layout.GlyphCount-1)[0]=1;Ruby(slot,layout,reading,flags,unchecked(wrapRight-startX),0);}
                    //The state behind 4163D0 stays: for this unit, the rest of the line and the next message.
                    vm.TextState.SetFontSize(size);line=steps.Dequeue();
                    if(!font.SetSizeAndRebuild(size)||!font.IsCurrentNode(line.Id))throw new InvalidOperationException("Native ADV wrap 4163D0 rebuild diverged from its preflight.");
                    EndLine(slot,flags);WrapCount++;
                    var restart=layout.Glyph(layout.GlyphCount-1);startX=restart[1];startY=restart[2];lineStart=unitStart;
                }
            }
            var pen=layout.Glyph(layout.GlyphCount-1);var saveX=pen[1];var saveY=pen[2];var unitAdvance=line.Advance(nb);
            pen[3]=unchecked(saveX+unitAdvance);pen[4]=unchecked(saveY+lineBottom);
            Sys4PreparedNativeDirectGlyph? packet=null;var ascent=0;
            if(!DrawsNothing970(ch)){packet=shared.Packet(packetIds[(line.Id,ch)]);ascent=packet.Ascent;}
            var gx=Ftol((double)(font.Graph.ScaleX*(float)saveX)+0.5);var gy=Ftol((double)(font.Graph.ScaleY*(float)saveY)+0.5);
            if(packet!=null)
            {
                var referenceY=BitConverter.ToInt32(new[]{shared.ReferenceByte(12),shared.ReferenceByte(13),shared.ReferenceByte(14),shared.ReferenceByte(15)},0);
                var a=Ftol(ascent-((double)(line.Node.Layout.ReferenceAscent*font.Graph.ScaleY)+0.5));
                var bb=Ftol((double)((float)(ascent-referenceY)-font.Graph.ScaleY));
                gy=unchecked(gy-(a!=0&&a<bb?bb:a));
            }
            //nb==2:SelectObject(44C) so GetTextMetricsA reads font44C (the DBCS packet's own font) and no51B70/52320.
            Glyph(unchecked(slot+20),gx,gy,ascent,ch,packet,line.Height,line.Weight,line.Family,line.Node,text55C,ellipse);
            if(nb==1)
            {
                line=RebuildBehindUnit(line,steps);unitAdvance=line.Advance(nb);
            }
            else DoubleByteGlyphs++;
            pen=layout.Glyph(layout.GlyphCount-1);pen[1]=saveX;pen[2]=saveY;pen[4]=unchecked(saveY+lineBottom);
            layout.PushGlyph(0,unchecked(saveX+unitAdvance),saveY,0,0);
        }
        if(shared.Native3147C!=0){if(!font.RebuildSameNode())throw new NotSupportedException("Native ADV 3147C rebuild requires a proven self edge.");SameNodeRebuilds++;shared.Native3147C=0;}
        var close=layout.GlyphCount-2;var rectRight=layout.GlyphWord(close,3);var rectBottom=layout.GlyphWord(close,4);
        var tailText=lineStart==0?text:Sys4TextEncoding.ShiftJis.GetString(bytes,lineStart,length-lineStart); //local_b4:the current line start.
        if(unchecked((int)flags)>=0)
            layouts.AddTextHistory(slot,flags,startX,startY,rectRight,rectBottom,size,text55C,vm.TextState.PrimaryColorBgr,vm.TextState.SecondaryColorBgr,unchecked((uint)Native558),tailText);
        layout.AddRetained(flags,startX,startY,rectRight,rectBottom,size,text55C,tailText,vm.TextState.PrimaryColorBgr,unchecked((uint)Native558),vm.TextState.SecondaryColorBgr,vm.TextState.FontFace,vm.TextState.FontWeight,vm.TextState.LayoutFirst,vm.TextState.LayoutSecond);
        shared.Native35598=0;
        if(reading!=null)
        {
            //45C16A: last (pen) record flag=1, then 4590D0(slot,reading,flags,close.right-start.x,&rec[start].x).
            layout.Glyph(layout.GlyphCount-1)[0]=1;
            Ruby(slot,layout,reading,flags,unchecked(rectRight-startX),n);
        }
        return 1;
    }
    // 964: a draw asks for the glyphs it needs and no earlier use asked for, in one facts scope and before it changes anything.
    private sealed class GlyphAnswers964:IDisposable
    {
        private readonly Sys4NativeAdvText owner;private Sys4GdiFontFacts953.Scope scope;private bool opened;
        internal GlyphAnswers964(Sys4NativeAdvText owner){this.owner=owner;}
        internal void Require(int node,uint character)
        {
            var packet=owner.shared.Packet(owner.packetIds[(node,character)]);
            if(!packet.Answered964){if(!opened){scope=Sys4GdiFontFacts953.BeginDraw964();opened=true;}packet.Answer964();}
            if(packet.KnownWithoutBitmap964)throw new NotSupportedException(character<0x100?"Native ADV glyph outside calibrated aspect1 bitmap domain.":"Native ADV double-byte glyph outside the uncalibrated bitmap domain.");
        }
        public void Dispose(){if(opened){opened=false;scope.Dispose();}}
    }
    internal int WrapCount {get;private set;}
    //Host diagnostic count of native vertical-overflow breaks (the native engine log write is not reproduced).
    internal int VerticalOverflowBreaks {get;private set;}
    //0045B9E4..0045BA12:wrap only when 57C (AutoLineFeed)==1 and the unit is not 8141/8142/8176 (、。」).
    private bool Wraps(ushort ch)=>Config.AutoLineFeed==1&&ch is not (0x8141 or 0x8142 or 0x8176);
    //45B710 unit:lead byte (not20..7E,not A0..DF,>=80) pairs with the next byte as lead<<8|trail.
    private static ushort Unit(byte[] bytes,int length,ref int at,out int nb)
    {
        var b=bytes[at];
        if(!Lead(b)){nb=1;return b;}
        if(at+1>=length)throw new NotSupportedException("Native ADV truncated double-byte character remains unrecovered.");
        nb=2;var code=(ushort)(b<<8|bytes[at+1]);at++;return code;
    }
    internal int DoubleByteGlyphs {get;private set;}
    private int RubyLength(byte[] reading){var length=Array.IndexOf(reading,(byte)0);return length<0?reading.Length:length;}
    // Everything 4590D0 needs, checked before 45B710 mutates anything.
    private void RubyPreflight(byte[] reading)
    {
        if(RubyLength(reading)==0)return; //4590D0 @00459284 -> 004595C4: no unit is measured or drawn.
        var record=font.RequireSecondaryFont448();
        if(rubyFont448==null||!rubyFont448.AsSpan().SequenceEqual(record))throw new NotSupportedException("Native ruby font448 extents unprepared for the current secondary LOGFONT.");
        if(font.Graph.SourceB61C!=0)throw new NotSupportedException("Native ruby B61C!=0 (extents on font355C8) remains unrecovered.");
        var units=RubyUnits(reading,out var mapped);var length=mapped.Length;
        foreach(var ch in units)
        {
            if(!rubyExtents.ContainsKey(ch))throw new NotSupportedException("Native ruby extent unprepared.");
            if(RubyIsBlank(ch))continue;
            if(!rubyGlyphs.TryGetValue(ch,out var glyph))throw new NotSupportedException("Native ruby font355C8 glyph unprepared.");
            if(!glyph.HasBitmap)throw new NotSupportedException("Native ruby zero-bitmap 45E4E0 glyph policy remains unrecovered.");
            if(rubyFont355C8==null||!font.RubyFont355C8Current(rubyFont355C8))throw new NotSupportedException("Native ruby font355C8 differs from the reached 355D4/355D0.");
        }
        if(length>1&&!rubyStrings.ContainsKey(RubyKey(mapped,length)))throw new NotSupportedException("Native multi-character ruby string extent remains unprepared.");
    }
    // 4590D0 (D3D 9D738==1): 31478=1 and font448 selected for its duration;layout+C8=-50C,+CC=355DC.
    private void Ruby(int slot,Sys4NativeAdvLayouts.Layout layout,byte[] reading,uint flags,int width,int start)
    {
        var height50C=vm.TextState.SecondaryFontHeight;var size=unchecked(-height50C);
        layout.Set(0xc8,size);layout.Set(0xcc,font.Native355DC);
        var units=RubyUnits(reading,out var mapped);var length=mapped.Length;
        //Empty: the pen is set and restored without a draw or a record; the tail clears the flag of the pen record (004595F2).
        if(length==0){layout.Glyph(layout.GlyphCount-1)[0]=0;EmptyReadings966++;return;}
        var cx=length==1?rubyExtents[mapped[0]].Cx:rubyStrings[RubyKey(mapped,length)].Cx; //GetTextExtentPoint32A(whole reading) on font448.
        var bc=unchecked(width-cx);var b0=0;
        if(bc<1){b0=-(bc/2);bc=0;}else bc=unchecked((int)((uint)bc/(uint)((length+3)>>1)));
        LastRubyB0=b0;LastRubyBc=bc;
        var count=layout.GlyphCount;var saveX=layout.GlyphWord(count-1,1);var saveY=layout.GlyphWord(count-1,2);
        var y=unchecked(layout.GlyphWord(start,2)+height50C); //+1 only when9D738!=1&&355E8==0.
        var pen=layout.Glyph(count-1);pen[1]=unchecked(layout.GlyphWord(start,1)-b0+bc);pen[2]=y;
        foreach(var ch in units)
        {
            var extent=rubyExtents[ch];
            pen=layout.Glyph(layout.GlyphCount-1);
            pen[3]=unchecked(pen[1]+extent.Cx);pen[4]=unchecked(pen[2]+extent.Cy);
            //Font355C8 selected,GetTextMetricsA,45EB30(slot+14,...)->45E4E0. A blank only measures (BlankExtentMode
            //404DA0) into its local pen and locks/unlocks the target;B61C==0 reselects font448.
            if(RubyIsBlank(ch))RubyBlank(unchecked(slot+20));else RubyGlyph(unchecked(slot+20),pen[1],pen[2],rubyGlyphs[ch]);
            var chText=Sys4TextEncoding.ShiftJis.GetString(RubyBytes(ch));
            if(unchecked((int)flags)>=0)
                layouts.AddTextHistory(slot,flags|4,pen[1],pen[2],pen[3],pen[4],size,0,vm.TextState.PrimaryColorBgr,vm.TextState.SecondaryColorBgr,unchecked((uint)Native558),chText); //457A10.
            layout.AddRetained(flags|4,pen[1],pen[2],pen[3],pen[4],size,0,chText,vm.TextState.PrimaryColorBgr,unchecked((uint)Native558),vm.TextState.SecondaryColorBgr,"",font.Native355DC,0,0); //454E90.
            layout.PushGlyph(1,unchecked(RubyStep(ch,bc)+pen[3]),pen[2],0,0); //453800.
            RubyGlyphs++;
        }
        var last=layout.Glyph(layout.GlyphCount-1);last[1]=saveX;last[2]=saveY;last[0]=0;
        RubyCalls++;
    }
    // 45EB30 (D3D) -> 45E4E0(slot+14, ftol(x*355E0+0.5), trunc(y*355E4)[-56C when 355E8==0&&55C==3], 510 (unread), tmAscent355C8, ch):
    // 47BA80 geometry (zero size returns), 47E580 lock (failure returns), y+=ascent, GGO on the selected font355C8, then
    // 45CFF0 at (x, y) in colour +550 once (31478=1: no 51B70 calibration, no centring), 47E600 unlock.
    internal int RubyNonblankGlyphs {get;private set;}
    private void RubyGlyph(int source,int penX,int penY,Sys4PreparedNativeFont.Glyph glyph)
    {
        var x=Ftol((double)(font.Graph.ScaleX*(float)penX)+0.5);
        var y=Ftol((double)(font.Graph.ScaleY*(float)penY));
        if(Native355E8==0&&EffectiveEffect==3)y=unchecked(y-vm.TextState.LayoutSecond);
        RubyGlyphAt(source,x,y,glyph);
    }
    private void RubyGlyphAt(int source,int x,int y,Sys4PreparedNativeFont.Glyph glyph)
    {
        if(!sources.TryReadTextSource(source,out var geometry)||geometry==null)throw new NotSupportedException("Native ADV ruby source absent.");
        writer.RequireTextBinding(source,geometry);
        if(geometry.Width==0||geometry.Height==0)return;
        if(!sources.BeginTextureWriteForCommand(source,out _))return;
        try
        {
            var baseline=unchecked(y+rubyAscent355C8);
            glyph.Draw939(writer,source,geometry,new Sys4NativeGlyphPacket(shared.Format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,x,baseline,geometry.Bounds),vm.TextState.PrimaryColorBgr);
            RubyNonblankGlyphs++;
        }
        finally{if(!sources.EndTextureWriteForCommand(source))throw new InvalidOperationException("Native ADV ruby texture unlock failed.");}
    }
    // 45E4E0 for a lone blank: 47BA80 geometry (zero size returns), 47E580 lock (failure returns), 47E600 unlock.
    private void RubyBlank(int source)
    {
        if(!sources.TryReadTextSource(source,out var geometry)||geometry==null)throw new NotSupportedException("Native ADV ruby source absent.");
        writer.RequireTextBinding(source,geometry);
        if(geometry.Width==0||geometry.Height==0)return;
        if(!sources.BeginTextureWriteForCommand(source,out _))return;
        RubyBlankLocks++;
        if(!sources.EndTextureWriteForCommand(source))throw new InvalidOperationException("Native ADV ruby texture unlock failed.");
    }
    // 462DD0 ->460250 for one character at35598=1;31478=0.
    private void Glyph(int source,int x,int y,int ascent,ushort ch,Sys4PreparedNativeDirectGlyph? prepared,int height,int weight,int family,
        Sys4PreparedNativeFontNode node,int effect,Sys4PreparedNativeTextEllipse? ellipse)
    {
        if(!sources.TryReadTextSource(source,out var geometry)||geometry==null)throw new NotSupportedException("Native ADV glyph source absent.");
        writer.RequireTextBinding(source,geometry);
        if(geometry.Width==0||geometry.Height==0)return; //47BA80 zero size.
        if(!sources.BeginTextureWriteForCommand(source,out _))throw new NotSupportedException("Native ADV glyph lock failure policy remains unrecovered.");
        try
        {
            y=unchecked(y+ascent);
            if(DrawsNothing970(ch))return; //Advance only;the per-call pen is discarded by45B710.
            var key=Sys4NativeDecoratedGlyphKey.Create(height,weight,family,ch);Sys4PreparedNativeDirectGlyph packet;
            if(!shared.Cache.TryFind(key,out _,out var resident))
            {shared.Cache.BeginMiss();packet=prepared!;shared.ApplyCalibration(packet);shared.Cache.CompleteMiss(key,packetIds[(font.CurrentNode,ch)]);}
            else packet=shared.Packet(resident);
            var glyph=packet.Glyph;var esi=x;
            if(node.CatalogIndex>=0&&(node.CatalogPitch&1)==0)
            {
                //313D0==1:45C560 -1 centres in 313D4/4 (SBCS) or 313D4/2 (DBCS,00460997);0 (closers) keeps x;1 refused in preflight.
                var centring=CentringClass(ch);
                if(centring==1)throw new NotSupportedException("Native ADV opening-bracket 45C560==1 alignment (313D8) remains unrecovered.");
                if(centring==-1)
                {
                    var cell=Ftol((double)(vm.TextState.FontSize/(ch<0x100?4.0f:2.0f))*f38+0.5);
                    esi=unchecked(cell-Ftol((uint)glyph.Width*0.5+0.5)-glyph.OriginX+x);
                }
            }
            if(!glyph.HasBitmap)throw new NotSupportedException("Native zero-bitmap cache allocation policy remains unrecovered.");
            var bounds=geometry.Bounds;
            if(effect==1)glyph.Draw939(writer,source,geometry,new Sys4NativeGlyphPacket(shared.Format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,unchecked(esi+vm.TextState.LayoutFirst),unchecked(y+vm.TextState.LayoutSecond),bounds),vm.TextState.SecondaryColorBgr);
            if(effect==3)for(var n=0;n<ellipse!.Count;n++){var point=ellipse.Get(n);glyph.Draw939(writer,source,geometry,new Sys4NativeGlyphPacket(shared.Format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,unchecked(esi+point.X),unchecked(y+point.Y),bounds),vm.TextState.SecondaryColorBgr);}
            glyph.Draw939(writer,source,geometry,new Sys4NativeGlyphPacket(shared.Format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,esi,y,bounds),vm.TextState.PrimaryColorBgr);
            if(effect==2)glyph.Draw939(writer,source,geometry,new Sys4NativeGlyphPacket(shared.Format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,esi,y,bounds),vm.TextState.PrimaryColorBgr,true);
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
            else if(Native355E8==0&&effect==3)
            {
                //450CBF flagged (ruby) record under the ellipse effect: top/bottom-=56C and y-=56C/355E4.
                top=unchecked(top-vm.TextState.LayoutSecond);bottom=unchecked(bottom-vm.TextState.LayoutSecond);
                fy=(float)(fy-(double)vm.TextState.LayoutSecond/font.Graph.ScaleY);
            }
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
        TextState.InitializeNativeAutoMessageTimes();
    }
    private int _nativeTimedTextByteOffset=-1;
    private uint _nativeTimedTextOpcode=0x6e;
    // 00411A40 @004127BE: A5198 bit0x20000000 runs 004070A0 and no instruction this pass.
    // Device word 9D738==1 selects the 0044C9C0 periodic timer (Sleep(14E98) path fails closed).
    private Sys4VmTrace? PollNativeTimedText()
    {
        if(nativeAdvText==null||(NativeHostFlagsA5198&0x20000000u)==0)return null;
        var owner=nativeAdvText;
        if((NativeHostFlagsA5198&0x48100040u)!=0||NativeHostField635D8==0&&(NativeHostFlagsA5198&0x2000)!=0)
            return Trace(_activeScript!,0,Sys4VmStopReason.InvalidOperand,_nativeTimedTextOpcode,_nativeTimedTextByteOffset,
                "Native timed reveal with preceding 00411A40 manager branch is not modelled.");
        if(_nativeInputHost is not ISys4NativeFlaggedInputHost input||_nativeInputCallbacks==null||owner.Device9D738!=1)
            return Trace(_activeScript!,0,Sys4VmStopReason.InvalidOperand,_nativeTimedTextOpcode,_nativeTimedTextByteOffset,
                "Native timed reveal requires the native input host and D3D device word9D738==1.");
        var bank=_nativeInputCallbacks;var slot=TextState.NativeField71F2C;
        try
        {
            bank.ClearPendingMask();bank.AccumulatePendingMask(input.ReadHeldActionMask()); //A519C=0;00466200.
            if((bank.PendingMask&0x40)!=0)
            {
                if(bank.NativeField71F1C==0)
                {
                    NativeHostFlagsA5198=(NativeHostFlagsA5198&~0x20000000u)|0x08000000u;bank.ClearPendingMask();
                    owner.RevealAll(slot);
                    return Trace(_activeScript!,0,Sys4VmStopReason.StepLimit,_nativeTimedTextOpcode,_nativeTimedTextByteOffset,"native-timed-text-skip-completed");
                }
            }
            else if(owner.Native59394!=0)
            {
                NativeHostFlagsA5198&=~0x20000000u;owner.RevealAll(slot);
                return Trace(_activeScript!,0,Sys4VmStopReason.StepLimit,_nativeTimedTextOpcode,_nativeTimedTextByteOffset,"native-timed-text-completed");
            }
            else
            {
                bank.ClearPendingMask();bank.AccumulatePendingMask(input.ReadConsumingActionMask()); //A519C=0;004661C0.
                if((bank.PendingMask&0x10)!=0)
                {
                    NativeHostFlagsA5198&=~0x20000000u;owner.SetNative59394(1);bank.ClearPendingMask();
                    owner.RevealAll(slot);
                    return Trace(_activeScript!,0,Sys4VmStopReason.StepLimit,_nativeTimedTextOpcode,_nativeTimedTextByteOffset,"native-timed-text-click-completed");
                }
                if(owner.Config.AdvanceMesOnWheel==1)
                    return Trace(_activeScript!,0,Sys4VmStopReason.InvalidOperand,_nativeTimedTextOpcode,_nativeTimedTextByteOffset,
                        "Native AdvanceMesOnWheel reveal completion (WheelKeyDown/1C34) is not modelled.");
                bank.ClearField71F1C();
            }
            if(TimerState.PollNativePeriodic(owner.RevealTimer)<0)
                return Trace(_activeScript!,0,Sys4VmStopReason.Waiting,_nativeTimedTextOpcode,_nativeTimedTextByteOffset,"native-timed-text-pending");
            if(owner.Reveal(slot)==0)
                return Trace(_activeScript!,0,Sys4VmStopReason.Waiting,_nativeTimedTextOpcode,_nativeTimedTextByteOffset,"native-timed-text-pending");
            NativeHostFlagsA5198&=~0x20000000u;
            return Trace(_activeScript!,0,Sys4VmStopReason.StepLimit,_nativeTimedTextOpcode,_nativeTimedTextByteOffset,"native-timed-text-revealed");
        }
        catch(NotSupportedException e)
        {return Trace(_activeScript!,0,Sys4VmStopReason.InvalidOperand,_nativeTimedTextOpcode,_nativeTimedTextByteOffset,e.Message);}
    }
    private int _nativeMessageWaitByteOffset=-1;
    private uint _nativeMessageWaitOpcode965=0x72; //0x72 or 0xFA: which instruction armed the wait. Both are served by 00411390.
    internal int NativeMessageWaitCompletions {get;private set;}
    internal int NativeMessageWaitSkips {get;private set;}
    internal int NativeMessageRegionCallbacks {get;private set;}
    internal Sys4NativeDeadlineTimer NativeAutoTimer63784 {get;}=new Sys4NativeDeadlineTimer();
    internal int NativeAutoMessageCompletions {get;private set;}
    internal int NativeAutoVoiceDelays {get;private set;}
    //Fresh native constructor40C2B0 clears72078. Wheel/history-redraw
    //writers remain refused; ordinary message-manager scope retains zero.
    private int nativeHistoryNavigation72078;
    private int NativeAutoDuration(bool voiced)
    {var value=voiced?TextState.VoicedAutoMessageTime:TextState.UnvoicedAutoMessageTime;return value==0?100:value;}
    private string? PollNativeAutoMessage()
    {
        if(NativeField59390==0)return null;
        var voice=VoiceTextPlaybackState;
        //44CA20 disables;44CA30 restarts only a previously disabled timer.
        if(nativeHistoryNavigation72078!=0)NativeAutoTimer63784.Disabled=true;
        else if(NativeAutoTimer63784.Disabled)
        {NativeAutoTimer63784.Disabled=false;NativeAutoTimer63784.Start(TimerState.ObserveNativeDeadlineOrigin(),NativeAutoDuration(false));}
        if(voice.NativeField7208C!=0)
        {
            if(voice.NativeField14918!=0)
            {
                //004118CA..004118E4: a looped voice counts as heard once its decoder went back to the start; without a player it waits.
                if(!voice.HasCanonicalSoundReceiver786||!AudioState.NativeSoundPlayingRecorded)
                    throw new NotSupportedException("Native Auto wait of a looped voice requires the recorded channel12 owner");
                if(AudioState.QueryChannelLoops968(12)<=0)return null;
            }
            else if(voice.HasSoundReceiver786)
            {
                if(!AudioState.NativeSoundPlayingRecorded)throw new NotSupportedException("Native Auto voice wait requires recorded channel12 owner");
                if(AudioState.QueryChannelPlaying(12))return null;
            }
            voice.CompleteNativeAutoVoice();NativeAutoTimer63784.Start(TimerState.ObserveNativeDeadlineOrigin(),NativeAutoDuration(true));
            NativeAutoVoiceDelays++;return "native-auto-voice-delay";
        }
        if(TimerState.PollNativeDeadline(NativeAutoTimer63784)<0)return null;
        RequireNativeReadMarkOwner();NativeHostFlagsA5198&=~0x80000000u;HideNativeMessageCaret();MarkNativeReadText(_activeScript!);
        _nativeMessageWaitByteOffset=-1;NativeAutoMessageCompletions++;return "native-auto-message-completed";
    }
    //00404F30: no action unless caret armed;100000 suppresses drawing only.
    private void HideNativeMessageCaret()
    {
        if((NativeHostFlagsA5198&0x40000000u)==0)return;
        if((NativeHostFlagsA5198&0x100000u)==0)nativeAdvText!.DrawWaitIndicator(TextState.NativeField71F2C,-2);
        NativeHostFlagsA5198&=~0x40000000u;
    }
    private void DispatchNativeMessageRegion(int target,int at,bool key,bool click)
    {
        if(!string.Equals(MouseRegionState.OwnerScriptName,_activeScriptName,StringComparison.OrdinalIgnoreCase))
            throw new NotSupportedException("Native message callback belongs to a different script");
        if(target==-1)throw new NotSupportedException("Native message callback target is absent");
        if(!IsStoredTargetValid(target,out var error))throw new NotSupportedException(error);
        if(_returnStack.Count>=256)throw new NotSupportedException("Native message callback exceeds256 return entries");
        if(_instructionPointer-12!=at||!_activeScript!.TryGetInstruction(at,out var wait)||wait.Opcode!=0x72||wait.ArgumentCount!=1)
            throw new NotSupportedException("Native message callback requires the armed three-word0x72 return boundary");
        //00411390 key/hover differ from click. All resume the same0x72,
        //never the next instruction; a region callback does not mark text read.
        if(click||nativeAdvText!.Config.ControlDisibleCursor==0)HideNativeMessageCaret();
        if(key)FlushNativeInput();
        NativeHostFlagsA5198&=~0x80000000u;
        _returnStack.Push(at);_instructionPointer=unchecked(Sys4Header.Size+target*4);
        SubroutineCallCount++;MaxCallDepth=Math.Max(MaxCallDepth,_returnStack.Count);
        if(key)MouseRegionState.ClearNativeHoverSelection();
        //ControlDisibleCursor!=0 can leave the caret timer armed while the
        //callback executes. Retain its known arming boundary until rearmed.
        if((NativeHostFlagsA5198&0x40000000u)==0)_nativeMessageWaitByteOffset=-1;
        NativeMessageRegionCallbacks++;
    }
    // 966: right button or Space, wheel and the arrow keys during a message wait (00411390).
    private int _nativeCancelWaitByteOffset966=-1;private uint _nativeCancelWaitOpcode966;
    private int _nativeMessageWheelLevel966;
    internal int NativeMessageCancelRoutes966 {get;private set;}
    internal int NativeMessageCancelReturns966 {get;private set;}
    internal int NativeMessageWheelKeys966 {get;private set;}
    // 004115F5: with the caret armed the native engine shows the previous or next retained text in place (00451E10,
    // no export). The port refuses the input and keeps waiting: no state changes, the last reason is kept here.
    internal int NativeMessageRedrawRefusals966 {get;private set;}
    internal string NativeMessageRefusal966 {get;private set;}="";
    // 0048DD90 @0x20A sets 1<<WheelKeyUp or 1<<WheelKeyDown in A519C while A5198 has 0x80000000; a negative
    // setting sets nothing. This game: 8 and 9, the actions of Page Up and Page Down.
    // Host snapshots carry the sum of one pass; opposite steps within one pass cancel out.
    private uint TakeNativeMessageWheel966()
    {
        var delta=InputState.TakeWheelDeltaAfter966(_nativeMessageWheelLevel966);if(delta==0)return 0;
        NativeMessageWheelKeys966++;var config=nativeAdvText!.Config;var key=delta>0?config.WheelKeyUp:config.WheelKeyDown;return key<0?0:1u<<key;
    }
    private void RouteNativeMessageCancel966(int at,uint op)
    {
        // 72074 is the live instruction pointer: the instruction after the wait. 0x7C restores the saved flags
        // with 0x80000000, so the same wait continues there; its arming place is a port trace only.
        var flags=NativeHostFlagsA5198;
        _instructionPointer=ControlTransferState.RouteNativeMessageCancel966(EntryControlState,_instructionPointer,_activeScriptName,ref flags);
        NativeHostFlagsA5198=flags;_nativeCancelWaitByteOffset966=at;_nativeCancelWaitOpcode966=op;NativeMessageCancelRoutes966++;
    }
    private void ResumeNativeMessageCancel966()
    {
        if(_nativeCancelWaitByteOffset966<0)return;
        _nativeMessageWaitByteOffset=_nativeCancelWaitByteOffset966;_nativeMessageWaitOpcode965=_nativeCancelWaitOpcode966;
        _nativeCancelWaitByteOffset966=-1;_nativeMessageWheelLevel966=InputState.PendingWheelDelta;NativeMessageCancelReturns966++;
    }
    internal int NativeHostShortSleeps {get;private set;}
    //0046E410(5800C,57FF8,57FF4) then 0046E6D0(57FF0,index,57FF4) for the active context record.
    private int RequireNativeReadMarkOwner()
    {
        if(_activeScriptId is not int scriptId)throw new NotSupportedException("Native read mark requires the loaded script word57FF0");
        if((uint)_nativeInputSlot>=Sys4NativeInputCallbacks.ContextCount)throw new NotSupportedException("Native read mark requires a reached context record");
        return scriptId;
    }
    private void MarkNativeReadText(Sys4Script script)
    {
        var scriptId=RequireNativeReadMarkOwner();
        var db=nativeAdvLayouts!.ReadText;var table=script.BlockTable;
        db.Enqueue(scriptId,db.FindBlock(nativeContextBlockWord5800C[_nativeInputSlot],table,table.Count),table.Count);
    }
    private void RefreshNativeReadTextSkip(Sys4Script script)
    {
        //The existing 1CA/1CB TextState setting is the authoritative mutable
        //message:ReadTextSkip owner. Do not shadow it with a fixed config0.
        var read=0;
        if(TextState.ReadTextSkipEnabled)
        {
            var scriptId=RequireNativeReadMarkOwner();var db=nativeAdvLayouts!.ReadText;var table=script.BlockTable;
            read=db.Query(scriptId,db.FindBlock(nativeContextBlockWord5800C[_nativeInputSlot],table,table.Count));
        }
        var state=Sys4NativeReadTextDb.ResolveSkipState(TextState.ReadTextSkipEnabled,read,TextState.NativeField59388,NativeHostFlagsA5198,TextState.NativeField7207C);
        NativeHostFlagsA5198=state.Flags;TextState.SetNativeField7207C(state.Match);
    }
    // 00411A40: @00412230 a due 44C950 on 63928 draws 452730(71F2C,63A00,0) and advances 63A00 mod63A04
    // (falls through);bit0x80000000 (after the 0x08/0x10/0x80/0x100/0x400/0x40/0x08000000/0x20000000 branches)
    // runs 00411390 then Sleep(2). Only the native 0x72 and 0xFA armings are serviced; other concurrent bits fail closed.
    private Sys4VmTrace? PollNativeMessageWait()
    {
        if(nativeAdvText==null||(NativeHostFlagsA5198&0xC0000000u)==0)return null;
        var owner=nativeAdvText;var at=_nativeMessageWaitByteOffset;var op=_nativeMessageWaitOpcode965;
        if(at<0)
            return Trace(_activeScript!,0,Sys4VmStopReason.InvalidOperand,0x72,_instructionPointer,
                "Native A5198 0x40000000/0x80000000 without native 0x72 or 0xFA arming is not modelled.");
        //00412048 (0x4000 voice restoration) and 004120B1 (0x200 BGM fade) fall through to 004127D1 in the same pass;
        //both are serviced by the pass-prologue PollNativeBgm (Reviewer507-Tail-00412320-b). Every other bit is exclusive.
        if((NativeHostFlagsA5198&0x3FFFBDFFu)!=0||NativeHostField635D8==0&&(NativeHostFlagsA5198&0x2000)!=0)
            return Trace(_activeScript!,0,Sys4VmStopReason.InvalidOperand,op,at,"Native message wait with a concurrent 00411A40 manager branch is not modelled.");
        if(_nativeInputHost is not ISys4NativeFlaggedInputHost input||_nativeInputCallbacks==null)
            return Trace(_activeScript!,0,Sys4VmStopReason.InvalidOperand,op,at,"Native message wait requires the native input host.");
        var bank=_nativeInputCallbacks;
        try
        {
            if((NativeHostFlagsA5198&0x40000000u)!=0&&TimerState.PollNativeDeadline(nativeAdvLayouts!.WaitIndicatorTimer)>=0)
            {
                owner.DrawWaitIndicator(TextState.NativeField71F2C,TextState.NativeField63A00);
                if(owner.WaitIndicatorFrames63A04==0)throw new NotSupportedException("Native wait-indicator frame count63A04 zero divides by zero");
                TextState.NativeField63A00=(TextState.NativeField63A00+1)%owner.WaitIndicatorFrames63A04;
            }
            if((NativeHostFlagsA5198&0x80000000u)==0)return null;
            //00411390 (AdvanceMesOnWheel==0;59390 auto mode fails closed). Region object VM+5238:
            //C6D4 tracking latch,C6E8 live hit,5640 count;403D20 key match,404CC0 click,403E20 hover.
            bank.ClearPendingMask();bank.AccumulatePendingMask(TakeNativeMessageWheel966()|input.ReadConsumingActionMask());
            var mask=bank.PendingMask;var redraw966=(1u<<owner.Config.WheelKeyUp)|(1u<<owner.Config.WheelKeyDown);var automatic966=true;var label="native-message-wait-pending";var regions=MouseRegionState;var tracking=regions.LifecycleLatch;
            //Snapshots already carry game logical coordinates (same owner as
            //native0x096); never query or move the workstation cursor here.
            if(tracking){InputState.ReadPosition(out var x,out var y);regions.UpdateNativeLogicalHover(x,y);}
            var key=tracking?regions.SelectNativeKeyTarget(mask):-1;
            if(key!=-1)
            {
                DispatchNativeMessageRegion(key,at,true,false);
                TimerState.SleepNativeHostShort(2);NativeHostShortSleeps++;_nativeSleepByteOffset=at;
                return Trace(_activeScript!,0,Sys4VmStopReason.StepLimit,op,at,"native-message-region-key");
            }
            if((mask&0x50)!=0)
            {
                var regionClick=(mask&0x10)!=0&&tracking&&regions.ActiveRegionIndex>=0&&regions.ActiveRegionIndex<regions.Count;
                if(regionClick)DispatchNativeMessageRegion(regions.ReadNativeClickTarget(),at,false,true);
                else
                {
                    RequireNativeReadMarkOwner(); //Refuse before mutation.
                    NativeHostFlagsA5198&=~0x80000000u;HideNativeMessageCaret();
                    MarkNativeReadText(_activeScript!); //No region click.
                }
                if((mask&0x40)!=0){NativeHostFlagsA5198|=0x08000000u;bank.ClearPendingMask();}
                bank.RemovePendingMask(0x10);
                _nativeMessageWaitByteOffset=-1;
                if(regionClick)label="native-message-region-click";
                else{NativeMessageWaitCompletions++;label="native-message-wait-completed";}
            }
            else if((mask&0x20)!=0)
            {
                bank.ClearPendingMask();
                if(EntryControlState.FirstTargetByteOffset<0)automatic966=false; //00411509: 71F30 is -1, return.
                else{RouteNativeMessageCancel966(at,op);label="native-message-cancel-routed";}
            }
            else if((mask&redraw966)!=0&&(TbState&0x80000000u)==0&&owner.Config.ReDrawTextOnKey==1)
            {
                bank.ClearPendingMask(); //0041168B/00411672. Without a caret (0xFA) that is all.
                if((NativeHostFlagsA5198&0x40000000u)!=0)
                {
                    NativeMessageRedrawRefusals966++;
                    NativeMessageRefusal966="Native message redraw 00451E10 is not modelled; input 0x"+mask.ToString("X")+" ignored at "+at.ToString("X")+".";
                }
            }
            else if(tracking) //00411390 has no other branch: every other action bit only reaches the hover test.
            {
                var hover=regions.PollNativeHoverTarget();
                if(hover!=-1){DispatchNativeMessageRegion(hover,at,false,false);label="native-message-region-hover";}
            }
            var auto=automatic966?PollNativeAutoMessage():null;if(auto!=null)label=auto;
            TimerState.SleepNativeHostShort(2);NativeHostShortSleeps++;_nativeSleepByteOffset=at;
            return Trace(_activeScript!,0,label=="native-message-wait-pending"?Sys4VmStopReason.Waiting:Sys4VmStopReason.StepLimit,op,at,label);
        }
        catch(NotSupportedException e)
        {return Trace(_activeScript!,0,Sys4VmStopReason.InvalidOperand,op,at,e.Message);}
    }
    private bool TryNativeMessageWait(Sys4Script script,Sys4Instruction instruction,out string? error)
    {
        //0041C780.
        error=null;var owner=nativeAdvText!;
        if(instruction.ArgumentCount!=1){error="Native wait-for-input operand count differs";return false;}
        if(_nativeInputHost is not ISys4NativeFlaggedInputHost input||_nativeInputCallbacks==null){error="Native wait-for-input requires the native input host";return false;}
        if(owner.Config.AdvanceMesOnWheel!=0){error="Native AdvanceMesOnWheel 00411390 completion is not modelled";return false;}
        if(owner.Device9D738!=1){error="Native wait-indicator GDI path (9D738!=1) is not modelled";return false;}
        EntryControlState.SetProgress(3);
        var held=input.ReadHeldActionMask(); //00466200 into a local.
        if(TextState.NativeField13DC!=0)held|=0x40;
        try
        {
            RefreshNativeReadTextSkip(script);
            if(TextState.NativeField7207C==0&&(held&0x40)==0)
            {
                NativeHostFlagsA5198&=~0x08000000u;
                //0041C86D..0041C894 dispatches the pending indexed voice only
                //when neither read-history nor held skip keeps the skip flag.
                if(VoiceTextPlaybackState.NativeField7209C!=0)
                {
                    VoiceTextPlaybackState.DispatchIndexedVoice(VoiceTextPlaybackState.NativeField7209C,VoiceTextPlaybackState.NativeField720A0,false,AudioState);
                    VoiceTextPlaybackState.CompletePendingPlayback();
                }
            }
            if((NativeHostFlagsA5198&0x08000000u)!=0)RequireNativeReadMarkOwner(); //Skip path marks;refuse before mutation.
            if((NativeHostFlagsA5198&0x08000000u)==0)
            {
                var bank=_nativeInputCallbacks;bank.ClearPendingMask();bank.AccumulatePendingMask(input.ReadConsumingActionMask());bank.ClearPendingMask(); //004661C0 then A519C=0.
                var slot=Read(instruction.Argument(0),out error);if(error!=null)return false;
                TextState.NativeField71F2C=slot;
                owner.DrawWaitIndicator(slot,-1);
                NativeHostFlagsA5198|=0x80000000u;
                if((NativeHostFlagsA5198&0x40000000u)==0)
                {
                    NativeHostFlagsA5198|=0x40000000u;TextState.NativeField63A00=0;
                    nativeAdvLayouts!.WaitIndicatorTimer.Restart(TimerState.ObserveNativeDeadlineOrigin()); //0044C8F0.
                }
                _nativeMessageWaitByteOffset=instruction.ByteOffset;_nativeMessageWaitOpcode965=0x72;_nativeMessageWheelLevel966=InputState.PendingWheelDelta;
            }
            owner.SetNative59394(0);
            if(NativeField59390!=0&&VoiceTextPlaybackState.NativeField7208C==0)
                NativeAutoTimer63784.Start(TimerState.ObserveNativeDeadlineOrigin(),NativeAutoDuration(false));
            if((NativeHostFlagsA5198&0x08000000u)!=0){MarkNativeReadText(script);NativeMessageWaitSkips++;}
        }
        catch(NotSupportedException e){error=e.Message;return false;}
        return true;
    }
    internal int NativePlainWaits965 {get;private set;}
    internal int NativePlainWaitSkips965 {get;private set;}
    // 0xFA, 00417560: a click wait without a wait indicator. Against 0x72 it has no 7207C/13DC test, no indicator, no
    // read mark when skipped, no auto timer start and no write of 59394. It clears 59398; the port has no reader of it.
    private bool TryNativePlainWait965(Sys4Instruction instruction,out string? error)
    {
        error=null;var owner=nativeAdvText!;
        if(instruction.ArgumentCount!=0){error="Native plain wait operand count differs";return false;}
        if(_nativeInputHost is not ISys4NativeFlaggedInputHost input||_nativeInputCallbacks==null){error="Native plain wait requires the native input host";return false;}
        if(owner.Config.AdvanceMesOnWheel!=0){error="Native AdvanceMesOnWheel 00411390 completion is not modelled";return false;}
        EntryControlState.SetProgress(1);
        var held=input.ReadHeldActionMask(); //00417596: 00466200 into a local.
        if((held&0x40)==0)
        {
            NativeHostFlagsA5198&=~0x08000000u;
            if(VoiceTextPlaybackState.NativeField7209C!=0) //004175B1..004175C8.
            {
                VoiceTextPlaybackState.DispatchIndexedVoice(VoiceTextPlaybackState.NativeField7209C,VoiceTextPlaybackState.NativeField720A0,false,AudioState);
                VoiceTextPlaybackState.CompletePendingPlayback();
            }
        }
        if((NativeHostFlagsA5198&0x08000000u)!=0){NativePlainWaitSkips965++;return true;} //004175D8.
        //004661C0 drains the edges into A519C, which is then cleared: a click made before the wait does not end it.
        var bank=_nativeInputCallbacks;bank.AccumulatePendingMask(input.ReadConsumingActionMask());bank.ClearPendingMask();
        NativeHostFlagsA5198|=0x80000000u;_nativeMessageWaitByteOffset=instruction.ByteOffset;_nativeMessageWaitOpcode965=0xFA;_nativeMessageWheelLevel966=InputState.PendingWheelDelta;NativePlainWaits965++;
        return true;
    }
    private bool TryNativeAdvTextInstruction(Sys4Script script,Sys4Instruction instruction,out string? error)
    {
        if(instruction.Opcode==0x72)return TryNativeMessageWait(script,instruction,out error);
        if(instruction.Opcode==0xfa)return TryNativePlainWait965(instruction,out error);
        //Unrecovered draw domains (checked by the 45B710 preflight before any record mutation) stop as InvalidOperand.
        try{return TryNativeAdvTextBody(script,instruction,out error);}
        catch(NotSupportedException e){error=e.Message;return false;}
    }
    private bool TryNativeAdvTextBody(Sys4Script script,Sys4Instruction instruction,out string? error)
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
                //0041D390: progress3, VM+14E9C=op1;the text engine is VM+14938, so this is line spacing text+564.
                return TryNativeLineSpacing794(instruction,out error);
            }
            case 0x6e:
            {
                if(instruction.ArgumentCount!=2){error="Native show-text operand count differs";return false;}
                EntryControlState.SetProgress(5);
                RefreshNativeReadTextSkip(script);
                var flags=TbState;
                if(owner.MessageSpeed14E98!=0&&(NativeHostFlagsA5198&0x08000000u)==0)
                {
                    //0041C4E6: 5939C, 418FF0(2) text, 4198D0(1) slot, 45B710; on nonzero 4198D0(1) into71F2C,
                    // A5198|=0x20000000 and 0044C8C0(14E98) on the 6390C timer (origin timeGetTime).
                    if(owner.Device9D738!=1){error="Native timed reveal Sleep(14E98) path (9D738!=1) is not modelled";return false;}
                    var timedText=ReadNativePresentation698(script,instruction.Argument(1),out error);if(error!=null)return false;
                    var timedSlot=Read(instruction.Argument(0),out error);if(error!=null)return false;
                    if(owner.ShowTimed(timedSlot,timedText,flags)==0)return true;
                    var revealSlot=Read(instruction.Argument(0),out error);if(error!=null)return false;
                    NativeHostFlagsA5198|=0x20000000u;TextState.NativeField71F2C=revealSlot;
                    owner.RevealTimer.Start(TimerState.ObserveNativeDeadlineOrigin(),owner.MessageSpeed14E98);
                    _nativeTimedTextByteOffset=instruction.ByteOffset;_nativeTimedTextOpcode=0x6e;
                    return true;
                }
                var first=Read(instruction.Argument(0),out error);if(error!=null)return false;TextState.NativeField71F2C=first;
                var text=ReadNativePresentation698(script,instruction.Argument(1),out error);if(error!=null)return false;
                var slot=Read(instruction.Argument(0),out error);if(error!=null)return false;
                owner.ShowImmediate(slot,text,flags);return true;
            }
            case 0x196:
            {
                //0041D3C0: progress7;418FF0(3) reading copied into a 1024-byte buffer (1023 bytes at most);no ReadTextSkip/7207C head.
                if(instruction.ArgumentCount!=3){error="Native display-furigana operand count differs";return false;}
                EntryControlState.SetProgress(7);
                var readingText=ReadNativePresentation698(script,instruction.Argument(2),out error,ruby:true);if(error!=null)return false;
                var reading=NativeRubyPresentation704(readingText);
                var flags=TbState;
                if(owner.MessageSpeed14E98==0||(NativeHostFlagsA5198&0x08000000u)!=0)
                {
                    //4198D0(1) into71F2C, 418FF0(2), 4198D0(1), 45C1F0.
                    var first=Read(instruction.Argument(0),out error);if(error!=null)return false;TextState.NativeField71F2C=first;
                    var text=ReadNativePresentation698(script,instruction.Argument(1),out error);if(error!=null)return false;
                    var slot=Read(instruction.Argument(0),out error);if(error!=null)return false;
                    owner.ShowImmediate(slot,text,flags,reading);return true;
                }
                if(owner.Device9D738!=1){error="Native timed reveal Sleep(14E98) path (9D738!=1) is not modelled";return false;}
                var timedText=ReadNativePresentation698(script,instruction.Argument(1),out error);if(error!=null)return false;
                var timedSlot=Read(instruction.Argument(0),out error);if(error!=null)return false;
                if(owner.ShowTimed(timedSlot,timedText,flags,reading)==0)return true;
                var revealSlot=Read(instruction.Argument(0),out error);if(error!=null)return false;
                NativeHostFlagsA5198|=0x20000000u;TextState.NativeField71F2C=revealSlot;
                owner.RevealTimer.Start(TimerState.ObserveNativeDeadlineOrigin(),owner.MessageSpeed14E98);
                _nativeTimedTextByteOffset=instruction.ByteOffset;_nativeTimedTextOpcode=0x196;
                return true;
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
