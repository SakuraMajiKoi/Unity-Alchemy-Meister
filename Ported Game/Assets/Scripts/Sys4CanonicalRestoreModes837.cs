#nullable enable
using System;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;
namespace Kamidori.Runtime
{
// Source-proven mode/idle pairs from CanonicalMap681 and the Town829 route.
// These identify supported development outcomes, never general slot admission.
internal static class Sys4CanonicalRestoreModes837
{
    internal const int Map=2,Town=3,Field855=4; // SYSTEM4 eqG0,4@1BD0 ->FIELD@1C08;854raw42case audit.
    internal const int Workshop871=6; // SYSTEM4@1C58/STUDIO17736;870authenticated original32raw audit.
    internal static bool Supported(int mode)=>mode==Sys4CanonicalStoryRestoreProfile891.Mode||mode==Map||mode==Town||mode==Field855||mode==Workshop871;
    internal static string Source855(int mode)=>mode switch{Sys4CanonicalStoryRestoreProfile891.Mode=>Sys4CanonicalStoryRestoreProfile891.SourceName,Map=>"ALLMAP.BIN",Town=>"TOWN.BIN",Field855=>"FIELD.BIN",Workshop871=>"STUDIO.BIN",_=>throw new NotSupportedException("Restored source mode is not admitted.")};
    internal static bool Ready(int mode,Sys4VmTrace trace,string? storySource907=null)=>mode==Sys4CanonicalStoryRestoreProfile891.Mode
        ?trace.ActiveScriptName==(storySource907??Sys4CanonicalStoryRestoreProfile891.SourceName)&&
            (trace.StopOpcode==0x6E&&trace.StopLabel is "native-timed-text-requested" or "native-timed-text-pending"||
             trace.StopOpcode==0x72&&trace.StopLabel is "native-message-wait-requested" or "native-message-wait-pending")
        :mode==Map
        ?trace.ActiveScriptName=="ALLMAP.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,0x1CB0)
        :mode==Town?trace.ActiveScriptName=="TOWN.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,0xBAC)
        :mode==Field855?trace.ActiveScriptName=="FIELD.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,0x5284)
        :mode==Workshop871&&trace.ActiveScriptName=="STUDIO.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,0x10C0);
    internal static bool Ready(Sys4NativeLoadPreparation733 preparation,Sys4VmTrace trace)
    {
        int mode=RequireSaved(preparation);
        return Ready(mode,trace,mode==Sys4CanonicalStoryRestoreProfile891.Mode?Sys4CanonicalStoryRestoreProfile907.Demand(preparation).Source.Name:null);
    }
    internal static int RequireSaved(Sys4NativeLoadPreparation733 preparation)
    {
        if(preparation==null||!preparation.SavedMode834.HasValue||!Supported(preparation.SavedMode834.Value)||
            preparation.Sources.Count==0)
            throw new NotSupportedException("Restored development mode/source pair is not admitted.");
        if(preparation.SavedMode834==Sys4CanonicalStoryRestoreProfile891.Mode)Sys4CanonicalStoryRestoreProfile907.Demand(preparation);
        else if(preparation.Sources[preparation.Sources.Count-1].LogicalId!=Source855(preparation.SavedMode834.Value))
            throw new NotSupportedException("Restored development mode/source pair is not admitted.");
        return preparation.SavedMode834.Value;
    }
}
}
