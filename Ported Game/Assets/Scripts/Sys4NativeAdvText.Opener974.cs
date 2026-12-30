#nullable enable
namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeAdvText
{
    // 00460250 @004609AB..004609EA, 00460A41: an opening bracket (0045C560 == 1) of a proportional face under 313D0 == 1 and 35598 != 0:
    //   trunc((unsigned)313D8 * scale + 0.5) - GLYPHMETRICS.gmptGlyphOrigin.x [EDI+8] - gmBlackBoxX [EDI] + x
    // The blit adds the origin again, so its ink ends at the right edge of the box, beside the text that it opens.
    // 313D8 is gmBlackBoxX of the reference glyph 8C83: 0044FE00 @0044FF17..0044FF2E writes it, called only by 00452320 @00452362..00452376, that is
    // with every rebuild and for the size and weight of the state in use. The prepared layout of the state holds it (packet word 316).
    private int Opener974(Sys4PreparedNativeFontNode node,Sys4PreparedNativeFont.Glyph glyph,int x)
    {
        var box=Ftol((double)unchecked((uint)node.Layout.ReadIntReferenceBox())*f38+0.5);
        return unchecked(box-glyph.OriginX-glyph.Width+x);
    }
}
}
