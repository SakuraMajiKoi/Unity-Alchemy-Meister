#nullable enable
using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Kamidori.Scripting
{
// Immutable decoded-word projection. No VM values, results or pointer targets.
internal sealed class Sys4IntegerProgram
{
    internal const int RecordWords=13; // opcode,next,count, five(type,value) pairs
    internal readonly int[] Records,Words;
    internal Sys4IntegerProgram(Sys4Instruction[] instructions,int wordCount)
    {
        Records=new int[checked(instructions.Length*RecordWords)];Words=new int[wordCount];
        for(var index=0;index<instructions.Length;index++)
        {
            var instruction=instructions[index];var start=index*RecordWords;
            Records[start]=unchecked((int)instruction.Opcode);
            Records[start+1]=unchecked(instruction.ByteOffset+4+instruction.ArgumentCount*8);
            Records[start+2]=instruction.ArgumentCount;
            for(var argument=0;argument<Math.Min(5,instruction.ArgumentCount);argument++)
            {var operand=instruction.Argument(argument);Records[start+3+argument*2]=unchecked((int)operand.Type);
                Records[start+4+argument*2]=unchecked((int)operand.RawValue);}
            Words[instruction.ByteOffset/4]=index+1;
        }
    }
}

internal static class Sys4NativeIntegerKernel
{
    internal const int InsertionCapacity=1024; // bounded owned work storage, not a VM limit
    private static bool? available;
    internal static bool Available
    {
        get
        {
            if(available.HasValue)return available.Value;
            if(!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)||
                RuntimeInformation.ProcessArchitecture!=Architecture.X64||!BitConverter.IsLittleEndian)
                return (available=false).Value;
            try{return (available=sys4_integer_abi()==3&&Marshal.SizeOf<Sys4IntegerPointers.Entry>()==12).Value;}
            catch(DllNotFoundException){return (available=false).Value;}
            catch(EntryPointNotFoundException){return (available=false).Value;}
            catch(BadImageFormatException){return (available=false).Value;}
        }
    }
    [StructLayout(LayoutKind.Sequential)]
    internal struct Result {internal int Executed,Offset,Jumps,Conditional,Pointer2D,Calls,Returns,StackCount,MaxDepth,Insertions;}
    internal sealed class Pins : IDisposable
    {
        private readonly GCHandle[] pins=new GCHandle[10];
        private readonly object?[] arrays=new object?[10];
        private readonly IntPtr[] addresses=new IntPtr[10];
        // Owned bounded journal; flush before managed services/observers/trace.
        internal readonly int[] InsertionWords;
        internal Pins(int[] insertionWords)=>InsertionWords=insertionWords;
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal IntPtr Address(int index,object array)
        {
            if(!ReferenceEquals(arrays[index],array))return Repin(index,array);
            return addresses[index];
        }
        private IntPtr Repin(int index,object array)
        {
            if(pins[index].IsAllocated)pins[index].Free();
            pins[index]=GCHandle.Alloc(array,GCHandleType.Pinned);arrays[index]=array;
            return addresses[index]=pins[index].AddrOfPinnedObject();
        }
        public void Dispose(){for(var index=0;index<pins.Length;index++)if(pins[index].IsAllocated)pins[index].Free();}
    }
    [DllImport("sys4_integer_kernel",CallingConvention=CallingConvention.Cdecl)]
    private static extern int sys4_integer_abi();
    [DllImport("sys4_integer_kernel",CallingConvention=CallingConvention.Cdecl)]
    private static extern void sys4_integer_run(IntPtr records,int recordCount,IntPtr words,int wordCount,
        IntPtr global,int globalCount,IntPtr globalPresence,IntPtr local,int localCount,IntPtr localPresence,
        IntPtr globalPointers,int globalPointerCount,IntPtr localPointers,int localPointerCount,
        IntPtr stack,int stackCount,IntPtr insertionWords,int insertionCapacity,int offset,int limit,ref Result result);
    internal static Result Run(Sys4IntegerProgram program,Sys4IntegerCells global,Sys4IntegerCells local,
        Sys4IntegerPointers globalPointers,Sys4IntegerPointers localPointers,Sys4IntegerReturnStack stack,int offset,int limit,Pins pins)
    {
        var result=new Result{Offset=offset};
        sys4_integer_run(pins.Address(0,program.Records),program.Records.Length/Sys4IntegerProgram.RecordWords,
            pins.Address(1,program.Words),program.Words.Length,pins.Address(2,global.NativeValues),global.NativeValues.Length,
            pins.Address(3,global.NativePresence),pins.Address(4,local.NativeValues),local.NativeValues.Length,
            pins.Address(5,local.NativePresence),pins.Address(6,globalPointers.NativeEntries),globalPointers.NativeEntries.Length,
            pins.Address(7,localPointers.NativeEntries),localPointers.NativeEntries.Length,
            pins.Address(8,stack.NativeItems),stack.Count,pins.Address(9,pins.InsertionWords),pins.InsertionWords.Length/2,
            offset,limit,ref result);
        if((uint)result.Insertions>(uint)(pins.InsertionWords.Length/2))
            throw new InvalidOperationException("Owned integer insertion journal exceeded capacity.");
        for(var index=0;index<result.Insertions;index++)
            (pins.InsertionWords[index*2]!=0?global:local).AppendNativeKey(unchecked((uint)pins.InsertionWords[index*2+1]));
        return result;
    }
}
}
