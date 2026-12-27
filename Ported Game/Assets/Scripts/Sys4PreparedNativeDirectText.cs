#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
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
        Format=packets.Length==0?emptyFormat!.Value:packets[0].Format964;
        foreach(var packet in packets)if(packet==null||packet.Format964!=Format)
            throw new NotSupportedException("Native mixed-format cache/reset ownership remains required.");
        Native35598=native35598;Native3147C=native3147C;
    }
    internal bool IsOwnedBy(Sys4Vm owner,Sys4NativeSurfaceGeometryRegistry table)=>ReferenceEquals(owner,vm)&&ReferenceEquals(table,sources);
    internal Sys4PreparedNativeDirectGlyph Packet(int id)=>packets[id-1];
    internal int PacketCount=>packets.Count;
    //690: multiple effect/node profiles ask the same immutable glyph query.
    //Retain the original ordered scan (last matching character wins) once per
    //exact query, then scan only appended packet IDs. The cache belongs to this
    //pool; it contains no native cache residency or mutable font/VM state.
    internal static bool DiagnosticVerifyPacketIndex;
    internal static bool DiagnosticVerifyPacketSnapshots937;
    internal long PacketIndexQueries {get;private set;}
    internal long PacketIndexVisits {get;private set;}
    internal long PacketIndexOracleVisits {get;private set;}
    private sealed class PacketSelection
    {
        internal int Scanned,Taken953,VerifiedCount937=-1;
        internal readonly Sys4GlyphPacketSelection937 Selected=new();
    }
    private readonly Dictionary<(Sys4GdiFontFacts953.Record Raw,int Size,int Aspect,bool Query,int Index,int Pitch,uint Box),PacketSelection> selections=new();
    // 953: packet IDs by the exact query that matches them (MatchesQuery at flag0), in append order. A full query
    // visits only its own packets; the base query still scans the pool, because it spans several of these lists.
    private readonly Dictionary<(Sys4GdiFontFacts953.Record Raw,int Size,int Aspect,int Index,int Pitch,uint Box),List<int>> queryPackets953=new();
    private int grouped953;
    private void GroupPackets953()
    {
        for(;grouped953<packets.Count;grouped953++)
        {
            var p=packets[grouped953];if(p.LocalSize!=p.RequestedSize||p.Native31478!=0)continue;
            var key=(p.BaseRecord953,p.RequestedSize,p.Aspect,p.CatalogIndex,p.CatalogPitch,p.ReferenceBox);
            if(!queryPackets953.TryGetValue(key,out var ids))queryPackets953.Add(key,ids=new List<int>());
            ids.Add(grouped953+1);
        }
    }
    internal Sys4GlyphPacketSelection937.Snapshot SelectPackets(byte[] raw,int size,int aspect,bool query,int index,int pitch,uint box)=>SelectPackets(raw,new Sys4GdiFontFacts953.Record(raw),size,aspect,query,index,pitch,box);
    internal Sys4GlyphPacketSelection937.Snapshot SelectPackets(byte[] raw,Sys4GdiFontFacts953.Record record,int size,int aspect,bool query,int index,int pitch,uint box)
    {
        if(!sources.SourceSetupAllowed)throw new InvalidOperationException("Packet index selection requires inactive source setup.");
        var key=(record,size,aspect,query,query?index:0,query?pitch:0,query?box:0u);
        if(!selections.TryGetValue(key,out var selection)){selection=new PacketSelection();selections.Add(key,selection);}
        bool Matches(Sys4PreparedNativeDirectGlyph p)=>query?p.MatchesQuery(raw,size,aspect,0,index,pitch,box):p.MatchesBase(raw,size,aspect,0);
        PacketIndexQueries++;
        if(query)
        {
            if(selection.Scanned<packets.Count)
            {
                GroupPackets953();
                if(queryPackets953.TryGetValue((record,size,aspect,index,pitch,box),out var ids))
                    for(;selection.Taken953<ids.Count;selection.Taken953++)
                    {var n=ids[selection.Taken953];PacketIndexVisits++;selection.Selected.Set(Packet(n).Character,n);}
            }
        }
        else for(var n=selection.Scanned+1;n<=packets.Count;n++)
        {
            var packet=Packet(n);PacketIndexVisits++;
            if(Matches(packet))selection.Selected.Set(packet.Character,n);
        }
        selection.Scanned=packets.Count;
        var captured=selection.Selected.Capture();
        if(DiagnosticVerifyPacketIndex||DiagnosticVerifyPacketSnapshots937&&selection.VerifiedCount937!=packets.Count)
        {
            var oracle=new Dictionary<uint,int>();
            for(var n=1;n<=packets.Count;n++){var packet=Packet(n);PacketIndexOracleVisits++;if(Matches(packet))oracle[packet.Character]=n;}
            if(oracle.Count!=captured.Count||oracle.Any(p=>!captured.TryGetValue(p.Key,out var id)||id!=p.Value))
                throw new InvalidOperationException("Direct glyph index differs from complete ordered packet scan.");
            selection.VerifiedCount937=packets.Count;
        }
        return captured;
    }
    internal int PacketSnapshotBuilds937=>selections.Values.Sum(s=>s.Selected.SnapshotBuilds);
    internal int AddPreparedPacket(Sys4PreparedNativeDirectGlyph packet)
    {
        //Setup-only append; existing IDs and decorated residency are unchanged.
        if(!sources.SourceSetupAllowed||packet==null||packet.Format964!=Format)throw new InvalidOperationException("Inactive same-format prepared glyph packet required.");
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
    private Sys4GlyphPacketSelection937.Snapshot selectedPackets=null!;
    private readonly Dictionary<string,byte[]> strings=new Dictionary<string,byte[]>(StringComparer.Ordinal);
    private PreparedVocabulary? preparedVocabulary;
    private PreparedVocabulary[] appendedVocabularies953=Array.Empty<PreparedVocabulary>(); // 953: shared tables of strings appended later
    private bool TryAppended953(string text,out byte[] bytes)
    {
        foreach(var vocabulary in appendedVocabularies953)if(vocabulary.TryGet(text,out bytes))return true;
        bytes=null!;return false;
    }
    private string[][] numericTemplates=Array.Empty<string[]>();private bool[][] plainSlots965=Array.Empty<bool[]>();
    internal sealed class PreparedNumericTemplates
    {
        internal readonly string[][] Parts;internal readonly bool[][] Plain965; // per slot: true for the half-width text of 0x1C8
        private readonly string[] originals;
        private readonly char[] slots;
        internal PreparedNumericTemplates(IEnumerable<string> templates,char slot,char plain965='\0')
        {
            originals=templates.ToArray();slots=plain965=='\0'?new[]{slot}:new[]{slot,plain965};Parts=originals.Select(t=>t.Split(slots)).ToArray();
            Plain965=originals.Select(t=>t.Where(c=>Array.IndexOf(slots,c)>=0).Select(c=>c!=slot).ToArray()).ToArray();
        }
        internal void Verify()
        {
            //Diagnostic comparison with the previous per-profile compilation.
            for(var n=0;n<originals.Length;n++)if(!Parts[n].SequenceEqual(originals[n].Split(slots)))
                throw new InvalidOperationException("Shared numeric template differs from original per-profile compilation.");
        }
    }
    // 671 numeric templates (Sys4CanonicalDirectText.NumericTemplates): fixed parts around integer slots, bound once while inactive.
    internal void UseNumericTemplates(IEnumerable<string> templates,char slot)
        =>UseNumericTemplates(new PreparedNumericTemplates(templates,slot));
    internal void UseNumericTemplates(PreparedNumericTemplates templates)
    {
        if(drawing||!sources.SourceSetupAllowed||numericTemplates.Length!=0)throw new InvalidOperationException("Numeric templates require one inactive binding.");
        if(templates==null)throw new ArgumentNullException(nameof(templates));
        if(Sys4PreparedNativeDirectTextState.DiagnosticVerifyPacketIndex)templates.Verify();
        numericTemplates=templates.Parts;plainSlots965=templates.Plain965;
    }
    // Admission of a runtime 0x193 string: fixed parts in order, each slot exactly the canonical operand text of one signed32 value
    // (Sys4NativeOperandText, no leading zeros), then the same character preflight as a planned string. Admitted strings are cached.
    private bool TryAdmitNumeric(string text,out byte[] bytes)
    {
        bytes=null!;
        for(var n=0;n<numericTemplates.Length;n++)
        {
            if(!Matches(numericTemplates[n],plainSlots965[n],0,text,0))continue;
            var encoded=EncodedString.Encode(text);Preflight(encoded.Bytes,encoded.Length);strings[text]=bytes=encoded.Bytes;NumericAdmissions++;return true;
        }
        return false;
    }
    internal int NumericAdmissions{get;private set;}
    private static readonly string[] DigitText=Enumerable.Range(0,10).Select(Sys4NativeOperandText.IntegerText).ToArray();
    private static readonly string MinusText=Sys4NativeOperandText.IntegerText(-1).Substring(0,Sys4NativeOperandText.IntegerText(-1).Length-DigitText[1].Length);
    internal static bool Matches(string[] parts,bool[] plain,int part,string text,int at)
    {
        if(string.CompareOrdinal(text,at,parts[part],0,parts[part].Length)!=0||text.Length-at<parts[part].Length)return false;at+=parts[part].Length;
        if(part==parts.Length-1)return at==text.Length;
        if(plain[part])
        {
            for(var end=at+(at<text.Length&&text[at]=='-'?1:0);end<text.Length&&text[end]>='0'&&text[end]<='9';)
            {
                end++;var slice=text.Substring(at,end-at);
                if(int.TryParse(slice,System.Globalization.NumberStyles.AllowLeadingSign,System.Globalization.CultureInfo.InvariantCulture,out var value)&&value.ToString(System.Globalization.CultureInfo.InvariantCulture)==slice&&Matches(parts,plain,part+1,text,end))return true;
                if(end-at>11)return false;
            }
            return false;
        }
        var start=at;if(string.CompareOrdinal(text,at,MinusText,0,MinusText.Length)==0&&text.Length-at>=MinusText.Length)at+=MinusText.Length;
        for(var end=at;;)
        {
            var d=Array.FindIndex(DigitText,x=>text.Length-end>=x.Length&&string.CompareOrdinal(text,end,x,0,x.Length)==0);if(d<0)return false;end+=DigitText[d].Length;
            var slice=text.Substring(start,end-start);
            if(int.TryParse(ToAscii(slice),out var value)&&Sys4NativeOperandText.IntegerText(value)==slice&&Matches(parts,plain,part+1,text,end))return true;
            if(end-start>40)return false;
        }
    }
    private static string ToAscii(string slice)
    {
        var b=new System.Text.StringBuilder();
        for(var i=0;i<slice.Length;)
        {
            if(string.CompareOrdinal(slice,i,MinusText,0,MinusText.Length)==0&&slice.Length-i>=MinusText.Length){b.Append('-');i+=MinusText.Length;continue;}
            var d=Array.FindIndex(DigitText,x=>slice.Length-i>=x.Length&&string.CompareOrdinal(slice,i,x,0,x.Length)==0);if(d<0)return "x";b.Append((char)('0'+d));i+=DigitText[d].Length;
        }
        return b.ToString();
    }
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
        var font971=Selected971.Of(baseFont);var raw=font971.Raw;rawHeight=font971.Height;weight=font971.Weight;face=font971.Face;
        if(fontSession!=null)
        {
            var node=fontSession.PreparedNode(fontNode);
            if(font971.Family(node.History)!=familyIndex||node.Layout.ReferenceAdvance!=referenceAdvance||node.Layout.ReferenceAscent!=referenceAscent||node.Gdi.MetricWord(4,4)!=baseFont.Ascent)
                throw new ArgumentException("Native direct profile must use selected history and owned base/reference metrics.");
        }
        baselineAscent=aspect==1?referenceAscent:baseFont.Ascent;
        styleEpoch=vm.TextState.StyleChangeCount;faceEpoch=vm.TextState.FontFaceSetCount;weightEpoch=vm.TextState.FontWeightSetCount;effectEpoch=vm.TextState.NativeField55CSetCount;aspectEpoch=vm.TextState.NativeField313D0SetCount;
        SelectPackets(font971);
        if(requested<1||requested>4096||familyIndex<1||familyIndex>4094||selectedPackets.Count==0||
            !(fontSession==null?Current():fontSession.KnowsTextProfile(fontNode,effect,raw,requested,aspect,weight,face,ref font971.Proven)))
            throw new ArgumentException("Captured direct profile must match current logical/native font and existing history.");
    }
    // 971: what every profile reads out of its base font, once per font object. A font, its selected record, a family history and a layout never
    // change after they are made; Raw and the ANSI name stay in here and are only read.
    private sealed class Selected971
    {
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Sys4PreparedNativeFont,Selected971> known=new();
        internal static Selected971 Of(Sys4PreparedNativeFont font)=>known.GetValue(font,f=>new Selected971(f.CopySelectedLogFont()));
        internal readonly byte[] Raw;internal readonly Sys4GdiFontFacts953.Record Record;internal readonly int Height,Weight;internal readonly string Face;private readonly byte[] ansi;
        internal Sys4PreparedNativeFontLayout? Proven; // the last layout whose selected record was compared with Raw and is the same
        private sealed class Asked{internal readonly Sys4PreparedNativeFontFamilyHistory History;internal readonly int Family;internal Asked(Sys4PreparedNativeFontFamilyHistory history,int family){History=history;Family=family;}}
        private volatile Asked? asked971;
        private Selected971(byte[] raw)
        {
            Raw=raw;Record=new Sys4GdiFontFacts953.Record(raw);Height=BitConverter.ToInt32(raw,0);Weight=BitConverter.ToInt32(raw,16);
            var length=Array.IndexOf(raw,(byte)0,28,32)-28;Face=Sys4TextEncoding.ShiftJis.GetString(raw,28,length);ansi=new byte[length];Buffer.BlockCopy(raw,28,ansi,0,length);
        }
        internal int Family(Sys4PreparedNativeFontFamilyHistory history){var last=asked971;if(last==null||!ReferenceEquals(last.History,history))asked971=last=new Asked(history,history.FindPrimary(ansi));return last.Family;}
    }
    private void SelectPackets(Selected971 font)
    {
        var node=fontSession?.PreparedNode(fontNode);
        selectedPackets=shared.SelectPackets(font.Raw,font.Record,requested,aspect,node!=null,node?.CatalogIndex??0,node?.CatalogPitch??0,node==null?0u:unchecked((uint)node.Layout.ReadIntReferenceBox()));
    }
    // Script-load boundary: select packets appended to the shared pool since the last scan (same matching rule; existing selections unchanged).
    internal void SelectAppendedPackets()
    {
        if(drawing||!sources.SourceSetupAllowed)throw new InvalidOperationException("Inactive direct text owner required to select appended packets.");
        SelectPackets(Selected971.Of(baseFont));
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
        if(strings.ContainsKey(encoded.Text)||preparedVocabulary!=null&&preparedVocabulary.Contains(encoded.Text)||TryAppended953(encoded.Text,out _))return;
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
        // 953: the same admission decided once per distinct character of the panel. A string is refused exactly when one
        // of its characters is, so any refusal runs the ordered scan above, which raises the original first error.
        internal PreparedVocabulary(Sys4PreparedNativeDirectText proof,PreparedPanel953 panel)
        {
            this.proof=proof;packetGeneration=proof.shared.PacketCount;
            admitted=proof.AdmitsAll953(panel)?panel.Admitted:new PreparedVocabulary(proof,panel.Encoded).admitted;
        }
        internal bool Contains(string text)=>admitted.ContainsKey(text);
        internal bool TryGet(string text,out byte[] bytes)=>admitted.TryGetValue(text,out bytes!);
        internal bool Matches(Sys4PreparedNativeDirectText target)
        {
            if(!ReferenceEquals(proof.shared,target.shared)||!ReferenceEquals(proof.baseFont,target.baseFont)||packetGeneration!=target.shared.PacketCount||
                proof.requested!=target.requested||proof.aspect!=target.aspect||proof.effect!=target.effect||proof.extentMode!=target.extentMode||
                proof.selectedPackets.Count!=target.selectedPackets.Count)return false;
            if(ReferenceEquals(proof.selectedPackets,target.selectedPackets))return true;
            foreach(var item in proof.selectedPackets)
                if(!target.selectedPackets.TryGetValue(item.Key,out var id)||id!=item.Value)return false;
            return true;
        }
    }
    // One immutable encoded string set shared by every profile: its lookup table and its distinct characters.
    internal sealed class PreparedPanel953
    {
        internal readonly EncodedString[] Encoded;
        internal readonly Dictionary<string,byte[]> Admitted=new Dictionary<string,byte[]>(StringComparer.Ordinal); // never written after construction
        internal readonly uint[] Characters;internal readonly bool Complete;
        internal PreparedPanel953(EncodedString[] encoded)
        {
            Encoded=encoded;Complete=true;var seen=new bool[65536];var characters=new List<uint>();
            foreach(var item in encoded)
            {
                if(Admitted.ContainsKey(item.Text))continue;Admitted.Add(item.Text,item.Bytes);
                for(var at=0;at<item.Length&&item.Bytes[at]!=0;)
                {
                    uint character=item.Bytes[at++];
                    if(!(character<0x80||character>=0xa0&&character<=0xdf)){if(at>=item.Length){Complete=false;break;}character=(character<<8)|item.Bytes[at++];}
                    if(!seen[character]){seen[character]=true;characters.Add(character);}
                }
            }
            Characters=characters.ToArray();
        }
    }
    private bool AdmitsAll953(PreparedPanel953 panel)
    {
        if(!panel.Complete)return false;
        foreach(var character in panel.Characters)
        {
            if(Blank(character))
            {
                if(extentMode==1&&(effect==0||aspect<=1)&&(character<0x20||character==0x7f||!baseFont.HasGlyph953(character,0)))return false;
            }
            else if(!selectedPackets.TryGetValue(character,out var id)||effect!=0&&shared.Packet(id).KnownWithoutBitmap964)return false;
        }
        return true;
    }
    internal PreparedVocabulary PrepareVocabulary(PreparedPanel953 panel)
    {
        if(drawing||!sources.SourceSetupAllowed||!CanPrepare()||panel==null)throw new InvalidOperationException("Inactive current vocabulary preparation required.");
        return new PreparedVocabulary(this,panel);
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
    // 953: strings appended after the panel, admitted once per exact packet/metrics/profile identity and shared by
    // its profiles instead of copied into each. Null: refused; the caller then runs the ordered per-profile path.
    internal PreparedVocabulary? TryPrepareAppended953(PreparedPanel953 panel)=>AdmitsAll953(panel)?PrepareVocabulary(panel):null;
    internal void UseAppendedVocabulary953(PreparedVocabulary vocabulary)
    {
        if(drawing||!sources.SourceSetupAllowed||!CanPrepare()||vocabulary==null||!vocabulary.Matches(this))
            throw new InvalidOperationException("Appended vocabulary requires exact inactive packet/metrics/profile identity.");
        Array.Resize(ref appendedVocabularies953,appendedVocabularies953.Length+1);appendedVocabularies953[appendedVocabularies953.Length-1]=vocabulary;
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
            if(effect!=0&&shared.Packet(id).KnownWithoutBitmap964)throw new NotSupportedException(ZeroBitmap964);
        }
    }
    private const string ZeroBitmap964="Native zero-bitmap cache allocation policy remains unrecovered.";
    // 964: asks Windows for the glyphs this string needs and no earlier use asked for, before the draw changes anything:
    // direct glyphs of effect0, decorated ones only on a ring miss. One facts scope for the string.
    private void AnswerGlyphs964(byte[] bytes,int length)
    {
        var scope=default(Sys4GdiFontFacts953.Scope);var opened=false;
        try
        {
            for(var at=0;at<length&&bytes[at]!=0;)
            {
                var character=Character(bytes,length,ref at);if(Blank(character))continue;
                var packet=shared.Packet(selectedPackets[character]);
                if(effect!=0&&!packet.Answered964&&shared.Cache.TryFind(Sys4NativeDecoratedGlyphKey.Create(rawHeight,weight,familyIndex,(ushort)character),out _,out var resident))packet=shared.Packet(resident);
                if(!packet.Answered964){if(!opened){scope=Sys4GdiFontFacts953.BeginDraw964();opened=true;}packet.Answer964();}
                if(effect!=0&&packet.KnownWithoutBitmap964)throw new NotSupportedException(ZeroBitmap964);
            }
        }
        finally{if(opened)scope.Dispose();}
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
        if(!strings.TryGetValue(text,out var bytes)&&!(preparedVocabulary!=null&&preparedVocabulary.TryGet(text,out bytes))&&!TryAppended953(text,out bytes)&&!TryAdmitNumeric(text,out bytes)){LastDrawFailure=1;return false;}var length=Array.IndexOf(bytes,(byte)0);if(length<0)length=bytes.Length;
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
        if(geometry.Width!=0&&geometry.Height!=0)AnswerGlyphs964(bytes,length);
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
                        {packet=shared.Packet(id);if(!packet.Glyph.HasBitmap)throw new NotSupportedException(ZeroBitmap964);shared.Cache.BeginMiss();shared.ApplyCalibration(packet);shared.Cache.CompleteMiss(key,id);}
                        else packet=shared.Packet(resident);
                    }
                    var glyph=packet.Glyph;
                    if(glyph.HasBitmap)
                    {
                        if(effect==1)glyph.Draw939(writer,slot,geometry,new Sys4NativeGlyphPacket(shared.Format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,unchecked(x+vm.TextState.LayoutFirst),unchecked(baseline+vm.TextState.LayoutSecond),bounds),vm.TextState.SecondaryColorBgr);
                        if(effect==3)for(var n=0;n<ellipse!.Count;n++){var point=ellipse.Get(n);glyph.Draw939(writer,slot,geometry,new Sys4NativeGlyphPacket(shared.Format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,unchecked(x+point.X),unchecked(baseline+point.Y),bounds),vm.TextState.SecondaryColorBgr);}
                        glyph.Draw939(writer,slot,geometry,new Sys4NativeGlyphPacket(shared.Format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,x,baseline,bounds),vm.TextState.PrimaryColorBgr);
                        if(effect==2)glyph.Draw939(writer,slot,geometry,new Sys4NativeGlyphPacket(shared.Format,glyph.Stride,glyph.Width,glyph.Height,glyph.OriginX,glyph.OriginY,x,baseline,bounds),vm.TextState.PrimaryColorBgr,true);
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
