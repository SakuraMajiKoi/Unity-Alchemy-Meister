using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class BattleMusicCandidates551Tests
{
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool x,string name){checks++;if(!x)throw new InvalidOperationException("ColdMusic551: "+name);}
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var entry=vfs.ResolveNumeric(Sys4CanonicalMapImages.Field);var bytes=entry.ReadAllBytes();var hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        Check(hash=="0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4","effective FIELD matches relevant Readable identity");
        var field=Sys4ScriptParser.Parse(bytes);var ids=Sys4BattleMusicPreparationCandidates.Collect(field);
        Check(ids.SequenceEqual(new[]{8,32,31}),"only actual literal alternatives in authored order");
        Check(field.Instructions.Any(i=>i.ByteOffset==0x23740&&i.Opcode==0x50),"dynamic alternative present but not evaluated");
        var words=new List<uint>();
        void Op(uint op,params uint[] args){words.Add(op);words.AddRange(args);}
        Op(0x55,3,0x4fdc4,0,32);Op(0x55,3,0x4fdc4,0,32); // duplicate
        Op(0x55,3,0x4fdc5,0,99);Op(0x55,9,0x4fdc4,0,98); // other destination/bank
        Op(0x55,3,0x4fdc4,9,0x1001);Op(0x50,3,0x4fdc4,0,32,9,0x2f61); // no local read/add evaluation
        Op(2);
        var input=new byte[Sys4Header.Size+words.Count*4];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(input,0);
        void W(int at,uint val)=>System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(input.AsSpan(at,4),val);
        W(0x20,0x1c);foreach(var at in new[]{0x28,0x30,0x38})W(at,(uint)words.Count);
        for(var n=0;n<words.Count;n++)W(Sys4Header.Size+n*4,words[n]);
        Check(Sys4BattleMusicPreparationCandidates.Collect(Sys4ScriptParser.Parse(input)).SequenceEqual(new[]{32}),"exclude dynamic/local/other globals; deduplicate literals");
        var protocol=new Sys4NativeSoundBankProtocol((_,_)=>{},(_,_)=>{},(_,_)=>0);var bank=new Sys4NativeDirectSoundBank(protocol,_=>{});
        using var entered=new ManualResetEventSlim();using var release=new ManualResetEventSlim();
        var streams=new Sys4NativeOggPreparedStreams(()=>{entered.Set();if(!release.Wait(5000))throw new TimeoutException("owned release");throw new InvalidOperationException("supplied synthetic factory outcome");},_=>{});
        Task? task=null;
        try{
            task=streams.PrepareWithCompletion(new Sys4NativePcmResource(1,"synthetic",new byte[]{79,103,103,83}),bank,1);
            Check(entered.Wait(5000),"exact owned task pending");
            Check(streams.IsPendingOrUnclaimed(task),"pending owned task eligible");
            Check(!streams.IsPendingOrUnclaimed(Task.CompletedTask),"foreign completed task rejected");
            var foreign=new TaskCompletionSource();Check(!streams.IsPendingOrUnclaimed(foreign.Task),"foreign pending task rejected");
            release.Set();Check(SpinWait.SpinUntil(()=>task.IsCompleted,5000),"owned completion bounded");
            Check(task.IsFaulted&&!streams.IsPendingOrUnclaimed(task),"faulted owned task rejected without result read");
            Check(streams.Readiness()==(1,0,0,1)&&streams.Adopted==0&&streams.Rebuilt==0,"metadata lookup performs no hidden codec work");
        }finally{release.Set();}
        var failedRetirement=false;try{streams.Dispose();}catch(AggregateException){failedRetirement=true;}
        Check(failedRetirement&&!streams.RetirementCompleted,"578 faulted factory stays visible at retirement; no false success");
        Check(!streams.IsPendingOrUnclaimed(task!),"disposed owner rejects task");
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,field=new{entry.LogicalId,entry.SourcePath,sha256=hash,candidates=ids},scope="Actual effective FIELD literal extraction and controlled task metadata only. No future VM execution or dynamic domain inference. Fault/pending/foreign/disposed covered; successful unclaimed/claimed codec task and Editor source-identity reuse require real media/Unity proof."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} literal candidate/task metadata checks");
    }
}
