using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class StorySuccessor915Tests
{
    internal static void Run(string root,string output)
    {
        const int Budget=64*1024*1024;int checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Successor915: "+why);}
        void Refuse(Action a){bool refused=false;try{a();}catch(NotSupportedException){refused=true;}Check(refused,"unadmitted source identity refused");}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        byte[] ini=File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI"));
        int? Arity(uint op)=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null;
        Sys4CanonicalStoryRestoreProfile907 Profile(string file)=>Sys4CanonicalStoryRestoreProfile907.Demand(Sys4NativeLoadPreparation733.Prepare(vfs,File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE",file)),ini,Arity,Budget,Budget));
        var p=Profile("SAVE00.DAT");
        Check(p.RequiredSuccessor915==Sys4CanonicalStoryRestoreProfile907.SuccessorId915&&p.IsPreparationSource915(unchecked((int)p.Source.Id)),"only evidenced initial/successor preparation identities");
        p.Preparation.RegisteredAdmission820.DemandNumeric(Sys4CanonicalStoryRestoreProfile907.SuccessorId915);checks++;
        var sourceGuard=new Sys4CanonicalScenarioSourceGuard(p.Preparation.Candidate,vfs);
        byte[] bytes=sourceGuard.ResolveNumeric(Sys4CanonicalStoryRestoreProfile907.SuccessorId915).ReadAllBytes();
        Check(bytes.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched/patch/SC2000.bin"))),"effective source equals pinned Readable bytes;no string output");
        p.VerifyPreparationBytes915(Sys4CanonicalStoryRestoreProfile907.SuccessorId915,Sys4CanonicalStoryRestoreProfile907.SuccessorName915,bytes);checks++;
        Refuse(()=>p.VerifyPreparationBytes915(0,"SYSTEM4.BIN",bytes));
        Refuse(()=>p.VerifyPreparationBytes915(Sys4CanonicalStoryRestoreProfile907.SuccessorId915,"OTHER.BIN",bytes));
        byte[] changed=(byte[])bytes.Clone();changed[0]^=1;
        Refuse(()=>p.VerifyPreparationBytes915(Sys4CanonicalStoryRestoreProfile907.SuccessorId915,Sys4CanonicalStoryRestoreProfile907.SuccessorName915,changed));
        var other=Profile("SAVE66.DAT");Check(other.RequiredSuccessor915==null&&!other.IsPreparationSource915(Sys4CanonicalStoryRestoreProfile907.SuccessorId915),"other family cannot acquire this successor capability");
        Refuse(()=>other.VerifyPreparationBytes915(Sys4CanonicalStoryRestoreProfile907.SuccessorId915,Sys4CanonicalStoryRestoreProfile907.SuccessorName915,bytes));
        Check(p.Preparation.Candidate.FrameCount==0&&p.Preparation.Candidate.NativeInitializationInstructions718==0,"metadata test executes no script or frame");
        File.WriteAllText(Path.Combine(output,"successor915.json"),JsonSerializer.Serialize(new{status="PASS_NARROW_SUCCESSOR_METADATA_CAPABILITY",checks,scope="Current metadata-derivedSC0000successor id/name/hash/effectiveReadable identity and altered/foreign-refusal. No protectedstring/pixel/voice export,no sourceexecution or gameplay/device/adoption/nativefidelity acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS915 successor source identity/refusals:{checks}checks");
    }
}
