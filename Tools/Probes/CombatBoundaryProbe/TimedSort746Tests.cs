using System.Text.Json;
using Kamidori.Scripting;
internal static class TimedSort746Tests
{
    private sealed class Clock:ISys4RecordedHostClock
    {
        public ulong Time=>0;public uint Observe(Sys4ClockOperation op)=>0;
        public void Sleep(Sys4ClockOperation op,int ms){}public bool ShortSleepCompleted()=>true;
    }
    private sealed class Input:ISys4NativeDeviceInputHost
    {
        public uint ReadHeldActionMask()=>0;public uint ReadFlaggedActionMask()=>0;public uint ReadConsumingActionMask()=>0;
        public void ConsumeEdges(){}public uint ReadRawMouseHeldMask()=>0;public void SuppressNextMouseEvent()=>throw new Exception("No held mouse");
    }
    internal static void Run(string output)
    {
        int checks=0,cases=0;var failures=new List<string>();
        void Check(bool yes,string why){checks++;if(!yes)failures.Add(why);}
        byte[] header=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(header,0);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(0x20,4),0x1c);
        static int Word(int id)=>(0x1000+id*4-Sys4Header.Size)/4;
        static Sys4TimedBranchRecord Row(int time,int second,int id)=>new(time,second,Word(id),Word(id));
        var ops=new List<Sys4Instruction>{new(0x3c,0xd5,"numeric-sort746",new[]{new Sys4Argument(0,uint.MaxValue)}),new(0x48,2,"exit",Array.Empty<Sys4Argument>())};
        for(int id=0;id<256;id++)ops.Add(new Sys4Instruction(0x1000+id*4,5,"return",Array.Empty<Sys4Argument>()));
        var script=new Sys4Script(Sys4Header.Parse(header),ops,0x1400);
        void Case(Sys4TimedBranchRecord[] input,Sys4TimedBranchRecord[] expected,string name,bool native=true)
        {
            cases++;var vm=new Sys4Vm();vm.Start(script);vm.TimerState.AttachNativeClock(new Clock());if(native)vm.AttachNativeInputHost(new Input());
            vm.TextState.ResetTimedBranches();foreach(var row in input)vm.TextState.AddTimedBranch(row.Timestamp,row.Second,row.OnTimeTarget,row.OverdueTarget);
            uint rng=vm.RandomState;vm.StepFrame(1);
            var actual=vm.TextState.TimedBranches;
            Check(actual.Select(r=>(r.Timestamp,r.Second,r.OnTimeTarget,r.OverdueTarget)).SequenceEqual(expected.Select(r=>(r.Timestamp,r.Second,r.OnTimeTarget,r.OverdueTarget))),name+": complete row order");
            Check(vm.RandomState==rng&&vm.RandomModuloCount==0&&vm.AudioState.BgmPlayRequestCount==0,name+": no RNG or music request");
        }
        // Literal expectation from423830's signed two-key insertion contract.
        var manual=new[]{Row(1000,2,0),Row(1000,-1,1),Row(1000,0,2),Row(1000,int.MinValue,3),Row(1000,int.MaxValue,4),Row(1000,0,5)};
        Case(manual,new[]{manual[3],manual[1],manual[2],manual[5],manual[0],manual[4]},"signed second-key golden");
        Case(manual,manual,"clock-only compatibility keeps prior timestamp-only ordering",false);
        var signed=new[]{Row(int.MaxValue,int.MinValue,0),Row(int.MinValue,int.MaxValue,1),Row(-1,0,2),Row(0,0,3),Row(int.MinValue,int.MinValue,4)};
        Case(signed,new[]{signed[4],signed[1],signed[2],signed[3],signed[0]},"signed timestamp before signed second");
        foreach(int count in new[]{0,1,2,7,16,17,31,32})
        {
            var ties=Enumerable.Range(0,count).Select(id=>Row(1000,100,id)).ToArray();
            Case(ties,ties,"native insertion equal-key order n="+count);
        }
        var random=new Random(746); // Deterministic synthetic test data,not game RNG.
        foreach(int count in new[]{0,1,2,7,16,17,31,32,33,41,42,43,64,127,128})
        for(int trial=0;trial<4;trial++)
        {
            // Unique key pairs make complete native output independent of
            // the sorting algorithm. LINQ is an independent ordering oracle.
            var input=Enumerable.Range(0,count).Select(id=>Row(1000+id%7,id/7,id)).ToArray();
            for(int n=input.Length-1;n>0;n--){int next=random.Next(n+1);(input[n],input[next])=(input[next],input[n]);}
            Case(input,input.OrderBy(r=>r.Timestamp).ThenBy(r=>r.Second).ToArray(),"unique two-key order n="+count+" trial="+trial);
        }
        foreach(int count in new[]{33,41,42,43,64,128})
        {
            //Strict423940swaps and424C90equal-region expansion preserve an
            //entire equal-key range without partition swaps or recursion.
            var equal=Enumerable.Range(0,count).Select(id=>Row(1000,100,id)).ToArray();Case(equal,equal,"whole equal-key partition n="+count);
        }
        {
            //Pinned manual native branch trace:33rows use median-of-three,
            //not the >40inclusive-distance sampling branch. Reverse key groups
            //move lastID32to first,then rotate15lower keys past upper keys.
            var input=Enumerable.Range(0,33).Select(id=>Row(1000,id<17?1:0,id)).ToArray();
            var ids=new[]{32}.Concat(Enumerable.Range(17,15)).Concat(Enumerable.Range(0,17)).ToArray();
            Case(input,ids.Select(id=>input[id]).ToArray(),"native mixed-equal partition golden33");
            var sorted=Enumerable.Range(0,42).Select(id=>Row(1000,id<21?0:1,id)).ToArray();
            Case(sorted,sorted,"native sampled median preserves sorted equal groups42");
        }
        {
            //Independent manual423720/418F30/418150/425070trace,all keys equal:
            //makeheap[2,3,0,1],extract[0,3,1,2]→[3,1,0,2]→[1,3,0,2].
            var input=Enumerable.Range(0,4).Select(id=>Row(1000,100,id)).ToArray();var actual=input.ToList();
            Sys4NativeTimedRowSort746.HeapForContract746(actual);cases++;
            Check(actual.SequenceEqual(new[]{input[1],input[3],input[0],input[2]}),"native heap equal-key four-row golden");
        }
        foreach(int count in new[]{33,42,43,64,128})for(int trial=0;trial<4;trial++)
        {
            var input=Enumerable.Range(0,count).Select(id=>Row(1000+id%7,id/7,id)).ToArray();
            for(int n=input.Length-1;n>0;n--){int next=random.Next(n+1);(input[n],input[next])=(input[next],input[n]);}
            var actual=input.ToList();Sys4NativeTimedRowSort746.SortBudgetForContract746(actual,0);cases++;
            Check(actual.SequenceEqual(input.OrderBy(r=>r.Timestamp).ThenBy(r=>r.Second)),"forced native heap fallback n="+count+" trial="+trial);
        }
        foreach(int count in new[]{33,42,64,128})for(int trial=0;trial<4;trial++)
        {
            var input=Enumerable.Range(0,count).Select(id=>Row(1000+id%3,id%2,id)).ToArray();
            for(int n=input.Length-1;n>0;n--){int next=random.Next(n+1);(input[n],input[next])=(input[next],input[n]);}
            var actual=input.ToList();Sys4NativeTimedRowSort746.Sort(actual);cases++;
            Check(actual.Select(r=>(r.Timestamp,r.Second)).SequenceEqual(input.OrderBy(r=>r.Timestamp).ThenBy(r=>r.Second).Select(r=>(r.Timestamp,r.Second))),"mixed duplicate keys sorted n="+count);
            Check(actual.OrderBy(r=>r.OnTimeTarget).SequenceEqual(input.OrderBy(r=>r.OnTimeTarget)),"mixed duplicate keys preserve all four words n="+count);
        }
        File.WriteAllText(Path.Combine(output,"sort746.json"),JsonSerializer.Serialize(new{status=failures.Count==0?"PASS":"FAIL",checks,cases,failures,scope="Actual VM D5native-input ordering,signed literal goldens,small insertion and large equal/mixed native partition goldens,manual native heap4golden/forcedfallback,independent unique-key LINQ oracle,complete4word preservation/RNG/music/legacy profile. Static native branch-derived goldens,not original executable/native GPU/gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        if(failures.Count!=0)throw new InvalidOperationException(string.Join(Environment.NewLine,failures));
        Console.WriteLine($"PASS sort746: {checks} checks/{cases} cases");
    }
}
