using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class PartyImages625Tests
{
 internal static void Run(string root,string output)
 {
  Directory.CreateDirectory(output);int checks=0;
  void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("PartyImages625: "+why);}
  void Reject(Action f,string why){bool rejected=false;try{f();}catch(InvalidOperationException){rejected=true;}Check(rejected,why);}
  var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var bytes=vfs.ReadAllBytes("FELLOW.BIN");var sha=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant();
  Check(sha=="e8ef8a64f4f3d8d1c71dfd3ff8ee0ccd7ccfe6a4a9b3e2a90dc84ea0dd2d3000","effective source identity");
  var fellow=new Sys4ResolvedScript(17527,"FELLOW.BIN",Sys4ScriptParser.Parse(bytes));
  Sys4CanonicalMapImages.Fact Fact(int id,bool divided=true,uint key=0,Sys4CanonicalMapImages.FactKind kind=Sys4CanonicalMapImages.FactKind.Portrait)=>new(kind,0,id,divided,key,null);
  var empty=Sys4CanonicalPartyImages.Plan(fellow,Array.Empty<Sys4CanonicalMapImages.Fact>());
  Check(empty.Count==1&&empty[0].Resource==17479&&empty[0].Site==0x827C,"literal first-screen UI source derived from exact site/key");
  var facts=new[]{Fact(500),Fact(123),Fact(500),Fact(999,kind:Sys4CanonicalMapImages.FactKind.Sprite)};
  var candidates=Sys4CanonicalPartyImages.Plan(fellow,facts);
  Check(candidates.Select(x=>x.Resource).SequenceEqual(new[]{17479,123,500}),"same portrait facts deduplicated deterministically; unrelated images excluded");
  Check(candidates.Skip(1).All(x=>x.Site==0x88AC),"ordinary portrait variants attributed to actual FELLOW load");
  Reject(()=>Sys4CanonicalPartyImages.Plan(new Sys4ResolvedScript(0,"FELLOW.BIN",fellow.Script),facts),"resource alias refused");
  foreach(var bad in new[]{Fact(-1),Fact(0),Fact(0x01000001),Fact(123,false),Fact(123,true,0xff00)})Reject(()=>Sys4CanonicalPartyImages.Plan(fellow,new[]{bad}),"invalid/append/foreign variant refused before preparation");
  // Deliberately not image IDs: synthetic facts validate planner algebra only.
  // Actual first-frame recipes have independent authored operand assertions;
  // owner decode/preparation/GPU/physical input remain separate proofs.
  File.WriteAllText(Path.Combine(output,"party-images625.json"),JsonSerializer.Serialize(new{status="PASS",checks,sha256=sha,candidates=candidates.Select(x=>new{id=x.Resource,site=x.Site}),scope="Exact effective FELLOW mode4 UI/portrait load/key/selector/master producer contracts; synthetic admitted-fact dedup/refusal only. No decode, native missing-source identification, GPU/menu/ownership/performance acceptance."}));
  Console.WriteLine($"PASS {checks} Party image-plan checks");
 }
 private sealed class OwnedVfs:IReadOnlyVfs
 {
  internal readonly string Path;internal int Resolves;internal int? Block;
  internal OwnedVfs(string path){Path=path;}
  public VfsEntry ResolveNumeric(int id){Resolves++;if(Block==id)throw new NotSupportedException("owned guard refusal");if(id is not (17479 or 500))throw new InvalidOperationException("unadmitted synthetic image");return new VfsEntry("OWNED.BMP",VfsSourceKind.Mod,Path,0,(int)new FileInfo(Path).Length);}
  public VfsEntry Resolve(string id)=>throw new NotSupportedException();public bool TryResolve(string id,out VfsEntry e){e=null!;return false;}public byte[] ReadAllBytes(string id)=>throw new NotSupportedException();
 }
 internal static void Physical(string root,string output)
 {
  Directory.CreateDirectory(output);var checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("PartyImages625physical: "+why);}
  var bytes=new byte[70];using(var stream=new MemoryStream(bytes))using(var w=new BinaryWriter(stream)){w.Write((ushort)0x4D42);w.Write(70);w.Write(0);w.Write(54);w.Write(40);w.Write(2);w.Write(2);w.Write((ushort)1);w.Write((ushort)32);w.Write(0);w.Write(16);w.Write(0);w.Write(0);w.Write(0);w.Write(0);foreach(var c in new uint[]{0xff112233,0xff445566,0xff778899,0xffabcdef})w.Write(c);}
  var path=Path.Combine(output,"owned-synthetic.bmp");File.WriteAllBytes(path,bytes);var vfs=new OwnedVfs(path);
  var original=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var fellow=new Sys4ResolvedScript(17527,"FELLOW.BIN",Sys4ScriptParser.Parse(original.ReadAllBytes("FELLOW.BIN")));
  var vm=new Sys4Vm();var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);var registry=new Sys4NativeRecordRegistry(manager);registry.Surfaces.InitializeFreshNativeOwnership();
  var identity=new uint[16];for(int i=0;i<16;i++)identity[i]=i%5==0?0x3f800000u:0;
  var view=new Sys4PreparedConfiguredViewHost(new Sys4NativeConfiguredViewState(manager),manager,identity,()=>new Sys4NativeAdjustedPivot(0,0,0));
  using var raster=new Sys4PreparedTargetRaster();raster.PrepareTarget(1,32,32);
  var sprite=new Sys4PreparedSpriteRasterHost(raster,1,raster.PreparedTarget(1),identity,16,10,identity);
  var facts=new Sys4NativeSpriteDrawFacts(1,0,0,0,false,false,new Sys4NativeWindowGeometry(1,0,0,0,1,1),identity,identity,identity,identity);
  var host=new Sys4PreparedRecordRasterHost(registry,manager,view,sprite,_=>facts);var loader=new Sys4PreparedCachedImageLoader(registry.Surfaces,host);registry.Surfaces.PrepareLoader(loader);
  var prepare=new Sys4PreparedNativeImagePreparation(vfs,raster,host,loader,32,128);var keys=new Sys4HostKeyCursor(20000);
  prepare.Prepare(500,0,true,keys.Next());var map=new[]{new Sys4CanonicalMapImages.Fact(Sys4CanonicalMapImages.FactKind.Portrait,0,500,true,0,null)};
  var baseline=raster.SourcePreparationCount;vfs.Block=17479;bool rejected=false;
  try{Sys4CanonicalPartyImages.Prepare(fellow,map,loader,(id,div)=>prepare.Prepare(id,0,div,keys.Next()));}catch(NotSupportedException){rejected=true;}
  Check(rejected&&raster.SourcePreparationCount==baseline&&!loader.HasVariant(17479,0,false)&&loader.HasVariant(500,0,true),"VFS guard refusal propagates before any new payload/variant");vfs.Block=null;
  var prepared=Sys4CanonicalPartyImages.Prepare(fellow,map,loader,(id,div)=>prepare.Prepare(id,0,div,keys.Next()));
  Check(prepared.Prepared==2&&prepared.Reused==0&&prepared.Pixels==8,"exact two ordinary candidate variants uploaded");
  Check(loader.HasVariant(500,0,true)&&loader.HasVariant(500,0,false)&&loader.HasVariant(17479,0,false),"original divided and new ordinary variants coexist");
  var reads=vfs.Resolves;var uploads=raster.SourcePreparationCount;
  var reuse=Sys4CanonicalPartyImages.Prepare(fellow,map,loader,(id,div)=>throw new InvalidOperationException("cached variant decoded again"));
  Check(reuse.Prepared==0&&reuse.Reused==2&&vfs.Resolves==reads&&raster.SourcePreparationCount==uploads,"repeat plan has no decode/upload/state change");
  foreach(var pair in new[]{(17479,false),(500,false),(500,true)})
  {
   var image=registry.Surfaces.ResolveImageForCommand(pair.Item1)!;
   try{Check(registry.Surfaces.LoadForCommand(image,900,0,pair.Item2),"actual cache load selects requested variant");}finally{registry.Surfaces.ReleaseResolvedImage(image);}
   Check(registry.Surfaces.TryReadTextSource(900,out var geometry)&&geometry!=null&&geometry.Width==2&&geometry.Height==2,"same source geometry owner");
  }
  Check(vfs.Resolves==reads&&raster.SourcePreparationCount==uploads,"active loads perform no VFS/decode/upload");
  Check(registry.Surfaces.ReleaseForCommand(900),"final source retirement");
  Check(loader.ResolveCount==loader.ReleaseCount&&loader.RetirementCount==3,"resolved leases and every replaced/final source retire once");
  File.WriteAllText(Path.Combine(output,"party-images625-physical.json"),JsonSerializer.Serialize(new{status="PASS",checks,sourcePreparations=uploads,resolves=loader.ResolveCount,releases=loader.ReleaseCount,retirements=loader.RetirementCount,scope="Owned D3D raster/cache integration with synthetic2x2BMP only; admitted ordinary/divided variants, reuse, guard refusal, load-without-decode and retirement. No original image decode/view, real menu or Unity/user acceptance."}));
  Console.WriteLine($"PASS {checks} Party image owner/variant checks");
 }

}
