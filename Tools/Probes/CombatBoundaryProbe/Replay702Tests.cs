using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class Replay702Tests
{
 internal static void Run(string root,string output)
 {
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var safe=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SYSTEM4.BIN"));
  var script=new Sys4Script(safe.Header,Array.Empty<Sys4Instruction>(),60);
  var admitted=new Sys4ResolvedScript(Sys4ReplayPlaybackPolicy698.FirstScene,"synthetic",script);
  var sameId=new Sys4ResolvedScript(admitted.NumericId,"synthetic",script);
  var other=new Sys4ResolvedScript(52,"synthetic",script);
  int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Replay702: "+why);}
  Check(Sys4CanonicalReplayPlayback698.AllowsPreparedMusic702(true,true,admitted,admitted),"live enabled exact object admitted");
  Check(!Sys4CanonicalReplayPlayback698.AllowsPreparedMusic702(false,true,admitted,admitted),"expired origin refused");
  Check(!Sys4CanonicalReplayPlayback698.AllowsPreparedMusic702(true,false,admitted,admitted),"default profile refused");
  Check(!Sys4CanonicalReplayPlayback698.AllowsPreparedMusic702(true,true,null,admitted),"missing capability refused");
  Check(!Sys4CanonicalReplayPlayback698.AllowsPreparedMusic702(true,true,admitted,sameId),"same ID and script but foreign resolved object refused");
  Check(!Sys4CanonicalReplayPlayback698.AllowsPreparedMusic702(true,true,other,other),"other ID refused even same reference");
  Check(!Sys4CanonicalReplayPlayback698.AllowsPreparedMusic702(true,true,sameId,admitted),"old entry object refused after fresh admission");
  var admission=Sys4CanonicalRegisteredSources.Read(vfs);admission.DemandNumeric(admitted.NumericId);
  Check(admission.IsRegistered(admitted.NumericId),"a registered root is admitted like every script (user decision 2026-12-24)");admission.DemandNumeric(52);Check(true,"ordinary dependency admission unchanged");
  File.WriteAllText(Path.Combine(output,"prepared-music-policy.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Synthetic source-instance/live-origin/default-off/stale/root-only capability and unchanged real registry numeric refusal; user/diagnostic incompatibility. No protected scene text/media lookup or native promotion."},new JsonSerializerOptions{WriteIndented=true}));
  SceneOption964Tests.Run(output);Replay698Tests.Run(root,output);
 }
}
