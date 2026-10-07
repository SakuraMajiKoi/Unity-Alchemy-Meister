using System.Reflection;
using Kamidori.Scripting;

internal static class NativeIntegerKernelTests
{
    internal static void Run(Sys4Header header,string output)
    {
        if(!Sys4NativeIntegerKernel.Available)
        {File.WriteAllText(Path.Combine(output,"native-integer-kernel.txt"),"SKIP: module unavailable; managed fallback.\n");return;}
        var cases=0;var nativeInstructions=0;
        Sys4Script Script(params (uint Op,Sys4Argument[] Args)[] instructions)
        {
            var offset=60;var records=new List<Sys4Instruction>();
            foreach(var item in instructions)
            {records.Add(new Sys4Instruction(offset,item.Op,"fixture",item.Args));offset+=4+item.Args.Length*8;}
            records.Add(new Sys4Instruction(offset,2,"exit",Array.Empty<Sys4Argument>()));
            return new Sys4Script(header,records,offset+4);
        }
        void Compare(Sys4Script script,Action<Sys4Vm> initialize,int limit=100000,bool expectDisabled=false,bool resumeWaits=false,bool retainPins=false)
        {
            var native=new Sys4Vm();var managed=new Sys4Vm{UseNativeIntegerKernel=false};
            initialize(native);initialize(managed);
            using var retainedPins=retainPins?native.PinIntegerBuffersForImmediateWork():null;
            Sys4VmTrace? a=null,b=null;Exception? ae=null,be=null;
            var frameLimit=Math.Max(100,script.Instructions.Count+1);
            for(var frame=0;frame<frameLimit;frame++)
            {
                try{a=frame==0?native.Run(script,limit):native.StepFrame(limit);}catch(Exception error){ae=error;}
                try{b=frame==0?managed.Run(script,limit):managed.StepFrame(limit);}catch(Exception error){be=error;}
                if(ae?.GetType()!=be?.GetType())throw new InvalidOperationException("Native integer exception differs.");
                if(ae==null)
                    foreach(var property in typeof(Sys4VmTrace).GetProperties())
                        if(!Equals(property.GetValue(a),property.GetValue(b)))
                            throw new InvalidOperationException($"Native integer trace differs: {property.Name}.");
                var ag=native.CaptureGlobalDataSnapshot().Integers.ToArray();
                var bg=managed.CaptureGlobalDataSnapshot().Integers.ToArray();
                if(!ag.SequenceEqual(bg))throw new InvalidOperationException("Native integer global values/presence/insertion order differ.");
                var local=typeof(Sys4Vm).GetField("_localIntegers",BindingFlags.NonPublic|BindingFlags.Instance)!;
                if(!((Sys4IntegerCells)local.GetValue(native)!).SequenceEqual((Sys4IntegerCells)local.GetValue(managed)!))
                    throw new InvalidOperationException("Native integer local values/presence/order differ.");
                foreach(var fieldName in new[]{"_globalIntegerPointers","_localIntegerPointers"})
                {
                    var field=typeof(Sys4Vm).GetField(fieldName,BindingFlags.NonPublic|BindingFlags.Instance)!;
                    var ap=(Sys4IntegerPointers)field.GetValue(native)!;var bp=(Sys4IntegerPointers)field.GetValue(managed)!;
                    foreach(var key in new uint[]{0,1,2,3,4,4096,uint.MaxValue})
                    {
                        var ah=ap.TryGetValue(key,out var av);var bh=bp.TryGetValue(key,out var bv);
                        if(ah!=bh||av.IsGlobal!=bv.IsGlobal||av.Index!=bv.Index)
                            throw new InvalidOperationException("Native integer pointer binding differs.");
                    }
                }
                if(native.Pointer2DIndexCount!=managed.Pointer2DIndexCount||native.RandomState!=managed.RandomState||
                    native.RandomModuloCount!=managed.RandomModuloCount||
                    !native.GlobalIntegerWriteProbeValues.SequenceEqual(managed.GlobalIntegerWriteProbeValues))
                    throw new InvalidOperationException("Native integer counter/probe/RNG differs.");
                var stackField=typeof(Sys4Vm).GetField("_returnStack",BindingFlags.NonPublic|BindingFlags.Instance)!;
                var astack=(Sys4IntegerReturnStack)stackField.GetValue(native)!;
                var bstack=(Sys4IntegerReturnStack)stackField.GetValue(managed)!;
                if(astack.Count!=bstack.Count||!astack.NativeItems.Take(astack.Count).SequenceEqual(bstack.NativeItems.Take(bstack.Count)))
                    throw new InvalidOperationException("Native local return addresses differ.");
                if(ae!=null||a!.StopReason!=Sys4VmStopReason.StepLimit&&!(resumeWaits&&a.StopReason==Sys4VmStopReason.Waiting))break;
                // A literal branch to the fixture's own start is intentionally
                // infinite; one identical bounded frame is its expected result.
                if(limit==1&&a.ResumeByteOffset==60)break;
                if(frame==frameLimit-1)throw new InvalidOperationException("Native integer fixture failed to finish.");
            }
            if(expectDisabled&&native.NativeIntegerInstructionCount!=0)
                throw new InvalidOperationException("Native integer bypassed observer/wait/probe guard.");
            nativeInstructions+=native.NativeIntegerInstructionCount;cases++;
        }
        Sys4Argument Arg(uint type,int value)=>new(type,unchecked((uint)value));
        foreach(var op in Enumerable.Range(0x50,16).Where(value=>value!=0x55))
        foreach(var left in new[]{0,-1,int.MinValue,int.MaxValue})
        foreach(var right in new[]{0,-1,int.MinValue,int.MaxValue})
        foreach(var lt in new uint[]{0,3,9})
        foreach(var rt in new uint[]{0,3,9})
        foreach(var dt in new uint[]{3,9})
            Compare(Script(((uint)op,new[]{Arg(dt,7),Arg(lt,lt==0?left:7),Arg(rt,rt==0?right:8)})),vm=>
            {vm.SetGlobalInteger(7,left);vm.SetLocalInteger(7,left);vm.SetGlobalInteger(8,right);vm.SetLocalInteger(8,right);});
        foreach(var source in new uint[]{0,3,9,6,12})
        foreach(var destination in new uint[]{3,9,6,12})
            Compare(Script((0x55,new[]{Arg(destination,destination is 6 or 12?3:7),Arg(source,source is 6 or 12?1:7)})),vm=>
            {vm.SetGlobalInteger(7,-42);vm.SetLocalInteger(7,99);vm.SetGlobalIntegerPointer(1,7);vm.SetLocalIntegerPointer(1,7);
                vm.SetGlobalIntegerPointer(3,7);vm.SetLocalIntegerPointer(3,7);});
        foreach(var op in new uint[]{0x61,0x62,0x12C})
        foreach(var global in new[]{false,true})
        foreach(var offset in new[]{0,-1,int.MinValue,int.MaxValue})
        {
            var args=op==0x12C?new[]{Arg(6,1),Arg(global?3u:9u,-1),Arg(0,3),Arg(0,offset),Arg(0,-2)}:
                new[]{Arg(6,1),Arg(global?3u:9u,-1),Arg(0,offset)};
            Compare(Script((op,args),(0x55,new[]{Arg(3,7),Arg(6,1)})),vm=>{vm.SetGlobalInteger(7,42);vm.SetGlobalIntegerPointer(1,7);});
        }
        // First insertions, sparse/pointer growth and invalid operands must fall
        // back BEFORE publication, retaining exact managed error precedence.
        foreach(var source in new[]{Arg(12,99),Arg(1,0),Arg(6,4096),Arg(3,int.MaxValue),Arg(0,7)})
        foreach(var destination in new[]{Arg(0,8),Arg(12,99),Arg(3,4096),Arg(9,4096)})
            Compare(Script((0x55,new[]{destination,source})),vm=>vm.SetGlobalIntegerPointer(4096,0x1000000));
        foreach(var condition in new[]{0,1,-1})
        foreach(var target in new[]{-1,0,4,int.MinValue,int.MaxValue})
            Compare(Script((0xA0,new[]{Arg(0,condition),Arg(0,target),Arg(0,-1)})),_=>{},1);
        foreach(var target in new[]{-1,4,int.MinValue,int.MaxValue})
            Compare(Script((0x8C,new[]{Arg(0,target)})),_=>{},1);
        var burst=Script((0x55,new[]{Arg(3,7),Arg(0,5)}),(0x50,new[]{Arg(3,7),Arg(3,7),Arg(0,2)}),
            (0xC8,new[]{Arg(0,16)}),(0x55,new[]{Arg(9,1),Arg(3,7)}));
        Compare(burst,vm=>vm.SetGlobalInteger(7,0),1);
        Compare(burst,vm=>{vm.SetGlobalInteger(7,0);vm.BeforeInstruction+=_=>{};vm.AfterInstruction+=_=>{};},100000,true);
        Compare(burst,vm=>{vm.SetGlobalInteger(7,0);vm.GlobalIntegerWriteProbeIndex=7;},100000,true);
        Compare(Script((0x55,new[]{Arg(3,7),Arg(0,9)})),vm=>{vm.SetGlobalInteger(7,0);vm.TimerState.RequestSleep(16);},100000,true);
        var nestedCalls=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0x8F,"call",new[]{Arg(0,10)}),
            new Sys4Instruction(72,2,"exit",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(100,0x8F,"nested-call",new[]{Arg(0,25)}),
            new Sys4Instruction(112,0x55,"move",new[]{Arg(3,7),Arg(0,99)}),
            new Sys4Instruction(132,5,"return",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(160,0x55,"nested-move",new[]{Arg(3,7),Arg(0,-42)}),
            new Sys4Instruction(180,5,"nested-return",Array.Empty<Sys4Argument>())},184);
        Compare(nestedCalls,vm=>vm.SetGlobalInteger(7,0));
        Compare(nestedCalls,vm=>vm.SetGlobalInteger(7,0),1);
        Compare(nestedCalls,vm=>{vm.SetGlobalInteger(7,0);vm.BeforeInstruction+=_=>{};},100000,true);
        var callWait=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0x8F,"call",new[]{Arg(0,10)}),
            new Sys4Instruction(72,2,"exit",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(100,0xC8,"sleep",new[]{Arg(0,16)}),
            new Sys4Instruction(112,5,"return",Array.Empty<Sys4Argument>())},116);
        Compare(callWait,_=>{},resumeWaits:true);
        Compare(Script((0x8F,new[]{Arg(0,0)})),_=>{},100); // authentic 256-entry overflow boundary
        foreach(var target in new[]{Arg(0,-1),Arg(0,100),Arg(1,0),Arg(12,99)})
            Compare(Script((0x8F,new[]{target})),_=>{});
        Compare(Script((5,Array.Empty<Sys4Argument>())),_=>{});
        Compare(Script((5,new[]{Arg(0,7)})),_=>{});
        Compare(Script((0x8F,Array.Empty<Sys4Argument>())),_=>{});
        var insertions=Enumerable.Range(1,1025).Select(index=>(0x55u,new[]{Arg(index%2==0?3u:9u,index),Arg(0,-index)})).ToArray();
        // Allocate dense capacity with an unrelated existing cell; all target
        // keys remain absent. Compare order across the journal flush boundary.
        Compare(Script(insertions),vm=>{vm.SetGlobalInteger(2048,42);vm.SetLocalInteger(2048,42);});
        Compare(Script(insertions),vm=>{vm.SetGlobalInteger(2048,42);vm.SetLocalInteger(2048,42);},1);
        Compare(Script(insertions),vm=>{vm.SetGlobalInteger(2048,42);vm.SetLocalInteger(2048,42);},1,retainPins:true);
        Compare(nestedCalls,vm=>vm.SetGlobalInteger(7,0),1,retainPins:true);
        Compare(Script(insertions),_=>{},1,retainPins:true); // repeated dense resizes under one synchronous scope
        Compare(Script((0x55,new[]{Arg(3,7),Arg(0,99)}),(0x50,new[]{Arg(9,8),Arg(3,7),Arg(3,9)})),
            vm=>{vm.SetGlobalInteger(0,1);vm.SetLocalInteger(0,1);});
        Compare(Script((0x61,new[]{Arg(12,1),Arg(9,8),Arg(0,0)}),(0x55,new[]{Arg(12,1),Arg(0,99)})),
            vm=>{vm.SetLocalInteger(0,1);vm.SetLocalIntegerPointer(1,0);});
        if(nativeInstructions==0)throw new InvalidOperationException("Native integer module never executed.");
        File.WriteAllText(Path.Combine(output,"native-integer-kernel.txt"),$"PASS:{cases}:native_instructions{nativeInstructions}:values:presence:insertion-order:aliases:pointer-wrap:branches:budget:observers:waits:probes:errors:exceptions:RNG.\n");
    }
}
