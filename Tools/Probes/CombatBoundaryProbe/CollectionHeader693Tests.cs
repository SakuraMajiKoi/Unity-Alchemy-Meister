using System.Text.Json;
using System.Buffers.Binary;
using System.Security.Cryptography;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class CollectionHeader693Tests
{
 internal static void Run(string root,string output)
 {
  var checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Header693: "+why);}
  byte[] Bmp(int w,int h){var b=new byte[100];b[0]=(byte)'B';b[1]=(byte)'M';BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(18),w);BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(22),h);return b;}
  foreach(var size in new[]{(147,83),(1024,576),(1,1)})
  {using var stream=new MemoryStream(Bmp(size.Item1,size.Item2));var fact=Sys4CollectionHeader693.ReadBounded(stream,100);Check(fact.Width==size.Item1&&fact.Height==size.Item2,"real header geometry");Check(stream.Position==26&&fact.BytesRead==26,"BMP reads only dimensions; no pixel plane");}
  var acgf=new byte[180];acgf[0]=(byte)'A';acgf[1]=(byte)'C';acgf[2]=(byte)'G';acgf[3]=(byte)'F';
  void I(int at,int value)=>BinaryPrimitives.WriteInt32LittleEndian(acgf.AsSpan(at),value);
  I(4,1);I(12,56);I(16,56);I(20,56);I(44,147);I(48,83);
  using(var stream=new MemoryStream(acgf)){var f=Sys4CollectionHeader693.ReadBounded(stream,acgf.Length);Check(f.Width==147&&f.Height==83,"ACGF bitmap header geometry");Check(stream.Position==80&&f.BytesRead==80,"no ACGF RGB/alpha section read");}
  foreach(var data in new[]{new byte[24],Bmp(0,20),Bmp(2,int.MinValue)}){var refused=false;try{using var stream=new MemoryStream(data);Sys4CollectionHeader693.ReadBounded(stream,data.Length);}catch(Exception e) when(e is InvalidDataException or NotSupportedException){refused=true;}Check(refused,"missing/invalid dimensions fail closed");}
  I(20,acgf.Length);var bounds=false;try{using var stream=new MemoryStream(acgf);Sys4CollectionHeader693.ReadBounded(stream,acgf.Length);}catch(InvalidDataException){bounds=true;}Check(bounds,"ACGF entry bounds checked before header read");
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var denied=false;try{Sys4CollectionHeader693.Read(vfs,-1,_=>false);}catch(InvalidOperationException){denied=true;}Check(denied,"unclassified source rejected before VFS lookup");
  var bytes=vfs.ReadAllBytes("CGINIT.BIN");Check(Convert.ToHexString(SHA256.HashData(bytes))=="7C91A04A57C1757342F90BE8EA8F780AFABC7914F0D8447CD0D714F167CB0286","matched CGINIT identity");
  var plan=new Sys4CanonicalGallerySources693(Sys4ScriptParser.Parse(bytes),Sys4ScriptParser.Parse(vfs.ReadAllBytes("CGMODE.BIN")));
  Check(plan.Full.Count==1113&&plan.Thumbnails.Count==170,"numeric catalog source sets");Check(plan.IsProtected(123)&&plan.IsProtected(17909),"first full/thumbnail members");Check(!plan.IsProtected(14216),"authored category chrome excluded from protected catalog");
  var categories=plan.CategoryImages(Sys4ScriptParser.Parse(vfs.ReadAllBytes("EUINIT.BIN"))).ToArray();
  Check(categories.Contains(14216)&&!categories.Contains(14293),"only authored category column0; optional column1 excluded");
  var meta=categories.Select(id=>new{id,extension=Path.GetExtension(vfs.GetNumericLogicalId(id))}).ToArray();
  File.WriteAllText(Path.Combine(output,"category-kinds.json"),JsonSerializer.Serialize(meta));Console.WriteLine("Category catalog kinds "+string.Join(",",meta.Select(x=>x.id+":"+x.extension)));
  Check(meta.All(x=>x.extension.Equals(".AGF",StringComparison.OrdinalIgnoreCase)||x.extension.Equals(".BMP",StringComparison.OrdinalIgnoreCase)),"category image catalog kinds, metadata only");
  Check(!categories.Contains(3),"EUINIT scalar3 is not an admitted category image");
  var kinds=plan.Full.Union(plan.Thumbnails).Order().Select(id=>{string extension;try{extension=Path.GetExtension(vfs.GetNumericLogicalId(id));}catch(FileNotFoundException){extension="<catalog-unavailable>";}return new{id,extension};}).ToArray();
  File.WriteAllText(Path.Combine(output,"protected-catalog-kinds.json"),JsonSerializer.Serialize(kinds));Console.WriteLine("Protected catalog kinds "+string.Join(",",kinds.GroupBy(x=>x.extension).Select(g=>g.Key+":"+g.Count())));
  var numericVm=new Sys4Vm();var catalogScript=Sys4ScriptParser.Parse(bytes);numericVm.StartRootScript(catalogScript,"CGINIT.BIN");
  Check(numericVm.StepFrame(10000).StopReason==Sys4VmStopReason.Completed,"actual catalog initializer completes without pixel lookup");
  plan.IncludeLive(numericVm);Check(plan.Full.Count==1113&&plan.Thumbnails.Count==170,"base live reconciliation retains protected source sets");
  void WriteSynthetic(params (uint Cell,uint Value)[] writes)
  {
   var instructions=new List<Sys4Instruction>();var at=Sys4Header.Size;
   foreach(var w in writes){instructions.Add(new Sys4Instruction(at,0x55,"numeric-fixture",new[]{new Sys4Argument(3,w.Cell),new Sys4Argument(0,w.Value)}));at+=20;}
   instructions.Add(new Sys4Instruction(at,2,"numeric-fixture",Array.Empty<Sys4Argument>()));
   numericVm.StartRootScript(new Sys4Script(catalogScript.Header,instructions,at+4),"SYNTHETIC-NAMESPACE-METADATA");Check(numericVm.StepFrame(100).StopReason==Sys4VmStopReason.Completed,"synthetic native integer metadata writes");
  }
  // Explicit synthetic IDs only: no claim these are native constants/assets,
  // and none is resolved or passed to a pixel/header reader.
  WriteSynthetic((GalleryCgCatalog.ResourceTableBase+2,0x03001001),(Sys4CanonicalGallerySources693.ThumbnailTable+101,0x03001002),(0xFEC14,0x03001003),(0x2DB4E9,0x03001004),(0x2D301B,0x03001005));
  plan.IncludeLive(numericVm);Check(plan.IsProtected(0x03001001)&&plan.IsProtected(0x03001002),"initialized namespaced full/thumbnail IDs reconciled");
  var safeLive=plan.LiveSafeImages(numericVm).ToHashSet();Check(safeLive.Contains(0x03001003)&&safeLive.Contains(0x03001004)&&safeLive.Contains(0x03001005),"authoritative category/item/actor safe source tables");
  Check(!plan.IsProtected(0x03001003)&&!plan.IsProtected(0x03001004),"safe and protected namespace samples stay distinct");
  // Synthetic category1000 is outside the authored base category set; this
  // prevents another category's conservative first-page scan masking the bug.
  const uint laterRow=GalleryCgCatalog.RowLimit-2;
  WriteSynthetic((GalleryCgCatalog.CategoryTableBase+laterRow,1000),(GalleryCgCatalog.PageTableBase+laterRow,1),(GalleryCgCatalog.SubindexTableBase+laterRow,1),(Sys4CanonicalGallerySources693.ThumbnailTable+1000*100+101,0x03001006));
  plan.IncludeLive(numericVm);Check(plan.IsProtected(0x03001006),"later-page thumbnail follows page*100+subindex before pixel access");
  WriteSynthetic((GalleryCgCatalog.PageTableBase+laterRow,uint.MaxValue));var negativePosition=false;try{plan.IncludeLive(numericVm);}catch(InvalidOperationException){negativePosition=true;}Check(negativePosition,"negative page position refused before resource access");
  WriteSynthetic((GalleryCgCatalog.PageTableBase+laterRow,1));
  plan.IncludePresentationMetadata695(vfs);
  File.WriteAllText(Path.Combine(output,"presentation-ids.json"),JsonSerializer.Serialize(plan.Presentation695.Order().ToArray()));
  Check(plan.Presentation695.Contains(50332358),"actual mounted EU optional presentation50332358 classified before cold pixels");
  WriteSynthetic((0xFEC12+16*2,0x03001007),(0xFEC12+16*2+1,0x03001008),(0xFEC3A+16,2),(0x2B10BC+2*17+3,0x03001009));
  plan.IncludeLive(numericVm);Check(plan.IsProtected(0x03001008),"live direct optional category source is quarantined");
  Check(plan.LiveSafeImages(numericVm).Contains(0x03001009),"category master fallback portrait follows actual EU row/column3");
  WriteSynthetic((GalleryCgCatalog.CategoryTableBase+1,uint.MaxValue));var refusedCategory=false;try{plan.IncludeLive(numericVm);}catch(InvalidOperationException){refusedCategory=true;}Check(refusedCategory,"negative live category refused by host quarantine before asset lookup");
  File.WriteAllText(Path.Combine(output,"collection-header.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Synthetic BMP/ACGF bounded metadata reads, malformed/bounds refusals and classification-before-lookup; matched actual script tables only. No protected image source/header/pixel lookup, native renderer, Unity or acceptance."},new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine("Collection693 header/source checks="+checks);
 }
}
