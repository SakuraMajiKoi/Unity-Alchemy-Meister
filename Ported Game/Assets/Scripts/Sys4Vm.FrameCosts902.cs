#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;

namespace Kamidori.Scripting
{
// Development measurement only. Never supplies native clocks/state or alters
// execution budgets. Calling-thread CPU counters use documented Win32 APIs:
// https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/nf-processthreadsapi-getthreadtimes
// https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/nf-processthreadsapi-getcurrentthread
// CPU accounting precision/boundary skew must not be treated as a scheduling oracle.
internal sealed class Sys4VmFrameCostProbe902
{
    internal const string Flag="--canonical-restore-cost902";
    internal readonly struct Cpu
    {
        internal readonly bool Available;
        internal readonly ulong Kernel,User;
        internal readonly int Error,Thread;
        internal readonly string Failure;
        internal Cpu(bool available,ulong kernel,ulong user,int error,int thread,string failure="")
        {Available=available;Kernel=kernel;User=user;Error=error;Thread=thread;Failure=failure;}
    }
    internal readonly struct Sample
    {
        internal readonly long Pass;
        internal readonly bool HasTrace,AccountingValid;
        internal readonly string Source,Label,MaxManagedSource,CpuStatus;
        internal readonly uint Opcode,MaxManagedOpcode;
        internal readonly int Offset,Instructions,KernelCalls,ManagedCalls,NestedPasses,MaxManagedOffset,CpuError;
        internal readonly double TotalMs,PreLoopMs,KernelMs,ManagedMs,LoopOverheadMs,MaxKernelMs,MaxManagedMs;
        internal readonly double? CpuKernelMs,CpuUserMs;
        internal Sample(long pass,bool trace,string source,uint opcode,int offset,string label,int instructions,
            long total,long pre,long kernel,long managed,long maxKernel,long maxManaged,long frequency,
            int kernelCalls,int managedCalls,int nested,string maxSource,uint maxOpcode,int maxOffset,Cpu begin,Cpu end)
        {
            Pass=pass;HasTrace=trace;Source=source;Opcode=opcode;Offset=offset;Label=label;Instructions=instructions;
            KernelCalls=kernelCalls;ManagedCalls=managedCalls;NestedPasses=nested;MaxManagedSource=maxSource;
            MaxManagedOpcode=maxOpcode;MaxManagedOffset=maxOffset;
            TotalMs=total*1000.0/frequency;PreLoopMs=pre*1000.0/frequency;KernelMs=kernel*1000.0/frequency;
            ManagedMs=managed*1000.0/frequency;LoopOverheadMs=(total-pre-kernel-managed)*1000.0/frequency;
            MaxKernelMs=maxKernel*1000.0/frequency;MaxManagedMs=maxManaged*1000.0/frequency;
            AccountingValid=total>=0&&pre>=0&&pre<=total&&kernel>=0&&managed>=0&&total-pre-kernel-managed>=0;
            CpuError=end.Error!=0?end.Error:begin.Error;
            bool known=begin.Available&&end.Available&&begin.Thread==end.Thread&&end.Kernel>=begin.Kernel&&end.User>=begin.User;
            CpuStatus=known?"available":!begin.Available||!end.Available?"unavailable:"+(!string.IsNullOrEmpty(end.Failure)?end.Failure:begin.Failure):"thread-or-counter-changed";
            CpuKernelMs=known?(end.Kernel-begin.Kernel)/(double)TimeSpan.TicksPerMillisecond:(double?)null;
            CpuUserMs=known?(end.User-begin.User)/(double)TimeSpan.TicksPerMillisecond:(double?)null;
        }
        internal const string Header="pass\thasTrace\tsource\topcode\toffset\tlabel\tinstructions\ttotalMs\tpreLoopMs\tkernelMs\tmanagedMs\tloopOverheadMs\tkernelCalls\tmanagedCalls\tnestedPasses\tmaxKernelMs\tmaxManagedMs\tmaxManagedSource\tmaxManagedOpcode\tmaxManagedOffset\tcpuStatus\tcpuKernelMs\tcpuUserMs\tcpuError\taccountingValid";
        private static string Number(double value)=>value.ToString("R",CultureInfo.InvariantCulture);
        internal string ToTsv()=>string.Join("\t",Pass,HasTrace,Source,Opcode.ToString("X"),Offset.ToString("X"),Label,Instructions,
            Number(TotalMs),Number(PreLoopMs),Number(KernelMs),Number(ManagedMs),Number(LoopOverheadMs),KernelCalls,ManagedCalls,NestedPasses,
            Number(MaxKernelMs),Number(MaxManagedMs),MaxManagedSource,MaxManagedOpcode.ToString("X"),MaxManagedOffset.ToString("X"),CpuStatus,
            CpuKernelMs.HasValue?Number(CpuKernelMs.Value):"NA",CpuUserMs.HasValue?Number(CpuUserMs.Value):"NA",CpuError,AccountingValid);
    }
    internal readonly struct Scope:IDisposable
    {
        private readonly Sys4VmFrameCostProbe902 owner;
        internal Scope(Sys4VmFrameCostProbe902 owner){this.owner=owner;}
        public void Dispose()=>owner.End();
    }
    private readonly Func<long> ticks;
    private readonly Func<Cpu> cpu;
    private readonly long frequency;
    // Diagnostic memory ceiling only, not a native execution or frame budget.
    internal const int MaximumSamples=100000;
    private readonly List<Sample> samples=new();
    internal IReadOnlyList<Sample> Samples=>samples;
    internal int Dropped{get;private set;}
    private int depth,kernelCalls,managedCalls,nested,instructions,offset,maxOffset;
    private long start,loop,kernel,managed,maxKernel,maxManaged;
    private bool hasLoop,hasTrace;
    private uint opcode,maxOpcode;
    private string source="",label="",maxSource="";
    private Cpu cpuStart;
    internal Sample Last{get;private set;}
    internal long Passes{get;private set;}
    internal Sys4VmFrameCostProbe902(Func<long> ticks,Func<Cpu> cpu,long frequency)
    {this.ticks=ticks??throw new ArgumentNullException(nameof(ticks));this.cpu=cpu??throw new ArgumentNullException(nameof(cpu));if(frequency<=0)throw new ArgumentOutOfRangeException(nameof(frequency));this.frequency=frequency;}
    internal static Sys4VmFrameCostProbe902 CurrentThread()
    {
        if(!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))throw new PlatformNotSupportedException("Restore cost902 self-thread CPU diagnostic requires Windows.");
        _=ReadCpu(); // Warm diagnostic interop before any measured VM pass.
        return new Sys4VmFrameCostProbe902(Stopwatch.GetTimestamp,ReadCpu,Stopwatch.Frequency);
    }
    internal Scope Enter()
    {
        if(depth++!=0){nested++;return new Scope(this);}
        kernelCalls=managedCalls=nested=instructions=offset=maxOffset=0;kernel=managed=maxKernel=maxManaged=0;
        hasLoop=hasTrace=false;opcode=maxOpcode=0;source=label=maxSource="";
        start=ticks();cpuStart=ReadCpuSafe();return new Scope(this);
    }
    internal void BeginLoop(){if(depth==1&&!hasLoop){loop=ticks();hasLoop=true;}}
    internal long BeginOperation()=>depth==1?ticks():-1;
    internal void Kernel(long begin)
    {if(begin<0||depth!=1)return;long elapsed=ticks()-begin;kernel+=elapsed;kernelCalls++;maxKernel=Math.Max(maxKernel,elapsed);}
    internal void Managed(long begin,string script,uint op,int at)
    {
        if(begin<0||depth!=1)return;long elapsed=ticks()-begin;managed+=elapsed;managedCalls++;
        if(elapsed>maxManaged){maxManaged=elapsed;maxSource=script;maxOpcode=op;maxOffset=at;}
    }
    internal void Trace(string script,uint op,int at,string stop,int executed)
    {if(depth!=1)return;hasTrace=true;source=script;opcode=op;offset=at;label=stop;instructions=executed;}
    private void End()
    {
        if(depth<=0)throw new InvalidOperationException("Cost902 scope is not active.");
        if(--depth!=0)return;
        var cpuEnd=ReadCpuSafe();long end=ticks();Passes++;
        Last=new Sample(Passes,hasTrace,source,opcode,offset,label,instructions,end-start,hasLoop?loop-start:end-start,
            kernel,managed,maxKernel,maxManaged,frequency,kernelCalls,managedCalls,nested,maxSource,maxOpcode,maxOffset,cpuStart,cpuEnd);
        if(samples.Count<MaximumSamples)samples.Add(Last);else Dropped++;
    }
    private Cpu ReadCpuSafe()
    {
        try{return cpu();}
        catch(Exception e){return new Cpu(false,0,0,0,Thread.CurrentThread.ManagedThreadId,e.GetType().Name);}
    }
    [StructLayout(LayoutKind.Sequential)]private struct FileTime
    {
        internal uint Low,High;
        internal ulong Value=>((ulong)High<<32)|Low;
    }
    [DllImport("kernel32.dll")]private static extern IntPtr GetCurrentThread();
    [DllImport("kernel32.dll",SetLastError=true)]
    [return:MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetThreadTimes(IntPtr thread,out FileTime created,out FileTime exited,out FileTime kernel,out FileTime user);
    private static Cpu ReadCpu()
    {
        bool ok=GetThreadTimes(GetCurrentThread(),out _,out _,out var k,out var u);
        return new Cpu(ok,k.Value,u.Value,ok?0:Marshal.GetLastWin32Error(),Thread.CurrentThread.ManagedThreadId);
    }
}
public sealed partial class Sys4Vm
{
    internal Sys4VmFrameCostProbe902? ExecutionCostProbe902{get;private set;}
    internal void AttachExecutionCostProbe902(Sys4VmFrameCostProbe902 probe)
    {
        if(probe==null||ExecutionCostProbe902!=null||FrameCount!=0)throw new InvalidOperationException("Cost902 requires one fresh pre-frame diagnostic owner.");
        ExecutionCostProbe902=probe;
    }
}
}
