using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class Collection704Tests
{
 internal static void Run(string root,string output)
 {
  int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Collection704: "+why);}
  using var metadata=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"Tools/Artifacts/Collection704/CatalogA/catalog-control.json")));
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  if(metadata.RootElement.GetProperty("roots").GetArrayLength()!=Sys4ReplayAdmission704.Entries.Count)throw new Exception("Manifest/catalog mismatch");
  var admission=Sys4CanonicalRegisteredSources.Read(vfs);var policy=new Sys4ReplayPlaybackPolicy698();
  foreach(var row in metadata.RootElement.GetProperty("roots").EnumerateArray())
  {
   var id=row.GetProperty("id").GetInt32();var slot=row.GetProperty("slot").GetInt32();var hash=row.GetProperty("sha256").GetString()!;
   Check(Sys4ReplayAdmission704.Contains(id)==true,"exact bounded root inventory");
   Check(Sys4ReplayAdmission704.MatchesHash(id,hash)==true,"exact effective hash scope");
   Check(!Sys4ReplayAdmission704.MatchesHash(id,new string('0',64)),"changed hash refuses");
   Check(Sys4ReplayAdmission704.MatchesEntry(row.GetProperty("category").GetInt32(),slot,id)==true,"exact authored cell");
   Check(!Sys4ReplayAdmission704.MatchesEntry(row.GetProperty("category").GetInt32()+1,slot,id),"other category refuses");
   bool refused=false;try{admission.DemandNumeric(id);}catch(Sys4CanonicalRegisteredSources.AdmissionFailure){refused=true;}Check(refused,"general source guard stays closed");
   if(true)
   {
    Check(Sys4ReplayAdmission704.Entries.Any(e=>e.Id==id&&e.Slot==slot&&e.Category==row.GetProperty("category").GetInt32()),"entry resolves audited metadata");policy.Arm(id);Check(policy.Protected&&policy.SceneId==id,"selected root retained");
    refused=false;try{policy.Arm(id);}catch(InvalidOperationException){refused=true;}Check(refused,"nested arm refuses");policy.ReturnToMenu();Check(!policy.Protected,"origin retired");
   }
  }
  Check(!Sys4ReplayAdmission704.MatchesEntry(1,0,0)&&!Sys4ReplayAdmission704.MatchesEntry(1,50,0),"outside authored reviewed bounds refuses");
  var ruby=new Sys4Vm();ruby.OpaqueNativePresentation698=()=>true;
  Check(ruby.ReadNativePresentation698(null!,default,out var rubyError,ruby:true)==""&&rubyError==null,"opaque ruby never reads original");
  Check(ruby.NativeRubyPresentation704("")==null,"opaque ruby omitted before native renderer");
  ruby.OpaqueNativePresentation698=()=>false;
  Check(ruby.NativeRubyPresentation704("") is {Length:0},"default empty native reading remains present/unrecovered");
  Check(ruby.NativeRubyPresentation704("a\0b")!.SequenceEqual(new byte[]{97}),"default first NUL retained");
  Check(ruby.NativeRubyPresentation704(new string('a',1024))!.Length==1023,"default authored buffer bound retained");
  Sys4DevelopmentGalleryClothing704.Validate(Sys4ScriptParser.Parse(vfs.ReadAllBytes("CGMODE.BIN")));Check(true,"authored wardrobe predicates validated");
  var wardrobe=new Sys4Vm();wardrobe.SetGlobalInteger(0xFEC3B,2);
  wardrobe.SetGlobalInteger(0x2DD428+111,2);wardrobe.SetGlobalInteger(0x2E39B8+111*5,2);
  wardrobe.SetGlobalInteger(0x2DD428+112,11);wardrobe.SetGlobalInteger(0x2E39B8+112*5,2);
  wardrobe.SetGlobalInteger(0x2DD428+113,2);wardrobe.SetGlobalInteger(0x2E39B8+113*5,3);
  wardrobe.SetGlobalInteger(0x2DD428+114,2); // empty whitelist never matches zero category
  wardrobe.SetGlobalInteger(0x2E39B8+111*5+1,2); // duplicate native whitelist identity
  var eligible=Sys4DevelopmentGalleryClothing704.Eligible(wardrobe,new[]{1,2});
  Check(eligible.SequenceEqual(new[]{111}),"exact type/equal character/nonzero/dedup scope");
  var baseline=wardrobe.CaptureGlobalDataSnapshot();
  Check(Sys4DevelopmentGalleryClothing704.Apply(wardrobe,new[]{1,2}).SequenceEqual(eligible),"all derived eligible rows granted together");
  Check(wardrobe.CaptureGlobalDataSnapshot().Integers.OrderBy(x=>x.Key).SequenceEqual(baseline.Integers.OrderBy(x=>x.Key)),"no gameplay globals/inventory written by grant");
  Replay702Tests.Run(root,output);
  File.WriteAllText(Path.Combine(output,"catalog-policy.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Full audit-pinned catalog/hash/cells, root state/nesting/retirement, all roots still generally refused. Existing702 source-object/profile/producer checks separately retained. No protected string/media decode or native/full playback acceptance."},new JsonSerializerOptions{WriteIndented=true}));
 }
}
