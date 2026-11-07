using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class Replay703Tests
{
 internal static void Run(string root,string output)
 {
  int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Replay703: "+why);}
  using var metadata=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"Tools/Artifacts/Room703/AuditA/first-page-control.json")));
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var admission=Sys4CanonicalRegisteredSources.Read(vfs);var policy=new Sys4ReplayPlaybackPolicy698();
  foreach(var row in metadata.RootElement.GetProperty("roots").EnumerateArray())
  {
   var id=row.GetProperty("id").GetInt32();var slot=row.GetProperty("slot").GetInt32();var hash=row.GetProperty("sha256").GetString()!;
   Check(Sys4ReplayAdmission703.Contains(id)==(slot<=3),"exact bounded root inventory");
   Check(Sys4ReplayAdmission703.MatchesHash(id,hash)==(slot<=3),"exact effective hash scope");
   Check(!Sys4ReplayAdmission703.MatchesHash(id,new string('0',64)),"changed hash refuses");
   Check(Sys4ReplayAdmission703.MatchesEntry(1,slot,id)==(slot<=3),"exact authored cell");
   Check(!Sys4ReplayAdmission703.MatchesEntry(2,slot,id),"other category refuses");
   bool refused=false;try{admission.DemandNumeric(id);}catch(Sys4CanonicalRegisteredSources.AdmissionFailure){refused=true;}Check(refused,"general source guard stays closed");
   if(slot<=3)
   {
    Check(Sys4ReplayAdmission703.SceneFor(slot)==id,"slot resolves audited metadata");policy.Arm(id);Check(policy.Protected&&policy.SceneId==id,"selected root retained");
    refused=false;try{policy.Arm(id);}catch(InvalidOperationException){refused=true;}Check(refused,"nested arm refuses");policy.ReturnToMenu();Check(!policy.Protected,"origin retired");
   }
  }
  Check(!Sys4ReplayAdmission703.MatchesEntry(1,0,0)&&!Sys4ReplayAdmission703.MatchesEntry(1,50,0),"outside authored reviewed bounds refuses");
  Replay702Tests.Run(root,output);
  File.WriteAllText(Path.Combine(output,"reviewed-roots-policy.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Audit-pinned three roots/hash/cells, root state/nesting/retirement, all eight roots still generally refused. Existing702 source-object/profile/producer checks separately retained. No protected string/media decode or native/full playback acceptance."},new JsonSerializerOptions{WriteIndented=true}));
 }
}
