using System.Buffers.Binary;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeSaveGraphics722Tests
{
    internal static void Run(string workspace,string output)
    {
        const int Budget=64*1024*1024;Directory.CreateDirectory(output);
        int checks=0,samples=0;var results=new List<object>();
        void Check(bool yes,string id){if(!yes)throw new InvalidDataException("NativeGraphics722: "+id);checks++;}
        void Refuse(Action action,string id)
        {try{action();}catch(Exception e)when(e is InvalidOperationException or ArgumentException or NotSupportedException){checks++;return;}throw new InvalidDataException("NativeGraphics722 expected refusal: "+id);}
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
        using var old=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(workspace,"Tools/Artifacts/Save721/HeadlessB/control-initialization/result.json")));
        Check(hash==old.RootElement.GetProperty("callbackSourceSha256").GetString(),"same effective callback source");
        Check(BinaryPrimitives.ReadUInt32LittleEndian(callback.Source.Span.Slice(188,4))==0x1f7,"actual next authored graphics manager dependency");
        //Explicit existing canonical development window profile; this does not
        //apply or infer any original SYS4REG display settings.
        var parameters=Sys4CanonicalDeviceStack.QueryParameters();
        Refuse(()=>new Sys4Vm().CreateNativeSaveDevelopmentGraphics722(parameters,0),"ordinary VM cannot bind restore graphics");
        Sys4NativeSaveSlot710? seed=null;
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        {
            string path=Directory.EnumerateFiles(Path.Combine(workspace,corpus,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(x=>x,StringComparer.Ordinal).First();
            byte[] bytes=File.ReadAllBytes(path);var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(bytes,Budget));seed??=slot;
            string iniPath=Path.Combine(workspace,corpus,"SYS4REG.INI");byte[] ini=File.ReadAllBytes(iniPath);
            var vm=Sys4Vm.CreateNativeSaveCandidate714(slot,admission,Budget/4,Budget/4,Budget,Budget/4,Resolve);
            vm.StageNativeSaveCallback717(callbackId,vfs,callback.Source.Span,callback.Boundaries,Budget/4);vm.BindNativeSaveSettings720(ini,ini.Length);
            uint rng=vm.RandomState;int events=0;vm.BeforeInstruction+=_=>events++;vm.AfterInstruction+=_=>events++;
            var prefix=vm.RunNativeSaveInitialization722(32);
            Check(prefix.Executed==8&&prefix.Stop==Sys4NativeInitializationStop718.UnadmittedGraphics&&prefix.ByteOffset==172,"unbound graphics stops before actual20D");
            uint flags=vm.NativeHostFlagsA5198;
            Refuse(()=>vm.CreateNativeSaveDevelopmentGraphics722(parameters,1),"unknown/mode1 target policy refused before device creation");
            var started=Stopwatch.GetTimestamp();using var graphics=vm.CreateNativeSaveDevelopmentGraphics722(parameters,0);
            double setupMs=Stopwatch.GetElapsedTime(started).TotalMilliseconds;
            Check(graphics.Live&&graphics.SelectedTarget==null&&!graphics.BackbufferClearKnown&&graphics.SelectCount==0&&graphics.ClearCount==0,"fresh device does not imply known B548 or pixels");
            Check(graphics.Registry.IsOwnedBy(graphics.Manager)&&graphics.CapturedParameters.AutoDepth==1&&graphics.CapturedParameters.DepthFormat==80,"one canonical registry/manager and actual shared D16");
            Check(graphics.Width==parameters.Width&&graphics.Height==parameters.Height,"actual device backbuffer dimensions");
            Refuse(()=>vm.CreateNativeSaveDevelopmentGraphics722(parameters,0),"no second graphics owner");
            byte[] pixels=new byte[checked(graphics.Width*graphics.Height*4)];Refuse(()=>graphics.ReadClearedBackbuffer(pixels),"undefined fresh pixels cannot be read");
            Check(vm.RunNativeSaveInitialization721(1).Executed==0&&graphics.SelectCount==0,"older strict initialization does not gain physical dispatch");
            bool wrongThread=Task.Run(()=>{try{vm.RunNativeSaveInitialization722(1);return false;}catch(InvalidOperationException){return true;}}).GetAwaiter().GetResult();
            Check(wrongThread&&graphics.SelectCount==0,"wrong thread refused before physical call");
            var select=vm.RunNativeSaveInitialization722(1);
            Check(select.Executed==1&&select.Stop==Sys4NativeInitializationStop718.Budget&&select.ByteOffset==184&&vm.EntryControlState.Progress==3&&graphics.SelectedTarget==-1&&graphics.SelectCount==1,"actual20D selects canonical device backbuffer before PC commit");
            Refuse(()=>graphics.ReadClearedBackbuffer(pixels),"selection does not define fresh backbuffer pixels");
            var clear=vm.RunNativeSaveInitialization722(1);
            Check(clear.Executed==1&&clear.ByteOffset==188&&clear.Opcode==0x1f7&&vm.EntryControlState.Progress==1&&graphics.BackbufferClearKnown&&graphics.ClearCount==1,"actual20E invokes successful native color/depth clear");
            graphics.ReadClearedBackbuffer(pixels);bool black=true;for(int n=0;n<pixels.Length;n+=4)black&=pixels[n]==0&&pixels[n+1]==0&&pixels[n+2]==0;
            Check(black,"independent RGB black equation after native clear; unused format alpha not assumed");
            var stopped=vm.RunNativeSaveInitialization722(32);
            Check(stopped.Executed==0&&stopped.Stop==Sys4NativeInitializationStop718.UnadmittedOpcode&&stopped.Opcode==0x1f7&&stopped.ByteOffset==188,"next graphics manager instruction remains blocked");
            Check(vm.NativeInitializationInstructions718==10&&vm.NativeGraphicsInitializationInstructions722==2&&vm.NativeSavedResumeByte717(0)==188,"canonical total/graphics counters and PC");
            Check(vm.FrameCount==0&&events==0&&vm.RandomState==rng&&vm.RandomModuloCount==0&&vm.NativeHostFlagsA5198==flags,"no normal frame/input/event/RNG/host-flag mutation");
            Check(!graphics.Targets.TryReadCurrentPhysicalKey(0,out _),"source target epochs remain unbound");Refuse(()=>graphics.Targets.SelectCurrent(0),"no fabricated source target");
            Check(graphics.SelectedTarget==-1,"source refusal preserves selected physical owner");
            Refuse(()=>vm.StepFrame(),"normal candidate frame still blocked");
            Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes)&&File.ReadAllBytes(iniPath).AsSpan().SequenceEqual(ini),"original inputs unchanged");
            results.Add(new{corpus,slot=Path.GetFileName(path),setupMs,graphics.Width,graphics.Height,graphics.Format,pixelSha256=Convert.ToHexString(SHA256.HashData(pixels)),authoredInstructions=10,frontier=new{byteOffset=188,opcode=0x1f7}});samples++;
        }
        if(seed==null)throw new InvalidDataException("NativeGraphics722 seed missing.");
        Sys4Vm Owned(uint[] code)
        {
            byte[] source=new byte[60+code.Length*4];void W(byte[] b,int at,uint value)=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(at,4),value);
            W(source,0,0x34535953);W(source,8,3);for(int n=1;n<6;n++)W(source,8+n*4,uint.MaxValue);W(source,0x20,0x1c);
            for(int n=0;n<3;n++)W(source,0x28+n*8,(uint)code.Length);for(int n=0;n<code.Length;n++)W(source,60+n*4,code[n]);
            var map=Sys4NativeInstructionBoundaries711.Read(source,Arity);byte[] payload=new byte[seed.Container.Payload.Length+8];seed.Container.Payload.Span.CopyTo(payload.AsSpan(8));
            for(int n=0;n<seed.Frames.Length;n++){int at=8+0x5304+n*0x414;W(payload,at+8,0);W(payload,at+0x40c,uint.MaxValue);W(payload,at+0x410,uint.MaxValue);}
            var slot=Sys4NativeSaveSlot710.Read(new(seed.Container.Header.ToArray(),payload,Array.Empty<byte>(),3,20));
            var vm=Sys4Vm.CreateNativeSaveCandidate714(slot,admission,Budget/4,Budget/4,Budget,128,_=>(source,map));var active=vm.PendingNativeLoad713!.BeginWithoutCallback(-7);vm.StageNativeSaveSourceAliases716(active,new NamedCatalog(),source);return vm;
        }
        var owned=Owned(new uint[]{0x20d,0,uint.MaxValue,0x20e,0x20d,0,0,2});
        using(var graphics=owned.CreateNativeSaveDevelopmentGraphics722(parameters,0))
        {
            var got=owned.RunNativeSaveInitialization722(32);
            Check(got.Executed==2&&got.Stop==Sys4NativeInitializationStop718.UnadmittedGraphics&&got.ByteOffset==76&&graphics.SelectCount==1&&graphics.ClearCount==1&&owned.EntryControlState.Progress==1,"in-range source target refused before progress/physical mutation");
            Check(owned.RunNativeSaveInitialization722(32).Executed==0&&graphics.SelectCount==1,"unsupported source refusal remains stable");
            foreach(int operand in new[]{1000,int.MaxValue,int.MinValue,-1}){Check(graphics.CanSelect(operand),"native unsigned backbuffer domain");graphics.SelectBackbuffer(operand);Check(graphics.SelectedTarget==-1,"actual backbuffer aliases use same owner");}
            foreach(int operand in new[]{0,1,999})Check(!graphics.CanSelect(operand),"source target subset not admitted");
        }
        Refuse(()=>owned.CreateNativeSaveDevelopmentGraphics722(parameters,0),"disposed candidate graph cannot silently rebind");
        foreach(var code in new[]{new uint[]{0x20d,6,0,2},new uint[]{0x20d,3,uint.MaxValue,2},new uint[]{0x20d,0,uint.MaxValue},new uint[]{0x20e}})
        {
            var vm=Owned(code);var got=vm.RunNativeSaveInitialization722(1);
            Check(got.Executed==0&&vm.NativeSavedInstructionByte716==60&&vm.EntryControlState.Progress==0&&vm.NativeGraphicsInitializationInstructions722==0,"invalid operand/continuation has no graphics/progress/PC writes");
        }
        //Exercise the unchanged full-host constructor and actual source target
        //path too; fixture dimensions/keys are synthetic inputs, not game facts.
        using(var raster=new Sys4PreparedTargetRaster(parameters))
        {
            const int FixtureSlot=7,FixtureEdge=16;const ulong FixtureKey=17;
            var manager=new Sys4NativeGraphicsWaitState();var registry=new Sys4NativeRecordRegistry(manager);var table=registry.Surfaces;table.InitializeFreshNativeOwnership();
            var identity=new uint[16];for(int n=0;n<16;n++)identity[n]=n%5==0?0x3f800000u:0;
            var initial=raster.PrepareDeviceBackbufferForSetup(Sys4CanonicalDeviceStack.BackbufferKey);raster.SelectNativeTarget(Sys4CanonicalDeviceStack.BackbufferKey,initial);
            var projection=new uint[16];raster.CaptureSelectedProjectionForSetup(Sys4CanonicalDeviceStack.BackbufferKey,initial,projection);
            var view=new Sys4PreparedConfiguredViewHost(new Sys4NativeConfiguredViewState(manager),manager,identity,()=>throw new InvalidOperationException("Fixture does not admit view execution."));
            var sprite=new Sys4PreparedSpriteRasterHost(raster,Sys4CanonicalDeviceStack.BackbufferKey,initial,projection,16,10,identity,true);
            var host=new Sys4PreparedRecordRasterHost(registry,manager,view,sprite,_=>throw new InvalidOperationException("Fixture does not admit record drawing."));
            var writer=new Sys4PreparedNativeSurfaceWriter(table,host,raster);table.PrepareWriter(writer);table.PrepareCopier(writer);
            var targets=new Sys4PreparedNativeRenderTargets(table,host,raster);targets.BindBackbufferForSetup(Sys4CanonicalDeviceStack.BackbufferKey,initial);
            var creator=new Sys4PreparedNativeSurfaceCreation(table,host,raster,writer,targets);table.PrepareCreator(creator);
            var profile=raster.CaptureNativeDeviceProfileForSetup(raster.CaptureDeviceDisplayFormatForSetup());
            creator.PrepareTarget32(FixtureSlot,FixtureEdge,FixtureEdge,2,FixtureKey,profile.OpaqueCapability464);
            Check(table.CreateForCommand(FixtureSlot,FixtureEdge,FixtureEdge,2),"ordinary full-host source target creation remains integrated");
            Check(!raster.PreparedSource(FixtureKey).PixelsDefined,"fresh source target content remains undefined");
            targets.SelectCurrent(FixtureSlot);Check(targets.SelectedSourceId==FixtureSlot,"full-host selection retains same canonical source epoch");
            targets.ClearSelected();Check(raster.PreparedSource(FixtureKey).PixelsDefined,"normal target clear defines same source texture");
            targets.SelectCurrent(-1);targets.ClearSelected();Check(targets.SelectedSourceId==-1,"full-host backbuffer path remains integrated");
        }
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_PHYSICAL",checks,samples,authoredInstructions=samples*10,callbackSourceSha256=hash,profile="explicit canonical development window/device mode0; original INI display fields unapplied",results,scope="Actual hidden owned D3D backbuffer and shared D16 selection/clear through canonical target owner. No assets/presentation/normal candidate frames, source textures/mode1/reset/adoption or Unity/full rendered2s acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS native-graphics722: {checks} checks; {samples} original-save samples/{samples*10} authored instructions; actual backbuffer/depth; frontier=0x1F7@0xBC.");
    }
    private sealed class NamedCatalog:IReadOnlyVfsResourceCatalog
    {public string GetNumericLogicalId(int id)=>"OWNED722.BIN";public bool HasActiveAppendLayers=>false;}
}
