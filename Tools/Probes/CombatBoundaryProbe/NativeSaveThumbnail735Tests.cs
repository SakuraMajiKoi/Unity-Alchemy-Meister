using System.Buffers.Binary;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class NativeSaveThumbnail735Tests
{
    private sealed class Lease(int id):Sys4NativeResolvedImage(id);
    private sealed class Loader(Sys4NativeSurfaceGeometryRegistry registry):ISys4PreparedNativeSurfaceLoader
    {
        internal readonly Dictionary<int,(int W,int H)> Headers=new();
        internal readonly List<string> Calls=new();internal bool Fail;
        public bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry r)=>ReferenceEquals(r,registry);
        public Sys4NativeResolvedImage Resolve(int id){Calls.Add("resolve");return new Lease(id);}
        public Sys4NativeCreatedSurface Construct(int slot,bool divided){Calls.Add("construct");return new Sys4NativeCreatedSurface(()=>Calls.Add("retire"));}
        public bool Initialize(Sys4NativeCreatedSurface source,Sys4NativeResolvedImage image,uint key,bool divided)
        {Calls.Add("initialize");if(Fail)return false;var h=Headers[image.SourceId];source.Geometry.InitializeCreated(h.W,h.H,0);return true;}
        public void Bind(int slot,Sys4NativeCreatedSurface source)=>Calls.Add("bind");
        public void Release(Sys4NativeResolvedImage image)=>Calls.Add("release");
    }
    internal static void Run(string root,string output)
    {
        int checks=0,slots=0;var facts=new List<object>();
        void Check(bool yes,string why){checks++;if(!yes)throw new InvalidDataException("Thumbnail735: "+why);}
        void Refuse(Action a,string why){try{a();}catch(Exception e)when(e is NotSupportedException or InvalidOperationException or ArgumentException){checks++;return;}throw new InvalidDataException("Expected refusal: "+why);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        byte[] bytes=vfs.ResolveNumeric(Sys4CanonicalSaveListingGuard.Save).ReadAllBytes();
        Check(bytes.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched/patch/SAVE.BIN"))),"effective/Readable SAVE pinned");
        var parsed=Sys4ScriptParser.Parse(bytes);Check(parsed.TryGetInstruction(0x6c5c,out var actual)&&actual.Opcode==0x1af&&actual.ArgumentCount==3,"authentic1AFsite");
        var op=new Sys4Instruction(60,0x1af,"thumbnail",actual.Arguments.ToArray());
        var script=new Sys4Script(parsed.Header,new[]{op,new Sys4Instruction(88,2,"return",Array.Empty<Sys4Argument>())},92);
        var manager=new Sys4NativeGraphicsWaitState();var sources=new Sys4NativeSurfaceGeometryRegistry(manager);sources.InitializeFreshNativeOwnership();sources.InitializeFreshNativeDescriptors();
        var loader=new Loader(sources);
        Sys4NativeSaveThumbnail735 Owner(string path)
        {var o=new Sys4NativeSaveThumbnail735(path,1,sources,loader);o.Prepare((id,h)=>loader.Headers[id]=(h.Width,h.Height));return o;}
        int Execute(Sys4NativeSaveThumbnail735 owner,int slot,int destination,Sys4Script? selected=null)
        {
            var vm=new Sys4Vm();vm.AttachNativeSaveThumbnail735(owner);
            void Set(Sys4Argument a,int value){if(a.Type==9)vm.SetLocalInteger(a.RawValue,value);else if(a.Type==3)vm.SetGlobalInteger(a.RawValue,value);else throw new InvalidDataException("Unexpected operand class");}
            Set(actual.Argument(1),slot);Set(actual.Argument(2),destination);
            var trace=vm.Run(selected??script);Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.EntryControlState.Progress==7,"VMdispatch/progress");
            bool known=actual.Argument(0).Type==9?vm.TryGetLocalInteger(actual.Argument(0).RawValue,out int status):vm.TryGetGlobalInteger(actual.Argument(0).RawValue,out status);
            Check(known,"status defined");return status;
        }
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        {
            string directory=Path.Combine(root,corpus,"SAVE");var owner=Owner(directory);long initial=owner.HeaderBytesRead;
            foreach(string path in Directory.EnumerateFiles(directory).Where(p=>Path.GetExtension(p).Equals(".STH",StringComparison.OrdinalIgnoreCase)).OrderBy(p=>p,StringComparer.Ordinal))
            {
                int slot=int.Parse(Path.GetFileNameWithoutExtension(path).AsSpan(4));
                using(var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.None,1)){var h=owner.ReadHeader(f);facts.Add(new{path=Path.GetRelativePath(root,path),h.Width,h.Height,headerSha256=h.Sha256,length=f.Length});}
                Check(Execute(owner,slot,5)==0,"original header black source installed");
                Check(sources.TryReadMetrics(5,out int w,out int h2)&&w>0&&h2>0,"canonical geometry published");
                Check(sources.TryReadResourceIdentity(5,out int id)&&id==-1,"handle load preserves descriptor718");
                Check(sources.TryReadColorKey71C(5,out uint key)&&key==0,"handle load preserves descriptor71C");
                Check(sources.TryReadCreatedFlag728(5,out int flag)&&flag==0,"handle load preserves descriptor728");slots++;
            }
            Check(owner.HeaderBytesRead-initial==owner.Loads*108L,"only54bytes per direct metadata/runtime read,never pixel body");
        }
        string scratch=Path.Combine(output,"Scratch");Directory.CreateDirectory(scratch);
        var header=new byte[54];BinaryPrimitives.WriteUInt16LittleEndian(header,0x4d42);
        void I(int at,int n)=>BinaryPrimitives.WriteInt32LittleEndian(header.AsSpan(at,4),n);
        void U(int at,ushort n)=>BinaryPrimitives.WriteUInt16LittleEndian(header.AsSpan(at,2),n);
        I(2,44);I(10,54);I(14,40);I(18,1);I(22,1);U(26,1);U(28,24);
        string target=Path.Combine(scratch,"SAVE00.STH");
        void Write(){using var f=new FileStream(target,FileMode.Create,FileAccess.Write);f.Write(header);f.SetLength(58);}
        Write();var test=Owner(scratch);loader.Calls.Clear();
        var old=sources.CaptureForSetup(7,1,1,new Sys4NativeSourceRectangle(0,0,1,1));int oldRetired=0,movieRetired=0;
        sources.CaptureReleaseFactsForSetup(7,876,1,()=>movieRetired++,()=>{oldRetired++;loader.Calls.Add("old-retire");});
        Check(Execute(test,0,7)==0,"replacement ignores release lock as native47B700");
        Check(oldRetired==1&&movieRetired==0&&!sources.IsCurrent(7,old),"old source retired, separate movie retained");
        Check(string.Join(",",loader.Calls)=="old-retire,resolve,construct,initialize,bind,release","native lifecycle order");
        Check(sources.TryReadResourceIdentity(7,out int rid)&&rid==876,"existing descriptor identity preserved");
        loader.Fail=true;Check(Execute(test,0,7)==2,"backend initialization failure status2");
        Check(sources.TryReadTextSource(7,out var failed)&&failed!=null&&!failed.MetricsKnown,"failed initialization retains published constructor owner");loader.Fail=false;
        //Missing/share0 open must never evaluate invalid destination operand.
        var badArgs=actual.Arguments.ToArray();badArgs[2]=new Sys4Argument(0,0xffffffff);
        var bad=new Sys4Script(parsed.Header,new[]{new Sys4Instruction(60,0x1af,"missing",badArgs),new Sys4Instruction(88,2,"return",Array.Empty<Sys4Argument>())},92);
        int calls=loader.Calls.Count;Check(Execute(test,99,7,bad)==1&&loader.Calls.Count==calls,"missing open bypasses destination andresource work");
        using(var held=new FileStream(target,FileMode.Open,FileAccess.Read,FileShare.None))Check(Execute(test,0,7,bad)==1,"share0 open failure");
        Check(Execute(test,0,7)==0,"recovery from failed init");loader.Calls.Clear();
        header[0]=0;Write();Refuse(()=>Execute(test,0,7),"unsupported header refused,not native success/failure invented");
        Check(string.Join(",",loader.Calls)=="retire"&&sources.TryReadMetrics(7,out int emptyW,out _)&&emptyW==0,"oldowner retired before parse failure, no replacement published");
        Refuse(()=>new Sys4NativeSaveThumbnail735(scratch,0,sources,loader),"legacy mode not guessed");
        Refuse(()=>new Sys4NativeSaveThumbnail735(scratch,1,new Sys4NativeSurfaceGeometryRegistry(manager),loader),"foreign owner");
        Check(Sys4CanonicalSaveListingGuard.Forbidden(actual),"default guard remains unchanged");
        var defaultVm=new Sys4Vm();Check(defaultVm.Run(script).StopReason!=Sys4VmStopReason.Completed,"default VM lacks development capability");
        File.WriteAllText(Path.Combine(output,"thumbnail735.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,slots,facts,scope="Header-only original STH corpus and actual VM1AFoperands; synthetic lifecycle/status/ownership. No original pixel reads/decode, Unity presentation, load/adoption/gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS thumbnail735: {checks} checks/{slots} headers; lifecycle and actual VM dispatch.");
    }
}
