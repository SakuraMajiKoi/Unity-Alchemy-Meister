#nullable enable
using System.Text;
using I18N.CJK;

namespace Kamidori.Scripting
{

// Direct reference keeps Unity's Mono code-page assembly in player builds.
public static class Sys4TextEncoding
{
    public static Encoding ShiftJis { get; } = new CP932();
}
}
