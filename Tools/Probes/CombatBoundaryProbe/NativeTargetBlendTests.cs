using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeTargetBlendTests
{
    internal static void Run(string root,string output)
    {
        var native=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeTargetBlend176Quoted");
        var hashes=new[]{"B06ACD995865AA172DC0FB399804DB588D9491DFB7D4DC5E7662475A200FA9F0",
            "E528B4F2663336EB47F8F6EAE571B244F8D4B12C0EC7D0B08703CD0D75B9A12A"};
        var pixels=0;
        foreach(var architecture in new[]{"x86","x64"})foreach(var repeat in new[]{0,1})foreach(var mode in new[]{0,1})
        {
            var path=Path.Combine(native,architecture,$"repeat-{repeat}",$"blend-mode{mode}.rgba");
            var bytes=File.ReadAllBytes(path);
            if(bytes.Length!=256*256*4||Convert.ToHexString(SHA256.HashData(bytes))!=hashes[mode])
                throw new InvalidOperationException("Native target blend hardware sample identity differs.");
            for(var destinationAlpha=0;destinationAlpha<256;destinationAlpha++)
            for(var sourceAlpha=0;sourceAlpha<256;sourceAlpha++)
            {
                var expectedOffset=(destinationAlpha*256+sourceAlpha)*4;
                var actual=Sys4NativeTargetBlend.Blend((uint)(destinationAlpha<<24)|0x00142850,
                    (uint)(sourceAlpha<<24)|0x0064c832,mode);
                if((byte)(actual>>16)!=bytes[expectedOffset]||(byte)(actual>>8)!=bytes[expectedOffset+1]||
                    (byte)actual!=bytes[expectedOffset+2]||(byte)(actual>>24)!=bytes[expectedOffset+3])
                    throw new InvalidOperationException($"Native target blend differs from D3D9: {architecture}/{repeat}/{mode}/{sourceAlpha}/{destinationAlpha}.");
                pixels++;
            }
        }
        File.WriteAllText(Path.Combine(output,"native-target-blend.json"),JsonSerializer.Serialize(new{
            status="PASS",pixels,channels=pixels*4,hashes,
            scope="Owned HAL D3D9 synthetic A8R8G8B8 target; all alpha pairs/two fixed RGB triplets/two blend modes; not filtered raster/native scene parity",
            clearArgb=0,separateAlpha=false},new JsonSerializerOptions{WriteIndented=true}));
    }
}
