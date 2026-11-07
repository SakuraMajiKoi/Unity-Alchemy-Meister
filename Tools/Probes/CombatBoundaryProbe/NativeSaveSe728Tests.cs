using System.Buffers.Binary;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;

internal static class NativeSaveSe728Tests
{
    internal static void RunPhysical(string root,string output)
    {
        Directory.CreateDirectory(output);int checks=0;
        void Check(bool value,string why){checks++;if(!value)throw new InvalidDataException("Physical SE728: "+why);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        byte[] authored=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();
        string iniPath=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI");byte[] ini=File.ReadAllBytes(iniPath);
        var input=Sys4NativeSoundInput724.Read(Sys4NativeSettings710.Read(ini));
        string worker=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe");
        string codec=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/x86/ogg_codec_candidate382.dll");
        const string WorkerSha="e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b";
        // Existing495 NativeSeProbe's authored startup SE; no voice/scene source.
        const int StartupSe=0x3443,StartupChannel=2;
        using(var sound=new Sys4CanonicalSoundHost(vfs,authored,worker,WorkerSha,codec,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,input))
        {
            Check(sound.Bank.DiagnosticMute&&sound.BootResult==1&&sound.StoredBootInput726,"explicit original preferences and diagnostic mute");
            sound.Se.Load(StartupChannel,StartupSe);var previous=sound.Protocol.ReadKnownChannel(StartupChannel);
            Check(previous!=null&&sound.Protocol.Query(StartupChannel)==0,"authored SE prepared without playback");
            int[] ids=new int[10];ids[StartupChannel]=-1;sound.Se.Enabled414=0;
            sound.Se.RestoreSavedIdentities728(ids);
            Check(sound.Se.ReadIdentity(StartupChannel)==-1&&ReferenceEquals(previous,sound.Protocol.ReadKnownChannel(StartupChannel)),"negative saved ID changes identity but retains actual buffer");
            ids[StartupChannel]=0;sound.Se.RestoreSavedIdentities728(ids);
            Check(sound.Se.ReadIdentity(StartupChannel)==0&&ReferenceEquals(previous,sound.Protocol.ReadKnownChannel(StartupChannel)),"zero saved ID retains actual buffer");
            ids[StartupChannel]=StartupSe;sound.Se.RestoreSavedIdentities728(ids);
            Check(sound.Se.ReadIdentity(StartupChannel)==StartupSe&&sound.Protocol.ReadKnownChannel(StartupChannel)!=null&&
                !ReferenceEquals(previous,sound.Protocol.ReadKnownChannel(StartupChannel)),"positive ID replaces actual buffer despite disabled SE playback");
            Check(sound.Protocol.Query(StartupChannel)==0&&sound.Protocol.ReadKnownChannel(11)==null&&sound.Protocol.ReadKnownChannel(12)==null,"reload never starts SE/music/voice");
            var device=sound.Bank.ReadDevice(StartupChannel)??throw new InvalidOperationException("Missing owned SE device");
            Check(device.DiagnosticVolume(out int muted)==0&&muted==-10000,"physical diagnostic mute retained");
        }
        Check(File.ReadAllBytes(iniPath).AsSpan().SequenceEqual(ini),"immutable original-input snapshot unchanged after retirement");
        File.WriteAllText(Path.Combine(output,"native-se728-physical.json"),JsonSerializer.Serialize(new{
            status="PASS_SCOPED_PHYSICAL_MUTED",checks,source="495 authored startup SE0x3443/channel2",playback=false,
            scope="same actual canonical Sound/SE owner retains buffers for saved0/-1 and replaces positive ID with no start; hidden muted DirectSound, explicit original boot preferences",
            loadCallbackIntegration=false,actualResumedGameplay=false
        },new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS physical SE728: {checks} checks; hidden muted owned buffer reload/retention; no playback.");
    }
    private sealed class Catalog : ISys4NativePcmCatalog
    {
        internal readonly List<string> Calls;
        internal Action? BeforeResolve;
        internal object? Context;
        internal int FailAt=-1,Count;
        internal Catalog(List<string> calls){Calls=calls;}
        public object Resolve(object? context,object? word,ref int temporary)
        {
            BeforeResolve?.Invoke();
            if(!ReferenceEquals(context,Context))throw new Exception("SE context identity changed");
            Calls.Add("resolve:"+word);temporary=-77;
            if(Count++==FailAt)throw new IOException("Synthetic isolated resource failure");
            return word!;
        }
    }
    private sealed class Sound : ISys4NativePcmSound,ISys4NativeSoundUnload
    {
        internal readonly List<string> Calls=new();
        internal readonly int[] Buffers=Enumerable.Repeat(-123,13).ToArray();
        internal object? Catalog;
        internal int Result=1;
        public int LoadChannel(int channel,object catalog,object source)
        {
            if(!ReferenceEquals(catalog,Catalog))throw new Exception("SE catalog identity changed");
            Calls.Add($"load:{channel}:{source}");Buffers[channel]=unchecked((int)(uint)source);return Result;
        }
        public int UnloadChannel(int channel){Calls.Add("unload:"+channel);return 1;}
        public int StartChannel(int channel,int mode){Calls.Add("start");return 1;}
        public int StopChannel(int channel){Calls.Add("stop");return 1;}
        public int Query(int channel){Calls.Add("query");return 0;}
        public int ReadChannelBaseVolume(int channel){Calls.Add("read-volume");return 0;}
        public void StoreChannelBaseVolume(int channel,int value){Calls.Add("store-volume");}
        public int SetChannelVolume(int channel,int value){Calls.Add("set-volume");return 1;}
        public int ApplyChannelVolume(int channel,int value){Calls.Add("apply-volume");return 1;}
    }
    internal static void Run(string workspace,string output)
    {
        const int Budget=64*1024*1024;
        int checks=0,slots=0,positive=0;
        void Check(bool value,string why){checks++;if(!value)throw new InvalidDataException("SE728: "+why);}
        Sys4NativeSaveSlot710? seed=null;
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        foreach(string path in Directory.EnumerateFiles(Path.Combine(workspace,corpus,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(p=>p,StringComparer.Ordinal))
        {
            byte[] bytes=File.ReadAllBytes(path);var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(bytes,Budget));seed??=slot;
            Check(slot.SavedSeIdentities728.Length==10,"native ten-word table");
            for(int c=0;c<10;c++)
            {
                int expected=BinaryPrimitives.ReadInt32LittleEndian(slot.Container.Payload.Span.Slice(12+c*4,4));
                Check(slot.SavedSeIdentities728[c]==expected,"raw little-endian saved identity");if(expected>0)positive++;
            }
            var manager=new Sys4NativeSeManager();manager.RestoreSavedIdentities728(slot.SavedSeIdentities728);
            for(int c=0;c<10;c++)Check(manager.ReadIdentity(c)==slot.SavedSeIdentities728[c],"unbound canonical manager receives all identities");
            Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes),"immutable corpus unchanged");slots++;
        }
        if(seed==null)throw new InvalidDataException("Missing numeric save fixture");
        foreach(int raw in new[]{int.MinValue,-1,0,1,int.MaxValue})
        {
            byte[] expanded=new byte[seed.Container.Payload.Length+8];seed.Container.Payload.Span.CopyTo(expanded.AsSpan(8));
            for(int c=0;c<10;c++)BinaryPrimitives.WriteInt32LittleEndian(expanded.AsSpan(20+c*4,4),unchecked(raw+c));
            var slot=Sys4NativeSaveSlot710.Read(new(seed.Container.Header.ToArray(),expanded,Array.Empty<byte>(),3,20));
            Array.Fill(expanded,(byte)255);
            for(int c=0;c<10;c++)Check(slot.SavedSeIdentities728[c]==unchecked(raw+c),"snapshot independent of caller storage");
        }
        foreach(int result in new[]{0,1,-1})
        foreach(int enabled in new[]{0,1})
        foreach(int binding in new[]{0,1,2,3})
        {
            int[] ids={0,1,-1,int.MinValue,int.MaxValue,17,0,-2,23,29};
            var manager=new Sys4NativeSeManager();var sound=new Sound();
            var catalog=new Catalog(sound.Calls){Context=new object()};sound.Catalog=catalog;
            manager.Bind(catalog.Context,sound,catalog);
            for(int c=10;c<13;c++)manager.Load(c,100+c);
            sound.Result=result;
            int[] before=sound.Buffers.ToArray();sound.Calls.Clear();
            manager.Bind(catalog.Context,(binding&1)!=0?sound:null,(binding&2)!=0?catalog:null);manager.Enabled414=enabled;
            catalog.BeforeResolve=()=>{for(int c=0;c<10;c++)Check(manager.ReadIdentity(c)==ids[c],"complete identity copy precedes first resource effect");};
            manager.RestoreSavedIdentities728(ids);
            for(int c=0;c<10;c++)Check(manager.ReadIdentity(c)==ids[c],"resource temporary never replaces saved ID");
            var expected=new List<string>();
            if(binding==3)for(int c=0;c<10;c++)if(ids[c]>0){expected.Add("resolve:"+unchecked((uint)ids[c]));expected.Add($"load:{c}:{unchecked((uint)ids[c])}");}
            Check(sound.Calls.SequenceEqual(expected),"native ordered positive-only reload; ignores enable/result; no playback/gain/unload");
            for(int c=0;c<13;c++)Check(sound.Buffers[c]==(binding==3&&c<10&&ids[c]>0?ids[c]:before[c]),"nonpositive and channels10..12 retain existing buffers");
            for(int c=10;c<13;c++)Check(manager.ReadIdentity(c)==100+c,"outside saved ten identities preserved");
            var saved=sound.Calls.ToArray();var rejected=false;
            try{manager.RestoreSavedIdentities728(new int[9]);}catch(ArgumentException){rejected=true;}
            Check(rejected&&sound.Calls.SequenceEqual(saved)&&manager.ReadIdentity(9)==ids[9],"bad extent refuses before any copy or resource effect");
        }
        {
            var manager=new Sys4NativeSeManager();var sound=new Sound();var catalog=new Catalog(sound.Calls){Context=new object(),FailAt=1};sound.Catalog=catalog;
            manager.Bind(catalog.Context,sound,catalog);int[] ids={1,2,3,4,5,6,7,8,9,10};bool failed=false;
            try{manager.RestoreSavedIdentities728(ids);}catch(IOException){failed=true;}
            Check(failed&&sound.Calls.SequenceEqual(new[]{"resolve:1","load:0:1","resolve:2"}),"failure propagates at original ordered boundary");
            for(int c=0;c<10;c++)Check(manager.ReadIdentity(c)==ids[c],"failure retains already-copied identity table");
            Check(sound.Buffers[0]==1&&sound.Buffers[1]==-123,"failure leaves partial isolated effects; adoption must reject candidate");
        }
        File.WriteAllText(Path.Combine(output,"native-save-se728.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,slots,positiveSavedEntries=positive,
            scope="331 immutable raw saved SE tables and canonical manager ordered reload with mock Sound/catalog; nonpositive buffer retention and unbound/error semantics",
            physicalAudio=false,loadCallbackIntegration=false,actualResumedGameplay=false,
            remaining="caller-buffer reconstruction, actual physical reload, shared Sound/channel lifetime, independent candidate outcome and adoption"
        },new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS SE728: {checks} checks/{slots} slots/{positive} positive saved entries; no physical audio or VM load admission.");
    }
}
