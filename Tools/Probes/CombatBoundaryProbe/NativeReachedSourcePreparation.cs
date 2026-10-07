using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;
using Kamidori.Runtime;
using Kamidori.Legacy;
// Numeric/hash preparation coverage. Original pixels decoded in memory only;
// no image/text/audio publication or legacy/native clock adoption.
internal static class NativeReachedSourcePreparation
{
 internal static void Run(string workspace,string destination)
 {
  var root=Path.GetFullPath(workspace);var output=Path.GetFullPath(destination);
  if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new ArgumentException("Source preparation evidence outside workspace");Directory.CreateDirectory(output);
  var path=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativePrefixOwnership300Targets/repeat-0/native-prefix-ownership-inventory.json");var bytes=File.ReadAllBytes(path);
  var inventoryHash=Convert.ToHexString(SHA256.HashData(bytes));if(inventoryHash!="B560E4DA99FE9EE75F95A9CDD05EAF1B222E03839022ADC542260D09FBCB6736")throw new InvalidOperationException("Reached source inventory identity changed");
  using var document=JsonDocument.Parse(bytes);var variants=new SortedSet<(int Resource,uint Key,bool Divided)>();var created=new SortedSet<(int Slot,int Width,int Height,int Kind)>();var loads=0;
  foreach(var e in document.RootElement.GetProperty("events").EnumerateArray())
  {
   if(e.GetProperty("boundary").GetString()!="before")continue;var op=e.GetProperty("opcode").GetInt32();if(op is not (0x1f8 or 0x1f9 or 0x249))continue;
   var a=e.GetProperty("arguments").EnumerateArray().Select(v=>v.GetProperty("integer").GetInt32()).ToArray();
   if(op==0x1f8){created.Add((a[0],a[1],a[2],a[3]));continue;}
   variants.Add((a[0],a[2]<0?0u:0xff000000u|(unchecked((uint)a[2])&0xffffffu),op==0x249));loads++;
  }
  var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));var records=new List<object>();var images=new Dictionary<int,Sys4NativeImageRgba>();var unsupported=new List<object>();long pixels=0;
  foreach(var variant in variants)
  {
   try{
    if(!images.TryGetValue(variant.Resource,out var image)){image=Sys4NativeImageRgba.Decode(vfs.ResolveNumeric(variant.Resource).ReadAllBytes(),32);images.Add(variant.Resource,image);}
    var keyed=image.WithColorKey(variant.Key);pixels+=(long)image.Width*image.Height;
    records.Add(new{resource=variant.Resource,packedKey=variant.Key,divided=variant.Divided,width=image.Width,height=image.Height,payloadSha256=image.SourceSha256,pixelSha256=Convert.ToHexString(SHA256.HashData(image.Pixels)),keyedPixelSha256=Convert.ToHexString(SHA256.HashData(keyed))});
   }catch(NotSupportedException){var raw=vfs.ResolveNumeric(variant.Resource).ReadAllBytes();unsupported.Add(new{resource=variant.Resource,packedKey=variant.Key,divided=variant.Divided,payloadBytes=raw.Length,sha256=Convert.ToHexString(SHA256.HashData(raw))});}
  }
  // Observe the authored setter and every image load, rather than assume the
  // PE default or infer a division size from already-created legacy surfaces.
  TitleAssetResolver.WorkspaceRoot=root;
  var divisions=new List<object>();var loadHistory=new List<(int Resource,uint Key,bool Divided,int Edge)>();
  var session=new GameSession(vfs){InteractiveMessageWaits=true,TrackNativeInputBanks=true};
  session.PreparedPrologueVmObserver=vm=>{
   vm.BeforeInstruction+=item=>{
    var instruction=item.Instruction;
    if(instruction.Opcode==0x248){var value=MovieEntryReview.Integer(vm,instruction.Arguments[0]).Value;divisions.Add(new{offset=instruction.ByteOffset,value,precedingEdge=vm.RenderState.TiledSurfaceEdgeLength});}
    if(instruction.Opcode is not (0x1f9 or 0x249))return;
    var a=instruction.Arguments.Select(v=>MovieEntryReview.Integer(vm,v).Value??throw new InvalidOperationException("Unresolved witnessed image argument")).ToArray();
    loadHistory.Add((a[0],a[2]<0?0u:0xff000000u|(unchecked((uint)a[2])&0xffffffu),instruction.Opcode==0x249,vm.RenderState.TiledSurfaceEdgeLength));
   };
  };
  WorkspaceSaveService.LoadQuick(session,vfs);
  if(session.RecordedInputs.Count!=142371||session.Prologue!.Vm.RandomState!=2888055511||loadHistory.Count!=loads)throw new InvalidOperationException("Reached division replay boundary changed");
  var expectedLoads=document.RootElement.GetProperty("events").EnumerateArray().Where(e=>e.GetProperty("boundary").GetString()=="before"&&e.GetProperty("opcode").GetInt32() is 0x1f9 or 0x249).Select(e=>{var a=e.GetProperty("arguments").EnumerateArray().Select(v=>v.GetProperty("integer").GetInt32()).ToArray();return(a[0],a[2]<0?0u:0xff000000u|(unchecked((uint)a[2])&0xffffffu),e.GetProperty("opcode").GetInt32()==0x249);}).ToArray();
  if(!expectedLoads.SequenceEqual(loadHistory.Select(v=>(v.Resource,v.Key,v.Divided))))throw new InvalidOperationException("Reached image-load ordering differs from pinned inventory");
  var divisionRecipes=loadHistory.Where(v=>v.Divided).Distinct().OrderBy(v=>v.Resource).ThenBy(v=>v.Key).ThenBy(v=>v.Edge).Select(v=>{if(v.Edge<=0)throw new NotSupportedException("Nonpositive native division cannot be physically prepared");var image=images[v.Resource];return new{resource=v.Resource,packedKey=v.Key,edge=v.Edge,columns=(image.Width+v.Edge-1)/v.Edge,rows=(image.Height+v.Edge-1)/v.Edge};}).ToArray();
  var catalog=vfs.ReadAllBytes("SYS4INI.BIN");var settings=new SortedDictionary<string,int?>();foreach(var key in new[]{"ScreenX","ScreenY","set:EnableAntiFont","message:UseAntiFont","message:AntiFontLevel","set:UseProportionalFont","set:BlankExtentMode","display:TextureBit","display:PixelShader","set:TexWidth","set:TexHeight","display:VirtualFullScreen","display:VirtualFullScreenType","display:AspectMode","display:PresentInterval","set:OuterFrameMode"})settings.Add(key,Sys4IndexReader.ReadStartupInteger(catalog,key));
  var report=new{status=unsupported.Count==0?"PASS_PREPARATION_DATA_ONLY":"FAIL_COVERAGE",inventorySha256=inventoryHash,loads,variants=records.Count,images=images.Count,pixels,createdVariants=created.Count,created=created.Select(v=>new{slot=v.Slot,width=v.Width,height=v.Height,kind=v.Kind}),divisions,divisionRecipes,inputs=session.RecordedInputs.Count,rng=session.Prologue.Vm.RandomState,settings,catalogSha256=Convert.ToHexString(SHA256.HashData(catalog)),systemSha256=Convert.ToHexString(SHA256.HashData(vfs.ReadAllBytes("SYSTEM4.BIN"))),imageVariants=records,unsupported,scope="All witnessed144 image loads/created variant recipes, reached248 division setter and logical32-bit decode/keyed hashes from immutable effective VFS. Native physical padding/device profile/root configuration/fonts/clock/history/save/factory/video/gameplay remain separate. No original process/settings access, unknown media viewing or legacy state adoption. Absent catalog values are not configuration defaults."};
  var packet=JsonSerializer.SerializeToUtf8Bytes(report);File.WriteAllBytes(Path.Combine(output,"native-reached-source-preparation312.json"),packet);File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{report.status,report.loads,report.variants,report.images,report.pixels,report.createdVariants,unsupported=unsupported.Count,sha256=Convert.ToHexString(SHA256.HashData(packet))}));
  if(unsupported.Count!=0)throw new InvalidOperationException("Reached native image decode coverage incomplete; see numeric/hash evidence.");
 }
}
