using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class RestoreStoryAudit876Tests
{
    internal static void Run(string root,string output)
    {
        int checks=0;const int Budget=64*1024*1024;
        void Check(bool c,string why){checks++;if(!c)throw new InvalidDataException("StoryAudit876: "+why);}
        string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        using var corpus=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/Save783/HeadlessB/corpus783/restore-corpus783.json")));
        var candidates=corpus.RootElement.GetProperty("cases").EnumerateArray().Where(c=>c.GetProperty("Failure").ValueKind==JsonValueKind.Null&&c.GetProperty("Fixture").GetString()!.StartsWith("Ported Game")&&
            c.GetProperty("LastSource").GetString() is not ("TOWN.BIN" or "ALLMAP.BIN" or "FIELD.BIN" or "STUDIO.BIN")&&c.GetProperty("Sources").EnumerateArray().All(s=>s.GetProperty("LogicalId").GetString()!="SC5300.BIN"))
            .OrderBy(c=>c.GetProperty("Resources").GetInt32()).ThenBy(c=>c.GetProperty("Frames").GetInt32()).ThenBy(c=>c.GetProperty("Records").GetInt32()).ThenBy(c=>c.GetProperty("Bytes").GetInt32()).ThenBy(c=>c.GetProperty("Fixture").GetString(),StringComparer.Ordinal).ToArray();
        var rows=new List<object>();var prepared=new List<object>();var distinct=new HashSet<string>();
        foreach(var entry in candidates)
        {
            string fixture=entry.GetProperty("Fixture").GetString()!;byte[] dat=File.ReadAllBytes(Path.Combine(root,fixture));string hash=Hash(dat);
            Check(hash==entry.GetProperty("DatSha256").GetString(),"immutable corpus identity");
            var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(dat,Budget));var resources=slot.Resources764;
            var primary=new List<object>();var secondary=new List<object>();
            for(int n=0;n<resources.PrimaryRecords.Length;n++){var r=resources.PrimaryRecords[n];if(r.Reload)primary.Add(new{slot=n,r.Id,r.Flag,r.OpaqueWord});}
            for(int n=0;n<resources.SecondaryRecords.Length;n++){var r=resources.SecondaryRecords[n];if(r.Reload)secondary.Add(new{slot=n,r.Id,r.Flag,r.Parameter,r.OpaqueWord3,r.OpaqueWord4});}
            Check(primary.Count+secondary.Count==entry.GetProperty("Resources").GetInt32(),"resource selection matches retained numeric corpus facts");
            int mode=slot.Integer(0),days=slot.Integer(Sys4CanonicalRestoreAction829.ElapsedDays);
            rows.Add(new{fixture,hash,mode,days,slot.RecordCount,slot.Cutoff,slot.MusicTrack724,lastSource=entry.GetProperty("LastSource").GetString(),primary,secondary,
                frames=slot.Frames.Select(f=>new{f.Parent,f.ScriptId,f.BlockIndex,f.CodeIndex,returns=f.ReturnIndices})});
            if(distinct.Add(hash)&&prepared.Count<3)
            {
                byte[] ini=File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI"));
                Check(Hash(ini)==entry.GetProperty("IniSha256").GetString(),"immutable INI identity");
                int? Arity(uint op)=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null;
                var prep=Sys4NativeLoadPreparation733.Prepare(vfs,dat,ini,Arity,Budget,Budget);
                Check(prep.SavedMode834==mode&&prep.SavedDays834==days,"independent raw mode/day witness");
                Check(prep.Candidate.FrameCount==0&&prep.Candidate.NativeInitializationInstructions718==0&&!prep.Candidate.NativeRestoreCallerBound788,"metadata audit executes no source/frame/device");
                prepared.Add(new{fixture,hash,mode,days,sources=prep.Sources.Select(s=>new{s.Id,s.LogicalId,s.Sha256}),resume=Enumerable.Range(0,slot.Frames.Length).Select(n=>new{slot=n,byteOffset=prep.Candidate.NativeSavedResumeByte717(n)}),primary,secondary});
            }
            Check(Hash(File.ReadAllBytes(Path.Combine(root,fixture)))==hash,"immutable DAT after audit");
        }
        File.WriteAllText(Path.Combine(output,"restore-story876-audit.json"),JsonSerializer.Serialize(new{status="PASS_OPAQUE_METADATA_ONLY",checks,total=candidates.Length,prepared,rows,
            scope="Original saved state/resource numeric records only. No scenario text/CG/voice inspection or output,no resource asset resolution/decode,no instruction/frame/input/audio/device/adoption or resumed-gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS876 opaque story metadata:{candidates.Length}cases/{prepared.Count}guardedpreparations/{checks}checks;no execution");
    }
}
