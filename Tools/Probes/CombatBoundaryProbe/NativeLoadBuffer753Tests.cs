using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeLoadBuffer753Tests
{
    internal static void Run(string root,string output)
    {
        const int Budget=64*1024*1024;
        int checks=0,slots=0,records=0;var facts=new List<object>();
        void Check(bool yes,string why){checks++;if(!yes)throw new InvalidDataException("Buffer753: "+why);}
        void Refuse(Action action,string why)
        {try{action();}catch(Exception e)when(e is ArgumentException or InvalidDataException or OverflowException){checks++;return;}throw new InvalidDataException("Missing buffer753refusal: "+why);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();var admission=Sys4NativeGameAdmission711.FromIndex(index);
        uint[] sites={0x4106bd,0x4106d8,0x41073d,0x41078f,0x4107ab,0x4107c7,0x4107ef,0x410822,0x410851,0x41090b,0x41093b,0x410a38,0x410ae7};
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        foreach(string path in Directory.EnumerateFiles(Path.Combine(root,corpus,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(p=>p,StringComparer.Ordinal))
        {
            byte[] file=File.ReadAllBytes(path);string before=Convert.ToHexString(SHA256.HashData(file));
            var document=Sys4NativeSaveContainer710.Read(file,Budget);var slot=Sys4NativeSaveSlot710.Read(document);
            var plan=Sys4NativeLoadBufferPlan753.Prepare(slot,admission,Budget);slots++;records+=slot.RecordCount;
            Check(plan.Copies.Length==sites.Length,"all13directbuffer sites retained");
            for(int i=0;i<sites.Length;i++)Check(plan.Copies[i].Site==sites[i],"numeric call ordering");
            foreach(var copy in plan.Copies)
            {
                Check(copy.Bytes>=0&&copy.Repetitions>=0,"nonnegative admitted counts");
                if(copy.SourceOffset>=0&&copy.Repetitions>0)
                    Check((long)copy.SourceOffset+(copy.Repetitions-1L)*(copy.Site==0x410a38?0x2e5*4:0)+copy.Bytes<=document.Payload.Length,"every repeated source copy within immutable payload");
                if(copy.Destination.StartsWith("bank",StringComparison.Ordinal))
                {
                    int bank=copy.Destination[^1]-'0';long capacity=4*((long)admission.RuntimeBound(bank)+1);
                    Check(copy.Bytes<=capacity,"copy/clear fits suffix independent of random prefix");
                }
                if(copy.Site==0x41073d)Check(copy.Bytes==0&&copy.Repetitions==(long)admission.RuntimeBound(2)+1,"ordinary CString clear copy iszero;length/terminator stores distinct");
                if(copy.Site==0x410a38)Check(copy.Bytes==740&&-1052+copy.Bytes==-312,"stackcopy bytewidth/negativeframe extent");
            }
            var presentation=Sys4NativeSavedPresentation710.Read(slot);
            Check(presentation.Records.Length==slot.RecordCount&&presentation.CopiedRecord.Length==plan.GraphicsCopyBytes,"existing saved graphics reader agrees on complete byte records");
            Check(plan.InlineBytes==0x5718+slot.Cutoff*0x414&&0x8e110L+plan.InlineBytes<=0xa5038,"inline savedframe extent misses earliest named musiccell");
            // Adversarial supplied metadata must refuse before candidate effects.
            int old=slot.BankOffsets[0];slot.BankOffsets[0]=old+4;Refuse(()=>Sys4NativeLoadBufferPlan753.Prepare(slot,admission,Budget),"shifted source bank");slot.BankOffsets[0]=old;
            old=slot.BankCounts[1];slot.BankCounts[1]=int.MaxValue;Refuse(()=>Sys4NativeLoadBufferPlan753.Prepare(slot,admission,Budget),"bank count beyond runtime suffix");slot.BankCounts[1]=old;
            Refuse(()=>Sys4NativeLoadBufferPlan753.Prepare(slot,admission,document.Payload.Length-1),"source allocation budget");
            Refuse(()=>Sys4NativeLoadBufferPlan753.Prepare(slot,admission,-1),"negative budget");
            Check(Sys4NativeLoadBufferPlan753.Prepare(slot,admission,Budget).Copies.Length==13,"refusal does not mutate source or metadata");
            Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)))==before,"original fixture immutable");
            facts.Add(new{fixture=Path.GetRelativePath(root,path),slot.Cutoff,slot.RecordCount,plan.RuntimeBankBytes,plan.StringClearElements,plan.InlineBytes});
        }
        // Independent capacity algebra, including randomprefix extremes. This
        // doesnotassert the native RNGdomain or allocation API behavior.
        foreach(long bound in new long[]{0,1,15,255,65535,1000000})
        foreach(long prefix in new long[]{0,1,32767,65535})
        foreach(int stride in new[]{4,28})
        {
            long allocation=(bound+prefix+1)*stride,alias=prefix*stride;
            Check(alias+(bound+1)*stride==allocation,"suffix ends exactly at requested allocation extent");
            Check(alias+bound*stride<=allocation,"persisted count at runtime maximum remains inside suffix");
        }
        Check(slots==331,"complete retained numbered corpus, no scene resolution or text decoding");
        File.WriteAllText(Path.Combine(output,"buffer753.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,slots,records,facts,
            scope="All331immutable slots/numericbuffer geometry/source-copy and runtime-suffix bounds/13sites/metadata refusal. No nativeheapaddresses/RNGdomain/actualalias/callerpreservation/resourceeffects/B7/sessionadoption/gameplay/performance acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS buffer753: {checks}checks/{slots}slots/{records}records; no adoption.");
    }
}
