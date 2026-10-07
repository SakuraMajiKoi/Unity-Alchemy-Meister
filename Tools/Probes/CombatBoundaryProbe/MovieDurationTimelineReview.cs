using System.Text.Json;
using System.Security.Cryptography;
using Kamidori.Runtime;
using Kamidori.Legacy;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class MovieDurationTimelineReview
{
    internal static List<Sys4Instruction> Scan(string root,byte[] bytes)
    {
        var arities=File.ReadLines(Path.Combine(root,"Tools","Artifacts","OpcodeCensus","opcode-ledger.csv")).Skip(1).Select(l=>l.Split(',')).ToDictionary(f=>Convert.ToUInt32(f[0].Trim('"')[2..],16),f=>int.Parse(f[3].Trim('"')));
        var header=Sys4Header.Parse(bytes);var end=header.Tables.Take(3).Min(t=>t.ByteOffset);var result=new List<Sys4Instruction>();
        for(var offset=Sys4Header.Size;offset<end;)
        {
            var start=offset;var op=BitConverter.ToUInt32(bytes,offset);offset+=4;var args=new List<Sys4Argument>();
            for(var i=0;i<arities[op];i++,offset+=8){var type=BitConverter.ToUInt32(bytes,offset);var raw=BitConverter.ToUInt32(bytes,offset+4);args.Add(new(type,raw));if(type==2||(op==0x64&&i==1))end=Math.Min(end,checked(Sys4Header.Size+(int)raw*4));}
            if(offset>end)throw new InvalidDataException("Numeric BTL instruction exceeds code extent");result.Add(new(start,op,"numeric-only",args));
        }
        return result;
    }
    internal static void Run(Sys4Vm vm,IReadOnlyVfs vfs,string output)
    {
        var root=TitleAssetResolver.WorkspaceRoot!;var bytes=vfs.ReadAllBytes("BTL.BIN");var instructions=Scan(root,bytes);
        var row=vm.TryGetLocalInteger(0x1000,out var r)?r:throw new InvalidOperationException("BTL row absent");
        var slot=vm.TryGetLocalInteger(11,out var s)?s:throw new InvalidOperationException("BTL movie slot absent");
        var durationBase=instructions.Single(i=>i.ByteOffset==0x10D48).Arguments[1].RawValue;
        var startBase=instructions.Single(i=>i.ByteOffset==0x10D78).Arguments[1].RawValue;
        var matrix=instructions.Single(i=>i.ByteOffset==0x10CF8);var matrixBase=matrix.Arguments[1].RawValue;var widthCell=matrix.Arguments[2].RawValue;
        var selected=instructions.Select((i,index)=>(i,index)).Where(x=>x.i.Arguments.Any(a=>(a.Type==9&&a.RawValue is >=0x1001 and <=0x1004)||(a.Type==3&&a.RawValue==startBase))||x.i.Opcode is 0xD0 or 0x23C or 0xD3 or 0xD4 or 0xD5 or 0xD6).ToArray();
        var rows=selected.SelectMany(x=>instructions.Skip(Math.Max(0,x.index-3)).Take(8)).DistinctBy(i=>i.ByteOffset).OrderBy(i=>i.ByteOffset);
        int Read(uint cell)=>vm.TryGetGlobalInteger(cell,out var value)?value:0;
        File.WriteAllText(Path.Combine(output,"movie-duration-timeline-review.json"),JsonSerializer.Serialize(new{scope="numeric-only:original-session-not-advanced",sha256=Convert.ToHexString(SHA256.HashData(bytes)),row,slot,durationBase,startBase,durationCell=unchecked(durationBase+(uint)row),startCell=unchecked(startBase+(uint)row),durationBefore=Read(unchecked(durationBase+(uint)row)),startBefore=Read(unchecked(startBase+(uint)row)),matrixBase,widthCell,width=Read(widthCell),scheduledStart=Read(unchecked(matrixBase+(uint)(6*Read(widthCell)+row))),clock=vm.TimerState.VirtualTimeMilliseconds,localTimeline=vm.TryGetLocalInteger(0x1002,out var time)?time:0,rng=vm.RandomState,draws=vm.RandomModuloCount,contexts=rows.Select(i=>new{offset=$"0x{i.ByteOffset:X}",opcode=$"0x{i.Opcode:X}",args=i.Arguments.Select(a=>new{a.Type,a.RawValue})})},new JsonSerializerOptions{WriteIndented=true}));
        MovieDurationWritebackTests.Run(vm,header:Sys4Header.Parse(bytes),instructions,output);
    }
}
