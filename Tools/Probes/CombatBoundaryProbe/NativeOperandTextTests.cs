using System.Text.Json;
using Kamidori.Scripting;

// Synthetic checks of the 418FF0 integer operand text stages (5585BC/558502 signed decimal, 4181F0 CP932 width expansion)
// against the research workstream's published byte table (codex-response-c5b6b631, R10 table) and an independent
// standard-library oracle (invariant decimal, then the fixed full-width CP932 digit/minus encoding).
internal static class NativeOperandTextTests
{
    internal static void Run(string output)
    {
        var checks = 0; void Check(bool ok, string reason) { checks++; if (!ok) throw new InvalidOperationException("Operand text: " + reason); }
        string Hex(byte[] b) => Convert.ToHexString(b) + "00";
        var table = new (int value, string hex)[] { (0, "824F00"), (-1, "817C825000"), (10, "8250824F00"), (11, "8250825000"), (12, "8250825100"), (13, "8250825200"), (14, "8250825300"), (29, "8251825800"), (53, "8254825200") };
        foreach (var (value, hex) in table) Check(Hex(Sys4NativeOperandText.IntegerBytes(value)) == hex, $"research table {value} -> {hex}");
        byte[] Oracle(int v) { var s = v.ToString(System.Globalization.CultureInfo.InvariantCulture); var o = new List<byte>(); foreach (var c in s) { if (c == '-') { o.Add(0x81); o.Add(0x7C); } else { o.Add(0x82); o.Add((byte)(0x4F + (c - '0'))); } } return o.ToArray(); }
        var rng = new Random(20261013); var samples = new List<int> { int.MinValue, int.MinValue + 1, int.MaxValue, -10, 9, 100, -100, 999999999, -999999999, 1000000000 };
        for (var i = 0; i < 4000; i++) samples.Add(rng.Next(int.MinValue, int.MaxValue));
        foreach (var v in samples) Check(Sys4NativeOperandText.IntegerBytes(v).AsSpan().SequenceEqual(Oracle(v)), $"oracle {v}");
        Check(Sys4NativeOperandText.SignedDecimalAscii(int.MinValue).Length == 11, "INT_MIN needs 11 bytes before NUL (wrapped NEG magnitude)");
        // 4181F0 map over every nonzero byte (R9).
        for (var b = 1; b < 256; b++)
        {
            var got = Sys4NativeOperandText.WidthExpand(new[] { (byte)b });
            (int, int) want = b switch { 0x2B => (0x81, 0x7B), 0x2D => (0x81, 0x7C), 0x23 => (0x81, 0x94), >= 0x30 and <= 0x5A => (0x82, b + 0x1F), >= 0x61 and <= 0x7A => (0x82, b + 0x20), _ => (0x81, 0x48) };
            Check(got.Length == 2 && got[0] == want.Item1 && got[1] == want.Item2, $"width byte {b:X2}");
        }
        var nulRejected = false; try { Sys4NativeOperandText.WidthExpand(new byte[] { 0x31, 0 }); } catch (ArgumentException) { nulRejected = true; }
        Check(nulRejected, "embedded NUL is rejected");
        Check(Sys4NativeOperandText.IntegerText(29) == "２９" && Sys4NativeOperandText.IntegerText(-1)[1] == '１', "CP932 decode yields full-width digits");
        File.WriteAllText(Path.Combine(output, "native-operand-text-tests.json"), JsonSerializer.Serialize(new { status = "PASS", checks, tableRows = table.Length, oracleSamples = samples.Count, minusDecoded = ((int)Sys4NativeOperandText.IntegerText(-1)[0]).ToString("X4"), scope = "Pure 418FF0 integer text stages vs research byte table and independent oracle; not native execution" }));
        Console.WriteLine($"PASS native operand text checks={checks}");
    }
}
