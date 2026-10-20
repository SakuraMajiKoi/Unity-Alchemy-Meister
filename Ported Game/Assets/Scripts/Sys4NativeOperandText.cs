#nullable enable
using System;

namespace Kamidori.Scripting
{

// Integer-to-text stages of the generic SYSTEM4 string operand reader (418FF0 tags 0/3/6/9/12; the
// 425750 object resolver shares them). 5585BC/558502 emit signed32 radix-10 ASCII with a minus sign
// and the INT_MIN magnitude wrapped through NEG; 4181F0 then expands that ASCII in place into two-byte
// CP932 text. Evidence: codex-response-eafc54ad/0d8b4fe1/c5b6b631 (R8/R9/R10 notes). Float operand
// text (407AB0 "%lf") is not recovered and is deliberately absent.
public static class Sys4NativeOperandText
{
    // 558502 with capacity 1024 and radix 10 (the only reader arguments): sign, unsigned DIV digits, NUL.
    public static byte[] SignedDecimalAscii(int value)
    {
        var magnitude = unchecked((uint)value);
        var negative = value < 0;
        if (negative) magnitude = unchecked(0u - magnitude);
        Span<byte> digits = stackalloc byte[10];
        var count = 0;
        do { digits[count++] = (byte)(0x30 + magnitude % 10); magnitude /= 10; } while (magnitude != 0);
        var result = new byte[(negative ? 1 : 0) + count];
        var o = 0;
        if (negative) result[o++] = 0x2D;
        for (var i = count - 1; i >= 0; i--) result[o++] = digits[i];
        return result;
    }

    // 4181F0 byte map over every nonzero byte (536 prepared cases): + 817B, - 817C, # 8194,
    // 30..5A -> 82,b+1F; 61..7A -> 82,b+20; any other nonzero byte -> 8148.
    public static byte[] WidthExpand(ReadOnlySpan<byte> ascii)
    {
        var result = new byte[ascii.Length * 2];
        for (var i = 0; i < ascii.Length; i++)
        {
            var b = ascii[i];
            if (b == 0) throw new ArgumentException("4181F0 input ends at its first NUL.", nameof(ascii));
            (byte lead, byte trail) pair = b switch
            {
                0x2B => (0x81, 0x7B),
                0x2D => (0x81, 0x7C),
                0x23 => (0x81, 0x94),
                >= 0x30 and <= 0x5A => (0x82, (byte)(b + 0x1F)),
                >= 0x61 and <= 0x7A => (0x82, (byte)(b + 0x20)),
                _ => (0x81, 0x48)
            };
            result[i * 2] = pair.lead; result[i * 2 + 1] = pair.trail;
        }
        return result;
    }

    public static byte[] IntegerBytes(int value) => WidthExpand(SignedDecimalAscii(value));

    public static string IntegerText(int value) => Sys4TextEncoding.ShiftJis.GetString(IntegerBytes(value));
}
}
