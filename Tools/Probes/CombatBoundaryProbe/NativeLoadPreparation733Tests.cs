using System.Text.Json;
using System.Security.Cryptography;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeLoadPreparation733Tests
{
    internal static void Run(string root,string output)
    {
        const int Budget=64*1024*1024;
        int checks=0,slots=0,frames=0,protectedRefusals=0,preparedSlots=0;var summary=new List<object>();
        void Check(bool value,string why){checks++;if(!value)throw new InvalidDataException("Load733: "+why);}
        void Refuse(Action action,string why)
        {try{action();}catch(Exception e)when(e is InvalidOperationException or ArgumentException or InvalidDataException or NotSupportedException){checks++;return;}throw new InvalidDataException("Expected load refusal: "+why);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        using var inventory=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Doc/Game Systems/OpcodeInventory.json")));
        var arities=inventory.RootElement.GetProperty("rows").EnumerateArray().ToDictionary(x=>x.GetProperty("opcode").GetUInt32(),x=>x.GetProperty("catalog_arity").GetInt32());
        int? Arity(uint op)=>arities.TryGetValue(op,out int n)?n:null;
        var registered=Sys4CanonicalRegisteredSources.Read(vfs);
        byte[]? seed=null,seedIni=null;Sys4NativeLoadPreparation733? first=null;
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        {
            byte[] ini=File.ReadAllBytes(Path.Combine(root,corpus,"SYS4REG.INI"));
            foreach(string path in Directory.EnumerateFiles(Path.Combine(root,corpus,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(p=>p,StringComparer.Ordinal))
            {
                byte[] file=File.ReadAllBytes(path);var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(file,Budget));
                slots++;frames+=slot.Frames.Length;
                bool protectedSource=slot.Frames.Any(f=>!registered.CanPrepareCold(unchecked((int)f.ScriptId))||vfs.GetNumericLogicalId(unchecked((int)f.ScriptId)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase));
                if(protectedSource)
                {
                    Refuse(()=>Sys4NativeLoadPreparation733.Prepare(vfs,file,ini,Arity,Budget,Budget),"protected saved frame requires reconstructed origin capability");
                    Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(file),"refused protected slot immutable");
                    summary.Add(new{fixture=Path.GetRelativePath(root,path),status="REFUSED_PROTECTED_SOURCE_BEFORE_RESOLUTION"});protectedRefusals++;continue;
                }
                var prepared=Sys4NativeLoadPreparation733.Prepare(vfs,file,ini,Arity,Budget,Budget);
                preparedSlots++;
                var vm=prepared.Candidate;seed??=file;seedIni??=ini;first??=prepared;
                Check(vm.NativeSaveCandidateIncomplete712&&vm.FrameCount==0&&vm.NativeInitializationInstructions718==0&&!prepared.PrefixAttempted,"preparation executes no instructions/frames/resource effects");
                Check(vm.NativeSavedCallbackStaged717&&vm.NativeSavedResumeByte717(0)==60&&vm.PendingNativeLoad713!.CurrentPhase==Sys4NativeLoadSequence713.Phase.Callback,"actual canonical callback context staged at ordinary entry");
                Check(prepared.Cutoff==slot.Cutoff&&prepared.RootScriptId==slot.Frames[0].ScriptId,"frame route identity retained");
                foreach(uint id in slot.Frames.Select(f=>f.ScriptId).Distinct())
                    Check(prepared.Sources.Any(s=>s.Id==id),"all saved sources pinned before candidate publication");
                Check(prepared.Sources.Any(s=>s.LogicalId=="CALLBACK_LOAD.BIN")&&prepared.Sources.All(s=>s.Sha256.Length==64),"callback and every source have immutable effective-byte identities");
                Check(vm.AudioState.BgmSoundId==slot.MusicTrack724&&vm.AudioState.NativeBgm==null&&vm.AudioState.NativeSavedSeManager729!=null&&!vm.AudioState.NativeSavedSeManager729.HasAnyBinding729,"saved music/SE identity joins same unbound canonical audio owner");
                Check(vm.TextState.Configuration720.RestoreInputBound&&!vm.TryReadNativeRestoreHostFlags719(0x200,out _),"INI bound; unknown music caller flag never invented");
                Refuse(()=>vm.StepFrame(),"normal execution remains refused");
                Refuse(()=>prepared.RunAdmittedPrefix(null!,null!,32,4096),"no prefix execution without owned services");
                Check(!prepared.PrefixAttempted&&vm.NativeInitializationInstructions718==0,"failed service preflight is effect free");
                Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(file),"original DAT immutable");
                summary.Add(new{fixture=Path.GetRelativePath(root,path),root=prepared.RootScriptId,cutoff=prepared.Cutoff,sources=prepared.Sources.Select(s=>new{id=s.Id,name=s.LogicalId,sha256=s.Sha256})});
            }
            Check(File.ReadAllBytes(Path.Combine(root,corpus,"SYS4REG.INI")).AsSpan().SequenceEqual(ini),"original INI immutable");
        }
        if(seed==null||seedIni==null||first==null)throw new InvalidDataException("Missing immutable fixtures");
        var again=Sys4NativeLoadPreparation733.Prepare(vfs,seed,seedIni,Arity,Budget,Budget);
        Check(!ReferenceEquals(first.Candidate,again.Candidate)&&!ReferenceEquals(first.Candidate.AudioState.NativeSavedSeManager729,again.Candidate.AudioState.NativeSavedSeManager729)&&!ReferenceEquals(first.Candidate.NativeSavedRecordGraph723,again.Candidate.NativeSavedRecordGraph723),"repeated preparation creates isolated VM/SE/record owners");
        uint rng=first.Candidate.RandomState;int track=first.Candidate.AudioState.BgmSoundId;
        byte[] modified=seed.ToArray(),iniCopy=seedIni.ToArray();
        var snapshot=Sys4NativeLoadPreparation733.Prepare(vfs,modified,iniCopy,Arity,Budget,Budget);
        Array.Fill(modified,(byte)0);Array.Fill(iniCopy,(byte)0);
        Check(snapshot.Candidate.AudioState.BgmSoundId==track&&snapshot.Candidate.PendingNativeLoad713!.CurrentPhase==Sys4NativeLoadSequence713.Phase.Callback,"caller input mutation cannot alter prepared values/phase");
        Refuse(()=>Sys4NativeLoadPreparation733.Prepare(vfs,seed,seedIni,Arity,Budget,0),"source closure budget");
        Refuse(()=>Sys4NativeLoadPreparation733.Prepare(vfs,seed,seedIni,_=>null,Budget,Budget),"unknown opcode framing refuses");
        Refuse(()=>Sys4NativeLoadPreparation733.Prepare(vfs,new byte[8],seedIni,Arity,Budget,Budget),"truncated DAT");
        Refuse(()=>Sys4NativeLoadPreparation733.Prepare(vfs,seed,seedIni,Arity,8,Budget),"raw input budget before allocation");
        Refuse(()=>Sys4NativeLoadPreparation733.Prepare(vfs,seed,System.Text.Encoding.ASCII.GetBytes("[sound]\nMusic=2147483648\n"),Arity,Budget,Budget),"invalid sound input before publication");
        Check(first.Candidate.RandomState==rng&&first.Candidate.NativeInitializationInstructions718==0&&!first.Candidate.NativeSavedSeReloadAttempted729,"rejected independent loads preserve prior candidate");
        File.WriteAllText(Path.Combine(output,"load-preparation733.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,slots,frames,preparedSlots,protectedRefusals,summary,
            scope="Read-only DAT+INI+effective-VFS frame/callback preparation, immutable source pins, canonical owner isolation and pre-effect service refusal. No initialized Title caller, resource reload, callback execution, adoption, resumed gameplay or loading-performance acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS load preparation733: {checks} checks/{slots} original slots/{frames} saved frames; {preparedSlots} prepared/{protectedRefusals} protected refusals; no gameplay/adoption.");
    }
}
