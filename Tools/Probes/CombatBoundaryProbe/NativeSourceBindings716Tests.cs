using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeSourceBindings716Tests
{
    internal static void Run(string workspace,string output)
    {
        const int Budget=64*1024*1024; //Owned test ceiling, not native policy.
        Directory.CreateDirectory(output);int checks=0,slots=0,frames=0,quarantined=0;
        void Check(bool yes,string id){if(!yes)throw new InvalidDataException("NativeSource716: "+id);checks++;}
        void Refuse(Action action,string id)
        {try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException){checks++;return;}throw new InvalidDataException("NativeSource716 expected refusal: "+id);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(workspace,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var admission=Sys4NativeGameAdmission711.FromIndex(vfs.Resolve("SYS4INI.BIN").ReadAllBytes());
        using var inventory=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(workspace,"Doc/Game Systems/OpcodeInventory.json")));
        var arities=inventory.RootElement.GetProperty("rows").EnumerateArray().ToDictionary(x=>x.GetProperty("opcode").GetUInt32(),x=>x.GetProperty("catalog_arity").GetInt32());
        int? Arity(uint opcode)=>arities.TryGetValue(opcode,out int n)?n:null;
        var sources=new Dictionary<uint,(ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries)>();
        (ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries) Resolve(uint id)
        {
            //Opaque source admission precedes VFS resolution, never SC5300.
            if(vfs.GetNumericLogicalId(unchecked((int)id)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Quarantined native source.");
            if(!sources.TryGetValue(id,out var row))
            {byte[] bytes=vfs.ResolveNumeric(unchecked((int)id)).ReadAllBytes();row=(bytes,Sys4NativeInstructionBoundaries711.Read(bytes,Arity));sources.Add(id,row);}
            return row;
        }
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        foreach(string path in Directory.EnumerateFiles(Path.Combine(workspace,corpus,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(x=>x,StringComparer.Ordinal))
        {
            byte[] bytes=File.ReadAllBytes(path);var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(bytes,Budget));
            if(slot.Frames.Any(f=>vfs.GetNumericLogicalId(unchecked((int)f.ScriptId)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase))){quarantined++;continue;}
            var vm=Sys4Vm.CreateNativeSaveCandidate714(slot,admission,Budget/4,Budget/4,Budget,Budget/4,Resolve);
            var sequence=vm.PendingNativeLoad713!;
            //Both already-verified staged branches; no callback instructions run.
            bool callback=(slots&1)==0;Sys4NativeLoadSequence713.Activation active;
            if(callback){sequence.BeginCallback();active=sequence.ReturnFromCallback(-11);}
            else active=sequence.BeginWithoutCallback(-7); //Explicit owned incoming parent, not native default.
            int events=0;vm.BeforeInstruction+=_=>events++;
            for(int n=0;n<slot.Frames.Length;n++)
            {
                var activation=active;var source=Resolve(activation.Frame.Owner.ScriptId);string logical=vfs.GetNumericLogicalId(unchecked((int)activation.Frame.Owner.ScriptId));
                byte[] wrong=source.Source.ToArray();wrong[0]^=1;
                Refuse(()=>vm.StageNativeSaveSourceAliases716(activation,vfs,wrong),"different source hash");
                Refuse(()=>vm.StageNativeSaveSourceAliases716(activation,null!,source.Source.Span),"missing trusted catalogue");
                Check(vm.NativeSavedSource716(n)==null,"validation before context publication");
                Refuse(()=>new Sys4Vm().StageNativeSaveSourceAliases716(activation,vfs,source.Source.Span),"ordinary VM refuses");
                if(slots==0&&n==0)
                {
                    var foreign=Sys4NativeLoadSequence713.Prepare(slot,admission,Resolve,Budget/4,true).BeginWithoutCallback(-1);
                    Refuse(()=>vm.StageNativeSaveSourceAliases716(foreign,vfs,source.Source.Span),"foreign sequence cannot bind");
                    Refuse(()=>vm.StageNativeSaveSourceAliases716(activation,new NamedCatalog("SC5300.BIN"),source.Source.Span),"catalogue quarantine before parsing");
                    Refuse(()=>vm.StageNativeSaveSourceAliases716(activation,new NamedCatalog(""),source.Source.Span),"missing catalogue identity");
                }
                byte[] admitted=source.Source.ToArray();
                var resolved=vm.StageNativeSaveSourceAliases716(activation,vfs,admitted);
                admitted[60]^=0xff;
                Check(ReferenceEquals(vm.NativeSavedSource716(n),resolved)&&resolved.NumericId==unchecked((int)slot.Frames[n].ScriptId)&&resolved.LogicalId==logical,"actual canonical source identity");
                Check(resolved.Script.Instructions.Count==source.Boundaries.Count&&resolved.Script.Instructions[0].ByteOffset==0x3c,"canonical parser matches numeric framing and entry");
                bool numeric=true;
                foreach(var instruction in resolved.Script.Instructions)
                {
                    numeric&=instruction.Opcode==Sys4NativeSaveContainer710.U(source.Source.Span,instruction.ByteOffset);
                    for(int a=0;a<instruction.ArgumentCount;a++)
                    {var argument=instruction.Argument(a);int at=instruction.ByteOffset+4+a*8;numeric&=argument.Type==Sys4NativeSaveContainer710.U(source.Source.Span,at)&&argument.RawValue==Sys4NativeSaveContainer710.U(source.Source.Span,at+4);}
                }
                Check(numeric,"all opcode/operand numbers match immutable bytes after caller buffer mutation");
                Check(vm.NativeSavedInstructionByte716==0x3c&&vm.ActiveNativeContextId==n&&vm.NativeInputSlot==n,"actual active context/input slot and entry PC, never saved shortcut");
                Check(vm.NativeContextBlockWord5800C(n)==(activation.Frame.BlockWord.HasValue?checked((int)activation.Frame.BlockWord.Value):-1),"native block WORD owner");
                Check(vm.NativeSavedCodeWord716(n)==(activation.Frame.CodeWord.HasValue?checked((int)activation.Frame.CodeWord.Value):-1),"independent saved code WORD register");
                var fields=vm.NativeSavedContextFields716(n)!.Value;
                Check(fields.Parent==(n==0?(callback?-1:-7):n-1)&&fields.ReturnCount==slot.Frames[n].ReturnIndices.Length,"canonical parent and restored count59524");
                Check(fields.FirstHistory==-1&&fields.LastHistory==-1,"native fresh histories40E796/40E7A3");
                Check(vm.CurrentCallDepth==fields.ReturnCount&&ReferenceEquals(vm.EntryControlState,activation.Frame.LocalBanks714!.Entry)&&vm.EntryControlState.Progress==0,"same saved returns and fresh entry owner");
                Check(!vm.TryReadPreloadedContext(n,out _,out _,out _,out _,out _,out _),"saved source is not a consumed preload occurrence");
                if(activation.Frame.Owner.LocalIntegerCount>0){vm.SetLocalInteger(0,716);Check(activation.Frame.Owner.LocalIntegers[0]==716,"same actual canonical local owner");}
                Refuse(()=>vm.StageNativeSaveSourceAliases716(activation,vfs,source.Source.Span),"duplicate current source binding");
                Refuse(()=>vm.StepFrame(),"source/context installation retains execution guard");
                Check(vm.FrameCount==0&&events==0&&vm.NativeContextActivationCount==0,"no instructions, callbacks, host activation or frame publication");
                var next=sequence.ResumeAtMarker(n,60);
                Refuse(()=>vm.StageNativeSaveSourceAliases716(activation,vfs,source.Source.Span),"stale source activation");
                if(next.Next.HasValue)active=next.Next.Value;frames++;
            }
            Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes),"immutable original slot");slots++;
        }
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,slots,frames,quarantined,sources=sources.Count,scope="Actual blocked canonical source/context/PC and fresh value aliases only. No authored initialization/callback dispatch, ordinary activation, adoption, Unity or readiness proof."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS native-source716: {checks} checks; {slots} slots; {frames} canonical source/context bindings; quarantine={quarantined}.");
    }
    private sealed class NamedCatalog : IReadOnlyVfsResourceCatalog
    {
        private readonly string name;
        internal NamedCatalog(string name){this.name=name;}
        public string GetNumericLogicalId(int id)=>name;
        public bool HasActiveAppendLayers=>false;
    }
}
