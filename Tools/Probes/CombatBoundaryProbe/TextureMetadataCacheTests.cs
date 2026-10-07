using System.Buffers.Binary;
using System.Reflection;
using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Vfs;

internal static class TextureMetadataCacheTests
{
    private sealed class FixtureVfs:IReadOnlyVfs
    {
        internal VfsEntry Entry=null!;
        public VfsEntry ResolveNumeric(int id)=>Entry;
        public VfsEntry Resolve(string id)=>Entry;
        public bool TryResolve(string id,out VfsEntry entry){entry=Entry;return true;}
        public byte[] ReadAllBytes(string id)=>Entry.ReadAllBytes();
    }
    internal static void Run(string output,string gameDataRoot)
    {
        var directory=Path.Combine(output,"metadata-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var original=Path.Combine(directory,"fixture.bmp");var replacement=Path.Combine(directory,"override.bmp");
            void Write(string path,int width,int height)
            {
                var bytes=new byte[26];bytes[0]=(byte)'B';bytes[1]=(byte)'M';
                BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(18),width);
                BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(22),height);
                File.WriteAllBytes(path,bytes);
            }
            Write(original,20,-30);Write(replacement,40,50);
            var vfs=new FixtureVfs{Entry=new VfsEntry("fixture.bmp",VfsSourceKind.OriginalLoose,original,0,26)};
            var session=new GameSession(vfs,0);
            var method=typeof(GameSession).GetMethod("ResolveTextureDimensions",BindingFlags.NonPublic|BindingFlags.Instance)!;
            void Check(int width,int height)
            {
                var result=(LegacyImageDimensions?)method.Invoke(session,new object[]{1});
                if(result==null||result.Value.Width!=width||result.Value.Height!=height)
                    throw new InvalidOperationException("Texture metadata cache mismatch");
            }
            Check(20,30);Check(20,30);
            vfs.Entry=new VfsEntry("fixture.bmp",VfsSourceKind.Mod,replacement,0,26);Check(40,50);
            vfs.Entry=new VfsEntry("fixture.bmp",VfsSourceKind.OriginalLoose,original,0,26);Check(20,30);
            var prior=File.GetLastWriteTimeUtc(original);Write(original,60,70);
            File.SetLastWriteTimeUtc(original,prior.AddSeconds(2));Check(60,70);
            File.Delete(original);
            if(method.Invoke(session,new object[]{1})!=null)throw new InvalidOperationException("Missing source used cached dimensions");
            var legacy=new LegacyGameVfs(gameDataRoot,directory,Path.Combine(directory,"remaster"));
            var baseline=legacy.ResolveNumeric(14180);
            if(baseline.LogicalId!="CP001AB.AGF"||baseline.SourceFileStamp==null||
                !LegacyImageMetadata.TryRead(baseline.ReadAllBytes(),out var originalDimensions))
                throw new InvalidOperationException("Fresh VFS metadata fixture source differs.");
            var overridePath=Path.Combine(directory,"CP001AB.AGF");Write(overridePath,80,90);
            session=new GameSession(legacy,0);
            LegacyImageDimensions Dimensions()=>((LegacyImageDimensions?)method.Invoke(session,new object[]{14180}))!.Value;
            var overridden=Dimensions();
            if(overridden.Width!=80||overridden.Height!=90)throw new InvalidOperationException("Fresh VFS override dimensions differ.");
            prior=File.GetLastWriteTimeUtc(overridePath);Write(overridePath,100,110);
            File.SetLastWriteTimeUtc(overridePath,prior.AddSeconds(2));
            var changed=Dimensions();
            if(changed.Width!=100||changed.Height!=110)throw new InvalidOperationException("Fresh resolution stamp retained changed metadata.");
            File.Delete(overridePath);var restored=Dimensions();
            if(restored.Width!=originalDimensions.Width||restored.Height!=originalDimensions.Height)
                throw new InvalidOperationException("Fresh resolution stamp failed original restoration.");
            File.WriteAllText(Path.Combine(output,"texture-metadata-cache.txt"),
                "PASS: repeated full-validated headers; source override/restoration; same-size timestamp invalidation; missing source; fresh LegacyGameVfs resolution stamps and changed override/restoration.\n");
        }
        finally{Directory.Delete(directory,true);}
    }
}
