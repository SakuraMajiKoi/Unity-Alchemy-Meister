using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Vfs;

internal static class CheckpointRead633Tests
{
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);int checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("CheckpointRead633: "+why);}
        void Reject(Action action,string why){bool refused=false;try{action();}catch(InvalidDataException){refused=true;}catch(InvalidOperationException){refused=true;}Check(refused,why);}
        var source=Path.Combine(root,"Ported Game/Saves/QUICKSAVE.KPS");var original=File.ReadAllBytes(source);var sha=Convert.ToHexString(SHA256.HashData(original)).ToLowerInvariant();
        Check(sha=="00e2e487ec7f848852dd70e0958ed84624aed21071d4ca55be6861edbda156c2","selected source identity");
        var prior=TitleAssetResolver.WorkspaceRoot;TitleAssetResolver.WorkspaceRoot=root;
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var fixtures=Path.Combine(root,"Ported Game/Saves/AgentTests","CodexCheckpoint633-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(fixtures);
        try
        {
            var project=Path.Combine(root,"Ported Game");
            var isolated=Path.Combine(root,"Tools/Artifacts/Frontend576/Fixture/Build/KamidoriPort_Data");
            Check(WorkspaceContentRoot.Resolve(isolated,File.Exists)==project,"isolated workspace player finds authoritative content/save root");
            Check(WorkspaceContentRoot.Resolve(Path.Combine(project,"Assets"),File.Exists)==project,"editor root unchanged");
            Check(WorkspaceContentRoot.Resolve(Path.Combine(project,"Build/KamidoriPort_Data"),File.Exists)==project,"normal workspace build root unchanged");
            var external=Path.Combine(Path.GetPathRoot(root)!,"UninstalledFixture/Build/KamidoriPort_Data");
            Check(WorkspaceContentRoot.Resolve(external,_=>false)==Path.GetFullPath(Path.Combine(external,"../..")),"installed build without workspace marker keeps existing layout");
            Reject(()=>WorkspaceContentRoot.Resolve(isolated,p=>p.EndsWith("workspace.instructions.md",StringComparison.OrdinalIgnoreCase)),"broken workspace marker cannot redirect state discovery silently");
            var unused=new GameSession(vfs,1);var checkpoint=WorkspaceSaveService.ReadCheckpoint(vfs,source);
            Check(unused.Prologue==null&&!unused.HasCanonicalSession&&unused.RecordedInputs.Count==0,"decoding does not bootstrap or mutate a session");
            Check(checkpoint.Version==1&&checkpoint.ActiveScript=="FIELD.BIN"&&checkpoint.StopOpcode==0xC8&&checkpoint.StopOffset==0x5284,"exact saved boundary decoded");
            Check(checkpoint.Inputs.Count==142371&&checkpoint.PendingCount==144&&checkpoint.AcknowledgementCount==144,"saved replay/outcome contract preserved");
            Check(checkpoint.Clock==null&&checkpoint.Movies==null&&checkpoint.Configuration==null,"legacy state cannot masquerade as recorded native timing/producer state");
            Check(checkpoint.HostEvents.Count==1&&checkpoint.HostEvents[0].InputIndex==5164&&checkpoint.HostEvents[0].Kind==WorkspaceHostEventKind.ToggleSkipAllText,"existing checksum-specific migration reused unchanged");
            var checksum=(byte[])original.Clone();checksum[^1]^=1;var bad=Path.Combine(fixtures,"bad-checksum.KPS");File.WriteAllBytes(bad,checksum);
            Reject(()=>WorkspaceSaveService.ReadCheckpoint(vfs,bad),"checksum failure rejected before state replay");
            var magic=(byte[])original.Clone();magic[0]^=1;bad=Path.Combine(fixtures,"bad-magic.KPS");File.WriteAllBytes(bad,magic);Reject(()=>WorkspaceSaveService.ReadCheckpoint(vfs,bad),"magic mismatch rejected");
            var version=(byte[])original.Clone();const int magicLength=12;var payloadLength=BitConverter.ToInt32(version,magicLength);var start=magicLength+4;
            Check(payloadLength==version.Length-start-32,"existing framed payload length");
            BitConverter.GetBytes(99).CopyTo(version,start);SHA256.HashData(version.AsSpan(start,payloadLength)).CopyTo(version.AsSpan(start+payloadLength));
            bad=Path.Combine(fixtures,"unsupported-version.KPS");File.WriteAllBytes(bad,version);Reject(()=>WorkspaceSaveService.ReadCheckpoint(vfs,bad),"unsupported version with valid outer checksum rejected");
            Reject(()=>WorkspaceSaveService.ReadCheckpoint(vfs,Path.Combine(root,"Tools/Artifacts/not-a-workspace-state.KPS")),"outside-save-root path refused without opening it");
            Check(File.ReadAllBytes(source).SequenceEqual(original),"selected file unchanged");
            File.WriteAllText(Path.Combine(output,"checkpoint-read633.json"),JsonSerializer.Serialize(new{status="PASS",checks,checkpointSha256=sha,fixtures=Path.GetRelativePath(root,fixtures).Replace('\\','/'),scope="Shared existing checksum/script-bound codec separated from session restoration; read-only selected-state admission and negative framing/path/version cases. No new format/writer, canonical restore/adoption, images or native/Unity/gameplay acceptance."}));
            Console.WriteLine($"PASS {checks} read-only checkpoint admission checks");
        }
        finally{TitleAssetResolver.WorkspaceRoot=prior;}
    }
}
