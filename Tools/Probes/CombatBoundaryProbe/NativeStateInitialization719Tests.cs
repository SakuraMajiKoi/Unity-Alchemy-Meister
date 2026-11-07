using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeStateInitialization719Tests
{
    internal static void Run(string workspace,string output)
    {
        const int Budget=64*1024*1024;
        Directory.CreateDirectory(output);int checks=0,slots=0,cases=0,quarantined=0;
        void Check(bool yes,string id){if(!yes)throw new InvalidDataException("NativeState719: "+id);checks++;}
        void Refuse(Action action,string id)
        {try{action();}catch(Exception e)when(e is InvalidOperationException or ArgumentException){checks++;return;}throw new InvalidDataException("NativeState719 expected refusal: "+id);}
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
        using var old=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(workspace,"Tools/Artifacts/Save718/HeadlessA/initialization/result.json")));
        Check(hash==old.RootElement.GetProperty("callbackSourceSha256").GetString(),"exact effective callback identity from718 proof");
        Check(BinaryPrimitives.ReadUInt32LittleEndian(callback.Source.Span.Slice(92,4))==0x1ca,"next authored dependency numeric framing");
        Sys4NativeSaveSlot710? seed=null;
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        foreach(string path in Directory.EnumerateFiles(Path.Combine(workspace,corpus,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(x=>x,StringComparer.Ordinal))
        {
            byte[] bytes=File.ReadAllBytes(path);var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(bytes,Budget));
            if(slot.Frames.Any(f=>vfs.GetNumericLogicalId(unchecked((int)f.ScriptId)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase))){quarantined++;continue;}
            seed??=slot;
            var vm=Sys4Vm.CreateNativeSaveCandidate714(slot,admission,Budget/4,Budget/4,Budget,Budget/4,Resolve);
            vm.StageNativeSaveCallback717(callbackId,vfs,callback.Source.Span,callback.Boundaries,Budget/4);
            //Owned varied prestates test preservation of unknown bits/fields;
            //these are not asserted to be native restore defaults.
            uint before=slots%3==0?uint.MaxValue:slots%3==1?0x08000000u:0;
            vm.NativeHostFlagsA5198=before;vm.TextState.NativeField71F20=719;
            Check(!vm.NativeRestoreSkipSettingsKnown719&&!vm.NativeRestoreTimerArmKnown719&&vm.NativeRestoreHostFlagsKnownMask719==0,"managed storage defaults never imply native knowledge");
            uint rng=vm.RandomState;int events=0;vm.BeforeInstruction+=_=>events++;vm.AfterInstruction+=_=>events++;
            var result=vm.RunNativeSaveInitialization719(8);
            Check(result.Executed==2&&result.Stop==Sys4NativeInitializationStop718.UnadmittedOpcode&&result.Opcode==0x1ca&&result.ByteOffset==92,"actual callback executes scalar and088, then stops before1CA");
            Check(vm.EntryControlState.Progress==3&&vm.TextState.NativeField13DC==0&&vm.TextState.NativeField59388==0&&vm.NativeRestoreSkipSettingsKnown719,"same canonical skip-setting owners and native marker3");
            Check(vm.TextState.NativeField71F20==719&&!vm.NativeRestoreTimerArmKnown719,"zero path preserves unknown timer state");
            Check(vm.NativeHostFlagsA5198==(before&0xf7ffffffu)&&vm.TransitionState.NativeControlFlags==vm.NativeHostFlagsA5198,"A5198 aliases same owner and preserves all other stored bits");
            Check(vm.NativeRestoreHostFlagsKnownMask719==0x08000000&&vm.TryReadNativeRestoreHostFlags719(0x08000000,out uint known)&&known==0,"only cleared skip bit becomes native known");
            Check(!vm.TryReadNativeRestoreHostFlags719(uint.MaxValue,out _)&&!vm.TryReadNativeRestoreHostFlags719(1,out _),"unknown flags cannot be claimed through native knowledge query");
            Check(vm.NativeInitializationInstructions718==2&&vm.NativeStateInitializationInstructions719==1&&vm.NativeSavedResumeByte717(0)==92,"separate state and total initialization counters and PC");
            var repeat=vm.RunNativeSaveInitialization719(8);
            Check(repeat.Executed==0&&repeat.Opcode==0x1ca&&vm.NativeStateInitializationInstructions719==1&&vm.TextState.NativeField71F20==719,"unadmitted frontier remains untouched");
            Check(vm.FrameCount==0&&events==0&&vm.RandomState==rng&&vm.RandomModuloCount==0&&vm.PendingNativeLoad713!.CurrentPhase==Sys4NativeLoadSequence713.Phase.Callback,"no frame/event/RNG/control dispatch");
            Refuse(()=>vm.StepFrame(),"normal frame execution remains blocked");
            Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes),"immutable native slot");slots++;
        }
        if(seed==null)throw new InvalidDataException("NativeState719 requires an owned fixture seed.");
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
            var vm=Owned(new uint[]{0x88,tag,tag==0?unchecked((uint)value):0,2});
            vm.SetGlobalInteger(0,value);vm.SetLocalInteger(0,value);vm.NativeHostFlagsA5198=uint.MaxValue;vm.TextState.NativeField71F20=719;
            var result=vm.RunNativeSaveInitialization719(1);
            Check(result.Executed==1&&result.Stop==Sys4NativeInitializationStop718.Budget&&vm.EntryControlState.Progress==3,"owned direct scalar088 admission");
            Check(vm.TextState.NativeField13DC==value&&vm.TextState.NativeField59388==value&&vm.NativeRestoreSkipSettingsKnown719,"full signed scalar preserved in aliased settings");
            Check(vm.TextState.NativeField71F20==(value==0?719:1)&&vm.NativeRestoreTimerArmKnown719==(value!=0),"nonzero arms timer and zero preserves it");
            Check(vm.NativeHostFlagsA5198==(value==0?0xf7ffffffu:uint.MaxValue)&&vm.NativeRestoreHostFlagsKnownMask719==(value==0?0x08000000u:0u),"known mask follows actual native writes only");cases++;
        }
        foreach(var values in new[]{new uint[]{0,1},new uint[]{1,0}})
        {
            var vm=Owned(new uint[]{0x88,0,values[0],0x88,0,values[1],2});vm.NativeHostFlagsA5198=uint.MaxValue;
            var result=vm.RunNativeSaveInitialization719(2);
            Check(result.Executed==2&&vm.NativeRestoreTimerArmKnown719&&vm.TextState.NativeField71F20==1&&vm.NativeRestoreHostFlagsKnownMask719==0x08000000&&vm.TryReadNativeRestoreHostFlags719(0x08000000,out uint bit)&&bit==0,"knownness composes across zero/nonzero writes without erasing preserved knowledge");
        }
        foreach(var code in new[]{new uint[]{0x88,6,0,2},new uint[]{0x88,1,0,2},new uint[]{0x88,3,uint.MaxValue,2},new uint[]{0x88,0,0}})
        {
            var vm=Owned(code);vm.NativeHostFlagsA5198=uint.MaxValue;vm.TextState.NativeField13DC=719;vm.TextState.NativeField59388=719;vm.TextState.NativeField71F20=719;
            var result=vm.RunNativeSaveInitialization719(1);
            Check(result.Executed==0&&vm.NativeSavedInstructionByte716==60&&vm.EntryControlState.Progress==0&&vm.NativeHostFlagsA5198==uint.MaxValue&&vm.TextState.NativeField13DC==719&&vm.TextState.NativeField59388==719&&vm.TextState.NativeField71F20==719,"rejected operand/continuation makes no native writes");
            Check(!vm.NativeRestoreSkipSettingsKnown719&&!vm.NativeRestoreTimerArmKnown719&&vm.NativeRestoreHostFlagsKnownMask719==0,"rejection never promotes knownness");
        }
        Refuse(()=>new Sys4Vm().RunNativeSaveInitialization719(1),"ordinary VM cannot enter restoration");
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,slots,authoredInstructions=slots*2,directSetterCases=cases,quarantined,callbackSourceSha256=hash,frontier=new{byteOffset=92,opcode=0x1ca},scope="Explicit native088 direct scalar writes and field/bit knowledge metadata in existing owners. Normal frames/services/control dispatch/adoption and full host state/readiness unproved."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS native-state719: {checks} checks; {slots*2} authored initialization instructions; {cases} scalar setter cases; frontier=0x1CA@0x5C; quarantine={quarantined}.");
    }
    private sealed class NamedCatalog : IReadOnlyVfsResourceCatalog
    {public string GetNumericLogicalId(int id)=>"OWNED719.BIN";public bool HasActiveAppendLayers=>false;}
}
