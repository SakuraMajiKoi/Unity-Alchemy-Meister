using Kamidori.Scripting;

internal static class IntegerCellTests
{
    internal static void Run(Sys4Header header,string output)
    {
        var cells = new Sys4IntegerCells();
        var oracle = new Dictionary<uint, int>();
        var random = new Random(317);
        var keys = new uint[] { 0, 63, 64, 1023, 1024, 0xFFFFFF, 0x1000000, 0x80000000, uint.MaxValue };
        var checks = 0;
        void Check(bool condition)
        {
            checks++;
            if (!condition) throw new InvalidOperationException("Integer cell presence/value/order differs from dictionary.");
        }
        foreach (var key in keys)
        {
            Check(!cells.TryGetValue(key, out var absent) && absent == 0);
            cells[key] = oracle[key] = 0;
            Check(cells.TryGetValue(key, out var present) && present == 0);
            Check(cells.ValueOrZero(key)==0);
        }
        for (var n = 0; n < 20000; n++)
        {
            var key = n % 3 == 0 ? unchecked((uint)random.NextInt64(0, 1L << 32)) : (uint)random.Next(1 << 20);
            var value = random.Next(int.MinValue, int.MaxValue);
            cells[key] = oracle[key] = value;
            cells[key] = oracle[key] = unchecked(value + 1);
            Check(cells.TryGetValue(key, out var actual) && actual == oracle[key]);
            Check(cells.ValueOrZero(key)==oracle[key]);
        }
        Check(cells.Count == oracle.Count && cells.SequenceEqual(oracle));
        foreach(var first in keys)
        foreach(var count in new[]{0,1,8,32})
        foreach(var value in new[]{0,-1,int.MinValue,int.MaxValue})
        {
            cells.FillRange(first,count,value);
            for(var index=0;index<count;index++)oracle[unchecked(first+(uint)index)]=value;
            Check(cells.Count==oracle.Count&&cells.SequenceEqual(oracle));
        }
        for(var iteration=0;iteration<256;iteration++)
        {
            var first=(uint)random.Next(1<<20);var count=random.Next(1024);var value=random.Next();
            cells.FillRange(first,count,value);
            for(var index=0;index<count;index++)oracle[first+(uint)index]=value;
            Check(cells.Count==oracle.Count&&cells.SequenceEqual(oracle));
        }
        cells[0]=oracle[0]=0;
        var snapshot = new Dictionary<uint, int>(cells);
        cells[0] = 17;
        Check(snapshot[0] == 0 && cells[0] == 17);
        var pointers=new Sys4IntegerPointers();
        foreach(var key in keys)
        {
            Check(!pointers.TryGetValue(key,out _));
            var address=new Sys4IntegerAddress((key&1)!=0,unchecked(key+1));
            pointers[key]=address;
            Check(pointers.TryGetValue(key,out var found)&&found.IsGlobal==address.IsGlobal&&found.Index==address.Index);
        }
        // A non-power-of-two small allocation must never grow beyond the
        // dense range and shadow an already populated sparse pointer.
        var growingPointers=new Sys4IntegerPointers();
        growingPointers[5000]=new Sys4IntegerAddress(true,71);
        growingPointers[3000]=new Sys4IntegerAddress(false,72);
        growingPointers[3200]=new Sys4IntegerAddress(false,73);
        Check(growingPointers.TryGetValue(5000,out var sparsePointer)&&sparsePointer.IsGlobal&&sparsePointer.Index==71);
        growingPointers[5000]=new Sys4IntegerAddress(false,74);
        Check(growingPointers.TryGetValue(5000,out sparsePointer)&&!sparsePointer.IsGlobal&&sparsePointer.Index==74);
        foreach(var global in new[]{false,true})
        foreach(var watch in new[]{false,true})
        foreach(var first in new[]{0u,63u,0xFFFFFFu,uint.MaxValue-3})
        foreach(var count in new[]{-1,0,1,8})
        foreach(var opcode in new[]{0x6Cu,0x2D8u})
        {
            var vm=new Sys4Vm();
            var destination=new Sys4Argument(global?3u:9u,first);
            var value=new Sys4Argument(0,unchecked((uint)-37));
            var length=new Sys4Argument(0,unchecked((uint)count));
            if(global&&watch)vm.GlobalIntegerWriteProbeIndex=unchecked(first+3);
            var operands=opcode==0x6C?new[]{destination,length}:new[]{destination,value,length};
            var end=Sys4Header.Size+4+operands.Length*8;
            var script=new Sys4Script(header,new[]{new Sys4Instruction(Sys4Header.Size,opcode,"fill-test",operands),
                new Sys4Instruction(end,2,"return",Array.Empty<Sys4Argument>())},end+4);
            Check(vm.Run(script).StopReason==Sys4VmStopReason.Completed);
            for(var index=0;index<Math.Max(0,count);index++)
            {
                var key=unchecked(first+(uint)index);
                int actual;
                Check((global?vm.TryGetGlobalInteger(key,out actual):vm.TryGetLocalInteger(key,out actual))&&
                    actual==(opcode==0x6C?0:-37));
            }
            if(global&&watch)
                Check(vm.GlobalIntegerWriteProbeValues.SequenceEqual(count>3?new[]{opcode==0x6C?0:-37}:Array.Empty<int>()));
        }
        File.WriteAllText(Path.Combine(output, "integer-cells.txt"), $"PASS: {checks} dictionary comparisons, stored zero, page/high-address boundaries, insertion order, immutable snapshot.");
    }
}
