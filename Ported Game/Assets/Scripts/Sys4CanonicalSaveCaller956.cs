#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// Which rows and commands of the authored SAVE menu are open to the development
// saves of 956. Saving: any of the 200 numbered rows, from a restored Town or
// Workshop. Loading: an own slot, from the Title only. Everything else that can
// change a slot (clear, copy, move, the automatic-save page) stays refused.
internal static class Sys4CanonicalSaveCaller956
{
    // G[FD40F] 0: save. L139 0: the normal mode, not delete, copy or move.
    private static bool Menu(Sys4Vm vm,int action,out int page)
    {
        page=-1;
        return vm.TryGetGlobalInteger(0xFD40F,out int now)&&now==action&&vm.TryGetGlobalInteger(0x4F1,out page)&&page>=0&&page*Sys4CanonicalDevelopmentInput.SaveRows<Sys4NativeSaveStore949.SlotCount&&
            (!vm.TryGetLocalInteger(0x139,out int mode)||mode==0);
    }
    private static bool SaveContext(Sys4Vm vm,out int page)
    {page=-1;return vm.TryGetGlobalInteger(0,out int mode)&&Sys4Vm.SaveMenuMode956(mode)&&Menu(vm,0,out page);}
    private static bool Row(int hit)=>hit>=0&&hit<Sys4CanonicalDevelopmentInput.SaveRows;
    internal static bool SaveEntryAllowed(Sys4Vm vm,int hit)=>Sys4CanonicalDevelopmentInput.SaveEntryAllowed(hit)||Row(hit)&&SaveContext(vm,out _);
    internal static bool LoadEntryAllowed(Sys4Vm vm,int hit,Func<int,bool> admits)
    {
        if(Sys4CanonicalDevelopmentInput.SaveEntryAllowed(hit))return true;if(!Row(hit)||!Menu(vm,1,out int page))return false;
        int slot=page*Sys4CanonicalDevelopmentInput.SaveRows+hit;return Sys4CanonicalLoadCaller736.LoadContext(vm,slot)&&admits(slot);
    }
    // At a guarded effect of the Load menu: the slot of the script's own row, or -1.
    internal static int LoadSlot(Sys4Vm vm,Func<int,bool> admits)=>vm.TryGetLocalInteger(0x13B,out int slot)&&Menu(vm,1,out _)&&Sys4CanonicalLoadCaller736.LoadContext(vm,slot)&&admits(slot)?slot:-1;
    // The slot that the script itself selected: L13C is the row, L13B its number.
    internal static bool Selected(Sys4Vm vm,int page,out int slot)=>vm.TryGetLocalInteger(0x13B,out slot)&&vm.TryGetLocalInteger(0x13C,out int row)&&Row(row)&&slot==page*Sys4CanonicalDevelopmentInput.SaveRows+row;
    internal static bool EffectAllowed(Sys4Vm vm,Sys4Script source,Sys4Instruction i)
    {
        if(!vm.OwnsSaveMenu956(source))return false;
        if(i.Opcode==0x1AF)return i.ByteOffset==0x6C5C&&vm.NativeSaveThumbnail735!=null; // Shows a row, opaque.
        if(!SaveContext(vm,out int page)||!Selected(vm,page,out int slot))return false;
        bool Literal(uint opcode,int at,uint value)=>i.Opcode==opcode&&i.ByteOffset==at&&i.ArgumentCount==1&&i.Argument(0).Type==0&&i.Argument(0).RawValue==value;
        if(Literal(3,0x2674,17466)||Literal(0x8F,0x27C8,0xB41)||Literal(3,0x2DFC,17499)||Literal(3,0x2E08,17467))return true; // Question, commit, picture labels.
        if(i.Opcode==0x32)return i.ByteOffset==0x2F14;
        if(i.Opcode==0x19E)return i.ByteOffset==0x33F0;
        return vm.SavedSlot956(slot)&&(i.Opcode==0x1AE&&i.ByteOffset==0x34C0||Literal(3,0x36CC,17472)); // Only after a successful 19E.
    }
    // In the restore hook, before the first frame. The menu lists and writes the
    // own folder; Thumbnails decides which pictures may be seen.
    internal static void Attach(Sys4CanonicalSession session,Sys4Script save,Sys4DevelopmentSaves956 saves,int drawMode,byte[] index,bool userPresentation)
    {
        if(session==null||save==null||saves==null)throw new ArgumentNullException();
        var vm=session.Core.Vm;Sys4CanonicalLoadCaller736.Validate(save);Sys4CanonicalLoadCaller736.RequireSources(session.Vfs);
        Sys4CanonicalLoadCaller736.ValidateConfirmation(session.Closure[17466].Script);
        vm.AttachNativeSaveListing(new Sys4NativeSaveMetadataListing734(saves.DirectoryPath,Sys4NativeGameAdmission711.FromIndex(index)));
        vm.AttachNativeSaveThumbnail735(Thumbnails(session,saves,drawMode,true));
        vm.ArmNativeSaveMenu956(save,slot=>slot>=0&&slot<Sys4NativeSaveStore949.SlotCount);
        var bridge=session.RestoreInputBridge834??throw new InvalidOperationException("Save956 requires the restored production input bridge.");
        bridge.EnableSaveMenu956(vm,save);saves.Bind(session,userPresentation);
        vm.ManagedInstruction+=(actual,i)=>{
            if(ReferenceEquals(actual,save)&&Sys4CanonicalSaveListingGuard.Forbidden(i)&&!EffectAllowed(vm,actual,i))
                throw new InvalidOperationException("Save956 effect refused: "+i.Opcode.ToString("X")+"@"+i.ByteOffset.ToString("X"));
        };
    }
    // 735: headers only, generated black sources. ownPictures also prepares the
    // header of the files that this session will write itself. 959: a slot whose
    // picture this process wrote from a proved ordinary scene shows it.
    internal static Sys4NativeSaveThumbnail735 Thumbnails(Sys4CanonicalSession session,Sys4DevelopmentSaves956 saves,int drawMode,bool ownPictures)
    {
        string root=saves.DirectoryPath;
        var surfaces=session.Core.Registry.Surfaces;var opaque=new Sys4PreparedCachedImageLoader(surfaces,session.Host);
        var owner=new Sys4NativeSaveThumbnail735(root,drawMode,surfaces,opaque){AllowMissing956=true};
        var payloads=new Dictionary<(int,int),Sys4PreparedRecordRasterHost.PreparedSourcePayload>();
        owner.Prepare((token,header)=>{
            if(!payloads.TryGetValue((header.Width,header.Height),out var payload))
            {
                var pixels=new byte[checked(header.Width*header.Height*4)];for(int n=3;n<pixels.Length;n+=4)pixels[n]=255;
                var id=session.Keys.Next();int edge=Math.Max(header.Width,header.Height);session.Raster.PrepareSource(id,header.Width,header.Height,edge,pixels);
                payload=session.Host.PrepareSourcePayload(id,session.Raster.PreparedSource(id),edge);payloads.Add((header.Width,header.Height),payload);
            }
            opaque.PrepareQuarantined693(token,header.Width,header.Height,header.Sha256,payload);
        },ownPictures?Sys4NativeSaveThumbnail955.BlackFile():null);
        ShowPictures959(owner,session,opaque,saves.ShownPicture959);
        return owner;
    }
    // A picture becomes an ordinary immutable source, like every decoded image.
    // It stays until its session retires: one source per different picture seen.
    internal static void ShowPictures959(Sys4NativeSaveThumbnail735 owner,Sys4CanonicalSession session,Sys4PreparedCachedImageLoader loader,Func<int,string?> admits)=>
        owner.EnablePictures959(admits,(token,rgba,sha)=>{
            loader.RequirePreparationHost(session.Host);session.Host.RequireInactivePreparation(session.Raster);
            const int width=Sys4NativeSaveThumbnail955.Width,height=Sys4NativeSaveThumbnail955.Height,edge=width;
            var id=session.Keys.Next();session.Raster.PrepareSource(id,width,height,edge,rgba);
            loader.PrepareImage(token,0,false,width,height,sha,session.Host.PrepareSourcePayload(id,session.Raster.PreparedSource(id),edge));
        });
}
}
