using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class CanonicalRegistry568Audit
{
    private sealed class MetadataRange : ISys4NativeRangeRenderHost,ISys4NativeConfiguredViewOwner,ISys4NativeRawRecordOwner
    {
        public Sys4NativeConfiguredViewState ConfiguredViewState{get;}
        public Sys4NativeRecordRegistry NativeRecordRegistry{get;}
        internal MetadataRange(Sys4NativeConfiguredViewState state,Sys4NativeRecordRegistry registry){ConfiguredViewState=state;NativeRecordRegistry=registry;}
        public int SelectedTargetB548=>0;public int OuterCompositeB61C=>1;public int DeviceMode48C=>0;public int OverlayB634=>0;
        public int PhysicalBeginScene()=>throw new Exception("Metadata walk cannot render");
        public int PhysicalEndScene()=>throw new Exception("Metadata walk cannot render");
        public void SelectTarget(int id)=>throw new Exception("Metadata walk cannot select target");
        public void SaveAndResetOuterMatrix()=>throw new Exception("Metadata walk cannot render");
        public void RestoreOuterMatrix()=>throw new Exception("Metadata walk cannot render");
        public void UpdateConfiguredView()=>throw new Exception("Metadata walk cannot run a view pass");
        public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState state)=>throw new Exception("Metadata walk cannot run a frame");
        public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState state)=>throw new Exception("Metadata walk cannot draw");
        public void DrawOverlay()=>throw new Exception("Metadata walk cannot draw");
        public void PublishTarget38()=>throw new Exception("Metadata walk cannot publish");
        public void PresentBackbuffer()=>throw new Exception("Metadata walk cannot present");
        public void ClearQueuedWork()=>throw new Exception("Metadata walk cannot run a frame");
    }
    private sealed class MetadataBgm : ISys4NativeBgmFadeBackend
    {
        public int ReadStoredBaseVolume()=>0;public bool IsPlaying()=>false;
        public void SetBaseAndPhysicalVolume(int value)=>throw new Exception("Metadata walk cannot mutate audio");
        public void StoreBaseVolume(int value)=>throw new Exception("Metadata walk cannot mutate audio");
        public void ApplyPhysicalVolume(int value)=>throw new Exception("Metadata walk cannot mutate audio");
        public void Start(int id,int mode)=>throw new Exception("Metadata walk cannot start audio");public void Stop()=>throw new Exception("Metadata walk cannot stop audio");
    }
    private sealed class Admission : NotSupportedException
    {
        internal int Resource {get;}
        internal Admission(int resource):base("Opaque registered scene resource excluded before VFS."){Resource=resource;}
    }
    private sealed class GuardedVfs : IReadOnlyVfs
    {
        private readonly IReadOnlyVfs inner;private readonly HashSet<int> registered;
        internal readonly List<int> Refused=new();internal int NumericResolutions;
        internal GuardedVfs(IReadOnlyVfs inner,HashSet<int> registered){this.inner=inner;this.registered=registered;}
        public VfsEntry ResolveNumeric(int id)
        {
            if(registered.Contains(id)){Refused.Add(id);throw new Admission(id);}
            NumericResolutions++;return inner.ResolveNumeric(id);
        }
        public VfsEntry Resolve(string id)=>inner.Resolve(id);
        public bool TryResolve(string id,out VfsEntry entry)=>inner.TryResolve(id,out entry);
        public byte[] ReadAllBytes(string id)=>inner.ReadAllBytes(id);
    }
    private sealed record Metadata(string Role,string Path,string Sha256,int Bytes,int Instructions,Dictionary<string,int> Opcodes,bool StraightLiteralInitializer,int Populated,int DistinctIds);
    internal static Sys4CanonicalSessionCore PrepareMetadataCore(Sys4Script system4)
    {
        var core=Sys4CanonicalSessionCore.Create(system4,"SYSTEM4.BIN",true,true,(_,_,state,registry)=>new MetadataRange(state,registry));
        var record=WorkspaceHostClockJournal.Record(0,0,()=>1000,_=>throw new Exception("Metadata walk cannot sleep"));
        core.AttachPresentation(record.Clock.Bind(()=>0),(ISys4NativeFlaggedInputHost)record.Clock.BindInput(()=>0,new Sys4NativeDeviceInput(false,false)),record.Clock.BindBgm(()=>0,new MetadataBgm()));
        return core;
    }
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);
        string Sha(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var entry=vfs.Resolve("SPINIT.BIN");var actual=entry.ReadAllBytes();
        var readablePath=Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/SPINIT.BIN");var readable=File.ReadAllBytes(readablePath);
        var manifestPath=Path.Combine(root,"Doc/Readable_BIN_Files/_bin_conversion_manifest.json");
        using var manifest=JsonDocument.Parse(File.ReadAllBytes(manifestPath));
        var conversion=manifest.RootElement.GetProperty("files").EnumerateArray().Single(x=>x.GetProperty("source").GetString()=="ALF_ORIGINAL/DATA1/SPINIT.BIN");
        var readableMatchesConversion=Sha(readable)==conversion.GetProperty("source_sha256").GetString();
        var currentMatchesReadable=Sha(actual)==Sha(readable);
        var rows=new List<Metadata>();var potential=new HashSet<int>();var allLiteral=true;
        void Inspect(string role,string source,byte[] bytes,bool project)
        {
            var script=Sys4ScriptParser.Parse(bytes);var ins=script.Instructions;
            var literal=ins.Count>0&&ins[^1].Opcode==2&&ins[^1].ArgumentCount==0&&ins.Take(ins.Count-1).All(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0);
            var count=0;var ids=new HashSet<int>();
            if(literal)
            {
                // Projection of a proved straight literal metadata initializer,
                // not VM stepping, native gameplay or a resource availability test.
                var metadataVm=new Sys4Vm();
                foreach(var i in ins.Take(ins.Count-1))metadataVm.SetGlobalInteger(i.Argument(0).RawValue,unchecked((int)i.Argument(1).RawValue));
                var catalog=ReplaySceneCatalog.Read(metadataVm,_=>true);count=catalog.PopulatedEntries.Count;
                ids=catalog.PopulatedEntries.Select(x=>x.SceneId).ToHashSet();if(project)potential.UnionWith(ids);
            }
            allLiteral&=literal;
            rows.Add(new Metadata(role,source,Sha(bytes),bytes.Length,ins.Count,ins.GroupBy(i=>i.Opcode).ToDictionary(g=>g.Key.ToString("X"),g=>g.Count()),literal,count,ids.Count));
        }
        Inspect("effective Base initializer",entry.SourcePath,actual,true);
        Inspect("immutable Readable Base",readablePath,readable,false);
        foreach(var bank in new[]{1,2,3})
        {
            var path=Path.Combine(root,$"Doc/Readable_BIN_Files/ALF_ORIGINAL/APPEND0{bank}/${bank}$SPINIT.BIN");
            Inspect("non-effective Readable Append metadata candidate"+bank,path,File.ReadAllBytes(path),true);
        }
        File.WriteAllText(Path.Combine(output,"registry-metadata568.json"),JsonSerializer.Serialize(new{status=allLiteral&&currentMatchesReadable&&readableMatchesConversion?"PASS_SCOPED_METADATA":"PARTIAL_METADATA_PROFILE",currentMatchesReadable,readableMatchesConversion,rows,potentialRawRegisteredIds=potential.OrderBy(x=>x).ToArray(),scope="Metadata phase checkpoint before closure. Base is current effective data; Readable Append candidates are conservative raw-ID union, not runtime bank/context equivalence or protected scene payload."},new JsonSerializerOptions{WriteIndented=true}));
        var closure=new Dictionary<int,Sys4ResolvedScript>();var unparsable=new SortedSet<int>();var tables=new SortedSet<int>();
        var guarded=new GuardedVfs(vfs,potential);string? stopped=null;var closureAttempted=false;
        if(allLiteral&&currentMatchesReadable&&readableMatchesConversion)
        {
            closureAttempted=true;
            try
            {
                var inputs=Sys4CanonicalBootstrapInputs.Read(guarded,true,true);
                var core=PrepareMetadataCore(inputs.System4);
                var vm=core.Vm;
                Sys4CanonicalScriptClosure.Prepare(vm,guarded,inputs.System4,closure,unparsable,tables,Sys4NativeConstructorRandom.Prepare(1000),_=>null,new Sys4CanonicalScriptClosure.Options{
                    PrepareScriptSlots=true,PrepareBackground=true,FollowInit2=true,PrepareSharedCanvas=true,PrepareOpening=true,FollowOp=true,FollowTitle=true,PrepareTitleImages=true,
                    OpResource=inputs.OpScriptResource,InitResource=inputs.InitResource,TitleResource=inputs.TitleResource});
            }
            catch(Admission blocked){stopped="opaque registered resource refused before resolution: "+blocked.Resource;}
        }
        var status=allLiteral&&currentMatchesReadable&&readableMatchesConversion&&closureAttempted&&stopped==null?"PASS_SCOPED_METADATA_CLOSURE_AUDIT":"PARTIAL_METADATA_PROFILE";
        File.WriteAllText(Path.Combine(output,"canonical-registry568-audit.json"),JsonSerializer.Serialize(new{status,currentMatchesReadable,readableMatchesConversion,conversionManifestSha256=Sha(File.ReadAllBytes(manifestPath)),rows,potentialRawRegisteredIds=potential.Count,closureAttempted,closureCount=closure.Count,closureResources=closure.Keys.OrderBy(x=>x).ToArray(),unparsable=unparsable.ToArray(),registeredClosureOverlap=closure.Keys.Count(potential.Contains),refused=guarded.Refused,guarded.NumericResolutions,stopped,scope="Opaque SPINIT registry metadata only; strict straight-literal projection with Readable/conversion identities. Append candidates are not current effective state; union is conservative, typed-bank/context equivalence unproved. Guarded CPU-only closure walk uses explicit constructor1000fixture, no StepFrame/clock/device/font/CG/voice/protected scene payload or native/production acceptance. OpenMaid scene launcher source inspected as secondary only; no relevant SPINIT contract adopted."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"{status}: literal={allLiteral} potential={potential.Count} closure={closure.Count} refused={guarded.Refused.Count}");
    }
}
