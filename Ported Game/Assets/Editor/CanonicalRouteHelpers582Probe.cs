using System;
using System.IO;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using UnityEditor;
using UnityEngine;

namespace Kamidori.Editor
{
public static class CanonicalRouteHelpers582Probe
{
    public static void Run()
    {
        try
        {
            var assembly=typeof(GameSession).Assembly;
            if(typeof(RouteTrace).Assembly!=assembly||typeof(CanonicalFieldBattleRoute).Assembly!=assembly||typeof(CanonicalRoutePass570).Assembly!=assembly)
                throw new InvalidOperationException("Shared route helpers must belong to the same runtime assembly as GameSession.");
            var args=Environment.GetCommandLineArgs();var at=Array.IndexOf(args,"-canonicalRetirement580Artifacts");
            if(at<0||at+1>=args.Length)throw new InvalidOperationException("Owned582artifact directory required.");
            var output=Path.GetFullPath(args[at+1]);var root=Directory.GetParent(Application.dataPath).Parent.FullName;
            if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Output outside workspace.");
            using(var file=new FileStream(Path.Combine(output,"route-helper-assembly582.json"),FileMode.CreateNew))
            using(var writer=new StreamWriter(file))writer.Write("{\"status\":\"PASS\",\"checks\":3,\"assembly\":\""+assembly.GetName().Name+"\",\"scope\":\"Shared pure helper runtime assembly availability, not actual standalone route execution.\"}");
            CanonicalRetirement580Probe.Run();
        }
        catch(Exception failure){Debug.LogException(failure);EditorApplication.Exit(1);}
    }
}
}
