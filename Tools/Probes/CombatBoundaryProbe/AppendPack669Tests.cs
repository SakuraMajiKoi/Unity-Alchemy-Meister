using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Vfs;
// 669 append packer acceptance, part 2: the port's own reader (Sys4AppendMount / LegacyGameVfs) mounts the namespace-100 layer that
// Tools/DebugField/appendpack_test.py wrote, next to the built-in APPEND01..03, and resolves every entry by namespaced ID and by name.
internal static class AppendPack669Tests
{
    internal static void Run(string root,string artifact)
    {
        var checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("AppendPack669: "+why);}
        using var expected=JsonDocument.Parse(File.ReadAllText(Path.Combine(artifact,"expected.json")));
        var layerRoot=expected.RootElement.GetProperty("layer").GetString()!;
        var mount=Sys4AppendMount.Read(Path.Combine(layerRoot,"APPEND100.AAI"));
        Check(mount.Namespace==100&&mount.EntryCount==3,"mount namespace and entry count");
        string data=Path.Combine(root,"Ported Game/Original Game");
        var layers=new List<VfsLayer>{new("",VfsLayerKind.Mod,false,Path.Combine(root,"Ported Game/Mods"))};
        layers.AddRange(PortLayerConfiguration.Default.ActiveLayers(Path.Combine(root,"Ported Game"),data));
        layers.Add(new VfsLayer("DebugField669",VfsLayerKind.Append,false,layerRoot,new[]{mount}));
        var vfs=new LegacyGameVfs(data,layers,Path.Combine(root,"Ported Game/Remaster"));
        Check(vfs.MountedAppendNamespaces.SequenceEqual(new[]{1,2,3,100}),"mounted 1,2,3,100");
        foreach(var e in expected.RootElement.GetProperty("entries").EnumerateArray())
        {
            var id=e.GetProperty("id").GetInt32();var name=e.GetProperty("name").GetString()!;var sha=e.GetProperty("sha256").GetString()!;
            var byId=vfs.ResolveNumeric(id);var byName=vfs.Resolve(name);
            Check(byId.LogicalId.Equals(name,StringComparison.OrdinalIgnoreCase)&&vfs.GetNumericLogicalId(id).Equals(name,StringComparison.OrdinalIgnoreCase),"namespaced ID names "+name);
            Check(Convert.ToHexString(SHA256.HashData(byId.ReadAllBytes())).Equals(sha,StringComparison.OrdinalIgnoreCase)&&byName.ReadAllBytes().SequenceEqual(byId.ReadAllBytes()),"bytes of "+name);
        }
        Check(vfs.ResolveNumeric(0x01000000).LogicalId.Equals("$1$AUTORUN.BIN",StringComparison.OrdinalIgnoreCase),"built-in namespace 1 unaffected");
        File.WriteAllText(Path.Combine(artifact,"appendpack-csharp.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Generated S4AC/ALF read by Sys4AppendMount and LegacyGameVfs with the built-in appends; no session/VM."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("appendpack669 PASS checks="+checks);
    }
}
