#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
namespace Kamidori.Scripting
{
// Explicit manual-user profile; never an agent diagnostic or capture profile.
// This is command admission, not authentication of who launches a process.
internal static class Sys4UserRoomPresentation700
{
 internal const string Flag="--user-room-presentation700";
 internal static bool Read(IEnumerable<string> arguments)
 {
  var args=arguments.ToArray();if(!args.Contains(Flag))return false;
  var allowed=new HashSet<string>{"--canonical-field-development","--canonical-title-development","--canonical-appends","--canonical-room689","--canonical-appendix691","--canonical-gallery693","--canonical-replay696","--canonical-replay-playback698","--canonical-frame-journal"};
  if(args.Any(a=>a.StartsWith("--canonical-",StringComparison.Ordinal)&&!allowed.Contains(a)))
   throw new ArgumentException("Manual Room presentation cannot run diagnostics, report captures or automated input");
  foreach(var required in allowed.Where(a=>a!="--canonical-appends"&&a!="--canonical-frame-journal"))
   if(!args.Contains(required))throw new ArgumentException("Manual Room presentation requires its complete explicit Room profile");
  if(args.Contains("-batchmode")||args.Contains("-nographics"))throw new ArgumentException("Manual presentation requires user-owned interactive playback");
  return true;
 }
}
}
