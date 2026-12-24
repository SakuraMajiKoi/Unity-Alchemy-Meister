#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class CanonicalGuardLifetime567Tests
{
    private sealed class Vfs : IReadOnlyVfs
    {
        internal int Resolves;private readonly VfsEntry allowed;
        internal Vfs(string path)=>allowed=new VfsEntry("OWNED-FIXTURE.BIN",VfsSourceKind.Mod,path,0,4);
        public VfsEntry ResolveNumeric(int id){Resolves++;if(id!=1001)throw new IOException("Owned fixture resource absent");return allowed;}
        public VfsEntry Resolve(string id)=>throw new Exception("Unexpected name resolution");
        public bool TryResolve(string id,out VfsEntry entry){entry=null!;throw new Exception("Unexpected availability query");}
        public byte[] ReadAllBytes(string id)=>throw new Exception("Unexpected name read");
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool yes,string name){checks++;if(!yes)throw new InvalidOperationException("GuardLifetime567: "+name);}
        var path=Path.Combine(output,"owned-fixture.dat");File.WriteAllBytes(path,new byte[]{1,3,5,7});var vfs=new Vfs(path);var vm=new Sys4Vm();
        // The scenario source guard that stood here refused registered scenes; it is gone (user decision 2026-12-24).
        var setup=new InvalidOperationException("Owned simulated preparation failure",new Exception("retained setup cause"));
        var cleanup=new IOException("Owned simulated retirement failure");
        // Never prepared: this actual managed runtime owns no helper/device.
        var runtime=new Sys4PreparedBattleMovieRuntime(new Sys4Vm(),vfs,"NOT-EXECUTED",true,false);
        var retired=0;Sys4CanonicalMovieStack.RetireFailedConstruction(runtime,setup,()=>{retired++;return Task.CompletedTask;});
        Check(retired==1&&vfs.Resolves==0,"successful cleanup invokes only supplied retirement; no helper/VFS execution");
        Sys4CanonicalMovieStack.ConstructionCleanupFailure? retained=null;
        try{Sys4CanonicalMovieStack.RetireFailedConstruction(runtime,setup,()=>throw cleanup);}catch(Sys4CanonicalMovieStack.ConstructionCleanupFailure failure){retained=failure;}
        Check(retained!=null&&ReferenceEquals(retained.PartialRuntime,runtime),"failed constructor exposes same retained runtime");
        Check(ReferenceEquals(retained!.InnerExceptions[0],setup)&&ReferenceEquals(retained.InnerExceptions[1],cleanup),"setup chain and direct cleanup failure both preserved");
        var partial=new Sys4CanonicalSession();partial.RetainFailedMovieConstruction(retained);
        var refused=false;try{partial.Dispose();}catch(InvalidOperationException failure){refused=ReferenceEquals(failure.InnerException,retained);}
        Check(refused,"session refuses downstream device retirement after failed movie cleanup");
        refused=false;try{partial.AttachMovies();}catch(InvalidOperationException failure){refused=ReferenceEquals(failure.InnerException,retained);}
        Check(refused,"failed movie construction cannot be retried");
        retained=null;
        try{Sys4CanonicalMovieStack.RetireFailedConstruction(runtime,setup,()=>Task.FromException(cleanup));}catch(Sys4CanonicalMovieStack.ConstructionCleanupFailure failure){retained=failure;}
        Check(retained?.InnerExceptions[1] is AggregateException aggregate&&ReferenceEquals(aggregate.InnerException,cleanup),"faulted asynchronous cleanup diagnostics preserved unabridged");
        File.WriteAllText(Path.Combine(output,"canonical-guard-lifetime567.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"scope\":\"Unstarted runtime/injected cleanup tasks preserve errors and session device/retry refusal. No protected payload, actual native failure, full quarantine/gameplay/native acceptance.\"}");
        Console.WriteLine($"PASS {checks} movie lifetime checks");
    }
}
