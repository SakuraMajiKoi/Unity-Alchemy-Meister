using System.Buffers.Binary;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class NativeLoadBoundary737Tests
{
    internal sealed class Halt:Exception{}
    private sealed class InterveningVfs(IReadOnlyVfs inner,Action change):IReadOnlyVfs,IReadOnlyVfsResourceCatalog,IReadOnlyVfsAppendMounts
    {
        internal int Changes;
        private void Touch(){if(Changes==0){Changes++;change();}}
        public bool TryResolve(string id,out VfsEntry entry){Touch();return inner.TryResolve(id,out entry);}
        public VfsEntry Resolve(string id){Touch();return inner.Resolve(id);}
        public VfsEntry ResolveNumeric(int id){Touch();return inner.ResolveNumeric(id);}
        public byte[] ReadAllBytes(string id){Touch();return inner.ReadAllBytes(id);}
        public string GetNumericLogicalId(int id){Touch();return ((IReadOnlyVfsResourceCatalog)inner).GetNumericLogicalId(id);}
        public bool HasActiveAppendLayers{get{Touch();return ((IReadOnlyVfsResourceCatalog)inner).HasActiveAppendLayers;}}
        public IReadOnlyList<int> MountedAppendNamespaces{get{Touch();return ((IReadOnlyVfsAppendMounts)inner).MountedAppendNamespaces;}}
    }
    internal sealed class Backend:ISys4NativeBgmFadeBackend
    {
        internal int Calls;
        public int ReadStoredBaseVolume(){Calls++;return 7100;}
        public void SetBaseAndPhysicalVolume(int v){Calls++;}
        public void StoreBaseVolume(int v){Calls++;}
        public void ApplyPhysicalVolume(int v){Calls++;}
        public void Start(int id,int mode){Calls++;}
        public bool IsPlaying(){Calls++;return false;}
        public void Stop(){Calls++;}
    }
    private sealed class Image(int id):Sys4NativeResolvedImage(id){}
    internal sealed class Pcm(Sys4NativeSoundBankProtocol protocol):ISys4NativePcmSound
    {
        public int Query(int c)=>throw new Exception("No caller physical query");
        public int ReadChannelBaseVolume(int c)=>protocol.ReadBaseVolume(c);
        public void StoreChannelBaseVolume(int c,int v)=>protocol.StoreBaseVolume(c,v);
        public int SetChannelVolume(int c,int v)=>protocol.SetBaseAndPhysicalVolume(c,v);
        public int ApplyChannelVolume(int c,int v)=>throw new Exception();
        public int LoadChannel(int c,object catalog,object source)=>throw new Exception();
        public int StartChannel(int c,int mode)=>throw new Exception();
        public int StopChannel(int c)=>throw new Exception();
    }
    internal sealed class Loader(Sys4NativeSurfaceGeometryRegistry sources):ISys4PreparedNativeSurfaceLoader
    {
        public bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry r)=>ReferenceEquals(r,sources);
        public Sys4NativeResolvedImage Resolve(int n)=>new Image(n);
        public Sys4NativeCreatedSurface Construct(int n,bool d)=>new(()=>{});
        public bool Initialize(Sys4NativeCreatedSurface s,Sys4NativeResolvedImage i,uint k,bool d){s.Geometry.InitializeCreated(1,1,0);return true;}
        public void Bind(int n,Sys4NativeCreatedSurface s){}
        public void Release(Sys4NativeResolvedImage i){}
    }
    internal static void Run(string root,string output)
    {
        const int Budget=64*1024*1024;int checks=0;
        void Check(bool b,string why){checks++;if(!b)throw new InvalidDataException("Boundary737: "+why);}
        void Refuse(Action a,string why){try{a();}catch(Exception e)when(e is InvalidOperationException or ArgumentException or InvalidDataException){checks++;return;}throw new InvalidDataException("Expected refusal: "+why);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var original=Sys4ScriptParser.Parse(vfs.ResolveNumeric(17529).ReadAllBytes());
        Check(original.TryGetInstruction(0x2d28,out var at),"effective load instruction");
        var storeString=new Sys4Instruction(0x2d10,0x1a9,"store-current-data-string",new[]{new Sys4Argument(5,2)});
        var storeInteger=new Sys4Instruction(0x2d1c,0x1a2,"store-current-data-int",new[]{new Sys4Argument(3,0x4f1)});
        var script=new Sys4Script(original.Header,new[]{storeString,storeInteger,at},original.InstructionDataEnd);
        var vm=new Sys4Vm();var backend=new Backend();int clocks=0;
        vm.AudioState.AttachNativeBgmBackend(backend,vm.TransitionState,()=>{clocks++;return 0xfffffff0;});
        vm.AudioState.PlayBgm(36,1);vm.AudioState.StartBgmFade(4321,99,false);
        var protocol=new Sys4NativeSoundBankProtocol((_,_)=>{},(_,_)=>{},(_,_)=>1);
        vm.AudioState.AttachNativeSoundSettings(new Sys4NativeSoundSettings(protocol,new Pcm(protocol),new Sys4NativeSeManager(),vm.VoiceTextPlaybackState,()=>0,()=>0,2,null,()=>vm.AudioState.NativeBgm));
        vm.Start(script);
        Refuse(()=>vm.CaptureNativeLoadCaller737(script,at),"capture outside execution");
        Refuse(()=>vm.CaptureNativeLoadShared762(script,at,Budget),"shared capture outside execution");
        var scratch=Path.Combine(output,"Synthetic");Directory.CreateDirectory(scratch);
        var bmp=new byte[58];BinaryPrimitives.WriteUInt16LittleEndian(bmp,0x4d42);
        foreach(var p in new[]{(10,54),(14,40),(18,1),(22,1)})BinaryPrimitives.WriteInt32LittleEndian(bmp.AsSpan(p.Item1,4),p.Item2);
        BinaryPrimitives.WriteUInt16LittleEndian(bmp.AsSpan(26,2),1);BinaryPrimitives.WriteUInt16LittleEndian(bmp.AsSpan(28,2),24);
        File.WriteAllBytes(Path.Combine(scratch,"SAVE00.STH"),bmp);
        var surfaces=new Sys4NativeSurfaceGeometryRegistry(new Sys4NativeGraphicsWaitState());surfaces.InitializeFreshNativeOwnership();surfaces.InitializeFreshNativeDescriptors();
        var thumb=new Sys4NativeSaveThumbnail735(scratch,1,surfaces,new Loader(surfaces));thumb.Prepare((_,_)=>{});
        using(var file=thumb.Open(0)!)Check(thumb.Load(file,0)==0,"synthetic opaque thumbnail publication");
        vm.AttachNativeSaveThumbnail735(thumb);
        vm.AttachNativeSaveListing(new Sys4NativeSaveMetadataListing734(scratch,Sys4NativeGameAdmission711.FromIndex(vfs.Resolve("SYS4INI.BIN").ReadAllBytes())));
        vm.SetGlobalInteger(0xfd40f,1);vm.SetGlobalInteger(0x4f1,0);vm.SetLocalInteger(0x13b,5);
        vm.SetGlobalString(2,"synthetic762");
        string fixture=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA");
        var dat=File.ReadAllBytes(Path.Combine(fixture,"SAVE/SAVE05.DAT"));var ini=File.ReadAllBytes(Path.Combine(fixture,"SYS4REG.INI"));
        Sys4NativeLoadBoundary737? transaction=null;
        vm.ManagedInstruction+=(owner,instruction)=>{
            if(instruction.Opcode!=0x1a1)return;
            int calls=backend.Calls,ticks=clocks;
            var snap=vm.CaptureNativeLoadCaller737(owner,instruction);
            Check(snap.ControlFlags==0x200&&snap.Fade.TargetFactor==4321&&snap.Timer.Origin==0xfffffff0&&snap.Timer.Duration==9,"actual nondefault fade/timer/200 fields observed");
            Check(backend.Calls==calls&&clocks==ticks,"observation performs no backend or clock queries");
            Refuse(()=>vm.CaptureNativeLoadCaller737(original,instruction),"same instruction foreign script");
            Refuse(()=>vm.CaptureNativeLoadCaller737(owner,new Sys4Instruction(at.ByteOffset,at.Opcode,at.Label,at.Arguments)),"copied instruction identity");
            Exception? other=null;var thread=new Thread(()=>{try{vm.CaptureNativeLoadCaller737(owner,instruction);}catch(Exception e){other=e;}});thread.Start();thread.Join();
            Check(other is InvalidOperationException,"foreign thread refuses during owner execution");
            Refuse(()=>Sys4NativeLoadBoundary737.Prepare(vm,owner,instruction,vfs,dat,ini,8,Budget),"budget failure before candidate publication");
            uint beforePreparation=vm.RandomState;
            var intervening=new InterveningVfs(vfs,()=>vm.SetRandomSeed(beforePreparation^1u));
            Refuse(()=>Sys4NativeLoadBoundary737.Prepare(vm,owner,instruction,intervening,dat,ini,Budget,Budget),"757 change during preparation must not become accepted baseline");
            Check(intervening.Changes==1&&vm.RandomState==(beforePreparation^1u),"757 intervention actually occurred during VFS preparation");
            vm.SetRandomSeed(beforePreparation); // Test-owned intervention only; no production rollback is invented.
            var voice=vm.VoiceTextPlaybackState;
            int voiceBefore=voice.NativeField14908;
            var voiceIntervention=new InterveningVfs(vfs,()=>voice.SetNativeFields(voiceBefore^1,voice.NativeField14934,voice.NativeField7209C,voice.NativeField720A0,voice.NativeField7208C));
            Refuse(()=>Sys4NativeLoadBoundary737.Prepare(vm,owner,instruction,voiceIntervention,dat,ini,Budget,Budget),"785 changed voice owner cannot become accepted baseline");
            Check(voiceIntervention.Changes==1&&voice.NativeField14908==(voiceBefore^1),"785 voice intervention actually ran during preparation");
            voice.SetNativeFields(voiceBefore,voice.NativeField14934,voice.NativeField7209C,voice.NativeField720A0,voice.NativeField7208C); // Test-owned intervention only.
            Check(vm.CurrentDataStoreCount==1&&vm.CurrentDataStringStoreCount==1&&vm.TryReadNativeSharedInteger762(0x4f1,out int sharedBefore)&&sharedBefore==0,"762 actual store instructions populated the canonical caller maps");
            var sharedIntervention=new InterveningVfs(vfs,()=>vm.SetCurrentDataInteger(0x4f1,1));
            Refuse(()=>Sys4NativeLoadBoundary737.Prepare(vm,owner,instruction,sharedIntervention,dat,ini,Budget,Budget),"762 changed shared map cannot become accepted baseline");
            Check(sharedIntervention.Changes==1&&vm.TryReadNativeSharedInteger762(0x4f1,out int intervened)&&intervened==1,"762 shared intervention actually ran during preparation");
            vm.SetCurrentDataInteger(0x4f1,0); // Only this fixture's injected mutation.
            var readTextBefore=vm.NativeReadText764.Capture764(Budget);
            var readTextIntervention=new InterveningVfs(vfs,()=>vm.NativeReadText764.Enqueue(123,1,3));
            Refuse(()=>Sys4NativeLoadBoundary737.Prepare(vm,owner,instruction,readTextIntervention,dat,ini,Budget,Budget),"764 changed read-text queue cannot become accepted baseline");
            Check(readTextIntervention.Changes==1&&!readTextBefore.Matches(vm.NativeReadText764),"764 read-text intervention actually occurred during preparation");
            // Retain the fixture-owned queue entry as current caller state; do
            // not invent a production rollback/reset of the live database.
            var currentReadText=vm.NativeReadText764.Capture764(Budget);
            var preferenceIntervention=new InterveningVfs(vfs,()=>vm.AudioState.TrySetNativeVolumeBank(0,2500));
            Refuse(()=>Sys4NativeLoadBoundary737.Prepare(vm,owner,instruction,preferenceIntervention,dat,ini,Budget,Budget),"923 preference mutation during VFS cannot become the accepted baseline");
            Check(preferenceIntervention.Changes==1&&protocol.Master530==2500,"923 native preference intervention actually occurred");
            transaction=Sys4NativeLoadBoundary737.Prepare(vm,owner,instruction,vfs,dat,ini,Budget,Budget);
            transaction.RequireCallerUnchanged();checks++;
            var candidate=transaction.Preparation.Candidate;
            Check(candidate.NativeSavedReadTextBound764&&currentReadText.Matches(candidate.NativeReadText764)&&!ReferenceEquals(candidate.NativeReadText764,vm.NativeReadText764),"764 current caller read-text maps and pending queue enter same independent candidate owner");
            Refuse(()=>candidate.BindNativeSavedReadText764(currentReadText),"764 read-text binding is one-shot");
            candidate.NativeReadText764.Drain();
            Check(currentReadText.Matches(vm.NativeReadText764)&&!currentReadText.Matches(candidate.NativeReadText764),"764 candidate queue drain never aliases caller");
            Check(candidate.NativeSavedSharedBound762&&candidate.NativeSharedIntegerCount762==1&&candidate.NativeSharedStringCount762==1&&candidate.TryReadNativeSharedInteger762(0x4f1,out int sharedAfter)&&sharedAfter==0&&candidate.TryReadNativeSharedString762(2,out string sharedString)&&sharedString=="synthetic762","762 same canonical candidate maps receive actual caller values, including explicit zero");
            Refuse(()=>candidate.BindNativeSavedShared762(vm.CaptureNativeLoadShared762(owner,instruction,Budget)),"762 candidate cannot rebind shared maps");
            candidate.SetCurrentDataInteger(0x4f1,17);
            Check(vm.TryReadNativeSharedInteger762(0x4f1,out int callerShared)&&callerShared==0,"762 private candidate map does not alias caller map");
            Check(candidate.NativeSaveCandidateIncomplete712&&candidate.FrameCount==0&&candidate.NativeInitializationInstructions718==0,"private prepared candidate is blocked before resource execution");
            Check(transaction.Preparation.RootScriptId==0&&transaction.Preparation.Sources.Select(s=>s.Id).Order().SequenceEqual(new uint[]{0,17624,17734}),"pinned SYSTEM4 root, callback and saved Town closure from733 evidence");
            Check(candidate.AudioState.NativeBgm==null&&!candidate.TryReadNativeRestoreHostFlags719(0x200,out _),"observed caller state never grants native preservation/admission");
            Check(!ReferenceEquals(candidate,vm)&&!ReferenceEquals(candidate.AudioState,vm.AudioState),"private VM and audio owners");
            Check(transaction.Preparation.SoundInput.TryRead("Volume0",out int master923)&&master923==2500&&candidate.TextState.Configuration720.SoundInput724!.TryRead("Volume0",out int configured923)&&configured923==2500,"923 witnessed current preference enters independent candidate configuration and physical plan");
            Check(backend.Calls==calls&&clocks==ticks,"preparation makes no caller backend/clock calls");
            vm.TransitionState.ClearNativeControlFlag(0x200);
            Refuse(()=>transaction.RequireCallerUnchanged(),"changed caller flags detected");
            vm.TransitionState.SetNativeControlFlag(0x200);
            transaction.RequireCallerUnchanged();checks++;
            throw new Halt(); // Prevent actual1A1dispatch in this synthetic fixture.
        };
        try{vm.StepFrame();throw new InvalidDataException("Missing boundary observation");}catch(Halt){}
        Check(transaction!=null,"boundary reached exactly through normal managed observer");
        Refuse(()=>transaction!.RequireCallerUnchanged(),"outside execution cannot reuse observation");
        Refuse(()=>transaction!.Preparation.Candidate.StepFrame(),"normal candidate execution still blocked");
        Check(File.ReadAllBytes(Path.Combine(fixture,"SAVE/SAVE05.DAT")).AsSpan().SequenceEqual(dat)&&File.ReadAllBytes(Path.Combine(fixture,"SYS4REG.INI")).AsSpan().SequenceEqual(ini),"fixture bytes unchanged");
        File.WriteAllText(Path.Combine(output,"boundary737.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,scope="Synthetic execution-boundary/thread/identity/effect-free live managed snapshot and actual read-only Town preparation; no native preservation, B7, adoption or resumed gameplay claim."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS boundary737: {checks} checks; private caller observation/preparation, normal load still refused.");
    }
}
