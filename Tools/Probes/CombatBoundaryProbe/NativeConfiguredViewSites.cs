using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeConfiguredViewSites
{
    internal static void Run(IReadOnlyVfs vfs,string output)
    {
        var files=new List<object>();
        foreach(var name in new[]{"BTL.BIN","FIELD.BIN"})
        {
            var data=vfs.ReadAllBytes(name);var script=Sys4ScriptParser.Parse(data);
            var sites=script.Instructions.Where(i=>i.Opcode is 0x229 or 0x22A or 0x22C or 0x22D or 0x22F)
                .Select(i=>new{offset=i.ByteOffset,opcode=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,raw=a.RawValue}).ToArray()}).ToArray();
            files.Add(new{name,sha256=Convert.ToHexString(SHA256.HashData(data)),sites});
        }
        File.WriteAllText(Path.Combine(output,"native-configured-view-sites.json"),JsonSerializer.Serialize(new{status="PASS",files,
            scope="Read-only effective BTL/FIELD native view instruction operands only; no script execution, strings, imagery, audio or future state"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
