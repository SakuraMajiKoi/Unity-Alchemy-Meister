#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
// Captured prepared direct-font pool/cache owner. Dynamic font/config/save/factory integration is separate.
internal sealed class Sys4PreparedNativeDirectTextState
{
    private readonly Sys4Vm vm;
    private readonly Sys4NativeSurfaceGeometryRegistry sources;
    private readonly List<Sys4PreparedNativeDirectGlyph> packets;
    private readonly byte[] reference;
    internal readonly Sys4NativeDecoratedGlyphCache Cache=new Sys4NativeDecoratedGlyphCache();
    internal int Native35598 {get;set;}
    internal int Native3147C {get;set;}
    internal int Format {get;}
    internal Sys4PreparedNativeDirectTextState(Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,
        Sys4PreparedNativeDirectGlyph[] packets,byte[] currentReference,int native35598,int native3147C,int? emptyFormat=null)
    {
        if(!sources.SourceSetupAllowed||packets==null||(packets.Length==0?emptyFormat is not (1 or 5 or 6):packets[0]==null)||currentReference==null||currentReference.Length!=20)
            throw new ArgumentException("Explicit inactive direct font pool/source/reference owner required.");
        this.vm=vm;this.sources=sources;this.packets=new List<Sys4PreparedNativeDirectGlyph>(packets);reference=(byte[])currentReference.Clone();
        Format=packets.Length==0?emptyFormat!.Value:packets[0].Glyph.Format;
        foreach(var packet in packets)if(packet==null||packet.Glyph.Format!=Format)
            throw new NotSupportedException("Native mixed-format cache/reset ownership remains required.");
        Native35598=native35598;Native3147C=native3147C;
    }
    internal bool IsOwnedBy(Sys4Vm owner,Sys4NativeSurfaceGeometryRegistry table)=>ReferenceEquals(owner,vm)&&ReferenceEquals(table,sources);
    internal Sys4PreparedNativeDirectGlyph Packet(int id)=>packets[id-1];
    internal int PacketCount=>packets.Count;
    internal int AddPreparedPacket(Sys4PreparedNativeDirectGlyph packet)
    {
        //Setup-only append; existing IDs and decorated residency are unchanged.
        if(!sources.SourceSetupAllowed||packet==null||packet.Glyph.Format!=Format)throw new InvalidOperationException("Inactive same-format prepared glyph packet required.");
        packets.Add(packet);return packets.Count;
    }
    internal byte ReferenceByte(int offset)=>reference[offset];
    internal void ApplyCalibration(Sys4PreparedNativeDirectGlyph packet)
    {
        //51910 tall branch writes31424; all other branches retain the live current geometry.
        if(packet.WritesCurrentReference)for(var b=0;b<20;b++)reference[b]=packet.ReadByte(60+b);
    }
    internal void ApplyFontRebuild(Sys4PreparedNativeFontLayout layout)
    {
        if(!sources.SourceSetupAllowed)throw new InvalidOperationException("Native font rebuild cannot publish during source/manager ownership.");
        for(var b=0;b<20;b++)reference[b]=layout.ReadByte(336+b);
        //52320 retains35598/3147C and decorated residency;413DC0 owns changed548 reset.
    }
}
internal sealed class Sys4PreparedNativeDirectText:ISys4PreparedNativeTextCommands
{
    private readonly Sys4Vm vm;
    private readonly Sys4NativeSurfaceGeometryRegistry sources;
    private readonly Sys4PreparedNativeSurfaceWriter writer;
    private readonly Sys4PreparedNativeDirectTextState shared;
    private readonly Sys4PreparedNativeFont baseFont;
    private readonly Dictionary<uint,int> selectedPackets=new Dictionary<uint,int>();
    private readonly Dictionary<string,byte[]> strings=new Dictionary<string,byte[]>(StringComparer.Ordinal);
    private PreparedVocabulary? preparedVocabulary;
    private readonly Dictionary<long,Sys4PreparedNativeTextEllipse> ellipses=new Dictionary<long,Sys4PreparedNativeTextEllipse>();
    private readonly byte[] scratch=new byte[32];
    private readonly string face;
    private readonly int requested,aspect,effect,weight,rawHeight,familyIndex,extentMode,baselineAscent;
    private readonly short referenceAdvance;
    private readonly int styleEpoch,faceEpoch,weightEpoch,effectEpoch,aspectEpoch;
    private readonly Sys4PreparedNativeFontSession? fontSession;
    private readonly int fontNode;
    private bool drawing;
    internal Sys4PreparedNativeDirectText(Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedNativeSurfaceWriter writer,
        Sys4PreparedNativeDirectTextState shared,Sys4PreparedNativeFont baseFont,int requestedSize,int native313D0,
        int existingFamilyIndex,int blankExtentMode,short referenceAdvance,int referenceAscent)
        :this(vm,sources,writer,shared,baseFont,requestedSize,native313D0,existingFamilyIndex,blankExtentMode,referenceAdvance,referenceAscent,null,0,vm.TextState.NativeField55C)
    {}
    internal Sys4PreparedNativeDirectText(Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedNativeSurfaceWriter writer,
        Sys4PreparedNativeDirectTextState shared,Sys4PreparedNativeFont baseFont,int requestedSize,int native313D0,
        int existingFamilyIndex,int blankExtentMode,short referenceAdvance,int referenceAscent,Sys4PreparedNativeFontSession? fontSession,int fontNode,int nativeEffect)
    {
        if(!sources.SourceSetupAllowed||!writer.IsOwnedBy(sources)||!shared.IsOwnedBy(vm,sources)||(uint)native313D0>2||(uint)nativeEffect>3||
            fontSession!=null&&(!fontSession.IsOwnedBy(vm,sources)||!fontSession.UsesSharedState(shared)))
            throw new ArgumentException("Direct text requires inactive same VM/source/pool/writer owner and proven aspect/effect.");
        this.vm=vm;this.sources=sources;this.writer=writer;this.shared=shared;this.baseFont=baseFont;
        requested=requestedSize;aspect=native313D0;effect=nativeEffect;familyIndex=existingFamilyIndex;extentMode=blankExtentMode;this.referenceAdvance=referenceAdvance;this.fontSession=fontSession;this.fontNode=fontNode;
        var raw=baseFont.CopySelectedLogFont();rawHeight=BitConverter.ToInt32(raw,0);weight=BitConverter.ToInt32(raw,16);
        var length=Array.IndexOf(raw,(byte)0,28,32)-28;face=Sys4TextEncoding.ShiftJis.GetString(raw,28,length);
        if(fontSession!=null)
        {
            var node=fontSession.PreparedNode(fontNode);var ansiFace=new byte[length];Buffer.BlockCopy(raw,28,ansiFace,0,length);
            if(node.History.FindPrimary(ansiFace)!=familyIndex||node.Layout.ReferenceAdvance!=referenceAdvance||node.Layout.ReferenceAscent!=referenceAscent||node.Gdi.MetricWord(4,4)!=baseFont.Ascent)
                throw new ArgumentException("Native direct profile must use selected history and owned base/reference metrics.");
        }
        baselineAscent=aspect==1?referenceAscent:baseFont.Ascent;
        styleEpoch=vm.TextState.StyleChangeCount;faceEpoch=vm.TextState.FontFaceSetCount;weightEpoch=vm.TextState.FontWeightSetCount;effectEpoch=vm.TextState.NativeField55CSetCount;aspectEpoch=vm.TextState.NativeField313D0SetCount;
        SelectPackets(raw);
        if(requested<1||requested>4096||familyIndex<1||familyIndex>4094||selectedPackets.Count==0||
            !(fontSession==null?Current():fontSession.KnowsTextProfile(fontNode,effect,raw,requested,aspect,weight,face)))
            throw new ArgumentException("Captured direct profile must match current logical/native font and existing history.");
    }
    private int scannedPackets;
    private void SelectPackets(byte[] raw)
    {
        for(var n=scannedPackets+1;n<=shared.PacketCount;n++)
        {
            var packet=shared.Packet(n);
            var matches=packet.MatchesBase(raw,requested,aspect,0);
            if(matches&&fontSession!=null){var node=fontSession.PreparedNode(fontNode);matches=packet.MatchesQuery(raw,requested,aspect,0,node.CatalogIndex,node.CatalogPitch,unchecked((uint)node.Layout.ReadIntReferenceBox()));}
            if(matches)selectedPackets[packet.Character]=n;
        }
        scannedPackets=shared.PacketCount;
    }
    // Script-load boundary: select packets appended to the shared pool since the last scan (same matching rule; existing selections unchanged).
    internal void SelectAppendedPackets()
    {
        if(drawing||!sources.SourceSetupAllowed)throw new InvalidOperationException("Inactive direct text owner required to select appended packets.");
        SelectPackets(baseFont.CopySelectedLogFont());
    }
    public bool IsOwnedBy(Sys4Vm owner,Sys4NativeSurfaceGeometryRegistry table)=>ReferenceEquals(owner,vm)&&ReferenceEquals(table,sources);
    internal bool IsBoundToFontSession(Sys4PreparedNativeFontSession owner,int node,int nativeEffect)=>ReferenceEquals(owner,fontSession)&&fontNode==node&&effect==nativeEffect;
    private bool Current()=>fontSession!=null?fontSession.IsCurrentTextProfile(fontNode,effect):vm.TextState.StyleChangeCount==styleEpoch&&vm.TextState.FontFaceSetCount==faceEpoch&&vm.TextState.FontWeightSetCount==weightEpoch&&
        vm.TextState.NativeField55CSetCount==effectEpoch&&vm.TextState.NativeField313D0SetCount==aspectEpoch&&vm.TextState.FontSize==requested&&vm.TextState.FontWeight==weight&&
        vm.TextState.NativeField55C==effect&&vm.TextState.NativeField313D0==aspect&&string.Equals(vm.TextState.FontFace,face,StringComparison.Ordinal);
    private bool CanPrepare()=>fontSession!=null||Current(); //Strongly validated immutable native node; active selection remains Current().
    private static long EllipseKey(int x,int y)=>((long)(uint)x<<32)|(uint)y;
    internal void PrepareEllipseProfile(Sys4PreparedNativeTextEllipse profile)
    {
        if(profile==null||effect!=3||drawing||!sources.SourceSetupAllowed||!CanPrepare())throw new InvalidOperationException("Inactive current ellipse owner required.");
        ellipses[EllipseKey(profile.RadiusX,profile.RadiusY)]=profile;
    }
    internal void PrepareString(string text)=>PrepareString(EncodedString.Encode(text));
    // Same preparation from one immutable encoding shared by every profile (each profile still runs its own preflight; the bytes are only read).
    internal void PrepareString(EncodedString encoded)
    {
        if(drawing||!sources.SourceSetupAllowed||!CanPrepare())throw new InvalidOperationException("Inactive current direct text owner required.");
        if(encoded==null)throw new ArgumentNullException(nameof(encoded));
        if(strings.ContainsKey(encoded.Text)||preparedVocabulary!=null&&preparedVocabulary.Contains(encoded.Text))return;
        Preflight(encoded.Bytes,encoded.Length);strings.Add(encoded.Text,encoded.Bytes);
    }
    // Shared immutable admission only, scoped to the exact native packet pool,
    // metrics and selection. VM/node/effect owners and extension maps stay local.
    internal sealed class PreparedVocabulary
    {
        private readonly Sys4PreparedNativeDirectText proof;
        private readonly int packetGeneration;
        private readonly Dictionary<string,byte[]> admitted;
        internal PreparedVocabulary(Sys4PreparedNativeDirectText proof,IEnumerable<EncodedString> encoded)
        {
            this.proof=proof;packetGeneration=proof.shared.PacketCount;
            var pending=new Dictionary<string,byte[]>(StringComparer.Ordinal);
            foreach(var item in encoded)
            {
                if(pending.ContainsKey(item.Text))continue;
                proof.Preflight(item.Bytes,item.Length);pending.Add(item.Text,item.Bytes);
            }
            admitted=pending; // publish only after the complete batch succeeds
        }
        internal bool Contains(string text)=>admitted.ContainsKey(text);
        internal bool TryGet(string text,out byte[] bytes)=>admitted.TryGetValue(text,out bytes!);
        internal bool Matches(Sys4PreparedNativeDirectText target)
        {
            if(!ReferenceEquals(proof.shared,target.shared)||!ReferenceEquals(proof.baseFont,target.baseFont)||packetGeneration!=target.shared.PacketCount||
                proof.requested!=target.requested||proof.aspect!=target.aspect||proof.effect!=target.effect||proof.extentMode!=target.extentMode||
                proof.selectedPackets.Count!=target.selectedPackets.Count)return false;
            foreach(var item in proof.selectedPackets)
                if(!target.selectedPackets.TryGetValue(item.Key,out var id)||id!=item.Value)return false;
            return true;
        }
    }
    internal PreparedVocabulary PrepareVocabulary(IEnumerable<EncodedString> encoded)
    {
        if(drawing||!sources.SourceSetupAllowed||!CanPrepare()||encoded==null)throw new InvalidOperationException("Inactive current vocabulary preparation required.");
        return new PreparedVocabulary(this,encoded);
    }
    internal void UsePreparedVocabulary(PreparedVocabulary vocabulary)
    {
        if(drawing||!sources.SourceSetupAllowed||!CanPrepare()||preparedVocabulary!=null||vocabulary==null||!vocabulary.Matches(this))
            throw new InvalidOperationException("Prepared vocabulary requires exact inactive packet/metrics/profile identity.");
        preparedVocabulary=vocabulary;
    }
    internal sealed class EncodedString
    {
        internal readonly string Text;internal readonly byte[] Bytes;internal readonly int Length;
        private EncodedString(string text,byte[] bytes,int length){Text=text;Bytes=bytes;Length=length;}
        internal static EncodedString Encode(string text)
        {
            if(text==null)throw new ArgumentNullException(nameof(text));
            var bytes=Sys4TextEncoding.ShiftJis.GetBytes(text);var length=Array.IndexOf(bytes,(byte)0);if(length<0)length=bytes.Length;
            return new EncodedString(text,bytes,length);
        }
    }
    private static uint Character(byte[] bytes,int length,ref int at)
    {
        var first=bytes[at++];if(first<0x80||first>=0xa0&&first<=0xdf)return first;
        if(at>=length)throw new NotSupportedException("Native incomplete double-byte failure remains unrecovered.");return ((uint)first<<8)|bytes[at++];
    }
    private static bool Blank(uint character)=>character<=0x20||character==0x7f||character==0x8140;
    private int Extent(uint character)
    {
        if(character<0x20||character==0x7f)throw new NotSupportedException("Native configured control extent remains nondeterministic.");
        return baseFont.GetGlyph(character,0).TextExtent.Width;
    }
    private void Preflight(byte[] bytes,int length)
    {
        for(var at=0;at<length&&bytes[at]!=0;)
        {
            var character=Character(bytes,length,ref at);
            if(Blank(character)){if(extentMode==1&&(effect==0||aspect<=1))Extent(character);continue;}
            if(!selectedPackets.TryGetValue(character,out var id))throw new NotSupportedException("Native current direct glyph query remains unprepared.");
            if(effect!=0&&!shared.Packet(id).Glyph.HasBitmap)throw new NotSupportedException("Native zero-bitmap cache allocation policy remains unrecovered.");
        }
    }
    public bool FormatNumeric(int value,int width,uint flags,ref int x,byte[] output,out int length)
    {
        length=0;if(drawing||!Current())return false;var extent=unchecked(-rawHeight);
        if(extentMode==1)extent=(flags&0x10000)!=0?unchecked(Extent(0x20)*2):Extent(0x8140);
        length=Sys4NativeNumericText.Format(value,width,flags,extent,ref x,output,scratch);return true;
    }
    // Opaque diagnostic of the last refused draw: 1 unprepared string,2 reentry,3 sources busy,4 stale font selection,5 texture write refused.
    internal int LastDrawFailure{get;private set;}
    public bool DrawText(int slot,int x,int y,string text)
    {
        if(!sources.TryReadTextSource(slot,out var geometry))return false;
        if(geometry==null||text.Length==0||text[0]=='\0')return true;
        if(!strings.TryGetValue(text,out var bytes)&&!(preparedVocabulary!=null&&preparedVocabulary.TryGet(text,out bytes))){LastDrawFailure=1;return false;}var length=Array.IndexOf(bytes,(byte)0);if(length<0)length=bytes.Length;
        return Draw(slot,geometry,x,y,bytes,length);
    }
    public bool DrawAnsi(int slot,int x,int y,byte[] bytes,int length)
    {
        if(bytes==null||(uint)length>(uint)bytes.Length)return false;
        if(!sources.TryReadTextSource(slot,out var geometry))return false;if(geometry==null||length==0||bytes[0]==0)return true;
        return Draw(slot,geometry,x,y,bytes,length);
    }
    private bool Draw(int slot,Sys4NativeSurfaceGeometry geometry,int x,int y,byte[] bytes,int length)
    {
        if(drawing||!sources.SourceSetupAllowed||!Current()){LastDrawFailure=drawing?2:!sources.SourceSetupAllowed?3:4;return false;}
        writer.RequireTextBinding(slot,geometry);Preflight(bytes,length);
        Sys4PreparedNativeTextEllipse? ellipse=null;
        if(effect==3&&!ellipses.TryGetValue(EllipseKey(vm.TextState.LayoutFirst,vm.TextState.LayoutSecond),out ellipse))throw new NotSupportedException("Native direct ellipse remains unprepared.");
        drawing=true;
        try
        {
            shared.Native35598=0;if(geometry.Width==0||geometry.Height==0)return true;
            if(!sources.BeginTextureWriteForCommand(slot,out _)){LastDrawFailure=5;return false;}
            try
            {
                var baseline=unchecked(y+baselineAscent);var temporary=false;var bounds=geometry.Bounds;
                for(var at=0;at<length&&bytes[at]!=0;)
                {
                    var character=Character(bytes,length,ref at);
                    if(Blank(character))
                    {
                        var configured=extentMode==1&&(effect==0||aspect<=1)?Extent(character):0;
                        x=unchecked(x+Sys4NativeDirectTextAdvance.Resolve(aspect,effect,character,true,0,referenceAdvance,extentMode,configured,requested));continue;
                    }
                    var id=selectedPackets[character];Sys4PreparedNativeDirectGlyph packet;
                    if(effect==0)
                    {
                        if(aspect!=0&&temporary){temporary=false;shared.Native3147C=0;}
                        packet=shared.Packet(id);shared.ApplyCalibration(packet);
                        if(packet.Calibrated){temporary=true;shared.Native3147C=1;}
                    }
                    else
                    {
                        var key=Sys4NativeDecoratedGlyphKey.Create(rawHeight,weight,familyIndex,(ushort)character);
                        if(!shared.Cache.TryFind(key,out _,out var resident))
                        {shared.Cache.BeginMiss();packet=shared.Packet(id);shared.ApplyCalibration(packet);shared.Cache.CompleteMiss(key,id);}
                        else packet=shared.Packet(resident);
                    }
                    var glyph=packet.Glyph;
                    if(glyph.HasBitmap)
                    {
                        if(effect==1)writer.DrawGlyph(slot,geometry,new Sys4NativeGlyphPacket(shared.Format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,unchecked(x+vm.TextState.LayoutFirst),unchecked(baseline+vm.TextState.LayoutSecond),bounds),glyph.Bitmap,vm.TextState.SecondaryColorBgr);
                        if(effect==3)for(var n=0;n<ellipse!.Count;n++){var point=ellipse.Get(n);writer.DrawGlyph(slot,geometry,new Sys4NativeGlyphPacket(shared.Format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,unchecked(x+point.X),unchecked(baseline+point.Y),bounds),glyph.Bitmap,vm.TextState.SecondaryColorBgr);}
                        writer.DrawGlyph(slot,geometry,new Sys4NativeGlyphPacket(shared.Format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,x,baseline,bounds),glyph.Bitmap,vm.TextState.PrimaryColorBgr);
                        if(effect==2)writer.DrawGlyph(slot,geometry,new Sys4NativeGlyphPacket(shared.Format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,x,baseline,bounds),glyph.ArithmeticShiftBitmap,vm.TextState.PrimaryColorBgr);
                    }
                    x=unchecked(x+Sys4NativeDirectTextAdvance.Resolve(aspect,effect,character,false,(short)glyph.AdvanceX,referenceAdvance,extentMode,0,requested));
                }
            }
            finally{if(!sources.EndTextureWriteForCommand(slot))throw new InvalidOperationException("Native direct text texture unlock failed.");}
            return true;
        }
        finally{drawing=false;}
    }
}
}
