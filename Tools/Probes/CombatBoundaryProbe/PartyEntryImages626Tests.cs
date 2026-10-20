using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Legacy;
using Kamidori.Vfs;
internal static class PartyEntryImages626Tests
{
 internal static void Run(string root,string output)
 {
  Directory.CreateDirectory(output);int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("PartyEntryImages626: "+why);}
  var plain=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var registry=Sys4CanonicalRegisteredSources.Read(plain);var vfs=registry.Guard(plain);
  using var doc=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/CodexParty626Audit/image-cohort-oracle.json")));var oracle=doc.RootElement;
  var scripts=new Dictionary<int,Sys4ResolvedScript>();
  foreach(var pin in oracle.GetProperty("sourcePins").EnumerateArray())
  {
   var name=pin.GetProperty("name").GetString()!;var bytes=vfs.ReadAllBytes(name);var hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
   Check(hash==pin.GetProperty("sha256").GetString(),"effective/Readable source pin "+name);var id=pin.GetProperty("resource").GetInt32();scripts.Add(id,new Sys4ResolvedScript(id,name,Sys4ScriptParser.Parse(bytes)));
  }
  var portraits=oracle.GetProperty("groups").GetProperty("portraits").EnumerateArray().Select(x=>new Sys4CanonicalMapImages.Fact(Sys4CanonicalMapImages.FactKind.Portrait,0,x.GetInt32(),true,0,null)).ToArray();
  var plan=Sys4CanonicalPartyImages.PlanEntry(scripts,portraits);var actual=plan.Candidates.Select(x=>x.Resource).OrderBy(x=>x).ToArray();
  var expected=oracle.GetProperty("expectedIds").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
  Check(actual.SequenceEqual(expected),"binary parser cohort union equals independent Readable numeric oracle");
  Check(actual.Length==actual.Distinct().Count()&&actual.Contains(14176),"unique source set includes actual Dmissing roster thumbnail");
  Check(!actual.Contains(10)&&!actual.Contains(40),"skill cost values excluded from image IDs");
  foreach(var id in actual){var bytes=vfs.ResolveNumeric(id).ReadAllBytes();Check(LegacyImageMetadata.TryRead(bytes,out var size)&&size.Width>0&&size.Height>0,"guarded candidate has image metadata "+id);}
  var fellow=scripts[17527];var words=new[]{new Sys4Instruction(60,0x55,"owned-append",new[]{new Sys4Argument(3,0x2DB4E9),new Sys4Argument(0,0x01000001)}),new Sys4Instruction(80,0x55,"owned-cost",new[]{new Sys4Argument(3,0x3A14B1),new Sys4Argument(0,0x02000001)}),new Sys4Instruction(100,2,"exit",Array.Empty<Sys4Argument>())};
  var injected=new Dictionary<int,Sys4ResolvedScript>(scripts){[900000]=new Sys4ResolvedScript(900000,"OWNED-NUMERIC.BIN",new Sys4Script(fellow.Script.Header,words,104))};
  var uncertain=Sys4CanonicalPartyImages.PlanEntry(injected,portraits);
  Check(uncertain.Candidates.Select(x=>x.Resource).OrderBy(x=>x).SequenceEqual(actual)&&uncertain.AppendUnprepared.Contains(0x01000001)&&!uncertain.AppendUnprepared.Contains(0x02000001),"append remains explicit unprepared; adjacent cost bank excluded before decode");
  var noBounds=new Dictionary<int,Sys4ResolvedScript>(scripts);noBounds.Remove(17513);bool rejected=false;try{Sys4CanonicalPartyImages.PlanEntry(noBounds,portraits);}catch(InvalidOperationException){rejected=true;}Check(rejected,"missing source-backed item/skill bounds fail closed");
  File.WriteAllText(Path.Combine(output,"party-entry-images626.json"),JsonSerializer.Serialize(new{status="PASS",checks,scripts=scripts.Count,candidates=actual.Length,sourceIds=actual,appendUnprepared=plan.AppendUnprepared,scope="Exact213effective/Readable pins; all6FELLOW load contracts; binary candidate union vs independent numeric listing oracle; guarded read-only image HEADER metadata only; actual failed14176 covered, costs/append/missing bounds refused. No original image decode/view, native execution, first-screen/GPU/input/user acceptance."}));
  Console.WriteLine($"PASS {checks} complete Party image-cohort checks; {actual.Length} guarded headers");
 }
 private sealed class ImageVfs:IReadOnlyVfs
 {
  internal readonly string Path;internal readonly HashSet<int> Allowed;internal int Resolves;
  internal ImageVfs(string path,IEnumerable<int> allowed){Path=path;Allowed=new(allowed);}
  public VfsEntry ResolveNumeric(int id){if(!Allowed.Contains(id))throw new InvalidOperationException("unadmitted synthetic cohort image");Resolves++;return new VfsEntry("OWNED.BMP",VfsSourceKind.Mod,Path,0,(int)new FileInfo(Path).Length);}
  public VfsEntry Resolve(string id)=>throw new NotSupportedException();public bool TryResolve(string id,out VfsEntry e){e=null!;return false;}public byte[] ReadAllBytes(string id)=>throw new NotSupportedException();
 }
 internal static void Physical(string root,string output)
 {
  Directory.CreateDirectory(output);int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("PartyEntryImages626physical: "+why);}
  using var doc=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/CodexParty626Audit/image-cohort-oracle.json")));var oracle=doc.RootElement;
  var original=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));var guarded=Sys4CanonicalRegisteredSources.Read(original).Guard(original);
  var scripts=new Dictionary<int,Sys4ResolvedScript>();foreach(var p in oracle.GetProperty("sourcePins").EnumerateArray()){var id=p.GetProperty("resource").GetInt32();var name=p.GetProperty("name").GetString()!;var bytes=guarded.ReadAllBytes(name);Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==p.GetProperty("sha256").GetString(),"exact script identity");scripts[id]=new(id,name,Sys4ScriptParser.Parse(bytes));}
  var portraits=oracle.GetProperty("groups").GetProperty("portraits").EnumerateArray().Select(x=>new Sys4CanonicalMapImages.Fact(Sys4CanonicalMapImages.FactKind.Portrait,0,x.GetInt32(),true,0,null)).ToArray();var expected=oracle.GetProperty("expectedIds").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
  var data=new byte[70];using(var stream=new MemoryStream(data))using(var w=new BinaryWriter(stream)){w.Write((ushort)0x4D42);w.Write(70);w.Write(0);w.Write(54);w.Write(40);w.Write(2);w.Write(2);w.Write((ushort)1);w.Write((ushort)32);w.Write(0);w.Write(16);w.Write(0);w.Write(0);w.Write(0);w.Write(0);foreach(var color in new uint[]{0xff112233,0xff445566,0xff778899,0xffabcdef})w.Write(color);}
  var path=Path.Combine(output,"owned-synthetic.bmp");File.WriteAllBytes(path,data);var vfs=new ImageVfs(path,expected);
  var vm=new Sys4Vm();var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);var records=new Sys4NativeRecordRegistry(manager);records.Surfaces.InitializeFreshNativeOwnership();var matrix=new uint[16];for(int i=0;i<16;i++)matrix[i]=i%5==0?0x3f800000u:0;
  var view=new Sys4PreparedConfiguredViewHost(new Sys4NativeConfiguredViewState(manager),manager,matrix,()=>new Sys4NativeAdjustedPivot(0,0,0));using var raster=new Sys4PreparedTargetRaster();raster.PrepareTarget(1,32,32);
  var sprite=new Sys4PreparedSpriteRasterHost(raster,1,raster.PreparedTarget(1),matrix,16,10,matrix);var facts=new Sys4NativeSpriteDrawFacts(1,0,0,0,false,false,new Sys4NativeWindowGeometry(1,0,0,0,1,1),matrix,matrix,matrix,matrix);var host=new Sys4PreparedRecordRasterHost(records,manager,view,sprite,_=>facts);var loader=new Sys4PreparedCachedImageLoader(records.Surfaces,host);records.Surfaces.PrepareLoader(loader);var preparer=new Sys4PreparedNativeImagePreparation(vfs,raster,host,loader,32,128);var keys=new Sys4HostKeyCursor(30000);
  var firstPortrait=portraits[0].Resource;preparer.Prepare(firstPortrait,0,true,keys.Next());
  var result=Sys4CanonicalPartyImages.PrepareEntry(scripts,portraits,loader,(id,div)=>preparer.Prepare(id,0,div,keys.Next()));
  Check(result.Prepared==expected.Length&&result.Reused==0&&result.Pixels==expected.Length*4L&&result.PreparedSources.Count==expected.Length,"entire producer cohort uses same preparation owner");
  foreach(var id in expected)Check(loader.HasVariant(id,0,false),"ordinary candidate ready");
  Check(loader.HasVariant(firstPortrait,0,true)&&raster.SourcePreparationCount==expected.Length+1&&vfs.Resolves==expected.Length+1,"original divided variant retained; exact decode/upload count");
  var repeat=Sys4CanonicalPartyImages.PrepareEntry(scripts,portraits,loader,(_,_)=>throw new InvalidOperationException("repeat preparation"));Check(repeat.Reused==expected.Length&&repeat.Prepared==0,"complete repeat cache hit");
  var reads=vfs.Resolves;int loads=0;
  foreach(var id in new[]{17479,14176,13335,17045,firstPortrait}.Distinct())
  {
   var image=records.Surfaces.ResolveImageForCommand(id)!;try{Check(records.Surfaces.LoadForCommand(image,900,0,false),"representative actual cache load");loads++;}finally{records.Surfaces.ReleaseResolvedImage(image);}
  }
  Check(records.Surfaces.ReleaseForCommand(900)&&loader.ResolveCount==loader.ReleaseCount&&loader.RetirementCount==loads,"every representative source/lease retires once");Check(vfs.Resolves==reads&&raster.SourcePreparationCount==expected.Length+1,"active source loads do not decode/upload");
  File.WriteAllText(Path.Combine(output,"party-entry-images626-physical.json"),JsonSerializer.Serialize(new{status="PASS",checks,candidates=expected.Length,uploads=raster.SourcePreparationCount,loads,resolves=loader.ResolveCount,releases=loader.ReleaseCount,retirements=loader.RetirementCount,scope="Entire1026-ID source producer through real owned D3D/cache with generated2x2BMP substitutes only; exact variant/read/upload counts, reuse, representative source loads and retirement. Original scripts numeric metadata only, no original image decode/view; no actual Party/Unity/native visual/input/user acceptance."}));Console.WriteLine($"PASS {checks} whole-cohort image owner checks");
 }

}
