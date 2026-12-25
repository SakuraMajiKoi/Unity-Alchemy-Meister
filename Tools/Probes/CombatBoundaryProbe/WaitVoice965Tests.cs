using System.Reflection;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

// 0xFA (00417560), 0x1D5 (00417430) and the voice manager 0048FF60 against the exported native listings, which
// state_oracle.py interprets, with the real voice manager over a recording Sound (968). Synthetic states; no sound is loaded or played.
internal static class WaitVoice965Tests
{
    private const BindingFlags Any=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    internal sealed class Catalog:ISys4NativePcmCatalog{public object Resolve(object? context,object? word,ref int size)=>new Handle{Id=unchecked((int)(uint)word!)};}
    internal sealed class Handle:ISys4NativeResourceHandle{internal int Id,Closed;public uint Seek(int d,int o)=>throw new InvalidOperationException();public bool Read(byte[] b,int c,out uint r)=>throw new InvalidOperationException();public bool Close(){Closed++;return true;}}
    internal sealed class Sound:ISys4NativePcmSound,ISys4NativeChannelGainBypass965
    {
        internal int Volume,Bypass;internal readonly List<string> Events;internal Sound(List<string> events)=>Events=events;
        public int StopChannel(int c)=>0;public int Query(int c)=>0;public int ReadChannelBaseVolume(int c)=>c==12?Volume:throw new InvalidOperationException();
        public void StoreChannelBaseVolume(int c,int v)=>throw new InvalidOperationException();public int SetChannelVolume(int c,int v)=>throw new InvalidOperationException();
        public int ApplyChannelVolume(int c,int v){if(c!=12)throw new InvalidOperationException();if(Bypass==0)Events.Add("gain "+v);return 0;} // absent channel: 0048ACD0 returns 0
        public void SetGainBypass(int c,int v){if(c!=12)throw new InvalidOperationException();Bypass=v;}
        internal int LoadResult=1,StartResult=1;internal Handle? Last; // 0048AF80's own gain call is outside the oracle and is covered by --voice968
        public int LoadChannel(int c,object a,object b){if(c!=12||a is not Catalog)throw new InvalidOperationException();Last=(Handle)b;Events.Add("load");return LoadResult;}
        public int StartChannel(int c,int m){if(c!=12)throw new InvalidOperationException();Events.Add("start "+m);return StartResult;}
    }
    private sealed class Input:ISys4NativeFlaggedInputHost
    {
        internal uint Held,Edges;internal readonly List<string> Events=new();
        public uint ReadHeldActionMask(){Events.Add("held");return Held;}public uint ReadConsumingActionMask(){Events.Add("edges");uint e=Edges;Edges=0;return e;}
        public uint ReadFlaggedActionMask()=>throw new InvalidOperationException();public void ConsumeEdges()=>throw new InvalidOperationException();
    }
    private static readonly MethodInfo Execute=typeof(Sys4Vm).GetMethod("TryExecuteInstruction",Any)!;
    internal static void Run(Sys4Vm vm,uint op,params int[] operands)
    {
        var i=new Sys4Instruction(60,op,"single",operands.Select(v=>new Sys4Argument(0,unchecked((uint)v))).ToArray());var call=new object?[]{null,i,null,null};
        if(!(bool)Execute.Invoke(vm,call)!)throw new InvalidDataException("opcode "+op.ToString("X")+" refused: "+call[3]);
    }
    private static JsonDocument Cases(string root)=>JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"Tools/Artifacts/Save965Ops/state-cases.json")));
    // The music fade has its owner outside the compared listings; the history entry follows the start and is compared by Voice.
    private static string Native(JsonElement events,bool history=false)=>string.Join(";",events.EnumerateArray().Select(e=>e[0].GetString()+string.Concat(e.EnumerateArray().Skip(1).Select(x=>" "+x))).Where(e=>e!="fade"&&(history||!e.StartsWith("history"))));
    internal static void Bind(Sys4Vm vm,Sound? sound)
    {
        var manager=new Sys4NativeVoiceManager();manager.Bind(null,sound,new Catalog());var state=typeof(Sys4VoiceTextPlaybackState);
        state.GetField("canonicalSoundReceiver786",Any)!.SetValue(vm.VoiceTextPlaybackState,sound);state.GetField("nativeVoice968",Any)!.SetValue(vm.VoiceTextPlaybackState,manager);
    }

    internal static void Voice(string root,bool loops)
    {
        using var file=Cases(root);int steps=0,silent=0,loads=0;
        foreach(var run in file.RootElement.GetProperty(loops?"loops":"runs").EnumerateArray())
        {
            var vm=new Sys4Vm();var v=vm.VoiceTextPlaybackState;var events=new List<string>();bool enabled=run.GetProperty("enabled").GetInt32()!=0,present=run.GetProperty("sound").GetBoolean();
            var sound=new Sound(events){Volume=run.GetProperty("volume").GetInt32()};if(present)Bind(vm,sound);vm.AudioState.VoiceBackendAvailable=present;vm.AudioState.VoiceIndexAvailable=run.GetProperty("catalog").GetBoolean();vm.AudioState.VoiceFadeBackendAvailable=false;
            v.NativeField14914=enabled?1:0;v.Opened952=id=>events.Add("open "+id);
            int tb=run.GetProperty("tb").GetInt32();typeof(Sys4Vm).GetProperty("TbState",Any)!.GetSetMethod(true)!.Invoke(vm,new[]{Convert.ChangeType(tb,typeof(Sys4Vm).GetProperty("TbState",Any)!.PropertyType)});
            int history=0;
            foreach(var step in run.GetProperty("steps").EnumerateArray())
            {
                uint op=step.GetProperty("op").GetUInt32();events.Clear();vm.NativeHostFlagsA5198=step.GetProperty("skip").GetBoolean()?0x08000000u:0;int started=vm.AudioState.VoiceBackendStartCount;
                if(op==0x1D5)Run(vm,op);else Run(vm,op,step.GetProperty("id").GetInt32());
                bool starts=vm.AudioState.VoiceBackendStartCount!=started;int logged=vm.DisplaySlotState.VoiceEvents.Count;if(logged!=history){history=logged;var x=vm.DisplaySlotState.LatestVoiceEvent!;events.Add("history "+0+" "+x.VoiceId+" "+x.LoopMode);}
                int[] actual={vm.EntryControlState.Progress,v.NativeField14934,v.NativeField7209C,v.NativeField720A0,v.NativeField7208C,v.NativeField14930,v.NativeField14918,v.NativeSoundField56C965,unchecked((int)vm.NativeHostFlagsA5198)};
                int[] native=step.GetProperty("state").EnumerateArray().Take(9).Select(x=>x.GetInt32()).ToArray();string expected=Native(step.GetProperty("events"),true);loads+=events.Contains("load")?1:0;
                if(!actual.SequenceEqual(native)||string.Join(";",events)!=expected||present&&sound.Bypass!=native[7])throw new InvalidDataException("Voice965 step "+steps+" op="+op.ToString("X")+": "+string.Join(",",actual)+" <"+string.Join(";",events)+"> native "+string.Join(",",native)+" <"+expected+">");
                if(starts&&vm.AudioState.LastVoiceRequestSuppressed!=(native[7]!=0))throw new InvalidDataException("Voice965 step "+steps+": silent request");
                steps++;silent+=native[7];
            }
        }
        // The real gain owner: a silent voice stays silent when the player changes a volume, and the next voice does not.
        var applied=new List<string>();Sys4NativeSoundBankProtocol bank=null!;bank=new Sys4NativeSoundBankProtocol((_,_)=>{},(_,_)=>{},(c,n)=>{if(bank.ReadGainBypass(c)==0&&c==12)applied.Add(n.ToString());return 1;});
        bank.SetGainBypass(12,1);bank.SetBaseAndPhysicalVolume(12,4000);bank.SetMasterVolume(9000);if(applied.Count!=0||bank.ReadBaseVolume(12)!=4000)throw new InvalidDataException("Voice965: bypassed channel changed");
        bank.SetGainBypass(12,0);bank.SetMasterVolume(8000);if(!applied.SequenceEqual(new[]{"4000"}))throw new InvalidDataException("Voice965: released channel");
        Console.WriteLine("PASS965_VOICE "+(loops?"loops":"runs")+" steps="+steps+" silent="+silent+" loads="+loads);
    }

    internal static void Wait(string root,string output)
    {
        using var file=Cases(root);int cases=0;
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Save5"),5,(client,_)=>
        {
            // The session is thrown away afterwards: its owner of the text is real, input and sound are fixtures.
            var vm=client.Session.Core.Vm;var v=vm.VoiceTextPlaybackState;var bank=vm.NativeInputCallbacks!;var input=new Input();var sound=new Sound(input.Events);
            typeof(Sys4Vm).GetField("_nativeInputHost",Any)!.SetValue(vm,input);Bind(vm,sound);v.Opened952=id=>input.Events.Add("open "+id);vm.AudioState.VoiceFadeBackendAvailable=false;var latch=typeof(Sys4VoiceTextPlaybackState).GetProperty("NativeField14934",Any)!;
            foreach(var c in file.RootElement.GetProperty("waits").EnumerateArray())
            {
                int N(string k)=>c.GetProperty(k).GetInt32();input.Held=c.GetProperty("held").GetUInt32();input.Edges=(uint)N("edges");sound.Volume=N("volume");sound.Bypass=0;
                v.SetNativeFields(0,N("latch"),N("pending"),N("loop"),0);v.NativeField14914=N("enabled");v.GetType().GetProperty("NativeField14930",Any)!.SetValue(v,0);v.GetType().GetProperty("NativeField14918",Any)!.SetValue(v,0);v.GetType().GetProperty("NativeSoundField56C965",Any)!.SetValue(v,0);
                vm.NativeHostFlagsA5198=c.GetProperty("flags").GetUInt32();bank.ClearPendingMask();bank.AccumulatePendingMask((uint)N("cache"));input.Events.Clear();
                Run(vm,0xFA);
                int[] actual={vm.EntryControlState.Progress,v.NativeField14934,v.NativeField7209C,v.NativeField720A0,v.NativeField7208C,v.NativeField14930,v.NativeField14918,v.NativeSoundField56C965,unchecked((int)vm.NativeHostFlagsA5198),unchecked((int)bank.PendingMask)};
                int[] native=c.GetProperty("state").EnumerateArray().Take(10).Select(x=>x.GetInt32()).ToArray();string expected=Native(c.GetProperty("events"));
                if(!actual.SequenceEqual(native)||string.Join(";",input.Events)!=expected)throw new InvalidDataException("Wait965 case "+cases+": "+string.Join(",",actual)+" <"+string.Join(";",input.Events)+"> native "+string.Join(",",native)+" <"+expected+">");
                cases++;
            }
            // The manager 00411390 for the wait: nothing without a click, no wait indicator, a click ends it once.
            var poll=typeof(Sys4Vm).GetMethod("PollNativeMessageWait",Any)!;Sys4VmTrace? Poll(){var limit=System.Diagnostics.Stopwatch.StartNew();while(!vm.TimerState.PollNativeShortSleep()){if(limit.ElapsedMilliseconds>5000)throw new TimeoutException("short sleep");Thread.Sleep(1);}return (Sys4VmTrace?)poll.Invoke(vm,null);}void Check(bool ok,string why){if(!ok)throw new InvalidDataException("Wait965 manager: "+why);cases++;}
            vm.MouseRegionState.GetType().GetProperty("LifecycleLatch",Any)!.SetValue(vm.MouseRegionState,false);
            vm.NativeHostFlagsA5198=0;v.SetNativeFields(0,0,0,0,0);input.Held=0;input.Edges=0x10;Run(vm,0xFA);int draws=vm.NativeAdvText!.WaitIndicatorDrawCount,done=vm.NativeMessageWaitCompletions;
            Check(vm.NativeHostFlagsA5198==0x80000000u,"armed without the indicator bit");var t=Poll();Check(t is{StopOpcode:0xFA,StopLabel:"native-message-wait-pending",StopReason:Sys4VmStopReason.Waiting},"the click before the wait does not end it: "+t?.StopLabel);
            input.Edges=0x10;t=Poll();Check(t is{StopOpcode:0xFA,StopLabel:"native-message-wait-completed"}&&vm.NativeHostFlagsA5198==0&&vm.NativeMessageWaitCompletions==done+1,"a click ends it: "+t?.StopLabel);
            Check(Poll()==null&&vm.NativeAdvText.WaitIndicatorDrawCount==draws,"one click, no indicator");
            Run(vm,0xFA);input.Edges=0x40;t=Poll();Check(t?.StopLabel=="native-message-wait-completed"&&vm.NativeHostFlagsA5198==0x08000000u,"the skip key ends it and starts skipping");
            input.Held=0x40;Run(vm,0xFA);Check(vm.NativeHostFlagsA5198==0x08000000u,"held skip key: no wait");
        });
        Console.WriteLine("PASS965_PLAIN_WAIT cases="+cases);
    }
}
