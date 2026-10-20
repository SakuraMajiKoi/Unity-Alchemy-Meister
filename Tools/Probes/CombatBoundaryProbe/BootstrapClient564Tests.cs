using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class BootstrapClient564Tests
{
    private sealed class Vfs : IReadOnlyVfs
    {
        internal int Reads;
        public VfsEntry ResolveNumeric(int id){Reads++;throw new Exception("Unexpected bootstrap VFS access");}
        public VfsEntry Resolve(string id){Reads++;throw new Exception("Unexpected bootstrap VFS access");}
        public bool TryResolve(string id,out VfsEntry entry){Reads++;entry=null!;return false;}
        public byte[] ReadAllBytes(string id){Reads++;throw new Exception("Unexpected bootstrap VFS access");}
    }
    private sealed class Bgm : ISys4NativeBgmFadeBackend
    {
        public int ReadStoredBaseVolume()=>0;
        public bool IsPlaying()=>false;
        public void SetBaseAndPhysicalVolume(int value)=>throw new Exception("Unexpected BGM mutation");
        public void StoreBaseVolume(int value)=>throw new Exception("Unexpected BGM mutation");
        public void ApplyPhysicalVolume(int value)=>throw new Exception("Unexpected BGM mutation");
        public void Start(int id,int mode)=>throw new Exception("Unexpected BGM start");
        public void Stop()=>throw new Exception("Unexpected BGM stop");
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool condition,string name){checks++;if(!condition)throw new InvalidOperationException("Bootstrap564: "+name);}
        var payload=Path.Combine(output,"helper-identity-fixture.dat");File.WriteAllBytes(payload,new byte[]{1,3,5,7});
        var sha=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(payload)));
        var host=new Sys4CanonicalBootstrapClient.Host {
            DeviceInput=new Sys4NativeDeviceInput(false,false),FallbackBgm=new Bgm(),
            RangeHost=(_,_,_,_)=>throw new Exception("Unexpected range allocation"),PresentHooks=new(),
            OriginProvenance="fixture-only origin0",InputProvenance="pure device fixture",RangeProvenance="preflight only; never constructed",
            MovieHelper=payload,MovieHelperSha256=sha
        };
        Sys4CanonicalBootstrapClient.ValidateHost(host,Sys4CanonicalBootstrapClient.Profile.Logo);Check(true,"matching helper metadata preflight");
        var vfs=new Vfs();
        void Reject<T>(Action action,string name) where T:Exception
        {var rejected=false;try{action();}catch(T){rejected=true;}Check(rejected,name);Check(vfs.Reads==0,"rejection precedes VFS/native construction: "+name);}
        Reject<ArgumentOutOfRangeException>(()=>Sys4CanonicalBootstrapClient.Prepare(vfs,host,Sys4CanonicalBootstrapClient.Profile.Logo,0,100),"zero budget");
        Reject<ArgumentOutOfRangeException>(()=>Sys4CanonicalBootstrapClient.Prepare(vfs,host,(Sys4CanonicalBootstrapClient.Profile)99,100,100),"unknown profile");
        host.OriginProvenance="";
        Reject<ArgumentException>(()=>Sys4CanonicalBootstrapClient.Prepare(vfs,host,Sys4CanonicalBootstrapClient.Profile.Logo,100,100),"missing clock provenance");host.OriginProvenance="fixture-only origin0";
        host.MovieHelperSha256=new string('0',64);
        Reject<InvalidDataException>(()=>Sys4CanonicalBootstrapClient.Prepare(vfs,host,Sys4CanonicalBootstrapClient.Profile.Logo,100,100),"helper identity mismatch");host.MovieHelperSha256=sha;
        Reject<InvalidOperationException>(()=>Sys4CanonicalBootstrapClient.Prepare(vfs,host,Sys4CanonicalBootstrapClient.Profile.FirstBattle,100,100),"missing owned Sound window");
        host.AllowHiddenSoundFixtureWindow=true;host.MainThreadPrecision=Sys4NativePcmPrecision.Single24;host.CodecWorker=payload;host.CodecWorkerSha256=sha;host.CodecDll=payload;host.CodecDllSha256=sha;
        Sys4CanonicalBootstrapClient.ValidateHost(host,Sys4CanonicalBootstrapClient.Profile.FirstBattle);Check(vfs.Reads==0,"explicit fixture capabilities validate without decoding or starting helpers");
        File.WriteAllText(Path.Combine(output,"bootstrap-client564.json"),JsonSerializer.Serialize(new {status="PASS",checks,scope="Preflight rejection/identity only: metadata fixture bytes never executed; no native allocation, VM, GPU, Sound or default production acceptance."}));
        Console.WriteLine($"PASS {checks} shared bootstrap preflight checks");
    }
}
