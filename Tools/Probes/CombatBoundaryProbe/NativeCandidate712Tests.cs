using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeCandidate712Tests
{
    internal static void Run(string workspace,string output)
    {
        const int ByteBudget=64*1024*1024; // Probe safety limit, not native capacity.
        Directory.CreateDirectory(output);
        int checks=0;
        void Check(bool ok,string name){if(!ok)throw new InvalidDataException("NativeCandidate712: "+name);checks++;}
        void Refuse(Action action,string name)
        {try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){checks++;return;}throw new InvalidDataException("NativeCandidate712 expected refusal: "+name);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(workspace,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        byte[] sourceIndex=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();
        var admission=Sys4NativeGameAdmission711.FromIndex(sourceIndex);
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var comparisonCodec=Encoding.GetEncoding(932);
        Check(Sys4TextEncoding.ShiftJis.GetType().FullName=="I18N.CJK.CP932","actual runtime codec type");
        var raw=new byte[60];"SYS4433"u8.CopyTo(raw);raw[0x20]=0x1c;
        var dummy=new Sys4Script(Sys4Header.Parse(raw),new[]{new Sys4Instruction(60,2,"owned return",Array.Empty<Sys4Argument>())},64);
        var active=new Sys4Vm{UseNativeIntegerKernel=false};active.SetGlobalInteger(0,172);active.SetGlobalString(0,"owned-active");
        Check(!active.NativeSaveCandidateIncomplete712,"ordinary constructor stays executable");
        active.StartRootScript(dummy,"OWNED-NORMAL712.BIN");active.StepFrame(1);
        Check(active.FrameCount==1,"normal StepFrame still enters");
        var resumeProbe=new Sys4Vm{UseNativeIntegerKernel=false};
        var probeScript=new Sys4Script(Sys4Header.Parse(raw),new[]{new Sys4Instruction(60,0xae,"owned resume probe",Array.Empty<Sys4Argument>()),new Sys4Instruction(64,2,"owned return",Array.Empty<Sys4Argument>())},68);
        resumeProbe.StartRootScript(probeScript,"OWNED-RESUME712.BIN");resumeProbe.StepFrame(1);
        Check(resumeProbe.EntryControlState.Progress==1&&resumeProbe.ControlTransferState.ResumeProbeCount==1,"native AE unconditional progress marker before load test");
        var rows=new List<object>();
        foreach(var relative in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        {
            int count=0;
            foreach(var file in Directory.EnumerateFiles(Path.Combine(workspace,relative,"SAVE"))
                .Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(x=>x,StringComparer.Ordinal))
            {
                byte[] bytes=File.ReadAllBytes(file);var doc=Sys4NativeSaveContainer710.Read(bytes,ByteBudget);var slot=Sys4NativeSaveSlot710.Read(doc);
                var candidate=Sys4Vm.CreateNativeSaveCandidate712(slot,admission,ByteBudget/4,ByteBudget/4,ByteBudget);
                Check(candidate.NativeSaveCandidateIncomplete712&&candidate.FrameCount==0,"fresh candidate incomplete before publication");
                bool integersMatch=true;int integerCount=checked((int)admission.RuntimeBound(0)+1);
                for(uint i=0;i<(uint)integerCount;i++)
                {
                    int expected=i<(uint)slot.BankCounts[0]?BinaryPrimitives.ReadInt32LittleEndian(doc.Payload.Span.Slice(slot.BankOffsets[0]+(int)i*4,4)):0;
                    if(!candidate.TryGetGlobalInteger(i,out int value)||value!=expected){integersMatch=false;break;}
                }
                Check(integersMatch&&!candidate.TryGetGlobalInteger((uint)integerCount,out _),"all canonical integer values known exactly within native bound");
                bool floatsMatch=true;int floatCount=checked((int)admission.RuntimeBound(1)+1);
                for(uint i=0;i<(uint)floatCount;i++)
                {
                    int bits=i<(uint)slot.BankCounts[1]?BinaryPrimitives.ReadInt32LittleEndian(doc.Payload.Span.Slice(slot.BankOffsets[1]+(int)i*4,4)):0;
                    floatsMatch&=candidate.TryGetGlobalFloat(i,out float value)&&BitConverter.SingleToInt32Bits(value)==bits;
                }
                Check(floatsMatch&&!candidate.TryGetGlobalFloat((uint)floatCount,out _),"all canonical float bits and boundary");
                int cursor=0;bool stringsMatch=true;int stringCount=checked((int)admission.RuntimeBound(2)+1);
                for(uint i=0;i<(uint)stringCount;i++)
                {
                    if(!candidate.TryGetGlobalString(i,out string text)){stringsMatch=false;break;}
                    if(i<(uint)slot.BankCounts[2])
                    {
                        var remaining=slot.OpaqueStrings.Span.Slice(cursor);int length=remaining.IndexOf((byte)0);
                        var expected=remaining.Slice(0,length);
                        stringsMatch&=Sys4TextEncoding.ShiftJis.GetBytes(text).AsSpan().SequenceEqual(expected)&&comparisonCodec.GetBytes(text).AsSpan().SequenceEqual(expected);
                        cursor+=length+1;
                    }
                    else stringsMatch&=text.Length==0;
                }
                Check(stringsMatch&&!candidate.TryGetGlobalString((uint)stringCount,out _),"actual Unity codec and host codec both preserve all canonical string bytes");
                Refuse(()=>candidate.StepFrame(),"candidate cannot execute before root binding");
                int before=0;candidate.BeforeInstruction+=_=>before++;
                candidate.StartRootScript(dummy,"OWNED-CANDIDATE712.BIN");
                Refuse(()=>candidate.StepFrame(1),"candidate cannot execute after root binding");
                Check(candidate.FrameCount==0&&before==0,"candidate guard precedes frame and instruction publication");
                if(count==0)
                {
                    var other=Sys4Vm.CreateNativeSaveCandidate712(slot,admission,ByteBudget/4,ByteBudget/4,ByteBudget);
                    other.TryGetGlobalInteger(0,out int oldInteger);other.TryGetGlobalString(0,out string oldString);other.TryGetGlobalFloat(0,out float oldFloat);
                    candidate.SetGlobalInteger(0,~oldInteger);candidate.SetGlobalString(0,"owned-mutated");candidate.SetGlobalFloat(0,17.25f);
                    Check(other.TryGetGlobalInteger(0,out int unchangedInteger)&&unchangedInteger==oldInteger&&other.TryGetGlobalString(0,out string unchangedString)&&unchangedString==oldString&&other.TryGetGlobalFloat(0,out float unchangedFloat)&&BitConverter.SingleToInt32Bits(unchangedFloat)==BitConverter.SingleToInt32Bits(oldFloat),"all joined canonical owners independent");
                    Refuse(()=>Sys4Vm.CreateNativeSaveCandidate712(slot,admission,integerCount-1,ByteBudget/4,ByteBudget),"integer budget refuses before candidate publication");
                    Refuse(()=>Sys4Vm.CreateNativeSaveCandidate712(slot,admission,ByteBudget/4,0,ByteBudget),"other bank budget refuses");
                    var mutated=new byte[doc.Payload.Length+8];doc.Payload.Span.CopyTo(mutated.AsSpan(8));
                    BinaryPrimitives.WriteUInt32LittleEndian(mutated.AsSpan(slot.BankOffsets[3]+8,4),0x12345678);
                    var pointerSlot=Sys4NativeSaveSlot710.Read(new(doc.Header.ToArray(),mutated,Array.Empty<byte>(),3,20));
                    Refuse(()=>Sys4Vm.CreateNativeSaveCandidate712(pointerSlot,admission,ByteBudget/4,ByteBudget/4,ByteBudget),"non-null pointer refuses before VM allocation");
                    doc.Payload.Span.CopyTo(mutated.AsSpan(8));
                    // Owned malformed CP932 lead byte immediately before NUL.
                    // Both strict exceptions and non-roundtripping fallback
                    // must refuse; no decoded diagnostic text is inspected.
                    mutated[slot.BankOffsets[2]+8]=0x81;mutated[slot.BankOffsets[2]+9]=0;
                    var textSlot=Sys4NativeSaveSlot710.Read(new(doc.Header.ToArray(),mutated,Array.Empty<byte>(),3,20));
                    Refuse(()=>Sys4Vm.CreateNativeSaveCandidate712(textSlot,admission,ByteBudget/4,ByteBudget/4,ByteBudget),"actual runtime codec refuses lossy malformed bytes");
                }
                Check(active.TryGetGlobalInteger(0,out int untouchedInteger)&&untouchedInteger==172&&active.TryGetGlobalString(0,out string untouchedString)&&untouchedString=="owned-active"&&active.FrameCount==1,"existing VM unaffected");
                Check(File.ReadAllBytes(file).AsSpan().SequenceEqual(bytes),"immutable source unchanged");
                count++;
            }
            Check(count>0,"nonempty immutable corpus");rows.Add(new{corpus=relative,slots=count});
        }
        var result=new{status="PASS_SCOPED",checks,corpora=rows,sourceIndexSha256=Convert.ToHexString(SHA256.HashData(sourceIndex)),runtimeCodec=Sys4TextEncoding.ShiftJis.GetType().FullName,runtimeCodecAssembly=typeof(I18N.CJK.CP932).Assembly.GetName().FullName,scope="Fresh actual canonical VM global owners; every saved/runtime-tail integer,float,string and exact existing Unity I18N CP932 byte projection verified independently from raw payload. Candidate execution blocked before any frame/event even after root binding; active VM and immutable inputs unchanged. No loaded frame/manager/resource/input/audio/session adoption, no rendered2s proof."};
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS NativeCandidate712 checks={checks}; no runtime adoption");
    }
}
