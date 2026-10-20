using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Kamidori.Editor
{
public static class CanonicalFrontend576Build
{
    public static void Build()
    {
        var args=Environment.GetCommandLineArgs();var at=Array.IndexOf(args,"-canonicalFrontend576Build");if(at<0||at+1>=args.Length)throw new BuildFailedException("Owned build path required");
        var target=Path.GetFullPath(args[at+1]);var root=Directory.GetParent(Application.dataPath).Parent.FullName;
        var owned=Path.GetFullPath(Path.Combine(root,"Tools/Artifacts/Frontend576"))+Path.DirectorySeparatorChar;
        if(!target.StartsWith(owned,StringComparison.OrdinalIgnoreCase)||Path.GetFileName(target)!="KamidoriPort.exe"||Path.GetFileName(Path.GetDirectoryName(target))!="Build"||Directory.Exists(Path.GetDirectoryName(target))||File.Exists(target))throw new BuildFailedException("Fresh dedicated frontend test build directory required");
        var development=Array.IndexOf(args,"-canonicalFieldDevelopmentBuild")>=0;
        // No BuildOptions.Development: it opens a Unity player-connection socket (TCP/UDP multicast) that
        // raises a firewall prompt per fresh build path. Nothing reads isDevelopmentBuild; logs keep method names.
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {scenes=new[]{"Assets/Scenes/Bootstrap.unity"},locationPathName=target,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
        if(report.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("Isolated frontend player build failed: "+report.summary.result+", errors="+report.summary.totalErrors);
        if(development)
        {
            using var marker=new StreamWriter(new FileStream(Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(target)),"build-success649.txt"),FileMode.CreateNew));
            marker.WriteLine("result=Succeeded");marker.WriteLine("editor="+Application.unityVersion);marker.WriteLine("target="+target);
        }
    }
}
}
