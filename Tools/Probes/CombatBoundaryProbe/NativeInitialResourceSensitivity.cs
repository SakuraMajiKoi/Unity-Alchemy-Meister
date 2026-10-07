using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Legacy;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Reconstructed-VM sensitivity audit only. These substituted hints are not
// asserted native initial values and never installed in production.
internal static class NativeInitialResourceSensitivity
{
    internal static void Run(string workspace,string destination)
    {
        var root=Path.GetFullPath(workspace);var output=Path.GetFullPath(destination);
        if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)||Directory.Exists(output))throw new ArgumentException("Fresh workspace sensitivity evidence required");Directory.CreateDirectory(output);TitleAssetResolver.WorkspaceRoot=root;
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var write=typeof(Sys4Vm).GetMethod("TryWrite",BindingFlags.Instance|BindingFlags.NonPublic)!;
        string Digest(object value)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value)));
        var reports=new List<object>();var identities=new List<(string Writes,string State,uint Rng,int Inputs)>();
        foreach(int? hint in new int?[]{null,0,-1,int.MinValue,int.MaxValue,42})
        {
            var known=new HashSet<int>();var unknowns=new List<int>();var writes=new List<object>();Sys4Argument? pending=null;
            var session=new GameSession(vfs){InteractiveMessageWaits=true,TrackNativeInputBanks=true};
            session.PreparedPrologueVmObserver=vm=>{
                vm.BeforeInstruction+=item=>{
                    var i=item.Instruction;
                    if(i.Opcode==0x216){var slot=MovieEntryReview.Integer(vm,i.Arguments[1]).Value??throw new InvalidOperationException("Unresolved resource query slot");if(!known.Contains(slot)){unknowns.Add(slot);if(hint.HasValue)pending=i.Arguments[0];}}
                    if(i.Opcode is not (0x1f8 or 0x1f9 or 0x1fa or 0x207 or 0x20b or 0x249))return;
                    var values=i.Arguments.Select(a=>MovieEntryReview.Integer(vm,a).Value??throw new InvalidOperationException("Unresolved source recipe")).ToArray();
                    writes.Add(new{opcode=i.Opcode,offset=i.ByteOffset,arguments=values});
                    if(i.Opcode is 0x1f8 or 0x1fa)known.Add(values[0]);else if(i.Opcode is 0x1f9 or 0x249)known.Add(values[1]);
                };
                vm.AfterInstruction+=item=>{
                    if(item.Instruction.Opcode!=0x216||pending==null)return;
                    var args=new object?[]{pending,hint!.Value,null};pending=null;
                    if(!(bool)write.Invoke(vm,args)!||args[2]!=null)throw new InvalidOperationException("Sensitivity destination write failed");
                };
            };
            WorkspaceSaveService.LoadQuick(session,vfs);var vm=session.Prologue!.Vm;var globals=vm.CaptureGlobalDataSnapshot();
            var sourceHash=Digest(writes);var stateHash=Digest(new{integers=globals.Integers.OrderBy(v=>v.Key),floats=globals.Floats.OrderBy(v=>v.Key),strings=globals.Strings.OrderBy(v=>v.Key),sources=vm.RenderState.Textures.OrderBy(v=>v.Id).Select(v=>new{v.Id,v.Width,v.Height,v.Kind,v.SourceId,v.ColorKey,v.LoadMode}),font=new{vm.TextState.FontSize,vm.TextState.FontWeight,vm.TextState.NativeField55C,vm.TextState.NativeField313D0,faceHash=Digest(vm.TextState.FontFace)}});
            identities.Add((sourceHash,stateHash,vm.RandomState,session.RecordedInputs.Count));
            reports.Add(new{hint,writes=writes.Count,unknownQueries=unknowns,sourceHash,stateHash,rng=vm.RandomState,inputs=session.RecordedInputs.Count});
        }
        var invariant=identities.All(v=>v==identities[0]);
        File.WriteAllText(Path.Combine(output,"native-initial-resource-sensitivity316.json"),JsonSerializer.Serialize(new{status=invariant?"PASS_SELECTED_HINT_SENSITIVITY":"FAIL_SELECTED_HINT_SENSITIVITY",profiles=reports,invariant,scope="Six reconstructed saved-prefix replay profiles, baseline and substituted hints0/-1/MIN/MAX/42 at only ten initially unowned216 resource queries. Compare reached source writes and final globals/source/font/RNG/input hashes internally. Selected hints are not native values, do not prove all arbitrary hints/branches, and are never installed in production. No complete native bootstrap/factory/save/video/gameplay acceptance."}));
        if(!invariant)throw new InvalidOperationException("Initial resource hint affects observed prefix; numeric/hash-only evidence retained");
    }
}
