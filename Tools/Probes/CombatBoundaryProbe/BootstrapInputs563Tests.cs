using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class BootstrapInputs563Tests
{
    private sealed class Counting : IReadOnlyVfs
    {
        private readonly IReadOnlyVfs inner;internal int Resolves;
        internal Counting(IReadOnlyVfs inner)=>this.inner=inner;
        private VfsEntry Wrap(VfsEntry entry)=>entry;
        public VfsEntry ResolveNumeric(int id){Resolves++;return Wrap(inner.ResolveNumeric(id));}
        public VfsEntry Resolve(string id){Resolves++;return Wrap(inner.Resolve(id));}
        public bool TryResolve(string id,out VfsEntry entry){Resolves++;if(!inner.TryResolve(id,out var actual)){entry=null!;return false;}entry=Wrap(actual);return true;}
        public byte[] ReadAllBytes(string id)=>Resolve(id).ReadAllBytes();
    }
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool yes,string name){checks++;if(!yes)throw new InvalidOperationException("BootstrapInputs563: "+name);}
        var baseVfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var minimalVfs=new Counting(baseVfs);var minimal=Sys4CanonicalBootstrapInputs.Read(minimalVfs,false,false);
        Check(minimalVfs.Resolves==2&&minimal.Identities.Count==2,"LOGO recipe resolves SYSTEM4/settings once");
        Check(minimal.Op==null&&minimal.Title==null&&minimal.DrawMode==1,"minimal profile does not load later modules");
        Check(minimal.Scripts.Count==1&&minimal.Scripts.Require(minimal.System4).Resource==null&&minimal.Scripts.Require(minimal.System4).Identity.Sha256==minimal.Identities[0].Sha256,"named root object shares exact buffer identity, no invented numeric ID");
        var vfs=new Counting(baseVfs);var full=Sys4CanonicalBootstrapInputs.Read(vfs,true,true);
        Check(vfs.Resolves==4&&full.Identities.Count==4,"full startup resolves only four required inputs once");
        Check(full.System4.Instructions.Count==minimal.System4.Instructions.Count&&full.Op!=null&&full.Title!=null,"same parsed startup and actual OP/TITLE modules");
        Check(full.Scripts.Count==3&&full.Scripts.Require(full.Op!).Resource==full.OpScriptResource&&full.Scripts.Require(full.Title!).Resource==full.TitleResource,"both optional input script objects retain actual numeric source identities");
        foreach(var offset in new[]{2608,2620,2632})
        {
            var actual=full.System4.Instructions.Single(i=>i.ByteOffset==offset);
            var expected=offset==2608?full.OpScriptResource:offset==2620?full.InitResource:full.TitleResource;
            Check(actual.Opcode==3&&actual.ArgumentCount==1&&actual.Argument(0).Type==0&&unchecked((int)actual.Argument(0).RawValue)==expected,"resource comes from exact authored literal call");
        }
        Check(full.OpMovieResource==unchecked((int)full.Op!.Instructions.Single(i=>i.Opcode==0x20f).Argument(0).RawValue),"modal media resource comes from actual parsed OP");
        var settings=full.CopySettings();var digest=Hash(settings);settings[0]^=1;
        Check(Hash(full.CopySettings())==digest&&full.Identities.Single(i=>i.LogicalId=="SYS4INI.BIN").Sha256==digest,"returned settings detached and hash identifies exact retained buffer");
        Check(vfs.Resolves==4,"identity and settings copies do not reread VFS");
        foreach(var identity in full.Identities)
        {
            var entry=baseVfs.Resolve(identity.LogicalId);var bytes=entry.ReadAllBytes();
            Check(identity.Length==bytes.Length&&identity.Sha256==Hash(bytes)&&identity.Offset==entry.Offset&&identity.Kind==entry.SourceKind,"retained identity matches selected effective input in unchanged read-only fixture");
        }
        var readable=File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/SYSTEM4.BIN"));
        Check(Hash(readable)==full.Identities[0].Sha256,"effective SYSTEM4 matches immutable Readable DATA1 proof");
        var invalid=new Counting(baseVfs);var rejected=false;try{Sys4CanonicalBootstrapInputs.Read(invalid,false,true);}catch(ArgumentException){rejected=true;}
        Check(rejected&&invalid.Resolves==0,"invalid recipe order rejects before file access");
        var metadata=full.Identities.Select(i=>new{logicalId=i.LogicalId,path=i.SourcePath,kind=i.Kind.ToString(),offset=i.Offset,length=i.Length,sha256=i.Sha256}).ToArray();
        File.WriteAllText(Path.Combine(output,"bootstrap-inputs563.json"),JsonSerializer.Serialize(new{status="PASS",checks,resources=new{full.OpScriptResource,full.OpMovieResource,full.InitResource,full.TitleResource},inputs=metadata,scope="Supported authored startup recipe factored into runtime; exact effective buffer identities/order, parsed numeric calls, detached settings and two/four-resolution VFS contract. No new opcode semantics, VM execution, protected scene text, native boot or production acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} shared bootstrap input checks");
    }
}
