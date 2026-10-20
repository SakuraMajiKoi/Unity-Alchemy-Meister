using System;
using System.IO;
using Kamidori.Runtime;
using UnityEngine;

namespace Kamidori.Editor
{
internal static class CanonicalFrontendUnity557Probe
{
    [Serializable] private sealed class Result
    {
        public string status="PASS",unity=Application.unityVersion;
        public int checks,bytesCompared,publishedFrames;
        public bool gameOwnedGpuOnly=true,productionActivated=false;
        public string scope="Canonical Unity texture staging, orientation/channel bytes and game-owned GPU blit; actual LOGO viewport compared against its pre-Present snapshot. Full publication cost counted in active work. No desktop capture, native pixel/timing or player/frontend acceptance.";
    }
    private static byte[] ReadGpu(Texture2D texture)
    {
        var target=RenderTexture.GetTemporary(texture.width,texture.height,0,RenderTextureFormat.ARGB32);
        var prior=RenderTexture.active;Texture2D read=null;
        try
        {
            Graphics.Blit(texture,target);RenderTexture.active=target;
            read=new Texture2D(texture.width,texture.height,TextureFormat.RGBA32,false,false);
            read.ReadPixels(new Rect(0,0,texture.width,texture.height),0,0,false);read.Apply(false,false);
            return read.GetRawTextureData();
        }
        finally{RenderTexture.active=prior;if(read!=null)UnityEngine.Object.DestroyImmediate(read);RenderTexture.ReleaseTemporary(target);}
    }
    internal static void VerifyPattern(string output)
    {
        var result=new Result();
        void Check(bool yes,string name){result.checks++;if(!yes)throw new InvalidOperationException("Unity557frontend: "+name);}
        // Authored fixture bytes, top row first; asymmetric rows/columns, middle
        // intensity and alpha catch orientation/channel loss independently.
        var source=new byte[]{255,0,0,255,0,255,0,255,0,0,255,255,64,128,192,128,0,0,0,255,255,255,0,255};
        using(var presenter=new Sys4CanonicalUnityPresenter(2,3,bytes=>Buffer.BlockCopy(source,0,bytes,0,source.Length)))
        {
            Check(presenter.CurrentFrame==null,"no undefined initial texture is published");
            presenter.BeforePresent();Check(presenter.CurrentFrame==null,"pending capture remains invisible");presenter.Presented(0,0);
            var texture=presenter.CurrentFrame;
            Check(texture!=null&&presenter.Publication.PublishedFrames==1,"one completed texture published");
            var gpu=ReadGpu(texture);var equal=true;
            for(var y=0;y<3;y++)for(var x=0;x<8;x++)equal&=gpu[(2-y)*8+x]==source[y*8+x];
            Check(equal,"game-owned GPU output equals independent top-down fixture bytes");result.bytesCompared=gpu.Length;
            var first=texture;source[0]=0;source[1]=255;presenter.BeforePresent();
            Check(ReferenceEquals(first,presenter.CurrentFrame),"pending next frame retains previous texture");
            presenter.Presented(0,0);Check(!ReferenceEquals(first,presenter.CurrentFrame)&&presenter.Publication.PublishedFrames==2,"successful upload atomically swaps prepared textures");
            result.publishedFrames=2;
        }
        File.WriteAllText(Path.Combine(output,"canonical-frontend-pattern557.json"),JsonUtility.ToJson(result,true));
    }
    internal static void VerifyViewport(string output,Sys4CanonicalUnityPresenter presenter,byte[] topDown,int width,int height)
    {
        var result=new Result();var texture=presenter.CurrentFrame;
        if(texture==null)throw new InvalidOperationException("Unity557frontend: no actual canonical viewport publication");result.checks++;
        var gpu=ReadGpu(texture);var row=width*4;
        if(gpu.Length!=topDown.Length)throw new InvalidOperationException("Unity557frontend: viewport size differs");result.checks++;
        for(var y=0;y<height;y++)for(var x=0;x<row;x++)
            if(gpu[(height-1-y)*row+x]!=topDown[y*row+x])throw new InvalidOperationException("Unity557frontend: viewport byte differs at "+(y*row+x));
        result.checks++;result.bytesCompared=gpu.Length;result.publishedFrames=presenter.Publication.PublishedFrames;
        File.WriteAllText(Path.Combine(output,"canonical-frontend-viewport557.json"),JsonUtility.ToJson(result,true));
    }
}
}
