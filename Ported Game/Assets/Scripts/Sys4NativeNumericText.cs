using System;
namespace Kamidori.Scripting
{
//407260/4181F0. Extent is supplied by the recovered selected-font producer.
internal static class Sys4NativeNumericText
{
    internal static int Format(int value, int width, uint flags, int blankExtent, ref int x, byte[] output, byte[] scratch)
    {
        var half = (flags & 0x10000) != 0;
        if (width < 0 || width > (half ? 31 : 15))
            throw new NotSupportedException("Native numeric text width requires separate unsafe-buffer policy recovery.");
        if (output == null || scratch == null || output.Length < 32 || scratch.Length < 32 || ReferenceEquals(output, scratch))
            throw new ArgumentException("Distinct prepared native32-byte output and scratch required.");
        Array.Clear(scratch, 0, 32);
        var plus = false; var reserve = 0; var last = width - 1; var first = 0;
        if (value < 0) { value = unchecked(-value); reserve = 1; last--; }
        else if (value > 0 && (flags & 8) != 0) { plus = true; reserve = 1; last--; }
        else if (value == 0 && (flags & 0x30) != 0)
        { plus = (flags & 0x10) != 0; reserve = 1; last--; }
        for (var i = last; i >= 0; i--)
        {
            if (i == last || value != 0 || (flags & 1) != 0)
            { scratch[i + reserve] = unchecked((byte)('0' + value % 10)); first = i; }
            value /= 10;
        }
        if (reserve == 1) scratch[first] = (byte)(last < 0 ? '#' : plus ? '+' : '-');
        var product = unchecked(blankExtent * first);
        var shift = (flags & 2) != 0 ? product / (half ? 4 : 2) : (flags & 4) != 0 ? 0 : half ? product / 2 : product;
        var origin = unchecked(x + shift); var length = 0;
        for (var i = first; scratch[i] != 0; i++)
        {
            var c = scratch[i];
            if (half) output[length++] = c;
            else
            {
                output[length++] = c >= '0' && c <= 'Z' || c >= 'a' && c <= 'z' ? (byte)0x82 : (byte)0x81;
                output[length++] = c == '-' ? (byte)0x7c : c == '+' ? (byte)0x7b : c == '#' ? (byte)0x94 :
                    c >= '0' && c <= 'Z' ? (byte)(c + 0x1f) : c >= 'a' && c <= 'z' ? (byte)(c + 0x20) : (byte)0x48;
            }
        }
        output[length] = 0; x = origin;
        return length;
    }
}
}
