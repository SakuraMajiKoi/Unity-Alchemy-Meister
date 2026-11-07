using System.Text.Json;
using Kamidori.Scripting;
internal static class VoiceReceiver786Tests
{
    private sealed class Sound:ISys4NativePcmSound
    {
        internal readonly List<int> Stops=new();
        public int StopChannel(int channel){Stops.Add(channel);return 0;} // Native ignores return on reset.
        public int Query(int c)=>throw new InvalidOperationException("No query on voice reset");
        public int ReadChannelBaseVolume(int c)=>throw new InvalidOperationException();
        public void StoreChannelBaseVolume(int c,int v)=>throw new InvalidOperationException();
        public int SetChannelVolume(int c,int v)=>throw new InvalidOperationException();
        public int ApplyChannelVolume(int c,int v)=>throw new InvalidOperationException();
        public int LoadChannel(int c,object a,object b)=>throw new InvalidOperationException();
        public int StartChannel(int c,int mode)=>throw new InvalidOperationException();
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);int checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Voice786: "+why);}
        var voice=new Sys4VoiceTextPlaybackState();voice.SetNativeFields(0,11,22,33,44);var sound=new Sound();
        voice.AttachCanonicalSoundReceiver786(sound);
        Check(voice.HasSoundReceiver786&&voice.HasCanonicalSoundReceiver786&&voice.NativeField14908==0,"typed receiver never invents numeric pointer");
        voice.Reset(new Sys4AudioState());
        Check(sound.Stops.SequenceEqual(new[]{12})&&voice.NativeField14934==0&&voice.NativeField7209C==0&&voice.NativeField720A0==0&&voice.NativeField7208C==0,"receiver stop12 precedes native reset effects, return0 ignored");
        Check(voice.Channel12CleanupRequestCount==1&&voice.Channel12CleanupCount==1&&voice.ResetCount==1,"canonical reset accounting");
        bool refused=false;try{voice.AttachCanonicalSoundReceiver786(new Sound());}catch(InvalidOperationException){refused=true;}
        Check(refused&&voice.IsCanonicalSoundReceiver786(sound),"receiver cannot replace after use");
        var absent=new Sys4VoiceTextPlaybackState();absent.Reset(new Sys4AudioState());
        Check(!absent.HasSoundReceiver786&&absent.Channel12CleanupRequestCount==0,"legacy explicit null branch unchanged");
        File.WriteAllText(Path.Combine(output,"voice-receiver786.json"),JsonSerializer.Serialize(new{status="PASS_COMPONENT",checks,scope="Synthetic typed receiver/physical stop method boundary, not actual native pointer or complete voice playback/persistence/Unity acceptance."}));
        Console.WriteLine($"PASS786 {checks} typed voice receiver checks.");
    }
}
