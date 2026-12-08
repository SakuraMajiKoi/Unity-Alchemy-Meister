using System.Buffers.Binary;
using System.Text.Json;
using Kamidori.Scripting;

internal static class SourceIdentityAlias945Tests
{
    internal static void Run(string output)
    {
        int checks=0;void Check(bool b,string why){checks++;if(!b)throw new InvalidDataException("Alias945: "+why);}
        var manager=new Sys4NativeGraphicsWaitState(new Sys4TransitionState());var records=new Sys4NativeRecordRegistry(manager);
        var random=new Random(945);var bytes=new byte[0x2E4];var words=new uint[bytes.Length/4];
        // Independent flat native address arithmetic, not the implementation's
        // offset. Reached42B010 expression: (source*5+12BE7)*4;40DF12 base.
        int nativeAddress=unchecked((-1*5+0x12BE7)*4),relative=nativeAddress-0x4ACB4;
        Check(relative>=0&&relative+4<=bytes.Length,"native unchecked read lies within persisted copied record");
        for(int n=0;n<1024;n++)
        {
            random.NextBytes(bytes);for(int w=0;w<words.Length;w++)words[w]=BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(w*4,4));
            records.CopiedRecord.RestoreRetainedWords(words);
            int expected=BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(relative,4));
            Check(records.TryReadSourceIdentity945(-1,out int actual)&&actual==expected,"live copied word preserves all raw bits,not missing-source zero");
            Check(!records.TryReadSourceIdentity945(-2,out _),"unproved negative aliases remain unknown");
        }
        Check(!records.TryReadSourceIdentity945(Sys4NativeSurfaceGeometryRegistry.SourceCount,out _),"positive out-of-bank still unknown");
        Check(!records.TryReadSourceIdentity945(0,out _),"uninitialized in-bank identity remains unknown");
        records.Surfaces.InitializeFreshNativeOwnership();records.Surfaces.InitializeFreshNativeDescriptors();
        Check(records.TryReadSourceIdentity945(0,out int empty)&&empty==-1,"known native fresh surface sentinel unchanged");
        File.WriteAllText(Path.Combine(output,"source-alias945.json"),JsonSerializer.Serialize(new{status="PASS_NATIVE_COPIED_WORD_ALIAS_SUBSET",checks,nativeAddress,relative,
            scope="Independent native address equation against current raw copied-record owner. No new native execution or arbitrary out-of-bank memory emulation."}));
        Console.WriteLine("PASS945 "+checks+" native216(-1) copied-owner alias/knownness checks");
    }
}
