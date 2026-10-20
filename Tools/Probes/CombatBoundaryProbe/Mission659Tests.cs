using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 659: Mission (FIELD focus11 → AIM17524) driver source contracts on effective authored bytes.
// Numeric/identity checks only; no objective text is printed or stored.
internal static class Mission659Tests
{
    internal static void Run(string root,string output)
    {
        var checks=0;void Check(bool value,string why){checks++;if(!value)throw new Exception("Mission659: "+why);}
        var plain=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(plain).Guard(plain);
        var scripts=new Dictionary<int,Sys4ResolvedScript>();var pins=new List<object>();
        foreach(var (id,relative,expected) in new[]{(17735,"ENG_Patched/patch/FIELD.BIN","0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4"),(17524,"ENG_Patched/patch/AIM.BIN","1dfb864d256432a1abea5fd4033fb48b15a4da8abefff985ba7598725ec00ef2")})
        {
            var entry=vfs.ResolveNumeric(id);var bytes=entry.ReadAllBytes();var hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            Check(hash==expected,"effective identity "+id);
            Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files",relative)))).ToLowerInvariant()==hash,"effective/Readable identity "+id);
            scripts[id]=new Sys4ResolvedScript(id,entry.LogicalId,Sys4ScriptParser.Parse(bytes));pins.Add(new{id,logical=entry.LogicalId,sha256=hash});
        }
        var source=CanonicalMission659.ValidateSource(scripts[17735],scripts[17524]);checks++;
        Check(source.Call.Opcode==3&&source.AimDraw.Opcode==0x20C&&source.FieldDraw.Opcode==0x20C,"validated contract instructions");
        // Every FIELD menu focus branch 10..15 calls exactly its documented resource.
        foreach(var (focusAt,callAt,resource) in new[]{(0x9FE8,0xA0E4,17527),(0xA218,0xA270,17524),(0xA294,0xA2EC,17528),(0xA310,0xA390,17529),(0xA3C8,0xA434,17529),(0xA458,0xA4B0,17530)})
        {
            Check(scripts[17735].Script.TryGetInstruction(focusAt,out var f)&&f.Opcode==0x5A&&f.Argument(1).RawValue==0x2F57,"focus compare at "+focusAt.ToString("X"));
            Check(scripts[17735].Script.TryGetInstruction(callAt,out var c)&&c.Opcode==3&&c.Argument(0).RawValue==resource,"menu call at "+callAt.ToString("X"));
        }
        // AIM close: left (local5 bit0) and right (bit1) releases both set local7; joystick 4/7 are gated by local8.
        var aim=scripts[17524].Script;
        Check(aim.Instructions.Count(i=>i.Opcode==0x55&&i.Argument(0).RawValue==7&&i.Argument(1).RawValue==1)==2,"two authored close writes local7=1");
        Check(aim.Instructions.Count(i=>i.Opcode==0x55&&i.Argument(0).RawValue==0x534D5)==1,"single first-show clear");
        // A broken contract must fail closed.
        var refused=false;try{CanonicalMission659.ValidateSource(scripts[17524],scripts[17735]);}catch(InvalidOperationException){refused=true;}
        Check(refused,"swapped identities fail closed");
        File.WriteAllText(Path.Combine(output,"mission659.json"),JsonSerializer.Serialize(new{status="PASS",checks,pins,scope="Driver source contracts on effective bytes. Unity entry/presentation/return and user acceptance are separate."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS "+checks+" Mission source checks");
    }
}
