using System.Buffers.Binary;
using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeInitialization718Tests
{
    private sealed record ScalarCase(uint Op,uint Dest,uint Left,uint Right,int A,int B);
    internal static void Run(string workspace,string output)
    {
        const int Budget=64*1024*1024; //Owned probe ceiling, not a native constant.
        Directory.CreateDirectory(output);int checks=0,slots=0,quarantined=0,scalarCases=0;
        void Check(bool yes,string id){if(!yes)throw new InvalidDataException("NativeInitialization718: "+id);checks++;}
        void Refuse(Action action,string id)
        {try{action();}catch(Exception e)when(e is InvalidOperationException or ArgumentException){checks++;return;}throw new InvalidDataException("NativeInitialization718 expected refusal: "+id);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(workspace,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        byte[] indexBytes=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();var admission=Sys4NativeGameAdmission711.FromIndex(indexBytes);
        int callbackId=Sys4IndexReader.Read(indexBytes).Entries.Select((entry,id)=>(entry,id)).Single(x=>string.Equals(x.entry.Name,"CALLBACK_LOAD.BIN",StringComparison.OrdinalIgnoreCase)).id;
        using var inventory=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(workspace,"Doc/Game Systems/OpcodeInventory.json")));
        var arities=inventory.RootElement.GetProperty("rows").EnumerateArray().ToDictionary(x=>x.GetProperty("opcode").GetUInt32(),x=>x.GetProperty("catalog_arity").GetInt32());
        int? Arity(uint opcode)=>arities.TryGetValue(opcode,out int n)?n:null;
        var sources=new Dictionary<uint,(ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries)>();
        (ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries) Resolve(uint id)
        {
            if(vfs.GetNumericLogicalId(unchecked((int)id)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Quarantined native source.");
            if(!sources.TryGetValue(id,out var row)){byte[] b=vfs.ResolveNumeric(unchecked((int)id)).ReadAllBytes();row=(b,Sys4NativeInstructionBoundaries711.Read(b,Arity));sources.Add(id,row);}return row;
        }
        var callback=Resolve(unchecked((uint)callbackId));string callbackHash=Convert.ToHexString(SHA256.HashData(callback.Source.Span));
        string expectedHash=File.ReadLines(Path.Combine(workspace,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/CALLBACK_LOAD.TXT")).Take(2).SelectMany(line=>System.Text.RegularExpressions.Regex.Matches(line,@"\b[0-9A-Fa-f]{64}\b").Select(m=>m.Value)).Single();
        Check(callbackHash.Equals(expectedHash,StringComparison.OrdinalIgnoreCase),"effective callback identity matches immutable Readable metadata");
        uint U(ReadOnlySpan<byte> bytes,int at)=>BinaryPrimitives.ReadUInt32LittleEndian(bytes.Slice(at,4));
        Check(U(callback.Source.Span,60)==0x55&&U(callback.Source.Span,64)==9&&U(callback.Source.Span,72)==0&&U(callback.Source.Span,80)==0x88,"pinned callback first assignment and next opcode framing");
        uint destination=U(callback.Source.Span,68);int assigned=unchecked((int)U(callback.Source.Span,76));Sys4NativeSaveSlot710? seed=null;
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        foreach(string path in Directory.EnumerateFiles(Path.Combine(workspace,corpus,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(x=>x,StringComparer.Ordinal))
        {
            byte[] bytes=File.ReadAllBytes(path);var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(bytes,Budget));
            if(slot.Frames.Any(f=>vfs.GetNumericLogicalId(unchecked((int)f.ScriptId)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase))){quarantined++;continue;}
            seed??=slot;
            var vm=Sys4Vm.CreateNativeSaveCandidate714(slot,admission,Budget/4,Budget/4,Budget,Budget/4,Resolve);
            Refuse(()=>vm.RunNativeSaveInitialization718(1),"unbound candidate cannot initialize");
            vm.StageNativeSaveCallback717(callbackId,vfs,callback.Source.Span,callback.Boundaries,Budget/4);
            int events=0;vm.BeforeInstruction+=_=>events++;vm.AfterInstruction+=_=>events++;
            bool known=vm.TryGetGlobalInteger(0,out int global);uint rng=vm.RandomState;
            var zero=vm.RunNativeSaveInitialization718(0);
            Check(zero.Stop==Sys4NativeInitializationStop718.Budget&&zero.Executed==0&&vm.NativeSavedInstructionByte716==60&&vm.EntryControlState.Progress==0,"zero budget never executes or writes progress");
            var result=vm.RunNativeSaveInitialization718(8);
            Check(result.Stop==Sys4NativeInitializationStop718.UnadmittedOpcode&&result.Executed==1&&result.ByteOffset==80&&result.Opcode==0x88,"actual authored callback stops BEFORE unadmitted input-owner operation");
            Check(vm.TryGetLocalInteger(destination,out int value)&&value==assigned&&vm.EntryControlState.Progress==5,"authored assignment and native marker5 applied to actual canonical locals");
            Check(vm.NativeSavedInstructionByte716==80&&vm.NativeSavedResumeByte717(0)==80&&vm.NativeInitializationInstructions718==1,"actual current source PC and initialization count");
            var repeat=vm.RunNativeSaveInitialization718(8);
            Check(repeat.Executed==0&&repeat.Stop==result.Stop&&repeat.ByteOffset==80&&vm.NativeInitializationInstructions718==1&&vm.EntryControlState.Progress==5,"frontier refusal is nonmutating and never skips opcode");
            Check(vm.RandomState==rng&&vm.RandomModuloCount==0&&vm.TryGetGlobalInteger(0,out int after)==known&&after==global,"no RNG draw or unrelated global write");
            Check(vm.FrameCount==0&&events==0&&vm.NativeHostCallbackActivationCount==0&&vm.PendingNativeLoad713!.CurrentPhase==Sys4NativeLoadSequence713.Phase.Callback,"no normal event/frame/host dispatch or false callback completion");
            Refuse(()=>vm.StepFrame(),"normal execution stays blocked after admitted initialization");
            Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes),"immutable slot");slots++;
        }
        if(seed==null)throw new InvalidDataException("NativeInitialization718 requires a fixture seed.");
        Refuse(()=>new Sys4Vm().RunNativeSaveInitialization718(1),"ordinary VM cannot enter restoration executor");

        //Owned linear program exercises existing canonical scalar handlers;
        //independent BigInteger equations supply the value oracle.
        var pairs=new[]{(0,0),(1,1),(-1,1),(int.MaxValue,1),(int.MinValue,1),(int.MinValue,2),(-7,3),(7,-3),(int.MaxValue,int.MinValue),(1,32),(-1,33),(0,-1)};
        var cases=new List<ScalarCase>();
        for(uint op=0x50;op<=0x5f;op++)foreach(uint dest in new uint[]{3,9})foreach(uint left in new uint[]{0,3,9})foreach(uint right in op==0x55?new uint[]{0}:new uint[]{0,3,9})foreach(var pair in pairs)
        {if(op is 0x53 or 0x54&&(pair.Item2==0||pair.Item1==int.MinValue&&pair.Item2==-1))continue;cases.Add(new(op,dest,left,right,pair.Item1,pair.Item2));}
        var code=new List<uint>();
        foreach(var c in cases)
        {
            code.Add(c.Op);code.Add(c.Dest);code.Add(2);code.Add(c.Left);code.Add(c.Left==0?unchecked((uint)c.A):0);
            if(c.Op!=0x55){code.Add(c.Right);code.Add(c.Right==0?unchecked((uint)c.B):1);}
        }
        code.Add(2);
        byte[] Encode(IReadOnlyList<uint> words)
        {
            byte[] bytes=new byte[60+words.Count*4];void W(int at,uint v)=>BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(at,4),v);
            W(0,0x34535953);W(8,3);for(int n=1;n<6;n++)W(8+n*4,uint.MaxValue);W(0x20,0x1c);
            for(int n=0;n<3;n++){W(0x24+n*8,0);W(0x28+n*8,(uint)words.Count);}
            for(int n=0;n<words.Count;n++)W(60+n*4,words[n]);return bytes;
        }
        var catalog=new NamedCatalog();
        Sys4Vm Owned(byte[] source)
        {
            var map=Sys4NativeInstructionBoundaries711.Read(source,Arity);
            byte[] payload=new byte[seed.Container.Payload.Length+8];seed.Container.Payload.Span.CopyTo(payload.AsSpan(8));
            void W(int at,int v)=>BinaryPrimitives.WriteInt32LittleEndian(payload.AsSpan(at,4),v);
            for(int n=0;n<seed.Frames.Length;n++){int at=8+0x5304+n*0x414;W(at+8,0);W(at+0x40c,-1);W(at+0x410,-1);}
            var slot=Sys4NativeSaveSlot710.Read(new(seed.Container.Header.ToArray(),payload,Array.Empty<byte>(),3,20));
            var vm=Sys4Vm.CreateNativeSaveCandidate714(slot,admission,Budget/4,Budget/4,Budget,128,_=>(source,map));
            var activation=vm.PendingNativeLoad713!.BeginWithoutCallback(-7);vm.StageNativeSaveSourceAliases716(activation,catalog,source);return vm;
        }
        byte[] program=Encode(code);var arithmetic=Owned(program);uint arithmeticRng=arithmetic.RandomState;
        int unrelated=arithmetic.TryGetGlobalInteger(3,out int original)?original:throw new InvalidDataException("Owned fixture global bound too small.");
        foreach(var c in cases)
        {
            arithmetic.SetGlobalInteger(0,c.A);arithmetic.SetGlobalInteger(1,c.B);arithmetic.SetLocalInteger(0,c.A);arithmetic.SetLocalInteger(1,c.B);
            arithmetic.SetGlobalInteger(2,718);arithmetic.SetLocalInteger(2,718);
            var result=arithmetic.RunNativeSaveInitialization718(1);int expected=Oracle(c.Op,c.A,c.B);
            bool exists=c.Dest==3?arithmetic.TryGetGlobalInteger(2,out int actual):arithmetic.TryGetLocalInteger(2,out actual);
            Check(result.Stop==Sys4NativeInitializationStop718.Budget&&result.Executed==1&&exists&&actual==expected,"BigInteger scalar value across immediate/global/local read and destination routes");
            Check(arithmetic.EntryControlState.Progress==(c.Op==0x55?5:7),"all native arithmetic markers");scalarCases++;
        }
        var end=arithmetic.RunNativeSaveInitialization718(1);
        Check(end.Stop==Sys4NativeInitializationStop718.ReturnBoundary&&end.Executed==0&&arithmetic.CurrentCallDepth==0,"return boundary never pops, completes or dispatches");
        Check(arithmetic.NativeInitializationInstructions718==cases.Count&&arithmetic.RandomState==arithmeticRng&&arithmetic.FrameCount==0&&arithmetic.TryGetGlobalInteger(3,out int preserved)&&preserved==unrelated,"whole scalar program count/RNG/frame/unrelated-owner invariants");
        Refuse(()=>arithmetic.RunNativeSaveInitialization718(-1),"negative instruction ceiling");
        Refuse(()=>Task.Run(()=>arithmetic.RunNativeSaveInitialization718(1)).GetAwaiter().GetResult(),"foreign thread cannot initialize owned VM");
        Refuse(()=>arithmetic.StepFrame(),"scalar program never activates normal frames");

        foreach(var alias in new[]{
            new uint[]{0x50,3,0,3,0,3,1,2},
            new uint[]{0x50,3,1,3,0,3,1,2},
            new uint[]{0x52,9,0,9,0,9,0,2}})
        {
            var vm=Owned(Encode(alias));vm.SetGlobalInteger(0,int.MaxValue);vm.SetGlobalInteger(1,1);vm.SetLocalInteger(0,-7);
            var result=vm.RunNativeSaveInitialization718(1);uint dest=alias[2];int expected=alias[0]==0x52?49:int.MinValue;
            bool exists=alias[1]==3?vm.TryGetGlobalInteger(dest,out int actual):vm.TryGetLocalInteger(dest,out actual);
            Check(result.Executed==1&&exists&&actual==expected,"composed direct-cell destination/source aliases read before final write");
        }

        //Unadmitted input shapes and native divide faults stop before marker,
        //destination or PC changes. These are expected refusals, not native
        //fault-disposition emulation or unexpected test failures.
        var negative=new[]{
            (new uint[]{0x55,9,2,6,0,2},Sys4NativeInitializationStop718.UnadmittedOperand),
            (new uint[]{0x55,9,2,1,0,2},Sys4NativeInitializationStop718.UnadmittedOperand),
            (new uint[]{0x55,9,2,4,0,2},Sys4NativeInitializationStop718.UnadmittedOperand),
            (new uint[]{0x55,9,2,10,0,2},Sys4NativeInitializationStop718.UnadmittedOperand),
            (new uint[]{0x55,9,2,12,0,2},Sys4NativeInitializationStop718.UnadmittedOperand),
            (new uint[]{0x55,9,2,0x8003,0,2},Sys4NativeInitializationStop718.UnadmittedOperand),
            (new uint[]{0x55,9,2,3,uint.MaxValue,2},Sys4NativeInitializationStop718.UnadmittedOperand),
            (new uint[]{0x55,9,uint.MaxValue,0,1,2},Sys4NativeInitializationStop718.UnadmittedOperand),
            (new uint[]{0x55,0,2,0,1,2},Sys4NativeInitializationStop718.UnadmittedOperand),
            (new uint[]{0x53,9,2,0,7,0,0,2},Sys4NativeInitializationStop718.NativeFaultBoundary),
            (new uint[]{0x53,9,2,0,0x80000000,0,uint.MaxValue,2},Sys4NativeInitializationStop718.NativeFaultBoundary),
            (new uint[]{0x54,9,2,0,7,0,0,2},Sys4NativeInitializationStop718.NativeFaultBoundary),
            (new uint[]{0x54,9,2,0,0x80000000,0,uint.MaxValue,2},Sys4NativeInitializationStop718.NativeFaultBoundary),
            (new uint[]{0xae,2},Sys4NativeInitializationStop718.MarkerBoundary),
            (new uint[]{0x88,0,0,2},Sys4NativeInitializationStop718.UnadmittedOpcode),
            (new uint[]{0x55,9,2,0,1},Sys4NativeInitializationStop718.UnadmittedContinuation)
        };
        foreach(var item in negative)
        {
            var vm=Owned(Encode(item.Item1));vm.SetLocalInteger(2,718);var result=vm.RunNativeSaveInitialization718(10);
            Check(result.Stop==item.Item2&&result.Executed==0&&vm.NativeSavedInstructionByte716==60&&vm.EntryControlState.Progress==0&&vm.TryGetLocalInteger(2,out int value)&&value==718,"unadmitted operand/opcode/fault/continuation preserves PC and state");
        }
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,slots,authoredInstructions=slots,scalarCases,quarantined,callbackSourceSha256=callbackHash,frontier=new{byteOffset=80,opcode=0x88,executedPerSlot=1,reason="unadmitted input-owner operation"},scope="Explicit preflighted scalar restoration initialization only. Normal StepFrame/session adoption and non-scalar operations remain blocked; no rendered/Unity/2s readiness acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS native-initialization718: {checks} checks; {slots} authored callback assignments; {scalarCases} BigInteger scalar cases; frontier=0x88@0x50; quarantine={quarantined}.");
    }
    private static int Oracle(uint op,int a,int b)
    {
        BigInteger left=a,right=b;
        BigInteger value=op switch
        {
            0x50=>left+right,0x51=>left-right,0x52=>left*right,0x53=>BigInteger.Divide(left,right),0x54=>BigInteger.Remainder(left,right),0x55=>left,
            0x56=>left&right,0x57=>left|right,0x58=>left>>(b&31),0x59=>left<<(b&31),
            0x5a=>a==b?1:0,0x5b=>a!=b?1:0,0x5c=>a<b?1:0,0x5d=>a<=b?1:0,0x5e=>a>b?1:0,0x5f=>a>=b?1:0,
            _=>throw new InvalidDataException("Owned oracle opcode outside scalar family.")
        };
        uint low=(uint)(value&uint.MaxValue);return unchecked((int)low);
    }
    private sealed class NamedCatalog : IReadOnlyVfsResourceCatalog
    {
        public string GetNumericLogicalId(int id)=>"OWNED718.BIN";public bool HasActiveAppendLayers=>false;
    }
}
