using System.Text.Json;
using System.Security.Cryptography;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class Room693ShellAudit
{
 internal static void Run(string root,string output)
 {
  var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var vm=new Sys4Vm();var scripts=new Dictionary<int,Sys4ResolvedScript>();var requested=new HashSet<int>();var sources=new List<object>();
  vm.ExternalScriptResolver=id=>{
   if(scripts.TryGetValue(id,out var known))return known;
   var name=vfs.GetNumericLogicalId(id);
   if(!name.EndsWith("INIT.BIN",StringComparison.OrdinalIgnoreCase)&&!name.EndsWith("INIT2.BIN",StringComparison.OrdinalIgnoreCase)&&name!="INITCONFIG.BIN"&&name!="INITCONFIG2.BIN")throw new Exception("Non-initializer external call refused id="+id);
   var bytes=vfs.ReadAllBytes(name);var resolved=new Sys4ResolvedScript(id,name,Sys4ScriptParser.Parse(bytes));scripts.Add(id,resolved);sources.Add(new{id,name,sha256=Convert.ToHexString(SHA256.HashData(bytes))});return resolved;
  };
  // Intentionally NO image metadata/payload resolver. Native-authored IDs and
  // layout/state alone are observed; no protected source lookup occurs.
  vm.TextureDimensionsResolver=id=>{requested.Add(id);return null;};
  vm.ResourceExistsResolver=new Sys4CanonicalResourceAvailability689(vfs).Exists;
  // These four table initializers are independently executable. INIT2's engine
  // config/window/input initialization belongs to the canonical owner graph;
  // a bare numeric VM cannot establish that boundary (retained ShellA failure).
  foreach(var name in new[]{"CGINIT.BIN","EUINIT.BIN","CNINIT.BIN","ITINIT.BIN","ROOM.BIN","CGMODE.BIN"})
  {
   var bytes=vfs.ReadAllBytes(name);var sc=Sys4ScriptParser.Parse(bytes);sources.Add(new{id=-1,name,sha256=Convert.ToHexString(SHA256.HashData(bytes))});
   vm.StartRootScript(sc,name);var trace=vm.StepFrame(10000000);
   if(name.Contains("INIT")?trace.StopReason!=Sys4VmStopReason.Completed:trace.StopReason!=Sys4VmStopReason.Waiting)throw new Exception("Numeric shell audit stopped unexpectedly script="+name+" active="+trace.ActiveScriptName+" reason="+trace.StopReason+" opcode="+trace.StopOpcode.ToString("X")+" at="+trace.StopByteOffset.ToString("X")+" label="+trace.StopLabel);
   Console.WriteLine(name+" reason="+trace.StopReason+" offset="+trace.StopByteOffset.ToString("X")+" dimensionQueries="+requested.Count);
   if(name=="ROOM.BIN")requested.Clear();
  }
  var catalog=GalleryCgCatalog.Read(vm,_=>true); // Catalog predicate only, no lookup.
  var textures=vm.RenderState.Textures.Select(t=>new{t.Id,t.SourceId,t.Width,t.Height}).ToArray();
  var layers=vm.RenderState.Layers.Select(l=>new{l.LayerId,l.TextureId,black=CollectionShellPresentationPolicy.MustBlacken("CGMODE.BIN",l)}).ToArray();
  File.WriteAllText(Path.Combine(output,"gallery-numeric-shell.json"),JsonSerializer.Serialize(new{status="PASS_NUMERIC_METADATA_ONLY",sources,requestedImageDimensions=requested.Order().ToArray(),textures,layers,catalogRows=catalog.Entries.Select(e=>new{e.Row,e.Category,e.Position,e.ResourceId}),scope="Isolated actual four table initializers then direct ROOM/CGMODE metadata VM; not INIT2 or canonical startup/owner/native renderer/Unity/input acceptance. Image dimension resolver only records numeric IDs and returns unavailable; no protected source lookup, metadata bytes, image decode, text/audio or framebuffer."},new JsonSerializerOptions{WriteIndented=true}));
 }
}
