#nullable enable
using System;
using System.Linq;
namespace Kamidori.Runtime
{
// Metadata-only identity of the selected development construction route.
// Sources includes CALLBACK_LOAD as well as the two saved execution frames.
internal static class Sys4CanonicalStoryRestoreProfile891
{
    internal const int Mode=1,SourceId=10225;
    internal const string SourceName="SC1150.BIN";
    internal static void Demand(Sys4NativeLoadPreparation733 preparation)
    {
        if(preparation==null||preparation.SavedMode834!=Mode||preparation.SavedDays834!=0||preparation.Cutoff!=1||
            preparation.RootScriptId!=0||preparation.Sources.Count!=3||
            !Has(17624,"CALLBACK_LOAD.BIN","1ae75a93ef537cb4bfce2e24ff44c53a77f1c45fb88479b2469d0d58d224a49c")||
            !Has(0,"SYSTEM4.BIN","5849e286afea8defe5a8d7612330277433b4636b14f888290e437bde638ba7bf")||
            !Has(SourceId,SourceName,"d96440f43dde560f6942faa54f6262c93e6562a4417799179757b8aeae5d3130"))
            throw new InvalidOperationException("Story construction is outside its pinned original66profile.");
        bool Has(uint id,string name,string hash)=>preparation.Sources.Count(s=>s.Id==id&&s.LogicalId==name&&s.Sha256==hash)==1;
    }
}
}
