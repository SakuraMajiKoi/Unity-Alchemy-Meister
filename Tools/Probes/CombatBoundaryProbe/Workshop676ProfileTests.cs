using Kamidori.Scripting;
using Kamidori.Vfs;
using Kamidori.Runtime;
using System.Text.Json;
internal static class Workshop676ProfileTests
{
 internal static void Run(string root,string output)
 {
  Directory.CreateDirectory(output);int checks=0;void C(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
  var generated=Sys4CanonicalDebugFieldEntry.GeneratedLayers(Path.Combine(root,"Tools/Artifacts/DebugField669/CodexWorkshop673"),out var mount);
  var vfs=Sys4CanonicalWorkshopProfile676.BaseGame(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"),generated);
  C(vfs.MountedAppendNamespaces.SequenceEqual(new[]{mount.Namespace}),"only generated namespace mounted");
  C(!vfs.TryResolve("$1$AUTORUN.BIN",out _),"unmounted add-on autorun unavailable");
  C(!vfs.TryResolve("$1$SPINIT.BIN",out _),"unmounted add-on registry unavailable");
  C(vfs.TryResolve("$"+mount.Namespace+"$AUTORUN.BIN",out _),"generated authored initializer remains available");
  var admission=Sys4CanonicalRegisteredSources.Read(vfs);var guarded=admission.Guard(vfs);var refused=false;
  try{guarded.ResolveNumeric(0x1000148);}catch(Sys4CanonicalRegisteredSources.AdmissionFailure){refused=true;}C(refused,"protected/unmounted add-on dependency still refused");
  C(guarded.TryResolve("STUDIO.BIN",out _),"base Workshop remains available");
  var followup=Sys4ScriptParser.Parse(guarded.ReadAllBytes("SC1020.BIN"));
  var identities=new Sys4CanonicalScriptIdentityCatalog();C(identities.Find(followup)==null,"unrecorded script lookup has no source");
  identities.Record(followup,9828,guarded.Resolve("SC1020.BIN"),guarded.ReadAllBytes("SC1020.BIN"));C(identities.Find(followup)?.Identity.LogicalId=="SC1020.BIN","recorded active-source lookup preserves identity");
  C(followup.TryGetInstruction(0x1E308,out var consume)&&Kamidori.Runtime.Fixtures.CanonicalWorkshopCraft676.IsExpectedConsumption(followup,consume),"effective SC1020 exact ADDITEM16 delta minus1 packet");
  C(!Kamidori.Runtime.Fixtures.CanonicalWorkshopCraft676.IsExpectedConsumption(followup,new Sys4Instruction(0x1E308,3,"synthetic changed target",new[]{new Sys4Argument(0,94)})),"different item mutator target refused");
  File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,mounted=vfs.MountedAppendNamespaces,scope="Explicit development mount profile, authored generated initializer and unchanged source guard; no scene playback or save adoption"},new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine("Workshop676 profile PASS checks="+checks);
 }
}
