#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
namespace Kamidori.Runtime
{
// Separate explicit manual-user origin. Admission is not caller authentication.
// Agent diagnostics must never launch this profile or inspect its output.
internal static class Sys4UserOriginalStoryPresentation899
{
    internal const string Flag="--user-original-story-presentation899";
    internal static bool Read(IEnumerable<string> arguments)
    {
        var args=arguments.ToArray();if(!args.Contains(Flag))return false;
        var required=new[]{"--canonical-field-development","--canonical-title-development","--canonical-title-restore835-manual","--canonical-original-story897"};
        var allowed=new HashSet<string>(required){"--canonical-appends","--canonical-frame-journal"};
        if(args.Contains("--user-room-presentation700")||args.Contains("-batchmode")||args.Contains("-nographics")||
            required.Any(a=>!args.Contains(a))||args.Any(a=>a.StartsWith("--canonical-",StringComparison.Ordinal)&&!allowed.Contains(a)))
            throw new ArgumentException("Original story presentation requires its separate complete manual profile;no diagnostics/captures/automated input.");
        return true;
    }
}
}
