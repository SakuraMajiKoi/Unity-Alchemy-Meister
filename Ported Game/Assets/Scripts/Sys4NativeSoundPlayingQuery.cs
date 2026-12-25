#nullable enable
using System;

namespace Kamidori.Scripting
{
internal interface ISys4NativeSoundPlayingQuery
{
    int Query(int channel);
}
internal interface ISys4RecordedNativeSoundPlayingQuery : ISys4NativeSoundPlayingQuery { }
// Player+2470 of a channel: how often the decoder went back to its start (0048B90A). 0 without a player.
internal interface ISys4NativeSoundLoopQuery968 { int QueryLoops968(int channel); }

//0048ABF0 reads Sound+538, then the 13-entry +5A4 bank and backend+2460.
//0046DE00 routes the wrapped PCM BGM query through this same owner, slot11.
//Providers represent identified live fields; no constructor/readiness is inferred.
internal sealed class Sys4NativeSoundPlayingQuery : ISys4NativeSoundPlayingQuery
{
    private readonly Func<int> disabled538,control408;
    private readonly Func<int,int?> backend2460;
    internal Sys4NativeSoundPlayingQuery(Func<int> disabled538,Func<int> control408,
        Func<int,int?> backend2460)
    {
        this.disabled538=disabled538??throw new ArgumentNullException(nameof(disabled538));
        this.control408=control408??throw new ArgumentNullException(nameof(control408));
        this.backend2460=backend2460??throw new ArgumentNullException(nameof(backend2460));
    }
    public int Query(int channel)
    {
        if(disabled538()!=0)return 0;
        //Native signed negative indexing would read outside the captured bank.
        //Reject unrecovered memory, rather than inventing its value.
        if(channel<0)throw new NotSupportedException("Negative native sound channel has no captured bank owner.");
        if(channel>=13)return 0; //Native logs and returns zero.
        if(control408()==0)return 0;
        return backend2460(channel)??0;
    }
    internal bool QueryWrappedPcmBgm()=>Query(11)!=0;
}
}
