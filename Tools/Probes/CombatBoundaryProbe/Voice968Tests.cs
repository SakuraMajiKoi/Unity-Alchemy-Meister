using System.Reflection;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Sound=WaitVoice965Tests.Sound;

// Rules of the voice manager that the native listings of --voice965 do not reach: failures, missing and disabled Sound,
// the voice switch, the scene filter, a stored and a delayed voice, 0x1BC, 0x1C4 and the Auto wait. Synthetic; nothing is loaded or played.
internal static class Voice968Tests
{
    private const BindingFlags Any=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    private static int checks;private static readonly List<string> failures=new();
    private static void Check(bool ok,string what){checks++;if(!ok)failures.Add(what);}
    private static void Same(List<string> events,string expected,string what){string got=string.Join(";",events);Check(got==expected,what+": <"+got+"> expected <"+expected+">");events.Clear();}
    private sealed class Channel:ISys4NativeSoundLoadChannel,ISys4NativeSoundLoopCount968
    {
        internal Channel(List<string> e)=>events=e;private readonly List<string> events;public int Playing2460{get;set;}public int Loops2470{get;set;}
        public int Start(int mode){events.Add("start "+mode);Playing2460=1;return 1;}public int Stop(){events.Add("stop");Playing2460=0;return 1;}public int Resume()=>0;public void SeekTime(int m)=>throw new InvalidOperationException();public int Refill(int n)=>0;
        public void Destroy()=>events.Add("destroy");public void AdoptDecoder(ISys4NativeSoundLoadDecoder? d){}public int PrepareBuffer(object f)=>1;
    }
    private sealed class Decoder:ISys4NativeSoundLoadDecoder{public object? Initialize(Sys4NativeResourceCursor r)=>new object();}
    private sealed class Factory:ISys4NativeSoundLoadFactory
    {
        internal readonly List<string> Events;internal Channel? Last;internal Factory(List<string> e)=>Events=e;
        public ISys4NativeSoundLoadChannel? CreateChannel(int c,Sys4NativeSoundBankGate g){Events.Add("create "+c);return Last=new Channel(Events);}public ISys4NativeSoundLoadDecoder? CreateDecoder(uint s)=>new Decoder();
        public int SetPrimaryFormat(object f)=>0;public void ReportPrimaryFormatFailure(int r){}public void ReportUnknownHeader(uint s){}public void ReportDecoderFailure(){}
    }
    private sealed class Bytes:ISys4NativeResourceHandle
    {
        internal int Closed;private uint at;public uint Seek(int d,int o){at=o==0?unchecked((uint)d):at;return at;}public bool Read(byte[] b,int c,out uint r){"OggS"u8.CopyTo(b);r=4;at+=4;return true;}public bool Close(){Closed++;return true;}
    }
    // The ported Sound protocol (0048AF80, 0048ACD0, 0048AAE0, 0048ABF0) below the manager, with recorded device calls.
    private sealed class Bank:ISys4NativePcmSound,ISys4NativePcmCatalog,ISys4NativeChannelGainBypass965
    {
        internal readonly List<string> Events=new();internal readonly Sys4NativeSoundBankProtocol Protocol;internal readonly Factory Factory;internal Bytes? Last;internal int Unavailable;
        internal Bank(){Sys4NativeSoundBankProtocol? p=null;p=Protocol=new Sys4NativeSoundBankProtocol((_,_)=>{},(_,_)=>Unavailable++,(c,v)=>{if(p!.Disabled538!=0||p.ReadGainBypass(c)!=0||p.ReadKnownChannel(c)==null)return 1;Events.Add("gain "+v);return 1;}){Control408Present=true};Factory=new Factory(Events);}
        public object Resolve(object? m,object? w,ref int t){Events.Add("open");return Last=new Bytes();}
        public int LoadChannel(int c,object a,object b)=>Protocol.Load(c,new Sys4NativeResourceCursor((Bytes)b,0,()=>{}),Factory);public int StartChannel(int c,int m)=>Protocol.Start(c,m);public int StopChannel(int c)=>Protocol.Stop(c);public int Query(int c)=>Protocol.Query(c);
        public int ReadChannelBaseVolume(int c)=>Protocol.ReadBaseVolume(c);public void StoreChannelBaseVolume(int c,int v)=>Protocol.StoreBaseVolume(c,v);public int SetChannelVolume(int c,int v)=>Protocol.SetBaseAndPhysicalVolume(c,v);public int ApplyChannelVolume(int c,int v){if(Protocol.Disabled538!=0||Protocol.ReadGainBypass(c)!=0||Protocol.ReadKnownChannel(c)==null)return 1;Events.Add("gain "+v);return 1;}
        public void SetGainBypass(int c,int v)=>Protocol.SetGainBypass(c,v);
    }
    private static (Sys4Vm Vm,Sys4VoiceTextPlaybackState Voice,Sound Sound,List<string> Events) New(int enabled=1)
    {
        var vm=new Sys4Vm();var events=new List<string>();var sound=new Sound(events){Volume=8000};WaitVoice965Tests.Bind(vm,sound);vm.AudioState.VoiceFadeBackendAvailable=false;
        vm.VoiceTextPlaybackState.NativeField14914=enabled;vm.VoiceTextPlaybackState.Opened952=id=>events.Add("open "+id);return(vm,vm.VoiceTextPlaybackState,sound,events);
    }
    private static (Sys4Vm Vm,Sys4VoiceTextPlaybackState Voice,Bank Bank) Real()
    {
        var vm=new Sys4Vm();var bank=new Bank();var manager=new Sys4NativeVoiceManager();manager.Bind(null,bank,bank);var v=vm.VoiceTextPlaybackState;vm.AudioState.VoiceFadeBackendAvailable=false;
        v.AttachCanonicalSoundReceiver786(bank);v.AttachNativeVoice968(manager);v.NativeField14914=1;return(vm,v,bank);
    }
    private static Exception? Throws(Action a){try{a();return null;}catch(TargetInvocationException e){return e.InnerException;}catch(Exception e){return e;}}

    internal static void Rules(string root)
    {
        // A failed load: resource closed, 10007, no field, history or Auto word written. The stored word is cleared before (0041E6A0), and kept by a stored voice that throws.
        {
            var(vm,v,sound,events)=New();WaitVoice965Tests.Run(vm,0xC4,700);Same(events,"open 700;load;gain 8000;start 0","0xC4 order");v.SetNativeFields(0,1,0,0,0);sound.LoadResult=0;
            var e=Throws(()=>WaitVoice965Tests.Run(vm,0xC4,701));Same(events,"open 701;load","failed load");
            Check(e is NotSupportedException&&e.Message.Contains("10007"),"failed load throws: "+e);Check(sound.Last!.Id==701&&sound.Last.Closed==1,"resource closed once");
            Check(v.NativeField14930==700&&v.NativeField14918==0&&v.NativeSoundField56C965==0&&v.NativeField7208C==0&&v.NativeField14934==0x10001&&vm.DisplaySlotState.VoiceEvents.Count==1,"fields, history and Auto word keep their old values");
            v.SetNativeFields(0,0,702,0,0);e=Throws(()=>v.DispatchIndexedVoice(702,0,false,vm.AudioState));Check(e is NotSupportedException&&v.NativeField7209C==702&&v.NativeField14930==700,"a stored voice survives its failed load");events.Clear();
            sound.LoadResult=1;sound.StartResult=0;Check(!v.DispatchIndexedVoice(703,0,false,vm.AudioState)&&v.NativeField14930==703,"a failed start is the result 0, no throw");events.Clear();
        }
        // Voice switch off: fields and gain only.
        {
            var(vm,v,sound,events)=New(0);WaitVoice965Tests.Run(vm,0xC4,700);Same(events,"gain 8000","voice off");Check(v.NativeField14930==700&&v.NativeField7208C==0&&vm.DisplaySlotState.VoiceEvents.Count==1,"voice off writes the fields and the history");
            Check(v.DispatchIndexedVoice(701,1,false,vm.AudioState)&&v.NativeField14918==1,"voice off returns 1");Same(events,"gain 8000","stored voice, voice off");
        }
        // Manager pointers missing: result 1, nothing written.
        {
            var(vm,v,sound,events)=New();foreach(bool backend in new[]{false,true}){vm.AudioState.VoiceBackendAvailable=backend;vm.AudioState.VoiceIndexAvailable=!backend;Check(v.DispatchIndexedVoice(9,1,false,vm.AudioState)&&v.NativeField14930==0&&v.NativeField14918==0,"missing pointer returns 1 without writes");WaitVoice965Tests.Run(vm,0xC4,8);Check(v.NativeField14930==0,"0xC4 without pointer");Same(events,"","missing pointer");}
        }
        // The Sound below: the load applies the stored volume itself, under the gain word of the voice before; Sound disabled; no device.
        {
            var(vm,v,bank)=Real();var e=bank.Events;bank.Protocol.StoreBaseVolume(12,8000);WaitVoice965Tests.Run(vm,0xC4,1);Same(e,"open;create 12;gain 8000;gain 8000;start 0","real load");
            v.MuteNextVoice1D5();WaitVoice965Tests.Run(vm,0xC4,2);Same(e,"open;destroy;create 12;gain 8000;gain 0;start 0","silent voice");Check(bank.Query(12)==1,"a silent voice plays");
            WaitVoice965Tests.Run(vm,0xC4,3);Same(e,"open;destroy;create 12;gain 8000;start 0","voice after a silent one: the load's own gain is skipped");
            WaitVoice965Tests.Run(vm,0x1BC);Same(e,"stop","0x1BC stops the player and keeps it");Check(bank.Query(12)==0&&v.NativeField14930==3&&v.NativeField7208C==0,"0x1BC state");
            WaitVoice965Tests.Run(vm,0xC4,4);e.Clear();bank.Protocol.Disabled538=1;WaitVoice965Tests.Run(vm,0xC4,5);Same(e,"open","Sound disabled");Check(bank.Last!.Closed==1&&v.NativeField14930==5&&bank.Query(12)==0&&v.NativeField7208C==1,"Sound disabled: closed, written, not playing, no throw");
            bank.Protocol.Disabled538=0;bank.Protocol.Control408Present=false;var x=Throws(()=>WaitVoice965Tests.Run(vm,0xC4,6));Check(x is NotSupportedException&&bank.Last!.Closed==1&&v.NativeField14930==5&&bank.Unavailable==1,"no device: closed and 10007: "+x);
        }
        // The optional scene filter: the same calls, times and words, but gain 0 that later volume changes do not lift.
        {
            var(vm,v,bank)=Real();var e=bank.Events;vm.AudioState.SuppressVoicePresentationRequests=true;WaitVoice965Tests.Run(vm,0xC4,1);Same(e,"open;create 12;gain 10000;gain 0;start 0","filtered voice");
            Check(bank.Query(12)==1&&v.NativeField14934==0&&v.NativeField7208C==1&&vm.AudioState.LastVoiceRequestSuppressed,"filtered voice runs");bank.SetChannelVolume(12,5000);Same(e,"","filtered voice stays silent");
            v.DispatchIndexedVoice(2,0,false,vm.AudioState);Same(e,"open;destroy;create 12;gain 0;start 0","filtered stored voice");
            vm.AudioState.SuppressVoicePresentationRequests=false;WaitVoice965Tests.Run(vm,0xC4,3);Same(e,"open;destroy;create 12;gain 5000;start 0","voice after the scene");Check(!vm.AudioState.LastVoiceRequestSuppressed,"filter off");
        }
        // 0x1BD: any mark is cleared, so it is never silent; skipping stores the loop word.
        foreach(int mark in new[]{0,1,0x10000,0x10001})
        {
            var(vm,v,sound,events)=New();v.SetNativeFields(0,mark,0,0,0);WaitVoice965Tests.Run(vm,0x1BD,31);Same(events,"open 31;load;gain 8000;start 1","0x1BD mark "+mark.ToString("X"));Check(v.NativeField14934==0&&v.NativeField14918==1&&v.NativeField720A0==1&&v.NativeField7208C==1,"0x1BD words");
            vm.NativeHostFlagsA5198=0x08000000;WaitVoice965Tests.Run(vm,0x1BD,32);Same(events,"","0x1BD while skipping");Check(v.NativeField7209C==32&&v.NativeField720A0==1&&v.NativeField14930==31,"0x1BD stored");
        }
        // Delayed voice: clears the mark, plays, lowers the music, 72094.
        {
            var(vm,v,sound,events)=New();vm.AudioState.VoiceFadeBackendAvailable=true;v.MuteNextVoice1D5();v.SetActivityFields(0,0);vm.DelayedVoiceState.Schedule(44,0,50,false);
            Check(!vm.DelayedVoiceState.Advance(1000,v,vm.AudioState)&&!vm.DelayedVoiceState.Advance(1049,v,vm.AudioState),"delay runs");Check(vm.DelayedVoiceState.Advance(1050,v,vm.AudioState),"delay over");Same(events,"open 44;load;gain 8000;start 0","delayed voice");
            v.LowerMusic968(vm.AudioState,vm.TransitionState);v.ApplyDelayedPlaybackActivity();Check((vm.TransitionState.NativeControlFlags&0x4000)!=0&&v.NativeField72094==1&&v.NativeField7208C==1&&v.NativeField14934==0,"00411C8A..00411CC6");
        }
        Queries();Auto();Order();Ahead(root);Workers();
        foreach(string f in failures)Console.WriteLine("FAIL "+f);if(failures.Count!=0)throw new InvalidDataException("Voice968: "+failures.Count+" of "+checks+" checks failed");
        Console.WriteLine("PASS968_VOICE_RULES checks="+checks);
    }
    // 970: which voices are asked for ahead, and when. Reflection, so that the same test runs on the state before 970.
    private static (Action<Sys4Script,int> Prepare,Action<Sys4Script,int> At,List<int[]> Asked) AheadOf(Sys4Vm vm)
    {
        var asked=new List<int[]>();var type=typeof(Sys4CanonicalVoiceAhead968);var make=type.GetConstructors(Any).Single(c=>c.GetParameters()[0].ParameterType==typeof(Sys4Vm));
        object want=make.GetParameters()[1].ParameterType==typeof(Action<IEnumerable<int>>)?(Action<IEnumerable<int>>)(ids=>asked.Add(ids.ToArray())):(Action<IEnumerable<int>,int>)((ids,_)=>asked.Add(ids.ToArray()));
        var ahead=make.Invoke(new[]{vm,want,(Func<Sys4Script,string?>)(_=>null)});var before=type.GetMethod("Before",Any)!;
        return((script,place)=>type.GetMethod("PrepareStory",Any)!.Invoke(ahead,new object[]{script,place}),(script,at)=>{if(!script.TryGetInstruction(at,out var i))throw new InvalidDataException("no command at "+at.ToString("X"));before.Invoke(ahead,new object[]{script,i});},asked);
    }
    private static void Ahead(string root)
    {
        // The reproduced case: save 5, story 10175 (SC1100), event 1109. Its first voice is 4F at 160D8; the wait before it is at 15F60.
        const uint Event=0xFEC10;var vfs=new Kamidori.Vfs.LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var story=Sys4ScriptParser.Parse(vfs.ResolveNumeric(10175).ReadAllBytes());Check(story.TryGetInstruction(0x160D8,out var voice)&&voice.Opcode==0xC4&&voice.Argument(0).RawValue==0x4F&&story.TryGetInstruction(0x15F60,out var wait)&&wait.Opcode==0x72,"SC1100 is the known script");
        {
            var vm=new Sys4Vm();vm.VoiceTextPlaybackState.NativeField14914=1;vm.SetGlobalInteger(Event,1109);var a=AheadOf(vm);
            a.Prepare(story,-1);Check(a.Asked.Count==1&&a.Asked[0].Length>0&&a.Asked[0][0]==0x4F,"the story call asks for the first voice of its event: "+Ids(a.Asked));a.Asked.Clear();
            a.At(story,story.Instructions[0].ByteOffset);Check(a.Asked.Count==1&&a.Asked[0][0]==0x4F,"the entry asks for the first voice of its event: "+Ids(a.Asked));a.Asked.Clear();
            a.At(story,0x15F60);Check(a.Asked.Count==1&&a.Asked[0].Length>0&&a.Asked[0][0]==0x4F,"the wait before the voice asks for it: "+Ids(a.Asked));a.Asked.Clear();
            a.At(story,0x15F60);Check(a.Asked.Count==0,"the same wait asks once");
            vm.VoiceTextPlaybackState.NativeField14914=0;a.At(story,story.Instructions[0].ByteOffset);a.At(story,0x157A4);Check(a.Asked.Count==0,"voice off: nothing is asked for");
        }
        // Small scripts: a choice, a call and its return, a computed target, a loop, a skipped voice.
        {
            var code=new List<(uint Op,(uint Type,uint Value)[] Args)>();var at=new List<int>();int next=Sys4Header.Size;
            void Op(uint op,params (uint,uint)[] args){code.Add((op,args));at.Add(next);next+=4+args.Length*8;}
            // 0 wait; 1 branch on a local: 2.. or 5..; both sides meet at 8, which calls 11 and ends.
            int[] size={12,28,12,12,12,12,12,12,12,12,4,12,4};int[] place=new int[size.Length];for(int n=0,p=Sys4Header.Size;n<size.Length;p+=size[n++])place[n]=p;uint W(int n)=>(uint)((place[n]-Sys4Header.Size)/4);
            Op(0x72,(0,0));Op(0xA0,(9,0),(0,W(2)),(0,W(5)));Op(0xC4,(0,101));Op(0xC4,(0,102));Op(0x8C,(0,W(8)));Op(0xC4,(0,201));Op(0xC4,(0,202));Op(0x72,(0,0));Op(0x8F,(0,W(11)));Op(0xC4,(0,301));Op(0x2);Op(0xC4,(0,401));Op(0x5);
            Check(at.SequenceEqual(place),"test layout");var header=new byte[60];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(header,0);header[32]=28;
            var script=new Sys4Script(Sys4Header.Parse(header),code.Select((c,n)=>new Sys4Instruction(place[n],c.Op,"x",c.Args.Select(x=>new Sys4Argument(x.Type,x.Value)).ToArray())).ToArray(),next);
            var vm=new Sys4Vm();vm.VoiceTextPlaybackState.NativeField14914=1;var a=AheadOf(vm);
            a.At(script,place[0]);Check(a.Asked.Count==1&&a.Asked[0].Take(2).Order().SequenceEqual(new[]{101,201})&&a.Asked[0].Order().SequenceEqual(new[]{101,102,201,202,301,401}),"a choice asks for both sides, the nearest first: "+Ids(a.Asked));a.Asked.Clear();
            a.At(script,place[5]);Check(a.Asked.Count==1&&!a.Asked[0].Contains(101)&&a.Asked[0][0]==202,"after the choice only its side: "+Ids(a.Asked));a.Asked.Clear();
            a.At(script,place[7]);Check(a.Asked.Count==1&&a.Asked[0].SequenceEqual(new[]{401,301}),"a call and the place behind it: "+Ids(a.Asked));a.Asked.Clear();
            // Inside the called part the return place counts.
            var stack=(Sys4IntegerReturnStack)typeof(Sys4Vm).GetField("_returnStack",Any)!.GetValue(vm)!;stack.Push(place[9]);a.At(script,place[11]);Check(a.Asked.Count==1&&a.Asked[0].Contains(301),"the end of a called part leads to its caller: "+Ids(a.Asked));stack.Pop();a.Asked.Clear();
            vm.NativeHostFlagsA5198=0x08000000;a.At(script,place[9]);Check(a.Asked.Count==1&&a.Asked[0].SequenceEqual(new[]{301}),"a voice stored by a skip is prepared: "+Ids(a.Asked));
        }
    }
    private static string Ids(List<int[]> asked)=>string.Join(" | ",asked.Select(x=>string.Join(",",x.Select(id=>id.ToString("X")))));
    // A voice that is needed now starts before the ones that can follow, never beside two of them; a failed preparation leaves the command its live codec.
    private static void Workers()
    {
        var started=new List<int>();using var hold=new ManualResetEventSlim();int made=0;
        var protocol=new Sys4NativeSoundBankProtocol((_,_)=>{},(_,_)=>{},(_,_)=>0);var bank=new Sys4NativeDirectSoundBank(protocol,_=>{});
        var streams=new Sys4NativeOggPreparedStreams(()=>{Interlocked.Increment(ref made);throw new InvalidOperationException("no codec in this test");},_=>{});
        streams.AttachVoices968(id=>{lock(started)started.Add(id);hold.Wait(10000);return new Sys4NativePcmResource(id,"synthetic",new byte[]{79,103,103,83});},bank);
        int Started(){lock(started)return started.Count;}var want=typeof(Sys4NativeOggPreparedStreams).GetMethod("WantVoices968",Any)!;
        // As the play command does it: the hook asks for the next voices, then the command loads its own.
        want.Invoke(streams,want.GetParameters().Length==1?new object[]{new[]{11,12,13}}:new object[]{new[]{11,12,13},10});Exception? live=null;var load=Task.Run(()=>live=Throws(()=>streams.CreateVoice968(10)));
        SpinWait.SpinUntil(()=>{lock(started)return started.Contains(10)&&started.Count>=2;},5000);Thread.Sleep(100);int beside;lock(started)beside=started.Count;
        Check(started.Contains(10)&&beside==2,"the needed voice and one other are in work: "+string.Join(",",started));Check(streams.Unforeseen968==1,"it counts as unforeseen");
        hold.Set();Check(load.Wait(10000)&&live is InvalidOperationException&&live.Message=="no codec in this test"&&streams.Direct968==1,"a failed preparation leaves the live codec to the command: "+live);
        SpinWait.SpinUntil(()=>streams.VoicesIdle968,5000);Check(streams.VoicesIdle968&&Started()==4&&streams.Replayed968==0,"the others follow");streams.Dispose();Check(streams.RetirementCompleted,"retired");
    }
    private static int Local(Sys4Vm vm,uint op)
    {
        var i=new Sys4Instruction(60,op,"single",new[]{new Sys4Argument(9,0)});var call=new object?[]{null,i,null,null};
        if(!(bool)typeof(Sys4Vm).GetMethod("TryExecuteInstruction",Any)!.Invoke(vm,call)!)throw new InvalidDataException("refused: "+call[3]);return vm.TryGetLocalInteger(0,out int n)?n:-1;
    }
    // 0x1C4 and the recorded loop count.
    private static void Queries()
    {
        var none=new Sys4Vm();Check(Local(none,0x1C4)==0&&none.EntryControlState.Progress==3,"0x1C4 without Sound");
        var(vm,v,bank)=Real();int input=0;var record=WorkspaceHostClockJournal.Record(0,0,()=>500u,_=>{});vm.TimerState.AttachNativeClock(record.Clock.Bind(()=>input));
        Check(Throws(()=>Local(vm,0x1C4)) is InvalidDataException,"0x1C4 needs the recorded owner");
        vm.AudioState.AttachNativeSoundPlaying(record.Clock.BindSoundPlaying(()=>input,bank.Protocol));Check(Local(vm,0x1C4)==0,"0x1C4 before a voice");
        Check(vm.AudioState.QueryChannelLoops968(12)==0,"no player: 0");WaitVoice965Tests.Run(vm,0x1BD,5);Check(Local(vm,0x1C4)==1,"0x1C4 while it plays");bank.Factory.Last!.Loops2470=2;Check(vm.AudioState.QueryChannelLoops968(12)==2,"loop count");WaitVoice965Tests.Run(vm,0x1BC);Check(Local(vm,0x1C4)==0,"0x1C4 after 0x1BC");
        using var stream=new MemoryStream();using(var w=new BinaryWriter(stream,System.Text.Encoding.UTF8,true))record.Journal.Write(w,0);stream.Position=0;using var r=new BinaryReader(stream);var replay=WorkspaceHostClockJournal.Read(r,0).Replay();
        var q=replay.BindSoundPlaying(()=>0);var loops=(ISys4NativeSoundLoopQuery968)q;Check(q.Query(12)==0&&loops.QueryLoops968(12)==0&&q.Query(12)==1&&loops.QueryLoops968(12)==2&&q.Query(12)==0,"a recording repeats both questions");replay.RequireConsumed(0);
        var other=WorkspaceHostClockJournal.Record(0,0,()=>500u,_=>{});other.Clock.BindSoundPlaying(()=>0,bank.Protocol).Query(12);Check(Throws(()=>((ISys4NativeSoundLoopQuery968)other.Journal.Replay().BindSoundPlaying(()=>0)).QueryLoops968(12)) is InvalidDataException,"the two questions are not exchangeable");
    }
    private sealed class Music:ISys4NativeBgmFadeBackend
    {
        internal int Base=7500,Physical=7500;public int ReadStoredBaseVolume()=>Base;public void SetBaseAndPhysicalVolume(int v)=>Base=Physical=v;public void StoreBaseVolume(int v)=>Base=v;public void ApplyPhysicalVolume(int v)=>Physical=v;public void Start(int s,int l){}public bool IsPlaying()=>true;public void Stop(){}
    }
    // One pass of 00411A40: the delayed voice (00411C81) starts before the music asks whether a voice plays (00412055), and the fade advances after that (004120B1).
    private static void Order()
    {
        var(vm,v,bank)=Real();uint now=1000;var bytes=new byte[60];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);bytes[32]=28;
        vm.StartRootScript(new Sys4Script(Sys4Header.Parse(bytes),new[]{new Sys4Instruction(60,2,"end",Array.Empty<Sys4Argument>())},64),"VOICE_ORDER.BIN");
        var record=WorkspaceHostClockJournal.Record(0,0,()=>now,_=>{});vm.TimerState.AttachNativeClock(record.Clock.Bind(()=>0));vm.AudioState.AttachNativeSoundPlaying(record.Clock.BindSoundPlaying(()=>0,bank.Protocol));
        var music=new Music();vm.AttachNativeBgmBackend(record.Clock.BindBgm(()=>0,music),()=>!vm.AudioState.QueryChannelPlaying(12));vm.AudioState.VoiceFadeBackendAvailable=true;
        WaitVoice965Tests.Run(vm,0xC4,3);v.SetActivityFields(v.NativeField72098,1);vm.TransitionState.SetNativeControlFlag(0x4000);vm.TransitionState.ClearNativeControlFlag(0x200);
        now+=20;vm.StepFrame(0);Check((vm.NativeHostFlagsA5198&0x4200)==0x4000,"the voice plays: the music stays low");
        vm.DelayedVoiceState.Schedule(4,0,10,false);vm.StepFrame(0);bank.Factory.Last!.Playing2460=0;now+=50;int gain=music.Physical;vm.StepFrame(0);
        Check(v.NativeField14930==4&&bank.Query(12)==1,"the delayed voice started in this pass");Check((vm.NativeHostFlagsA5198&0x4200)==0x4000&&music.Physical==gain,"a voice that ends in the pass where the delayed voice starts does not raise the music: "+(vm.NativeHostFlagsA5198&0x4200).ToString("X"));
        bank.Factory.Last!.Playing2460=0;now+=50;vm.StepFrame(0);Check((vm.NativeHostFlagsA5198&0x4200)==0x200,"the last voice ended: the music returns: "+(vm.NativeHostFlagsA5198&0x4200).ToString("X")+" 72094="+v.NativeField72094+" 72098="+v.NativeField72098+" gain="+music.Physical);now+=2000;vm.StepFrame(0);Check((vm.NativeHostFlagsA5198&0x4200)==0&&music.Physical==7500,"the music is back");
    }
    // 004118B6..00411956.
    private static void Auto()
    {
        var poll=typeof(Sys4Vm).GetMethod("PollNativeAutoMessage",Any)!;
        foreach(int mode in new[]{0,1})
        {
            var(vm,v,bank)=Real();uint now=500;var record=WorkspaceHostClockJournal.Record(0,0,()=>now,_=>{});vm.TimerState.AttachNativeClock(record.Clock.Bind(()=>0));vm.AudioState.AttachNativeSoundPlaying(record.Clock.BindSoundPlaying(()=>0,bank.Protocol));
            typeof(Sys4Vm).GetProperty("NativeField59390",Any)!.SetValue(vm,1);string? Poll()=>(string?)poll.Invoke(vm,null);
            v.SetNativeFields(0,0,0,0,1);typeof(Sys4VoiceTextPlaybackState).GetProperty("NativeField14918",Any)!.SetValue(v,mode);
            if(mode!=0)Check(Poll()==null&&v.NativeField7208C==1,"looped, no player: waits");
            WaitVoice965Tests.Run(vm,mode==0?0xC4u:0x1BDu,3);Check(Poll()==null&&v.NativeField7208C==1,"voice plays: waits, mode "+mode);
            var player=bank.Factory.Last!;if(mode==0)player.Playing2460=0;else{player.Loops2470=-1;Check(Poll()==null,"signed count");player.Playing2460=0;player.Loops2470=0;Check(Poll()==null,"a looped voice asks the count, not the playing word");player.Loops2470=1;}
            Check(Poll()=="native-auto-voice-delay"&&v.NativeField7208C==0&&vm.NativeAutoVoiceDelays==1,"heard: the voiced Auto timer starts, mode "+mode);
        }
    }
}
