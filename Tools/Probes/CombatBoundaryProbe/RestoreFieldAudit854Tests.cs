using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class RestoreFieldAudit854Tests
{
    internal static void Run(string root,string output)
    {
        const int Budget=64*1024*1024;int checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("FieldAudit854: "+why);}
        string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        using var corpus=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/Save783/HeadlessB/corpus783/restore-corpus783.json")));
        var cases=corpus.RootElement.GetProperty("cases").EnumerateArray().Where(c=>c.GetProperty("LastSource").GetString()=="FIELD.BIN"&&c.GetProperty("Resources").GetInt32()==0)
            .OrderBy(c=>c.GetProperty("Frames").GetInt32()).ThenBy(c=>c.GetProperty("Records").GetInt32()).ThenBy(c=>c.GetProperty("Bytes").GetInt32()).ThenBy(c=>c.GetProperty("Fixture").GetString(),StringComparer.Ordinal).ToArray();
        Check(cases.Length==42,"retained zero-resource Field metadata denominator");
        var rows=new List<object>();var prepared=new List<object>();var distinct=new HashSet<string>();var modes=new Dictionary<int,int>();
        foreach(var entry in cases)
        {
            string fixture=entry.GetProperty("Fixture").GetString()!,path=Path.Combine(root,fixture);byte[] bytes=File.ReadAllBytes(path);
            string hash=Hash(bytes);Check(hash==entry.GetProperty("DatSha256").GetString(),"immutable corpus identity before parsing");
            var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(bytes,Budget));int mode=slot.Integer(0),days=slot.Integer(Sys4CanonicalRestoreAction829.ElapsedDays);
            modes[mode]=modes.GetValueOrDefault(mode)+1;
            rows.Add(new{fixture,hash,mode,days,slot.RecordCount,slot.Cutoff,slot.MusicTrack724,frames=slot.Frames.Select(f=>new{f.Parent,f.ScriptId,f.BlockIndex,f.CodeIndex,returns=f.ReturnIndices.Length})});
            if(distinct.Add(hash)&&prepared.Count<3)
            {
                string iniPath=Path.Combine(Directory.GetParent(Path.GetDirectoryName(path)!)!.FullName,"SYS4REG.INI");byte[] ini=File.ReadAllBytes(iniPath);string iniHash=Hash(ini);
                int? Arity(uint op)=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null;
                var prep=Sys4NativeLoadPreparation733.Prepare(vfs,bytes,ini,Arity,Budget,Budget);
                Check(prep.SavedMode834==mode&&prep.SavedDays834==days,"independent raw mode/day projection");
                var field=prep.ReadPinnedSource788("FIELD.BIN");var system4=prep.ReadPinnedSource788("SYSTEM4.BIN");
                Check(prep.Sources.Single(s=>s.LogicalId=="FIELD.BIN").Sha256=="0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4","effective Field source identity");
                Check(field.TryGetInstruction(0x5284,out var idle)&&idle.Opcode==0xC8&&idle.ArgumentCount==1&&idle.Argument(0).Type==0&&idle.Argument(0).RawValue==1,"existing canonical Field authored input boundary");
                var call=system4.Instructions.Single(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==0&&i.Argument(0).RawValue==17735);
                object Numeric(Sys4Instruction i)=>new{i.ByteOffset,i.Opcode,args=i.Arguments.Select(a=>new{a.Type,a.RawValue})};
                prepared.Add(new{fixture,hash,mode,days,sources=prep.Sources.Select(s=>new{s.Id,s.LogicalId,s.Sha256}),resume=Enumerable.Range(0,slot.Frames.Length).Select(n=>new{slot=n,byteOffset=prep.Candidate.NativeSavedResumeByte717(n)}),rootFieldBranch=system4.Instructions.Where(i=>i.ByteOffset>=call.ByteOffset-100&&i.ByteOffset<=call.ByteOffset).Select(Numeric),fieldIdle=Numeric(idle),minimapFocus=field.Instructions.Where(i=>i.ByteOffset>=0xA894&&i.ByteOffset<=0xA958).Select(Numeric)});
                Check(prep.Candidate.NativeInitializationInstructions718==0&&prep.Candidate.FrameCount==0,"audit never executes restored source or ordinary frames");
                Check(Hash(File.ReadAllBytes(iniPath))==iniHash,"immutable INI unchanged");
            }
            Check(Hash(File.ReadAllBytes(path))==hash,"immutable DAT unchanged after case");
        }
        File.WriteAllText(Path.Combine(output,"restore-field854-audit.json"),JsonSerializer.Serialize(new{status="PASS_METADATA_ONLY",checks,total=cases.Length,modes,selected=prepared.First(),prepared,rows,
            scope="Existing native readers and pre-VFS admission only;no physical owner,VM instruction/frame,pixels,voice/audio,input,session replacement or gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS854 Field metadata {cases.Length} cases/{prepared.Count} distinct preparations/{checks} checks;no gameplay execution");
    }
}
