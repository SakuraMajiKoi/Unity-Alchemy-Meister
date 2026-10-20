using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class PartyPresentation628Tests
{
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);int checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("PartyPresentation628: "+why);}
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var bytes=vfs.ReadAllBytes("FELLOW.BIN");
        Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()=="e8ef8a64f4f3d8d1c71dfd3ff8ee0ccd7ccfe6a4a9b3e2a90dc84ea0dd2d3000","effective source identity");
        var fellow=new Sys4ResolvedScript(17527,"FELLOW.BIN",Sys4ScriptParser.Parse(bytes));
        var observation=new CanonicalPartyPresentation628(fellow);var traces=new CanonicalStartup583Tests.Harness();var wait=traces.Trace("FELLOW.BIN",0xEC0);
        Check(!observation.IsPublished(wait,19000),"existing FIELD publication cannot satisfy Party readiness");
        fellow.Script.TryGetInstruction(0xEE4,out var present);fellow.Script.TryGetInstruction(0xEC0,out var sleep);
        observation.Observe(fellow.Script,sleep,19000);Check(!observation.CommandObserved,"wait alone does not identify new drawing");
        observation.Observe(Sys4ScriptParser.Parse(bytes),present,19000);Check(!observation.CommandObserved,"same bytes on foreign script owner rejected");
        observation.Observe(fellow.Script,present,19000);Check(observation.CommandObserved&&observation.CommandsObserved==1,"exact authored20C observed");
        Check(!observation.IsPublished(wait,19000),"pre-execution observer without successful Present cannot satisfy readiness");
        Check(!observation.IsPublished(wait,18999),"counter regression rejected");
        Check(!observation.IsPublished(traces.Trace("FIELD.BIN",0x5284),19001),"wrong script after publication rejected");
        Check(!observation.IsPublished(traces.Trace("FELLOW.BIN",0xEE4,op:0x20C),19001),"partial callback boundary rejected");
        Check(!observation.IsPublished(traces.Trace("FELLOW.BIN",0xEC0,label:"step-limit"),19001),"budget continuation rejected");
        Check(observation.IsPublished(wait,19001),"successful post-command publication at authored wait admitted independently of automatic gate");
        Check(observation.IsPublished(traces.Trace("FELLOW.BIN",0xEC0,reason:Sys4VmStopReason.Waiting,label:"native-short-sleep-pending",executed:0),19001),"same successful publication while native wait pending admitted");
        observation.Observe(fellow.Script,present,19001);Check(!observation.IsPublished(wait,19001)&&observation.CommandsObserved==2,"another command requires its own successful publication");
        Check(observation.IsPublished(wait,19002),"second complete explicit publication admitted");
        NativeConfiguredViewVmTests.RunPartyExplicit628(fellow.Script.Header,output);
        NativeFrameRenderGateTests.Run(output);NativeRangeRenderPassTests.Run(output);
        File.WriteAllText(Path.Combine(output,"party-presentation628.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Exact effective FELLOW callback/20C guard and post-command successful publication observation; actual synthetic VM explicit20C versus closed automatic gate; existing gate/range regressions. No real Party pixels, GUI/manual, native parity or gameplay acceptance."}));
        Console.WriteLine($"PASS {checks} Party explicit-publication checks plus native command/gate/range fixtures");
    }
}
