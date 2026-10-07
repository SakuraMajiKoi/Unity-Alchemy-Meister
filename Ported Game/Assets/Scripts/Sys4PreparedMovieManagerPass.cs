#nullable enable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kamidori.Scripting
{
// 00411A40 scans ascending movie slots with one captured manager clock.
// An asynchronous backend preserves that traversal across Run acknowledgments.
public sealed class Sys4PreparedMovieManagerPass
{
    // Only submission fields change across the asynchronous continuation.
    // Caller holds the host mutation barrier until this whole pass completes;
    // CompleteStart and canonical ownership publication remain on host thread.
    public static async Task<int> ExecuteAsync(IReadOnlyList<Sys4PreparedMovieLifecycle> owners,
        uint clock,bool eligible)
    {
        var submitted=0;
        foreach(var owner in owners)
        {
            if(!owner.IsCurrent)continue;
            if(owner.AdvanceStart(clock,eligible,false))submitted++;
            if(owner.Starting)
                await owner.StartCompletion!.ConfigureAwait(false);
        }
        return submitted;
    }
    private int next;
    private uint clock;
    private bool eligible;
    private bool active;

    public bool Advance(IReadOnlyList<Sys4PreparedMovieLifecycle> owners, uint now,
        bool hostEligible, Action submitted)
    {
        if (!active) { next=0; clock=now; eligible=hostEligible; active=true; }
        while (next<owners.Count)
        {
            var owner=owners[next];
            if (!owner.IsCurrent)
            {
                if (owner.Retirement==null) owner.Retire(0);
                next++;
                continue;
            }
            owner.CompleteStart();
            if (owner.Starting) return false;
            if (owner.AdvanceStart(clock,eligible)) submitted();
            if (owner.Starting) return false;
            next++;
        }
        active=false;
        return true;
    }
}
}
