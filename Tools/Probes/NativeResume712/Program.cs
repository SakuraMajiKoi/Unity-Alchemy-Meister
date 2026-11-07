using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Fixed general engine callback only. No child script resolution, instruction
// execution, protected scene selection, rendering, string/voice/text output.
try
{
string workspace=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[1]);
Directory.CreateDirectory(output);
if(args.Length==3&&args[2]=="--ae-marker")
{
    // Owned instructions only: never run a game script in this branch.
    var ownedHeader=new byte[60];"SYS4433"u8.CopyTo(ownedHeader);ownedHeader[0x20]=0x1c;
    var ownedScript=new Sys4Script(Sys4Header.Parse(ownedHeader),new[]{
        new Sys4Instruction(60,0xae,"owned resume probe",Array.Empty<Sys4Argument>()),
        new Sys4Instruction(64,2,"owned return",Array.Empty<Sys4Argument>())},68);
    var vm=new Sys4Vm();vm.StartRootScript(ownedScript,"OWNED-AE712.BIN");vm.StepFrame(1);
    var marker=new{status=vm.EntryControlState.Progress==1?"PASS_SCOPED":"FAIL_NATIVE_MARKER",actual=vm.EntryControlState.Progress,expected=1,vm.ControlTransferState.ResumeProbeCount,scope="Owned numeric opcode0xAE with no pending load. Native416F10 unconditionally writes current progress1 before pending-load check."};
    File.WriteAllText(Path.Combine(output,"marker.json"),JsonSerializer.Serialize(marker,new JsonSerializerOptions{WriteIndented=true}));
    if(marker.actual!=marker.expected)throw new InvalidDataException($"Native0xAE progress mismatch: actual={marker.actual}, expected={marker.expected}");
    Console.WriteLine("PASS_SCOPED owned native0xAE marker");return;
}
var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(workspace,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
var entry=vfs.Resolve("CALLBACK_LOAD.BIN");byte[] bytes=entry.ReadAllBytes();
string hash=Convert.ToHexString(SHA256.HashData(bytes));
string readable=Path.Combine(workspace,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/CALLBACK_LOAD.TXT");
string expected=File.ReadLines(readable).Take(2).SelectMany(line=>Regex.Matches(line,@"\b[0-9A-Fa-f]{64}\b").Select(m=>m.Value)).Single();
if(!hash.Equals(expected,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Effective callback differs from retained Readable source.");
var script=Sys4ScriptParser.Parse(bytes);
var report=new{status="PASS_SCOPED_NUMERIC_AUDIT",sourceSha256=hash,entry.LogicalId,bytes=bytes.Length,instructions=script.Instructions.Select(i=>new{i.ByteOffset,i.WordOffset,i.Opcode,arguments=i.Arguments.Select(a=>new{a.Type,a.RawValue}).ToArray()}).ToArray(),scope="Exact effective CALLBACK_LOAD matches retained Readable BIN hash. Numeric opcode/operand metadata only; strings omitted, no execution/child resolution/protected content/render/live adoption."};
File.WriteAllText(Path.Combine(output,"callback.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine($"PASS_SCOPED source={hash} instructions={script.Instructions.Count}; numeric metadata only");
}
catch(Exception error)
{
    Console.Error.WriteLine(error);Environment.ExitCode=1;
}
