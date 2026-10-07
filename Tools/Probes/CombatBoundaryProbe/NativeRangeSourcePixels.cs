using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Research-only retained payload for reached patched SO016.AGF, which is a
// Windows BMP. Native004321D0's32-bit upload compares the complete ARGB key
// and otherwise preserves all four channels, including RGB at zero alpha.
internal sealed class NativeRangeSourcePixels
{
    private readonly Dictionary<(object Lifetime,long Generation),byte[]> retained=new();
    private readonly List<object> identities=new();
    private readonly IReadOnlyVfs vfs;
    private readonly string output;
    internal NativeRangeSourcePixels(IReadOnlyVfs vfs,string output)
    {this.vfs=vfs;this.output=output;}
    internal void Retain(Sys4TextureRecord record)
    {
        var identity=(record.Lifetime,record.Generation);
        if(retained.ContainsKey(identity))return;
        if(record.Id!=192||record.SourceId!=13366||record.LoadMode!=1)
            throw new InvalidOperationException("Unreviewed native range source payload.");
        var entry=vfs.ResolveNumeric(record.SourceId.Value);var bytes=entry.ReadAllBytes();
        var pixels=DecodeBmp32(bytes,record.Width,record.Height,record.ColorKey,out var keyed);
        retained.Add(identity,pixels);
        // No later VFS lookup participates in rendering this captured owner.
        var filename=$"source-{record.Id}-{retained.Count-1}.rgba";
        File.WriteAllBytes(Path.Combine(output,filename),pixels);
        identities.Add(new{record.Id,record.SourceId,record.Width,record.Height,record.LoadMode,
            record.ColorKey,record.Generation,entry.LogicalId,entry.Provenance,filename,
            nativeColorKey=NormalizeColorKey(record.ColorKey),
            payloadSha256=Convert.ToHexString(SHA256.HashData(bytes)),
            pixelsSha256=Convert.ToHexString(SHA256.HashData(pixels)),keyed,
            orientation="top-to-bottom RGBA; straight channels; RGB retained at zero alpha"});
    }
    internal void Write()=>File.WriteAllText(Path.Combine(output,"native-range-source-pixels.json"),
        JsonSerializer.Serialize(new{status=retained.Count>0?"RETAINED":"NOT_REACHED",scope="Research-only BMP32 upload inputs; no production raster or native scene acceptance",
            sources=identities},new JsonSerializerOptions{WriteIndented=true}));
    internal static byte[] DecodeBmp32(byte[] bytes,int width,int height,int colorKey,out int keyed)
    {
        int I(int at)=>BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(at,4));
        if(bytes.Length<54||bytes[0]!='B'||bytes[1]!='M'||I(14)!=40||I(18)!=width||
            I(22)!=height||BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(26,2))!=1||
            BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(28,2))!=32||I(30)!=0||
            width<=0||height<=0)
            throw new InvalidOperationException("Native range payload requires reviewed positive-height BI_RGB32 BMP.");
        var start=I(10);var size=checked(width*height*4);
        if(start<54||(long)start+size>bytes.Length)throw new InvalidDataException("Truncated native range BMP32.");
        var rgba=new byte[size];keyed=0;
        //24900422940 normalizes the raw script operand before004321D0:
        // negative -> ARGB0; nonnegative -> opaque low24-bit RGB.
        var nativeColorKey=NormalizeColorKey(colorKey);
        for(var y=0;y<height;y++)for(var x=0;x<width;x++)
        {
            var source=start+((height-1-y)*width+x)*4;var destination=(y*width+x)*4;
            var argb=BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(source,4));
            if(argb==nativeColorKey){keyed++;continue;}
            rgba[destination]=bytes[source+2];rgba[destination+1]=bytes[source+1];
            rgba[destination+2]=bytes[source];rgba[destination+3]=bytes[source+3];
        }
        return rgba;
    }
    internal static uint NormalizeColorKey(int raw)=>raw<0?0u:0xff000000u|unchecked((uint)raw&0xffffffu);
    internal static void Test(string output)
    {
        var checks=0;
        void Check(bool result,string name){checks++;if(!result)throw new InvalidOperationException("Native BMP32 source: "+name);}
        var bytes=new byte[54+16];bytes[0]=(byte)'B';bytes[1]=(byte)'M';
        void I(int at,int value)=>BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(at,4),value);
        I(10,54);I(14,40);I(18,2);I(22,2);bytes[26]=1;bytes[28]=32;
        // File bottom row first. The complete native key includes alpha.
        I(54,unchecked((int)0x80010203));I(58,unchecked((int)0xff040506));
        I(62,0x00ffffff);I(66,-1);
        var pixels=DecodeBmp32(bytes,2,2,0xffffff,out var keyed);
        Check(keyed==1,"only opaque white matchesFFFFFFFF");
        Check(pixels.AsSpan(0,4).SequenceEqual(new byte[]{255,255,255,0}),"transparent RGB preserved");
        Check(pixels.AsSpan(4,4).SequenceEqual(new byte[4]),"matched key clears every channel");
        Check(pixels.AsSpan(8,8).SequenceEqual(new byte[]{1,2,3,128,4,5,6,255}),"bottom row orientation and straight alpha");
        var negative=DecodeBmp32(bytes,2,2,-1,out var negativeKeyed);
        Check(negativeKeyed==0&&negative.AsSpan(4,4).SequenceEqual(new byte[]{255,255,255,255}),
            "negative operand does not clear opaque white");
        Check(NormalizeColorKey(int.MinValue)==0&&NormalizeColorKey(-1)==0&&
            NormalizeColorKey(0)==0xff000000&&NormalizeColorKey(int.MaxValue)==0xffffffff,
            "native signed operand normalization before pixel upload");
        Array.Clear(bytes,54,16);
        Check(pixels[8]==1&&pixels[11]==128,"retained pixels independent of source mutation");
        I(22,-2);
        try{DecodeBmp32(bytes,2,2,-1,out _);throw new Exception("Unreviewed top-down source accepted");}
        catch(InvalidOperationException){checks++;}
        I(22,2);I(10,bytes.Length);
        try{DecodeBmp32(bytes,2,2,-1,out _);throw new Exception("Truncated source accepted");}
        catch(InvalidDataException){checks++;}
        File.WriteAllText(Path.Combine(output,"native-range-source-pixel-tests.json"),
            JsonSerializer.Serialize(new{status="PASS",checks,scope="Native BMP32 bounded upload input orientation/key/retention"}));
    }
}
