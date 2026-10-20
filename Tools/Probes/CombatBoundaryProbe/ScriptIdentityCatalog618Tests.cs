using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class ScriptIdentityCatalog618Tests
{
    private sealed class Vfs : IReadOnlyVfs
    {
        internal VfsEntry Entry=null!;internal int Resolves;
        public VfsEntry ResolveNumeric(int id){Resolves++;return Entry;}
        public VfsEntry Resolve(string id)=>throw new InvalidOperationException("No named resolve");
        public bool TryResolve(string id,out VfsEntry entry){entry=null!;throw new InvalidOperationException("No named availability query");}
        public byte[] ReadAllBytes(string id)=>throw new InvalidOperationException("No named read");
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("ScriptIdentity618: "+name);}
        byte[] Script(uint value)
        {var b=new byte[84];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(b,0);BitConverter.GetBytes(0x1cu).CopyTo(b,0x20);foreach(var at in new[]{0x28,0x30,0x38})BitConverter.GetBytes(6u).CopyTo(b,at);
            var words=new[]{0x55u,3u,7u,0u,value,2u};for(var i=0;i<words.Length;i++)BitConverter.GetBytes(words[i]).CopyTo(b,60+i*4);return b;}
        string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
        var bytes=Script(42);var path=Path.Combine(output,"owned-container.bin");
        void Container(byte[] payload){var all=new byte[13+payload.Length+7];payload.CopyTo(all,13);File.WriteAllBytes(path,all);}
        Container(bytes);var vfs=new Vfs{Entry=new VfsEntry("OWNED.BIN",VfsSourceKind.Mod,path,13,bytes.Length)};var catalog=new Sys4CanonicalScriptIdentityCatalog();
        var observer=0;var resolved=Sys4CanonicalScriptClosure.ReadInput(1001,vfs,(_,_,buffer,parsed)=>{observer++;Check(catalog.Require(parsed).Identity.Sha256==Hash(bytes),"catalog recorded before diagnostic observer");Array.Fill(buffer,(byte)0);},catalog);
        var source=catalog.Require(resolved.Script);
        Check(observer==1&&vfs.Resolves==1&&catalog.Count==1&&source.Resource==1001,"one actual resolver parse publishes one object identity");
        Check(source.Identity.Sha256==Hash(bytes)&&source.Identity.Length==bytes.Length&&source.Identity.Offset==13&&source.Identity.Kind==VfsSourceKind.Mod&&source.Identity.SourcePath==path,"exact sliced buffer provenance without retained payload");
        Check(resolved.Script.Instructions[0].Argument(1).RawValue==42,"observer byte mutation cannot change immutable parsed instructions");
        catalog.Record(resolved.Script,1001,source.Identity);Check(catalog.Count==1,"identical registration idempotent");
        var blocked=false;try{catalog.Record(resolved.Script,1002,source.Identity);}catch(InvalidOperationException){blocked=true;}
        Check(blocked&&catalog.Require(resolved.Script).Resource==1001&&catalog.Count==1,"same object cannot be rebound to another resource");
        var equal=Sys4ScriptParser.Parse(bytes);catalog.Record(equal,1001,source.Identity);
        Check(catalog.Count==2&&!ReferenceEquals(equal,resolved.Script)&&ReferenceEquals(catalog.Require(equal).Identity,source.Identity),"equal parsed values retain distinct object references");
        var next=Script(43);Container(next);var old=vfs.Resolves;
        Check(catalog.Require(resolved.Script).Identity.Sha256==Hash(bytes)&&vfs.Resolves==old,"later VFS override cannot change original provenance or trigger reread");
        var replacement=Sys4CanonicalScriptClosure.ReadInput(1001,vfs,null,catalog);
        Check(catalog.Count==3&&catalog.Require(replacement.Script).Identity.Sha256==Hash(next)&&catalog.Require(resolved.Script).Identity.Sha256==Hash(bytes),"replacement parse records a separate exact source version");
        blocked=false;try{catalog.Record(resolved.Script,1001,vfs.Entry,next);}catch(InvalidOperationException){blocked=true;}
        Check(blocked&&catalog.Require(resolved.Script).Identity.Sha256==Hash(bytes),"same object refuses changed-byte identity");
        var unknown=Sys4ScriptParser.Parse(bytes);blocked=false;old=vfs.Resolves;
        try{catalog.Require(unknown);}catch(NotSupportedException){blocked=true;}
        Check(blocked&&vfs.Resolves==old,"unrecorded object cannot borrow equal script identity or resolve lazily");
        Container(new byte[bytes.Length]);old=catalog.Count;blocked=false;
        try{Sys4CanonicalScriptClosure.ReadInput(1001,vfs,(_,_,_,_)=>observer++,catalog);}catch(Sys4FormatException){blocked=true;}
        Check(blocked&&catalog.Count==old&&observer==1,"failed parse has neither identity publication nor observer callback");
        File.WriteAllText(Path.Combine(output,"script-identity-catalog618.json"),JsonSerializer.Serialize(new{status="PASS",checks,
            scope="Owned exact-buffer hash/reference provenance, sliced VFS entry, callback mutation, replacement source, idempotence/conflict and parse-failure cases. Catalog retains metadata only. No executable VM restore, full parse coverage, real-source/Unity/native acceptance."}));
        Console.WriteLine($"PASS {checks} exact script identity checks");
    }
}
