using System;
namespace Kamidori.Scripting
{
// Direct surface44F8A0 clears35598 before45E4E0/460250. This is NOT ADV/scaled layout.
internal static class Sys4NativeDirectTextAdvance
{
    internal static int Resolve(int aspect,int effect,uint character,bool blank,
        short glyphAdvance,short referenceAdvance,int blankExtentMode,int preparedBlankExtent,int requestedSize)
    {
        if((uint)aspect>2||(uint)effect>3||character==0||character>65535)
            throw new NotSupportedException("Native direct text advance requires bounded aspect/effect/character.");
        //45E76A ordinary blanks use configured extent or signed reference/half integer division.
        //460402 decorated blanks use configured extent only for aspect<=1, otherwise requested size.
        if(blank)
        {
            if(blankExtentMode==1&&(effect==0||aspect<=1))return preparedBlankExtent;
            return (effect==0?referenceAdvance:requestedSize)/(character<256?2:1);
        }
        //45E967: plain successful glyph uses its actual signed advance for every direct aspect.
        //460BE3: decorated successful glyph uses actual advance only in mode0.
        if(!blank&&(effect==0||aspect==0))return glyphAdvance;
        //460BF9 /45EA40: native signed313E8 / (word<256 ?2:1), +double0.5 then truncate.
        //Signed-short input makes these half/integer operations exact at x87 PC24.
        return (int)(referenceAdvance/(character<256?2.0:1.0)+0.5);
    }
}
}
