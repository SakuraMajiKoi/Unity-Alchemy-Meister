using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Vfs;
internal static class Collection701HeaderAudit
{
 internal static void Run(string root,string output)
 {
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var ids=JsonSerializer.Deserialize<int[]>(File.ReadAllText(Path.Combine(root,"Tools/Artifacts/Room701/menu-source-ids.json")))!;
  var results=new List<object>();
  foreach(var id in ids.Distinct())
  {
   var e=vfs.ResolveNumeric(id);using var stream=new FileStream(e.SourcePath,FileMode.Open,FileAccess.Read,FileShare.Read);stream.Position=e.Offset;
   byte[] Read(int length){if(length<0||stream.Position+length>(long)e.Offset+e.Length)throw new InvalidDataException("Header bounds");var b=new byte[length];stream.ReadExactly(b);return b;}
   int I(byte[] b,int at)=>BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(at,4));
   int S(byte[] b,int at)=>BinaryPrimitives.ReadUInt16LittleEndian(b.AsSpan(at,2));
   var prefix=Read(24);byte[] header;string format;int bits=0,width=0,height=0,dib=0,pixelOffset=0,compression=0;bool admitted;
   if(prefix[0]=='B'&&prefix[1]=='M')
   {
    format="BMP";dib=I(prefix,14);pixelOffset=I(prefix,10);
    // Read DIB metadata only. Never cross its advertised pixel-data offset.
    var total=dib==12?26:54;if(pixelOffset<total)throw new InvalidDataException("Pixel offset overlaps metadata");
    header=prefix.Concat(Read(total-24)).ToArray();
    if(dib==12){width=S(header,18);height=S(header,20);bits=S(header,24);}
    else{width=I(header,18);height=I(header,22);bits=S(header,28);compression=I(header,30);}
    admitted=dib==40&&pixelOffset==54&&width>0&&height>0&&S(header,26)==1&&compression==0&&bits is 24 or 32;
   }
   else
   {
    if(!LegacyImageMetadata.IsAcgfContainer(prefix))throw new InvalidDataException("Non-image resource refused before further read");
    format="ACGF";var expanded=I(prefix,12);var duplicate=I(prefix,16);var stored=I(prefix,20);
    if(expanded<56||expanded!=duplicate||expanded>0x1000000||stored<0||stored>e.Length-24||stored>0x1000000)throw new InvalidDataException("Bitmap header bounds");
    var packed=Read(stored);header=stored==expanded?packed:Lzss.Decompress(packed,expanded);
    width=I(header,20);height=I(header,24);bits=S(header,30);compression=I(header,32);
    admitted=width>0&&height>0&&bits is 8 or 24&&compression==0;
   }
   object? planes=null;
   if(format=="ACGF")
   {
    // Descriptor-only: seek over stored pixel bytes, never read or decompress them.
    var descriptor=Read(12);var rgbExpanded=I(descriptor,0);var rgbDuplicate=I(descriptor,4);var rgbStored=I(descriptor,8);
    if(rgbStored<0||stream.Position+rgbStored>(long)e.Offset+e.Length)throw new InvalidDataException("RGB bounds");
    stream.Seek(rgbStored,SeekOrigin.Current);object? alpha=null;
    if(I(prefix,4)==2)
    {
     var a=Read(24);var d=Read(12);
     alpha=new{magic=Convert.ToHexString(a.AsSpan(0,4)),type=I(a,4),flags=I(a,8),size=I(a,12),width=I(a,16),height=I(a,20),expanded=I(d,0),duplicate=I(d,4),stored=I(d,8)};
    }
    planes=new{type=I(prefix,4),rgbExpanded,rgbDuplicate,rgbStored,paletteCount=bits==8?I(header,48):0,alpha};
   }
   results.Add(new{id,format,width,height,bits,dib,pixelOffset,compression,managedHeaderSubset=admitted,headerSha256=Convert.ToHexString(SHA256.HashData(header)),metadataEndOffset=stream.Position-e.Offset,planes});
  }
  File.WriteAllText(Path.Combine(output,"header-formats.json"),JsonSerializer.Serialize(new{status="PASS_METADATA_ONLY",results,scope="Only bounded bitmap headers; no RGB/alpha image sections decoded, displayed or exported. managedHeaderSubset compares existing managed decoder restrictions, not native parity."},new JsonSerializerOptions{WriteIndented=true}));
 }
}
