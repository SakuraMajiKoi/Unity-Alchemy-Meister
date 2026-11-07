using Kamidori.Scripting;
using Kamidori.Vfs;
using System.Text.Json;
using System.Security.Cryptography;
internal static class Gallery695Header
{
 internal static void Run(string root,string output)
 {
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var bytes=vfs.ReadAllBytes("CGINIT.BIN");if(Convert.ToHexString(SHA256.HashData(bytes))!="7C91A04A57C1757342F90BE8EA8F780AFABC7914F0D8447CD0D714F167CB0286")throw new Exception("CGINIT identity changed");
  var catalog=Sys4ScriptParser.Parse(bytes);var mode=Sys4ScriptParser.Parse(vfs.ReadAllBytes("CGMODE.BIN"));var plan=new Sys4CanonicalGallerySources693(catalog,mode);
  var writes=catalog.Instructions.Where(i=>i.Opcode==0x55).ToDictionary(i=>i.Argument(0).RawValue,i=>unchecked((int)i.Argument(1).RawValue));
  int headers=0;long headerBytes=0;var dimensions=new Dictionary<string,int>();
  for(uint row=GalleryCgCatalog.FirstRow;row<GalleryCgCatalog.RowLimit;row++)
  {
   if(!writes.TryGetValue(GalleryCgCatalog.ResourceTableBase+row*2,out var id)||id<=0)continue;
   Sys4CollectionHeader693.Fact fact;try{fact=Sys4CollectionHeader693.Read(vfs,id,plan.IsProtected);}catch(FileNotFoundException){continue;}
   headers++;headerBytes+=fact.BytesRead;var size=fact.Width+"x"+fact.Height;dimensions[size]=dimensions.GetValueOrDefault(size)+1;
   if(fact.Width<=1024&&fact.Height<=576)continue;
   var result=new{status="PASS_METADATA_ONLY",row,resource=id,width=fact.Width,height=fact.Height,headers,logicalHeaderBytes=headerBytes,headerSha256=fact.HeaderSha256,scope="Bounded metadata reader only; protected classification precedes VFS access. No RGB/alpha sections, scene text, audio, frame, runtime or native parity acceptance."};
   File.WriteAllText(Path.Combine(output,"oversized-header.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine(JsonSerializer.Serialize(result));return;
  }
  File.WriteAllText(Path.Combine(output,"oversized-header.json"),JsonSerializer.Serialize(new{status="PASS_NO_BASE_OVERSIZE",headers,logicalHeaderBytes=headerBytes,dimensions,scope="Base CGINIT full-source bounded header inventory only. No pixel planes. Does not establish all live add-on dimensions or nonzero pan coverage; canonical current image clamp is separately tested."},new JsonSerializerOptions{WriteIndented=true}));
  Console.WriteLine("PASS_NO_BASE_OVERSIZE headers="+headers+" dimensions="+string.Join(",",dimensions.Keys));
 }
}
