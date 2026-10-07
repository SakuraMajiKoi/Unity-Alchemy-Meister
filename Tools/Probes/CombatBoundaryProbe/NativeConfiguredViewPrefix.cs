using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Vfs;
using Kamidori.Scripting;

internal static class NativeConfiguredViewPrefix
{
    internal static void Run(IReadOnlyVfs vfs,string output)
    {
        var observed=new List<object>();
        var session=new GameSession(vfs){InteractiveMessageWaits=true,TrackNativeInputBanks=true};
        session.PreparedPrologueVmObserver=vm=>{
            vm.BeforeInstruction+=item=>{
                if(item.Instruction.Opcode is not (0x229 or 0x22A or 0x22C or 0x22D or 0x22F))return;
                observed.Add(new{boundary="before",offset=item.Instruction.ByteOffset,opcode=item.Instruction.Opcode,
                    clock=vm.TimerState.VirtualTimeMilliseconds,item.ExecutedInstructionCount,
                    arguments=item.Instruction.Arguments.Select(a=>new{type=a.Type,raw=a.RawValue,numeric=MovieEntryReview.Integer(vm,a).Value}).ToArray()});
            };
            vm.AfterInstruction+=item=>{
                if(item.Instruction.Opcode is not (0x229 or 0x22A or 0x22C or 0x22D or 0x22F))return;
                var f=vm.FieldRenderState;
                observed.Add(new{boundary="after",offset=item.Instruction.ByteOffset,opcode=item.Instruction.Opcode,
                    clock=vm.TimerState.VirtualTimeMilliseconds,item.ExecutedInstructionCount,
                    range=new{first=f.ViewFirst,count=f.ViewSecond},
                    pivot=new{f.ViewXRaw,f.ViewYRaw,f.ViewZRaw},scale=new{f.NormalizedXRaw,f.NormalizedYRaw,f.NormalizedZRaw},
                    translation=new{f.DirectXRaw,f.DirectYRaw,f.DirectZRaw}});
            };
        };
        WorkspaceSaveService.LoadQuick(session,vfs);
        var vm=session.Prologue!.Vm;var field=vm.FieldRenderState;
        var recovered=vm.RecoverStaticNativeViewPrefix(new Sys4NativeGraphicsWaitState(vm.TransitionState));
        File.WriteAllText(Path.Combine(output,"native-configured-view-prefix.json"),JsonSerializer.Serialize(new{
            status="OBSERVATION_ONLY",inputs=session.RecordedInputs.Count,
            range=new{first=field.ViewFirst,count=field.ViewSecond},pivot=new{field.ViewXRaw,field.ViewYRaw,field.ViewZRaw},
            counts=new{field.ViewResetCount,field.ViewSetupCount,field.NormalizedVectorWriteCount,field.DirectVectorWriteCount,field.TimedNormalizedVectorWriteCount,field.TimedDirectVectorWriteCount},
            normalized=new{field.NormalizedXRaw,field.NormalizedYRaw,field.NormalizedZRaw},
            direct=new{field.DirectXRaw,field.DirectYRaw,field.DirectZRaw},
            timing=new{field.LastNormalizedDelayMilliseconds,field.LastNormalizedDurationMilliseconds,field.LastDirectDelayMilliseconds,field.LastDirectDurationMilliseconds},
            rng=vm.RandomState,observed,
            staticNativeRecord=new{first=recovered.First428,count=recovered.Count42C,
                words=Enumerable.Range(0,185).Select(n=>recovered.RecordWord(4*n)).ToArray()},
            scope="Read-only numeric reached prefix commands and legacy view fields; observer disables integer acceleration during setup only; not native raw-record/current B5D0/prefix equivalence"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
