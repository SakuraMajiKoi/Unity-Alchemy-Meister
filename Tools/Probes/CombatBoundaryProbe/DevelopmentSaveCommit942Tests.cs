using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;

internal static class DevelopmentSaveCommit942Tests
{
    private static string Sha(byte[] value)=>Convert.ToHexString(SHA256.HashData(value)).ToLowerInvariant();
    private static byte[] Data()=>Enumerable.Range(0,131073).Select(i=>(byte)(i*37+(i>>8))).ToArray();
    internal static void Run(string workspace,string output,bool restart=false)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Commit942: "+why);}
        bool Refuses(Action action){try{action();return false;}catch(InvalidDataException){return true;}catch(IOException){return true;}catch(ArgumentException){return true;}catch(InvalidOperationException){return true;}}
        // Refuse before writes if the host resolver is not the permitted root.
        Check(Path.GetFullPath(WorkspaceSaveService.SaveDirectory)==Path.GetFullPath(Path.Combine(workspace,"Ported Game/Saves")),"workspace save-root identity");
        var manifest=Path.Combine(output,"commit942.json");
        if(restart)
        {
            using var document=JsonDocument.Parse(File.ReadAllBytes(manifest));var source=document.RootElement;
            var session=source.GetProperty("session").GetString()!;
            Check(source.GetProperty("processId").GetInt32()!=Environment.ProcessId,"separate process actually reopened storage");
            var data=Sys4DevelopmentSaveCommit942.ReadCommitted(session,"durable");
            Check(data.SequenceEqual(Data())&&Sha(data)==source.GetProperty("payloadSha256").GetString(),"fresh-process payload identity");
            foreach(var fault in source.GetProperty("faults").EnumerateArray())
                Check(Sys4DevelopmentSaveCommit942.ReadCommitted(session,fault.GetProperty("name").GetString()!).SequenceEqual(Data()),"recovered/published slot remains complete after process restart");
            File.WriteAllText(Path.Combine(output,"restart942.json"),JsonSerializer.Serialize(new{status="PASS942_STORAGE_PROCESS_RESTART_ONLY",checks,processId=Environment.ProcessId,session,
                scope="Opaque numeric test payload reopened in a distinct process. Not a gameplay save, current-state persistence, native format, system/global save or resumed-gameplay round trip."},new JsonSerializerOptions{WriteIndented=true}));
            Console.WriteLine("PASS942 "+checks+" fresh-process isolated file-envelope checks; no gameplay persistence acceptance");return;
        }
        string sessionName="test-"+Guid.NewGuid().ToString("N");
        Check(Refuses(()=>Sys4DevelopmentSaveCommit942.CreateNew(false,sessionName)),"default refuses before directory creation");
        foreach(var invalid in new[]{"","..","../NativeImport710/InputsA","a/b","a\\b","a:b"," a","a.","CON.txt",new string('a',81)})
            Check(Refuses(()=>Sys4DevelopmentSaveCommit942.CreateNew(true,invalid)),"invalid session cannot name original or arbitrary root");
        var store=Sys4DevelopmentSaveCommit942.CreateNew(true,sessionName);
        File.WriteAllText(Path.Combine(output,"commit942-intent.json"),JsonSerializer.Serialize(new{session=sessionName,store.DirectoryPath,scope="Fresh owned numeric file-store fixtures; retain all committed/partial files on failure."}));
        Check(Refuses(()=>Sys4DevelopmentSaveCommit942.CreateNew(true,sessionName)),"existing owned root is never adopted for writing");
        Check(Directory.GetFiles(store.DirectoryPath).Length==1,"only owned marker exists before first commit");
        var payload=Data();var original=(byte[])payload.Clone();
        var receipt=store.CommitNew("durable",payload,(phase,_)=>{if(phase==Sys4DevelopmentSaveCommit942.Phase.TemporaryCreated)Array.Fill(payload,(byte)0xA5);});
        Check(receipt.PayloadLength==original.Length&&receipt.PayloadSha256==Sha(original),"caller mutation cannot change staged payload or digest");
        Check(Sys4DevelopmentSaveCommit942.ReadCommitted(sessionName,"durable").SequenceEqual(original),"verified published payload equals captured bytes");
        var envelope=File.ReadAllBytes(receipt.Path);var count=Directory.GetFiles(store.DirectoryPath).Length;
        Check(Refuses(()=>store.CommitNew("durable",new byte[]{1})),"existing committed target refuses");
        Check(Directory.GetFiles(store.DirectoryPath).Length==count&&File.ReadAllBytes(receipt.Path).SequenceEqual(envelope),"overwrite refusal touches neither target nor temporary files");
        foreach(var invalid in new[]{"..","../SAVE00","SAVE00.DAT","x/y","x\\y","x:y",""})
        {
            Check(Refuses(()=>store.CommitNew(invalid,original)),"invalid slot path refuses");
            Check(Refuses(()=>Sys4DevelopmentSaveCommit942.ReadCommitted(sessionName,invalid)),"invalid read path refuses");
        }
        var faults=new List<object>();
        foreach(var phase in Enum.GetValues<Sys4DevelopmentSaveCommit942.Phase>())
        {
            var name="fault-"+phase;Sys4DevelopmentSaveCommit942.CommitFailure? failure=null;
            try{store.CommitNew(name,original,(point,_)=>{if(point==phase)throw new IOException("Injected942 "+point);});}
            catch(Sys4DevelopmentSaveCommit942.CommitFailure error){failure=error;}
            Check(failure!=null&&failure.LastPhase==phase&&failure.InnerException is IOException,"fault delivered with full phase/cause");
            var published=phase==Sys4DevelopmentSaveCommit942.Phase.Published;
            Check(failure!.PublicationKnown&&failure.Published==published&&File.Exists(failure.TargetPath)==published,"publication result remains truthful after an observed fault");
            Check(File.ReadAllBytes(receipt.Path).SequenceEqual(envelope),"unrelated committed file survives each injected I/O failure");
            if(!published)
            {
                Check(File.Exists(failure.TemporaryPath),"failed private attempt is retained");
                var partialSha=Sha(File.ReadAllBytes(failure.TemporaryPath));
                Check(Refuses(()=>Sys4DevelopmentSaveCommit942.ReadCommitted(sessionName,name)),"private partial never becomes a readable slot");
                var recovered=store.CommitNew(name,original);
                Check(recovered.PayloadSha256==Sha(original)&&Sys4DevelopmentSaveCommit942.ReadCommitted(sessionName,name).SequenceEqual(original),"fresh attempt recovers without adopting partial bytes");
                Check(Sha(File.ReadAllBytes(failure.TemporaryPath))==partialSha,"recovery preserves failed evidence");
            }
            else
            {
                Check(!File.Exists(failure.TemporaryPath)&&Sys4DevelopmentSaveCommit942.ReadCommitted(sessionName,name).SequenceEqual(original),"post-publication fault preserves valid complete target");
                Check(Refuses(()=>store.CommitNew(name,original)),"uncertain caller retry cannot overwrite published target");
            }
            faults.Add(new{name,phase=phase.ToString(),failure.PublicationKnown,failure.Published,failure.TemporaryPath,failure.TargetPath});
        }
        Sys4DevelopmentSaveCommit942.CommitFailure? uncertain=null;
        try{store.CommitNew("uncertain",original,afterMoveBeforeObservation:()=>throw new IOException("Injected lost completion after move"));}
        catch(Sys4DevelopmentSaveCommit942.CommitFailure error){uncertain=error;}
        Check(uncertain!=null&&!uncertain.PublicationKnown&&!uncertain.Published,"lost completion is explicitly unknown, never claimed unpublished");
        Check(File.Exists(uncertain!.TargetPath)&&Sys4DevelopmentSaveCommit942.ReadCommitted(sessionName,"uncertain").SequenceEqual(original),"independent read identifies complete target after lost completion");
        Check(Refuses(()=>store.CommitNew("uncertain",original)),"retry after unknown publication cannot overwrite target");
        // An actual filesystem rename refusal, after the preliminary target
        // check, models a cooperating publisher winning the same slot.
        var competing=Path.Combine(store.DirectoryPath,"slot-competing.state");
        var competingBytes=new byte[]{9,4,2};Sys4DevelopmentSaveCommit942.CommitFailure? collision=null;
        try{store.CommitNew("competing",original,(point,_)=>{
            if(point!=Sys4DevelopmentSaveCommit942.Phase.BeforePublish)return;
            using var stream=new FileStream(competing,FileMode.CreateNew,FileAccess.Write,FileShare.None);stream.Write(competingBytes);stream.Flush(true);
        });}
        catch(Sys4DevelopmentSaveCommit942.CommitFailure error){collision=error;}
        Check(collision!=null&&!collision.PublicationKnown&&!collision.Published&&collision.InnerException is IOException,"real no-overwrite move failure stays conservative");
        Check(File.ReadAllBytes(competing).SequenceEqual(competingBytes)&&File.Exists(collision!.TemporaryPath),"competing destination and uncommitted attempt both survive rename refusal");
        Check(Refuses(()=>Sys4DevelopmentSaveCommit942.ReadCommitted(sessionName,"competing")),"competing malformed file cannot become a candidate");
        var empty=store.CommitNew("empty",Array.Empty<byte>());
        Check(Sys4DevelopmentSaveCommit942.ReadCommitted(sessionName,"empty").Length==0&&empty.PayloadLength==0,"empty opaque payload has complete envelope");
        var copy=Sys4DevelopmentSaveCommit942.ReadCommitted(sessionName,"durable");Array.Fill(copy,(byte)0);
        Check(Sys4DevelopmentSaveCommit942.ReadCommitted(sessionName,"durable").SequenceEqual(original),"read result owns its bytes");
        // Malformed files are fresh owned fault fixtures, never a mutation of
        // the committed targets or input/reference saves.
        var malformed=new List<byte[]>();
        malformed.Add(Array.Empty<byte>());malformed.Add(envelope[..^1]);malformed.Add(envelope.Concat(new byte[]{0}).ToArray());
        var badMagic=(byte[])envelope.Clone();badMagic[0]^=1;malformed.Add(badMagic);
        var badChecksum=(byte[])envelope.Clone();badChecksum[^1]^=1;malformed.Add(badChecksum);
        for(var i=0;i<malformed.Count;i++)
        {
            var path=Path.Combine(store.DirectoryPath,"slot-malformed-"+i+".state");
            using(var stream=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None))stream.Write(malformed[i]);
            Check(Refuses(()=>Sys4DevelopmentSaveCommit942.ReadCommitted(sessionName,"malformed-"+i)),"truncation/trailing bytes/magic/checksum corruption refuses");
        }
        File.WriteAllText(manifest,JsonSerializer.Serialize(new{status="PASS942_ISOLATED_FILE_COMMIT",checks,session=sessionName,processId=Environment.ProcessId,
            payloadSha256=Sha(original),receipt.Path,receipt.PayloadLength,faults,
            scope="Actual filesystem integration for a development-only storage layer: fresh owned namespace, immutable capture, flush/readback/no-overwrite rename, partial-I/O faults and truthful post-publication outcome. No GameSession/19E caller or complete gameplay packet is enabled. Power-loss durability, hostile same-user races, native overwrite/backup/paired DAT-STH policy and gameplay restart remain unverified."},new JsonSerializerOptions{WriteIndented=true,IncludeFields=true}));
        Console.WriteLine("PASS942 "+checks+" isolated commit/refusal/failure-recovery checks; no gameplay save enabled");
    }
}
