using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class CanonicalAdmission569Tests
{
    private sealed class Counted : IReadOnlyVfs,IReadOnlyVfsResourceCatalog
    {
        private readonly IReadOnlyVfs inner;private readonly IReadOnlyVfsResourceCatalog catalogue;
        internal int Assets;internal int SyntheticAlias=-1;internal string Alias="";internal bool ForbidAssetLookup;
        internal Counted(IReadOnlyVfs inner){this.inner=inner;catalogue=(IReadOnlyVfsResourceCatalog)inner;}
        public VfsEntry ResolveNumeric(int id){Assets++;if(ForbidAssetLookup)throw new Exception("Admission fixture forbids inner asset access");return inner.ResolveNumeric(id);}
        public VfsEntry Resolve(string id){Assets++;if(ForbidAssetLookup)throw new Exception("Admission fixture forbids inner asset access");return inner.Resolve(id);}
        public bool TryResolve(string id,out VfsEntry entry){Assets++;if(ForbidAssetLookup)throw new Exception("Admission fixture forbids inner asset access");return inner.TryResolve(id,out entry);}
        public byte[] ReadAllBytes(string id)=>Resolve(id).ReadAllBytes();
        public string GetNumericLogicalId(int id)=>id==SyntheticAlias?Alias:catalogue.GetNumericLogicalId(id);
        public bool HasActiveAppendLayers=>catalogue.HasActiveAppendLayers;
    }
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool yes,string name){checks++;if(!yes)throw new InvalidOperationException("Admission569: "+name);}
        var original=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var counted=new Counted(original);var admission=Sys4CanonicalRegisteredSources.Read(counted);var guarded=admission.Guard(counted);
        File.WriteAllText(Path.Combine(output,"metadata-observed569.json"),JsonSerializer.Serialize(new{status="OBSERVED_METADATA_ONLY",sourceCount=admission.Sources.Count,registered=admission.RegisteredCount,aliases=admission.AliasCount,metadata=admission.Sources.Select(s=>new{s.LogicalId,s.Sha256,s.Length})},new JsonSerializerOptions{WriteIndented=true}));
        Check(admission.Sources.Any(s=>s.LogicalId=="SPINIT.BIN")&&admission.RegisteredCount>=46&&admission.RegisteredCount<=52&&admission.AliasCount==46,"mandatory Base registry and independent568source bounds; optional Append presence not assumed");
        var readable=File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/SPINIT.BIN"));
        Check(admission.Sources.Single(s=>s.LogicalId=="SPINIT.BIN").Sha256==Convert.ToHexString(SHA256.HashData(readable)).ToLowerInvariant(),"effective Base identity equals immutable Readable");
        // EushullyRoomCollection: SPINIT first category/slot authors this opaque ID.
        const int firstRegistered=0x432e;
        counted.Assets=0;counted.ForbidAssetLookup=true;
        void Refuses(Action access,string name)
        {
            var refused=false;try{access();}catch(Sys4CanonicalRegisteredSources.AdmissionFailure){refused=true;}
            Check(refused&&counted.Assets==0,name+" before any asset lookup");
        }
        Check(!admission.CanPrepareCold(firstRegistered)&&admission.DeferredColdResources.Contains(firstRegistered),"cold unavailability recorded without skipping VM execution");
        Refuses(()=>guarded.ResolveNumeric(firstRegistered).ReadAllBytes(),"registered numeric payload");
        var alias=original.GetNumericLogicalId(firstRegistered);
        Refuses(()=>guarded.Resolve(alias.ToLowerInvariant()).ReadAllBytes(),"case-insensitive logical alias");
        Refuses(()=>guarded.TryResolve(alias,out _),"TryResolve cannot turn admission failure into unavailable");
        Refuses(()=>guarded.ReadAllBytes(alias),"logical byte read");
        foreach(var spelling in new[]{alias+".",alias+" ",alias+"::$DATA","./"+alias})
            Refuses(()=>guarded.Resolve(spelling),"noncanonical Windows/path spelling under fake IO prohibition");
        counted.SyntheticAlias=1_000_000;counted.Alias=alias;
        Refuses(()=>guarded.ResolveNumeric(counted.SyntheticAlias),"synthetic second ordinal sharing protected logical alias");
        Refuses(()=>guarded.Resolve("$3$OWNED-NOT-OPENED.BIN"),"unsupported Append logical namespace");
        Refuses(()=>guarded.ResolveNumeric(unchecked((int)0x0300017bu)),"known unsupported namespaced registered candidate");
        var missing=false;try{guarded.ResolveNumeric(-1);}catch(FileNotFoundException){missing=true;}
        Check(missing,"unregistered negative missing ID retains FileNotFound behavior");
        counted.ForbidAssetLookup=false;
        var inputs=Sys4CanonicalBootstrapInputs.Read(guarded,true,true);var core=CanonicalRegistry568Audit.PrepareMetadataCore(inputs.System4);
        var scripts=new Dictionary<int,Sys4ResolvedScript>();var unparsable=new SortedSet<int>();var tables=new SortedSet<int>();
        Sys4CanonicalScriptClosure.Prepare(core.Vm,guarded,inputs.System4,scripts,unparsable,tables,Sys4NativeConstructorRandom.Prepare(1000),_=>null,new Sys4CanonicalScriptClosure.Options {
            PrepareScriptSlots=true,PrepareBackground=true,FollowInit2=true,PrepareSharedCanvas=true,PrepareOpening=true,FollowOp=true,FollowTitle=true,PrepareTitleImages=true,
            OpResource=inputs.OpScriptResource,InitResource=inputs.InitResource,TitleResource=inputs.TitleResource,ScriptAdmission=admission.DemandNumeric,ColdScriptAllowed=admission.CanPrepareCold});
        Check(scripts.ContainsKey(Sys4CanonicalMapImages.Btl)&&scripts.ContainsKey(Sys4CanonicalColdResources.GameStartResource),"guarded cold closure retains required battle/start roots");
        Check(scripts.Keys.All(admission.CanPrepareCold),"no known registered scene payload admitted into cold closure");
        var before=counted.Assets;var runtimeRefused=false;
        try{core.Vm.ExternalScriptResolver!(firstRegistered);}catch(Sys4CanonicalRegisteredSources.AdmissionFailure){runtimeRefused=true;}
        Check(runtimeRefused&&counted.Assets==before,"runtime entry refuses registered source before IO");
        scripts[firstRegistered]=new Sys4ResolvedScript(firstRegistered,"OWNED-SYNTHETIC-CACHE.BIN",new Sys4Script(inputs.System4.Header,Array.Empty<Sys4Instruction>(),Sys4Header.Size));
        runtimeRefused=false;try{core.Vm.ExternalScriptResolver!(firstRegistered);}catch(Sys4CanonicalRegisteredSources.AdmissionFailure){runtimeRefused=true;}
        Check(runtimeRefused&&counted.Assets==before,"synthetic preexisting cache cannot bypass runtime admission");scripts.Remove(firstRegistered);
        Check(core.Vm.FrameCount==0,"metadata closure audit executes no gameplay frame");
        var mods=Path.Combine(output,"mod-fixture");Directory.CreateDirectory(mods);File.WriteAllBytes(Path.Combine(mods,"SYSTEM4.BIN"),new byte[]{9,7,5,3});
        var withMod=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),mods,Path.Combine(output,"empty-remaster"));
        var modAdmission=Sys4CanonicalRegisteredSources.Read(withMod);var modGuard=modAdmission.Guard(withMod);
        Check(modGuard.ReadAllBytes("SYSTEM4.BIN").SequenceEqual(new byte[]{9,7,5,3}),"unregistered source keeps original Mod precedence");
        File.WriteAllText(Path.Combine(output,"canonical-admission569.json"),JsonSerializer.Serialize(new{status="PASS",checks,registered=admission.RegisteredCount,aliases=admission.AliasCount,closure=scripts.Count,unparsable=unparsable.ToArray(),deferred=admission.DeferredColdResources.ToArray(),metadata=admission.Sources.Select(s=>new{s.LogicalId,s.SourcePath,s.Sha256,s.Length}),scope="Current user-data opaque registry/cold closure, numeric/named/second-ordinal aliases reject before VFS, explicit deferred cold preparation and runtime/cache refusal; Mod precedence preserved. CPU-only recorded1000fixture core, no StepFrame/font/CG/voice/scene payload. Append access explicitly unsupported; full native/production/quarantine acceptance remains open."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} source admission checks; closure={scripts.Count} deferred={admission.DeferredColdResources.Count}");
    }
}
