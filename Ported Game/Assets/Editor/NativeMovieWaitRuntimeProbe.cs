using System;
using System.IO;
using System.Threading.Tasks;
using Kamidori.Vfs;
using UnityEngine;

namespace Kamidori.Editor
{
public static class NativeMovieWaitRuntimeProbe
{
    public static void Run()
    {
        var args=Environment.GetCommandLineArgs();var index=Array.IndexOf(args,"-nativeMovieArtifacts");
        if(index<0||index+1>=args.Length)throw new InvalidOperationException("Owned artifact path required");
        var root=Directory.GetParent(Application.dataPath).Parent.FullName;var output=Path.GetFullPath(args[index+1]);
        if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Output outside workspace");
        Directory.CreateDirectory(output);
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var helper=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeMovieControls172/Native/x86/movie_graph_probe.exe");
        Task.Run(()=>NativeMovieWaitRuntimeTests.Run(vfs,helper,output)).GetAwaiter().GetResult();
        Debug.Log("PASS: Unity64 owned muted movie native wait and forced ordered completion");
    }
}
}
