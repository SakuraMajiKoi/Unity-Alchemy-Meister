using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Vfs;

internal static class NativeSaveListing734Tests
{
    internal static void Run(string root,string output)
    {
        int checks=0,slots=0;var pins=new List<object>();
        void Check(bool yes,string why){checks++;if(!yes)throw new InvalidDataException("Listing734: "+why);}
        void Refuse(Action action,string why)
        {try{action();}catch(Exception e)when(e is InvalidOperationException or NotSupportedException or ArgumentException){checks++;return;}throw new InvalidDataException("Expected refusal "+why);}
        string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();var admission=Sys4NativeGameAdmission711.FromIndex(index);
        byte[] save=vfs.ResolveNumeric(Sys4CanonicalSaveListingGuard.Save).ReadAllBytes();
        byte[] readable=File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched/patch/SAVE.BIN"));
        Check(save.AsSpan().SequenceEqual(readable),"effective/Readable SAVE identity before using call site");
        var source=Sys4ScriptParser.Parse(save);Check(source.TryGetInstruction(0x517c,out var authentic)&&authentic.Opcode==0x1a0,"authentic page refresh listing site");
        byte[] title=vfs.Resolve("TITLE.BIN").ReadAllBytes();
        byte[] titleReference=File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched/patch/TITLE.bin"));
        Check(title.AsSpan().SequenceEqual(titleReference),"effective/Readable TITLE identity");
        CanonicalTitleLoad734.ValidateSource(Sys4ScriptParser.Parse(title));checks++;
        // Relocate only the authentic listing operands to a pure VM entry; no
        // menu/bootstrap execution or UI/pixel acceptance is inferred.
        Check(authentic.Argument(1).Type==9,"authored slot uses direct local integer");
        var op=new Sys4Instruction(60,0x1a0,"native-slot-listing",authentic.Arguments.ToArray());
        var script=new Sys4Script(source.Header,new[]{op,new Sys4Instruction(136,2,"return",Array.Empty<Sys4Argument>())},140);
        Sys4Vm Execute(ISys4NativeSaveListing owner,int slot,Sys4Script? selected=null)
        {
            var vm=new Sys4Vm();vm.AttachNativeSaveListing(owner);
            vm.SetLocalInteger(authentic.Argument(1).RawValue,slot);
            foreach(var a in authentic.Arguments.Where((_,n)=>n!=1))
                if(a.Type==9)vm.SetLocalInteger(a.RawValue,-7);else if(a.Type==3)vm.SetGlobalInteger(a.RawValue,-7);else throw new InvalidDataException("Unexpected authored destination");
            var t=vm.Run(selected??script);
            Check(t.StopReason==Sys4VmStopReason.Completed&&vm.EntryControlState.Progress==0x13,"actual VM listing dispatch and marker");return vm;
        }
        int Read(Sys4Vm vm,Sys4Argument a)
        {bool yes=a.Type==9?vm.TryGetLocalInteger(a.RawValue,out int n):vm.TryGetGlobalInteger(a.RawValue,out n);Check(yes,"defined output");return n;}
        byte[]? seed=null;
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        {
            var owner=new Sys4NativeSaveMetadataListing734(Path.Combine(root,corpus,"SAVE"),admission);
            foreach(string path in Directory.EnumerateFiles(Path.Combine(root,corpus,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(p=>p,StringComparer.Ordinal))
            {
                byte[] file=File.ReadAllBytes(path);seed??=file;
                int number=int.Parse(Path.GetFileNameWithoutExtension(path).AsSpan(4),System.Globalization.CultureInfo.InvariantCulture);
                long before=owner.HeaderBytesRead;var vm=Execute(owner,number);
                Check(owner.HeaderBytesRead-before==0x124,"exact fixed header read; no payload/trailer/STH");
                Check(Read(vm,authentic.Argument(0))==0,"original valid slot status");
                int[] offsets={0x108,0x10a,0x10e,0x110,0x112,0x114};
                for(int n=0;n<6;n++)Check(Read(vm,authentic.Argument(n+2))==BinaryPrimitives.ReadUInt16LittleEndian(file.AsSpan(offsets[n],2)),"unsigned raw SYSTEMTIME output");
                Check(Read(vm,authentic.Argument(8))==BinaryPrimitives.ReadInt32LittleEndian(file.AsSpan(0x118,4)),"raw signed playtime DWORD");
                Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(file),"original DAT remains immutable");
                pins.Add(new{path=Path.GetRelativePath(root,path),sha256=Hash(file),slot=number});slots++;
            }
            Check(owner.Queries==(corpus.EndsWith("InputsA",StringComparison.Ordinal)?179:152),"all slot queries counted");
        }
        if(seed==null)throw new InvalidDataException("Missing original header fixture");
        var scratch=Path.Combine(output,"Scratch");Directory.CreateDirectory(scratch);
        var listing=new Sys4NativeSaveMetadataListing734(scratch,admission);
        void Failure(int status,string why)
        {
            var vm=Execute(listing,0);Check(Read(vm,authentic.Argument(0))==status,why);
            for(int n=2;n<9;n++)Check(Read(vm,authentic.Argument(n))==-7,"failure leaves all metadata outputs untouched");
        }
        Failure(1,"missing file");
        Directory.CreateDirectory(Path.Combine(scratch,"SAVE00.DAT"));Failure(1,"directory open failure");
        // Keep directory fixture; use a separate scratch root for actual files.
        scratch=Path.Combine(output,"ScratchFiles");Directory.CreateDirectory(scratch);listing=new(scratch,admission);
        string target=Path.Combine(scratch,"SAVE00.DAT");
        foreach(int size in new[]{0,1,0x107,0x123}){File.WriteAllBytes(target,seed.AsSpan(0,size).ToArray());Failure(2,"short fixed header");}
        var header=seed.AsSpan(0,0x124).ToArray();
        header[0]=0;File.WriteAllBytes(target,header);Failure(2,"wrong source-family magic");
        header=seed.AsSpan(0,0x124).ToArray();header[8]^=1;File.WriteAllBytes(target,header);Failure(2,"wrong game identity");
        header=seed.AsSpan(0,0x124).ToArray();header.AsSpan(8,0x100).Fill(1);File.WriteAllBytes(target,header);Failure(2,"unterminated identity refused");
        header=seed.AsSpan(0,0x124).ToArray();
        for(int n=0;n<8;n++)BinaryPrimitives.WriteUInt16LittleEndian(header.AsSpan(0x108+n*2,2),unchecked((ushort)(0xfff0+n)));
        BinaryPrimitives.WriteInt32LittleEndian(header.AsSpan(0x118,4),int.MinValue);
        header.AsSpan(4,4).Fill(0xfe);header.AsSpan(0x11c,8).Fill(0xff);File.WriteAllBytes(target,header);
        var raw=Execute(listing,0);
        Check(Read(raw,authentic.Argument(0))==0,"header listing does not require DAT body, transport CRC, compatibility word or admitted load version");
        int[] expected={65520,65521,65523,65524,65525,65526,int.MinValue};
        for(int n=0;n<7;n++)Check(Read(raw,authentic.Argument(n+2))==expected[n],"no calendar normalization, day-of-week/milliseconds skip, raw signed duration");
        using(var locked=new FileStream(target,FileMode.Open,FileAccess.Read,FileShare.None))Failure(1,"share0 open failure");
        // All outputs alias: native writes3..9 then status1, so final cell is0.
        var aliasArgs=Enumerable.Repeat(new Sys4Argument(3,1),9).ToArray();aliasArgs[1]=new Sys4Argument(0,0);
        var aliases=new Sys4Script(source.Header,new[]{new Sys4Instruction(60,0x1a0,"alias-listing",aliasArgs),new Sys4Instruction(136,2,"return",Array.Empty<Sys4Argument>())},140);
        var aliased=Execute(listing,0,aliases);Check(aliased.TryGetGlobalInteger(1,out int value)&&value==0,"status output last for aliased destinations");
        Refuse(()=>new Sys4NativeSlotMetadata734(1).Field(0),"failed result fields stay undefined");
        string missing=Path.Combine(output,"MissingRoot");Refuse(()=>new Sys4NativeSaveMetadataListing734(missing,admission).ReadSlotStatus(0),"no root creation");Check(!Directory.Exists(missing),"root remains absent");
        // The established default profile still refuses existing files.
        Refuse(()=>new Sys4NativeSaveListing(scratch).ReadSlotStatus(0),"default663 listing admission unchanged");
        File.WriteAllText(Path.Combine(output,"listing734.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,slots,pins,
            saveSha256=Hash(save),scope="Header-only opt-in owner and actual VM1A0 dispatch using effective SAVE operands. Native output ordering/alias/failure fields;331immutable original DATs. No STH/scene/text/audio, menu runtime, load callback, adoption, gameplay or performance acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS listing734: {checks} checks/{slots} original headers; actual VM outputs, no load/adoption.");
    }
}
