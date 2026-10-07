#nullable enable
using System;
using System.Threading.Tasks;
using Kamidori.Runtime;

namespace Kamidori.Scripting
{
// Prepared research coordinator. No VM opcode, graph loader, audio policy or
// authored wait is supplied here. The host must finish readiness before action.
public sealed class Sys4PreparedMovieEntry
{
    public enum Phase { Prepared, QueryPending, Committing, Committed, Invalidated, Faulted, Retired }
    private readonly Sys4PreparedMovieLifecycle lifecycle;
    private readonly Sys4PreparedMovieQueries queries;
    private bool readyPixels;
    private long queryPass;
    private Task<Sys4PreparedMovieQueries.Position>? requestedQuery;
    public Phase State { get; private set; } = Phase.Prepared;
    public int? DurationMilliseconds { get; private set; }
    public int DurationWriteCount { get; private set; }

    public Sys4PreparedMovieEntry(Sys4PreparedMovieLifecycle lifecycle, Sys4PreparedMovieQueries queries)
    {
        this.lifecycle=lifecycle??throw new ArgumentNullException(nameof(lifecycle));
        this.queries=queries??throw new ArgumentNullException(nameof(queries));
        if(!queries.MatchesLifecycle(lifecycle)||!lifecycle.IsCurrent)
            throw new ArgumentException("Movie entry/query lifecycle sources differ.");
    }

    public bool PublishReadyFrame(Sys4PreparedMovieFrames.Identity key,byte[] pixels)
    {
        if(State!=Phase.Prepared)return false;
        readyPixels=lifecycle.Publish(key,pixels);
        return readyPixels;
    }

    public bool Begin(int flags,int rawDelay)
    {
        if(State!=Phase.Prepared)throw new InvalidOperationException("Movie entry is already submitted or invalid.");
        if(!lifecycle.IsCurrent){State=Phase.Invalidated;return false;}
        if(!readyPixels)throw new InvalidOperationException("Movie entry first picture is not prepared.");
        if(lifecycle.PendingStart||lifecycle.Starting||lifecycle.IsPlaying||queries.Pending!=null)
            throw new InvalidOperationException("Prepared movie entry requires an idle source/query.");
        try
        {
            // Native00421D60 schedules before authored BTL0x23F reads duration.
            if(!lifecycle.Schedule(flags,rawDelay)){State=Phase.Invalidated;return false;}
            State=Phase.QueryPending;
            if(!queries.Submit()){State=Phase.Invalidated;return false;}
            queryPass=queries.RequestedPass;
            requestedQuery=queries.Pending;
            return true;
        }
        catch { State=Phase.Faulted;throw; }
    }

    public bool TryCommitDuration(Action<int> writeDestination)
    {
        if(writeDestination==null)throw new ArgumentNullException(nameof(writeDestination));
        if(State!=Phase.QueryPending)return false;
        if(!lifecycle.IsCurrent||!queries.IsPassCurrent(queryPass)||
            !ReferenceEquals(queries.Pending,requestedQuery))
        {State=Phase.Invalidated;return false;}
        try
        {
            if(!queries.TryConsume(out _,out _,out var stop))
            {
                if(queries.Pending==null||!lifecycle.IsCurrent)State=Phase.Invalidated;
                return false;
            }
            State=Phase.Committing; // Prevent a reentrant second destination write.
            writeDestination(stop); // Caller owns reviewed native destination machinery.
            DurationWriteCount++;
            if(State!=Phase.Committing)return false;
            if(!lifecycle.IsCurrent||!queries.IsPassCurrent(queryPass))
            {State=Phase.Invalidated;return false;}
            DurationMilliseconds=stop;
            State=Phase.Committed;
            return true;
        }
        catch { State=Phase.Faulted;throw; }
    }

    public bool AdvanceStart(uint now,bool hostEligible)
    {
        if(State!=Phase.Committed)return false;
        if(!lifecycle.IsCurrent)
        {State=Phase.Invalidated;return false;}
        // Run may legitimately create a new playback pass. The duration pass
        // guard owns pre-start readiness, not subsequent acknowledgment polls.
        if(!lifecycle.PendingStart)return false;
        if(!queries.IsPassCurrent(queryPass)){State=Phase.Invalidated;return false;}
        if(queries.Pending!=null)throw new InvalidOperationException("Entry start cannot interleave a query.");
        try { return lifecycle.AdvanceStart(now,hostEligible); }
        catch { State=Phase.Faulted;throw; }
    }

    public bool CompleteStart()
    {
        if(State!=Phase.Committed)return false;
        if(!lifecycle.IsCurrent){State=Phase.Invalidated;return false;}
        try { return lifecycle.CompleteStart(); }
        catch { State=Phase.Faulted;throw; }
    }

    public Task Retire(int nativePixelFlags)
    {
        State=Phase.Retired;
        return lifecycle.Retire(nativePixelFlags);
    }
}
}
