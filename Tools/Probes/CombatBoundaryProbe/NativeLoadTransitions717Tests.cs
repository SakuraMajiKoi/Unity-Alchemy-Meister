using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeLoadTransitions717Tests
{
    internal static void Run(string workspace,string output)
    {
        const int Budget=64*1024*1024; //Owned allocation ceiling only.
        Directory.CreateDirectory(output);int checks=0,slots=0,frames=0,callbacks=0,quarantined=0;
        void Check(bool yes,string id){if(!yes)throw new InvalidDataException("NativeTransitions717: "+id);checks++;}
        void Refuse(Action action,string id)
        {try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException){checks++;return;}throw new InvalidDataException("NativeTransitions717 expected refusal: "+id);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(workspace,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        byte[] indexBytes=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();var admission=Sys4NativeGameAdmission711.FromIndex(indexBytes);
        var index=Sys4IndexReader.Read(indexBytes);
        int callbackId=index.Entries.Select((entry,id)=>(entry,id)).Single(x=>string.Equals(x.entry.Name,"CALLBACK_LOAD.BIN",StringComparison.OrdinalIgnoreCase)).id;
        Check(vfs.GetNumericLogicalId(callbackId)=="CALLBACK_LOAD.BIN","callback numeric identity from actual index, no guessed ordinal");
        using var inventory=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(workspace,"Doc/Game Systems/OpcodeInventory.json")));
        var arities=inventory.RootElement.GetProperty("rows").EnumerateArray().ToDictionary(x=>x.GetProperty("opcode").GetUInt32(),x=>x.GetProperty("catalog_arity").GetInt32());
        int? Arity(uint opcode)=>arities.TryGetValue(opcode,out int n)?n:null;
        var sources=new Dictionary<uint,(ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries)>();
        (ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries) Resolve(uint id)
        {
            if(vfs.GetNumericLogicalId(unchecked((int)id)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Quarantined native source.");
            if(!sources.TryGetValue(id,out var row)){byte[] b=vfs.ResolveNumeric(unchecked((int)id)).ReadAllBytes();row=(b,Sys4NativeInstructionBoundaries711.Read(b,Arity));sources.Add(id,row);}return row;
        }
        var callback=Resolve(unchecked((uint)callbackId));
        string callbackHash=Convert.ToHexString(SHA256.HashData(callback.Source.Span));
        string readableCallback=Path.Combine(workspace,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/CALLBACK_LOAD.TXT");
        string expectedHash=File.ReadLines(readableCallback).Take(2).SelectMany(line=>System.Text.RegularExpressions.Regex.Matches(line,@"\b[0-9A-Fa-f]{64}\b").Select(m=>m.Value)).Single();
        Check(callbackHash.Equals(expectedHash,StringComparison.OrdinalIgnoreCase),"effective callback matches retained Readable source identity");
        Sys4NativeSaveSlot710? seed=null;
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        foreach(string path in Directory.EnumerateFiles(Path.Combine(workspace,corpus,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(x=>x,StringComparer.Ordinal))
        {
            byte[] bytes=File.ReadAllBytes(path);var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(bytes,Budget));
            if(slot.Frames.Any(f=>vfs.GetNumericLogicalId(unchecked((int)f.ScriptId)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase))){quarantined++;continue;}
            if(slot.Cutoff>0)seed??=slot;
            var vm=Sys4Vm.CreateNativeSaveCandidate714(slot,admission,Budget/4,Budget/4,Budget,Budget/4,Resolve);
            var sequence=vm.PendingNativeLoad713!;int events=0;vm.BeforeInstruction+=_=>events++;
            bool hadGlobal=vm.TryGetGlobalInteger(0,out int globalBefore);
            Sys4NativeLoadSequence713.Activation active;
            if((slots&1)==0)
            {
                byte[] bad=callback.Source.ToArray();bad[0]^=1;
                Refuse(()=>vm.StageNativeSaveCallback717(callbackId,vfs,bad,callback.Boundaries,Budget/4),"callback source hash");
                Refuse(()=>vm.StageNativeSaveCallback717(callbackId,vfs,callback.Source.Span,callback.Boundaries,0),"callback bank allocation ceiling");
                Refuse(()=>vm.StageNativeSaveCallback717(callbackId,new NamedCatalog("OTHER.BIN"),callback.Source.Span,callback.Boundaries,Budget/4),"callback catalogue identity");
                Check(sequence.CurrentPhase==Sys4NativeLoadSequence713.Phase.Prepared&&vm.NativeSavedSource716(0)==null,"callback validation precedes publication");
                vm.StageNativeSaveCallback717(callbackId,vfs,callback.Source.Span,callback.Boundaries,Budget/4);
                var old=vm.NativeSavedSource716(0)!;var fields=vm.NativeSavedContextFields716(0)!.Value;
                Check(vm.NativeSavedCallbackStaged717&&old.NumericId==callbackId&&vm.NativeSavedInstructionByte716==60&&vm.NativeInputSlot==0,"actual staged callback source/entry/slot");
                Check(fields.Parent==-11&&fields.ReturnCount==0&&vm.CurrentCallDepth==0&&fields.FirstHistory==-1&&fields.LastHistory==-1,"fresh callback parent and owners");
                Check(vm.NativeContextBlockWord5800C(0)==-1&&vm.NativeSavedCodeWord716(0)==-1&&vm.NativeSavedCallbackLocals717!=null,"callback clear registers and retained raw/shadow layout");
                Check(vm.EntryControlState.Progress==0&&vm.NativeSavedValueSlot714==null,"callback is not saved frame0");
                var preview=sequence.PreviewCallbackReturn717(-11);
                Check(sequence.CurrentPhase==Sys4NativeLoadSequence713.Phase.Callback&&!sequence.IsCurrentActivation(preview),"callback preview is nonmutating");
                if(vm.NativeSavedCallbackLocals717!.Count(0)>0&&preview.Frame.Owner.LocalIntegerCount>0){vm.SetLocalInteger(0,717);Check(preview.Frame.Owner.LocalIntegers[0]==0,"callback local owner distinct from saved frame");}
                int calls=0;
                Refuse(()=>vm.StageNativeSaveCallbackReturn717(new NamedCatalog(""),id=>{calls++;return Resolve(id).Source;}),"callback return without a catalogue name before resolution"); // no refusal by script name (user decision 2026-12-24)
                Check(calls==0&&ReferenceEquals(old,vm.NativeSavedSource716(0)),"the refusal never opens next source or replaces callback");
                Refuse(()=>vm.StageNativeSaveCallbackReturn717(vfs,id=>{byte[] b=Resolve(id).Source.ToArray();b[0]^=1;return b;}),"bad saved source preserves callback");
                Check(sequence.CurrentPhase==Sys4NativeLoadSequence713.Phase.Callback&&vm.NativeSavedCallbackStaged717&&ReferenceEquals(old,vm.NativeSavedSource716(0)),"failed callback return leaves phase/source unchanged");
                Refuse(()=>vm.StepFrame(),"callback staging is not callback execution");
                active=vm.StageNativeSaveCallbackReturn717(vfs,id=>Resolve(id).Source);
                Check(!vm.NativeSavedCallbackStaged717&&vm.NativeSavedCallbackLocals717==null&&!ReferenceEquals(old,vm.NativeSavedSource716(0))&&active.Parent==-1,"parent-11 return replaces callback with fresh saved frame0");
                Refuse(()=>vm.StageNativeSaveCallbackReturn717(vfs,id=>Resolve(id).Source),"duplicate callback return");callbacks++;
            }
            else
            {
                active=sequence.BeginWithoutCallback(-7);vm.StageNativeSaveSourceAliases716(active,vfs,Resolve(active.Frame.Owner.ScriptId).Source.Span);
                Check(vm.NativeSavedContextFields716(0)!.Value.Parent==-7,"no-callback path retains explicit incoming parent");
            }
            for(int n=0;n<slot.Frames.Length;n++)
            {
                var entry=vm.EntryControlState;entry.SetProgress(7); //Owned prior-state sentinel, not native initialization.
                var preview=sequence.PreviewMarker717(n,60);
                int expected=active.Frame.Owner.CodeByte??active.Frame.Owner.BlockByte??60;
                int progress=active.Frame.Owner.CodeByte.HasValue?3:active.Frame.Owner.BlockByte.HasValue?0:1;
                Check(preview.ResumeByte==expected&&preview.Progress==progress&&sequence.CurrentPhase==Sys4NativeLoadSequence713.Phase.InitializingFrame&&sequence.SelectedSlot==n,"preview chooses code/block/continuation without phase mutation");
                Refuse(()=>vm.StageNativeSaveMarker717(61,vfs,id=>Resolve(id).Source),"unaligned continuation");
                if(preview.Next.HasValue)
                {
                    int calls=0;
                    Refuse(()=>vm.StageNativeSaveMarker717(60,new NamedCatalog(""),id=>{calls++;return Resolve(id).Source;}),"next context without a catalogue name before resolution");
                    Check(calls==0&&sequence.SelectedSlot==n&&entry.Progress==7,"failed next-source admission is atomic");
                    Refuse(()=>vm.StageNativeSaveMarker717(60,vfs,id=>{byte[] b=Resolve(id).Source.ToArray();b[0]^=1;return b;}),"next context source hash");
                    Check(sequence.SelectedSlot==n&&vm.NativeSavedInstructionByte716==60&&entry.Progress==7&&vm.NativeSavedSource716(n+1)==null,"bad next source leaves canonical context and control unchanged");
                }
                var result=vm.StageNativeSaveMarker717(60,vfs,id=>Resolve(id).Source);
                Check(result.ResumeByte==expected&&entry.Progress==progress&&vm.NativeSavedResumeByte717(n)==expected,"canonical outgoing PC and entry progress match native marker");
                Check(vm.NativeSavedCodeWord716(n)==(active.Frame.CodeWord.HasValue?checked((int)active.Frame.CodeWord.Value):-1)&&vm.NativeContextBlockWord5800C(n)==(active.Frame.BlockWord.HasValue?checked((int)active.Frame.BlockWord.Value):-1),"separate raw word registers remain words");
                if(result.Next.HasValue)
                {
                    active=result.Next.Value;
                    Check(vm.NativeSavedInstructionByte716==60&&vm.ActiveNativeContextId==n+1&&vm.NativeInputSlot==n+1&&vm.EntryControlState.Progress==0,"next saved source starts at authored entry, not its saved PC");
                    Check(vm.NativeSavedContextFields716(n+1)!.Value.Parent==n,"next canonical context gets sequential parent");
                }
                else Check(vm.NativeSavedInstructionByte716==expected&&sequence.StagingParent==slot.CutoffParent&&sequence.CompletionWrite59398&&!sequence.Pending,"cutoff completion restores header parent and current PC");
                Refuse(()=>vm.StepFrame(),"marker staging never enables original initialization/execution");
                Check(vm.FrameCount==0&&events==0&&vm.NativeContextActivationCount==0&&!vm.NativeSaveBoundary709.Known,"no instruction/frame publication or invented save cutoff");frames++;
            }
            Refuse(()=>vm.StageNativeSaveMarker717(60,vfs,id=>Resolve(id).Source),"completed sequence cannot advance");
            Check(vm.TryGetGlobalInteger(0,out int globalAfter)==hadGlobal&&globalAfter==globalBefore,"callback/marker staging preserves globals");
            Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes),"immutable slot");slots++;
        }
        if(seed==null)throw new InvalidDataException("NativeTransitions717 needs a multi-frame fixture seed.");
        //Owned conflicting/absent targets: copied format envelope, entirely
        //owned source and footer numbers. No authored source executes.
        byte[] own=new byte[96];void W(byte[] b,int at,int v)=>BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(at,4),v);
        W(own,0,0x34535953);W(own,8,2);W(own,0x20,0x1c);
        for(int n=0;n<3;n++){W(own,0x24+n*8,n==2?2:1);W(own,0x28+n*8,5+n);}
        for(int n=0;n<5;n++)W(own,60+n*4,n==1?0xae:2);
        W(own,80,1);W(own,84,2);W(own,88,0);W(own,92,1);
        var ownMap=Sys4NativeInstructionBoundaries711.Read(own,Arity);
        foreach(int codeIndex in new[]{0,-1})foreach(int blockIndex in new[]{0,-1})
        {
            byte[] payload=new byte[seed.Container.Payload.Length+8];seed.Container.Payload.Span.CopyTo(payload.AsSpan(8));W(payload,12,-37);
            for(int n=0;n<seed.Frames.Length;n++){int at=8+0x5304+n*0x414;W(payload,at,-79);W(payload,at+8,2);W(payload,at+12,0);W(payload,at+16,1);W(payload,at+0x40c,blockIndex);W(payload,at+0x410,n==seed.Cutoff?-1:codeIndex);}
            var slot=Sys4NativeSaveSlot710.Read(new(seed.Container.Header.ToArray(),payload,Array.Empty<byte>(),3,20));
            var vm=Sys4Vm.CreateNativeSaveCandidate714(slot,admission,Budget/4,Budget/4,Budget,128,_=>(own,ownMap));
            var active=vm.PendingNativeLoad713!.BeginWithoutCallback(-23);var catalog=new NamedCatalog("OWNED717.BIN");vm.StageNativeSaveSourceAliases716(active,catalog,own);
            for(int n=0;n<=slot.Cutoff;n++)
            {
                bool hasCode=n<slot.Cutoff&&codeIndex>=0;
                int expected=hasCode?68:blockIndex>=0?64:72;int expectedProgress=hasCode?3:blockIndex>=0?0:1;
                var entry=vm.EntryControlState;var result=vm.StageNativeSaveMarker717(72,catalog,_=>own);
                Check(result.ResumeByte==expected&&entry.Progress==expectedProgress&&vm.NativeSavedResumeByte717(n)==expected,"owned conflicting/absent target priority and continuation");
                Check(vm.NativeSavedCodeWord716(n)==(hasCode?2:-1)&&vm.NativeContextBlockWord5800C(n)==(blockIndex>=0?1:-1),"owned code/block WORDS differ from byte PCs");
            }
            Check(vm.PendingNativeLoad713.StagingParent==-37,"owned cutoff parent distinct from frame parent");
        }
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,slots,frames,callbacks,quarantined,sources=sources.Count,callbackSourceSha256=callbackHash,scope="Canonical blocked callback-return/marker control staging and owner aliases only; no original script instruction, authored initialization, normal dispatch/adoption, Unity or readiness proof."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS native-transitions717: {checks} checks; {slots} slots; {frames} frames; {callbacks} staged callbacks; quarantine={quarantined}.");
    }
    private sealed class NamedCatalog : IReadOnlyVfsResourceCatalog
    {
        private readonly string name;internal NamedCatalog(string name){this.name=name;}
        public string GetNumericLogicalId(int id)=>name;public bool HasActiveAppendLayers=>false;
    }
}
