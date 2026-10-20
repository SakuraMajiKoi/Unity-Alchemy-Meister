using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 663: listing-only FIELD Save/Load. SAVE17529/FIELD source contract on effective bytes, the pre-effect predicate,
// the read-only 0x1A0 owner on a scratch root under the output directory (never the workspace save root), and the
// SAVE input admission table. Numeric checks only; no save file, thumbnail or text is opened or printed.
internal static class Save663Tests
{
    internal static void Run(string root,string output)
    {
        var checks=0;void Check(bool value,string why){checks++;if(!value)throw new Exception("Save663: "+why);}
        bool Refused<T>(Action a) where T:Exception{try{a();return false;}catch(T){return true;}}
        var plain=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(plain).Guard(plain);
        var pins=new List<object>();var scripts=new Dictionary<int,Sys4ResolvedScript>();
        foreach(var (id,relative) in new[]{(17735,"ENG_Patched/patch/FIELD.BIN"),(17529,"ENG_Patched/patch/SAVE.BIN")})
        {
            var entry=vfs.ResolveNumeric(id);var bytes=entry.ReadAllBytes();var hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files",relative)))).ToLowerInvariant()==hash,"effective/Readable identity "+id);
            pins.Add(new{id,logical=entry.LogicalId,sha256=hash});scripts[id]=new Sys4ResolvedScript(id,entry.LogicalId,Sys4ScriptParser.Parse(bytes));
        }
        var save=Sys4CanonicalSaveListingGuard.ValidateSource(scripts[17735].Script,scripts[17529]);checks++;
        Check(Sys4CanonicalSaveImages.Plan(scripts)==17721,"SAVE setup literal 17721 is the only prepared Save image");
        Check(Path.GetExtension(vfs.ResolveNumeric(17721).LogicalId).Equals(".AGF",StringComparison.OrdinalIgnoreCase),"17721 is an AGF image");
        var forbidden=save.Instructions.Where(Sys4CanonicalSaveListingGuard.Forbidden).ToArray();
        Check(forbidden.Length==8+9+2,"forbidden set = 8 save/load/thumbnail/capture sites + 9 call-scripts + 2 commit calls");
        Check(!save.Instructions.Any(i=>i.Opcode==0x1A0&&Sys4CanonicalSaveListingGuard.Forbidden(i))&&!save.Instructions.Any(i=>i.Opcode==0x12E&&Sys4CanonicalSaveListingGuard.Forbidden(i)),"listing and hit test stay executable");
        // Mutated sources fail the contract (a different script id).
        Check(Refused<InvalidOperationException>(()=>Sys4CanonicalSaveListingGuard.ValidateSource(scripts[17735].Script,new Sys4ResolvedScript(17530,"x",save))),"wrong SAVE identity refused");
        // Read-only listing owner on a scratch root.
        var scratch=Path.Combine(output,"scratch-save-root");Directory.CreateDirectory(scratch);
        var listing=new Sys4NativeSaveListing(scratch);
        Check(Sys4NativeSaveListing.SlotFileName(0)=="SAVE00.DAT"&&Sys4NativeSaveListing.SlotFileName(5)=="SAVE05.DAT"&&Sys4NativeSaveListing.SlotFileName(200)=="SAVE200.DAT"&&Sys4NativeSaveListing.SlotFileName(-1)=="SAVE-01.DAT","%2.2d slot names");
        Check(Enumerable.Range(0,210).All(i=>listing.ReadSlotStatus(i)==1)&&listing.Queries==210,"missing files list as status 1 for all 210 slots");
        Check(Directory.GetFileSystemEntries(scratch).Length==0,"listing created nothing");
        Directory.CreateDirectory(Path.Combine(scratch,"SAVE07.DAT"));Check(listing.ReadSlotStatus(7)==1,"directory named like a slot lists as missing (CreateFileA fails)");
        File.WriteAllBytes(Path.Combine(scratch,"SAVE08.DAT"),new byte[]{0});Check(Refused<NotSupportedException>(()=>listing.ReadSlotStatus(8)),"existing slot file fails closed (004310C0 not implemented)");
        var missingRoot=Path.Combine(output,"no-such-root");
        Check(Refused<NotSupportedException>(()=>new Sys4NativeSaveListing(missingRoot).ReadSlotStatus(0))&&!Directory.Exists(missingRoot),"missing root refused without creating it");
        // Input admission table.
        Check(Enumerable.Range(0,10).All(i=>!Sys4CanonicalDevelopmentInput.SaveEntryAllowed(i))&&Enumerable.Range(31,4).All(i=>!Sys4CanonicalDevelopmentInput.SaveEntryAllowed(i)),"rows and modes denied");
        Check(Enumerable.Range(10,21).All(Sys4CanonicalDevelopmentInput.SaveEntryAllowed)&&Sys4CanonicalDevelopmentInput.SaveEntryAllowed(35)&&Sys4CanonicalDevelopmentInput.SaveEntryAllowed(-1)&&!Sys4CanonicalDevelopmentInput.SaveEntryAllowed(36)&&!Sys4CanonicalDevelopmentInput.SaveEntryAllowed(Sys4CanonicalDevelopmentInput.SaveGeometryUnavailable),"page tabs, cancel and no-hit allowed; out of table denied");
        // Authored unwritten-zero geometry: insets and rectangle left/top only (SAVE setup writes +1/+3 of L6F+4i).
        var written=save.Instructions.Where(i=>i.Opcode==0x61&&i.ByteOffset<0x830&&i.Argument(1).Type==9&&i.Argument(1).RawValue==0x6F).Count();
        Check(written==6,"SAVE setup indexes the rectangle table at six sites (+1/+3 for rows, pages, modes)");
        Check(Enumerable.Range(0,36).All(i=>Sys4CanonicalDevelopmentInput.SaveUnwrittenZero((uint)(0x6F+4*i))&&Sys4CanonicalDevelopmentInput.SaveUnwrittenZero((uint)(0x6F+4*i+2))&&!Sys4CanonicalDevelopmentInput.SaveUnwrittenZero((uint)(0x6F+4*i+1))&&!Sys4CanonicalDevelopmentInput.SaveUnwrittenZero((uint)(0x6F+4*i+3)))
            &&!Sys4CanonicalDevelopmentInput.SaveUnwrittenZero(0x137)&&!Sys4CanonicalDevelopmentInput.SaveUnwrittenZero(0x0B)&&!Sys4CanonicalDevelopmentInput.SaveUnwrittenZero(0x3D)&&Sys4CanonicalDevelopmentInput.SaveUnwrittenZero(7),"only insets and rectangle left/top default to zero");
        File.WriteAllText(Path.Combine(output,"save663.json"),JsonSerializer.Serialize(new{status="PASS",checks,pins,scope="SAVE17529/FIELD source contract, pre-effect predicate, read-only 0x1A0 owner on a scratch root, input admission table. No Unity, VM execution, rendering or physical input."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS "+checks+" Save listing checks");
    }
}
