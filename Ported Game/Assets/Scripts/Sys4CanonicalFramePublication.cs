#nullable enable
using System;

namespace Kamidori.Runtime
{
// Capture while the native backbuffer is still valid. Publish only after the
// existing native Present succeeds; a failed Present never exposes staged bytes.
// The buffer and callbacks belong here; the raster/device remain borrowed.
internal sealed class Sys4CanonicalFramePublication : IDisposable
{
    private readonly byte[] staged;
    private readonly Action<byte[]> capture,publish;
    private bool pending,disposed;
    private Exception? failure;
    internal int PublishedFrames { get; private set; }
    internal Sys4CanonicalFramePublication(int width,int height,Action<byte[]> capture,Action<byte[]> publish)
    {
        if(width<=0||height<=0)throw new ArgumentOutOfRangeException(nameof(width));
        this.capture=capture??throw new ArgumentNullException(nameof(capture));
        this.publish=publish??throw new ArgumentNullException(nameof(publish));
        staged=new byte[checked(width*height*4)];
    }
    private void RequireLive()
    {
        if(disposed)throw new ObjectDisposedException(nameof(Sys4CanonicalFramePublication));
        if(failure!=null)throw new InvalidOperationException("Canonical frame publication previously failed.",failure);
    }
    internal void BeforePresent()
    {
        RequireLive();
        if(pending)throw new InvalidOperationException("Previous canonical capture was not committed by a successful Present.");
        try{capture(staged);pending=true;}catch(Exception e){failure=e;throw;}
    }
    internal void Presented()
    {
        RequireLive();if(!pending)throw new InvalidOperationException("Canonical Present has no staged frame.");
        try{publish(staged);PublishedFrames++;pending=false;}catch(Exception e){failure=e;throw;}
    }
    public void Dispose(){disposed=true;}
}
}
