using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Legacy;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Numeric-only diagnostic. Does not adopt legacy elapsed time as native state.
internal static class NativeRecordMatrixReview
{
    private static bool Relevant(uint op) => op is 0x1F6 or 0x1F7 or 0x214 or 0x215 or 0x21D or 0x1F9 or 0x1FA or 0x1FB or 0x1FD or
        0x1FE or 0x1FF or 0x200 or 0x217 or 0x219 or 0x21B or 0x21E or 0x21F or
        0x202 or 0x203 or 0x220 or 0x230 or 0x231 or 0x232 or 0x233 or 0x234 or 0x235 or 0x239;
    internal static void Run(IReadOnlyVfs vfs,string output)
    {
        var files=new List<object>();
        var catalogFiles=new List<object>();
        foreach(var name in new[]{"SYSTEM4.BIN","CHECKCONFIG.BIN","SELFONT.BIN"})
        {
            var bytes=vfs.ReadAllBytes(name);var candidates=new[]{Path.Combine("Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1",name),Path.Combine("Doc/Readable_BIN_Files/ENG_Patched/patch",name)};
            var readable=candidates.FirstOrDefault(p=>File.Exists(p)&&File.ReadAllBytes(p).AsSpan().SequenceEqual(bytes));
            if(readable==null)throw new InvalidOperationException("Effective/readable catalog-site revision mismatch");
            catalogFiles.Add(new{name,sha256=Convert.ToHexString(SHA256.HashData(bytes)),readableSource=readable,
                sites=MovieDurationTimelineReview.Scan(TitleAssetResolver.WorkspaceRoot!,bytes).Where(i=>i.Opcode is 0x2dc or 0x2dd or 0x2de or 0x2db or 0x1a5)
                    .Select(i=>new{offset=i.ByteOffset,opcode=i.Opcode,arguments=i.Arguments.Select(a=>new{type=a.Type,raw=a.RawValue}).ToArray()}).ToArray()});
        }
        foreach(var name in new[]{"BTL.BIN","FIELD.BIN"})
        {
            var bytes=vfs.ReadAllBytes(name);
            var readable=Path.Combine("Doc/Readable_BIN_Files/ENG_Patched",name=="FIELD.BIN"?"patch/FIELD.BIN":name);
            var readableBytes=File.ReadAllBytes(readable);
            if(!bytes.AsSpan().SequenceEqual(readableBytes))throw new InvalidOperationException("Effective/readable font-site revision mismatch");
            files.Add(new{name,sha256=Convert.ToHexString(SHA256.HashData(bytes)),readableSource=readable,
                fontSites=Sys4ScriptParser.Parse(bytes).Instructions.Where(i=>i.Opcode is 0x75 or 0x76 or 0x77 or 0x78 or 0x2bd or 0x2db)
                    .Select(i=>new{offset=i.ByteOffset,opcode=i.Opcode,arguments=i.Arguments.Select(a=>new{type=a.Type,raw=a.RawValue}).ToArray()}).ToArray(),
                sites=Sys4ScriptParser.Parse(bytes).Instructions.Where(i=>Relevant(i.Opcode))
                    .Select(i=>new{offset=i.ByteOffset,opcode=i.Opcode,
                        arguments=i.Arguments.Select(a=>new{type=a.Type,raw=a.RawValue}).ToArray()}).ToArray()});
        }
        var reached=new List<object>();var counts=new SortedDictionary<uint,int>();
        var session=new GameSession(vfs){InteractiveMessageWaits=true,TrackNativeInputBanks=true};
        session.PreparedPrologueVmObserver=vm=>vm.BeforeInstruction+=item=>{
            var i=item.Instruction;if(!Relevant(i.Opcode))return;
            counts[i.Opcode]=counts.GetValueOrDefault(i.Opcode)+1;
            reached.Add(new{offset=i.ByteOffset,opcode=i.Opcode,item.ExecutedInstructionCount,
                legacyClock=vm.TimerState.VirtualTimeMilliseconds,
                arguments=i.Arguments.Select(a=>new{type=a.Type,raw=a.RawValue,
                    integer=MovieEntryReview.Integer(vm,a).Value,
                    floatWord=a.Type==1?unchecked((int)a.RawValue):a.Type==4?
                        BitConverter.SingleToInt32Bits(vm.TryGetGlobalFloat(a.RawValue,out var g)?g:0f):a.Type==10?
                        BitConverter.SingleToInt32Bits(vm.TryGetLocalFloat(a.RawValue,out var l)?l:0f):(int?)null}).ToArray()});
        };
        WorkspaceSaveService.LoadQuick(session,vfs);
        var vm=session.Prologue!.Vm;
        var live=vm.RenderState.Layers.Select(r=>new{
            id=r.LayerId,r.TextureId,r.NativeFlags,r.NativeField34,
            r.NativeField38,r.NativeField48,r.NativeField4C,r.NativeField5C,
            anchor=vm.SceneEntityState.TryGet(r.LayerId,out var entity)?entity.Primary:default,
            secondary=entity.Secondary,
            scale=vm.SceneEntityState.TryGetPresentation1FD(r.LayerId,out var s)?s.NativeVectorAt6C:default,
            translation=vm.SceneEntityState.TryGetPresentation1FF(r.LayerId,out var t)?t.NativeVectorAt16C:default,
            hasFinite=vm.SceneEntityState.TryGetTransform(r.LayerId,out var f)&&f.NativeFlag2
        }).ToArray();
        File.WriteAllText(Path.Combine(output,"native-record-matrix-review.json"),JsonSerializer.Serialize(new{
            status="OBSERVATION_ONLY",inputs=session.RecordedInputs.Count,rng=vm.RandomState,
            files,catalogFiles,counts,reached,live,
            scope="Effective numeric BTL/FIELD sites and saved-prefix legacy observation only; no native matrix/clock reconstruction, resource decoding, presentation or FPS acceptance"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
