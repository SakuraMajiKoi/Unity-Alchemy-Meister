#nullable enable
using System;

namespace Kamidori.Scripting
{
internal readonly struct Sys4NativeSoundBufferLock
{
    internal readonly byte[] First;
    internal readonly int Offset, FirstLength, SecondLength;
    internal Sys4NativeSoundBufferLock(byte[] first, int offset, int firstLength, int secondLength)
    { First = first; Offset = offset; FirstLength = firstLength; SecondLength = secondLength; }
}

internal interface ISys4NativeSoundStreamBuffer
{
    int Lock(int offset, int count, out Sys4NativeSoundBufferLock regions);
    int Restore();
    int Unlock(Sys4NativeSoundBufferLock regions);
    void ReportFailure(int result);
}

internal interface ISys4NativeSoundStreamDecoder
{
    int DecodeNext();
    int ReadLength();
    byte[] ReadData();
    void Rewind();
}

//0048B5D0. Called inside the shared bank's native critical-section boundary.
// The contiguous lock capability and decoder byte provenance are explicit;
// missing native memory never becomes a fabricated successful refill.
internal sealed class Sys4NativeSoundStreamRefill
{
    private readonly ISys4NativeSoundStreamBuffer buffer;
    private readonly ISys4NativeSoundStreamDecoder decoder;
    private readonly Sys4NativeSoundBufferPlayback state;
    private readonly byte[] leftover = new byte[0x2000]; // Native44C..244C.
    private readonly int[] positions;
    private readonly byte silence;
    internal int Leftover244C { get; private set; }

    internal Sys4NativeSoundStreamRefill(ISys4NativeSoundStreamBuffer buffer,
        ISys4NativeSoundStreamDecoder decoder, Sys4NativeSoundBufferPlayback state, int sampleBits)
    {
        this.buffer = buffer ?? throw new ArgumentNullException(nameof(buffer));
        this.decoder = decoder ?? throw new ArgumentNullException(nameof(decoder));
        this.state = state ?? throw new ArgumentNullException(nameof(state));
        var bytes = state.BufferBytes444;
        positions = new[] { 0, bytes / 4, unchecked(bytes * 2) / 4, unchecked(bytes * 3) / 4 };
        silence = sampleBits == 8 ? (byte)0x80 : (byte)0;
    }

    internal int Refill(int notification)
    {
        if (state.Drain2458 == 0) { state.Stop(); return 1; }
        // Worker and captured prefill produce0..3; negative native indexing
        // reads uncaptured allocation memory, rather than clamping.
        if ((uint)notification >= 4) throw new NotSupportedException("Uncaptured native notification index.");
        var start = positions[(notification + 3) % 4];
        var count = unchecked(positions[notification] - start);
        if (count < 0) count = unchecked(count + state.BufferBytes444);
        Sys4NativeSoundBufferLock regions;
        for (;;)
        {
            var result = buffer.Lock(start, count, out regions);
            if (result == 0) break;
            if (result != Sys4NativeSoundBufferPlayback.BufferLost)
            { buffer.ReportFailure(result); return 0; }
            var restore = buffer.Restore();
            buffer.ReportFailure(restore); // Native reports Restore even on success.
            if (restore != 0)
            {
                buffer.ReportFailure(restore);
                throw new NotSupportedException("Native lost-Lock Restore failure leaves uncaptured lock outputs.");
            }
        }
        if ((uint)regions.FirstLength <= (uint)count)
        {
            // Native writes the requested count through first pointer, without
            // splitting. Require that exact writable region before touching it.
            if (count < 0 || regions.FirstLength != count || regions.SecondLength != 0 ||
                regions.First == null || regions.Offset < 0 || regions.Offset > regions.First.Length - count)
            {
                buffer.Unlock(regions);
                throw new NotSupportedException("Native refill requires a proven contiguous first lock region.");
            }
            try { Fill(regions.First, regions.Offset, count); }
            catch { buffer.Unlock(regions); throw; } // Release only this owned lock on fail-closed rejection.
        }
        // Native increments even when first length>request skips all copying
        // and even if the subsequent Unlock fails.
        state.Refills2468 = unchecked(state.Refills2468 + 1);
        var unlock = buffer.Unlock(regions);
        if (unlock != 0) { buffer.ReportFailure(unlock); return 0; }
        return 1;
    }

    private void Fill(byte[] destination, int offset, int count)
    {
        if (state.Drain2458 >= 2)
        {
            destination.AsSpan(offset, count).Fill(silence);
            state.Drain2458 = unchecked(state.Drain2458 + 1);
            if (state.Drain2458 > 4) state.Drain2458 = 0;
            return;
        }
        if (Leftover244C > 0)
        {
            var consumed = Math.Min(Leftover244C, count);
            Array.Copy(leftover, 0, destination, offset, consumed);
            Leftover244C -= consumed;
            if (Leftover244C > 0)
            { Array.Copy(leftover, consumed, leftover, 0, Leftover244C); return; }
            offset += consumed; count -= consumed;
        }
        for (;;)
        {
            var status = decoder.DecodeNext();
            if (status != 0 || count != 0)
            {
                var size = decoder.ReadLength();
                var data = decoder.ReadData();
                if (size < 0 || data == null || size > data.Length || size - count > leftover.Length)
                    throw new NotSupportedException("Uncaptured native decoder output allocation.");
                if (size > count)
                {
                    Array.Copy(data, 0, destination, offset, count);
                    Leftover244C = size - count;
                    Array.Copy(data, count, leftover, 0, Leftover244C);
                    return;
                }
                Array.Copy(data, 0, destination, offset, size);
                offset += size; count -= size;
                Leftover244C = 0;
                if (status != 0) continue;
            }
            state.Refills2468 = 0;
            if (state.LoopMode2450 != 0)
            {
                decoder.Rewind();
                state.Loops2470 = unchecked(state.Loops2470 + 1);
                continue;
            }
            destination.AsSpan(offset, count).Fill(silence);
            state.Drain2458 = 2;
            decoder.Rewind();
            return;
        }
    }
}
}
