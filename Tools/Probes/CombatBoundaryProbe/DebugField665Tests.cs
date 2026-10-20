using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 665 Debug Field Map entry: effective TITLE/DEBUGMAP/DEBUGMAP2 identity against the Readable listings, the source contract
// (selection dispatch, Exit 0x001 before the unreachable Debug Menu, branch only named by that menu, authored FIELD selection),
// and the VM's one-shot development branch redirect on synthetic scripts. Numeric checks only.
internal static class DebugField665Tests
{
    private static byte[] Script(params uint[] words)
    {
        var b=new byte[60+words.Length*4];Encoding.ASCII.GetBytes("SYS4433").CopyTo(b,0);
        void Put(int at,uint v)=>BitConverter.GetBytes(v).CopyTo(b,at);
        Put(0x20,0x1c);foreach(var at in new[]{0x28,0x30,0x38})Put(at,(uint)words.Length);
        for(var n=0;n<words.Length;n++)Put(60+n*4,words[n]);return b;
    }
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);
        var checks=0;void Check(bool value,string why){checks++;if(!value)throw new Exception("DebugField665: "+why);}
        bool Refused(Action a){try{a();return false;}catch(InvalidOperationException){return true;}}
        var plain=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(plain).Guard(plain);
        var pins=new List<object>();var s=new Dictionary<int,Sys4ResolvedScript>();
        foreach(var (id,relative) in new[]{(17733,"ENG_Patched/patch/TITLE.bin"),(17742,"ALF_ORIGINAL/DATA1/DEBUGMAP.BIN"),(17745,"ALF_ORIGINAL/DATA1/DEBUGMAP2.BIN")})
        {
            var entry=vfs.ResolveNumeric(id);var bytes=entry.ReadAllBytes();var hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files",relative)))).ToLowerInvariant()==hash,"effective/Readable identity "+id);
            pins.Add(new{id,logical=entry.LogicalId,sha256=hash});s[id]=new Sys4ResolvedScript(id,entry.LogicalId,Sys4ScriptParser.Parse(bytes));
        }
        Sys4CanonicalDebugFieldEntry.ValidateSource(s[17733],s[17742],Sys4CanonicalDebugFieldEntry.Variant.Dungeon);checks++;
        Sys4CanonicalDebugFieldEntry.ValidateSource(s[17733],s[17745],Sys4CanonicalDebugFieldEntry.Variant.DungeonShina);checks++;
        Check(Refused(()=>Sys4CanonicalDebugFieldEntry.ValidateSource(s[17733],s[17745],Sys4CanonicalDebugFieldEntry.Variant.Dungeon)),"variant/script mismatch refused");
        Check(Refused(()=>Sys4CanonicalDebugFieldEntry.ValidateSource(s[17742],s[17742],Sys4CanonicalDebugFieldEntry.Variant.Dungeon)),"wrong TITLE identity refused");
        // Redirect: G[1]=1; exit@0x50; G[2]=2 @0x54; exit.
        var words=new uint[]{0x55,3,1,0,1, 2, 0x55,3,2,0,2, 2};
        Sys4Vm Fresh(out Sys4Script script){var vm=new Sys4Vm();script=Sys4ScriptParser.Parse(Script(words));vm.StartRootScript(script,"OWNED.BIN");return vm;}
        int G(Sys4Vm vm,uint key)=>vm.TryGetGlobalInteger(key,out var v)?v:0;
        {
            var vm=Fresh(out var script);var t=vm.StepFrame(1000);
            Check(t.StopReason==Sys4VmStopReason.Completed&&G(vm,1)==1&&G(vm,2)==0&&vm.DevelopmentRedirectsTaken==0,"unarmed: authored exit");
        }
        {
            var vm=Fresh(out var script);
            Check(Refused(()=>vm.ArmDevelopmentBranchRedirect(script,0x3C,0x54)),"kernel-opcode source refused");
            Check(Refused(()=>vm.ArmDevelopmentBranchRedirect(script,0x50,0x58)),"non-instruction target refused");
            vm.ArmDevelopmentBranchRedirect(script,0x50,0x54);Check(vm.DevelopmentRedirectArmed,"armed");
            Check(Refused(()=>vm.ArmDevelopmentBranchRedirect(script,0x50,0x54)),"second arm refused");
            var t=vm.StepFrame(1000);
            Check(t.StopReason==Sys4VmStopReason.Completed&&G(vm,1)==1&&G(vm,2)==2&&vm.DevelopmentRedirectsTaken==1&&!vm.DevelopmentRedirectArmed,"armed: one redirect to the authored target, then completion");
        }
        {
            // A redirect armed for another script never fires.
            var vm=Fresh(out _);var other=Sys4ScriptParser.Parse(Script(words));vm.ArmDevelopmentBranchRedirect(other,0x50,0x54);
            var t=vm.StepFrame(1000);Check(t.StopReason==Sys4VmStopReason.Completed&&G(vm,2)==0&&vm.DevelopmentRedirectArmed,"other script unaffected");
        }
        File.WriteAllText(Path.Combine(output,"debug-field665.json"),JsonSerializer.Serialize(new{status="PASS",checks,pins,scope="Source contract on effective bytes and synthetic VM redirect only; no TITLE/DEBUGMAP/FIELD execution, Unity or presentation."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS "+checks+" debug field entry checks");
    }
}
