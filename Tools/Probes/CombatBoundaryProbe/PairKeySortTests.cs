using Kamidori.Scripting;

internal static class PairKeySortTests
{
    internal static void Run(Sys4Header header,string outputDirectory)
    {
        var random=new Random(129);var assertions=0;
        for(var test=0;test<240;test++)
        {
            var count=test<3?test-1:random.Next(2,90);
            var output=new Sys4IntegerAddress(test%2==0,100);
            var first=new Sys4IntegerAddress(test%3!=0,test%5==0?100u:500u);
            var second=new Sys4IntegerAddress(test%4!=0,test%7==0?102u:900u);
            if(test%11==0)output=new Sys4IntegerAddress(true,uint.MaxValue-10);
            var cells=new Dictionary<(bool,uint),int>();
            void Set(Sys4IntegerAddress address,int value)=>cells[(address.IsGlobal,address.Index)]=value;
            int Read(Sys4IntegerAddress address)=>cells.TryGetValue((address.IsGlobal,address.Index),out var value)?value:0;
            for(var n=0;n<Math.Max(count,1);n++)
            {
                if(n%5!=0)Set(first.Offset(n),n%3==0?int.MaxValue:random.Next(-10,11));
                if(n%7!=0)Set(second.Offset(n),n%3==0?1:random.Next(-10,11));
            }
            var vm=new Sys4Vm();
            var initial=cells.ToArray();
            var watched=new List<int>();var watch=test%13==0&&output.IsGlobal;
            if(watch)vm.GlobalIntegerWriteProbeIndex=output.Index;
            void Write(Sys4IntegerAddress address,int value)
            {
                Set(address,value);
                if(watch&&address.IsGlobal&&address.Index==output.Index)
                {if(watched.Count==32)watched.RemoveAt(0);watched.Add(value);}
            }
            Write(output,0);
            for(var index=1;index<count;index++)
            {
                var insertion=index-1;var candidate=unchecked(Read(first.Offset(index))+Read(second.Offset(index)));
                while(insertion>=0)
                {
                    var prior=Read(output.Offset(insertion));
                    if(unchecked(Read(first.Offset(prior))+Read(second.Offset(prior)))<=candidate)break;
                    Write(output.Offset(insertion+1),prior);insertion--;
                }
                Write(output.Offset(insertion+1),index);
            }
            Sys4Argument Argument(Sys4IntegerAddress address)=>new(address.IsGlobal?3u:9u,address.Index);
            var instruction=new Sys4Instruction(0x3C,0x12F,"synthetic-sort",new[]{Argument(output),Argument(first),
                Argument(second),new Sys4Argument(0,unchecked((uint)count))});
            vm.StartRootScript(new Sys4Script(header,new[]{instruction,
                new Sys4Instruction(0x60,2,"synthetic-terminal",Array.Empty<Sys4Argument>())},0x64),"sort-equivalence");
            foreach(var cell in initial)
                if(cell.Key.Item1)vm.SetGlobalInteger(cell.Key.Item2,cell.Value);
                else vm.SetLocalInteger(cell.Key.Item2,cell.Value);
            if(vm.StepFrame().StopReason!=Sys4VmStopReason.Completed)throw new InvalidOperationException("Sort did not complete");
            foreach(var cell in cells)
            {
                var found=cell.Key.Item1?vm.TryGetGlobalInteger(cell.Key.Item2,out var value):
                    vm.TryGetLocalInteger(cell.Key.Item2,out value);
                if(!found||value!=cell.Value)throw new InvalidOperationException($"Sort mismatch test{test}");
                assertions++;
            }
            if(watch&&!watched.SequenceEqual(vm.GlobalIntegerWriteProbeValues))throw new InvalidOperationException("Sort write probe differs");
        }
        File.WriteAllText(Path.Combine(outputDirectory,"pair-key-sort.txt"),
            $"PASS: 240 reference insertion comparisons; {assertions} cells; ties/overflow/absent/alias/wrap/local/global/write-probe.\n");
    }
}
