using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class PersistentAssignments924Tests
{
    internal static void Run(string root,string output)
    {
        var raw=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(raw).Guard(raw);
        byte[] source=vfs.ReadAllBytes("SETEQUIP.BIN"),readable=File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/SETEQUIP.BIN"));
        string hash=Convert.ToHexString(SHA256.HashData(source)).ToLowerInvariant();
        if(hash!="8d66738b3a86fa7c22864d833f65d3ff6a037119bb1df8a89ea6d94b4e06f51f"||!source.AsSpan().SequenceEqual(readable)||Sys4ScriptParser.Parse(source).Instructions.Count!=49)
            throw new InvalidDataException("Assignment924 must reuse exact621 whole authored accounting contract.");
        File.WriteAllText(Path.Combine(output,"source924.json"),JsonSerializer.Serialize(new{status="PASS_REUSED621_SOURCE",hash,scope="No new native or gameplay mappings. Test whether original32 first Workshop outcome has already reconstructed the existing derived assignment owner; no raw bank injection or helper execution."}));
        RestoreSession788Tests.Run(root,output,true,true,owned832:true,fixture907:"Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE32.DAT",stateAudit918:true,assignmentAudit924:true);
    }
    internal static void Compare(Sys4Vm vm,GameSession game,Sys4NativeSaveSlot710 saved,string output)
    {
        const int Items=2000;int checks=0,rosterReferences=0,linkedReferences=0;var expected=new int[Items];var unknown=new List<object>();var differences=new List<object>();
        int Read(uint address,string domain)
        {
            checks++;if(vm.TryGetGlobalInteger(address,out int value))return value;
            unknown.Add(new{address,domain});return 0; // Unknown is retained and refuses success below; never injected.
        }
        void Add(int id,string domain,int row,int slot)
        {
            if(id==0)return;
            if(id<0||id>=Items){unknown.Add(new{domain,row,slot,id,reason="Out-of-domain source reference;native script does not clamp it."});return;}
            expected[id]=unchecked(expected[id]+1);
            if(domain=="roster")rosterReferences++;else linkedReferences++;
        }
        for(int row=1;row<100;row++)
        {
            int status=Read(0x63BC1u+(uint)row,"roster status");
            if((status&11)<=1)continue;
            for(int slot=0;slot<3;slot++)Add(Read(0x63905u+(uint)(row*3+slot),"roster equipment"),"roster",row,slot);
        }
        for(int row=0;row<Items;row++)
        {
            int category=Read(0x2DD428u+(uint)row,"initialized item category");
            int acquired=Read(0x7F9EFu+(uint)row,"acquisition flag");
            if(category!=2||acquired!=1)continue;
            for(int slot=0;slot<4;slot++)Add(Read(0xEFED0u+(uint)(row*4+slot),"item links"),"linked",row,slot);
        }
        int actualTotal=0,nonzero=0;
        for(int item=0;item<Items;item++)
        {
            checks++;bool known=game.TryReadCanonicalItemAssignmentCount(item,out int actual);
            if(!known||actual!=expected[item])differences.Add(new{item,expected=expected[item],known,actual});
            if(known){actualTotal=unchecked(actualTotal+actual);if(actual!=0)nonzero++;}
        }
        File.WriteAllText(Path.Combine(output,"assignments924.json"),JsonSerializer.Serialize(new{status=differences.Count==0&&unknown.Count==0?"PASS_ORIGINAL32_DERIVED_ASSIGNMENTS":"UNVERIFIED_FIRST_OUTCOME_ASSIGNMENTS",checks,rosterReferences,linkedReferences,actualTotal,nonzero,unknown,differences,
            assignmentBankPersisted=0x318D48u<(uint)saved.BankCounts[0],canonicalOwner="Same genuine restored GameSession/VM and existing assignment-count API after private first frame.",
            valuesVerified=differences.Count==0&&unknown.Count==0,gameplayEffectsVerified=false,newSaveWritten=false,processRestartRoundtrip=false,
            scope="Independent existing621 equation over actual restored roster/acquisition values and initialized category/link tables. No SETEQUIP execution, state writes, native lazy-initialization policy, UI/equipment effect, writer/restart or Unity acceptance inferred. A mismatch falsifies eager first-outcome reconstruction, not necessarily native lazy-consumer correctness."},new JsonSerializerOptions{WriteIndented=true}));
        if(differences.Count!=0||unknown.Count!=0)throw new InvalidDataException("Assignment924 first-outcome accounting unverified; inspect retained values and authored lazy consumer before classifying a runtime bug.");
        Console.WriteLine($"PASS924 original32 derived assignment values:{checks}checks,roster={rosterReferences},linked={linkedReferences}");
    }
}
