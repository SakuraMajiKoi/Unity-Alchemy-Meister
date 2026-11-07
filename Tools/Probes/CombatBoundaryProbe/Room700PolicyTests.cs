using System.Text.Json;
using Kamidori.Scripting;
internal static class Room700PolicyTests
{
 internal static void Run(string root,string output)
 {
  int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Room700: "+why);}
  var required=new[]{"--canonical-field-development","--canonical-title-development","--canonical-room689","--canonical-appendix691","--canonical-gallery693","--canonical-replay696","--canonical-replay-playback698"};
  Check(!Sys4UserRoomPresentation700.Read(Array.Empty<string>()),"absent flag remains guarded");
  Check(!Sys4UserRoomPresentation700.Read(required),"all existing profile flags remain guarded");
  var user=required.Append(Sys4UserRoomPresentation700.Flag).ToArray();
  Check(Sys4UserRoomPresentation700.Read(user),"explicit complete manual profile admitted");
  Check(Sys4UserRoomPresentation700.Read(user.Append("--canonical-appends")),"existing mount option");
  Check(Sys4UserRoomPresentation700.Read(user.Concat(new[]{"--canonical-frame-journal","numeric.tsv"})),"numeric journal only");
  foreach(var missing in required)
  {
   bool refused=false;try{Sys4UserRoomPresentation700.Read(user.Where(a=>a!=missing));}catch(ArgumentException){refused=true;}Check(refused,"missing prerequisite refused: "+missing);
  }
  foreach(var incompatible in new[]{"--canonical-room689-test","--canonical-diagnostic-quiet","--canonical-field-report","--canonical-field-reference","--canonical-title-extra688-test","--canonical-workshop-synthesis-tour","--canonical-direct-index-verify690","--canonical-unknown","-batchmode","-nographics"})
  {
   bool refused=false;try{Sys4UserRoomPresentation700.Read(user.Append(incompatible));}catch(ArgumentException){refused=true;}Check(refused,"agent/diagnostic/capture invocation refused: "+incompatible);
  }
  File.WriteAllText(Path.Combine(output,"user-profile-policy.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Pure command admission with synthetic arguments only; no user-mode runtime, original text/images/voices or unguarded agent execution. Not normal-presentation acceptance."},new JsonSerializerOptions{WriteIndented=true}));
 }
}
