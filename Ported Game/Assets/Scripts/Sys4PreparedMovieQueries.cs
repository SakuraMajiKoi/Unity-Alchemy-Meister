#nullable enable
using System;
using System.Threading.Tasks;
using Kamidori.Runtime;

namespace Kamidori.Scripting
{
// Explicit CRT fast-branch profile, not a claim about native startup selection.
public static class Sys4MovieQueryConversion
{
    public static int StoredDoubleMilliseconds(double seconds)
    {
        var milliseconds=seconds*1000.0; // Native constant00576618.
        var truncated=Math.Truncate(milliseconds);
        if(double.IsNaN(milliseconds)||double.IsInfinity(milliseconds)||
            truncated<int.MinValue||truncated>int.MaxValue)
            throw new NotSupportedException("Exceptional native movie query conversion requires CRT profile recovery.");
        return (int)truncated;
    }
}

// Prepared research boundary only; no VM wait, opcode dispatch or snapshot cache.
// Each request represents completed sequential current/stop calls, not an atomic
// graph snapshot. Native EOF still compares the full doubles.
public sealed class Sys4PreparedMovieQueries
{
    public readonly struct Position
    {
        public readonly double CurrentSeconds,StopSeconds;
        public Position(double current,double stop){CurrentSeconds=current;StopSeconds=stop;}
    }
    private readonly Sys4MovieState movies;
    private readonly Sys4MovieRecord owner;
    private readonly long epoch;
    private readonly Sys4PreparedMovieLifecycle lifecycle;
    private readonly Func<long> readPass;
    private readonly Func<Task<Position>> queryBackend;
    private Task<Position>? pending;
    private long requestedPass;
    public Task<Position>? Pending => pending;
    public Sys4PreparedMovieQueries(Sys4MovieState movies,Sys4MovieRecord owner,
        Sys4PreparedMovieLifecycle lifecycle,Func<long> readPass,Func<Task<Position>> queryBackend)
    {
        this.movies=movies;this.owner=owner;epoch=owner.SourceEpoch;
        this.lifecycle=lifecycle;this.readPass=readPass;this.queryBackend=queryBackend;
        if(!lifecycle.MatchesSource(movies,owner,epoch)||!Current)
            throw new ArgumentException("Movie query/lifecycle sources differ.");
    }
    private bool Current => movies.IsCurrentSource(owner,epoch)&&lifecycle.IsCurrent;
    internal bool MatchesLifecycle(Sys4PreparedMovieLifecycle candidate) => ReferenceEquals(lifecycle,candidate);
    internal long RequestedPass => requestedPass;
    internal bool IsPassCurrent(long pass) => Current && readPass()==pass;
    public bool Submit()
    {
        if(!Current)return false;
        if(!owner.BackendInterfaceAvailable)throw new InvalidOperationException("Fresh movie query interface is unavailable.");
        if(lifecycle.Starting)throw new InvalidOperationException("Fresh movie query cannot interleave outstanding Run.");
        if(pending!=null)throw new InvalidOperationException("Movie query reply is outstanding or unconsumed.");
        requestedPass=readPass();
        pending=queryBackend()??throw new InvalidOperationException("Backend query returned no task.");
        return true;
    }
    // Consumption and all owner/pass guards execute on the host thread.
    public bool TryConsume(out Position position,out int currentMilliseconds,out int stopMilliseconds)
    {
        position=default;currentMilliseconds=stopMilliseconds=0;
        if(pending==null||!pending.IsCompleted)return false;
        var result=pending.GetAwaiter().GetResult();pending=null; // Fault/cancel visible.
        if(!Current||lifecycle.Starting||readPass()!=requestedPass)return false;
        var current=Sys4MovieQueryConversion.StoredDoubleMilliseconds(result.CurrentSeconds);
        var stop=Sys4MovieQueryConversion.StoredDoubleMilliseconds(result.StopSeconds);
        position=result;currentMilliseconds=current;stopMilliseconds=stop;return true;
    }
}
}
