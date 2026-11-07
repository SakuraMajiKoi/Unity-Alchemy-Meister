#nullable enable
using System;
using System.IO;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
// Native19D/00428570 ->00416170 asks for resource-table availability, not
// playback admission or a seen flag. Resolve metadata only; never read bytes.
// Keep this narrow query separate from script/image source access guards.
internal sealed class Sys4CanonicalResourceAvailability689
{
 private readonly IReadOnlyVfs metadata;
 internal Sys4CanonicalResourceAvailability689(IReadOnlyVfs vfs){metadata=vfs??throw new ArgumentNullException(nameof(vfs));}
 internal bool Exists(int id)
 {
  try{metadata.ResolveNumeric(id);return true;}
  catch(Exception e)when(e is IOException or ArgumentException or NotSupportedException){return false;}
 }
}
}
