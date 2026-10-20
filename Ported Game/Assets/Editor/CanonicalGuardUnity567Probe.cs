using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Kamidori.Editor
{
public static class CanonicalGuardUnity567Probe
{
    [Serializable] private sealed class Result
    {
        public string status="PASS",failure="",unity=Application.unityVersion;
        public int checks;
        public string scope="Unity Mono executes shared synthetic registry pre-resolution and injected movie-cleanup error/dependent-device refusal fixtures. No protected payload, real native failure injection, native rendering, gameplay/performance/default activation or acceptance.";
    }
    public static void Run()
    {
        var result=new Result();var output="";
        try
        {
            var args=Environment.GetCommandLineArgs();var at=Array.IndexOf(args,"-canonicalGuard567Artifacts");
            if(at<0||at+1>=args.Length)throw new InvalidOperationException("Owned artifact path required");
            output=Path.GetFullPath(args[at+1]);var root=Directory.GetParent(Application.dataPath).Parent.FullName;
            if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Output outside workspace");
            CanonicalGuardLifetime567Tests.Run(output);
            result.checks=JsonUtility.FromJson<Result>(File.ReadAllText(Path.Combine(output,"canonical-guard-lifetime567.json"))).checks;
        }
        catch(Exception e){result.status="FAIL";result.failure=e.ToString();Debug.LogException(e);}
        if(output!="")File.WriteAllText(Path.Combine(output,"canonical-guard-unity567.json"),JsonUtility.ToJson(result,true));
        EditorApplication.Exit(result.status=="PASS"?0:1);
    }
}
}
