using System.Buffers.Binary;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;

internal static class NativeSaveSeOwner729Tests
{
    internal static void Run(string root,string output)
    {
        const int Budget=64*1024*1024;int checks=0,slots=0;
        void Check(bool value,string why){checks++;if(!value)throw new InvalidDataException("SE owner729: "+why);}
        void Refuse(Action action,string why)
        {try{action();}catch(Exception e)when(e is InvalidOperationException or ArgumentException or NotSupportedException or InvalidDataException){checks++;return;}throw new InvalidDataException("Expected refusal: "+why);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        byte[] authored=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();var admission=Sys4NativeGameAdmission711.FromIndex(authored);
        using var inventory=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Doc/Game Systems/OpcodeInventory.json")));
        var arities=inventory.RootElement.GetProperty("rows").EnumerateArray().ToDictionary(x=>x.GetProperty("opcode").GetUInt32(),x=>x.GetProperty("catalog_arity").GetInt32());
        var sources=new Dictionary<uint,(ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries)>();
        (ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries) Resolve(uint id)
        {
            if(vfs.GetNumericLogicalId(unchecked((int)id)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Quarantined source");
            if(!sources.TryGetValue(id,out var row))
            {byte[] bytes=vfs.ResolveNumeric(unchecked((int)id)).ReadAllBytes();row=(bytes,Sys4NativeInstructionBoundaries711.Read(bytes,op=>arities.TryGetValue(op,out int n)?n:null));sources.Add(id,row);}return row;
        }
        Sys4Vm Create(Sys4NativeSaveSlot710 slot)=>Sys4Vm.CreateNativeSaveCandidate729(slot,admission,Budget/4,Budget/4,Budget,Budget/4,Budget,Resolve);
        Sys4NativeSaveSlot710? seed=null;
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        foreach(string path in Directory.EnumerateFiles(Path.Combine(root,corpus,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(p=>p,StringComparer.Ordinal))
        {
            byte[] file=File.ReadAllBytes(path);var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(file,Budget));seed??=slot;
            var vm=Create(slot);var owner=vm.AudioState.NativeSavedSeManager729;
            Check(owner!=null&&vm.AudioState.NativeSavedSeIdentitiesKnown729&&vm.AudioState.NativeSeAttached&&!owner.HasAnyBinding729,"one unbound canonical saved SE owner");
            for(int c=0;c<10;c++)Check(owner!.ReadIdentity(c)==BinaryPrimitives.ReadInt32LittleEndian(slot.Container.Payload.Span.Slice(12+c*4,4)),"raw original table equals canonical owner");
            Check(vm.FrameCount==0&&vm.NativeInitializationInstructions718==0&&vm.AudioState.PlayCount==0&&vm.AudioState.NativeBgm==null&&!vm.NativeSavedSeReloadAttempted729,"no instruction/frame/backend/audio effects");
            Check(vm.AudioState.BgmSoundId==slot.MusicTrack724&&vm.AudioState.NativeSavedMusicTrackKnown724,"same graph retains saved music");
            Refuse(()=>vm.AudioState.RestoreNativeSavedSeIdentities729(slot.SavedSeIdentities728),"no duplicate or competing SE owner");
            Refuse(()=>vm.StepFrame(),"normal frame guard remains");
            Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(file),"original slot immutable");slots++;
        }
        if(seed==null)throw new InvalidDataException("Missing original fixture");
        var freshAudio=new Sys4AudioState();
        foreach(int length in new[]{0,9,11})Refuse(()=>freshAudio.RestoreNativeSavedSeIdentities729(new int[length]),"bad extent preflight");
        Check(!freshAudio.NativeSavedSeIdentitiesKnown729&&!freshAudio.NativeSeAttached,"bad extent publishes no owner");
        freshAudio.RestoreNativeSavedSeIdentities729(new int[10]);Refuse(()=>freshAudio.AttachNativeSe(new Sys4NativeSeManager()),"ordinary attach cannot replace saved owner");
        var halfBound=new Sys4NativeSeManager();halfBound.Bind(new object(),null,null);
        Refuse(()=>new Sys4CanonicalSoundHost(vfs,authored,"unopened","unopened","unopened",IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,seOwner729:halfBound),"partial binding refused before device or worker paths");
        Refuse(()=>new Sys4CanonicalSoundHost(vfs,authored,"unopened","unopened","unopened",IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,seOwner729:new Sys4NativeSeManager()),"stored preferences mandatory for owner reuse");

        //Only495's ordinary authored startup SE reaches physical decoding.
        byte[] expanded=new byte[seed.Container.Payload.Length+8];seed.Container.Payload.Span.CopyTo(expanded.AsSpan(8));
        for(int c=0;c<10;c++)BinaryPrimitives.WriteInt32LittleEndian(expanded.AsSpan(20+c*4,4),c==2?0x3443:0);
        var synthetic=Sys4NativeSaveSlot710.Read(new(seed.Container.Header.ToArray(),expanded,Array.Empty<byte>(),3,20));
        var candidate=Create(synthetic);var candidateSe=candidate.AudioState.NativeSavedSeManager729!;
        var other=Create(synthetic);byte[] ini=File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI"));
        var input=Sys4NativeSoundInput724.Read(Sys4NativeSettings710.Read(ini));
        string worker=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe"),codec=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/x86/ogg_codec_candidate382.dll");
        const string WorkerSha="e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b";
        Sys4CanonicalSoundHost? retiredFirst=null;
        using(var sound=new Sys4CanonicalSoundHost(vfs,authored,worker,WorkerSha,codec,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,input,candidateSe))
        {
            Check(ReferenceEquals(sound.Se,candidateSe)&&candidateSe.Bound,"actual canonical Sound binds candidate's exact SE owner");
            Exception? wrongThread=null;
            System.Threading.Tasks.Task.Run(()=>{try{candidate.ReloadNativeSavedSeResources729(sound);}catch(Exception e){wrongThread=e;}}).GetAwaiter().GetResult();
            Check(wrongThread is InvalidOperationException&&!candidate.NativeSavedSeReloadAttempted729&&sound.Protocol.ReadKnownChannel(2)==null,
                "wrong VM thread refuses before admission, resource resolution or native calls");
            Refuse(()=>other.ReloadNativeSavedSeResources729(sound),"wrong owner rejected before side effects");
            Refuse(()=>new Sys4Vm().ReloadNativeSavedSeResources729(sound),"ordinary VM rejected");
            Check(!other.NativeSavedSeReloadAttempted729&&sound.Protocol.ReadKnownChannel(2)==null,"refusal leaves candidate and physical channel unchanged");
            candidateSe.RestoreSavedIdentities728(new int[10]);
            Refuse(()=>candidate.ReloadNativeSavedSeResources729(sound),"changed saved identity table refused");
            Check(!candidate.NativeSavedSeReloadAttempted729&&sound.Protocol.ReadKnownChannel(2)==null,"changed-table refusal has no resource effects");
            candidateSe.RestoreSavedIdentities728(synthetic.SavedSeIdentities728);
            retiredFirst=sound;
        }
        Refuse(()=>candidate.ReloadNativeSavedSeResources729(retiredFirst!),"retired exact owner with unchanged IDs and no prior attempt refused");
        Check(!candidate.NativeSavedSeReloadAttempted729,"retired-host refusal cannot begin resource application");
        //A new independent fixture performs the valid before-callback reload.
        candidate=Create(synthetic);candidateSe=candidate.AudioState.NativeSavedSeManager729!;
        var host=new Sys4CanonicalSoundHost(vfs,authored,worker,WorkerSha,codec,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,input,candidateSe);
        try
        {
            candidate.ReloadNativeSavedSeResources729(host);var channel=host.Protocol.ReadKnownChannel(2);
            Check(candidate.NativeSavedSeReloadAttempted729&&channel!=null&&host.Protocol.Query(2)==0,"same VM/AudioState/SE/Sound resource reload without start");
            Refuse(()=>candidate.ReloadNativeSavedSeResources729(host),"repeat reload refused");
            Check(ReferenceEquals(channel,host.Protocol.ReadKnownChannel(2)),"repeat refusal cannot replace channel");
            Refuse(()=>candidate.StepFrame(),"physical attachment grants no normal execution");
            Check(candidate.FrameCount==0&&candidate.AudioState.PlayCount==0&&candidate.NativeInitializationInstructions718==0&&
                host.Protocol.ReadKnownChannel(11)==null&&host.Protocol.ReadKnownChannel(12)==null,"no callback/music/voice/frame execution");
            var device=host.Bank.ReadDevice(2)??throw new InvalidOperationException("Missing owned SE device");
            Check(device.DiagnosticVolume(out int volume)==0&&volume==-10000,"physical mute retained");
            //Run the actual authored prefix on this same candidate and Sound
            //graph. New SE ownership must not bypass the unproved B7 boundary.
            int callbackId=Sys4IndexReader.Read(authored).Entries.Select((entry,id)=>(entry,id))
                .Single(x=>string.Equals(x.entry.Name,"CALLBACK_LOAD.BIN",StringComparison.OrdinalIgnoreCase)).id;
            var callback=Resolve(unchecked((uint)callbackId));
            using(var prior=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/Save723/VerifiedA/records/result.json"))))
                Check(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(callback.Source.Span))==prior.RootElement.GetProperty("callbackSourceSha256").GetString(),"pinned effective original callback");
            candidate.StageNativeSaveCallback717(callbackId,vfs,callback.Source.Span,callback.Boundaries,Budget/4);
            candidate.BindNativeSaveSettings720(ini,ini.Length);candidate.BindNativeSaveSoundInput724();
            using var graphics=candidate.CreateNativeSaveDevelopmentGraphics722(Sys4CanonicalDeviceStack.QueryParameters(),0);
            int events=0;candidate.BeforeInstruction+=_=>events++;candidate.AfterInstruction+=_=>events++;uint rng=candidate.RandomState;
            var prefix=candidate.RunNativeSaveInitialization724(32,4096);
            Check(prefix.Executed==12&&prefix.Stop==Sys4NativeInitializationStop718.UnadmittedAudio&&prefix.Opcode==0xb7&&prefix.ByteOffset==228,
                "same candidate VM/AudioState/SE/Sound executes authentic prefix and refuses unproved B7");
            Check(ReferenceEquals(candidate.AudioState.NativeSavedSeManager729,host.Se)&&ReferenceEquals(channel,host.Protocol.ReadKnownChannel(2))&&
                candidate.FrameCount==0&&events==0&&rng==candidate.RandomState&&candidate.AudioState.BgmPlayRequestCount==0,
                "prefix preserves exact SE/Sound graph and does not run normal events/frames/audio");
            Check(!candidate.TryReadNativeRestoreHostFlags719(0x200,out _)&&candidate.AudioState.NativeBgm==null,
                "SE owner integration does not invent caller fade flags or music backend");
        }
        finally{host.Dispose();}
        //Unsupported namespaced metadata refuses before VFS resolution. The
        //attempt remains consumed even though no channel could be loaded.
        BinaryPrimitives.WriteInt32LittleEndian(expanded.AsSpan(28,4),int.MaxValue);
        var invalid=Create(Sys4NativeSaveSlot710.Read(new(seed.Container.Header.ToArray(),expanded,Array.Empty<byte>(),3,20)));
        using(var failedHost=new Sys4CanonicalSoundHost(vfs,authored,worker,WorkerSha,codec,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,input,invalid.AudioState.NativeSavedSeManager729))
        {
            Refuse(()=>invalid.ReloadNativeSavedSeResources729(failedHost),"unsupported namespace resource boundary");
            Check(invalid.NativeSavedSeReloadAttempted729&&failedHost.Protocol.ReadKnownChannel(2)==null,"partial failure consumes admission without substituting resources");
            Refuse(()=>invalid.ReloadNativeSavedSeResources729(failedHost),"failed candidate cannot retry as fresh");
        }
        Check(File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI")).AsSpan().SequenceEqual(ini),"original INI snapshot unchanged");
        File.WriteAllText(Path.Combine(output,"native-se-owner729.json"),JsonSerializer.Serialize(new{
            status="PASS_SCOPED",checks,slots,physicalSoundOwners=3,
            scope="331 original saved SE tables in actual blocked VM canonical AudioState/SE graph; same-owner hidden muted Sound binding, controlled startup-SE reload/refusal and actual12instruction callback prefix still refused atB7",
            originalSavedResourcesReloaded=false,completeCallerStateVerified=false,normalFrames=false,adoption=false,actualResumedGameplay=false
        },new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS SE owner729: {checks} checks/{slots} original candidates; exact canonical SE reused by hidden muted Sound, no gameplay/adoption.");
    }
}
