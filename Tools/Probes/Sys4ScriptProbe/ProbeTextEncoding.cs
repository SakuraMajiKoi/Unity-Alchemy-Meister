using System.Text;

namespace Kamidori.Scripting;

public static class Sys4TextEncoding
{
    public static Encoding ShiftJis { get; } = Create();

    private static Encoding Create()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return Encoding.GetEncoding(932);
    }
}
