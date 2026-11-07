using System.Text;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class NativeStringReference759Tests
{
    internal static void Run(string root,string output)
    {
        const int Budget=64*1024*1024;int checks=0,prepared=0,refused=0;long cells=0;
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();var admission=Sys4NativeGameAdmission711.FromIndex(index);var registered=Sys4CanonicalRegisteredSources.Read(vfs);
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var codec=(Encoding)Encoding.GetEncoding(932).Clone();codec.DecoderFallback=DecoderFallback.ExceptionFallback;codec.EncoderFallback=EncoderFallback.ExceptionFallback;
        int count=checked((int)admission.RuntimeBound(2)+1);var rows=new List<Sys4NativeStringLifetime759.Row>();
        int? Arity(uint opcode)=>Sys4StartupOpcodeCatalog.TryGet(opcode,out var definition)?definition.ArgumentCount:null;
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        foreach(string path in Directory.EnumerateFiles(Path.Combine(root,corpus,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(p=>p,StringComparer.Ordinal))
        {
            byte[] bytes=File.ReadAllBytes(path);var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(bytes,Budget));
            bool blocked=slot.Frames.Any(f=>!registered.CanPrepareCold(unchecked((int)f.ScriptId))||vfs.GetNumericLogicalId(unchecked((int)f.ScriptId)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase));
            byte[] ini=File.ReadAllBytes(Path.Combine(root,corpus,"SYS4REG.INI"));
            var row=new Sys4NativeStringLifetime759.Row{path=Path.GetRelativePath(root,path).Replace('\\','/'),sha256=Sys4NativeStringLifetime759.Hash(bytes),iniSha256=Sys4NativeStringLifetime759.Hash(ini),savedStrings=slot.BankCounts[2],refusedProtected=blocked};
            if(blocked){refused++;rows.Add(row);continue;}
            row.unicodeSha256=Sys4NativeStringLifetime759.ReferenceHash(slot,count,codec);
            var candidate=Sys4NativeLoadPreparation733.PrepareSlot(vfs,slot,ini,Arity,Budget,Budget).Candidate;
            cells+=Sys4NativeStringLifetime759.VerifyLifetime(candidate,()=>Sys4NativeLoadPreparation733.PrepareSlot(vfs,slot,ini,Arity,Budget,Budget).Candidate,slot,bytes,count,row.unicodeSha256);checks++;
            if(Sys4NativeStringLifetime759.Hash(File.ReadAllBytes(path))!=row.sha256)throw new InvalidDataException("String reference input file changed.");
            prepared++;rows.Add(row);
        }
        if(prepared==0||rows.Count!=331||refused!=2)throw new InvalidDataException("Pinned corpus/quarantine coverage changed.");
        var manifest=new Sys4NativeStringLifetime759.Manifest{runtimeStringCount=count,sourceIndexSha256=Sys4NativeStringLifetime759.Hash(index),slots=rows.ToArray()};
        var options=new JsonSerializerOptions{WriteIndented=true,IncludeFields=true};
        File.WriteAllText(Path.Combine(output,"string-reference759.json"),JsonSerializer.Serialize(manifest,options));
        using(var stream=new FileStream(Path.Combine(output,"string-reference759.bin"),FileMode.CreateNew,FileAccess.Write))Sys4NativeStringLifetime759.WriteManifest(stream,manifest);
        using(var stream=File.OpenRead(Path.Combine(output,"string-reference759.bin")))
        {
            var parsed=Sys4NativeStringLifetime759.ReadManifest(stream);
            if(parsed.slots.Length!=manifest.slots.Length||parsed.runtimeStringCount!=count||parsed.sourceIndexSha256!=manifest.sourceIndexSha256||
                parsed.slots.Where((row,i)=>row.path!=rows[i].path||row.sha256!=rows[i].sha256||row.iniSha256!=rows[i].iniSha256||row.unicodeSha256!=rows[i].unicodeSha256||row.savedStrings!=rows[i].savedStrings||row.refusedProtected!=rows[i].refusedProtected).Any())throw new InvalidDataException("Reference wire mismatch.");checks++;
        }
        File.WriteAllText(Path.Combine(output,"reference-result759.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_REFERENCE_STRING_LIFETIME",checks,slots=rows.Count,prepared,protectedRefusals=refused,checkedCells=cells,referenceCodec=codec.GetType().FullName,runtimeCodec=Sys4TextEncoding.ShiftJis.GetType().FullName,scope="Independent System.Text.CodePages CP932 scalar reference and I18N runtime byte equality;opaquehashes only. ActualUnityplayerverification remains separate. No source/text/CG/voice view or adoption."},options));
        Console.WriteLine($"PASS reference759 slots={rows.Count} prepared={prepared} protected={refused} cells={cells}");
    }
}
