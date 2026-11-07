#nullable enable
using System;
namespace Kamidori.Runtime
{
// Conservative development identities from904/905/906 immutable source facts.
// This is metadata eligibility, not permission to skip initialization/readiness.
// Actual return PCs are resolved by806/815; pre-initialization PCs are not saves.
internal sealed class Sys4CanonicalStoryRestoreProfile907
{
    internal sealed class Identity
    {
        internal readonly uint Id;internal readonly string Name,Hash;internal readonly int Secondary;
        internal Identity(uint id,string name,string hash,int secondary){Id=id;Name=name;Hash=hash;Secondary=secondary;}
    }
    private static readonly Identity[] identities={
        new(109,"SC0000.BIN","54d6bc4d8cf85e32903808979d16ff851f10e62f06dcb8ab87bc8076a31c1e30",1),
        new(7644,"SC0560.BIN","69e8e1008191e29a3c75aec914447194a516630e6257f62e968e4bc86ec242e2",1),
        new(9776,"SC1010.BIN","709838aa9f4f171c0b12de86d01eb40fa17cb65881770e80e6f1df6c869eeaf3",2),
        new(10225,"SC1150.BIN","d96440f43dde560f6942faa54f6262c93e6562a4417799179757b8aeae5d3130",1),
        new(10241,"SC1160.BIN","d193b0b3574d2f80aac8876c4c16b6eb49ca628bb63d87198975effcd095272e",1),
        new(10306,"SC1170.BIN","84da5776dd2c2e2519673fd09b253ada5a7637c29495746bdf440facdf86d34f",1),
        new(10377,"SC1190.BIN","34dc97698277cbb1c1ca3b7d88a65a181d7981772becc5b1dc254cb27654acd7",2),
        new(50331650,"$3$SC2810.BIN","ec3853e24b75dd25876dac87aa97d7345f223966ac659b88b1a55fbc33d7af48",2),
        new(50331926,"$3$SC2840.BIN","8f6e49a265ee5b7d54503e71a38061252cbc54f875ee49ada42fad8f33397e9c",1),
        new(50331947,"$3$SC2850.BIN","830ec970604c84d9e96b5676daf3584ee9a40a43bdff0074072ecf5edec70c4e",1)};
    internal readonly Sys4NativeLoadPreparation733 Preparation;
    internal readonly Identity Source;
    internal readonly int SavedDays;
    //914genuineSAVE00 terminalcall target,authenticated effective/Readable
    //SC2000. This is preparation for one evidenced successor,not arbitrary
    //live VFS resolution or a change to registered-scene admission.
    internal const int SuccessorId915=11543;
    internal const string SuccessorName915="SC2000.BIN";
    internal const string SuccessorSha915="311f838dd8fdc4a07bef15162939148301049ccaa35e337de976691f77025d73";
    internal int? RequiredSuccessor915=>Source.Name=="SC0000.BIN"?SuccessorId915:null;
    internal bool IsPreparationSource915(int id)=>id==unchecked((int)Source.Id)||id==RequiredSuccessor915;
    internal void VerifyPreparationBytes915(int id,string name,byte[] bytes)
    {
        if(!IsPreparationSource915(id)||bytes==null)throw new NotSupportedException("Unadmitted guarded story preparation source.");
        bool initial=id==unchecked((int)Source.Id);
        string expectedName=initial?Source.Name:SuccessorName915,expectedSha=initial?Source.Hash:SuccessorSha915;
        using var sha=System.Security.Cryptography.SHA256.Create();
        string actual=BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();
        if(name!=expectedName||actual!=expectedSha)throw new NotSupportedException("Guarded story preparation source identity changed.");
    }
    private Sys4CanonicalStoryRestoreProfile907(Sys4NativeLoadPreparation733 preparation,Identity source)
    {Preparation=preparation;Source=source;SavedDays=preparation.SavedDays834!.Value;}
    internal static Sys4CanonicalStoryRestoreProfile907 Demand(Sys4NativeLoadPreparation733 preparation)
        =>preparation==null?throw new ArgumentNullException(nameof(preparation)):preparation.StoryProfile907;
    internal static Sys4CanonicalStoryRestoreProfile907 Validate(Sys4NativeLoadPreparation733 p)
    {
        if(p.SavedMode834!=Sys4CanonicalStoryRestoreProfile891.Mode||!p.SavedDays834.HasValue||p.SavedDays834<0||p.SavedDays834>30||
            p.Cutoff!=1||p.RootScriptId!=0||p.Sources.Count!=3||p.SavedResources764.PrimaryReloadCount!=0)
            throw new NotSupportedException("Story metadata is outside its authenticated two-frame development layout.");
        bool Has(uint id,string name,string hash)
        {int count=0;foreach(var s in p.Sources)if(s.Id==id&&s.LogicalId==name&&s.Sha256==hash)count++;return count==1;}
        if(!Has(17624,"CALLBACK_LOAD.BIN","1ae75a93ef537cb4bfce2e24ff44c53a77f1c45fb88479b2469d0d58d224a49c")||
            !Has(0,"SYSTEM4.BIN","5849e286afea8defe5a8d7612330277433b4636b14f888290e437bde638ba7bf"))
            throw new NotSupportedException("Story callback/root identity is outside the pinned native load route.");
        var last=p.Sources[p.Sources.Count-1];
        foreach(var entry in identities)
            if(last.Id==entry.Id&&last.LogicalId==entry.Name&&last.Sha256==entry.Hash&&
                Has(entry.Id,entry.Name,entry.Hash)&&p.SavedResources764.SecondaryReloadCount==entry.Secondary)
            {
                // Existing admission remains authoritative, including protected
                // scene/SC5300 refusal; this table cannot grant that capability.
                p.RegisteredAdmission820.DemandNumeric(unchecked((int)entry.Id));
                return new Sys4CanonicalStoryRestoreProfile907(p,entry);
            }
        throw new NotSupportedException("Story source/hash/resource shape has not been admitted.");
    }
}
}
