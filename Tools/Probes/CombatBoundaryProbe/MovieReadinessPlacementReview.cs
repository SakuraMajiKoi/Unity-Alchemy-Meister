using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal sealed class MovieReadinessPlacementReview
{
    private readonly Sys4Vm vm;
    private readonly IReadOnlyVfs vfs;
    private readonly string root;
    private readonly int row;
    private readonly uint tableBase,cell;
    private readonly List<object> observations=new();
    private int previous;
    internal MovieReadinessPlacementReview(Sys4Vm vm,IReadOnlyVfs vfs,Sys4VmTrace initial)
    {
        this.vm=vm;this.vfs=vfs;root=TitleAssetResolver.WorkspaceRoot!;
        using var origin=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"Tools","Artifacts","CombatC2h3","Verified","Regression","TraceFinal","movie-duration-writeback.json")));
        row=origin.RootElement.GetProperty("origin").GetProperty("row").GetInt32();
        var btl=MovieDurationTimelineReview.Scan(root,vfs.ReadAllBytes("BTL.BIN"));
        tableBase=btl.Single(i=>i.ByteOffset==0x10CDC).Arguments[1].RawValue;
        cell=unchecked(tableBase+(uint)row);
        vm.TryGetGlobalInteger(cell,out previous);
        observations.Add(new{phase="accepted-forecast-before-Engage",script=initial.ActiveScriptName,offset=$"0x{initial.StopByteOffset:X}",value=previous,clock=vm.TimerState.VirtualTimeMilliseconds,vm.RandomState,vm.RandomModuloCount});
    }
    internal void Observe(string script,Sys4VmInstructionEvent item)
    {
        vm.TryGetGlobalInteger(cell,out var value);if(value==previous)return;
        vm.TryGetLocalInteger(0,out var selector);vm.TryGetLocalInteger(1,out var selectedRow);
        observations.Add(new{phase="actual-writer",script,offset=$"0x{item.Instruction.ByteOffset:X}",opcode=$"0x{item.Instruction.Opcode:X}",before=previous,value,selector,selectedRow,clock=vm.TimerState.VirtualTimeMilliseconds,vm.RandomState,vm.RandomModuloCount,args=item.Instruction.Arguments.Select(a=>new{a.Type,a.RawValue})});
        previous=value;
    }
    internal void Finish(string output)
    {
        var candidates=new List<object>();var startupEntries=new List<object>();var literalCatalog=new List<object>();var checkedScripts=0;
        foreach(var line in File.ReadLines(Path.Combine(root,"Tools","Artifacts","OpcodeCensus","Corpus","effective-sys4-scripts.csv")).Skip(1))
        {
            var fields=line.Split(',').Select(s=>s.Trim('"')).ToArray();
            var bytes=File.ReadAllBytes(Path.Combine(root,fields[1]));
            var hash=Convert.ToHexString(SHA256.HashData(bytes));
            if(!hash.Equals(fields[3],StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Effective corpus source changed: "+fields[0]);
            checkedScripts++;
            var instructions=MovieDurationTimelineReview.Scan(root,bytes);
            for(var n=0;n+1<instructions.Count;n++)
            {
                var pointer=instructions[n];var write=instructions[n+1];
                if(pointer.Opcode==0x61&&pointer.Arguments[1].RawValue==tableBase&&write.Opcode==0x55&&
                    pointer.Arguments[0].Type==write.Arguments[0].Type&&pointer.Arguments[0].RawValue==write.Arguments[0].RawValue&&write.Arguments[1].Type==0)
                    literalCatalog.Add(new{script=fields[0],sha256=hash,pointer=$"0x{pointer.ByteOffset:X}",writer=$"0x{write.ByteOffset:X}",resource=write.Arguments[1].RawValue});
            }
            foreach(var instruction in instructions.Where(i=>i.Opcode==0x20F))
                startupEntries.Add(new{script=fields[0],sha256=hash,offset=$"0x{instruction.ByteOffset:X}",args=instruction.Arguments.Select(a=>new{a.Type,a.RawValue})});
            foreach(var selected in instructions.Select((i,n)=>(i,n)).Where(x=>x.i.Arguments.Any(a=>a.RawValue==tableBase||a.RawValue==cell)))
                candidates.Add(new{script=fields[0],sha256=hash,offset=$"0x{selected.i.ByteOffset:X}",context=instructions.Skip(Math.Max(0,selected.n-3)).Take(7).Select(i=>new{offset=$"0x{i.ByteOffset:X}",opcode=$"0x{i.Opcode:X}",args=i.Arguments.Select(a=>new{a.Type,a.RawValue})})});
        }
        vm.TryGetLocalInteger(0x1000,out var actualRow);vm.TryGetGlobalInteger(cell,out var final);
        if(actualRow!=row)throw new InvalidOperationException("Verified movie row changed");
        File.WriteAllText(Path.Combine(output,"movie-readiness-placement.json"),JsonSerializer.Serialize(new{status="PASS",scope="numeric-only:observer:no-VM-mutation:no-content-decode",checkedScripts,row,tableBase=$"0x{tableBase:X}",cell=$"0x{cell:X}",final,observations,candidates,startupEntries,literalCatalog,catalogScope="literal-candidates:not-evaluated-branches:not-general-completeness"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
