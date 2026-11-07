using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeConfiguration720Tests
{
    internal static void Run(string workspace,string output)
    {
        const int Budget=64*1024*1024;
        Directory.CreateDirectory(output);int checks=0,slots=0,cases=0,quarantined=0;
        void Check(bool yes,string id){if(!yes)throw new InvalidDataException("NativeConfig720: "+id);checks++;}
        void Refuse(Action action,string id)
        {try{action();}catch(Exception e)when(e is InvalidOperationException or ArgumentException or InvalidDataException){checks++;return;}throw new InvalidDataException("NativeConfig720 expected refusal: "+id);}
        string[] corpora={"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"};
        var inputs=corpora.Select(c=>File.ReadAllBytes(Path.Combine(workspace,c,"SYS4REG.INI"))).ToArray();
        var inputHashes=inputs.Select(b=>Convert.ToHexString(SHA256.HashData(b))).ToArray();
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(workspace,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();var admission=Sys4NativeGameAdmission711.FromIndex(index);
        int callbackId=Sys4IndexReader.Read(index).Entries.Select((entry,id)=>(entry,id)).Single(x=>string.Equals(x.entry.Name,"CALLBACK_LOAD.BIN",StringComparison.OrdinalIgnoreCase)).id;
        using var inventory=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(workspace,"Doc/Game Systems/OpcodeInventory.json")));
        var arities=inventory.RootElement.GetProperty("rows").EnumerateArray().ToDictionary(x=>x.GetProperty("opcode").GetUInt32(),x=>x.GetProperty("catalog_arity").GetInt32());
        int? Arity(uint opcode)=>arities.TryGetValue(opcode,out int n)?n:null;
        var sources=new Dictionary<uint,(ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries)>();
        (ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries) Resolve(uint id)
        {
            if(vfs.GetNumericLogicalId(unchecked((int)id)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Quarantined source.");
            if(!sources.TryGetValue(id,out var row)){byte[] b=vfs.ResolveNumeric(unchecked((int)id)).ReadAllBytes();row=(b,Sys4NativeInstructionBoundaries711.Read(b,Arity));sources.Add(id,row);}return row;
        }
        var callback=Resolve(unchecked((uint)callbackId));string hash=Convert.ToHexString(SHA256.HashData(callback.Source.Span));
        using var old=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(workspace,"Tools/Artifacts/Save719/HeadlessA/state-initialization/result.json")));
        Check(hash==old.RootElement.GetProperty("callbackSourceSha256").GetString(),"pinned effective callback");
        Check(BinaryPrimitives.ReadUInt32LittleEndian(callback.Source.Span.Slice(104,4))==0x19b,"next actual authored opcode boundary");
        Sys4NativeSaveSlot710? seed=null;
        for(int corpus=0;corpus<corpora.Length;corpus++)
        foreach(string path in Directory.EnumerateFiles(Path.Combine(workspace,corpora[corpus],"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(x=>x,StringComparer.Ordinal))
        {
            byte[] bytes=File.ReadAllBytes(path);var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(bytes,Budget));
            if(slot.Frames.Any(f=>vfs.GetNumericLogicalId(unchecked((int)f.ScriptId)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase))){quarantined++;continue;}
            seed??=slot;
            var vm=Sys4Vm.CreateNativeSaveCandidate714(slot,admission,Budget/4,Budget/4,Budget,Budget/4,Resolve);
            vm.StageNativeSaveCallback717(callbackId,vfs,callback.Source.Span,callback.Boundaries,Budget/4);
            var config=vm.TextState.Configuration720;
            Check(!config.RestoreInputBound&&!config.RestoreReadTextSkipKnown,"fresh candidate settings are unknown and isolated");
            byte[] input=inputs[corpus].ToArray();vm.BindNativeSaveSettings720(input,input.Length);Array.Fill(input,(byte)0xff);
            Check(config.RestoreInputBound&&config.InputEntryCount==46&&!config.RestoreReadTextSkipKnown,"opaque INI cloned; no guessed setting initialization");
            uint rng=vm.RandomState;int events=0;vm.BeforeInstruction+=_=>events++;vm.AfterInstruction+=_=>events++;
            var result=vm.RunNativeSaveInitialization720(8);
            Check(result.Executed==3&&result.Stop==Sys4NativeInitializationStop718.UnadmittedOpcode&&result.Opcode==0x19b&&result.ByteOffset==104,"actual callback three instructions; stop before19B");
            Check(config.RestoreReadTextSkipKnown&&config.ReadTextSkipValue==0&&!vm.TextState.ReadTextSkipEnabled&&vm.EntryControlState.Progress==3,"authored write reaches canonical configuration cell and Boolean consumer");
            Check(vm.NativeInitializationInstructions718==3&&vm.NativeConfigurationInitializationInstructions720==1&&vm.NativeSavedResumeByte717(0)==104,"actual counters and PC");
            var repeat=vm.RunNativeSaveInitialization720(8);
            Check(repeat.Executed==0&&repeat.Opcode==0x19b&&config.ReadTextSkipValue==0&&vm.NativeConfigurationInitializationInstructions720==1,"unadmitted frontier unchanged");
            Check(vm.FrameCount==0&&events==0&&vm.RandomState==rng&&vm.RandomModuloCount==0&&vm.PendingNativeLoad713!.CurrentPhase==Sys4NativeLoadSequence713.Phase.Callback,"no frames/events/RNG/control dispatch");
            Refuse(()=>vm.StepFrame(),"normal frame still blocked");
            Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes),"native slot unchanged");slots++;
        }
        if(seed==null)throw new InvalidDataException("NativeConfig720 needs seed.");
        Sys4Vm Owned(uint[] code)
        {
            byte[] source=new byte[60+code.Length*4];void W(byte[] b,int at,uint value)=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(at,4),value);
            W(source,0,0x34535953);W(source,8,3);for(int n=1;n<6;n++)W(source,8+n*4,uint.MaxValue);W(source,0x20,0x1c);
            for(int n=0;n<3;n++)W(source,0x28+n*8,(uint)code.Length);
            for(int n=0;n<code.Length;n++)W(source,60+n*4,code[n]);
            var map=Sys4NativeInstructionBoundaries711.Read(source,Arity);
            byte[] payload=new byte[seed.Container.Payload.Length+8];seed.Container.Payload.Span.CopyTo(payload.AsSpan(8));
            for(int n=0;n<seed.Frames.Length;n++){int at=8+0x5304+n*0x414;W(payload,at+8,0);W(payload,at+0x40c,uint.MaxValue);W(payload,at+0x410,uint.MaxValue);}
            var slot=Sys4NativeSaveSlot710.Read(new(seed.Container.Header.ToArray(),payload,Array.Empty<byte>(),3,20));
            var vm=Sys4Vm.CreateNativeSaveCandidate714(slot,admission,Budget/4,Budget/4,Budget,128,_=>(source,map));
            var active=vm.PendingNativeLoad713!.BeginWithoutCallback(-7);vm.StageNativeSaveSourceAliases716(active,new NamedCatalog(),source);return vm;
        }
        foreach(uint tag in new uint[]{0,3,9})foreach(int value in new[]{0,1,-1,int.MinValue,int.MaxValue})
        {
            var vm=Owned(new uint[]{0x1ca,tag,tag==0?unchecked((uint)value):0,2});var config=vm.TextState.Configuration720;
            vm.SetGlobalInteger(0,value);vm.SetLocalInteger(0,value);
            vm.BindNativeSaveSettings720(inputs[0],inputs[0].Length);
            var result=vm.RunNativeSaveInitialization720(1);
            Check(result.Executed==1&&result.Stop==Sys4NativeInitializationStop718.Budget&&vm.EntryControlState.Progress==3,"scalar setter admitted");
            Check(config.ReadTextSkipValue==value&&config.RestoreReadTextSkipKnown&&vm.TextState.ReadTextSkipEnabled==(value!=0),"signed native integer retained; Boolean consumers alias it");
            vm.TextState.ReadTextSkipEnabled=true;Check(config.ReadTextSkipValue==1,"existing Boolean writer uses same cell");
            vm.TextState.ReadTextSkipEnabled=false;Check(config.ReadTextSkipValue==0,"Boolean clear aliases same cell");cases++;
        }
        foreach(int value in new[]{0,1,-1,int.MinValue,int.MaxValue})
        {
            var normal=new Sys4Vm();normal.TextState.Configuration720.SetReadTextSkip(value);
            var script=new Sys4Script(Sys4Header.Parse(callback.Source.ToArray()),new[]{new Sys4Instruction(60,0x1cb,"numeric-query",new[]{new Sys4Argument(3,77)})},72);
            normal.StartRootScript(script,"OWNED720QUERY.BIN");normal.StepFrame(1);
            Check(normal.TryGetGlobalInteger(77,out int observed)&&observed==value,"ordinary canonical1CB reads native integer without Boolean normalization");
        }
        foreach(byte[] input in inputs)
        {
            var vm=Owned(new uint[]{0x1ca,0,1,2});vm.BindNativeSaveSettings720(input,input.Length);var config=vm.TextState.Configuration720;
            foreach(var row in Sys4NativeSettings710.Read(input).Entries)
            {
                Check(config.TryCopyInputValue(row.Section.Span,row.Key.Span,out var copied)&&copied.AsSpan().SequenceEqual(row.Value.Span),"all raw settings retained without application");
                Array.Fill(copied,(byte)0xff);
                Check(config.TryCopyInputValue(row.Section.Span,row.Key.Span,out var next)&&next.AsSpan().SequenceEqual(row.Value.Span),"opaque input values cannot be mutated by caller");
            }
            Refuse(()=>vm.BindNativeSaveSettings720(input,input.Length),"no rebind");
            Check(vm.RunNativeSaveInitialization719(1).Executed==0&&!config.RestoreReadTextSkipKnown,"strict older profile does not gain1CA admission");
        }
        var unbound=Owned(new uint[]{0x1ca,0,1,2});
        Check(unbound.RunNativeSaveInitialization720(1).Stop==Sys4NativeInitializationStop718.UnadmittedConfiguration&&unbound.NativeSavedInstructionByte716==60&&!unbound.TextState.Configuration720.RestoreReadTextSkipKnown,"unbound config refuses before native write");
        Refuse(()=>unbound.BindNativeSaveSettings720(inputs[0],inputs[0].Length-1),"input budget");
        Check(!unbound.TextState.Configuration720.RestoreInputBound,"budget failure atomic");
        byte[] malformed={0};Refuse(()=>unbound.BindNativeSaveSettings720(malformed,malformed.Length),"invalid input");
        Check(!unbound.TextState.Configuration720.RestoreInputBound,"parse failure atomic");
        var thread=Task.Run(()=>{try{unbound.BindNativeSaveSettings720(inputs[0],inputs[0].Length);return false;}catch(InvalidOperationException){return true;}}).GetAwaiter().GetResult();
        Check(thread&&!unbound.TextState.Configuration720.RestoreInputBound,"construction thread enforced");
        foreach(var code in new[]{new uint[]{0x1ca,6,0,2},new uint[]{0x1ca,1,0,2},new uint[]{0x1ca,3,uint.MaxValue,2},new uint[]{0x1ca,0,0}})
        {
            var vm=Owned(code);vm.BindNativeSaveSettings720(inputs[0],inputs[0].Length);vm.TextState.Configuration720.SetReadTextSkip(720);
            var result=vm.RunNativeSaveInitialization720(1);
            Check(result.Executed==0&&vm.NativeSavedInstructionByte716==60&&vm.EntryControlState.Progress==0&&vm.TextState.Configuration720.ReadTextSkipValue==720&&!vm.TextState.Configuration720.RestoreReadTextSkipKnown,"invalid operand/continuation refuses atomically");
        }
        var first=Owned(new uint[]{0x1ca,0,1,2});var second=Owned(new uint[]{0x1ca,0,0,2});
        first.BindNativeSaveSettings720(inputs[0],inputs[0].Length);second.BindNativeSaveSettings720(inputs[0],inputs[0].Length);first.RunNativeSaveInitialization720(1);
        Check(first.TextState.ReadTextSkipEnabled&&!second.TextState.ReadTextSkipEnabled&&!ReferenceEquals(first.TextState.Configuration720,second.TextState.Configuration720)&&!second.TextState.Configuration720.RestoreReadTextSkipKnown,"fresh candidates never share settings");
        Refuse(()=>new Sys4Vm().RunNativeSaveInitialization720(1),"ordinary VM refused");
        Refuse(()=>new Sys4Vm().BindNativeSaveSettings720(inputs[0],inputs[0].Length),"ordinary VM bind refused");
        Refuse(()=>unbound.RunNativeSaveInitialization720(-1),"negative budget");
        for(int n=0;n<corpora.Length;n++)Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(workspace,corpora[n],"SYS4REG.INI"))))==inputHashes[n],"immutable INI");
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,slots,authoredInstructions=slots*3,directSetterCases=cases,quarantined,callbackSourceSha256=hash,inputHashes,frontier=new{byteOffset=104,opcode=0x19b},scope="Registered1CA direct scalar setter, one canonical integer cell and opaque isolated INI inputs only. Other settings remain unapplied; normal frames/control/services/adoption/rendered readiness unproved."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS native-config720: {checks} checks; {slots*3} authored instructions; {cases} scalar cases; frontier=0x19B@0x68; quarantine={quarantined}.");
    }
    private sealed class NamedCatalog : IReadOnlyVfsResourceCatalog
    {public string GetNumericLogicalId(int id)=>"OWNED720.BIN";public bool HasActiveAppendLayers=>false;}
}
