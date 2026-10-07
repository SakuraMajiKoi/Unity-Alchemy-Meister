using System;
using System.IO;
using Kamidori.Vfs;
using UnityEngine;

namespace Kamidori.Editor
{
public static class NativeSessionSaveProbe
{
    public static void Run()
    {
        var args=Environment.GetCommandLineArgs();var index=Array.IndexOf(args,"-nativeSessionArtifacts");
        if(index<0||index+1>=args.Length)throw new InvalidOperationException("Owned artifact path required");
        var root=Directory.GetParent(Application.dataPath).Parent.FullName;var output=Path.GetFullPath(args[index+1]);
        if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Output outside workspace");
        Directory.CreateDirectory(output);
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        NativeSessionSaveTests.Run(vfs,output);
        Debug.Log("PASS: Unity native session activation and fresh version5 replay");
    }
}
}
