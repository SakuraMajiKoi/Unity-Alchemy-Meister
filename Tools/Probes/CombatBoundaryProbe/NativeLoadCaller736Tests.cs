using System.Buffers.Binary;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class NativeLoadCaller736Tests
{
    private sealed class Image(int id):Sys4NativeResolvedImage(id){}
    private sealed class Loader(Sys4NativeSurfaceGeometryRegistry sources):ISys4PreparedNativeSurfaceLoader
    {
        public bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry r)=>ReferenceEquals(r,sources);
        public Sys4NativeResolvedImage Resolve(int n)=>new Image(n);
        public Sys4NativeCreatedSurface Construct(int n,bool d)=>new(()=>{});
        public bool Initialize(Sys4NativeCreatedSurface s,Sys4NativeResolvedImage i,uint k,bool d){s.Geometry.InitializeCreated(1,1,0);return true;}
        public void Bind(int n,Sys4NativeCreatedSurface s){}
        public void Release(Sys4NativeResolvedImage i){}
    }
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool b,string why){checks++;if(!b)throw new InvalidDataException("Caller736: "+why);}
        void Refuse(Action a,string why){try{a();}catch(Exception e)when(e is InvalidOperationException or ArgumentException){checks++;return;}throw new InvalidDataException("Expected refusal: "+why);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var raw=vfs.ResolveNumeric(Sys4CanonicalSaveListingGuard.Save).ReadAllBytes();
        Check(raw.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched/patch/SAVE.BIN"))),"effective/Readable identity");
        var script=Sys4ScriptParser.Parse(raw);Sys4CanonicalLoadCaller736.Validate(script);checks++;
        Sys4CanonicalLoadCaller736.RequireSources(vfs);checks++;
        var choiceBytes=vfs.ResolveNumeric(17466).ReadAllBytes();
        Check(choiceBytes.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/SBUNKI.BIN"))),"effective/Readable SBUNKI identity");
        Sys4CanonicalLoadCaller736.ValidateConfirmation(Sys4ScriptParser.Parse(choiceBytes));checks++;
        Sys4CanonicalLoadCaller736.RequireFixture(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE"));checks++;
        var scratch=Path.Combine(output,"Scratch");Directory.CreateDirectory(scratch);
        //Synthetic one-pixel BMP; original thumbnail pixels never used.
        var bmp=new byte[58];BinaryPrimitives.WriteUInt16LittleEndian(bmp,0x4d42);
        foreach(var p in new[]{(10,54),(14,40),(18,1),(22,1)})BinaryPrimitives.WriteInt32LittleEndian(bmp.AsSpan(p.Item1,4),p.Item2);
        BinaryPrimitives.WriteUInt16LittleEndian(bmp.AsSpan(26,2),1);BinaryPrimitives.WriteUInt16LittleEndian(bmp.AsSpan(28,2),24);
        File.WriteAllBytes(Path.Combine(scratch,"SAVE00.STH"),bmp);
        var sources=new Sys4NativeSurfaceGeometryRegistry(new Sys4NativeGraphicsWaitState());sources.InitializeFreshNativeOwnership();sources.InitializeFreshNativeDescriptors();
        var thumb=new Sys4NativeSaveThumbnail735(scratch,1,sources,new Loader(sources));thumb.Prepare((_,_)=>{});
        var vm=new Sys4Vm();vm.AttachNativeSaveThumbnail735(thumb);
        Check(!vm.TryGetLocalInteger(0x11,out _)&&vm.ReadReplayOperand698(new Sys4Argument(9,0x11))==0,"canonical unwritten local read differs from explicit-write presence query");
        vm.AttachNativeSaveListing(new Sys4NativeSaveMetadataListing734(scratch,Sys4NativeGameAdmission711.FromIndex(vfs.Resolve("SYS4INI.BIN").ReadAllBytes())));
        vm.SetGlobalInteger(0xfd40f,1);vm.SetGlobalInteger(0x4f1,0);vm.SetLocalInteger(0x13b,5);
        Check(!Sys4CanonicalLoadCaller736.LoadContext(vm),"unpublished thumbnail cannot admit slot");
        using(var file=thumb.Open(0)!)Check(thumb.Load(file,5)==0,"synthetic live resource proof");
        Check(Sys4CanonicalLoadCaller736.LoadContext(vm),"proven explicit load context");
        for(int row=-2;row<=37;row++)Check(Sys4CanonicalLoadCaller736.EntryAllowed(vm,row)==(Sys4CanonicalDevelopmentInput.SaveEntryAllowed(row)||row==5),"exact diagnostic entry whitelist");
        Check(script.TryGetInstruction(0x27e0,out var call)&&Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call),"only authored load call admitted");
        Sys4CanonicalLoadCaller736.RequireFixture(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE"),Sys4CanonicalLoadCaller736.SafeMapSlot837);checks++;
        for(int row=-2;row<=37;row++)Check(Sys4CanonicalLoadCaller736.EntryAllowed(vm,row,2)==(Sys4CanonicalDevelopmentInput.SaveEntryAllowed(row)||row==2),"Map profile permits only its selected row plus existing safe controls");
        Check(!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,2),"Map profile rejects still-selected Town row");
        vm.SetLocalInteger(0x13b,2);
        Check(Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,2)&&!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call),"explicit Map call does not broaden default Town profile");
        foreach(var i in script.Instructions.Where(Sys4CanonicalSaveListingGuard.Forbidden))
            Check(Sys4CanonicalLoadCaller736.ConfirmationCallAllowed(vm,i,2)==(i.ByteOffset==0x2674),"Map permits only the same pinned confirmation source/site");
        Sys4CanonicalLoadCaller736.RequireFixture(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE"),Sys4CanonicalLoadCaller736.SafeFieldSlot855);checks++;
        for(int row=-2;row<=37;row++)Check(Sys4CanonicalLoadCaller736.EntryAllowed(vm,row,1)==(Sys4CanonicalDevelopmentInput.SaveEntryAllowed(row)||row==1),"Field profile permits only its selected row plus existing safe controls");
        Check(!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,1),"Field profile refuses still-selected Map row");
        vm.SetLocalInteger(0x13b,1);
        Check(Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,1)&&!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call)&&!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,2),"Field call remains exclusive from Town/Map profiles");
        foreach(var i in script.Instructions.Where(Sys4CanonicalSaveListingGuard.Forbidden))
            Check(Sys4CanonicalLoadCaller736.ConfirmationCallAllowed(vm,i,1)==(i.ByteOffset==0x2674),"Field permits only pinned confirmation child/site");
        vm.SetLocalInteger(0x13b,2);
        Sys4CanonicalLoadCaller736.RequireFixture(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE"),Sys4CanonicalLoadCaller736.SafeWorkshopSlot873);checks++;
        Check(Sys4CanonicalLoadCaller736.Page873(32)==3&&Sys4CanonicalLoadCaller736.Row873(32)==2,"Workshop32 uses source-proven ten-row page mapping");
        Check(!Sys4CanonicalLoadCaller736.EntryAllowed(vm,2,32)&&!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,32),"Workshop row2 denied on page0");
        vm.SetGlobalInteger(0x4f1,3);vm.SetLocalInteger(0x13b,32);
        for(int row=-2;row<=37;row++)Check(Sys4CanonicalLoadCaller736.EntryAllowed(vm,row,32)==(Sys4CanonicalDevelopmentInput.SaveEntryAllowed(row)||row==2),"Workshop page3 admits only row2 plus safe navigation");
        Check(Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,32)&&!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,2)&&!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call),"Workshop page/absolute slot remains exclusive from Map/Town");
        foreach(var i in script.Instructions.Where(Sys4CanonicalSaveListingGuard.Forbidden))
            Check(Sys4CanonicalLoadCaller736.ConfirmationCallAllowed(vm,i,32)==(i.ByteOffset==0x2674),"Workshop permits only pinned confirmation source/site");
        vm.SetLocalInteger(0x13b,2);Check(!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,32),"Workshop refuses row number confused with absolute slot");
        foreach(int page in new[]{-1,0,1,2,4,20}){vm.SetGlobalInteger(0x4f1,page);Check(!Sys4CanonicalLoadCaller736.EntryAllowed(vm,2,32)&&!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,32),"Workshop wrong pages refuse");}
        Sys4CanonicalLoadCaller736.RequireFixture(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE"),Sys4CanonicalLoadCaller736.SafeStorySlot888);checks++;
        Check(Sys4CanonicalLoadCaller736.Page873(66)==6&&Sys4CanonicalLoadCaller736.Row873(66)==6,"selected story66actual page/row mapping");
        vm.SetGlobalInteger(0x4f1,6);vm.SetLocalInteger(0x13b,66);
        for(int row=-2;row<=37;row++)Check(Sys4CanonicalLoadCaller736.EntryAllowed(vm,row,66)==(Sys4CanonicalDevelopmentInput.SaveEntryAllowed(row)||row==6),"story page6admits only its selected row and safe navigation");
        Check(Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,66)&&!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call)&&!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,32),"story absolute66is exclusive from other profiles");
        foreach(var i in script.Instructions.Where(Sys4CanonicalSaveListingGuard.Forbidden))
            Check(Sys4CanonicalLoadCaller736.ConfirmationCallAllowed(vm,i,66)==(i.ByteOffset==0x2674),"story only admits pinned safe confirmation source/site");
        vm.SetLocalInteger(0x13b,6);Check(!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,66),"story row mustnot substitute for absolute slot66");
        foreach(int page in new[]{-1,0,1,3,7,20}){vm.SetGlobalInteger(0x4f1,page);Check(!Sys4CanonicalLoadCaller736.EntryAllowed(vm,6,66)&&!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,66),"story wrong pages refuse");}
        vm.SetGlobalInteger(0x4f1,0);
        // 946: AdmittedSlot837 now bounds the UI row only (0..209). Which slot may
        // load without an inspected admission is the separate PinnedSlot list.
        foreach(int slot in new[]{int.MinValue,-10,-1,210,215,int.MaxValue})
        {
            vm.SetLocalInteger(0x13b,slot);
            Check(!Sys4CanonicalLoadCaller736.AdmittedSlot837(slot)&&!Sys4CanonicalLoadCaller736.LoadContext(vm,slot)&&!Sys4CanonicalLoadCaller736.EntryAllowed(vm,slot,slot)&&!Sys4CanonicalLoadCaller736.EntryAllowed(vm,Sys4CanonicalDevelopmentInput.SaveCancel,slot)&&
                !Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,slot),"out-of-range profile IDs fail closed");
        }
        for(int slot=-5;slot<=215;slot++)
        {
            Check(Sys4CanonicalLoadCaller736.PinnedSlot(slot)==(slot is 0 or 1 or 2 or 5 or 32 or 61 or 66),"exact hash-pinned slot list");
            if(!Sys4CanonicalLoadCaller736.PinnedSlot(slot))Refuse(()=>Sys4CanonicalLoadCaller736.RequireFixture(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE"),slot),"unpinned slot has no hash fixture");
        }
        for(int slot=0;slot<=209;slot++)
        {
            int page=slot/10,row=slot%10;
            vm.SetGlobalInteger(0x4f1,page);vm.SetLocalInteger(0x13b,slot);
            Check(Sys4CanonicalLoadCaller736.EntryAllowed(vm,row,slot)&&!Sys4CanonicalLoadCaller736.EntryAllowed(vm,(row+1)%10,slot)&&Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,slot),"selected slot admits only its own page/row/stored slot");
            vm.SetLocalInteger(0x13b,slot==0?1:slot-1);Check(!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,slot),"another stored slot refuses the selected call");
            vm.SetGlobalInteger(0x4f1,(page+1)%21);vm.SetLocalInteger(0x13b,slot);
            Check(!Sys4CanonicalLoadCaller736.EntryAllowed(vm,row,slot)&&!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,slot),"another page refuses the selected row/call");
        }
        vm.SetGlobalInteger(0x4f1,0);
        Sys4CanonicalLoadCaller736.RequireFixture(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE"),Sys4CanonicalStoryRequest916.Slot);checks++;
        vm.SetLocalInteger(0x13b,Sys4CanonicalStoryRequest916.Slot);
        Check(Sys4CanonicalLoadCaller736.EntryAllowed(vm,0,0)&&Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,0),"hash-pinned original00firstpage/firstrow actual absolute0 admitted only in its profile");
        Check(!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,66)&&!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,61),"original00profile cannot use story66or61caller");
        vm.SetGlobalInteger(0x4f1,1);Check(!Sys4CanonicalLoadCaller736.EntryAllowed(vm,2,2)&&!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call,2),"Map other page refused");vm.SetGlobalInteger(0x4f1,0);
        vm.SetLocalInteger(0x13b,5);
        foreach(var i in script.Instructions.Where(Sys4CanonicalSaveListingGuard.Forbidden))
            Check(Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,i)==ReferenceEquals(i,call),"other commit/write/child/effect sites remain denied");
        foreach(var i in script.Instructions.Where(Sys4CanonicalSaveListingGuard.Forbidden))
            Check(Sys4CanonicalLoadCaller736.ConfirmationCallAllowed(vm,i)==(i.ByteOffset==0x2674),"only pinned safe load confirmation child admitted");
        foreach(var value in new[]{-1,0,2}){vm.SetGlobalInteger(0xfd40f,value);Check(!Sys4CanonicalLoadCaller736.EntryAllowed(vm,5)&&!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call),"wrongmode refuses row/call");}
        vm.SetGlobalInteger(0xfd40f,1);
        foreach(var value in new[]{-1,1,20}){vm.SetGlobalInteger(0x4f1,value);Check(!Sys4CanonicalLoadCaller736.EntryAllowed(vm,5)&&!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call),"otherpage refuses safe row/call");}
        vm.SetGlobalInteger(0x4f1,0);
        foreach(var value in new[]{0,4,6,209}){vm.SetLocalInteger(0x13b,value);Check(!Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,call),"other storedslot refusescall");}
        var device=new Sys4NativeDeviceInput(false,false);var input=new Sys4CanonicalDevelopmentInput(device);
        Check(!input.SaveInputBound736,"fresh guard is not implicitlybound");
        Refuse(()=>input.EnableGuardedLoadSelection736(vm,script),"unbound diagnostic cannotenable");
        var field=Sys4ScriptParser.Parse(vfs.ResolveNumeric(17735).ReadAllBytes());input.EnableFieldGuard(vm,field);input.EnableSaveListing(script);
        Check(input.SaveInputBound736,"explicit early binding");input.EnableGuardedLoadSelection736(vm,script);checks++;
        Refuse(()=>input.EnableGuardedLoadSelection736(vm,script,2),"one input owner cannot switch admitted slots after binding");
        Refuse(()=>input.EnableGuardedLoadSelection736(new Sys4Vm(),script),"foreignVM");
        Refuse(()=>input.EnableGuardedLoadSelection736(vm,field),"foreignscript");
        string code=File.ReadAllText(Path.Combine(root,"Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs"));
        Check(code.IndexOf("input.EnableFieldGuard(vm,field);",StringComparison.Ordinal)<code.IndexOf("input.EnableSaveListing(save);",StringComparison.Ordinal)&&code.IndexOf("input.EnableSaveListing(save);",StringComparison.Ordinal)<code.IndexOf("controller=new CanonicalFieldInitialization642",StringComparison.Ordinal),"earlybinding before anyroute controller/input");
        var mutant=new Sys4Script(script.Header,script.Instructions.Where(i=>i.ByteOffset!=0x2d28).ToArray(),script.InstructionDataEnd);
        Refuse(()=>Sys4CanonicalLoadCaller736.Validate(mutant),"changed load caller refuses");
        File.WriteAllText(Path.Combine(output,"caller736.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,scope="Effective caller/fixture pin;exactmode/page/slot/effect whitelist and early sameowner binding. Synthetic resource only;no runtime1A1execution/adoption or gameplay."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS caller736: {checks} checks; exact guarded caller and input ownership.");
    }
}
