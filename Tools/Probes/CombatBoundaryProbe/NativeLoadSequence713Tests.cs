using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeLoadSequence713Tests
{
    internal static void Run(string workspace,string output)
    {
        const int Budget=64*1024*1024; // Probe allocation ceiling, not native capacity.
        Directory.CreateDirectory(output);int checks=0,frames=0,slots=0,quarantined=0;
        void Check(bool yes,string id){if(!yes)throw new InvalidDataException("NativeLoad713: "+id);checks++;}
        void Refuse(Action action,string id)
        {try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){checks++;return;}throw new InvalidDataException("NativeLoad713 expected refusal: "+id);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(workspace,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var admission=Sys4NativeGameAdmission711.FromIndex(vfs.Resolve("SYS4INI.BIN").ReadAllBytes());
        using var ledger=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(workspace,"Doc/Game Systems/OpcodeInventory.json")));
        var arities=ledger.RootElement.GetProperty("rows").EnumerateArray().ToDictionary(x=>x.GetProperty("opcode").GetUInt32(),x=>x.GetProperty("catalog_arity").GetInt32());
        int? Arity(uint op)=>arities.TryGetValue(op,out int n)?n:null;
        var sources=new Dictionary<uint,(ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries)>();
        var sourcePins=new List<object>();
        (ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries) Resolve(uint id)
        {
            // Guard before resolution, including when a caller reuses this delegate.
            if(vfs.GetNumericLogicalId(unchecked((int)id)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Quarantined native load source.");
            if(!sources.TryGetValue(id,out var row))
            {
                var entry=vfs.ResolveNumeric(unchecked((int)id));byte[] bytes=entry.ReadAllBytes();
                row=(bytes,Sys4NativeInstructionBoundaries711.Read(bytes,Arity));sources.Add(id,row);
                sourcePins.Add(new{id,entry.LogicalId,sha256=Convert.ToHexString(SHA256.HashData(bytes))});
            }
            return row;
        }
        Sys4NativeSaveSlot710? seed=null;
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        foreach(string path in Directory.EnumerateFiles(Path.Combine(workspace,corpus,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(p=>p,StringComparer.Ordinal))
        {
            byte[] before=File.ReadAllBytes(path);var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(before,Budget));
            if(slot.Frames.Any(f=>vfs.GetNumericLogicalId(unchecked((int)f.ScriptId)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase))){quarantined++;continue;}
            seed??=slot.Cutoff>0?slot:null;
            Check(slot.CutoffParent==BinaryPrimitives.ReadInt32LittleEndian(slot.Container.Payload.Span.Slice(4,4)),"separate raw saved header parent");
            var sequence=Sys4NativeLoadSequence713.Prepare(slot,admission,Resolve,Budget/4);
            Check(sequence.CurrentPhase==Sys4NativeLoadSequence713.Phase.Prepared&&sequence.Pending&&sequence.StagingParent==null&&!sequence.CompletionWrite59398,"prepared without invented parent/completion");
            Refuse(()=>sequence.ResumeAtMarker(0,64),"cannot redirect before entry activation");
            sequence.BeginCallback();Check(sequence.SelectedSlot==0&&sequence.StagingParent==-11,"load callback parent");
            Refuse(()=>sequence.ReturnFromCallback(-10),"host callback is not load callback");
            Check(sequence.CurrentPhase==Sys4NativeLoadSequence713.Phase.Callback,"rejected callback leaves state unchanged");
            var activation=sequence.ReturnFromCallback(-11);
            for(int i=0;i<slot.Frames.Length;i++)
            {
                var saved=slot.Frames[i];var source=Resolve(saved.ScriptId);
                var target=Sys4NativeSaveFrame710.Resolve(saved,source.Source.Span);
                Check(activation.Slot==i&&activation.Parent==(i==0?-1:i-1)&&activation.EntryByte==60&&activation.Frame.Owner.ScriptId==saved.ScriptId,"fresh sequential authored entry and actual load parent");
                Check(activation.Frame.Owner.LocalIntegers.Count==activation.Frame.Owner.LocalIntegerCount&&activation.Frame.Owner.LocalIntegers.All(x=>x.Value==0),"fresh local integer values before authored entry");
                var restored=activation.Frame.Owner.Returns;
                Check(restored.Count==target.ReturnWords.Length,"ordered return depth");
                bool order=true;for(int k=target.ReturnWords.Length-1;k>=0;k--)order&=restored.Pop()==checked((int)(60+4*target.ReturnWords[k]));
                Check(order,"ordered native return footer2 plus3");
                var result=sequence.ResumeAtMarker(i,60); // Metadata driver, not source execution.
                uint? chosen=target.CodeWord??target.BlockWord;
                Check(result.Slot==i&&result.ResumeByte==(chosen.HasValue?checked((int)(60+4*chosen.Value)):60)&&result.Progress==(target.CodeWord.HasValue?3:target.BlockWord.HasValue?0:1),"code before block else continuation");
                Check(result.UpdatedCodeWord==target.CodeWord&&result.UpdatedBlockWord==(target.CodeWord.HasValue?null:target.BlockWord),"updates only native selected target register");
                if(i<slot.Cutoff){Check(result.Next.HasValue&&sequence.Pending&&!sequence.CompletionWrite59398,"next frame remains pending");activation=result.Next!.Value;}
                else Check(!result.Next.HasValue&&!sequence.Pending&&sequence.SelectedSlot==slot.Cutoff&&sequence.StagingParent==slot.CutoffParent&&sequence.CompletionWrite59398,"cutoff restores independent saved header parent");
                frames++;
            }
            Refuse(()=>sequence.ResumeAtMarker(slot.Cutoff,60),"cannot replay completion");
            Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(before),"immutable original slot");slots++;
        }
        if(seed==null)throw new InvalidDataException("NativeLoad713 needs a multi-frame input.");
        // Owned numeric source: five operand-free instructions, then distinct
        // block/code/footer2 tables. No original text/source is executed.
        byte[] own=new byte[60+9*4];void W(byte[] b,int at,int v)=>BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(at,4),v);
        W(own,0,0x34535953);W(own,8,2);W(own,0x20,0x1c);
        for(int n=0;n<3;n++){W(own,0x24+n*8,n==2?2:1);W(own,0x28+n*8,5+n);}
        // Catalog arity is zero for002 and0AE. Do not infer arity from a
        // state-only native handler: registration010 reserves four operands.
        for(int n=0;n<5;n++)W(own,60+n*4,n==1?0xae:0x2);
        W(own,80,1);W(own,84,2);W(own,88,0);W(own,92,1);
        var ownMap=Sys4NativeInstructionBoundaries711.Read(own,Arity);
        (ReadOnlyMemory<byte>,Sys4NativeInstructionBoundaries711) Own(uint id)=>(own,ownMap);
        Sys4NativeSaveSlot710 Mutant(int firstCode,int finalBlock)
        {
            var bytes=new byte[seed.Container.Payload.Length+8];seed.Container.Payload.Span.CopyTo(bytes.AsSpan(8));W(bytes,8+4,-37);
            for(int i=0;i<seed.Frames.Length;i++)
            {
                int f=8+0x5304+i*0x414;W(bytes,f,-79);W(bytes,f+8,2);W(bytes,f+12,0);W(bytes,f+16,1);
                W(bytes,f+0x40c,i==seed.Cutoff?finalBlock:0);W(bytes,f+0x410,i==seed.Cutoff?-1:firstCode);
            }
            return Sys4NativeSaveSlot710.Read(new(seed.Container.Header.ToArray(),bytes,Array.Empty<byte>(),3,20));
        }
        foreach(int firstCode in new[]{0,-1})foreach(int lastBlock in new[]{0,-1})
        {
            var slot=Mutant(firstCode,lastBlock);var seq=Sys4NativeLoadSequence713.Prepare(slot,admission,Own,8);
            var current=seq.BeginWithoutCallback(-23);Check(current.Parent==-23,"absent callback preserves supplied parent");
            Refuse(()=>seq.ResumeAtMarker(1,64),"wrong current slot");Refuse(()=>seq.ResumeAtMarker(0,65),"unaligned continuation");
            for(int i=0;i<=slot.Cutoff;i++)
            {
                int expected=i==slot.Cutoff?(lastBlock<0?72:64):(firstCode<0?64:68);
                var r=seq.ResumeAtMarker(i,72);Check(r.ResumeByte==expected,"synthetic conflicting code/block and absent targets");
                if(i<slot.Cutoff){Check(r.Next!.Value.EntryByte==60&&r.Next.Value.Frame.Owner.LocalIntegers[0]==0,"next frame never begins at saved target");}
            }
            Check(seq.StagingParent==-37,"header parent is not per-frame parent or sequential load parent");
        }
        var preparedSlot=Mutant(0,0);
        Refuse(()=>Sys4NativeLoadSequence713.Prepare(preparedSlot,admission,Own,2),"local budget before publication");
        var changed=(byte[])own.Clone();changed[64]=0x2;
        Refuse(()=>Sys4NativeLoadSequence713.Prepare(preparedSlot,admission,_=>(changed,ownMap),8),"source-bound target validation");
        var candidate=Sys4Vm.CreateNativeSaveCandidate713(preparedSlot,admission,Budget/4,Budget/4,Budget,8,Own);
        Check(candidate.PendingNativeLoad713!=null&&candidate.NativeSaveCandidateIncomplete712,"staged owner is joined to blocked canonical VM");
        candidate.PendingNativeLoad713!.BeginCallback();candidate.PendingNativeLoad713.ReturnFromCallback(-11);
        Refuse(()=>candidate.StepFrame(),"frame subset does not enable candidate execution");
        Check(candidate.FrameCount==0,"candidate blocked before all frame work");
        string file=Path.Combine(output,"result.json");
        File.WriteAllText(file,JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,slots,frames,quarantined,sourcePins,scope="Native3.20 numeric control sequence/fresh local integer-return subset and blocked candidate join. No authored original execution, full aliases, Unity, adoption or rendered2s proof."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS native-load713: {checks} checks; {slots} slots; {frames} frames; quarantine={quarantined}.");
    }
}
