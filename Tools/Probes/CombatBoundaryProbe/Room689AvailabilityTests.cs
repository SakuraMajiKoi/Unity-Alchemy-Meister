using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class Room689AvailabilityTests
{
 private sealed class Metadata:IReadOnlyVfs,IReadOnlyVfsResourceCatalog,IReadOnlyVfsAppendMounts
 {
  private readonly LegacyGameVfs inner;internal readonly List<int> Numeric=new();internal int WholeFileReads;
  internal Metadata(LegacyGameVfs source){inner=source;}
  public VfsEntry ResolveNumeric(int id){Numeric.Add(id);return inner.ResolveNumeric(id);}
  public VfsEntry Resolve(string id)=>inner.Resolve(id);
  public bool TryResolve(string id,out VfsEntry e)=>inner.TryResolve(id,out e!);
  public byte[] ReadAllBytes(string id){WholeFileReads++;return inner.ReadAllBytes(id);}
  public string GetNumericLogicalId(int id)=>((IReadOnlyVfsResourceCatalog)inner).GetNumericLogicalId(id);
  public bool HasActiveAppendLayers=>((IReadOnlyVfsResourceCatalog)inner).HasActiveAppendLayers;
  public IReadOnlyList<int> MountedAppendNamespaces=>((IReadOnlyVfsAppendMounts)inner).MountedAppendNamespaces;
 }
 internal static void Run(string root,string output)
 {
  var source=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var metadata=new Metadata(source);var availability=new Sys4CanonicalResourceAvailability689(metadata);var admission=Sys4CanonicalRegisteredSources.Read(metadata);var guarded=admission.Guard(metadata);var checks=new List<string>();
  void Check(bool ok,string name){if(!ok)throw new Exception(name);checks.Add(name);}
  Check(availability.Exists(0x4532),"ordinary authored Music sheet exists");
  Check(!availability.Exists(-1),"invalid numeric resource refused");
  Check(!availability.Exists(0x04000000),"unmounted namespace4 unavailable");
  //Documented SPINIT first registered wrapper432E: catalog query returns a
  //boolean, but guarded playback/source lookup must still refuse before VFS.
  Check(availability.Exists(0x432E),"registered wrapper catalog availability remains separate from admission");
  var before=metadata.Numeric.Count;var denied=false;
  try{guarded.ResolveNumeric(0x432E);}catch(Sys4CanonicalRegisteredSources.AdmissionFailure){denied=true;}
  Check(denied&&metadata.Numeric.Count==before,"registered numeric source refused before inner lookup");
  denied=false;var alias=metadata.GetNumericLogicalId(0x432E);
  try{guarded.Resolve(alias);}catch(Sys4CanonicalRegisteredSources.AdmissionFailure){denied=true;}
  Check(denied,"registered logical alias remains refused");
  Check(guarded.ResolveNumeric(0x4532).LogicalId==metadata.GetNumericLogicalId(0x4532),"ordinary source admission unchanged");
  Check(metadata.WholeFileReads==0,"availability uses entry metadata only; no whole-file read API");
  File.WriteAllText(Path.Combine(output,"availability-guards.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Real VFS catalog availability and unchanged registered numeric/alias source guards; registry initializer metadata only. No scene script/media payload read, image/voice/text decode, renderer/audio or native parity claim."},new JsonSerializerOptions{WriteIndented=true}));
  Console.WriteLine("Room689 availability/guard PASS "+checks.Count+" checks");
 }
}
