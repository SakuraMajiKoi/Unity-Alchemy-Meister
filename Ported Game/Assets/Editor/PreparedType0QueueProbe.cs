using System;
using System.IO;
using System.Linq;
using Kamidori.Legacy;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEngine;

namespace Kamidori.Editor
{
public static class PreparedType0QueueProbe
{
    private sealed class NoAssets : IReadOnlyVfs
    {
        public bool TryResolve(string id,out VfsEntry entry){throw new InvalidOperationException("Unexpected fixture asset lookup");}
        public VfsEntry Resolve(string id)=>throw new InvalidOperationException("Unexpected fixture asset lookup");
        public VfsEntry ResolveNumeric(int id)=>throw new InvalidOperationException("Unexpected fixture asset lookup");
        public byte[] ReadAllBytes(string id)=>throw new InvalidOperationException("Unexpected fixture asset lookup");
    }
    [Serializable] private sealed class Report
    {
        public string status="PASS",scope="Exact Unity64-bit Mono prepared type0 D3D9 worker plus renderer target publication; synthetic inputs, not full manager/native-video/gameplay acceptance";
        public int compositions,pixelComparisons;
    }
    public static void Run()=>RunOwned(false);
    public static void RunRange()=>RunOwned(true);
    public static void RunFrame()=>RunOwned(true,true);
    private static void RunOwned(bool rangePass,bool framePass=false)
    {
        //Timing isolation:the Editor prewarms an out-of-process import worker whose domain reload overlapped the warm timing loops
        //(failures 65e67edb1c605915a3e489bf/ee8bc022dab421a798e6464a). This owned batch run needs no imports;restore the user's setting afterwards.
        var desiredWorkers=UnityEditor.AssetDatabase.DesiredWorkerCount;
        UnityEditor.AssetDatabase.DesiredWorkerCount=0;UnityEditor.AssetDatabase.ForceToDesiredWorkerCount();
        try{RunOwnedIsolated(rangePass,framePass);}
        finally{UnityEditor.AssetDatabase.DesiredWorkerCount=desiredWorkers;}
    }
    private static void RunOwnedIsolated(bool rangePass,bool framePass)
    {
        var args=Environment.GetCommandLineArgs();var index=Array.IndexOf(args,"-queueHostArtifacts");
        if(index<0||index+1>=args.Length)throw new InvalidOperationException("Owned artifact path required");
        var root=Directory.GetParent(Application.dataPath).Parent.FullName;var output=Path.GetFullPath(args[index+1]);
        if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Output outside workspace");
        Directory.CreateDirectory(output);
        PreparedType0QueueHostTests.Run(root,Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeQueueClockWorker196StateOracle"),output,rangePass,framePass);
        var report=new Report();
        for(var level=0;level<3;level++)
        {
            var rgba=File.ReadAllBytes(Path.Combine(output,"level-"+level+"-settled.rgba"));
            var render=new Sys4RenderState();render.CreateTexture(70,256,1,1);var bank=new Sys4NativeTargetPixelBank(render);var token=bank.Acquire(70);
            if(!bank.Publish(token,rgba)||!bank.PublishToRenderer(bank.Acquire(70)))throw new InvalidOperationException("Completed target publication rejected");
            render.Draw(700,70,0,0,256,1,0,0);var background=new Color32(17,31,47,255);
            var inherited=Enumerable.Repeat(background,256).ToArray();var expected=new Color32[256];
            for(var x=0;x<256;x++){var at=x*4;var a=rgba[at+3];expected[x]=new Color32((byte)((rgba[at]*a+17*(255-a))/255),(byte)((rgba[at+1]*a+31*(255-a))/255),(byte)((rgba[at+2]*a+47*(255-a))/255),255);}
            var result=Sys4RenderPreview.Compose(new NoAssets(),render,256,1,inheritedBackbuffer:inherited);
            try{if(result.MissingLayerCount!=0||!result.Texture.GetPixels32().SequenceEqual(expected))throw new InvalidOperationException("Unity completed target composition differs");report.compositions++;report.pixelComparisons+=256;}
            finally{UnityEngine.Object.DestroyImmediate(result.Texture);}
        }
        File.WriteAllText(Path.Combine(output,"unity-type0-queue-host.json"),JsonUtility.ToJson(report,true));
        if(framePass)NativeConfiguredViewProbe.RunAtOutput(root,output);
        Debug.Log("PASS: Unity prepared queue host and renderer publication");
    }
}
}
