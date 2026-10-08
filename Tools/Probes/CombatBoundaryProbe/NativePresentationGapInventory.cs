using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Legacy;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Supplemental numeric history only; unknown original strings/media stay internal.
internal static class NativePresentationGapInventory
{
 private static bool Extra(uint op)=>op is 0x20a or 0x21b or 0x21c or 0x221 or 0x223 or 0x228 or 0x23c or 0x23d or 0x242 or 0x243 or 0x246 or 0x248 or 0x24b or 0x24c or 0x24e or 0x251 or 0x258 or 0x259 or 0x2d8 or 0xd0 or 0xd3 or 0xd4 or 0xd5 or 0xd6 or 0xc8;
 internal static void Run(string workspace,string destination)
 {
  var root=Path.GetFullPath(workspace);var output=Path.GetFullPath(destination);if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)||Directory.Exists(output))throw new ArgumentException("Fresh workspace gap evidence required");Directory.CreateDirectory(output);
  var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));TitleAssetResolver.WorkspaceRoot=root;
  var bytes=File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativePrefixOwnership300Targets/repeat-0/native-prefix-ownership-inventory.json"));if(Convert.ToHexString(SHA256.HashData(bytes))!="B560E4DA99FE9EE75F95A9CDD05EAF1B222E03839022ADC542260D09FBCB6736")throw new InvalidOperationException("Pinned inventory changed");
  using var inventory=JsonDocument.Parse(bytes);var boundaries=inventory.RootElement.GetProperty("events").EnumerateArray().Where(e=>e.GetProperty("boundary").GetString()=="before").ToArray();var ops=boundaries.Select(e=>e.GetProperty("opcode").GetUInt32()).ToHashSet();
  var events=new List<object>();var counts=new SortedDictionary<uint,int>();var anchor=0;var checks=0;var scripts=new SortedSet<string>();
  var nameField=typeof(Sys4Vm).GetField("_activeScriptName",BindingFlags.Instance|BindingFlags.NonPublic)!;
  var roots=new Dictionary<string,byte[]>{{"GAMESTART.BIN",vfs.ReadAllBytes("GAMESTART.BIN")},{"SYSTEM4.BIN",vfs.ReadAllBytes("SYSTEM4.BIN")}};
  bool Exact(byte[] data,Sys4Instruction i){if(i.ByteOffset<60||i.ByteOffset+4+8*i.ArgumentCount>data.Length||Sys4Header.ReadU32(data,i.ByteOffset)!=i.Opcode)return false;for(var n=0;n<i.ArgumentCount;n++)if(Sys4Header.ReadU32(data,i.ByteOffset+4+n*8)!=i.Arguments[n].Type||Sys4Header.ReadU32(data,i.ByteOffset+8+n*8)!=i.Arguments[n].RawValue)return false;return true;}
  var session=new GameSession(vfs){InteractiveMessageWaits=true,TrackNativeInputBanks=true};
  session.PreparedPrologueVmObserver=vm=>vm.BeforeInstruction+=item=>{
   var i=item.Instruction;if(ops.Contains(i.Opcode)){var e=boundaries[anchor++];checks++;if(e.GetProperty("opcode").GetUInt32()!=i.Opcode||e.GetProperty("offset").GetInt32()!=i.ByteOffset||e.GetProperty("ExecutedInstructionCount").GetInt64()!=item.ExecutedInstructionCount)throw new InvalidOperationException("Supplement chronology differs from pinned300");}
   if(!Extra(i.Opcode))return;
   var script=(string)nameField.GetValue(vm)!;if(script=="root")script=roots.Where(p=>Exact(p.Value,i)).Select(p=>p.Key).Single();
   scripts.Add(script);counts[i.Opcode]=counts.GetValueOrDefault(i.Opcode)+1;
   events.Add(new{anchor,script,opcode=i.Opcode,offset=i.ByteOffset,item.ExecutedInstructionCount,inputBoundaryObservationOnly=session.RecordedInputs.Count,legacyClockObservationOnly=vm.TimerState.VirtualTimeMilliseconds,
    arguments=i.Arguments.Select(a=>new{type=a.Type,raw=a.RawValue,integer=MovieEntryReview.Integer(vm,a).Value,floatWord=a.Type==1?unchecked((int)a.RawValue):a.Type==4?BitConverter.SingleToInt32Bits(vm.TryGetGlobalFloat(a.RawValue,out var g)?g:0f):a.Type==10?BitConverter.SingleToInt32Bits(vm.TryGetLocalFloat(a.RawValue,out var l)?l:0f):(int?)null}).ToArray()});
  };
  WorkspaceSaveService.LoadQuick(session,vfs);if(anchor!=boundaries.Length||session.RecordedInputs.Count!=142371||session.Prologue!.Vm.RandomState!=2888055511)throw new InvalidOperationException("Supplement saved boundary changed");
  var files=scripts.Select(name=>new{script=name,sha256=Convert.ToHexString(SHA256.HashData(vfs.ReadAllBytes(name)))}).ToArray();
  File.WriteAllText(Path.Combine(output,"native-presentation-gaps330.json"),JsonSerializer.Serialize(new{status="PASS_SUPPLEMENTAL_NUMERIC_INVENTORY_ONLY",checks,anchors=anchor,inputs=session.RecordedInputs.Count,rng=session.Prologue!.Vm.RandomState,counts,eventCount=events.Count,files,events,scope="Numeric supplemental queue/view/wait/device/control observations absent from300. Legacy clock/input positions are observations, not native timestamp import or manager execution. Effective byte provenance and saved boundary preserved; no unknown text/media output, original execution, installed preference/save access, production factory/video/gameplay acceptance."}));
 }
}
