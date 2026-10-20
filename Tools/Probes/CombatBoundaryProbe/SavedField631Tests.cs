using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class SavedField631Tests
{
    internal static void Run(string root,string output,bool enterParty=true)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("SavedField631: "+why);}
        var path=Path.Combine(root,"Ported Game/Saves/QUICKSAVE.KPS");
        string Hash()=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
        var before=Hash();Check(before=="00e2e487ec7f848852dd70e0958ed84624aed21071d4ca55be6861edbda156c2","selected immutable FIELD fixture identity");
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var priorRoot=TitleAssetResolver.WorkspaceRoot;TitleAssetResolver.WorkspaceRoot=root;
        // Match TitleScreen.CreateSession's actual gameplay replay profile.
        var session=new GameSession(vfs){InstructionLimitPerFrame=500,InteractiveMessageWaits=true};var watch=Stopwatch.StartNew();
        try
        {
            var loaded=WorkspaceSaveService.Load(session,vfs,path);var restoreMs=watch.Elapsed.TotalMilliseconds;
            var vm=session.ActiveVm!;var restored=session.Prologue!.VmTrace;
            Check(!session.HasCanonicalSession&&restored.ActiveScriptName=="FIELD.BIN"&&restored.StopOpcode==0xC8&&restored.StopByteOffset==0x5284,"supported compatibility restore reaches exact FIELD boundary");
            File.WriteAllText(Path.Combine(output,"restore-receipt631.json"),JsonSerializer.Serialize(new{status="PASS",restoreMilliseconds=restoreMs,inputs=loaded.InputCount,script=restored.ActiveScriptName,offset=restored.StopByteOffset,opcode=restored.StopOpcode,checkpointSha256=before,scope="Supported legacy checkpoint restoration only; no graphics/GPU/physical input/canonical/native-timing acceptance."}));
            if(!enterParty){Check(Hash()==before,"restore-only leaves selected fixture unchanged");Console.WriteLine($"PASS {checks} saved FIELD restore checks; restoreMs={restoreMs:F2}");return;}
            var point=CanonicalPartyEntry623.ReadPartyPoint(vm);var staged=new Sys4InputSnapshot(true,false,false,false,point[0],point[1]);var trace=new RouteTrace(vm);
            var click=new RouteTableClick("SavedParty631",point,10,1,value=>staged=value);bool entered=false;int passes=0;
            try
            {
                click.Step(vm,trace,0,false);
                for(passes=1;passes<=4000;passes++)
                {
                    var tick=session.Tick(staged);click.Step(vm,trace,passes,true);
                    if(tick.Status!=GameTickStatus.Advanced)throw new InvalidOperationException("SavedField631 stopped: "+tick.Status+"; "+tick.Trace.ActiveScriptName+"@"+tick.Trace.StopByteOffset+" op="+tick.Trace.StopOpcode+" reason="+tick.Reason);
                    if(tick.Trace.ActiveScriptName=="FELLOW.BIN"&&tick.Trace.StopOpcode==0xC8&&tick.Trace.StopByteOffset==0xEC0&&click.Complete){entered=true;break;}
                }
                Check(entered&&trace.LastCall.TryGetValue(17527,out var call)&&call.ByteOffset==0xA0E4,"actual saved-state FIELD Party branch reaches FELLOW input wait");
            }
            finally{trace.Detach();}
            Check(Hash()==before,"selected state unchanged");
            File.WriteAllText(Path.Combine(output,"saved-field631.json"),JsonSerializer.Serialize(new{status="PASS",checks,restoreMilliseconds=restoreMs,totalMilliseconds=watch.Elapsed.TotalMilliseconds,inputs=loaded.InputCount,passes,partyX=point[0],partyY=point[1],checkpointSha256=before,scope="Existing supported saved-game compatibility profile only: read-only selected-state outcome validation and actual authored Party entry, no original images decoded/viewed, no native-clock/canonical/Unity/presentation/input/performance acceptance or save activation."}));
            Console.WriteLine($"PASS {checks} saved FIELD/Party compatibility checks; restoreMs={restoreMs:F2}");
        }
        finally{session.ReturnToTitle();TitleAssetResolver.WorkspaceRoot=priorRoot;Check(Hash()==before,"fixture unchanged after retirement");}
    }
}
