#nullable enable
using System;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
internal static class Sys4CanonicalCostProfile917
{
    internal static bool Read(string[] args,int? mode,bool user)
    {
        if(!args.Contains(Sys4VmFrameCostProbe902.Flag))return false;
        bool map=mode==Sys4CanonicalRestoreModes837.Map&&args.Contains("--canonical-original-map837")&&!args.Contains(Sys4CanonicalStoryRequest916.Flag);
        bool successor=mode==Sys4CanonicalStoryRestoreProfile891.Mode&&Sys4CanonicalStoryRequest916.Read(args)&&!args.Contains("--canonical-original-map837");
        if(user||(!map&&!successor)||!args.Contains("--canonical-title-restore790-test")||!args.Contains("--canonical-title-restore836-startup-test")||!args.Contains("--canonical-field-report"))
            throw new ArgumentException("Cost902requires an exclusive guarded originalMap or original00successor test/report profile.");
        return true;
    }
}
}
