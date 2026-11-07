using System.Buffers.Binary;
using System.Text;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeSaveMusic724Tests
{
    private sealed class Backend:ISys4NativeBgmFadeBackend
    {
        internal int Calls,Track,Loop,Starts;
        public int ReadStoredBaseVolume(){Calls++;return 7500;}
        public void SetBaseAndPhysicalVolume(int v){Calls++;}
        public void StoreBaseVolume(int v){Calls++;}
        public void ApplyPhysicalVolume(int v){Calls++;}
        public void Start(int track,int loop){Calls++;Starts++;Track=track;Loop=loop;}
        public bool IsPlaying(){Calls++;return true;}
        public void Stop(){Calls++;}
    }
    internal static void Run(string workspace,string output)
    {
        const int Budget=64*1024*1024;Directory.CreateDirectory(output);int checks=0,slots=0,physical=0;var tracks=new Dictionary<int,int>();var inputRows=new List<object>();
        void Check(bool yes,string why){if(!yes)throw new InvalidDataException("NativeMusic724: "+why);checks++;}
        void Refuse(Action action,string why){try{action();}catch(Exception e)when(e is ArgumentException or InvalidOperationException or InvalidDataException){checks++;return;}throw new InvalidDataException("Expected refusal: "+why);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(workspace,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();var admission=Sys4NativeGameAdmission711.FromIndex(index);
        int callbackId=Sys4IndexReader.Read(index).Entries.Select((entry,id)=>(entry,id)).Single(x=>string.Equals(x.entry.Name,"CALLBACK_LOAD.BIN",StringComparison.OrdinalIgnoreCase)).id;
        using var inventory=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(workspace,"Doc/Game Systems/OpcodeInventory.json")));
        var arities=inventory.RootElement.GetProperty("rows").EnumerateArray().ToDictionary(x=>x.GetProperty("opcode").GetUInt32(),x=>x.GetProperty("catalog_arity").GetInt32());
        int? Arity(uint op)=>arities.TryGetValue(op,out int n)?n:null;
        var sources=new Dictionary<uint,(ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries)>();
        (ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries) Resolve(uint id)
        {
            if(vfs.GetNumericLogicalId(unchecked((int)id)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Quarantined source");
            if(!sources.TryGetValue(id,out var row)){byte[] b=vfs.ResolveNumeric(unchecked((int)id)).ReadAllBytes();row=(b,Sys4NativeInstructionBoundaries711.Read(b,Arity));sources.Add(id,row);}return row;
        }
        var callback=Resolve(unchecked((uint)callbackId));
        using(var prior=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(workspace,"Tools/Artifacts/Save723/VerifiedA/records/result.json"))))Check(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(callback.Source.Span))==prior.RootElement.GetProperty("callbackSourceSha256").GetString(),"pinned effective callback");
        Sys4Vm Create(Sys4NativeSaveSlot710 slot)=>Sys4Vm.CreateNativeSaveCandidate724(slot,admission,Budget/4,Budget/4,Budget,Budget/4,Budget,Resolve);
        var samples=new List<(Sys4NativeSaveSlot710 Slot,byte[] Ini)>();Sys4NativeSaveSlot710? seed=null;
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        {
            byte[] ini=File.ReadAllBytes(Path.Combine(workspace,corpus,"SYS4REG.INI"));bool first=true;
            foreach(string path in Directory.EnumerateFiles(Path.Combine(workspace,corpus,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(p=>p,StringComparer.Ordinal))
            {
                byte[] file=File.ReadAllBytes(path);var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(file,Budget));seed??=slot;int expected=BinaryPrimitives.ReadInt32LittleEndian(slot.Container.Payload.Span.Slice(8,4));
                var vm=Create(slot);Check(vm.AudioState.NativeSavedMusicTrackKnown724&&vm.AudioState.BgmSoundId==expected&&slot.MusicTrack724==expected,"native header word joins canonical40C mirror");
                Check(vm.AudioState.NativeBgm==null&&vm.AudioState.BgmPlayRequestCount==0&&vm.AudioState.BgmBackendStartCount==0&&vm.FrameCount==0,"track import is not backend/fade/loop/playback initialization");
                Refuse(()=>vm.AudioState.RestoreNativeSavedMusicTrack724(expected),"duplicate saved-track publication");Refuse(()=>vm.StepFrame(),"normal frames blocked");
                Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(file),"slot bytes unchanged");tracks[expected]=tracks.GetValueOrDefault(expected)+1;slots++;
                if(first){samples.Add((slot,ini));first=false;}
            }
            Check(File.ReadAllBytes(Path.Combine(workspace,corpus,"SYS4REG.INI")).AsSpan().SequenceEqual(ini),"INI unchanged");
        }
        if(seed==null)throw new InvalidDataException("Missing seed");
        //Boundary raw IDs are deliberately synthetic; no numeric ID validation
        //or resources/audio operation is inferred from arbitrary DWORD values.
        foreach(int expected in new[]{int.MinValue,-1,0,1,int.MaxValue})
        {
            byte[] expanded=new byte[seed.Container.Payload.Length+8];seed.Container.Payload.Span.CopyTo(expanded.AsSpan(8));BinaryPrimitives.WriteInt32LittleEndian(expanded.AsSpan(16,4),expected);
            var slot=Sys4NativeSaveSlot710.Read(new(seed.Container.Header.ToArray(),expanded,Array.Empty<byte>(),3,20));var vm=Create(slot);Array.Fill(expanded,(byte)255);
            Check(vm.AudioState.BgmSoundId==expected,"exact signed DWORD input snapshot independent of caller bytes");var backend=new Backend();vm.AudioState.AttachNativeBgmBackend(backend,vm.TransitionState,()=>throw new Exception("No clock sampling admitted"));
            Check(vm.AudioState.NativeBgm!.DesiredTrack==expected&&backend.Calls==0,"later canonical facade attachment retains track without backend call/clock");
            Refuse(()=>vm.AudioState.RestoreNativeSavedMusicTrack724(0),"cannot rebind attached owner");
        }
        foreach(int expected in new[]{int.MinValue,-1,0,1,int.MaxValue})
        foreach(string key in new[]{"Sound","Music","SE","Voice","Movie","Volume0","Volume1","Volume2","Volume3","Volume4","MusicFadeOnVoicePlaying","MusicFadeOnVoicePlayingVolume"})
        {
            var raw=Sys4NativeSettings710.Read(Encoding.ASCII.GetBytes("[sound]\n"+key+"="+expected.ToString(System.Globalization.CultureInfo.InvariantCulture)+"\n"));var got=Sys4NativeSoundInput724.Read(raw);
            Check(got.TryRead(key,out int value)&&value==expected,"registered sound input exact signed value");Check(!got.TryRead("unknown",out _),"unregistered key unknown");
        }
        foreach(string value in new[]{"+17","00017","-00017"}){var got=Sys4NativeSoundInput724.Read(Sys4NativeSettings710.Read(Encoding.ASCII.GetBytes("[sound]\nMusic="+value+"\n")));Check(got.TryRead("Music",out int n)&&n==(value[0]=='-'?-17:17),"admitted sign/leadingzero subset");}
        foreach(string value in new[]{"","+","-","2147483648","-2147483649","9999999999999999999999999999","0x2","2tail","1 2"})Refuse(()=>Sys4NativeSoundInput724.Read(Sys4NativeSettings710.Read(Encoding.ASCII.GetBytes("[sound]\nMusic="+value+"\n"))),"atoi cases outside admitted subset rejected");
        var missing=Sys4NativeSoundInput724.Read(Sys4NativeSettings710.Read(Encoding.ASCII.GetBytes("[other]\nMusic=2\n[sound]\nmusic=2\n")));Check(!missing.TryRead("Music",out _),"missing or differing case stays unknown");
        var fresh=new Sys4AudioState();Refuse(()=>fresh.PlayNativeBgmLoop724(1),"B7 helper requires explicit backend");
        var active=new Sys4AudioState();var activeBackend=new Backend();active.AttachNativeBgmBackend(activeBackend,new Sys4TransitionState(),()=>0);Refuse(()=>active.RestoreNativeSavedMusicTrack724(1),"track import cannot overwrite attached state");
        var plain=new Sys4Vm();Refuse(()=>plain.BindNativeSaveSoundInput724(),"ordinary VM sound bind refused");Refuse(()=>plain.RunNativeSaveInitialization724(1,4096),"ordinary VM initialization refused");
        //Only actual physical graphics primitives run. Audio remains unbound;
        //a known track/input projection must not allow B7 to act as silence.
        var parameters=Sys4CanonicalDeviceStack.QueryParameters();
        foreach(var sample in samples)
        {
            var vm=Create(sample.Slot);vm.StageNativeSaveCallback717(callbackId,vfs,callback.Source.Span,callback.Boundaries,Budget/4);
            Refuse(()=>vm.BindNativeSaveSoundInput724(),"no second independent or absent INI source");vm.BindNativeSaveSettings720(sample.Ini,sample.Ini.Length);vm.BindNativeSaveSoundInput724();
            var input=vm.TextState.Configuration720.SoundInput724!;var values=new Dictionary<string,int>();foreach(string key in new[]{"Sound","Music","SE","Voice","Movie","Volume0","Volume1","Volume2","Volume3","Volume4"})if(input.TryRead(key,out int v))values[key]=v;
            Check(values.Count>0&&vm.AudioState.NativeBgm==null,"sound numeric projection does not create/select a physical backend");Refuse(()=>vm.BindNativeSaveSoundInput724(),"one input projection only");
            using var graphics=vm.CreateNativeSaveDevelopmentGraphics722(parameters,0);int events=0;vm.BeforeInstruction+=_=>events++;vm.AfterInstruction+=_=>events++;uint rng=vm.RandomState;
            var got=vm.RunNativeSaveInitialization724(32,4096);Check(got.Executed==12&&got.Stop==Sys4NativeInitializationStop718.UnadmittedAudio&&got.Opcode==0xb7&&got.ByteOffset==228,"precise audio refusal after actual12callback instructions");
            //Preceding055@208 is assignment4273C0/progress5 (718 proof),
            //not B7's progress3: refused instructions never publish a marker.
            Check(vm.AudioState.BgmSoundId==sample.Slot.MusicTrack724&&vm.AudioState.BgmPlayRequestCount==0&&vm.EntryControlState.Progress==5,"B7 refusal preserves saved track and previous authored marker5");
            Check(!vm.TryReadNativeRestoreHostFlags719(0x200,out _)&&vm.AudioState.NativeBgm==null,"host fade flag and backend unknown, never guessed");
            Check(vm.RunNativeSaveInitialization724(1,4096).Executed==0&&vm.NativeSavedResumeByte717(0)==228&&vm.FrameCount==0&&events==0&&rng==vm.RandomState,"stable refusal without PC/frame/events/RNG effects");
            inputRows.Add(new{retainedTrack=vm.AudioState.BgmSoundId,values,executed=got.Executed,stop=got.Stop.ToString()});physical++;
        }
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,slots,physical,tracks,inputRows,scope="Canonical saved40C owner and admitted raw sound input projection; actual original callback stops before B7 pending backend/config/fade/clock. No physical audio/Unity/full2s readiness or adoption."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS native-music724: {checks} checks/{slots} original saved tracks; {physical} physical callbacks preserve track and stop before unproved audio.");
    }
}
