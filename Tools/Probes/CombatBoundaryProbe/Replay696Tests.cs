using System.Text.Json;
using System.Security.Cryptography;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class Replay696Tests
{
 internal static void Run(string root,string output)
 {
  int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Replay696: "+why);}
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var hmode=vfs.ReadAllBytes("HMODE.BIN");Check(Convert.ToHexString(SHA256.HashData(hmode))=="447735681384CA47FE2EB25D118552C62BCF1CAB1675D835D5ECB7D382E69F8F","matched HMODE effective/Readable identity");
  var replay=new Sys4CanonicalReplaySources696(vfs);
  Check(replay.Thumbnails.Count>=46&&replay.Presentation.Count>=6,"base protected source families retained");
  Check(replay.SafeImages.Contains(17655)&&replay.SafeImages.Contains(17044),"literal UI sheets");
  Check(!replay.SafeImages.Intersect(replay.Protected).Any(),"Replay source families do not overlap in current metadata");
  var gallery=new Sys4CanonicalGallerySources693(Sys4ScriptParser.Parse(vfs.ReadAllBytes("CGINIT.BIN")),Sys4ScriptParser.Parse(vfs.ReadAllBytes("CGMODE.BIN"))){Replay696=replay};
  Check(replay.Protected.All(gallery.IsProtected),"combined source exclusion precedes all image preparation");
  Check(replay.Protected.All(id=>gallery.ProtectedSources695.Contains(id)),"all protected Replay headers join shared black preparation");
  var vm=new Sys4Vm();vm.SetGlobalInteger(ReplaySceneCatalog.CategoryMetadataBase+2,0x03001010);vm.SetGlobalInteger(ReplaySceneCatalog.CategoryMetadataBase+3,0x03001011);vm.SetGlobalInteger(Sys4CanonicalReplaySources696.ThumbnailTable+51,0x03001012);
  replay.IncludeLive(vm);Check(replay.IsProtected(0x03001011)&&replay.IsProtected(0x03001012),"synthetic initialized namespaces classified without asset access");
  Check(replay.SafeImages.Contains(0x03001010)&&!replay.IsProtected(0x03001010),"synthetic safe face stays distinct");
  Check(vm.TryGetGlobalInteger(ReplaySceneCatalog.CategoryMetadataBase+3,out var after)&&after==0x03001011,"classification leaves canonical metadata unchanged");
  Check(!Sys4CanonicalRoomPreparation689.AllowsCold(17717,false,true),"Replay remains refused by default");
  Check(Sys4CanonicalRoomPreparation689.AllowsCold(17717,false,true,true),"explicit shell flag admits only HMODE");
  var admission=Sys4CanonicalRegisteredSources.Read(vfs);Check(!admission.CanPrepareCold(0x432E),"first actual registered scene remains cold-refused");
  bool refused=false;try{admission.DemandNumeric(0x432E);}catch(Sys4CanonicalRegisteredSources.AdmissionFailure){refused=true;}Check(refused,"registered scene source still refused before resolution");
  Check(!new RegisteredSceneSafetyPolicy().Enabled,"optional scene safety remains default off");
  var first=CollectionShellPresentationPolicy.EntryLayerBase;for(int id=first;id<first+8;id++)Check(Sys4CanonicalReplay696.MustBlacken(id),"native thumbnail record exclusion");
  Check(Sys4CanonicalReplay696.MustBlacken(2000)&&!Sys4CanonicalReplay696.MustBlacken(first-1)&&!Sys4CanonicalReplay696.MustBlacken(first+8),"presentation and exact eight-record bounds");
  File.WriteAllText(Path.Combine(output,"replay-metadata.json"),JsonSerializer.Serialize(new{status="PASS",checks,thumbnails=replay.Thumbnails.Count,presentations=replay.Presentation.Count,safeSources=replay.SafeImages.Count,scope="Actual matched HMODE/base+mounted initializer metadata, source union/refusal/record predicates and explicit synthetic live namespace samples. No scene script/media/header/pixel/text/audio read, Unity/native rendering or full playback acceptance."},new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine("Replay696 metadata checks="+checks);
 }
}
