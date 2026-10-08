#nullable enable
using System;
using System.Threading;

namespace Kamidori.Scripting
{
internal interface ISys4NativeResourceHandle
{
    uint Seek(int distance, int origin);
    bool Read(byte[] destination, int count, out uint bytesRead);
    bool Close();
}

// One identified resource-manager entry: handle424, saved position428,
// active42C, gate434. Construction/open/catalog/table ownership is separate.
internal sealed class Sys4NativeResourceCursor
{
    private readonly object gate = new object();
    private readonly Action reportInvalidClose;
    private readonly byte[] headerScratch = new byte[4];
    private ISys4NativeResourceHandle? handle;
    internal uint SavedPosition428 { get; private set; }
    internal int Active42C { get; private set; }
    internal bool HandlePresent => handle != null;

    internal Sys4NativeResourceCursor(ISys4NativeResourceHandle? knownHandle, uint knownPosition,
        Action reportInvalidClose)
    {
        handle = knownHandle;
        SavedPosition428 = knownPosition;
        this.reportInvalidClose = reportInvalidClose ?? throw new ArgumentNullException(nameof(reportInvalidClose));
        // This capability adopts an identified inactive entry, not unknown
        // startup bytes or a saved active handle/thread synchronization state.
    }

    internal ISys4NativeResourceHandle Acquire()
    {
        var owned = handle ?? throw new InvalidOperationException("Native resource handle is invalid.");
        Monitor.Enter(gate);
        var priorActive = Active42C;
        Active42C = 1;
        try { owned.Seek(unchecked((int)SavedPosition428), 0); } // Native ignores seek failure.
        catch { Active42C = priorActive; Monitor.Exit(gate); throw; }
        return owned;
    }

    internal int Release()
    {
        var owned = handle ?? throw new InvalidOperationException("Native resource handle is invalid.");
        // Unowned release is outside captured valid lifetime. Reject before
        // output writes rather than inventing native API-error semantics.
        if (!Monitor.IsEntered(gate)) throw new NotSupportedException("Native resource release has no owned entry gate.");
        try { SavedPosition428 = owned.Seek(0, 1); }
        finally { Active42C = 0; Monitor.Exit(gate); }
        return 1;
    }

    internal int Close()
    {
        if (handle == null) { reportInvalidClose(); return 0; }
        if (Active42C != 0) Release();
        handle.Close(); // Native ignores CloseHandle return.
        handle = null;
        SavedPosition428 = 0;
        return 1;
    }

    //0048AF80 acquire/read4/relative rewind4/release. Native short reads use
    // uncaptured stack bytes: complete bytes are mandatory, never zero-fill.
    internal uint ReadKnownHeader()
    {
        var owned = Acquire();
        uint count;
        uint value;
        try
        {
            owned.Read(headerScratch, 4, out count); // BOOL not used by native.
            owned.Seek(-4, 1);
            value = (uint)(headerScratch[0] | headerScratch[1] << 8 |
                headerScratch[2] << 16 | headerScratch[3] << 24);
        }
        catch
        {
            // An owned adapter error cannot strand synchronization storage.
            // This exception path is safety handling, not native equivalence.
            Release();
            throw;
        }
        Release();
        if (count != 4) throw new NotSupportedException("Native audio header includes uncaptured read bytes.");
        return value;
    }
}
}
