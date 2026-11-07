#nullable enable
using System;
using System.Linq;
namespace Kamidori.Runtime
{
// Authenticated currentSAVE61 from783/908/910,only in a guarded startup test.
// Does not widen the separate normal-user899 origin or shipping slot admission.
internal static class Sys4CanonicalStoryRequest911
{
    internal const string Flag="--canonical-original-story911-callback";
    internal const int Slot=61;
    internal const string DatSha256="834a5366995e20472a51938073e6803c0384234b511d9cb00337490b41c0b8ca";
    internal static bool Read(string[] args)
    {
        if(!args.Contains(Flag))return false;
        var required=new[]{"--canonical-field-development","--canonical-title-development","--canonical-title-restore836-startup-test","--canonical-original-story897","--canonical-diagnostic-quiet"};
        var forbidden=new[]{"--canonical-original-map837","--canonical-original-field855","--canonical-original-workshop873","--canonical-original-story888-construction","--canonical-original-story896-continuation","--canonical-title-restore835-manual","--canonical-title-restore836-legacy-repro","--user-room-presentation700",Sys4UserOriginalStoryPresentation899.Flag,"-batchmode","-nographics"};
        if(args.Count(x=>x==Flag)!=1||required.Any(x=>!args.Contains(x))||forbidden.Any(args.Contains))
            throw new ArgumentException("Story911requires its exclusive guarded rendered startup diagnostic;no manual-user origin.");
        return true;
    }
}
}
