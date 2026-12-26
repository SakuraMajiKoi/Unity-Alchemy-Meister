#nullable enable
namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeAdvText
{
    // 00460250 @0046036B..004603FC sends 20 and the full-width blank 8140 to 00460402: no cache lookup, no 51B70 and no GetGlyphOutlineA.
    // The extent taken there (313D0<=1 and the switch 575434: 404DA0, otherwise 313D4 or half of it) only moves the by-value pen of
    // that call, which the callers discard. So neither unit has a packet. What 8140 keeps from its two bytes is in the callers:
    // 0045B710 and 00456490 select font 44C, advance by the whole (short)313E8 (0045BFBB, 004574BE) and skip the 52320 rebuild
    // (0045BF51, 00457480). The wrap exceptions 8141, 8142 and 8176 (0045B9F1) do not include it.
    private static bool DrawsNothing970(uint unit)=>unit is 0x20 or 0x8140;
}
}
