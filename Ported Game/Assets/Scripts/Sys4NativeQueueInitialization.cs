#nullable enable
using System;

namespace Kamidori.Scripting
{
// Native00486D67..00486E8D: sticky effect handles, before any command visit.
// Resource compilation belongs to prepared host; failure reports then aborts.
internal sealed class Sys4NativeQueueInitialization
{
    internal int AlphaResource {get;private set;}
    internal bool BlurReady {get;private set;}
    internal Sys4NativeQueueInitialization(int alphaResource,bool blurReady)
    {AlphaResource=alphaResource;BlurReady=blurReady;}
    internal bool Prepare(int queueCount,int shaderLevel,Func<int,bool> createResource)
    {
        if(queueCount==0)return true;
        if(AlphaResource==0&&shaderLevel>=1)
        {
            var resource=shaderLevel<2?200:201;
            if(!createResource(resource))return false;
            AlphaResource=resource;
        }
        if(!BlurReady&&shaderLevel>1)
        {
            if(!createResource(203))return false;
            BlurReady=true;
        }
        return true;
    }
}
}
