using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class StartupConfigurationTests
{
    internal static void Run(string output)
    {
        var vm=new Sys4Vm();vm.SetGlobalInteger(0x321D,1);vm.SetCurrentDataInteger(0x321D,1);
        vm.SetGlobalInteger(0,999);vm.SetGlobalString(0x279,"synthetic-font");
        vm.ApplyPreferenceGlobalDataSnapshot(new Sys4GlobalDataSnapshot(new Dictionary<uint,int>(),
            new Dictionary<uint,float>(),new Dictionary<uint,string>{{0x279,"synthetic-font"}}));
        vm.AudioState.TrySetNativeVolumeBank(2,2500);vm.InputState.TrySetNativeBinding(0,13);
        var snapshot=WorkspaceStartupConfiguration.Capture(vm);
        vm.SetGlobalInteger(0x321D,0);vm.SetGlobalString(0x279,"changed");
        using var stream=new MemoryStream();
        using(var writer=new BinaryWriter(stream,System.Text.Encoding.UTF8,true))snapshot.Write(writer);
        var bytes=stream.ToArray();stream.Position=0;
        WorkspaceStartupConfiguration decoded;
        using(var reader=new BinaryReader(stream,System.Text.Encoding.UTF8,true))decoded=WorkspaceStartupConfiguration.Read(reader);
        if(stream.Position!=stream.Length)throw new InvalidOperationException("Startup config did not consume its typed payload");
        var copy=new Sys4Vm();decoded.Apply(copy);
        copy.AudioState.TryGetNativeVolumeBank(2,out var volume);copy.InputState.TryGetNativeBinding(0,out var binding);
        if(!copy.TryGetGlobalInteger(0x321D,out var flag)||flag!=1||copy.TryGetGlobalInteger(0,out _)||
            !copy.TryGetGlobalString(0x279,out var face)||face!="synthetic-font"||volume!=2500||binding!=13)
            throw new InvalidOperationException("Initial config ownership/immutability differs");
        var rejected=0;
        void Reject(byte[] payload)
        {
            try
            {
                using var malformed=new MemoryStream(payload,false);using var reader=new BinaryReader(malformed);
                WorkspaceStartupConfiguration.Read(reader);
            }
            catch(Exception exception) when(exception is IOException or InvalidDataException or ArgumentException){rejected++;return;}
            throw new InvalidOperationException("Malformed startup config accepted");
        }
        for(var length=0;length<bytes.Length;length++)Reject(bytes[..length]);
        foreach(var count in new[]{-1,100001})Reject(BitConverter.GetBytes(count));
        using(var duplicate=new MemoryStream())
        {
            using(var writer=new BinaryWriter(duplicate,System.Text.Encoding.UTF8,true))
            {writer.Write(2);writer.Write(0x321Du);writer.Write(1);writer.Write(0x321Du);writer.Write(0);}
            Reject(duplicate.ToArray());
        }
        File.WriteAllText(Path.Combine(output,"startup-configuration.txt"),
            $"PASS: immutable initial owned integer/string/audio/binding roundtrip; gameplay scratch excluded; {rejected} corrupt/truncated/count/duplicate rejections.\n");
    }
}
