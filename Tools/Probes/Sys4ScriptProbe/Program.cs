using System.Globalization;
using Kamidori.Scripting;

var structuralOnly = args.Length > 0 && args[0] == "--structural";
if (structuralOnly)
    args = args.Skip(1).ToArray();
if (args.Length is < 1 or > 3)
{
    Console.Error.WriteLine("Usage: Sys4ScriptProbe [--structural] <script.bin> [from-offset] [to-offset]");
    return 2;
}

static int ParseOffset(string value) => value.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
    ? int.Parse(value.AsSpan(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture)
    : int.Parse(value, CultureInfo.InvariantCulture);

var path = Path.GetFullPath(args[0]);
var from = args.Length > 1 ? ParseOffset(args[1]) : Sys4Header.Size;
var to = args.Length > 2 ? ParseOffset(args[2]) : int.MaxValue;
var script = Sys4ScriptParser.Parse(File.ReadAllBytes(path));
foreach (var instruction in script.Instructions.Where(item => item.ByteOffset >= from && item.ByteOffset <= to))
{
    if (structuralOnly)
    {
        var structuralArguments = string.Join(", ", instruction.Arguments.Select(argument =>
            $"t{argument.Type}:0x{argument.RawValue:X}"));
        Console.WriteLine($"0x{instruction.ByteOffset:X6}  0x{instruction.Opcode:X3} {instruction.Label,-30} {structuralArguments}");
        continue;
    }
    var arguments = string.Join(", ", instruction.Arguments.Select(argument =>
    {
        var text = $"t{argument.Type}:0x{argument.RawValue:X}";
        return script.TryGetDataString(argument.RawValue, out var value)
            ? $"{text}:\"{value.Replace("\r", "\\r").Replace("\n", "\\n").Replace("\0", "\\0")}" 
            : text;
    }));
    Console.WriteLine($"0x{instruction.ByteOffset:X6}  0x{instruction.Opcode:X3} {instruction.Label,-30} {arguments}");
}

return 0;
