using System.Buffers.Binary;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeSaveRecords723Tests
{
    internal static void Run(string workspace,string output)
    {
        const int Budget=64*1024*1024,EraseBudget=4096;
        Directory.CreateDirectory(output);int checks=0,slots=0,records=0,cases=0;var physical=new List<object>();
        void Check(bool yes,string id){if(!yes)throw new InvalidDataException("NativeRecords723: "+id);checks++;}
        void Refuse(Action action,string id){try{action();}catch(Exception e)when(e is ArgumentException or InvalidOperationException or InvalidDataException){checks++;return;}throw new InvalidDataException("Expected refusal: "+id);}
        Check(BitConverter.IsLittleEndian,"raw-word comparison uses little endian");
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
        using(var old=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(workspace,"Tools/Artifacts/Save722/PhysicalA/graphics-initialization/result.json"))))Check(hash==old.RootElement.GetProperty("callbackSourceSha256").GetString(),"same effective callback");
        Check(BinaryPrimitives.ReadUInt32LittleEndian(callback.Source.Span.Slice(188,4))==0x1f7&&BinaryPrimitives.ReadUInt32LittleEndian(callback.Source.Span.Slice(196,4))==60000&&BinaryPrimitives.ReadUInt32LittleEndian(callback.Source.Span.Slice(204,4))==100&&BinaryPrimitives.ReadUInt32LittleEndian(callback.Source.Span.Slice(228,4))==0xb7,"authored numeric erase arguments and next dependency");
        Sys4Vm Create(Sys4NativeSaveSlot710 slot)=>Sys4Vm.CreateNativeSaveCandidate723(slot,admission,Budget/4,Budget/4,Budget,Budget/4,Budget,Resolve);
        void Compare(Sys4NativeSavedRecordGraph723 graph,Sys4NativeSavedPresentation710 raw,HashSet<int>? removed=null)
        {
            var expected=raw.Records.Where(r=>removed==null||!removed.Contains(r.Id)).OrderBy(r=>r.Id).ToArray();
            Check(graph.Registry.Count==expected.Length,"canonical membership count");var words=new uint[185];
            for(int n=0;n<expected.Length;n++){Check(graph.Registry.IdAt(n)==expected[n].Id,"signed sorted ID membership");graph.Registry.RequireExisting(expected[n].Id).CopyWordsTo(words);Check(MemoryMarshal.AsBytes(words.AsSpan()).SequenceEqual(expected[n].Raw.Span),"all185 record words exact");}
            graph.Registry.CopiedRecord.CopyWordsTo(words);Check(MemoryMarshal.AsBytes(words.AsSpan()).SequenceEqual(raw.CopiedRecord.Span),"all185 copied words exact");
            Check(graph.Registry.TryReadNativeSavedManagerWords723(out uint a,out uint b)&&a==raw.Manager4ACAC&&b==raw.Manager4ACB0,"raw manager scalar provenance");
            Check(graph.Input.CopyOpaqueTail().AsSpan().SequenceEqual(raw.AllocationTail.Span),"opaque tail exact");
        }
        Sys4NativeSaveSlot710? seed=null;var representatives=new List<(string Path,Sys4NativeSaveSlot710 Slot,string Ini)>();
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        {
            bool first=true;
            foreach(string path in Directory.EnumerateFiles(Path.Combine(workspace,corpus,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(p=>p,StringComparer.Ordinal))
            {
                byte[] bytes=File.ReadAllBytes(path);var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(bytes,Budget));seed??=slot;
                var raw=Sys4NativeSavedPresentation710.Read(slot);var vm=Create(slot);var graph=vm.NativeSavedRecordGraph723!;
                Compare(graph,raw);Check(!graph.DirtyKnown&&vm.FrameCount==0&&vm.NativeInitializationInstructions718==0,"restore does not invent dirty knownness or execute callback");Refuse(()=>vm.StepFrame(),"normal frame blocked");
                Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes),"immutable input unchanged");records+=raw.Records.Length;slots++;
                if(first){representatives.Add((path,slot,Path.Combine(workspace,corpus,"SYS4REG.INI")));first=false;}
            }
        }
        if(seed==null)throw new InvalidDataException("Missing seed");
        var snapshot=Sys4NativeSavedRecords723.Prepare(seed,Budget);Refuse(()=>Sys4NativeSavedRecords723.Prepare(seed,-1),"negative snapshot budget");Refuse(()=>Sys4NativeSavedRecords723.Prepare(seed,snapshot.SnapshotBytes-1),"short snapshot budget");Check(Sys4NativeSavedRecords723.Prepare(seed,snapshot.SnapshotBytes).Count==seed.RecordCount,"exact snapshot budget");
        var tail=snapshot.CopyOpaqueTail();if(tail.Length>0){byte saved=tail[0];tail[0]^=255;Check(snapshot.CopyOpaqueTail()[0]==saved,"tail copy cannot mutate snapshot");}
        static void W(byte[] b,int at,uint value)=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(at,4),value);
        (Sys4Vm Vm,byte[] Expanded,Sys4NativeSaveSlot710 Slot) Owned(uint[] code,bool bound=true,bool duplicate=false)
        {
            byte[] source=new byte[60+code.Length*4];W(source,0,0x34535953);W(source,8,3);for(int n=1;n<6;n++)W(source,8+n*4,uint.MaxValue);W(source,0x20,0x1c);
            for(int n=0;n<3;n++)W(source,0x28+n*8,(uint)code.Length);for(int n=0;n<code.Length;n++)W(source,60+n*4,code[n]);
            var map=Sys4NativeInstructionBoundaries711.Read(source,Arity);byte[] expanded=new byte[seed.Container.Payload.Length+8];seed.Container.Payload.Span.CopyTo(expanded.AsSpan(8));
            for(int n=0;n<seed.Frames.Length;n++){int at=8+0x5304+n*0x414;W(expanded,at+8,0);W(expanded,at+0x40c,uint.MaxValue);W(expanded,at+0x410,uint.MaxValue);}
            for(int n=0;n<seed.RecordCount;n++)W(expanded,8+seed.RecordHeaderOffset+8+n*(0x2e5*4),unchecked((uint)(duplicate?7:n-2)));
            var slot=Sys4NativeSaveSlot710.Read(new(seed.Container.Header.ToArray(),expanded,Array.Empty<byte>(),3,20));
            var vm=bound?Sys4Vm.CreateNativeSaveCandidate723(slot,admission,Budget/4,Budget/4,Budget,128,Budget,_=>(source,map)):Sys4Vm.CreateNativeSaveCandidate714(slot,admission,Budget/4,Budget/4,Budget,128,_=>(source,map));
            var active=vm.PendingNativeLoad713!.BeginWithoutCallback(-7);vm.StageNativeSaveSourceAliases716(active,new NamedCatalog(),source);return(vm,expanded,slot);
        }
        Refuse(()=>Owned(new uint[]{0x1f7,0,0,0,1,2},duplicate:true),"duplicate record IDs rejected");
        foreach(int first in new[]{-2,-1,0,3,int.MinValue,int.MaxValue})foreach(int count in new[]{int.MinValue,-1,0,1,2,5,int.MaxValue})
        {
            var fixture=Owned(new uint[]{0x1f7,0,unchecked((uint)first),0,unchecked((uint)count),2});var vm=fixture.Vm;var graph=vm.NativeSavedRecordGraph723!;var raw=Sys4NativeSavedPresentation710.Read(fixture.Slot);
            BigInteger wrapped=((BigInteger)first+count)&uint.MaxValue;int end=(int)(wrapped>int.MaxValue?wrapped-((BigInteger)1<<32):wrapped);
            long span=count<=1?1:first<end?(long)end-first:0;
            var removed=raw.Records.Where(r=>count<=1?r.Id==first:first<end&&r.Id>=first&&r.Id<end).Select(r=>r.Id).ToHashSet();
            var got=vm.RunNativeSaveInitialization723(1,EraseBudget);
            bool allowed=span<=EraseBudget;Check(got.Executed==(allowed?1:0)&&got.Stop==(allowed?Sys4NativeInitializationStop718.Budget:Sys4NativeInitializationStop718.UnadmittedRecordRange),"independent signed DWORD range/budget model");
            Compare(graph,raw,allowed?removed:null);Check(graph.DirtyKnown==(allowed&&removed.Count>0)&&graph.Manager.DirtyB574==(allowed&&removed.Count>0?1:0),"dirty write only on actual existing hit");
            Check(vm.NativeSavedInstructionByte716==(allowed?80:60)&&vm.EntryControlState.Progress==(allowed?5:0),"preflight before PC/progress");cases++;
        }
        var isolated=Owned(new uint[]{0x1f7,0,0,0,1,2});var before=Sys4NativeSavedPresentation710.Read(isolated.Slot);var rowCopies=before.Records.Select(r=>(r.Id,Bytes:r.Raw.ToArray())).ToArray();var copied=before.CopiedRecord.ToArray();Array.Fill(isolated.Expanded,(byte)0xff);
        var buffer=new uint[185];foreach(var row in rowCopies){isolated.Vm.NativeSavedRecordGraph723!.Registry.RequireExisting(row.Id).CopyWordsTo(buffer);Check(MemoryMarshal.AsBytes(buffer.AsSpan()).SequenceEqual(row.Bytes),"caller bytes cannot mutate imported record");}
        isolated.Vm.NativeSavedRecordGraph723!.Registry.CopiedRecord.CopyWordsTo(buffer);Check(MemoryMarshal.AsBytes(buffer.AsSpan()).SequenceEqual(copied),"caller bytes cannot mutate copied record");
        var unbound=Owned(new uint[]{0x1f7,0,0,0,1,2},false).Vm;Check(unbound.RunNativeSaveInitialization723(1,EraseBudget).Stop==Sys4NativeInitializationStop718.UnadmittedRecordOwner,"old candidate cannot erase unknown membership");
        foreach(var code in new[]{new uint[]{0x1f7,6,0,0,1,2},new uint[]{0x1f7,3,uint.MaxValue,0,1,2},new uint[]{0x1f7,0,0,0,1}}){var vm=Owned(code).Vm;Check(vm.RunNativeSaveInitialization723(1,EraseBudget).Executed==0&&vm.NativeSavedInstructionByte716==60&&vm.EntryControlState.Progress==0,"operand/continuation refusal is atomic");}
        Refuse(()=>isolated.Vm.RunNativeSaveInitialization723(1,-1),"negative erase budget");Refuse(()=>new Sys4Vm().RunNativeSaveInitialization723(1,EraseBudget),"ordinary VM refused");
        Check(Task.Run(()=>{try{isolated.Vm.RunNativeSaveInitialization723(1,EraseBudget);return false;}catch(InvalidOperationException){return true;}}).GetAwaiter().GetResult(),"wrong thread refused");
        var parameters=Sys4CanonicalDeviceStack.QueryParameters();
        foreach(var sample in representatives)
        {
            byte[] bytes=File.ReadAllBytes(sample.Path),ini=File.ReadAllBytes(sample.Ini);var vm=Create(sample.Slot);var graph=vm.NativeSavedRecordGraph723!;var raw=Sys4NativeSavedPresentation710.Read(sample.Slot);
            vm.StageNativeSaveCallback717(callbackId,vfs,callback.Source.Span,callback.Boundaries,Budget/4);vm.BindNativeSaveSettings720(ini,ini.Length);int events=0;vm.BeforeInstruction+=_=>events++;vm.AfterInstruction+=_=>events++;uint rng=vm.RandomState;
            using var graphics=vm.CreateNativeSaveDevelopmentGraphics722(parameters,0);Check(ReferenceEquals(graph.Manager,graphics.Manager)&&ReferenceEquals(graph.Registry,graphics.Registry),"same restored canonical owner graph");
            var got=vm.RunNativeSaveInitialization723(32,EraseBudget);Check(got.Executed==12&&got.Stop==Sys4NativeInitializationStop718.UnadmittedOpcode&&got.Opcode==0xb7&&got.ByteOffset==228,"actual authored callback reaches next B7 dependency");
            var removed=raw.Records.Where(r=>r.Id>=60000&&r.Id<60100).Select(r=>r.Id).ToHashSet();Compare(graph,raw,removed);Check(graph.DirtyKnown==(removed.Count>0)&&(!graph.DirtyKnown||graph.Manager.DirtyB574==1),"actual saved hit knownness");
            byte[] pixels=new byte[checked(graphics.Width*graphics.Height*4)];graphics.ReadClearedBackbuffer(pixels);bool black=true;for(int n=0;n<pixels.Length;n+=4)black&=pixels[n]==0&&pixels[n+1]==0&&pixels[n+2]==0;Check(black,"only explicitly cleared black target read");
            Check(vm.FrameCount==0&&events==0&&rng==vm.RandomState&&vm.RandomModuloCount==0&&vm.NativeRecordInitializationInstructions723==1,"no normal frame/events/RNG");Refuse(()=>vm.StepFrame(),"full session still blocked");Check(File.ReadAllBytes(sample.Path).AsSpan().SequenceEqual(bytes)&&File.ReadAllBytes(sample.Ini).AsSpan().SequenceEqual(ini),"physical test inputs unchanged");
            physical.Add(new{slot=Path.GetFileName(sample.Path),fileSha256=Convert.ToHexString(SHA256.HashData(bytes)),removed=removed.Count,instructions=got.Executed,frontier=new{opcode=got.Opcode,byteOffset=got.ByteOffset},pixelSha256=Convert.ToHexString(SHA256.HashData(pixels))});
        }
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,slots,records,wordsPerRecord=185,cases,callbackSourceSha256=hash,physical,scope="Slot-owned canonical records/copy/raw manager words; bounded1F7 normal logical erasure. Explicit development D3D mode0; no original INI display settings, normal frames/adoption/Unity/rendered2s acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS native-records723: {checks} checks/{slots} slots/{records} records/{cases} range cases; two physical original callbacks reach B7@E4.");
    }
    private sealed class NamedCatalog:IReadOnlyVfsResourceCatalog{public string GetNumericLogicalId(int id)=>"OWNED723.BIN";public bool HasActiveAppendLayers=>false;}
}
