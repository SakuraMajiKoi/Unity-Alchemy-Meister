using System.Buffers.Binary;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Offline, immutable input snapshot only. All diagnostics are structural.
var root=Path.GetFullPath(args[0]);var output=Path.GetFullPath(args[1]);Directory.CreateDirectory(output);
var checks=new List<string>();var results=new List<object>();
System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
var nativeTextCodec=System.Text.Encoding.GetEncoding(932); // Same code page as Sys4TextEncoding.ShiftJis; different host provider.
var gameRoot=Path.GetFullPath("Ported Game/Original Game");
var vfs=LegacyGameVfs.WithBuiltInAppends(gameRoot,Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
var sourceIndex=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();var admission=Sys4NativeGameAdmission711.FromIndex(sourceIndex);
byte[] arityBytes=File.ReadAllBytes("Doc/Game Systems/OpcodeInventory.json");using var arityJson=JsonDocument.Parse(arityBytes);
var arities=arityJson.RootElement.GetProperty("rows").EnumerateArray().ToDictionary(r=>r.GetProperty("opcode").GetUInt32(),r=>r.GetProperty("catalog_arity").GetInt32());
int? Arity(uint op)=>arities.TryGetValue(op,out int n)?n:null;
var instructionMaps=new Dictionary<uint,Sys4NativeInstructionBoundaries711>();int validatedTargets=0;
var sources=new Dictionary<uint,(byte[] Bytes,string Sha,string LogicalId)>();
int resolvedFrames=0,quarantinedFrames=0,savedGraphicsRecords=0;
long[] nonzeroNativePointerWords=new long[3];
void Check(string id,bool value){if(!value)throw new InvalidDataException("CHECK FAILED: "+id);checks.Add(id);}
void Refuse(string id,Action action)
{try{action();}catch(InvalidDataException){checks.Add(id);return;}throw new InvalidDataException("Expected refusal: "+id);}
uint Crc(ReadOnlySpan<byte> b,bool reflected)
{
    uint value=uint.MaxValue;
    foreach(byte v in b){value^=reflected?v:(uint)v<<24;for(int k=0;k<8;k++)value=reflected?((value&1)!=0?(value>>1)^0xedb88320:value>>1):((value&0x80000000)!=0?(value<<1)^0x04c11db7:value<<1);}
    return ~value;
}
void W(Span<byte> b,int p,uint v)=>BinaryPrimitives.WriteUInt32LittleEndian(b.Slice(p,4),v);
byte[] Wrap(byte[] payload,bool literals=false,byte[]? compressed=null,uint? expandedLength=null,bool badInnerCrc=false)
{
    byte[] expanded=new byte[payload.Length+8];payload.CopyTo(expanded,8);W(expanded,0,Crc(payload,false));W(expanded,4,Crc(payload,true));
    if(badInnerCrc)expanded[0]^=1;
    byte[] source=expanded;
    if(literals)
    {
        using var stream=new MemoryStream();for(int n=0;n<expanded.Length;n+=8){int count=Math.Min(8,expanded.Length-n);stream.WriteByte((byte)((1<<count)-1));stream.Write(expanded,n,count);}source=stream.ToArray();
    }
    if(compressed!=null)source=compressed;
    byte[] transport=new byte[(12+source.Length+3)&~3];W(transport,0,(uint)expanded.Length);W(transport,4,expandedLength??(uint)expanded.Length);W(transport,8,(uint)source.Length);source.CopyTo(transport,12);
    byte[] file=new byte[0x138+transport.Length*2];W(file,0,0x44533453);W(file,0x11c,3);W(file,0x120,20);W(file,0x124,(uint)transport.Length/2);
    uint xor=0,divisor=1;
    for(int n=0;n<transport.Length;n+=4)
    {
        uint word=BinaryPrimitives.ReadUInt32LittleEndian(transport.AsSpan(n,4))^xor;
        W(file,0x138+n*2,(word>>16)*(divisor&65535));W(file,0x13c+n*2,(word&65535)*(divisor&65535));xor=unchecked(xor+0xb0b0b0b);divisor=unchecked(divisor+0xb02);
    }
    W(file,0x128,Crc(file.AsSpan(0x138),false));W(file,0x12c,Crc(file.AsSpan(0x138),true));W(file,0x134,1);return file;
}
const int Budget=64*1024*1024; // Harness safety budget, not a native capacity.
Check("CRC independent published vectors",Crc("123456789"u8,false)==0xfc891918&&Crc("123456789"u8,true)==0xcbf43926);
byte[] payload=Enumerable.Range(0,1024).Select(x=>(byte)x).ToArray();
var raw=Wrap(payload);var rawClone=(byte[])raw.Clone();
Check("raw exact",Sys4NativeSaveContainer710.Read(raw,Budget).Payload.Span.SequenceEqual(payload));
Check("input immutable",raw.AsSpan().SequenceEqual(rawClone));
Check("literal exact",Sys4NativeSaveContainer710.Read(Wrap(payload,true),Budget).Payload.Span.SequenceEqual(payload));
var withTrailer=raw.Concat(new byte[]{9,8,7}).ToArray();Check("opaque trailer retained",Sys4NativeSaveContainer710.Read(withTrailer,Budget).Trailer.Span.SequenceEqual(new byte[]{9,8,7}));
Refuse("header truncation",()=>Sys4NativeSaveContainer710.Read(raw.AsSpan(0,20),Budget));
var corrupt=(byte[])raw.Clone();corrupt[^1]^=1;Refuse("encoded checksum",()=>Sys4NativeSaveContainer710.Read(corrupt,Budget));
var wrong=(byte[])raw.Clone();W(wrong,0x120,19);Refuse("unreviewed version",()=>Sys4NativeSaveContainer710.Read(wrong,Budget));
var odd=(byte[])raw.Clone();W(odd,0x124,3);Refuse("odd extent",()=>Sys4NativeSaveContainer710.Read(odd,Budget));
var beyond=(byte[])raw.Clone();W(beyond,0x124,uint.MaxValue-1);Refuse("oversized encoded extent",()=>Sys4NativeSaveContainer710.Read(beyond,Budget));
Refuse("caller budget",()=>Sys4NativeSaveContainer710.Read(raw,8));
Refuse("expanded checksum",()=>Sys4NativeSaveContainer710.Read(Wrap(payload,badInnerCrc:true),Budget));
Refuse("unproved dictionary tail",()=>Sys4NativeSaveContainer710.Read(Wrap(new byte[4],compressed:new byte[]{0,0xee,0xf0}),Budget));
Refuse("truncated literal",()=>Sys4NativeSaveContainer710.Read(Wrap(new byte[4],compressed:new byte[]{1}),Budget));
Refuse("output overrun",()=>Sys4NativeSaveContainer710.Read(Wrap(new byte[4],compressed:new byte[]{0,0,15},expandedLength:8),Budget));
// LZSS initial known-zero matches and overlapping dictionary writes, with a
// correct independent expanded CRC. Encode8 CRC literals then an8-byte zero match.
var zeroPayload=new byte[8];var literalData=Wrap(zeroPayload,true);
Check("short literal frame",Sys4NativeSaveContainer710.Read(literalData,Budget).Payload.Span.SequenceEqual(zeroPayload));
byte[] crcBytes=new byte[8];W(crcBytes,0,Crc(zeroPayload,false));W(crcBytes,4,Crc(zeroPayload,true));
var match=new byte[]{255}.Concat(crcBytes).Concat(new byte[]{0,0,5}).ToArray();
Check("known-zero match",Sys4NativeSaveContainer710.Read(Wrap(zeroPayload,compressed:match),Budget).Payload.Span.SequenceEqual(zeroPayload));
var overlapPayload=Enumerable.Repeat((byte)65,12).ToArray();W(crcBytes,0,Crc(overlapPayload,false));W(crcBytes,4,Crc(overlapPayload,true));
var overlap=new byte[]{255}.Concat(crcBytes).Concat(new byte[]{1,65,0xf6,0xf8}).ToArray();
Check("overlapping match and dictionary wrap",Sys4NativeSaveContainer710.Read(Wrap(overlapPayload,compressed:overlap),Budget).Payload.Span.SequenceEqual(overlapPayload));
byte[] footerSource=new byte[0x3c+28];W(footerSource,0,0x34535953);W(footerSource,0x20,0x1c);
for(int n=0;n<3;n++){W(footerSource,0x24+n*8,1);W(footerSource,0x28+n*8,(uint)(4+n));W(footerSource,0x3c+(4+n)*4,(uint)(n==2?0:n+1));}
var resolved=Sys4NativeSaveFrame710.Resolve(new(-1,0,new[]{0},0,0),footerSource);
Check("three distinct footer owners and return plus3",resolved.BlockWord==1&&resolved.CodeWord==2&&resolved.ReturnWords.SequenceEqual(new uint[]{3}));
var absent=Sys4NativeSaveFrame710.Resolve(new(-1,0,Array.Empty<int>(),-1,-1),footerSource);
Check("negative targets remain absent",absent.BlockWord==null&&absent.CodeWord==null);
Refuse("block footer index",()=>Sys4NativeSaveFrame710.Resolve(new(-1,0,Array.Empty<int>(),1,0),footerSource));
Refuse("code footer index",()=>Sys4NativeSaveFrame710.Resolve(new(-1,0,Array.Empty<int>(),0,1),footerSource));
Refuse("return footer index",()=>Sys4NativeSaveFrame710.Resolve(new(-1,0,new[]{-1},0,0),footerSource));
var badFooter=(byte[])footerSource.Clone();W(badFooter,0x28,uint.MaxValue);Refuse("footer extent",()=>Sys4NativeSaveFrame710.Resolve(new(-1,0,Array.Empty<int>(),0,0),badFooter));
var badTarget=(byte[])footerSource.Clone();W(badTarget,0x3c+16,uint.MaxValue);Refuse("footer target extent",()=>Sys4NativeSaveFrame710.Resolve(new(-1,0,Array.Empty<int>(),0,0),badTarget));
Refuse("source header truncated",()=>Sys4NativeGameAdmission711.FromIndex(sourceIndex.AsSpan(0,0x12b)));
void IndexMutant(string id,int at,uint value){var m=(byte[])sourceIndex.Clone();W(m,at,value);Refuse(id,()=>Sys4NativeGameAdmission711.FromIndex(m));}
IndexMutant("source header magic",0,0);IndexMutant("source runtime negative",0x114,uint.MaxValue);
var excessiveSaved=(byte[])sourceIndex.Clone();W(excessiveSaved,0xf0,2);W(excessiveSaved,0x114,0);Refuse("saved count exceeds runtime extent",()=>Sys4NativeGameAdmission711.FromIndex(excessiveSaved));
var noIdentity=(byte[])sourceIndex.Clone();noIdentity.AsSpan(8,256).Fill(65);Refuse("source identity unterminated",()=>Sys4NativeGameAdmission711.FromIndex(noIdentity));
var emptyIdentity=(byte[])sourceIndex.Clone();emptyIdentity[8]=0;Refuse("source identity empty admission",()=>Sys4NativeGameAdmission711.FromIndex(emptyIdentity));
byte[] paddedIndex=new byte[0x12c];W(paddedIndex,0,0x43493453);paddedIndex[8]=65;paddedIndex[10]=255;
var paddedAdmission=Sys4NativeGameAdmission711.FromIndex(paddedIndex);byte[] paddedHeader=new byte[0x124];paddedHeader[8]=65;
paddedAdmission.RequireHeader(paddedHeader);Check("native CString ignores differing identity padding",true);
byte[] CodeFixture(params uint[] code)
{
    var b=new byte[0x3c+(code.Length+3)*4];W(b,0,0x34535953);W(b,0x20,0x1c);
    for(int n=0;n<3;n++){W(b,0x24+n*8,1);W(b,0x28+n*8,(uint)(code.Length+n));}
    for(int n=0;n<code.Length;n++)W(b,0x3c+n*4,code[n]);return b;
}
var codeFixture=CodeFixture(3,0,10,2);W(codeFixture,0x3c+5*4,3);
var map=Sys4NativeInstructionBoundaries711.Read(codeFixture,Arity);
Check("numeric framing contains instruction starts only",map.Count==2&&map.Contains(0)&&map.Contains(3)&&!map.Contains(1)&&!map.Contains(2));
map.RequireTargets(Sys4NativeSaveFrame710.Resolve(new(-1,0,new[]{0},0,0),codeFixture));Check("footer targets and return plus3 land on instruction starts",true);
var frameOwner=Sys4NativeFrameOwner711.Create(new(-1,17,new[]{0},0,0),codeFixture,map,1);
Check("fresh local owner and byte return target",frameOwner.Parent==-1&&frameOwner.ScriptId==17&&frameOwner.LocalIntegerCount==1&&frameOwner.LocalIntegers[0]==0&&frameOwner.BlockByte==0x3c&&frameOwner.CodeByte==0x48&&frameOwner.Returns.Count==1&&frameOwner.Returns.Pop()==0x48);
var changedHeader=(byte[])codeFixture.Clone();W(changedHeader,8,3);
Refuse("instruction map rejects different source bytes",()=>Sys4NativeFrameOwner711.Create(new(-1,17,new[]{0},0,0),changedHeader,map,4));
var fourMap=Sys4NativeInstructionBoundaries711.Read(changedHeader,Arity);
var four=Sys4NativeFrameOwner711.Create(new(-1,17,new[]{0,0},0,0),changedHeader,fourMap,4);
Check("inclusive local integer bound and stack order",four.LocalIntegerCount==4&&four.LocalIntegers.Count==4&&four.LocalIntegers.NativeValues.AsSpan(0,4).IndexOfAnyExcept(0)<0&&four.Returns.Pop()==0x48&&four.Returns.Pop()==0x48);
Refuse("local integer allocation budget",()=>Sys4NativeFrameOwner711.Create(new(-1,17,Array.Empty<int>(),-1,-1),changedHeader,fourMap,3));
var noLocal=(byte[])codeFixture.Clone();W(noLocal,8,uint.MaxValue);
var noLocalMap=Sys4NativeInstructionBoundaries711.Read(noLocal,Arity);
var emptyLocals=Sys4NativeFrameOwner711.Create(new(-1,17,Array.Empty<int>(),-1,-1),noLocal,noLocalMap,0);
Check("native negative-one bound is empty and absent targets preserved",emptyLocals.LocalIntegers.Count==0&&!emptyLocals.LocalIntegers.TryGetValue(0,out _)&&emptyLocals.BlockByte==null&&emptyLocals.CodeByte==null&&emptyLocals.Returns.Count==0);
Refuse("negative local allocation budget",()=>Sys4NativeFrameOwner711.Create(new(-1,17,Array.Empty<int>(),-1,-1),noLocal,noLocalMap,-1));
var otherFrame=Sys4NativeFrameOwner711.Create(new(-1,17,new[]{0},0,0),codeFixture,map,1);
frameOwner.LocalIntegers[0]=11;Check("fresh local and return owners independent",otherFrame.LocalIntegers[0]==0&&otherFrame.Returns.Count==1&&frameOwner.Returns.Count==0);
var argumentTarget=(byte[])codeFixture.Clone();W(argumentTarget,0x3c+5*4,1);
Refuse("code target inside operand",()=>map.RequireTargets(Sys4NativeSaveFrame710.Resolve(new(-1,0,Array.Empty<int>(),0,0),argumentTarget)));
var retTarget=CodeFixture(3,0,10,3,0,11,2);W(retTarget,0x3c+9*4,1);
var retMap=Sys4NativeInstructionBoundaries711.Read(retTarget,Arity);
Refuse("return plus3 inside operand",()=>retMap.RequireTargets(Sys4NativeSaveFrame710.Resolve(new(-1,0,new[]{0},0,0),retTarget)));
var literal=CodeFixture(0x192,5,0,2,5,0x00fffe00);
Check("literal bounds without text decoding",Sys4NativeInstructionBoundaries711.Read(literal,Arity).Count==1);
var badLiteral=(byte[])literal.Clone();W(badLiteral,0x3c+5*4,0x01020304);Refuse("opaque literal missing terminator",()=>Sys4NativeInstructionBoundaries711.Read(badLiteral,Arity));
var overlappingLiteral=(byte[])literal.Clone();W(overlappingLiteral,0x3c+4*4,1);Refuse("literal overlaps instruction",()=>Sys4NativeInstructionBoundaries711.Read(overlappingLiteral,Arity));
var inlineArray=CodeFixture(0x64,6,0,0,5,2,11,22);Check("inline numeric array defines code boundary",Sys4NativeInstructionBoundaries711.Read(inlineArray,Arity).Count==1);
var oversizedArray=(byte[])inlineArray.Clone();W(oversizedArray,0x3c+5*4,uint.MaxValue);Refuse("inline array extent",()=>Sys4NativeInstructionBoundaries711.Read(oversizedArray,Arity));
Refuse("unknown opcode arity",()=>Sys4NativeInstructionBoundaries711.Read(CodeFixture(0x7fffffff),Arity));
Refuse("zero opcode",()=>Sys4NativeInstructionBoundaries711.Read(CodeFixture(0),Arity));
Refuse("truncated operands",()=>Sys4NativeInstructionBoundaries711.Read(CodeFixture(3,0),Arity));
Refuse("unknown operand tag",()=>Sys4NativeInstructionBoundaries711.Read(CodeFixture(3,0x8001,0,2),Arity));

// Corpus identity is a fixture-consistency check, not installed-game admission.
byte[]? corpusIdentity=null;
bool checkedSlotMutants=false;
foreach(var file in Directory.EnumerateFiles(Path.Combine(root,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(x=>x,StringComparer.Ordinal))
{
    var watch=Stopwatch.StartNew();byte[] bytes=File.ReadAllBytes(file);var doc=Sys4NativeSaveContainer710.Read(bytes,Budget);var slot=Sys4NativeSaveSlot710.Read(doc);watch.Stop();
    admission.RequireSlot(slot);Check("installed game and saved bank admission "+Path.GetFileName(file),true);
    var valueBanks=Sys4NativeValueBanks711.Read(slot,admission,Budget/sizeof(int),Budget);
    bool floatWordsMatch=true;int expectedFloatCount=checked((int)admission.RuntimeBound(1)+1);
    for(uint index=0;index<(uint)expectedFloatCount;index++)
    {
        uint expected=index<(uint)slot.BankCounts[1]?BinaryPrimitives.ReadUInt32LittleEndian(doc.Payload.Span.Slice(slot.BankOffsets[1]+(int)index*4,4)):0;
        floatWordsMatch&=unchecked((uint)BitConverter.SingleToInt32Bits(valueBanks.Floats[index]))==expected;
    }
    Check("saved floats and cleared tail retain raw bits",floatWordsMatch&&valueBanks.Floats.Count==expectedFloatCount);
    int stringCursor=0;bool stringsMatch=true;
    for(uint index=0;index<(uint)valueBanks.StringCount;index++)
    {
        var rawString=valueBanks.String(index).Span;
        if(index<(uint)slot.BankCounts[2])
        {
            stringsMatch&=doc.Payload.Span.Slice(slot.BankOffsets[2]+stringCursor,rawString.Length).SequenceEqual(rawString)&&doc.Payload.Span[slot.BankOffsets[2]+stringCursor+rawString.Length]==0;
            stringCursor+=rawString.Length+1;
        }
        else stringsMatch&=rawString.Length==0;
    }
    Check("opaque saved strings and empty runtime tail",stringsMatch&&valueBanks.StringCount==(long)admission.RuntimeBound(2)+1);
    var canonicalStrings=valueBanks.CreateFreshStringOwner(nativeTextCodec);
    Check("canonical string owner preserves every saved byte and empty tail",canonicalStrings.Count==valueBanks.StringCount&&canonicalStrings.All(p=>nativeTextCodec.GetBytes(p.Value).AsSpan().SequenceEqual(valueBanks.String(p.Key).Span)));
    var slotNonzeroPointers=new int[3];bool pointersMatch=true;
    for(int bank=3;bank<6;bank++)
    {
        pointersMatch&=valueBanks.PointerCount(bank-3)==(long)admission.RuntimeBound(bank)+1;
        for(uint index=0;index<(uint)valueBanks.PointerCount(bank-3);index++)
        {
            uint expected=bank<5&&index<(uint)slot.BankCounts[bank]?BinaryPrimitives.ReadUInt32LittleEndian(doc.Payload.Span.Slice(slot.BankOffsets[bank]+(int)index*4,4)):0;
            pointersMatch&=valueBanks.Pointer(bank-3,index)==expected;
            if(expected!=0){nonzeroNativePointerWords[bank-3]++;slotNonzeroPointers[bank-3]++;}
        }
    }
    Check("pointer words preserved with zero tail without guessed relocation",pointersMatch);
    Check("skipped bank5 retained opaque with cleared runtime bank",valueBanks.IgnoredBank5.Span.SequenceEqual(doc.Payload.Span.Slice(slot.BankOffsets[5],slot.BankCounts[5]*4)));
    if(slotNonzeroPointers.Any(n=>n!=0))Refuse("non-null pointer adoption refused",valueBanks.RequireNullPointerSubset);
    else{valueBanks.RequireNullPointerSubset();Check("all-null pointer subset admitted",true);}
    if(!checkedSlotMutants)
    {
        Refuse("value bank total cell budget",()=>Sys4NativeValueBanks711.Read(slot,admission,0,Budget));
        Refuse("value bank string byte budget",()=>Sys4NativeValueBanks711.Read(slot,admission,Budget/4,0));
        Refuse("negative value bank allocation budget",()=>Sys4NativeValueBanks711.Read(slot,admission,-1,Budget));
        Refuse("opaque string upper bound",()=>valueBanks.String((uint)valueBanks.StringCount));
        Refuse("pointer bank upper bound",()=>valueBanks.Pointer(3,0));
        int firstNonempty=Enumerable.Range(0,slot.BankCounts[2]).First(i=>valueBanks.String((uint)i).Length>0);
        int stringAt=slot.BankOffsets[2];for(uint i=0;i<(uint)firstNonempty;i++)stringAt+=valueBanks.String(i).Length+1;
        var stringExpanded=new byte[doc.Payload.Length+8];doc.Payload.Span.CopyTo(stringExpanded.AsSpan(8));stringExpanded[stringAt+8]=0xff;
        var stringSlot=Sys4NativeSaveSlot710.Read(new(doc.Header.ToArray(),stringExpanded,Array.Empty<byte>(),3,20));
        var opaqueOwned=Sys4NativeValueBanks711.Read(stringSlot,admission,Budget/4,Budget);
        stringExpanded[stringAt+8]=0x81;
        Check("opaque string bytes retained without decode and owned independently",opaqueOwned.String((uint)firstNonempty).Span[0]==0xff&&valueBanks.String((uint)firstNonempty).Span.SequenceEqual(slot.OpaqueStrings.Span.Slice(stringAt-slot.BankOffsets[2],valueBanks.String((uint)firstNonempty).Length)));
        Refuse("string projection rejects replacement decoding",()=>opaqueOwned.CreateFreshStringOwner(System.Text.Encoding.ASCII));
        Refuse("string projection rejects byte-lossy codec",()=>valueBanks.CreateFreshStringOwner(new NonRoundtripEncoding711()));
        var secondStrings=valueBanks.CreateFreshStringOwner(nativeTextCodec);string preserved=secondStrings[(uint)firstNonempty];
        canonicalStrings[(uint)firstNonempty]=string.Empty;
        Check("fresh canonical string dictionaries independent",secondStrings[(uint)firstNonempty]==preserved&&nativeTextCodec.GetBytes(preserved).AsSpan().SequenceEqual(valueBanks.String((uint)firstNonempty).Span));
        var pointerExpanded=new byte[doc.Payload.Length+8];doc.Payload.Span.CopyTo(pointerExpanded.AsSpan(8));W(pointerExpanded,slot.BankOffsets[3]+8,0x12345678);
        var pointerSlot=Sys4NativeSaveSlot710.Read(new(doc.Header.ToArray(),pointerExpanded,Array.Empty<byte>(),3,20));
        var opaquePointer=Sys4NativeValueBanks711.Read(pointerSlot,admission,Budget/4,Budget);
        Check("unknown native pointer preserved without normalization",opaquePointer.Pointer(0,0)==0x12345678);
        Refuse("unknown native pointer explicitly refused for adoption",opaquePointer.RequireNullPointerSubset);
        W(pointerExpanded,slot.BankOffsets[3]+8,0);W(pointerExpanded,slot.BankOffsets[5]+8,0xdeadbeef);
        var ignoredSlot=Sys4NativeSaveSlot710.Read(new(doc.Header.ToArray(),pointerExpanded,Array.Empty<byte>(),3,20));
        var ignoredBank=Sys4NativeValueBanks711.Read(ignoredSlot,admission,Budget/4,Budget);
        Check("nonzero skipped bank5 bytes do not become live pointers",ignoredBank.Pointer(2,0)==0&&BinaryPrimitives.ReadUInt32LittleEndian(ignoredBank.IgnoredBank5.Span)==0xdeadbeef);
        foreach(uint bits in new uint[]{0x80000000,0x7f800000,0xff800000,0x7fc12345,0x7f800001,uint.MaxValue})
        {
            var expanded=new byte[doc.Payload.Length+8];doc.Payload.Span.CopyTo(expanded.AsSpan(8));W(expanded,slot.BankOffsets[1]+8,bits);
            var m=Sys4NativeSaveSlot710.Read(new(doc.Header.ToArray(),expanded,Array.Empty<byte>(),3,20));
            var restored=Sys4NativeValueBanks711.Read(m,admission,Budget/4,Budget);
            Check("float signed-zero infinity and NaN bits retained",unchecked((uint)BitConverter.SingleToInt32Bits(restored.Floats[0]))==bits);
        }
    }
    var integerWatch=Stopwatch.StartNew();
    var integerOwner=Sys4NativeIntegerCandidate711.Create(slot,admission,Budget/sizeof(int));
    integerWatch.Stop();
    int integerCount=checked((int)admission.RuntimeBound(0)+1);
    var expectedSaved=new int[slot.BankCounts[0]];
    // Independent raw little-endian read, not slot.Integer or candidate logic.
    for(int n=0;n<expectedSaved.Length;n++)expectedSaved[n]=BinaryPrimitives.ReadInt32LittleEndian(doc.Payload.Span.Slice(slot.BankOffsets[0]+n*4,4));
    Check("entire saved logical integer owner "+Path.GetFileName(file),integerOwner.NativeValues.AsSpan(0,expectedSaved.Length).SequenceEqual(expectedSaved));
    Check("native cleared logical tail "+Path.GetFileName(file),integerOwner.NativeValues.AsSpan(expectedSaved.Length,integerCount-expectedSaved.Length).IndexOfAnyExcept(0)<0);
    Check("all runtime integer cells known only within bound "+Path.GetFileName(file),integerOwner.Count==integerCount&&integerOwner.NativePresence.AsSpan(0,integerCount).IndexOfAnyExcept((byte)1)<0&&!integerOwner.TryGetValue((uint)integerCount,out _));
    if(!checkedSlotMutants)
    {
        Refuse("integer allocation budget",()=>Sys4NativeIntegerCandidate711.Create(slot,admission,integerCount-1));
        Refuse("negative integer allocation budget",()=>Sys4NativeIntegerCandidate711.Create(slot,admission,-1));
        var isolated=Sys4NativeIntegerCandidate711.Create(slot,admission,integerCount);
        int original=slot.Integer(0);integerOwner[0]=~original;
        Check("candidate mutation does not alias another owner or file",isolated[0]==original&&slot.Integer(0)==original);
        integerOwner[0]=original;
        // Model the native caller's raw encoding then operand read, using a
        // bit-array permutation to avoid repeating production rotation code.
        uint Rotate(uint value,int distance)
        {uint r=0;for(int bit=0;bit<32;bit++)if((value&(1u<<bit))!=0)r|=1u<<((bit+distance+32)%32);return r;}
        foreach(uint key in new uint[]{1,0x12345678,0x7fff7fff,uint.MaxValue})
        foreach(uint logical in new uint[]{0,1,0x80000000,uint.MaxValue,unchecked((uint)original)})
        {
            uint rawWord=Rotate(Rotate(logical,-7)^key,21);
            Check("native caller encode operand decode inverse",Rotate(Rotate(rawWord,11)^key,7)==logical);
        }
    }
    corpusIdentity??=doc.Header.Slice(8,0x100).ToArray();
    Sys4NativeIdentity710.RequireGame(doc.Header.Span,corpusIdentity);
    var presentation=Sys4NativeSavedPresentation710.Read(slot);savedGraphicsRecords+=presentation.Records.Length;
    Check("saved graphics raw ownership "+Path.GetFileName(file),presentation.Records.Length==slot.RecordCount&&presentation.CopiedRecord.Length==740&&presentation.Records.All(r=>r.CopyWords().Length==185));
    bool refused=false;try{slot.RequireCompleteCandidate();}catch(InvalidOperationException){refused=true;}Check("candidate refusal "+Path.GetFileName(file),refused);
    Refuse("unsaved integer "+Path.GetFileName(file),()=>slot.Integer((uint)slot.BankCounts[0]));
    foreach(var frame in slot.Frames)
    {
        string logical=vfs.GetNumericLogicalId(unchecked((int)frame.ScriptId));
        if(logical.EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase)){quarantinedFrames++;continue;}
        if(!sources.TryGetValue(frame.ScriptId,out var source))
        {
            var entry=vfs.ResolveNumeric(unchecked((int)frame.ScriptId));var script=entry.ReadAllBytes();
            source=(script,Convert.ToHexString(SHA256.HashData(script)),entry.LogicalId);sources.Add(frame.ScriptId,source);
            instructionMaps.Add(frame.ScriptId,Sys4NativeInstructionBoundaries711.Read(script,Arity));
        }
        try
        {
            var targets=Sys4NativeSaveFrame710.Resolve(frame,source.Bytes);instructionMaps[frame.ScriptId].RequireTargets(targets);
            var owner=Sys4NativeFrameOwner711.Create(frame,source.Bytes,instructionMaps[frame.ScriptId],Budget/sizeof(int));
            uint localBound=BinaryPrimitives.ReadUInt32LittleEndian(source.Bytes.AsSpan(8,4));
            long localCount=localBound==uint.MaxValue?0:(long)localBound+1;
            Check("frame fresh local integer known-zero extent",owner.LocalIntegerCount==localCount&&owner.LocalIntegers.Count==localCount&&owner.LocalIntegers.NativeValues.AsSpan(0,(int)localCount).IndexOfAnyExcept(0)<0&&!owner.LocalIntegers.TryGetValue((uint)localCount,out _));
            Check("frame byte targets and returns restored",owner.BlockByte==(targets.BlockWord.HasValue?0x3c+(long)targets.BlockWord.Value*4:null)&&owner.CodeByte==(targets.CodeWord.HasValue?0x3c+(long)targets.CodeWord.Value*4:null)&&owner.Returns.Count==targets.ReturnWords.Length&&owner.Returns.NativeItems.AsSpan(0,owner.Returns.Count).SequenceEqual(targets.ReturnWords.Select(w=>checked((int)(0x3c+(long)w*4))).ToArray()));
            validatedTargets+=(targets.BlockWord.HasValue?1:0)+(targets.CodeWord.HasValue?1:0)+targets.ReturnWords.Length;resolvedFrames++;
        }
        catch(Exception e){throw new InvalidDataException($"Frame binding failed file={Path.GetFileName(file)} id={frame.ScriptId:X8} block={frame.BlockIndex} code={frame.CodeIndex} returns={frame.ReturnIndices.Length}",e);}
    }
    if(!checkedSlotMutants)
    {
        void Mutant(string id,int at,uint value)
        {
            byte[] expanded=new byte[doc.Payload.Length+8];doc.Payload.Span.CopyTo(expanded.AsSpan(8));W(expanded,at+8,value);
            var altered=new Sys4NativeSaveContainer710.Document(doc.Header.ToArray(),expanded,Array.Empty<byte>(),3,20);
            Refuse(id,()=>Sys4NativeSaveSlot710.Read(altered));
        }
        Mutant("slot cutoff bounds",0,uint.MaxValue);
        Mutant("slot return capacity",0x530c,257);
        Mutant("slot terminal code",0x5304+slot.Cutoff*0x414+0x410,0);
        Mutant("slot graphics width",slot.RecordHeaderOffset,0x2d4);
        Mutant("slot allocation extent",slot.RecordHeaderOffset+4,uint.MaxValue);
        Mutant("slot integer extent",0x5718+slot.Cutoff*0x414,uint.MaxValue);
        Mutant("slot string extent",slot.BankOffsets[2]-4,uint.MaxValue);
        if(slot.RecordCount<2)throw new InvalidDataException("Graphics mutation fixture requires two records.");
        Sys4NativeSaveSlot710 PresentationMutant(int offset,uint value)
        {
            var e=new byte[doc.Payload.Length+8];doc.Payload.Span.CopyTo(e.AsSpan(8));W(e,offset+8,value);
            return Sys4NativeSaveSlot710.Read(new(doc.Header.ToArray(),e,Array.Empty<byte>(),3,20));
        }
        int graphicsStart=slot.RecordHeaderOffset+8;
        uint firstId=BinaryPrimitives.ReadUInt32LittleEndian(doc.Payload.Span.Slice(graphicsStart,4));
        Refuse("saved graphics duplicate ID",()=>Sys4NativeSavedPresentation710.Read(PresentationMutant(graphicsStart+0x2e5*4,firstId)));
        var padded=Sys4NativeSavedPresentation710.Read(PresentationMutant(graphicsStart+4+0x2e4,0xdeadbeef));
        Check("saved graphics stride ignores opaque padding",padded.Records[1].Raw.Span.SequenceEqual(presentation.Records[1].Raw.Span)&&padded.Records[0].Raw.Span.SequenceEqual(presentation.Records[0].Raw.Span));
        var copy=presentation.Records[0].CopyWords();uint word=copy[0];copy[0]^=uint.MaxValue;
        Check("saved graphics copied words do not alias",presentation.Records[0].CopyWords()[0]==word);
        var differentGame=(byte[])sourceIndex.Clone();differentGame[8]^=255;
        Refuse("slot differs from installed game ID",()=>Sys4NativeGameAdmission711.FromIndex(differentGame).RequireSlot(slot));
        var differentLayout=(byte[])sourceIndex.Clone();W(differentLayout,0xf0,(uint)slot.BankCounts[0]-1);
        Refuse("slot differs from installed saved layout",()=>Sys4NativeGameAdmission711.FromIndex(differentLayout).RequireSlot(slot));
        checkedSlotMutants=true;
    }
    results.Add(new{file=Path.GetFileName(file),sourceSha256=Convert.ToHexString(SHA256.HashData(bytes)),payloadSha256=Convert.ToHexString(SHA256.HashData(doc.Payload.Span)),milliseconds=watch.Elapsed.TotalMilliseconds,integerCandidateMilliseconds=integerWatch.Elapsed.TotalMilliseconds,integerCells=integerCount,slotNonzeroPointers,bytes=bytes.Length,payloadBytes=doc.Payload.Length,trailerBytes=doc.Trailer.Length,slot.Cutoff,bankCounts=slot.BankCounts,slot.StringWords,slot.RecordCount,frames=slot.Frames.Select(x=>new{x.ScriptId,x.Parent,returnDepth=x.ReturnIndices.Length,x.BlockIndex,x.CodeIndex}).ToArray()});
}
if(corpusIdentity==null)throw new InvalidDataException("No numbered corpus identity.");
var sharedResults=new List<object>();var readTextResults=new List<object>();
foreach(var name in new[]{"SAVE.DAT","SAVE.BAK"})
{
    var doc=Sys4NativeSaveContainer710.Read(File.ReadAllBytes(Path.Combine(root,"SAVE",name)),Budget);
    admission.RequireHeader(doc.Header.Span);
    Refuse("shared not a numbered slot "+name,()=>Sys4NativeSaveSlot710.Read(doc));
    var shared=Sys4NativeShared710.Read(doc,admission.GameIdentity.Span);
    Check("shared selectors "+name,shared.Selectors.Length==1024);
    sharedResults.Add(new{file=name,payloadSha256=Convert.ToHexString(SHA256.HashData(doc.Payload.Span)),catalogWords=shared.Catalog.Length/4,integers=shared.Integers.Length,strings=shared.Strings.Length,extendedWords=shared.Extended.Length/4,tailBytes=shared.Tail.Length});
}
foreach(var name in new[]{"RT.DAT","RT.BAK"})
{
    byte[] bytes=File.ReadAllBytes(Path.Combine(root,"SAVE",name));
    var readText=Sys4NativeReadTextFile710.Read(bytes,admission.GameIdentity.Span);
    var restored=Sys4NativeReadTextDb.CreateFreshNativeCandidate710(readText);
    Check("fresh native read-text queue "+name,restored.Head460==0&&restored.Count464==0&&restored.Capacity468==256&&restored.High470==0&&restored.Cursor474==0&&restored.ScriptCount==readText.Records.Length);
    foreach(var record in readText.Records)
    {
        Refuse("read-text upper bound "+name+" "+record.ScriptId,()=>record.Flag(record.Count));Refuse("read-text negative bound "+name+" "+record.ScriptId,()=>record.Flag(-1));
        var flags=restored.FlagsFor(unchecked((int)record.ScriptId))??throw new InvalidDataException("Missing reconstructed script flags.");
        Check("all raw read-text words restored "+name+" "+record.ScriptId,flags.Length==record.Count&&flags.Select((v,i)=>unchecked((uint)v)==record.Flag(i)).All(v=>v));
    }
    readTextResults.Add(new{file=name,sourceSha256=Convert.ToHexString(SHA256.HashData(bytes)),records=readText.Records.Length,flagWords=readText.Records.Sum(x=>(long)x.Count),trailerBytes=readText.Trailer.Length});
    Check("read-text immutable "+name,File.ReadAllBytes(Path.Combine(root,"SAVE",name)).AsSpan().SequenceEqual(bytes));
}
// Native-defined minimal raw fixtures; never decode keys or values to text.
byte[] fixtureIdentity=new byte[256];fixtureIdentity[0]=65;
Sys4NativeSaveContainer710.Document SharedDoc(byte[] p)
{var h=new byte[0x124];fixtureIdentity.CopyTo(h,8);var e=new byte[p.Length+8];p.CopyTo(e,8);return new(h,e,Array.Empty<byte>(),3,20);}
byte[] sharedFixture=new byte[4+4+16+4+4+4+1024+4+4+4];
// Catalog0; integer1 raw key01, valueFFFFFFFF; one pair key02/value03.
W(sharedFixture,4,1);sharedFixture[8]=1;W(sharedFixture,20,uint.MaxValue);W(sharedFixture,24,1);W(sharedFixture,28,1);sharedFixture[32]=2;sharedFixture[34]=3;
W(sharedFixture,1060,1);W(sharedFixture,1064,0xabcdef01);
var sf=Sys4NativeShared710.Read(SharedDoc(sharedFixture),fixtureIdentity);
Check("shared native raw sections",sf.Integers.Length==1&&sf.Integers[0].Value==uint.MaxValue&&sf.Strings.Length==1&&sf.Strings[0].Value.Span[0]==3&&sf.Extended.Length==4);
void SharedMutant(string id,int at,uint value){var m=(byte[])sharedFixture.Clone();W(m,at,value);Refuse(id,()=>Sys4NativeShared710.Read(SharedDoc(m),fixtureIdentity));}
SharedMutant("shared excessive catalog",0,uint.MaxValue);SharedMutant("shared excessive integers",4,uint.MaxValue);SharedMutant("shared excessive strings",24,3);SharedMutant("shared truncated blob",28,uint.MaxValue);SharedMutant("shared excessive extension",1060,uint.MaxValue);SharedMutant("shared nonzero terminator",1068,1);
var wrongIdentity=(byte[])fixtureIdentity.Clone();wrongIdentity[0]=66;Refuse("shared identity",()=>Sys4NativeShared710.Read(SharedDoc(sharedFixture),wrongIdentity));
byte[] rtFixture=new byte[0x114+24+12+3];W(rtFixture,0,0x54523353);fixtureIdentity.CopyTo(rtFixture,8);W(rtFixture,0x108,1);W(rtFixture,0x110,2);
W(rtFixture,0x114,17);W(rtFixture,0x118,2);W(rtFixture,0x11c,uint.MaxValue);W(rtFixture,0x120,18);W(rtFixture,0x124,1);W(rtFixture,0x128,0xdeadbeef);
W(rtFixture,0x12c,uint.MaxValue);W(rtFixture,0x130,0x80000001);W(rtFixture,0x134,0x12345678);rtFixture[^1]=99;
var rt=Sys4NativeReadTextFile710.Read(rtFixture,fixtureIdentity);
Check("read-text records precede flags and raw DWORDs",rt.Records.Length==2&&rt.Records[0].Flag(1)==0x80000001&&rt.Records[1].Flag(0)==0x12345678&&rt.Trailer.Length==3&&rt.Trailer.Span[2]==99);
var candidate=Sys4NativeReadTextDb.CreateFreshNativeCandidate710(rt);
Check("candidate signed DWORD and native absent queries",candidate.Query(17,1)==unchecked((int)0x80000001)&&candidate.Query(19,0)==0&&candidate.Query(17,-1)==0&&candidate.Query(17,2)==0);
var flagCopy=candidate.FlagsFor(17)!;flagCopy[0]=0;Check("candidate inspected flags do not alias",candidate.Query(17,0)==-1);
candidate.Enqueue(17,1,2);candidate.Drain();
Check("loaded owner accepts ordinary read marks",candidate.Query(17,1)==1&&candidate.Query(17,0)==-1&&candidate.Head460==1&&candidate.High470==1&&candidate.Query(18,0)==0x12345678);
var secondCandidate=Sys4NativeReadTextDb.CreateFreshNativeCandidate710(rt);Check("fresh candidates have independent flags and queue",secondCandidate.Query(17,1)==unchecked((int)0x80000001)&&secondCandidate.Count464==0);
rtFixture[0x12c]=0;Check("read-text owns snapshot",rt.Records[0].Flag(0)==uint.MaxValue);
void RtMutant(string id,int at,uint value){var m=(byte[])rtFixture.Clone();W(m,at,value);Refuse(id,()=>Sys4NativeReadTextFile710.Read(m,fixtureIdentity));}
RtMutant("read-text magic",0,0);RtMutant("read-text version",0x108,2);RtMutant("read-text oversized records",0x110,uint.MaxValue);RtMutant("read-text oversized flags",0x118,uint.MaxValue);RtMutant("read-text duplicate IDs",0x120,17);
Refuse("read-text header truncation",()=>Sys4NativeReadTextFile710.Read(rtFixture.AsSpan(0,0x113),fixtureIdentity));Refuse("read-text identity",()=>Sys4NativeReadTextFile710.Read(rtFixture,wrongIdentity));
var report=new{status="PASS_SCOPED",checks=checks.Count,checksPassed=checks,slots=results,sharedResults,readTextResults,resolvedFrames,validatedTargets,quarantinedFrames,savedGraphicsRecords,nonzeroNativePointerWords,sourceIndexSha256=Convert.ToHexString(SHA256.HashData(sourceIndex)),arityCatalogSha256=Convert.ToHexString(SHA256.HashData(arityBytes)),admittedSavedLengths=Enumerable.Range(0,6).Select(admission.SavedLength).ToArray(),nativeRuntimeBounds=Enumerable.Range(0,6).Select(admission.RuntimeBound).ToArray(),sources=sources.Select(x=>new{id=x.Key,sha256=x.Value.Sha,logicalId=x.Value.LogicalId,instructions=instructionMaps[x.Key].Count}).ToArray(),scope="Fresh canonical logical integer/frame-return subsets plus float/opaque-string/raw-pointer bank restoration and read-only transport/slot/footer/graphics/shared/RT and installed S4IC game CString/bank layout and numeric instruction-boundary admission for restored targets. Complete script/resource/version/admitted opcode execution and all-owner session reconstruction remain open. No protected string decoding/viewing, live adoption, rendered load or2s acceptance. Built-in append/patch VFS; no external mods/remaster/debug layers."};
File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine($"PASS checks={checks.Count} numberedSlots={results.Count}; no runtime adoption");

// Owned deliberately non-roundtripping codec, used only to exercise refusal.
sealed class NonRoundtripEncoding711 : System.Text.Encoding
{
    public override int GetByteCount(char[] c,int i,int n)=>n;
    public override int GetCharCount(byte[] b,int i,int n)=>n;
    public override int GetBytes(char[] c,int i,int n,byte[] b,int at)
    {for(int k=0;k<n;k++)b[at+k]=(byte)c[i+k];return n;}
    public override int GetChars(byte[] b,int i,int n,char[] c,int at)
    {for(int k=0;k<n;k++)c[at+k]=(char)(b[i+k]^1);return n;}
    public override int GetMaxByteCount(int n)=>n;
    public override int GetMaxCharCount(int n)=>n;
}
