using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeOwners764Tests
{
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);int checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Owners764: "+why);}
        void Refuse(Action a,string why)
        {try{a();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException){checks++;return;}throw new InvalidDataException("Owners764 expected refusal: "+why);}
        var empty=new Sys4NativeReadTextDb();Refuse(()=>empty.Capture764(-1),"negative budget");Refuse(()=>empty.Capture764(0),"queue storage included in budget");
        var emptySnapshot=empty.Capture764(1024*1024);var clone=new Sys4NativeReadTextDb();emptySnapshot.CopyToFresh(clone);
        Check(emptySnapshot.Matches(clone)&&emptySnapshot.Matches(empty),"empty snapshot roundtrip");
        Refuse(()=>new Sys4Vm().BindNativeSavedReadText764(emptySnapshot),"ordinary active VM cannot bind");
        // Synthetic raw read-text file: integer flags only, no game strings.
        byte[] game=new byte[256];game[0]=(byte)'X';byte[] file=new byte[0x114+12+12];
        void Put(int at,uint n)=>BinaryPrimitives.WriteUInt32LittleEndian(file.AsSpan(at,4),n);
        Put(0,0x54523353);game.CopyTo(file,8);Put(0x108,1);Put(0x110,1);Put(0x114,uint.MaxValue);Put(0x118,3);Put(0x11c,0x7f123456);
        Put(0x120,0);Put(0x124,0x80000000);Put(0x128,0xdeadbeef);
        foreach(int size in new[]{0,1,253,254,255,256,511,1025})
        foreach(bool drain in new[]{false,true})
        {
            var db=Sys4NativeReadTextDb.CreateFreshNativeCandidate710(Sys4NativeReadTextFile710.Read(file,game));
            for(int i=0;i<size;i++)db.Enqueue(i%7,i%19,19);
            if(drain)db.Drain();
            if(size>=254&&drain)db.Enqueue(9,3,4); // Forces compaction at its genuine capacity boundary.
            db.FindBlock(30,new[]{10,20,30,40},4);
            var snap=db.Capture764(1024*1024);var copy=new Sys4NativeReadTextDb();snap.CopyToFresh(copy);
            Check(snap.Matches(db)&&snap.Matches(copy),"whole queue/maps/cursor/counters match");
            Check(copy.Query(-1,1)==int.MinValue&&copy.Query(-1,2)==unchecked((int)0xdeadbeef),"raw signed flag bits preserved");
            Check(copy.Head460==db.Head460&&copy.Count464==db.Count464&&copy.High470==db.High470&&copy.Capacity468==db.Capacity468,"queue geometry preserved");
            var exposed=copy.FlagsFor(-1)!;exposed[1]=1;
            Check(snap.Matches(copy),"inspection array cannot mutate database");
            copy.Enqueue(123,0,2);copy.Drain();
            Check(snap.Matches(db)&&!snap.Matches(copy)&&db.Query(123,0)==0&&copy.Query(123,0)==1,"copy changes do not alias original or snapshot");
            var another=new Sys4NativeReadTextDb();snap.CopyToFresh(another);Check(snap.Matches(another),"snapshot reusable without sharing copied arrays");
            Refuse(()=>snap.CopyToFresh(copy),"nonfresh database refuses");
        }
        using var meta=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/Save763/MetadataA/Corpus/result.json")));
        int slots=0,selectedA=0,selectedB=0;
        foreach(var fact in meta.RootElement.GetProperty("facts").EnumerateArray())
        {
            string path=Path.Combine(root,fact.GetProperty("path").GetString()!);byte[] bytes=File.ReadAllBytes(path);
            Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==fact.GetProperty("sha256").GetString(),"immutable fixture pin");
            var doc=Sys4NativeSaveContainer710.Read(bytes,64*1024*1024);var slot=Sys4NativeSaveSlot710.Read(doc);var resources=slot.Resources764;
            Check(resources.PrimaryReloadCount==fact.GetProperty("primary").GetArrayLength()&&resources.SecondaryReloadCount==fact.GetProperty("secondary").GetArrayLength(),"763independent native-loop selected counts");
            var prefix=doc.Payload.Span;
            for(int i=0;i<100;i++)
            {
                var r=resources.PrimaryRecords[i];int at=0x34+i*12;
                Check(r.Id==BinaryPrimitives.ReadInt32LittleEndian(prefix.Slice(at,4))&&r.Flag==BinaryPrimitives.ReadInt32LittleEndian(prefix.Slice(at+4,4))&&r.OpaqueWord==BinaryPrimitives.ReadUInt32LittleEndian(prefix.Slice(at+8,4)),"all primary words copied");
            }
            for(int i=0;i<1000;i++)
            {
                var r=resources.SecondaryRecords[i];int at=0x4e4+i*20;
                Check(r.Id==BinaryPrimitives.ReadInt32LittleEndian(prefix.Slice(at,4))&&r.Parameter==BinaryPrimitives.ReadUInt32LittleEndian(prefix.Slice(at+4,4))&&r.Flag==BinaryPrimitives.ReadInt32LittleEndian(prefix.Slice(at+8,4))&&r.OpaqueWord3==BinaryPrimitives.ReadUInt32LittleEndian(prefix.Slice(at+12,4))&&r.OpaqueWord4==BinaryPrimitives.ReadUInt32LittleEndian(prefix.Slice(at+16,4)),"all secondary words copied");
            }
            int original=resources.SecondaryRecords[0].Id;
            // Own only the decoded test input array. Never touch immutable file bytes.
            if(System.Runtime.InteropServices.MemoryMarshal.TryGetArray(doc.Payload,out ArraySegment<byte> decoded))Array.Clear(decoded.Array!,decoded.Offset+0x34,0x5304-0x34);
            Check(resources.SecondaryRecords[0].Id==original,"resource snapshot does not alias decoded input");
            selectedA+=resources.PrimaryReloadCount;selectedB+=resources.SecondaryReloadCount;slots++;
        }
        Check(slots==331&&selectedA==0&&selectedB==67,"complete retained metadata corpus");
        File.WriteAllText(Path.Combine(output,"owners764.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,slots,selectedA,selectedB,
            scope="Full observed managed read-text packet and immutable source metadata;not native preservation,resource decode/install,RT startup file merge,wholegraph/adoption or resumed gameplay."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASSowners764 {checks}checks/{slots}slots/{selectedB}secondary selections.");
    }
}
