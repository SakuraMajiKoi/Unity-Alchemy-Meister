#nullable enable
using System;

namespace Kamidori.Scripting
{
// Calls require the native bank's already-owned synchronization boundary.
// Refill must update this same state from0048B5D0, never from request flags.
internal interface ISys4NativeSoundBufferPlayback
{
    int StopBuffer();
    int SetPositionZero();
    void RewindDecoder();
    int Refill(int notification, Sys4NativeSoundBufferPlayback state);
    int PlayLoopingBuffer();
    int RestoreBuffer();
    void ReportFailure(int hresult);
}

//0048B400 constructor,0048B500 Stop and0048BD20 Start. Explicitly excludes
// buffer construction, stream refill, decoding and persistence. An explicit
// same-bank gate supplies0048B500/BD20 synchronization; absent gate is isolated.
internal sealed class Sys4NativeSoundBufferPlayback
{
    internal const int BufferLost = unchecked((int)0x88780096);
    private readonly ISys4NativeSoundBufferPlayback owner;
    private readonly Sys4NativeSoundBankGate? gate;
    internal int LoopMode2450 { get; private set; }
    internal int Drain2458 { get; set; } = 1;
    internal int Fresh245C { get; private set; } = 1;
    internal int Playing2460 { get; private set; }
    internal int Resume2464 { get; private set; }
    internal int Refills2468 { get; set; }
    internal uint SeekBytes246C { get; private set; }
    internal int Loops2470 { get; set; }
    internal int BufferBytes444 { get; }

    internal Sys4NativeSoundBufferPlayback(ISys4NativeSoundBufferPlayback owner, int bufferBytes,
        Sys4NativeSoundBankGate? gate = null)
    {
        this.owner = owner ?? throw new ArgumentNullException(nameof(owner));
        BufferBytes444 = bufferBytes;
        this.gate = gate; // Explicit same-bank ownership; old fixtures remain isolated.
    }

    internal int Stop()
    {
        var entered = gate?.EnterBuffer() ?? false;
        try { return StopCore(); }
        finally { gate?.LeaveBuffer(entered); }
    }

    private int StopCore()
    {
        Drain2458 = 1; // Written even if physical Stop fails.
        var result = owner.StopBuffer();
        if (result != 0) { owner.ReportFailure(result); return 0; }
        Playing2460 = 0;
        return 1;
    }

    //0048AC50 stores Resume before calling Start with the prior loop mode.
    internal int Resume() { Resume2464 = 1; return Start(LoopMode2450); }

    //0048BD20 consumes this field but its producer remains separately required.
    internal void AdoptKnownSeekBytes(uint bytes) { SeekBytes246C = bytes; }

    internal int Start(int mode)
    {
        var entered = gate?.EnterBuffer() ?? false;
        try { return StartCore(mode); }
        finally { gate?.LeaveBuffer(entered); }
    }

    private int StartCore(int mode)
    {
        if (Fresh245C == 0 && Resume2464 == 0)
        {
            Stop(); // Native ignores failure here and continues.
            var seek = owner.SetPositionZero();
            if (seek != 0) owner.ReportFailure(seek);
            Refills2468 = 0;
            owner.RewindDecoder();
        }
        Fresh245C = 0;
        LoopMode2450 = mode;
        if (Resume2464 == 0)
            for (var notification = 1; notification < 4; notification++)
                owner.Refill(notification, this); // Native ignores refill result.
        if (SeekBytes246C != 0)
        {
            // Native unsigned DIV, followed by signed loop comparison.
            if (BufferBytes444 == 0) throw new DivideByZeroException();
            var limit = unchecked((int)((SeekBytes246C / unchecked((uint)BufferBytes444)) * 4u + 4u));
            var next = unchecked(Refills2468 + 1);
            while (next < limit)
            {
                owner.Refill(next % 4, this);
                next = unchecked(next + 1);
            }
            var seek = owner.SetPositionZero();
            if (seek != 0) owner.ReportFailure(seek);
            SeekBytes246C = 0;
        }
        Resume2464 = 0;
        for (;;)
        {
            var result = owner.PlayLoopingBuffer();
            if (result == 0) { Playing2460 = 1; return 1; }
            owner.ReportFailure(result);
            if (result != BufferLost) return 0;
            var restore = owner.RestoreBuffer();
            if (restore == 0) continue;
            owner.ReportFailure(restore);
            return 0;
        }
    }
}
}
