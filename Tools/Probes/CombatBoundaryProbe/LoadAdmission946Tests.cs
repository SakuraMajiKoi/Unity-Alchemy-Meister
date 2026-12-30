using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
// Original-slot admission by proved properties; since 965 also for saves made inside a story. IDs, modes, days,
// counts and hashes only; no saved text, thumbnail or scene content is read.
internal static class LoadAdmission946Tests
{
    internal const string Inputs="Ported Game/Saves/NativeImport710/InputsA";
    private const int Budget=64*1024*1024;
    // Records every asset resolution. Catalogue names are metadata, counted apart.
    internal sealed class CountingVfs(LegacyGameVfs inner):IReadOnlyVfs,IReadOnlyVfsResourceCatalog,IReadOnlyVfsAppendMounts,IReadOnlyVfsConcurrentReads953,IReadOnlyVfsFileStamps953
    {
        public IDisposable? KeepFileStamps953()=>inner.KeepFileStamps953();
        public bool ConcurrentReads953=>true; // image read-ahead resolves on workers; the log is locked
        internal readonly List<string> Names=new();internal readonly List<int> Numbers=new();
        internal Func<int,VfsEntry?>? Replace;
        internal int Total=>Names.Count+Numbers.Count;
        internal bool RegistryOnly=>Numbers.Count==0&&Names.All(n=>n.EndsWith("SPINIT.BIN",StringComparison.Ordinal));
        // 965: the source of a story save is looked up in the event table as well.
        internal bool TablesOnly965=>Numbers.Count==0&&Names.All(n=>n.EndsWith("SPINIT.BIN",StringComparison.Ordinal)||n.EndsWith("SCINIT.BIN",StringComparison.Ordinal));
        // Menu images 957 are read by a worker while the session is prepared.
        private readonly object gate=new();private void Name(string id){lock(gate)Names.Add(id);}
        internal void Clear(){lock(gate){Names.Clear();Numbers.Clear();}}
        public bool TryResolve(string id,out VfsEntry entry){Name(id);return inner.TryResolve(id,out entry);}
        public VfsEntry Resolve(string id){Name(id);return inner.Resolve(id);}
        public VfsEntry ResolveNumeric(int id){lock(gate)Numbers.Add(id);return Replace?.Invoke(id)??inner.ResolveNumeric(id);}
        public byte[] ReadAllBytes(string id){Name(id);return inner.ReadAllBytes(id);}
        public string GetNumericLogicalId(int id)=>inner.GetNumericLogicalId(id);
        public bool HasActiveAppendLayers=>inner.HasActiveAppendLayers;
        public IReadOnlyList<int> MountedAppendNamespaces=>inner.MountedAppendNamespaces;
    }
    internal static LegacyGameVfs Vfs(string root,string output)=>
        LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
    internal static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    internal static byte[] Dat(string root,int slot)=>File.ReadAllBytes(Path.Combine(root,Inputs,"SAVE",Sys4NativeSaveListing.SlotFileName(slot)));
    private static int? Arity(uint op)=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null;

    internal static void Run(string root,string output)
    {
        int checks=0;var refusals=new List<object>();var positives=new List<object>();
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Admission946: "+why);}
        // The exact type and message fragment are required, so an unrelated
        // failure cannot count as the intended refusal.
        void Refuse<T>(Action action,string message,string why)where T:Exception
        {
            Exception? seen=null;try{action();}catch(Exception e){seen=e;}
            Check(seen is T&&seen.Message.Contains(message,StringComparison.Ordinal),why+": expected "+typeof(T).Name+"/"+message+" actual "+(seen==null?"admitted":seen.GetType().Name+"/"+seen.Message));
            refusals.Add(new{why,type=seen!.GetType().Name,seen.Message});
        }
        var baseVfs=Vfs(root,output);var vfs=new CountingVfs(baseVfs);
        byte[] ini=File.ReadAllBytes(Path.Combine(root,Inputs,"SYS4REG.INI"));string iniSha=Hash(ini);
        var inputHashes=new Dictionary<int,string>();
        byte[] Read(int slot){var bytes=Dat(root,slot);inputHashes[slot]=Hash(bytes);return bytes;}

        // Pins recomputed from the effective VFS bytes, not from old reports.
        var pins=new[]{(Id:17624,Name:"CALLBACK_LOAD.BIN",Sha:"1ae75a93ef537cb4bfce2e24ff44c53a77f1c45fb88479b2469d0d58d224a49c"),(Id:0,Name:"SYSTEM4.BIN",Sha:"5849e286afea8defe5a8d7612330277433b4636b14f888290e437bde638ba7bf"),
            (Id:17567,Name:"ALLMAP.BIN",Sha:"9d37fa9d901faf528e26d23af640e0db64b2cb334625e5accefc40682f76a636"),(Id:17734,Name:"TOWN.BIN",Sha:"a1e9acb0fdb07b5bc9bd1b1b3fdfed967eb6cf2e1b42f3253cc528fde6412c0e"),
            (Id:17735,Name:"FIELD.BIN",Sha:"0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4"),(Id:17736,Name:"STUDIO.BIN",Sha:"4a26757e7c952dce82f650f4f9b45c32adad1096951a280968482b22fc63cf12")};
        foreach(var pin in pins)
        {
            string actual=Hash(baseVfs.ResolveNumeric(pin.Id).ReadAllBytes());
            Check(baseVfs.GetNumericLogicalId(pin.Id)==pin.Name&&actual==pin.Sha,"effective identity "+pin.Name+" actual "+actual);
        }

        // Command requests.
        const string F=Sys4CanonicalLoadAdmission946.Flag;
        string[] manual={"--canonical-field-development","--canonical-title-development","--canonical-title-restore835-manual"};
        string[] startup={"--canonical-field-development","--canonical-title-development","--canonical-title-restore790-test","--canonical-shared-startup767-test","--canonical-title-restore836-startup-test","--canonical-diagnostic-quiet","--canonical-appends"};
        Check(Sys4CanonicalLoadAdmission946.ReadRequest(manual)==null&&Sys4CanonicalLoadAdmission946.ReadRequest(startup)==null&&
            Sys4CanonicalLoadAdmission946.ReadRequest(startup.Append("--canonical-original-map837").ToArray())==null,"absent flag leaves every existing profile unrequested");
        foreach(int slot in new[]{0,7,10,106,209})
            Check(Sys4CanonicalLoadAdmission946.ReadRequest(manual.Append(F+"="+slot).ToArray())==slot&&Sys4CanonicalLoadAdmission946.ReadRequest(startup.Prepend(F+"="+slot).ToArray())==slot,"slot request "+slot);
        foreach(string bad in new[]{F,F+"=",F+"=-1",F+"=210",F+"=1000",F+"=99999999999",F+"=+5",F+"= 5",F+"=5 ",F+"=05",F+"=5.0",F+"=0x5",F+"=\u0665",F+"837=5",F+"==5"})
            Refuse<ArgumentException>(()=>Sys4CanonicalLoadAdmission946.ReadRequest(manual.Append(bad).ToArray()),"plain decimal","request value "+bad.Replace("\u0665","U+0665"));
        Refuse<ArgumentException>(()=>Sys4CanonicalLoadAdmission946.ReadRequest(manual.Append(F+"=5").Append(F+"=5").ToArray()),"only once","duplicate equal flag");
        Refuse<ArgumentException>(()=>Sys4CanonicalLoadAdmission946.ReadRequest(manual.Append(F+"=5").Append(F+"=6").ToArray()),"only once","duplicate different flag");
        Refuse<ArgumentException>(()=>Sys4CanonicalLoadAdmission946.ReadRequest(manual.Append(F+"=5").Append(F).ToArray()),"only once","valid flag plus malformed flag");
        foreach(string missing in new[]{"--canonical-title-development","--canonical-title-restore835-manual"})
            Refuse<ArgumentException>(()=>Sys4CanonicalLoadAdmission946.ReadRequest(manual.Where(a=>a!=missing).Append(F+"=5").ToArray()),"requires the Title manual startup","missing "+missing);
        foreach(string mixed in new[]{"--canonical-original-map837","--canonical-original-field855","--canonical-original-workshop873","--canonical-original-story888-construction","--canonical-original-story896-continuation","--canonical-original-story897",
            Sys4CanonicalStoryRequest911.Flag,Sys4CanonicalStoryRequest916.Flag,"--user-original-story-presentation899",Sys4CanonicalSecondLoadRequest932.Flag,Sys4CanonicalRepeatedLoadRequest933.Flag,
            Sys4CanonicalSoundPreferenceRequest922.Flag,Sys4CanonicalMessagePreference930.Flag,Sys4CanonicalLoadCostRequest934.Flag,Sys4CanonicalSharedMenuRequest926.Flag,Sys4VmFrameCostProbe902.Flag,"--user-room-presentation700",
            "--canonical-title-restore836-legacy-repro","--canonical-workshop919-effects","--canonical-workshop-save-capture945"})
            foreach(var profile in new[]{manual,startup})
                Refuse<ArgumentException>(()=>Sys4CanonicalLoadAdmission946.ReadRequest(profile.Append(F+"=106").Append(mixed).ToArray()),"cannot share","mixed "+mixed);

        // Genuine saves, one unpinned slot per available mode plus106. The
        // expected mode/day/hash come from the retained907 corpus report.
        using var retained=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/Save907/VerifiedA/corpus/profile-cases904.json")));
        JsonElement Retained(int slot)=>retained.RootElement.EnumerateArray().Single(r=>r.GetProperty("Fixture").GetString()==Path.Combine(Inputs.Replace('/','\\'),"SAVE",Sys4NativeSaveListing.SlotFileName(slot)));
        var admitted=new Dictionary<int,Sys4CanonicalLoadAdmission946>();
        foreach(var (slot,mode) in new[]{(101,2),(103,3),(133,4),(32,6),(106,3),(66,1),(0,1),(61,1)})
        {
            byte[] dat=Read(slot);vfs.Clear();
            var a=Sys4CanonicalLoadAdmission946.Inspect(vfs,slot,dat,ini);admitted[slot]=a;
            var row=Retained(slot);
            Check((mode==1?vfs.TablesOnly965&&!vfs.RegistryOnly:vfs.RegistryOnly)&&vfs.Total>0,"inspection resolves registry metadata only for "+slot);
            Check(a.Slot==slot&&a.Mode==mode&&a.Mode==row.GetProperty("SavedMode").GetInt32()&&a.Day==row.GetProperty("SavedDays").GetInt32()&&a.DatSha==row.GetProperty("DatSha256").GetString()&&a.IniSha==iniSha,"admission facts match the independent retained corpus row "+slot);
            AtLoad(baseVfs,output,slot,(vm,script,at)=>{
                vfs.Clear();
                var boundary=Sys4NativeLoadBoundary737.Prepare(vm,script,at,vfs,dat,ini,Budget,Budget,admittedSlot837:slot,admission946:a);
                Check(boundary.Preparation.SavedMode834==mode&&boundary.Preparation.SavedDays834==a.Day&&boundary.Preparation.Sources.Count==3,"boundary prepares admitted slot "+slot);
                int third=mode==1?unchecked((int)boundary.Preparation.StoryProfile907.Source.Id):pins.Single(p=>p.Name==Sys4CanonicalRestoreModes837.Source855(mode)).Id;
                Check(vfs.Names.FindIndex(n=>n=="SYS4INI.BIN")>vfs.Names.FindLastIndex(n=>n.EndsWith("SPINIT.BIN",StringComparison.Ordinal))&&vfs.Numbers.SequenceEqual(new[]{17624,0,third}),"registry, index, then only the saved closure for "+slot);
                if(mode==1)Check(boundary.Preparation.StoryProfile907.Source.Name==row.GetProperty("Source").GetString()&&boundary.Preparation.StoryProfile907.Source.Hash==row.GetProperty("SourceSha256").GetString()&&
                    boundary.Preparation.StoryProfile907.Source.Secondary==row.GetProperty("SecondaryReloads").GetInt32(),"story source and picture count come from save "+slot);
                Check(boundary.Preparation.Candidate.NativeInitializationInstructions718==0&&!boundary.Preparation.PrefixAttempted,"admission executes no saved instruction");
                if(!Sys4CanonicalLoadCaller736.PinnedSlot(slot))
                {
                    vfs.Clear();
                    Refuse<InvalidOperationException>(()=>Sys4NativeLoadBoundary737.Prepare(vm,script,at,vfs,dat,ini,Budget,Budget,admittedSlot837:slot),"admitted Title Load slot","absent admission keeps pinned-only slot "+slot);
                    Check(vfs.Total==0,"pinned-only refusal precedes every resolution");
                }
            });
            positives.Add(new{slot,a.Mode,a.Day,a.DatSha});
        }
        // Without an admission the existing pinned Town route is unchanged.
        byte[] town5=Read(5);
        AtLoad(baseVfs,output,5,(vm,script,at)=>Check(Sys4NativeLoadBoundary737.Prepare(vm,script,at,vfs,town5,ini,Budget,Budget).Preparation.SavedMode834==3,"absent admission keeps pinned Town05"));

        // Substitution between setup inspection and load.
        byte[] town=Read(103);var townAdmission=admitted[103];
        byte[] changedDat=town.ToArray();changedDat[8]^=1; // Opaque header byte outside every CRC: still a valid save, only its hash changes.
        Check(Sys4CanonicalLoadAdmission946.Inspect(baseVfs,103,changedDat,ini).DatSha!=townAdmission.DatSha,"changed DAT remains structurally admissible, so only the hash can refuse it");
        byte[] changedIni=ini.Append((byte)'\n').ToArray();
        AtLoad(baseVfs,output,103,(vm,script,at)=>{
            void Substitute(byte[] dat,byte[] settings,Sys4CanonicalLoadAdmission946 a,string why)
            {vfs.Clear();Refuse<InvalidOperationException>(()=>Sys4NativeLoadBoundary737.Prepare(vm,script,at,vfs,dat,settings,Budget,Budget,admittedSlot837:103,admission946:a),"differs from its inspected",why);Check(vfs.Total==0,why+" refuses before every resolution");}
            Substitute(changedDat,ini,townAdmission,"DAT changed after setup");
            Substitute(town,changedIni,townAdmission,"INI changed after setup");
            Substitute(town,ini,admitted[106],"admission of another slot");
            Substitute(town,ini,Sys4CanonicalLoadAdmission946.Inspect(baseVfs,104,town,ini),"same bytes inspected for another row");
            vfs.Clear();
            Refuse<InvalidOperationException>(()=>Sys4NativeLoadBoundary737.Prepare(vm,script,at,vfs,Dat(root,106),ini,Budget,Budget,admittedSlot837:106,admission946:admitted[106]),"admitted Title Load slot","admission does not replace the live page/row/stored-slot match");
            Check(vfs.Total==0,"live-slot mismatch refuses before every resolution");
            // One appended byte in the effective TOWN source: same ID/name.
            byte[] altered=baseVfs.ResolveNumeric(17734).ReadAllBytes().Append((byte)0).ToArray();
            string scratch=Path.Combine(output,"altered-town946.tmp");File.WriteAllBytes(scratch,altered);
            try
            {
                var original=baseVfs.ResolveNumeric(17734);
                var replaced=new CountingVfs(baseVfs){Replace=id=>id==17734?new VfsEntry(original.LogicalId,original.SourceKind,scratch,0,altered.Length):null};
                Refuse<NotSupportedException>(()=>Sys4NativeLoadBoundary737.Prepare(vm,script,at,replaced,town,ini,Budget,Budget,admittedSlot837:103,admission946:townAdmission),"effective source closure differs","altered effective TOWN bytes");
                Check(replaced.Numbers.Contains(17734),"altered TOWN source was actually supplied");
            }
            finally{File.Delete(scratch);}
        });

        // Three frames or saved pictures of a Field: refused before index or any frame script.
        int callbackCalls=0;
        void RefuseEarly<T>(int slot,string message,string why)where T:Exception
        {
            byte[] dat=Read(slot);vfs.Clear();
            Refuse<T>(()=>Sys4CanonicalLoadAdmission946.Inspect(vfs,slot,dat,ini),message,why+" inspection");
            Check(vfs.RegistryOnly&&vfs.Total>0,why+" inspection resolved no index/callback/frame source");
            vfs.Clear();
            Refuse<T>(()=>Sys4NativeLoadPreparation733.Prepare(vfs,dat,ini,Arity,Budget,Budget,null,(s,c)=>{callbackCalls++;Sys4CanonicalLoadAdmission946.CheckFrames(s,c);}),message,why+" preparation");
            Check(vfs.RegistryOnly&&vfs.Total>0,why+" preparation resolved no index/callback/frame source");
        }
        RefuseEarly<NotSupportedException>(39,"requires the two-frame SYSTEM4 save layout","registered slot39"); // no scene refusal any more; its saved layout has no proved restore (user decision 2026-12-24)
        RefuseEarly<NotSupportedException>(60,"saved images unproved","saved-image slot60");
        Check(callbackCalls==2,"the refusals come from the frame admission callback");

        // In-memory variants of one parsed Town save. CheckFrames receives the
        // same numeric structure as the real load; the DAT is never rewritten.
        var catalogue=(IReadOnlyVfsResourceCatalog)baseVfs;
        Sys4NativeSaveSlot710 Parse()=>Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(town,Budget));
        void Word(Sys4NativeSaveSlot710 s,int at,int value)
        {
            if(!MemoryMarshal.TryGetArray(s.Container.Payload,out var bytes))throw new InvalidDataException("payload array");
            BitConverter.GetBytes(value).CopyTo(bytes.Array!,bytes.Offset+at);
        }
        void Integer(Sys4NativeSaveSlot710 s,int index,int value)=>Word(s,s.BankOffsets[0]+index*4,value);
        void Script(Sys4NativeSaveSlot710 s,int frame,uint id)
        {var f=s.Frames[frame];s.Frames[frame]=new Sys4NativeSaveSlot710.Frame(f.Parent,id,f.ReturnIndices,f.BlockIndex,f.CodeIndex);}
        const int Day=0x3697;const uint UnregisteredStory=10241; // Pinned story907 identity; ID only.
        Check(Sys4CanonicalLoadAdmission946.CheckFrames(Parse(),catalogue)==(townAdmission.Mode,townAdmission.Day),"unchanged parsed save admitted");
        void Variant(Action<Sys4NativeSaveSlot710> change,string message,string why,bool story=false)
        {
            var s=Parse();change(s);Refuse<NotSupportedException>(()=>Sys4CanonicalLoadAdmission946.CheckFrames(s,catalogue),message,why);
            vfs.Clear();Refuse<NotSupportedException>(()=>Sys4NativeLoadPreparation733.PrepareSlot(vfs,s,ini,Arity,Budget,Budget,null,(slot,names)=>Sys4CanonicalLoadAdmission946.CheckFrames(slot,names)),message,why+" preparation");
            Check(story?vfs.TablesOnly965:vfs.RegistryOnly,why+" resolves no index/callback/frame source");
        }
        {var s=Parse();Script(s,1,UnregisteredStory);Integer(s,0,1);Check(Sys4CanonicalLoadAdmission946.CheckFrames(s,catalogue)==(1,townAdmission.Day),"a scenario of the event table under story mode");}
        Variant(s=>Script(s,1,UnregisteredStory),"does not match its mode","unregistered story source under Town mode");
        Variant(s=>Integer(s,0,1),"does not match its mode","Town source under story mode",true);
        Variant(s=>{Script(s,1,17624);Integer(s,0,1);},"does not match its mode","load callback under story mode",true);
        foreach(int mode in new[]{2,4,6})Variant(s=>Integer(s,0,mode),"does not match its mode","Town source under mode "+mode);
        foreach(int mode in new[]{0,5,7,-1,int.MinValue})Variant(s=>Integer(s,0,mode),"mode is not admitted","unknown mode "+mode);
        foreach(int day in new[]{-1,int.MinValue})Variant(s=>Integer(s,Day,day),"day is negative","day "+day);
        foreach(int day in new[]{0,30,31,33,int.MaxValue}){var s=Parse();Integer(s,Day,day);Check(Sys4CanonicalLoadAdmission946.CheckFrames(s,catalogue)==(3,day),"boundary day "+day);}
        Variant(s=>s.BankCounts[0]=Day,"mode/day words are missing","integer bank ends before the day word");
        {var s=Parse();s.BankCounts[0]=Day+1;Check(Sys4CanonicalLoadAdmission946.CheckFrames(s,catalogue).Day==townAdmission.Day,"day word is the last saved integer");}
        Variant(s=>Script(s,0,17734),"two-frame SYSTEM4","root other than SYSTEM4");
        var cutoff=typeof(Sys4NativeSaveSlot710).GetField("Cutoff",BindingFlags.Instance|BindingFlags.NonPublic)!;
        foreach(int value in new[]{0,2})
        {var s=Parse();cutoff.SetValue(s,value);Refuse<NotSupportedException>(()=>Sys4CanonicalLoadAdmission946.CheckFrames(s,catalogue),"two-frame SYSTEM4","cutoff "+value);}
        // The reload counts are computed from the payload when it is parsed.
        foreach(var (at,kind) in new[]{(0x34,"primary"),(0x4e4,"secondary")})
        {
            var s=Parse();Word(s,at,0);Word(s,kind=="primary"?at+4:at+8,1);
            var reload=Sys4NativeSaveSlot710.Read(s.Container);
            Check(reload.Resources764.PrimaryReloadCount+reload.Resources764.SecondaryReloadCount==1,"one "+kind+" reload in the variant");
            Refuse<NotSupportedException>(()=>Sys4CanonicalLoadAdmission946.CheckFrames(reload,catalogue),"saved images unproved","one "+kind+" image reload");
            // 965: a story restores its secondary pictures; a primary reload has no owner in any mode.
            Script(reload,1,UnregisteredStory);Integer(reload,0,1);
            if(kind=="secondary")Check(Sys4CanonicalLoadAdmission946.CheckFrames(reload,catalogue)==(1,townAdmission.Day),"one secondary image reload in a story");
            else Refuse<NotSupportedException>(()=>Sys4CanonicalLoadAdmission946.CheckFrames(reload,catalogue),"saved images unproved","one primary image reload in a story");
        }

        // Damaged or foreign files.
        void Damaged(Func<byte[]> make,string message,string why)
        {byte[] dat=make();vfs.Clear();Refuse<InvalidDataException>(()=>Sys4CanonicalLoadAdmission946.Inspect(vfs,103,dat,ini),message,why);Check(vfs.Total==0,why+" refuses before the registry");}
        Damaged(()=>{var d=town.ToArray();d[0x138+(d.Length-0x138)/2]^=1;return d;},"CRC mismatch","flipped body byte");
        Damaged(()=>{var d=town.ToArray();d[0x11c]^=1;return d;},"Unreviewed native save version","major version other than 3");
        Damaged(()=>{var d=town.ToArray();d[0x120]=21;return d;},"Unreviewed native save version","minor version other than 20");
        Damaged(()=>town.Take(town.Length/2).ToArray(),"extent is invalid","truncated file");
        Damaged(()=>new byte[]{1,2,3},"complete S4SD header","short file");
        foreach(int slot in new[]{-1,210,int.MinValue,int.MaxValue})
            Refuse<ArgumentOutOfRangeException>(()=>Sys4CanonicalLoadAdmission946.Inspect(vfs,slot,town,ini),"slot","inspection slot "+slot);

        foreach(var (slot,sha) in inputHashes)Check(Hash(Dat(root,slot))==sha,"input DAT unchanged "+slot);
        Check(Hash(File.ReadAllBytes(Path.Combine(root,Inputs,"SYS4REG.INI")))==iniSha,"input INI unchanged");
        File.WriteAllText(Path.Combine(output,"admission946.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,positives,refusals,
            scope="Property admission at the real load boundary with a synthetic caller, effective sources and genuine immutable saves. No callback, frame, Unity, native or gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS admission946: {checks} checks; {positives.Count} genuine admissions, {refusals.Count} exact refusals.");
    }

    // Same synthetic boundary caller as NativeLoadBoundary737Tests, positioned
    // on the page/row of the requested slot. Dispatch of1A1 is prevented.
    private static void AtLoad(IReadOnlyVfs vfs,string output,int slot,Action<Sys4Vm,Sys4Script,Sys4Instruction> action)
    {
        var original=Sys4ScriptParser.Parse(vfs.ResolveNumeric(17529).ReadAllBytes());
        if(!original.TryGetInstruction(0x2d28,out var at))throw new InvalidDataException("load instruction");
        var script=new Sys4Script(original.Header,new[]{new Sys4Instruction(0x2d10,0x1a9,"store-current-data-string",new[]{new Sys4Argument(5,2)}),
            new Sys4Instruction(0x2d1c,0x1a2,"store-current-data-int",new[]{new Sys4Argument(3,0x4f1)}),at},original.InstructionDataEnd);
        var vm=new Sys4Vm();vm.AudioState.AttachNativeBgmBackend(new NativeLoadBoundary737Tests.Backend(),vm.TransitionState,()=>0xfffffff0);
        vm.AudioState.PlayBgm(36,1);vm.AudioState.StartBgmFade(4321,99,false);
        var protocol=new Sys4NativeSoundBankProtocol((_,_)=>{},(_,_)=>{},(_,_)=>1);
        vm.AudioState.AttachNativeSoundSettings(new Sys4NativeSoundSettings(protocol,new NativeLoadBoundary737Tests.Pcm(protocol),new Sys4NativeSeManager(),vm.VoiceTextPlaybackState,()=>0,()=>0,2,null,()=>vm.AudioState.NativeBgm));
        vm.Start(script);
        var scratch=Path.Combine(output,"Synthetic946");Directory.CreateDirectory(scratch);
        var bmp=new byte[58];bmp[0]=0x42;bmp[1]=0x4d;bmp[10]=54;bmp[14]=40;bmp[18]=1;bmp[22]=1;bmp[26]=1;bmp[28]=24; // synthetic one-pixel BMP
        File.WriteAllBytes(Path.Combine(scratch,"SAVE00.STH"),bmp);
        var surfaces=new Sys4NativeSurfaceGeometryRegistry(new Sys4NativeGraphicsWaitState());surfaces.InitializeFreshNativeOwnership();surfaces.InitializeFreshNativeDescriptors();
        var thumb=new Sys4NativeSaveThumbnail735(scratch,1,surfaces,new NativeLoadBoundary737Tests.Loader(surfaces));thumb.Prepare((_,_)=>{});
        using(var file=thumb.Open(0)!)if(thumb.Load(file,0)!=0)throw new InvalidDataException("synthetic thumbnail");
        vm.AttachNativeSaveThumbnail735(thumb);
        vm.AttachNativeSaveListing(new Sys4NativeSaveMetadataListing734(scratch,Sys4NativeGameAdmission711.FromIndex(vfs.Resolve("SYS4INI.BIN").ReadAllBytes())));
        vm.SetGlobalInteger(0xfd40f,1);vm.SetGlobalInteger(0x4f1,Sys4CanonicalLoadCaller736.Page873(slot));vm.SetLocalInteger(0x13b,slot);vm.SetGlobalString(2,"synthetic946");
        bool reached=false;
        vm.ManagedInstruction+=(owner,instruction)=>{if(instruction.Opcode!=0x1a1)return;reached=true;action(vm,owner,instruction);throw new NativeLoadBoundary737Tests.Halt();};
        try{vm.StepFrame();}catch(NativeLoadBoundary737Tests.Halt){}
        if(!reached)throw new InvalidDataException("Load boundary was not reached.");
    }

    internal sealed record Decision(string Fixture,int Slot,string Result,int? Mode,int? Day,bool RegistryOnly,string? Refusal);
    // One property decision per corpus file. Used by corpus904 and the batch.
    internal static Decision Decide(CountingVfs vfs,string fixture,byte[] dat,byte[] ini)
    {
        int slot=int.Parse(Regex.Match(Path.GetFileName(fixture),@"^SAVE(\d+)\.DAT$",RegexOptions.IgnoreCase).Groups[1].Value);
        vfs.Clear();
        try
        {
            var a=Sys4CanonicalLoadAdmission946.Inspect(vfs,slot,dat,ini);
            return new(fixture,slot,"admitted",a.Mode,a.Day,vfs.RegistryOnly,null);
        }
        catch(Exception e) when(e is InvalidDataException or InvalidOperationException or ArgumentException or NotSupportedException)
        {
            string result=e is Sys4CanonicalRegisteredSources.AdmissionFailure?"registered":e.Message.Contains("refuses story saves")?"story":e.Message.Contains("saved images unproved")?"saved-images":"other";
            return new(fixture,slot,result,null,null,vfs.RegistryOnly,e.GetType().Name+": "+e.Message);
        }
    }
}
