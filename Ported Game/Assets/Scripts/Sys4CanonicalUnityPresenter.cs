#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using Kamidori.Scripting;
using UnityEngine;

namespace Kamidori.Runtime
{
// Unity consumes the already composed canonical backbuffer. This does not run a
// second compositor, read assets, advance the VM/clock or change native targets.
// Point/clamp RGBA32 without mipmaps/sRGB override matches the existing Unity
// preview texture policy. Both textures/buffers are prepared before live work.
internal sealed class Sys4CanonicalUnityPresenter : IDisposable
{
    private Texture2D front,back;
    private readonly int width,height,rowBytes;
    private readonly byte[] bottomUp;
    private bool disposed;
    internal Sys4CanonicalFramePublication Publication { get; }
    internal Texture2D? CurrentFrame=>!disposed&&Publication.PublishedFrames>0?front:null;
    internal Sys4CanonicalUnityPresenter(int width,int height,Action<byte[]> capture)
    {
        if(width<=0||height<=0)throw new ArgumentOutOfRangeException(nameof(width));
        if(capture==null)throw new ArgumentNullException(nameof(capture));
        this.width=width;this.height=height;rowBytes=checked(width*4);
        bottomUp=new byte[checked(rowBytes*height)];
        Publication=new Sys4CanonicalFramePublication(width,height,capture,Upload);
        Texture2D Create()=>new Texture2D(width,height,TextureFormat.RGBA32,false,false)
            {name="SYS4 canonical presented backbuffer",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        front=Create();try{back=Create();}catch{Destroy(front);throw;}
    }
    private void Upload(byte[] topDown)
    {
        for(var y=0;y<height;y++)Buffer.BlockCopy(topDown,y*rowBytes,bottomUp,(height-1-y)*rowBytes,rowBytes);
        back.LoadRawTextureData(bottomUp);back.Apply(false,false);
        // The visible texture changes only after the full upload succeeds.
        var previous=front;front=back;back=previous;
    }
    // Exact hook signatures for the existing device boundary. Timing callers
    // must include capture/flip/upload in active frame work, never diagnostic exclusion.
    internal void BeforePresent()=>Publication.BeforePresent();
    internal void Presented(long beforeTicks,long presentTicks)=>Publication.Presented();
    private static void Destroy(Texture2D texture)
    {if(Application.isPlaying)UnityEngine.Object.Destroy(texture);else UnityEngine.Object.DestroyImmediate(texture);}
    public void Dispose()
    {
        if(disposed)return;disposed=true;Publication.Dispose();Destroy(front);Destroy(back);
    }
}
}
#endif
