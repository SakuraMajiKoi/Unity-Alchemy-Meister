using System.Security.Cryptography;
using System.Text.Json;
using System.Text;
using Kamidori.Scripting;
using Kamidori.Vfs;
using Kamidori.Runtime;
using Kamidori.Legacy;

// Whitelisted numeric metadata and known font names only. Copied preferences
// are reference evidence, never current installed preferences or defaults.
internal static class NativeStartupNumericFacts
{
    internal static void Run(string workspace,string destination)
    {
        var root=Path.GetFullPath(workspace);var output=Path.GetFullPath(destination);
        if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)||Directory.Exists(output))throw new ArgumentException("Fresh workspace startup facts required");Directory.CreateDirectory(output);
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));var catalog=vfs.ReadAllBytes("SYS4INI.BIN");
        var names=new[]{"ScreenX","ScreenY","ScreenMode","PresentInterval","TextureBit","PixelShader","VirtualFullScreen","VirtualFullScreenType","AspectMode","EnableAntiFont","UseAntiFont","AntiFontLevel","UseProportionalFont","BlankExtentMode","AutoFreeTex","CreateObject"};
        var compiled=new SortedDictionary<string,int?>();foreach(var name in names)compiled.Add(name,Sys4IndexReader.ReadStartupInteger(catalog,name));
        var copyPath=Path.Combine(root,"Original Save Games/神採りアルケミーマイスター/SYS4REG.INI");var copy=File.ReadAllBytes(copyPath);var copied=new SortedDictionary<string,int>();var fonts=new List<object>();var section="";
        foreach(var line in copy.SplitLines()){
            var bytes=TrimAscii(line);if(bytes.Length==0)continue;
            if(bytes[0]=='['&&bytes[^1]==']'){section=Encoding.ASCII.GetString(bytes[1..^1]).ToLowerInvariant();continue;}
            var eq=bytes.IndexOf((byte)'=');if(eq<0)continue;var key=Encoding.ASCII.GetString(bytes[..eq].TrimAscii());var value=bytes[(eq+1)..].TrimAscii();
            if(names.Contains(key,StringComparer.OrdinalIgnoreCase)&&int.TryParse(Encoding.ASCII.GetString(value),out var numeric))copied.Add(section+":"+key,numeric);
            if(section=="message"&&key.Equals("Font",StringComparison.OrdinalIgnoreCase)){
                string? known=null;foreach(var face in new[]{"ＭＳ 明朝","ＭＳ ゴシック"})if(value.SequenceEqual(Sys4TextEncoding.ShiftJis.GetBytes(face)))known=face;
                fonts.Add(new{section,key,knownFamily=known,sha256=Convert.ToHexString(SHA256.HashData(value)),bytes=value.Length});
            }
        }
        var scriptFacts=new List<object>();
        foreach(var name in new[]{"SYSTEM4.BIN","TITLE.BIN","GAMESTART.BIN"}){
            var data=vfs.ReadAllBytes(name);int[]? offsets=null;var supported=true;
            try{offsets=Sys4ScriptParser.Parse(data).Instructions.Where(i=>i.Opcode==9).Select(i=>i.ByteOffset).ToArray();}
            catch(Sys4FormatException){supported=false;}
            scriptFacts.Add(new{script=name,sha256=Convert.ToHexString(SHA256.HashData(data)),parserSupported=supported,resetOffsets=offsets});
        }
        TitleAssetResolver.WorkspaceRoot=root;
        var resetBoundaries=new List<object>();var queryBoundaries=new List<object>();var firstQuery=false;
        var session=new GameSession(vfs){InteractiveMessageWaits=true,TrackNativeInputBanks=true};
        session.PreparedPrologueVmObserver=vm=>vm.BeforeInstruction+=item=>{
            var i=item.Instruction;
            if(i.Opcode==9)resetBoundaries.Add(new{offset=i.ByteOffset,item.ExecutedInstructionCount,beforeFirstQuery=!firstQuery});
            if(i.Opcode==0x216&&!firstQuery){firstQuery=true;queryBoundaries.Add(new{offset=i.ByteOffset,item.ExecutedInstructionCount,slot=MovieEntryReview.Integer(vm,i.Arguments[1]).Value});}
        };
        WorkspaceSaveService.LoadQuick(session,vfs);
        File.WriteAllText(Path.Combine(output,"native-startup-reset-audit318.json"),JsonSerializer.Serialize(new{status="PASS_NUMERIC_REPLAY_AUDIT_ONLY",scriptFacts,resetBoundaries,queryBoundaries,inputs=session.RecordedInputs.Count,rng=session.Prologue!.Vm.RandomState,scope="Reset opcode locations and witnessed reconstructed saved-prefix order only. Static script presence does not prove native branch execution; no native source reset injected."}));
        File.WriteAllText(Path.Combine(output,"native-startup-numeric-facts318.json"),JsonSerializer.Serialize(new{status="PASS_NUMERIC_REFERENCE_FACTS_ONLY",compiled,catalogSha256=Convert.ToHexString(SHA256.HashData(catalog)),copied,copiedFonts=fonts,copiedIniSha256=Convert.ToHexString(SHA256.HashData(copy)),fontConstructor=new{native548=0,native35584=0,native313BC=0,native313D0=0,native35598=0,native355E8=0,scaleXWord=0x3f800000,scaleYWord=0x3f800000},scope="Exact unqualified compiled S4IC numeric keys and whitelisted copied SYS4REG.INI numeric/known font references, plus statically recovered588D0 constructor facts. Copied settings are not current preferences. Native section binding/override order/font startup/history/cache/GDI/save/factory/video/gameplay remain separate. No installed AppData/registry/settings access or unknown text publication."}));
    }
    private static IEnumerable<byte[]> SplitLines(this byte[] data){var from=0;for(int i=0;i<=data.Length;i++)if(i==data.Length||data[i]==10){yield return data.AsSpan(from,i-from).ToArray();from=i+1;}}
    private static ReadOnlySpan<byte> TrimAscii(this ReadOnlySpan<byte> data){int first=0,last=data.Length;while(first<last&&data[first] is 9 or 13 or 32)first++;while(last>first&&data[last-1] is 9 or 13 or 32)last--;return data[first..last];}
}
