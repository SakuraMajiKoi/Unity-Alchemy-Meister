#nullable enable
using System;
using System.IO;
using Kamidori.Scripting;
using Kamidori.Vfs;
namespace Kamidori.Runtime
{
//Diagnostic admission only. SAVE05Town provenance:733preparation and735fixture
//pins. This authorizes a row/caller, never1A1execution or session adoption.
internal static class Sys4CanonicalLoadCaller736
{
    internal const int SafeTownSlot=5;
    internal const int SafeMapSlot837=2; // Pinned783corpus metadata selection;not all Map saves.
    internal const int SafeFieldSlot855=1; // Authenticated854metadata selection;not all Field saves.
    internal const int SafeWorkshopSlot873=32; // Authenticated870rawmode6/day0/source17736.
    internal const int SafeStorySlot888=66; //876metadata/887complete source/caller construction;diagnostic only.
    // Bounds the selectable row only. Page, row and stored-slot matches below,
    // plus PinnedSlot or an inspected946 admission, still decide the actual load.
    internal static bool AdmittedSlot837(int slot)=>slot>=0&&slot<=Sys4CanonicalLoadAdmission946.MaximumSlot;
    internal static bool PinnedSlot(int slot)=>slot==SafeTownSlot||slot==SafeMapSlot837||slot==SafeFieldSlot855||slot==SafeWorkshopSlot873||slot==SafeStorySlot888||slot==Sys4CanonicalStoryRequest911.Slot||slot==Sys4CanonicalStoryRequest916.Slot;
    internal static int Page873(int slot)=>slot/Sys4CanonicalDevelopmentInput.SaveRows;
    internal static int Row873(int slot)=>slot%Sys4CanonicalDevelopmentInput.SaveRows;
    internal static void RequireSources(IReadOnlyVfs vfs)
    {
        //Pinned native/effective/Readable identities; no arbitrary modded
        //confirmation source may inherit this narrowly reviewed admission.
        foreach(var p in new[]{(Id:17529,Sha:"95c355ac9038558629ea6d3947c956c88166a488f7742c6f83d6f009e3cf0a06"),(Id:17466,Sha:"22ecd64e9ec047ef4651136d5c0b8f01ecccd44407b2a73699ea1de7e9bd4af0")})
        {
            var actual=BitConverter.ToString(Sys4Sha256Bytes961.Hash(vfs.ResolveNumeric(p.Id).ReadAllBytes())).Replace("-","").ToLowerInvariant();
            if(actual!=p.Sha)throw new InvalidOperationException("Guarded load UI source identity changed: "+p.Id);
        }
    }
    private static string HashFile966(FileStream file)
    {
        var bytes=new byte[checked((int)file.Length)];int got=0;
        while(got<bytes.Length){int n=file.Read(bytes,got,bytes.Length-got);if(n==0)throw new EndOfStreamException("Short fixture read.");got+=n;}
        return BitConverter.ToString(Sys4Sha256Bytes961.Hash(bytes)).Replace("-","").ToLowerInvariant();
    }
    internal static void RequireFixture(string root,int admittedSlot837=SafeTownSlot)
    {
        if(!PinnedSlot(admittedSlot837))throw new InvalidOperationException("Unadmitted development load slot.");
        using var file=new FileStream(Path.Combine(root,Sys4NativeSaveListing.SlotFileName(admittedSlot837)),FileMode.Open,FileAccess.Read,FileShare.None);
        var actual=HashFile966(file);
        string expected=admittedSlot837 switch
        {
            SafeTownSlot=>"55affcea192aeca03e23ad504357c89c39226cbc2192c15d2aaf06c207c97f4e",
            SafeMapSlot837=>"e2b3e9074cf0b984938e5470cb0a1d3965248de524ebfb763dc5ddc68f4b7edb",
            SafeFieldSlot855=>"a4796b5146c1fa2357e969efeb403f183a4c96696620ca5855e41b7ec5fa6fdf",
            SafeWorkshopSlot873=>"4f148315df3971b707e2607ddb86c9261509498c4d6f753991965458713f815b",
            SafeStorySlot888=>"81faf2ed71457d23e5fcfceaf7350e73d7e93bc31c6103a1f3fd8b999a0ae07f",
            Sys4CanonicalStoryRequest911.Slot=>Sys4CanonicalStoryRequest911.DatSha256,
            Sys4CanonicalStoryRequest916.Slot=>Sys4CanonicalStoryRequest916.DatSha256,
            _=>throw new InvalidOperationException("Unadmitted development load slot.")
        };
        if(actual!=expected)throw new InvalidOperationException("Guarded slot differs from its admitted immutable fixture.");
        if(admittedSlot837==SafeStorySlot888||admittedSlot837==Sys4CanonicalStoryRequest911.Slot||admittedSlot837==Sys4CanonicalStoryRequest916.Slot)
        {
            using var ini=new FileStream(Path.Combine(Directory.GetParent(root)!.FullName,"SYS4REG.INI"),FileMode.Open,FileAccess.Read,FileShare.None);
            if(HashFile966(ini)!="80572ef02779de243a612401d857843aabfbe45d4f10687b7d291c409f697f50")
                throw new InvalidOperationException("Guarded story INI differs from its admitted immutable fixture.");
        }
    }
    internal static bool LoadContext(Sys4Vm vm,int admittedSlot837=SafeTownSlot)=>AdmittedSlot837(admittedSlot837)&&vm.NativeSaveThumbnail735 is {Answered956:true}&&vm.NativeSaveListing is ISys4NativeSaveMetadataListing734&&
        vm.TryGetGlobalInteger(0xfd40f,out int mode)&&mode==1&&vm.TryGetGlobalInteger(0x4f1,out int page)&&page==Page873(admittedSlot837);
    internal static bool EntryAllowed(Sys4Vm vm,int hit,int admittedSlot837=SafeTownSlot)=>AdmittedSlot837(admittedSlot837)&&(Sys4CanonicalDevelopmentInput.SaveEntryAllowed(hit)||hit==Row873(admittedSlot837)&&LoadContext(vm,admittedSlot837));
    internal static bool InternalCallAllowed(Sys4Vm vm,Sys4Instruction instruction,int admittedSlot837=SafeTownSlot)=>AdmittedSlot837(admittedSlot837)&&instruction.ByteOffset==0x27e0&&instruction.Opcode==0x8f&&instruction.ArgumentCount==1&&
        instruction.Argument(0).Type==0&&instruction.Argument(0).RawValue==0xb0c&&LoadContext(vm,admittedSlot837)&&vm.TryGetLocalInteger(0x13b,out int slot)&&slot==admittedSlot837;
    internal static bool ConfirmationCallAllowed(Sys4Vm vm,Sys4Instruction instruction,int admittedSlot837=SafeTownSlot)=>AdmittedSlot837(admittedSlot837)&&instruction.ByteOffset==0x2674&&instruction.Opcode==3&&instruction.ArgumentCount==1&&
        instruction.Argument(0).Type==0&&instruction.Argument(0).RawValue==17466&&LoadContext(vm,admittedSlot837)&&vm.TryGetLocalInteger(0x13b,out int slot)&&slot==admittedSlot837;
    internal static void ValidateConfirmation(Sys4Script script)
    {
        if(!script.TryGetInstruction(0xca8,out var wait)||wait.Opcode!=0xc8||!script.TryGetInstruction(0xf1c,out var hit)||hit.Opcode!=0x12e||hit.ArgumentCount!=8)
            throw new InvalidOperationException("Load736SBUNKI poll/hit contract changed.");
        uint[] tags={9,9,9,9,9,9,9,3},values={7,0xd,0x99,0x9a,0x39,0x11,0x25,0x137130};
        for(int n=0;n<8;n++)if(hit.Argument(n).Type!=tags[n]||hit.Argument(n).RawValue!=values[n])throw new InvalidOperationException("Load736SBUNKI hit operands changed.");
    }
    internal static void Validate(Sys4Script save)
    {
        void Require(bool b,string why){if(!b)throw new InvalidOperationException("Load736source: "+why);}
        bool Is(int at,uint op,params (uint Type,uint Value)[] args)=>save.TryGetInstruction(at,out var i)&&i.Opcode==op&&i.ArgumentCount==args.Length&&Match(i,args);
        bool Match(Sys4Instruction i,(uint Type,uint Value)[] args){for(int n=0;n<args.Length;n++)if(i.Argument(n).Type!=args[n].Type||i.Argument(n).RawValue!=args[n].Value)return false;return true;}
        Require(Is(0x27e0,0x8f,(0,0xb0c)),"load-only internal call");
        Require(Is(0x2674,3,(0,17466)),"authored load confirmation child");
        Require(Is(0x20C8,0x52,(9,0x2C2),(3,0x4F1),(0,10))&&Is(0x2940,0x51,(3,0x4F1),(9,0x14A),(0,10)),"authored ten-row page/row mapping");
        Require(Is(0x27c8,0x8f,(0,0xb41)),"separate save call remains blocked");
        Require(Is(0x2c6c,0x1a0,(9,0x22e),(9,0x13b),(9,0x234),(9,0x234),(9,0x234),(9,0x234),(9,0x234),(9,0x234),(9,0x234)),"load entry rechecks numeric header");
        Require(Is(0x2d10,0x8f,(0,0x202c))&&Is(0x2d1c,0x1a2,(3,0x4f1))&&Is(0x2d28,0x1a1,(9,4),(9,0x13b)),"authored preload/caller boundary");
        Require(Is(0x80ec,0xd3)&&Is(0x80f0,0xd4,(0,16),(0,40),(0,8259),(0,8262))&&Is(0x8114,0xd4,(0,1),(0,2),(0,8262),(0,8262))&&Is(0x8138,0xd5,(0,0xffffffff))&&Is(0x8144,5),"existing730fade callback prelude");
    }
}
}
