using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeLocalBanks714Tests
{
    internal static void Run(string workspace,string output)
    {
        const int Budget=64*1024*1024; // Probe ceiling, not a native constant.
        Directory.CreateDirectory(output);int checks=0,slots=0,frames=0,quarantined=0,aliasFrames=0;
        void Check(bool yes,string id){if(!yes)throw new InvalidDataException("NativeLocal714: "+id);checks++;}
        void Refuse(Action action,string id)
        {try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){checks++;return;}throw new InvalidDataException("NativeLocal714 expected refusal: "+id);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(workspace,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var admission=Sys4NativeGameAdmission711.FromIndex(vfs.Resolve("SYS4INI.BIN").ReadAllBytes());
        using var inventory=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(workspace,"Doc/Game Systems/OpcodeInventory.json")));
        var arities=inventory.RootElement.GetProperty("rows").EnumerateArray().ToDictionary(x=>x.GetProperty("opcode").GetUInt32(),x=>x.GetProperty("catalog_arity").GetInt32());
        int? Arity(uint opcode)=>arities.TryGetValue(opcode,out int n)?n:null;
        var sources=new Dictionary<uint,(ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries)>();
        (ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries) Resolve(uint id)
        {
            if(vfs.GetNumericLogicalId(unchecked((int)id)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Quarantined native source.");
            if(!sources.TryGetValue(id,out var row))
            {
                byte[] bytes=vfs.ResolveNumeric(unchecked((int)id)).ReadAllBytes();
                row=(bytes,Sys4NativeInstructionBoundaries711.Read(bytes,Arity));sources.Add(id,row);
            }
            return row;
        }
        Sys4NativeSaveSlot710? seed=null;
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        {
            bool joined=false;
            foreach(string path in Directory.EnumerateFiles(Path.Combine(workspace,corpus,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(x=>x,StringComparer.Ordinal))
            {
                byte[] bytes=File.ReadAllBytes(path);var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(bytes,Budget));
                if(slot.Frames.Any(f=>vfs.GetNumericLogicalId(unchecked((int)f.ScriptId)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase))){quarantined++;continue;}
                if(slot.Cutoff>0)seed??=slot;
                var seq=Sys4NativeLoadSequence713.Prepare(slot,admission,Resolve,Budget/4,true);
                var active=seq.BeginWithoutCallback(-1); // Owned supplied parent, not a native default claim.
                for(int n=0;n<slot.Frames.Length;n++)
                {
                    var local=active.Frame.LocalBanks714!;var source=Resolve(slot.Frames[n].ScriptId).Source;
                    long expectedWords=0;
                    for(int bank=0;bank<6;bank++)
                    {
                        uint bound=BinaryPrimitives.ReadUInt32LittleEndian(source.Span.Slice(8+bank*4,4));
                        int expected=bound==uint.MaxValue?0:checked((int)bound+1);
                        Check(local.Count(bank)==expected,"all distinct header bank extents");
                        expectedWords+=(long)expected*(bank==2?7:bank>=3?3:1);
                    }
                    Check(local.NativeBankAndShadowWords==expectedWords,"aggregate native layout budget");
                    Check(local.Floats.Count==local.Count(1)&&local.Floats.All(p=>BitConverter.SingleToInt32Bits(p.Value)==0),"known fresh positive-zero float bits");
                    //715 native409850 proves empty values;714's deliberately
                    // unknown string oracle is superseded by this new evidence.
                    Check(local.Entry.Progress==0&&local.Strings.Count==local.Count(2)&&local.Strings.All(p=>p.Value.Length==0),"fresh entry and all verified empty string values");
                    bool raw=true;
                    for(int bank=0;bank<3;bank++)
                    {
                        for(uint i=0;i<(uint)local.Count(bank+3);i++)raw&=local.RawPointer(bank,i)==0&&local.ShadowWord(bank,i,0)==uint.MaxValue&&local.ShadowWord(bank,i,1)==uint.MaxValue;
                        int b=bank;uint end=(uint)local.Count(bank+3);Refuse(()=>local.RawPointer(b,end),"raw pointer upper bound");Refuse(()=>local.ShadowWord(b,end,0),"shadow upper bound");
                    }
                    Check(raw,"all raw pointer zeroes and separate FF pairs");
                    Check(!local.IntegerPointers.TryGetValue(0,out _)&&!local.StringPointers.ContainsKey(0),"raw null does not become global cell0");
                    var next=seq.ResumeAtMarker(n,60);if(next.Next.HasValue)active=next.Next.Value;frames++;
                }
                if(!joined)
                {
                    var candidate=Sys4Vm.CreateNativeSaveCandidate714(slot,admission,Budget/4,Budget/4,Budget,Budget/4,Resolve);
                    var sequence=candidate.PendingNativeLoad713!;sequence.BeginCallback();var activation=sequence.ReturnFromCallback(-11);
                    var other=Sys4Vm.CreateNativeSaveCandidate714(slot,admission,Budget/4,Budget/4,Budget,Budget/4,Resolve);
                    var otherActivation=other.PendingNativeLoad713!.BeginWithoutCallback(-1);
                    Refuse(()=>candidate.StageNativeSaveValueAliases714(otherActivation),"foreign frame cannot alias candidate");
                    Refuse(()=>new Sys4Vm().StageNativeSaveValueAliases714(activation),"ordinary VM cannot stage save aliases");
                    for(int n=0;n<=slot.Cutoff;n++)
                    {
                        candidate.StageNativeSaveValueAliases714(activation);var local=activation.Frame.LocalBanks714!;
                        Check(candidate.NativeSavedValueSlot714==n&&candidate.NativeInputSlot==n&&ReferenceEquals(candidate.EntryControlState,local.Entry),"actual VM entry/selected value aliases");
                        bool integers=true;for(uint i=0;i<(uint)local.Count(0);i++)integers&=candidate.TryGetLocalInteger(i,out int v)&&v==0;
                        bool floats=true;for(uint i=0;i<(uint)local.Count(1);i++)floats&=candidate.TryGetLocalFloat(i,out float v)&&BitConverter.SingleToInt32Bits(v)==0;
                        Check(integers&&!candidate.TryGetLocalInteger((uint)local.Count(0),out _),"actual canonical local integers and bound");
                        Check(floats&&!candidate.TryGetLocalFloat((uint)local.Count(1),out _),"actual canonical local float bits and bound");
                        Check(candidate.CurrentCallDepth==slot.Frames[n].ReturnIndices.Length,"actual canonical saved return owner");
                        bool strings=true;for(uint i=0;i<(uint)local.Count(2);i++)strings&=candidate.TryGetLocalString(i,out string v)&&v.Length==0;
                        Check(strings&&!candidate.TryGetLocalString((uint)local.Count(2),out _),"actual canonical fresh string values and bound");
                        if(local.Count(2)>0){local.Strings[0]="owned-string715";Check(candidate.TryGetLocalString(0,out string changedString)&&changedString=="owned-string715","string alias reaches same fresh canonical owner");}
                        if(local.Count(0)>0){candidate.SetLocalInteger(0,714);Check(activation.Frame.Owner.LocalIntegers[0]==714,"live integer alias reaches same owner");}
                        if(local.Count(1)>0){candidate.SetLocalFloat(0,7.25f);Check(local.Floats[0]==7.25f,"live float alias reaches same owner");}
                        Refuse(()=>candidate.StepFrame(),"value alias join never bypasses candidate guard");
                        Check(candidate.FrameCount==0&&candidate.ActiveNativeContextId==null,"no frame publication or active native context");
                        var previous=activation;var result=sequence.ResumeAtMarker(n,60);
                        Refuse(()=>candidate.StageNativeSaveValueAliases714(previous),"stale activation cannot rebind values");
                        if(result.Next.HasValue)activation=result.Next.Value;aliasFrames++;
                    }
                    joined=true;
                }
                Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes),"immutable slot");slots++;
            }
        }
        // Owned zero-operand instructions + three empty footer tables. Distinct
        // bounds make using bank3's count for all shadows falsifiable.
        byte[] own=new byte[64];void W(int at,uint v)=>BinaryPrimitives.WriteUInt32LittleEndian(own.AsSpan(at,4),v);
        W(0,0x34535953);W(0x20,0x1c);W(60,2);
        for(int bank=0;bank<6;bank++)W(8+bank*4,(uint)bank);
        for(int n=0;n<3;n++)W(0x28+n*8,1);
        var ownMap=Sys4NativeInstructionBoundaries711.Read(own,Arity);var test=Sys4NativeLocalBanks714.Create(own,ownMap,69);
        Check(test.NativeBankAndShadowWords==69&&test.Count(3)==4&&test.Count(4)==5&&test.Count(5)==6,"distinct pointer-shadow lengths");
        Refuse(()=>Sys4NativeLocalBanks714.Create(own,ownMap,68),"one native word over total budget");
        Refuse(()=>Sys4NativeLocalBanks714.Create(own,ownMap,-1),"negative aggregate budget");
        Refuse(()=>test.ShadowWord(0,0,2),"invalid shadow component");
        Refuse(()=>test.RawPointer(3,0),"invalid pointer bank");
        if(seed==null)throw new InvalidDataException("NativeLocal714 needs a multi-frame input.");
        var payload=new byte[seed.Container.Payload.Length+8];seed.Container.Payload.Span.CopyTo(payload.AsSpan(8));
        for(int n=0;n<seed.Frames.Length;n++)
        {
            int at=8+0x5304+n*0x414;
            BinaryPrimitives.WriteInt32LittleEndian(payload.AsSpan(at+8,4),0);
            BinaryPrimitives.WriteInt32LittleEndian(payload.AsSpan(at+0x40c,4),-1);
            BinaryPrimitives.WriteInt32LittleEndian(payload.AsSpan(at+0x410,4),-1);
        }
        var multi=Sys4NativeSaveSlot710.Read(new(seed.Container.Header.ToArray(),payload,Array.Empty<byte>(),3,20));
        int totalWords=checked(69*multi.Frames.Length);
        Refuse(()=>Sys4NativeLoadSequence713.Prepare(multi,admission,_=>(own,ownMap),totalWords-1,true),"whole slot budget before owner allocation");
        var exact=Sys4NativeLoadSequence713.Prepare(multi,admission,_=>(own,ownMap),totalWords,true);
        Check(exact.Pending&&exact.CurrentPhase==Sys4NativeLoadSequence713.Phase.Prepared,"exact whole slot budget admits staged sequence");
        W(8,uint.MaxValue);Refuse(()=>Sys4NativeLocalBanks714.Create(own,ownMap,69),"source identity before allocation");
        for(int bank=0;bank<6;bank++)W(8+bank*4,uint.MaxValue);
        var zeroMap=Sys4NativeInstructionBoundaries711.Read(own,Arity);var empty=Sys4NativeLocalBanks714.Create(own,zeroMap,0);
        Check(Enumerable.Range(0,6).All(b=>empty.Count(b)==0)&&empty.NativeBankAndShadowWords==0,"native minus-one empty bounds");
        W(0x18,0x80000000);var oversized=Sys4NativeInstructionBoundaries711.Read(own,Arity);
        Refuse(()=>Sys4NativeLocalBanks714.Create(own,oversized,int.MaxValue),"oversized native bound refuses before allocation");
        // Retained native4198D0 dereferences raw pointer6/C directly. Our
        // supported managed path must refuse an unbound pointer rather than
        // silently treating it as the valid global address at cell0.
        foreach(uint pointerTag in new uint[]{6,12})
        {
            byte[] header=new byte[60];"SYS4433"u8.CopyTo(header);header[0x20]=0x1c;
            var unbound=new Sys4Script(Sys4Header.Parse(header),new[]{new Sys4Instruction(60,0x55,"owned-unbound715",new[]{new Sys4Argument(3,0),new Sys4Argument(pointerTag,0)})},80);
            var vm=new Sys4Vm{UseNativeIntegerKernel=false};vm.SetGlobalInteger(0,715);
            vm.StartRootScript(unbound,"OWNED-UNBOUND715.BIN");var trace=vm.StepFrame(1);
            Check(trace.StopReason==Sys4VmStopReason.InvalidOperand,"unbound pointer refuses in actual managed handler");
            Check(vm.TryGetGlobalInteger(0,out int cell)&&cell==715,"unbound pointer did not alias global cell0");
        }
        var pins=sources.Select(p=>new{id=p.Key,sha256=Convert.ToHexString(SHA256.HashData(p.Value.Source.Span))}).ToArray();
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,slots,frames,aliasFrames,quarantined,sourcePins=pins,scope="Fresh positional local bank/shadow layout and blocked canonical integer/float/empty-string/return/entry/value-slot aliases.715 native string-constructor evidence supersedes prior unknown-string oracle. No original script execution, pointer relocation, live input/source/context/callback/adoption/Unity/readiness proof."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS native-local714: {checks} checks; {slots} slots; {frames} frames; {aliasFrames} canonical value-alias frames.");
    }
}
