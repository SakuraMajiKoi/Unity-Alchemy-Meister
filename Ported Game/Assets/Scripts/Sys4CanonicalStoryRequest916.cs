#nullable enable
using System;
using System.Linq;
namespace Kamidori.Runtime
{
// CurrentSAVE00 and its recorded915one-ack/day1/SC2000 witness. Agent-only
// startup diagnostic;never a normal-user or shipping slot capability.
internal static class Sys4CanonicalStoryRequest916
{
    internal const string Flag="--canonical-original-story916-successor";
    internal const int Slot=0;
    internal const string DatSha256="6f151f39ab641165fe80b6c45107ddf351b674ca52d84e0e2b8ebe41bd6cd073";
    internal const int ExpectedAfterDay=1; //914numericday witness,915bounded continuation;not nativeparity.
    internal static bool Read(string[] args)
    {
        if(!args.Contains(Flag))return false;
        if(args.Contains(Sys4CanonicalStoryRequest911.Flag))throw new ArgumentException("Story916and911are exclusive guarded fixtures.");
        return Sys4CanonicalStoryRequest911.Read(args.Select(x=>x==Flag?Sys4CanonicalStoryRequest911.Flag:x).ToArray());
    }
}
}
