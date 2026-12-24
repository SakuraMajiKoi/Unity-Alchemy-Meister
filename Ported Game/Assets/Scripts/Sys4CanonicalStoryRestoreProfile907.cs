#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
using Kamidori.Vfs;
namespace Kamidori.Runtime
{
// The saved story of a two-frame save (SYSTEM4 and one scenario). Its identity and
// its saved pictures come from the save; the event table (SCINIT) proves that the
// source is a scenario that SYSTEM4 calls. 965: before, ten sources with fixed
// hashes and picture counts (904/905/906).
// This is metadata eligibility, not permission to skip initialization/readiness.
// Actual return PCs are resolved by806/815; pre-initialization PCs are not saves.
internal sealed class Sys4CanonicalStoryRestoreProfile907
{
    internal sealed class Identity
    {
        internal readonly uint Id;internal readonly string Name,Hash;internal readonly int Secondary;
        internal Identity(uint id,string name,string hash,int secondary){Id=id;Name=name;Hash=hash;Secondary=secondary;}
    }
    // The scenarios that SYSTEM4 0x13E0 may call: the literal writes into the event table by
    // SCINIT and by the SCINIT of every mounted append (668).
    private const uint EventTable=0x1372DD,EventTableEnd=0x3D4180;
    internal static HashSet<int> Events(IEnumerable<Sys4Script> initializers)=>initializers.SelectMany(x=>x.Instructions).Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&
        i.Argument(0).RawValue>=EventTable&&i.Argument(0).RawValue<EventTableEnd&&i.Argument(1).Type==0).Select(i=>unchecked((int)i.Argument(1).RawValue)).ToHashSet();
    internal static bool IsEvent965(IReadOnlyVfs vfs,int id)
    {
        Sys4Script Read(VfsEntry entry)=>Sys4ScriptSources953.Parse(0,entry.LogicalId,entry.ReadAllBytes());
        var scripts=new List<Sys4Script>{Read(vfs.Resolve("SCINIT.BIN"))};
        foreach(int ns in (vfs as IReadOnlyVfsAppendMounts)?.MountedAppendNamespaces??Array.Empty<int>())
            if(vfs.TryResolve("$"+ns+"$SCINIT.BIN",out var append))scripts.Add(Read(append));
        return Events(scripts).Contains(id);
    }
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
        p.RegisteredAdmission820.DemandNumeric(unchecked((int)last.Id));
        if(last.Id is 0 or 17624||!IsEvent965(p.GuardedVfs788,unchecked((int)last.Id)))
            throw new NotSupportedException("Saved story source is not a scenario of the event table.");
        return new Sys4CanonicalStoryRestoreProfile907(p,new Identity(last.Id,last.LogicalId,last.Sha256,p.SavedResources764.SecondaryReloadCount));
    }
}
}
