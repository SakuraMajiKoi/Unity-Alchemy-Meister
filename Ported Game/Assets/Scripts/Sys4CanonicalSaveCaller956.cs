#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// Which rows and commands of the authored SAVE menu are open to the development
// saves of 956. Saving: any of the 200 numbered rows, from the Town, Workshop,
// Map or Field (968) or a story (971) of a restored session. Loading: an own slot, from the Title and (970) from the same menu of
// that session, from a story too (973). Everything else that can change a slot (clear, copy, move, the automatic-save page) stays refused.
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
    {page=-1;return vm.TryGetGlobalInteger(0,out int mode)&&Sys4Vm.SaveModeOpen971(mode)&&Menu(vm,0,out page);}
    private static bool Row(int hit)=>hit>=0&&hit<Sys4CanonicalDevelopmentInput.SaveRows;
    internal static bool SaveEntryAllowed(Sys4Vm vm,int hit)=>Sys4CanonicalDevelopmentInput.SaveEntryAllowed(hit)||Row(hit)&&SaveContext(vm,out _);
    internal static bool LoadEntryAllowed(Sys4Vm vm,int hit,Func<int,bool> admits)
    {
        if(Sys4CanonicalDevelopmentInput.SaveEntryAllowed(hit))return true;if(!Row(hit)||!Menu(vm,1,out int page))return false;
        int slot=page*Sys4CanonicalDevelopmentInput.SaveRows+hit;return Sys4CanonicalLoadCaller736.LoadContext(vm,slot)&&admits(slot);
    }
    // 970: the menu of a restored session. FD40F tells which side the script shows; loads null: only saving. title974: a started
    // session, whose Title opens the same Load side in a mode of its own.
    internal static bool MenuEntryAllowed(Sys4Vm vm,int hit,Func<int,bool>? loads,bool title974=false)=>SaveEntryAllowed(vm,hit)||loads!=null&&(title974||LoadMode970(vm))&&LoadEntryAllowed(vm,hit,loads);
    private static bool LoadMode970(Sys4Vm vm)=>vm.TryGetGlobalInteger(0,out int mode)&&Sys4Vm.LoadModeOpen973(mode);
    // The slot of a row of the Load side that lists a save (L272: 0), or -1. The script itself ignores every other row (23F8).
    internal static int ListedLoad970(Sys4Vm vm,int hit)=>Row(hit)&&Menu(vm,1,out int page)&&vm.TryGetLocalInteger(0x272+(uint)hit,out int status)&&status==0?page*Sys4CanonicalDevelopmentInput.SaveRows+hit:-1;
    // 974: the slot of a pressed row of the Save side that this menu does not open, or -1. Each of them gets a notice.
    internal static int RefusedSave974(Sys4Vm vm,int hit)=>Row(hit)&&!SaveContext(vm,out _)&&Menu(vm,0,out int page)?page*Sys4CanonicalDevelopmentInput.SaveRows+hit:-1;
    // At a guarded effect of the Load menu: the slot of the script's own row, or -1.
    internal static int LoadSlot(Sys4Vm vm,Func<int,bool> admits)=>vm.TryGetLocalInteger(0x13B,out int slot)&&Menu(vm,1,out _)&&Sys4CanonicalLoadCaller736.LoadContext(vm,slot)&&admits(slot)?slot:-1;
    // The slot that the script itself selected: L13C is the row, L13B its number.
    internal static bool Selected(Sys4Vm vm,int page,out int slot)=>vm.TryGetLocalInteger(0x13B,out slot)&&vm.TryGetLocalInteger(0x13C,out int row)&&Row(row)&&slot==page*Sys4CanonicalDevelopmentInput.SaveRows+row;
    internal static bool EffectAllowed(Sys4Vm vm,Sys4Script source,Sys4Instruction i,Func<int,bool>? loads=null,bool title974=false)
    {
        if(!vm.OwnsSaveMenu956(source))return false;
        if(i.Opcode==0x1AF)return i.ByteOffset==0x6C5C&&vm.NativeSaveThumbnail735!=null; // Shows a row, opaque.
        bool Literal(uint opcode,int at,uint value)=>i.Opcode==opcode&&i.ByteOffset==at&&i.ArgumentCount==1&&i.Argument(0).Type==0&&i.Argument(0).RawValue==value;
        if(loads!=null&&(title974||LoadMode970(vm))&&Menu(vm,1,out int from))
        {
            int load=LoadSlot(vm,loads);if(load<0||!Selected(vm,from,out int row)||row!=load)return false;
            // Question, internal load call, load command; or the script's own message for a save that needs a newer game (2168: L27C).
            return Sys4CanonicalLoadCaller736.ConfirmationCallAllowed(vm,i,load)||Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,i,load)||i.Opcode==0x1A1&&i.ByteOffset==0x2D28||Literal(3,0x2290,13375);
        }
        if(!SaveContext(vm,out int page)||!Selected(vm,page,out int slot))return false;
        if(Literal(3,0x2674,17466)||Literal(0x8F,0x27C8,0xB41)||Literal(3,0x2DFC,17499)||Literal(3,0x2E08,17467))return true; // Question, commit, picture labels.
        if(i.Opcode==0x32)return i.ByteOffset==0x2F14;
        if(i.Opcode==0x19E)return i.ByteOffset==0x33F0;
        return vm.SavedSlot956(slot)&&(i.Opcode==0x1AE&&i.ByteOffset==0x34C0||Literal(3,0x36CC,17472)); // Only after a successful 19E.
    }
    // In the restore hook, before the first frame. The menu lists and writes the
    // own folder; Thumbnails decides which pictures may be seen. load (970): the host's part of 1A1 for an admitted
    // slot; without it the Load side stays closed.
    internal static void Attach(Sys4CanonicalSession session,Sys4Script save,Sys4DevelopmentSaves956 saves,int drawMode,byte[] index,Action<Sys4Script,Sys4Instruction,int>? load=null)
    {
        if(session==null||save==null||saves==null)throw new ArgumentNullException();
        var vm=session.Core.Vm;Sys4CanonicalLoadCaller736.Validate(save);Sys4CanonicalLoadCaller736.RequireSources(session.Vfs);
        Sys4CanonicalLoadCaller736.ValidateConfirmation(session.Closure[17466].Script);
        vm.AttachNativeSaveListing(new Sys4NativeSaveMetadataListing734(saves.DirectoryPath,Sys4NativeGameAdmission711.FromIndex(index)));
        vm.AttachNativeSaveThumbnail735(Thumbnails(session,saves,drawMode,true));if(load!=null)saves.Ahead974.Watch(vm,save);
        vm.ArmNativeSaveMenu956(save,slot=>slot>=0&&slot<Sys4NativeSaveStore949.SlotCount,session.Adv is {} adv?adv.EventScenarios946.Contains:null);
        var bridge=session.RestoreInputBridge834??throw new InvalidOperationException("Save956 requires the restored production input bridge.");
        Func<int,bool>? loads=null;Func<int,Func<bool>?>? refused=null;
        if(load!=null){loads=slot=>saves.Admission(slot)!=null;refused=slot=>saves.RefusedRow970(vm,slot);}
        bridge.EnableSaveMenu956(vm,save,loads,refused,saves.RefusedSave974);saves.Bind(session);
        vm.ManagedInstruction+=(actual,i)=>{
            if(!ReferenceEquals(actual,save)||!Sys4CanonicalSaveListingGuard.Forbidden(i))return;
            if(!EffectAllowed(vm,actual,i,loads))
                throw new InvalidOperationException("Save956 effect refused: "+i.Opcode.ToString("X")+"@"+i.ByteOffset.ToString("X"));
            if(loads!=null&&LoadSlot(vm,loads) is >=0 and var asked&&Sys4CanonicalLoadCaller736.ConfirmationCallAllowed(vm,i,asked))Sys4CanonicalDeviceStack.PrepareNext971(session); // 971
            if(i.Opcode==0x1A1)load!(actual,i,LoadSlot(vm,loads!));
        };
    }
    // 735: headers only, generated black sources. ownPictures also prepares the
    // header of the files that this session will write itself. 959: a slot whose
    // picture this process wrote from a proved ordinary scene shows it.
    internal static Sys4NativeSaveThumbnail735 Thumbnails(Sys4CanonicalSession session,Sys4DevelopmentSaves956 saves,int drawMode,bool ownPictures)
    {
        string root=saves.DirectoryPath;
        var surfaces=session.Core.Registry.Surfaces;var opaque=new Sys4PreparedCachedImageLoader(surfaces,session.Host);
        var owner=new Sys4NativeSaveThumbnail735(root,drawMode,surfaces,opaque){AllowMissing956=true,Ahead974=saves.Ahead974};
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
