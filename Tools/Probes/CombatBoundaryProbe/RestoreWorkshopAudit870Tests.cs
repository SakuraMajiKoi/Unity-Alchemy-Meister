using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class RestoreWorkshopAudit870Tests
{
    internal static void Run(string root,string output)
    {
        const int Budget=64*1024*1024;int checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("WorkshopAudit870: "+why);}
        string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        using var selected=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/Save870/selection-A.json")));
        var entry=selected.RootElement.GetProperty("selected");string fixture=entry.GetProperty("Fixture").GetString()!;
        byte[] bytes=File.ReadAllBytes(Path.Combine(root,fixture));string hash=Hash(bytes);
        Check(hash==entry.GetProperty("DatSha256").GetString(),"immutable selected DAT identity");
        var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(bytes,Budget));
        int mode=slot.Integer(0),days=slot.Integer(Sys4CanonicalRestoreAction829.ElapsedDays);
        string iniPath=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI");byte[] ini=File.ReadAllBytes(iniPath);
        Check(Hash(ini)==entry.GetProperty("IniSha256").GetString(),"immutable selected INI identity");
        int? Arity(uint op)=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null;
        var prep=Sys4NativeLoadPreparation733.Prepare(vfs,bytes,ini,Arity,Budget,Budget);
        Check(prep.SavedMode834==mode&&prep.SavedDays834==days,"independent raw mode/day projection");
        var studio=prep.ReadPinnedSource788("STUDIO.BIN");var system4=prep.ReadPinnedSource788("SYSTEM4.BIN");
        Check(prep.Sources.Single(s=>s.LogicalId=="STUDIO.BIN").Sha256=="4a26757e7c952dce82f650f4f9b45c32adad1096951a280968482b22fc63cf12","effective saved Studio source identity");
        var call=system4.Instructions.Single(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==0&&i.Argument(0).RawValue==17736);
        Check(call.ByteOffset==0x1C58,"existing authored Home literal caller");
        Check(studio.TryGetInstruction(0x10C0,out var idle)&&idle.Opcode==0xC8&&idle.ArgumentCount==1&&idle.Argument(0).Type==0&&idle.Argument(0).RawValue==1,"existing canonical Workshop authored input boundary");
        Check(prep.Candidate.NativeInitializationInstructions718==0&&prep.Candidate.FrameCount==0,"audit executes no source instructions or ordinary frames");
        object Numeric(Sys4Instruction i)=>new{i.ByteOffset,i.Opcode,args=i.Arguments.Select(a=>new{a.Type,a.RawValue})};
        File.WriteAllText(Path.Combine(output,"restore-workshop870-audit.json"),JsonSerializer.Serialize(new{status="PASS_METADATA_ONLY",checks,fixture,hash,mode,days,slot.RecordCount,slot.Cutoff,slot.MusicTrack724,
            frames=slot.Frames.Select(f=>new{f.Parent,f.ScriptId,f.BlockIndex,f.CodeIndex,returns=f.ReturnIndices}),
            sources=prep.Sources.Select(s=>new{s.Id,s.LogicalId,s.Sha256}),
            resume=Enumerable.Range(0,slot.Frames.Length).Select(n=>new{slot=n,byteOffset=prep.Candidate.NativeSavedResumeByte717(n)}),
            rootWorkshopBranch=system4.Instructions.Where(i=>i.ByteOffset>=call.ByteOffset-100&&i.ByteOffset<=call.ByteOffset).Select(Numeric),
            studioEntry=studio.Instructions.Where(i=>i.ByteOffset>=0xF70&&i.ByteOffset<=0x10C0).Select(Numeric),
            scope="Immutable selected metadata and existing reader/preparation only. No actual native load,physical owner,instruction/frame,pixels,audio,input,adoption or resumed-gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS870 Workshop metadata {checks} checks;mode={mode};days={days};no gameplay execution");
    }
}
