using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeSharedStartup767Tests
{
    internal static void Run(string root,string output)
    {
        const int Budget=64*1024*1024;int checks=0;var facts=new List<object>();
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Shared767: "+why);}
        void Refuse(Action action,string why)
        {try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException){checks++;return;}throw new InvalidDataException("Shared767 missing refusal: "+why);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var game=Sys4NativeGameAdmission711.FromIndex(vfs.Resolve("SYS4INI.BIN").ReadAllBytes()).GameIdentity.ToArray();
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        {
            var primaryPath=Path.Combine(root,corpus,"SAVE/SAVE.DAT");var backupPath=Path.Combine(root,corpus,"SAVE/SAVE.BAK");
            var primary=File.ReadAllBytes(primaryPath);var backup=File.ReadAllBytes(backupPath);
            foreach(bool fallback in new[]{false,true})
            {
                var chosen=fallback?backup:primary;string hash=Convert.ToHexString(SHA256.HashData(chosen)).ToLowerInvariant();
                var raw=Sys4NativeShared710.Read(Sys4NativeSaveContainer710.Read(chosen,Budget),game);
                var packet=Sys4NativeSharedStartup767.Prepare(fallback?null:primary,backup,game,Budget,Budget,Budget);
                Check(packet.Source==(fallback?Sys4NativeSharedStartup767.SelectedSource.Backup:Sys4NativeSharedStartup767.SelectedSource.Primary)&&packet.RequiresBackupRefresh==!fallback,"native primary/backup selection and explicit pending effect");
                Check(packet.SourceSha256==hash&&packet.IntegerCount==raw.Integers.Length&&packet.StringCount==raw.Strings.Length,"authentic selected input identity and full map counts");
                packet.RequireIdentity(game);checks++;
                var vm=new Sys4Vm();vm.SetGlobalInteger(7,123);vm.SetGlobalString(8,"synthetic sentinel");vm.BindNativeSharedStartup767(packet);
                Check(vm.NativeSharedStartupBound767&&vm.NativeSharedIntegerCount762==raw.Integers.Length&&vm.NativeSharedStringCount762==raw.Strings.Length,"same canonical map owners populated before root");
                Check(vm.TryGetGlobalInteger(7,out var sentinel)&&sentinel==123&&vm.TryGetGlobalString(8,out var text)&&text=="synthetic sentinel","numbered globals untouched");
                foreach(var entry in raw.Integers)
                {
                    uint address=uint.Parse(Encoding.ASCII.GetString(entry.Key.Span.Slice(1)),System.Globalization.NumberStyles.HexNumber);
                    Check(vm.TryReadNativeSharedInteger762(address,out var actual)&&unchecked((uint)actual)==entry.Value,"all authentic integer DWORDs equal independent raw records");
                }
                foreach(var entry in raw.Strings)
                {
                    uint address=uint.Parse(Encoding.ASCII.GetString(entry.Key.Span.Slice(1)),System.Globalization.NumberStyles.HexNumber);
                    Check(vm.TryReadNativeSharedString762(address,out var actual)&&Sys4TextEncoding.ShiftJis.GetBytes(actual).AsSpan().SequenceEqual(entry.Value.Span),"all authentic string bytes retained without exposure");
                }
                Refuse(()=>vm.BindNativeSharedStartup767(packet),"one-shot binding");
                facts.Add(new{corpus,fallback,hash,integers=packet.IntegerCount,strings=packet.StringCount});
            }
            Check(File.ReadAllBytes(primaryPath).AsSpan().SequenceEqual(primary)&&File.ReadAllBytes(backupPath).AsSpan().SequenceEqual(backup),"immutable source and backup unchanged");
        }
        byte[] id=new byte[256];id[0]=(byte)'X';
        var ints=new Dictionary<uint,int>{{0,0},{7,int.MinValue},{uint.MaxValue,-1}};
        var strings=new Dictionary<uint,byte[]>{{8,Encoding.ASCII.GetBytes("synthetic767")},{uint.MaxValue,Array.Empty<byte>()}};
        byte[] file=Frame(Payload(ints,strings),id);
        Sys4NativeSharedStartup767 Prepare(byte[]? first,byte[]? second=null,int maps=Budget)=>Sys4NativeSharedStartup767.Prepare(first,second,id,Budget,Budget,maps);
        var prepared=Prepare(file);var original=(byte[])file.Clone();Array.Fill(file,(byte)0);
        var fresh=new Sys4Vm();fresh.BindNativeSharedStartup767(prepared);
        Check(fresh.TryReadNativeSharedInteger762(0,out var zero)&&zero==0&&fresh.TryReadNativeSharedInteger762(uint.MaxValue,out var signed)&&signed==-1,"explicit zero and full unsigned address/signed DWORD");
        Check(fresh.TryReadNativeSharedString762(8,out var value)&&value=="synthetic767","input mutation cannot change prepared immutable packet");
        var other=new Sys4Vm();other.BindNativeSharedStartup767(prepared);fresh.SetCurrentDataInteger(7,71);
        Check(other.TryReadNativeSharedInteger762(7,out var minimum)&&minimum==int.MinValue,"fresh VMs and prepared packet do not alias");
        var rejected=new Sys4Vm();rejected.SetCurrentDataInteger(1,9);Refuse(()=>rejected.BindNativeSharedStartup767(prepared),"nonempty map refused");
        Check(rejected.NativeSharedIntegerCount762==1&&!rejected.NativeSharedStartupBound767,"preflight refusal preserves existing map");
        var rawHeader=new byte[60];"SYS4433"u8.CopyTo(rawHeader);rawHeader[0x20]=0x1c; // Existing712 synthetic SYS4 header fixture.
        var script=new Sys4Script(Sys4Header.Parse(rawHeader),new[]{
            new Sys4Instruction(60,0x1a3,"synthetic integer restore",new[]{new Sys4Argument(3,7)}),
            new Sys4Instruction(72,0x1aa,"synthetic string restore",new[]{new Sys4Argument(5,8)}),
            new Sys4Instruction(84,2,"synthetic return",Array.Empty<Sys4Argument>())},88);
        var started=new Sys4Vm();started.StartRootScript(script,"synthetic767");Refuse(()=>started.BindNativeSharedStartup767(prepared),"started VM refused even before first frame");
        var foreignTarget=new Sys4Vm();Exception? foreign=null;var thread=new Thread(()=>{try{foreignTarget.BindNativeSharedStartup767(prepared);}catch(Exception e){foreign=e;}});thread.Start();thread.Join();
        Check(foreign is InvalidOperationException&&!foreignTarget.NativeSharedStartupBound767&&foreignTarget.NativeSharedIntegerCount762==0,"foreign thread refused without mutation");
        other.StartRootScript(script,"synthetic767");other.StepFrame();
        Check(other.TryGetGlobalInteger(7,out minimum)&&minimum==int.MinValue&&other.TryGetGlobalString(8,out value)&&value=="synthetic767","actual1A3/1AA consumers restore from imported same owners");
        Check(other.CurrentDataRestoreCount==1&&other.CurrentDataStringRestoreCount==1,"authored consumer counters");
        Refuse(()=>other.BindNativeSharedStartup767(prepared),"post-execution rebind refused");
        var failedCrc=(byte[])original.Clone();failedCrc[^1]^=1;
        Refuse(()=>Prepare(failedCrc,original),"failed supplied primary refuses until native decode-failure classification is proved");
        Refuse(()=>Prepare(failedCrc,failedCrc),"both invalid inputs refuse");Refuse(()=>Prepare(null),"both absent inputs refuse");
        Refuse(()=>Prepare(original,null,0),"whole logical map budget");
        var wrong=(byte[])id.Clone();wrong[0]=(byte)'Y';Refuse(()=>prepared.RequireIdentity(wrong),"runtime game identity mismatch");
        Refuse(()=>Sys4NativeSharedStartup767.Prepare(original,null,id,original.Length-1,Budget,Budget),"input-byte budget");
        Refuse(()=>Sys4NativeSharedStartup767.Prepare(original,null,id,Budget,8,Budget),"expanded-byte budget");
        var unsupportedVersion=(byte[])original.Clone();BinaryPrimitives.WriteUInt32LittleEndian(unsupportedVersion.AsSpan(0x11c,4),4);
        Refuse(()=>Prepare(unsupportedVersion,original),"unsupported primary version is not a native fallback decision");
        foreach(var invalid in new[]{new byte[]{0x81},new byte[]{0x81,0x30}})
        {
            var bad=Frame(Payload(ints,new Dictionary<uint,byte[]>{{8,invalid}}),id);
            Refuse(()=>Prepare(bad,original),"unsupported canonical encoding must not choose backup after native decode success");
        }
        var empty=Prepare(Frame(Payload(new(),new()),id),null,0);var emptyVm=new Sys4Vm();emptyVm.BindNativeSharedStartup767(empty);
        Check(emptyVm.NativeSharedStartupBound767&&emptyVm.NativeSharedIntegerCount762==0&&emptyVm.NativeSharedStringCount762==0,"empty admitted map is still one-shot");
        Refuse(()=>emptyVm.BindNativeSharedStartup767(empty),"empty map cannot bypass one-shot gate");
        File.WriteAllText(Path.Combine(output,"shared767.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,facts,scope="Four authentic shared inputs using effective S4IC identity, immutable fresh canonical owners, strict byte-exact strings, native source selection and synthetic1A3/1AA consumers. No full native lifecycle, catalog/RT/config/backup commit/Unity/adoption/resumed-gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS shared767 {checks} checks; four immutable authentic inputs; fresh shared-map component only.");
    }

    private static byte[] Payload(Dictionary<uint,int> integers,Dictionary<uint,byte[]> strings)
    {
        using var stream=new MemoryStream();using var w=new BinaryWriter(stream);w.Write(0u);w.Write((uint)integers.Count);
        foreach(var p in integers){var key=Encoding.ASCII.GetBytes(((char)3)+p.Key.ToString("x8"));w.Write(key);w.Write(new byte[12-key.Length]);w.Write(p.Value);}
        using var blob=new MemoryStream();foreach(var p in strings){blob.Write(Encoding.ASCII.GetBytes(((char)5)+p.Key.ToString("x8")));blob.WriteByte(0);blob.Write(p.Value);blob.WriteByte(0);}
        while((blob.Length&3)!=0)blob.WriteByte(0);w.Write((uint)strings.Count);w.Write((uint)(blob.Length/4));w.Write(blob.ToArray());w.Write(new byte[1024]);w.Write(0u);w.Write(0u);return stream.ToArray();
    }
    // Synthetic raw (uncompressed) framing with independent bitwise CRC loops.
    // Test-only, no native/shipping writer and no original output destination.
    private static byte[] Frame(byte[] payload,byte[] identity)
    {
        static uint Crc(byte[] bytes,bool reflected){uint c=uint.MaxValue;foreach(byte b in bytes){c^=reflected?b:(uint)b<<24;for(int bit=0;bit<8;bit++)c=reflected?((c&1)!=0?(c>>1)^0xedb88320:c>>1):((c&0x80000000)!=0?(c<<1)^0x04c11db7:c<<1);}return ~c;}
        static void Put(byte[] b,int at,uint n)=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(at,4),n);
        var expanded=new byte[payload.Length+8];payload.CopyTo(expanded,8);Put(expanded,0,Crc(payload,false));Put(expanded,4,Crc(payload,true));
        var transport=new byte[12+expanded.Length];Put(transport,0,(uint)expanded.Length);Put(transport,4,(uint)expanded.Length);Put(transport,8,(uint)expanded.Length);expanded.CopyTo(transport,12);
        var encoded=new byte[transport.Length*2];uint xor=0,divisorState=1;
        for(int i=0,j=0;i<transport.Length;i+=4,j+=8){uint word=BinaryPrimitives.ReadUInt32LittleEndian(transport.AsSpan(i,4))^xor,divisor=divisorState&0xffff;Put(encoded,j,(word>>16)*divisor);Put(encoded,j+4,(word&0xffff)*divisor);xor=unchecked(xor+0x0b0b0b0b);divisorState=unchecked(divisorState+0xb02);}
        var file=new byte[0x138+encoded.Length];Put(file,0,0x44533453);identity.CopyTo(file,8);Put(file,0x11c,3);Put(file,0x120,20);Put(file,0x124,(uint)(encoded.Length/4));Put(file,0x128,Crc(encoded,false));Put(file,0x12c,Crc(encoded,true));Put(file,0x134,1);encoded.CopyTo(file,0x138);return file;
    }
}
