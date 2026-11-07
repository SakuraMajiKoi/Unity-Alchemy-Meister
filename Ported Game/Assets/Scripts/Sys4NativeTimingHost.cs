#nullable enable
using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Kamidori.Runtime
{
// Internal host for the forthcoming recorded policy. Prepare during loading;
// one owned worker performs actual short sleeps without blocking Unity's thread.
// Native completion tails remain a separate synchronous operation (1..4ms).
internal sealed class Sys4NativeTimingHost
{
    private readonly AutoResetEvent request=new(false);
    private readonly TaskCompletionSource<bool> ready=new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource<bool> retired=new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly Thread worker;
    private readonly Action<int> blockingSleep;
    private readonly object gate=new();
    private volatile bool retiring;
    private volatile bool completed=true;
    private uint duration;
    private bool rawObservationActive775;
    internal Task Ready=>ready.Task;
    internal Sys4NativeTimingHost(Action<int>? blockingSleep=null)
    {
        this.blockingSleep=blockingSleep??Thread.Sleep;
        worker=new Thread(Run){IsBackground=true,Name="SYS4 authored short sleeps"};
        try{worker.Start();}catch{request.Dispose();throw;}
    }
    [DllImport("winmm.dll",ExactSpelling=true)]private static extern uint timeGetTime();
    internal uint Sample()=>timeGetTime();
    internal void StartShortSleep(uint milliseconds)
    {
        if(milliseconds>=10)throw new ArgumentOutOfRangeException(nameof(milliseconds));
        lock(gate)
        {
            if(retiring)throw new InvalidOperationException("Native timing host is retiring.");
            if(!ready.Task.IsCompleted||!completed)
                throw new InvalidOperationException("Native short sleep worker is not ready or still owns a request.");
            ready.Task.GetAwaiter().GetResult();
            duration=milliseconds;completed=false;request.Set();
        }
    }
    internal bool ShortSleepCompleted()
    {
        if(retiring)throw new InvalidOperationException("Native timing host is retiring.");
        if(retired.Task.IsFaulted)retired.Task.GetAwaiter().GetResult();
        return completed;
    }
    internal void SleepTail(uint milliseconds)
    {
        if(milliseconds is <1 or >4)throw new ArgumentOutOfRangeException(nameof(milliseconds));
        if(retiring)throw new InvalidOperationException("Native timing host is retiring.");
        blockingSleep((int)milliseconds);
    }
    internal void SleepModal(uint milliseconds)
    {
        if(milliseconds!=0)throw new ArgumentOutOfRangeException(nameof(milliseconds));
        if(retiring)throw new InvalidOperationException("Native timing host is retiring.");
        blockingSleep(0);
    }
    internal void SleepTimedBranch(uint milliseconds)
    {
        if(milliseconds>=50)throw new ArgumentOutOfRangeException(nameof(milliseconds));
        if(retiring)throw new InvalidOperationException("Native timing host is retiring.");
        blockingSleep((int)milliseconds);
    }
    // Loading joins Ready before creating the live journal. Each existing
    // purpose keeps its own operation; modal/manager sleeps never occupy the
    // asynchronous authored-short-sleep worker or fabricate a clock sample.
    internal (WorkspaceHostClockJournal Journal,WorkspaceHostClockJournal.Clock Clock) Record(int input,ulong virtualOrigin)
    {
        if(retiring||!ready.Task.IsCompleted)throw new InvalidOperationException("Native timing host is not ready.");
        ready.Task.GetAwaiter().GetResult();
        return WorkspaceHostClockJournal.Record(input,virtualOrigin,Sample,StartShortSleep,ShortSleepCompleted,SleepTail,SleepModal,SleepTimedBranch);
    }
    // Opt-in foundation only; ordinary bootstrap/development selection remains
    // unchanged. This exact owned WinMM source establishes raw uptime identity;
    // a rebased development callback may not use this factory's provenance.
    internal (WorkspaceHostClockJournal Journal,WorkspaceHostClockJournal.Clock Clock) RecordRawData770(int input,ulong virtualOrigin)
    {
        if(retiring||!ready.Task.IsCompleted)throw new InvalidOperationException("Native timing host is not ready.");
        ready.Task.GetAwaiter().GetResult();
        return WorkspaceHostClockJournal.RecordRaw770(input,virtualOrigin,Kamidori.Scripting.Sys4RawClockSource770.NativeWinmmTimeGetTime,
            SampleRawData770,StartShortSleep,ShortSleepCompleted,SleepTail,SleepModal,SleepTimedBranch,AcquireRawObservation775);
    }
    // The raw-profile journal keeps this synchronous lease until its sample,
    // record and time mirrors are all published. Default Record is unchanged.
    internal IDisposable AcquireRawObservation775()
    {
        Monitor.Enter(gate);
        try
        {
            if(retiring||retired.Task.IsCompleted||!ready.Task.IsCompleted||rawObservationActive775)
                throw new InvalidOperationException("Raw timing observation is unavailable or reentrant.");
            ready.Task.GetAwaiter().GetResult();
            var lease=new RawObservationLease775(this);rawObservationActive775=true;return lease;
        }
        catch{Monitor.Exit(gate);throw;}
    }
    private sealed class RawObservationLease775:IDisposable
    {
        private readonly Sys4NativeTimingHost owner;
        private readonly Thread thread=Thread.CurrentThread;
        private bool held=true;
        internal RawObservationLease775(Sys4NativeTimingHost owner){this.owner=owner;}
        public void Dispose()
        {
            if(!ReferenceEquals(thread,Thread.CurrentThread))
                throw new InvalidOperationException("Raw observation lease must end on its owning thread.");
            if(!held)return;
            owner.rawObservationActive775=false;held=false;Monitor.Exit(owner.gate);
        }
    }
    private uint SampleRawData770()
    {
        lock(gate)
        {
            if(retiring||retired.Task.IsCompleted||!ready.Task.IsCompleted)
                throw new InvalidOperationException("Raw Data-clock timing host is unavailable or retiring.");
            ready.Task.GetAwaiter().GetResult();
            return Sample();
        }
    }
    internal Task RetireAsync()
    {
        lock(gate)
        {
            if(rawObservationActive775)
                throw new InvalidOperationException("Timing retirement cannot reenter a raw observation.");
            if(!retiring){retiring=true;request.Set();}
        }
        return retired.Task;
    }
    private void Run()
    {
        Exception? failure=null;
        try
        {
            ready.SetResult(true);
            while(true)
            {
                request.WaitOne();
                if(retiring)break;
                Thread.Sleep((int)duration);
                completed=true;
            }
        }
        catch(Exception exception)
        {ready.TrySetException(exception);failure=exception;}
        finally{request.Dispose();}
        if(failure==null)retired.SetResult(true);else retired.SetException(failure);
    }
}
}
