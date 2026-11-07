using System.Text.Json;
using Kamidori.Scripting;

internal static class NativePointer715Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);int checks=0,stringCases=0,integerCases=0;
        void Check(bool yes,string id){if(!yes)throw new InvalidDataException("NativePointer715: "+id);checks++;}
        Sys4Script Make(List<(uint Opcode,Sys4Argument[] Args)> rows)
        {
            byte[] h=new byte[60];"SYS4433"u8.CopyTo(h);h[0x20]=0x1c;
            var code=new List<Sys4Instruction>();int at=60;
            foreach(var row in rows){code.Add(new(at,row.Opcode,"owned-pointer715",row.Args));at+=4+row.Args.Length*8;}
            code.Add(new(at,2,"owned-return715",Array.Empty<Sys4Argument>()));
            return new Sys4Script(Sys4Header.Parse(h),code,at+4,dataStrings:new Dictionary<uint,string>{{0,"owned-local"},{1,"owned-mutated"},{2,"owned-through"}});
        }
        Sys4Argument A(uint type,uint value)=>new(type,value);
        foreach(uint source in new uint[]{5,11,8,14})foreach(uint destination in new uint[]{8,14})
        {
            uint original=source is 5 or 8?5u:11u,index=original==5?3u:7u;
            var rows=new List<(uint,Sys4Argument[])>{(0x192,new[]{A(11,7),A(2,0)})};
            if(source==8)rows.Add((0x63,new[]{A(8,2),A(5,3)}));
            if(source==14)rows.Add((0x63,new[]{A(14,2),A(11,7)}));
            // Previously bound destination must be replaced, not retained.
            rows.Add((0x61,new[]{A(destination,1),A(5,4),A(0,0)}));
            rows.Add((0x63,new[]{A(destination,1),A(source,source is 8 or 14?2u:index)}));
            rows.Add((0x192,new[]{A(original,index),A(2,1)}));
            rows.Add((0x192,new[]{A(5,9),A(destination,1)}));
            rows.Add((0x192,new[]{A(destination,1),A(2,2)}));
            var vm=new Sys4Vm{UseNativeIntegerKernel=false};vm.SetGlobalString(3,"owned-global");vm.SetGlobalString(4,"owned-other");
            vm.StartRootScript(Make(rows),"OWNED-STRING715.BIN");var trace=vm.StepFrame(rows.Count);
            Check(trace.StopReason!=Sys4VmStopReason.InvalidOperand,"native ordinary string source/destination supported");
            Check(vm.TryGetGlobalString(9,out string observed)&&observed=="owned-mutated","copy preserves reference after source mutation");
            bool same=original==5?vm.TryGetGlobalString(index,out string value)&&value=="owned-through":vm.TryGetLocalString(index,out string local)&&local=="owned-through";
            Check(same,"write through copied pointer reaches original owner");
            Check(vm.TryGetGlobalString(4,out string untouched)&&untouched=="owned-other","old destination target remains untouched");stringCases++;
        }
        foreach(uint source in new uint[]{3,9,6,12})foreach(uint destination in new uint[]{6,12})
        {
            uint original=source is 3 or 6?3u:9u,index=original==3?3u:7u;
            var rows=new List<(uint,Sys4Argument[])>{(0x55,new[]{A(9,7),A(0,222)})};
            if(source==6)rows.Add((0x63,new[]{A(6,2),A(3,3)}));
            if(source==12)rows.Add((0x63,new[]{A(12,2),A(9,7)}));
            rows.Add((0x63,new[]{A(destination,1),A(source,source is 6 or 12?2u:index)}));
            rows.Add((0x55,new[]{A(original,index),A(0,333)}));
            rows.Add((0x55,new[]{A(3,9),A(destination,1)}));
            rows.Add((0x55,new[]{A(destination,1),A(0,444)}));
            var vm=new Sys4Vm{UseNativeIntegerKernel=false};vm.SetGlobalInteger(3,111);vm.SetGlobalInteger(4,999);
            vm.StartRootScript(Make(rows),"OWNED-INTEGER715.BIN");var trace=vm.StepFrame(rows.Count);
            Check(trace.StopReason!=Sys4VmStopReason.InvalidOperand,"existing ordinary integer pointer sources/destinations");
            Check(vm.TryGetGlobalInteger(9,out int observed)&&observed==333,"integer copy preserves source address");
            bool same=original==3?vm.TryGetGlobalInteger(index,out int value)&&value==444:vm.TryGetLocalInteger(index,out int local)&&local==444;
            Check(same,"integer write through pointer remains supported");
            Check(vm.TryGetGlobalInteger(4,out int untouched)&&untouched==999,"unrelated integer remains unchanged");integerCases++;
        }
        foreach(uint source in new uint[]{3,5})
        {
            var vm=new Sys4Vm{UseNativeIntegerKernel=false};vm.SetGlobalInteger(3,715);vm.SetGlobalString(3,"owned-marker");
            vm.StartRootScript(Make(new(){(0x63,new[]{A(source==3?6u:8u,1),A(source,3)})}),"OWNED-PROGRESS715.BIN");
            var trace=vm.StepFrame(1);
            Check(trace.StopReason!=Sys4VmStopReason.InvalidOperand&&vm.EntryControlState.Progress==5,"native unconditional opcode063 progress5 for integer and string sources");
        }
        foreach(var args in new[]{new[]{A(8,1)},new[]{A(8,1),A(0,0)},new[]{A(8,1),A(8,77)},new[]{A(14,1),A(14,77)},new[]{A(6,1),A(5,3)},new[]{A(8,1),A(3,3)}})
        {
            var vm=new Sys4Vm{UseNativeIntegerKernel=false};vm.SetGlobalInteger(0,715);vm.SetGlobalString(0,"owned-sentinel");
            vm.StartRootScript(Make(new(){(0x63,args)}),"OWNED-REFUSAL715.BIN");var trace=vm.StepFrame(1);
            Check(trace.StopReason==Sys4VmStopReason.InvalidOperand,"managed unsupported/unknown/mixed-kind boundary refuses");
            Check(vm.TryGetGlobalInteger(0,out int iv)&&iv==715&&vm.TryGetGlobalString(0,out string sv)&&sv=="owned-sentinel","refusal preserves unrelated cell0");
        }
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,stringCases,integerCases,scope="Owned same-frame ordinary0x63 integer/string address-copy and alias/rebind contracts. Unsupported dynamic vectors, mixed-kind reinterpretation, cross-context owner identity and native pointer-shadow persistence not proved."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS native-pointer715: {checks} checks; stringCases={stringCases}; integerCases={integerCases}.");
    }
}
