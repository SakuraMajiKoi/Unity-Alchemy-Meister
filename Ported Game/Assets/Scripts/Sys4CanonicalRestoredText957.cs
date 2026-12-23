#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
namespace Kamidori.Scripting
{
// The text planner prepares every string that a prepared script can assign to a
// drawn cell. A save also holds strings that no prepared script assigns: a stage's
// own story script sets the objective texts (0x192 into G27B..G280, for example
// SC3530@9D50..9DB4) before the save, and AIM@1300..13B4 draws them afterwards.
// That story script is not part of a restored session. The restored value of every
// drawn string cell is therefore prepared as well, before the first instruction
// runs. Preparation admits text only; no cell, order or pixel changes.
internal sealed partial class Sys4CanonicalSession
{
    internal int[] RestoredText957{get;private set;}=Array.Empty<int>();
    private void PrepareRestoredText957(Sys4CanonicalDirectText direct)
    {
        var banks=DirectBanks.OrderBy(b=>b[0]).ToArray();var starts=new List<uint>();var ends=new List<uint>();
        foreach(var bank in banks)
            if(ends.Count>0&&bank[0]<=ends[ends.Count-1])ends[ends.Count-1]=Math.Max(ends[ends.Count-1],bank[1]);
            else{starts.Add(bank[0]);ends.Add(bank[1]);}
        bool Drawn(uint cell)
        {
            if(DirectGlobals.Contains(cell))return true;
            int at=starts.BinarySearch(cell);if(at<0)at=~at-1;return at>=0&&cell<ends[at];
        }
        // A string that no text profile can take is left out, so that it cannot stop the load: the command that draws it, if one ever does, still refuses it.
        var strings=Core.Vm.CaptureGlobalStrings957(Drawn);var known=strings.Where(Drawable957).ToArray();RestoredTextLeftOut957=strings.Length-known.Length;
        RestoredText957=direct.PrepareStrings(known);
    }
    internal int RestoredTextLeftOut957{get;private set;}
    // The two refusals of Sys4PreparedNativeDirectText that depend on the string alone: a control character, and a double-byte character cut in half.
    internal static bool Drawable957(string text)
    {
        var bytes=Sys4TextEncoding.ShiftJis.GetBytes(text);
        for(int at=0;at<bytes.Length&&bytes[at]!=0;at++)
        {
            byte first=bytes[at];if(first<0x20||first==0x7f)return false;
            if(first>=0x80&&!(first>=0xa0&&first<=0xdf)&&++at>=bytes.Length)return false;
        }
        return true;
    }
}
public sealed partial class Sys4Vm
{
    // An immutable preparation input, in cell order, each value once.
    internal string[] CaptureGlobalStrings957(Func<uint,bool> wanted)
    {
        using var lease=EnterOwnerCapture();var seen=new HashSet<string>(StringComparer.Ordinal);
        return _globalStrings.Where(x=>wanted(x.Key)).OrderBy(x=>x.Key).Select(x=>x.Value??throw new InvalidOperationException("Restored string cell is invalid.")).Where(seen.Add).ToArray();
    }
}
}
