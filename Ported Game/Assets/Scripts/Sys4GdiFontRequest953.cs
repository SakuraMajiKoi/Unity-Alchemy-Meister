#nullable enable
using System;

namespace Kamidori.Scripting
{
// 953: keeps the engine's glyph queries independent of text that other programs draw.
// Windows keeps one realized font per face, size, weight and transform for all
// programs. A query on an information DC (the native 4588D0 CreateICA("DISPLAY")
// owner) takes the newest one, also when another program made it for ClearType
// text, and then returns other outlines, boxes and bitmaps. A full turn of
// lfEscapement is the same direction with the same answers, but Windows does
// not share the upright realization with it. Host request only: every
// recorded LOGFONTA, metric, extent and glyph stays the native record.
// A really rotated record keeps its own request; the full turn does not separate it.
// Evidence: Tools/Artifacts/Save953/Glyph953.
internal static class Sys4GdiFontRequest953
{
    internal const int FullTurn=3600; // LOGFONT escapement unit is 0.1 degree
    internal static byte[] Separate(byte[] logFont)
    {
        if(logFont==null||logFont.Length!=60)throw new ArgumentException("Native LOGFONTA requires 60 bytes.");
        var request=(byte[])logFont.Clone();
        if(BitConverter.ToInt32(request,8)==0){request[8]=unchecked((byte)FullTurn);request[9]=(byte)(FullTurn>>8);}
        return request;
    }
}
}
