using Kamidori.Runtime;
using Kamidori.Scripting;

// Voices in a session loaded from an original story save, on its real Sound (muted by the diagnostic gain).
// selection: <slot>[:filter][:off] or <slot>:history (970: a voice heard again from the message log). Prints ids, states and times only.
internal static class VoiceSession968Tests
{
    internal sealed class Watch
    {
        private readonly Sys4Vm vm;private readonly Sys4CanonicalSoundHost sound;private readonly System.Diagnostics.Stopwatch clock=System.Diagnostics.Stopwatch.StartNew();private double began=-1;private int id;private bool skipped;
        internal readonly List<(int Id,double Milliseconds)> Plays=new();internal int Stored,Queries;
        internal Watch(Sys4CanonicalRestoreClient832 client){vm=client.Session.Core.Vm;sound=client.Sound;vm.ManagedInstruction+=Before;}
        private void Before(Sys4Script script,Sys4Instruction i)
        {
            if(began>=0){double ms=clock.Elapsed.TotalMilliseconds-began;began=-1;if(skipped)Stored++;else{Plays.Add((id,ms));if(vm.VoiceTextPlaybackState.NativeField14914!=0&&sound.Protocol.Query(12)==0)Queries++;}}
            if(i.Opcode is not(0xC4 or 0x1BD))return;id=vm.ReadReplayOperand698(i.Argument(0));skipped=(vm.NativeHostFlagsA5198&0x08000000u)!=0;began=clock.Elapsed.TotalMilliseconds;
        }
        internal void Detach()=>vm.ManagedInstruction-=Before;
        internal string Report()
        {
            var v=sound.VoiceStreams968;var slow=Plays.Where(p=>p.Milliseconds>16.67).ToArray();var order=Plays.Select(p=>p.Milliseconds).OrderBy(x=>x).ToArray();
            return "VOICE968 played="+Plays.Count+" stored="+Stored+" silentAfterStart="+Queries+" median="+(order.Length==0?0:order[order.Length/2]).ToString("F1")+" worst="+(order.Length==0?0:order[^1]).ToString("F1")+" above16.67="+slow.Length+" ["+string.Join(" ",slow.Select((p,_)=>p.Id.ToString("X")+"="+p.Milliseconds.ToString("F1")))+"] replayed="+v.Replayed968+" unforeseen="+v.Unforeseen968+" direct="+v.Direct968+" rebuilt="+v.Rebuilt+" waits="+v.Waits968+"/"+v.WaitWorst968.ToString("F1")+" keptMB="+(v.VoiceBytes968/1048576.0).ToString("F1");
        }
    }
    internal static void Run(string root,string output,string selection)
    {
        var part=selection.Split(':');int slot=int.Parse(part[0]);bool filter=part.Contains("filter"),off=part.Contains("off");string result="";
        ThreadPool.GetMaxThreads(out int workers,out int io);ThreadPool.SetMinThreads(Math.Min(256,workers),Math.Min(256,io));
        bool loaded=false;
        void Loaded(Sys4CanonicalSession s)
        {
            // The complete load, before the first frame lets the story go on: music and effects are restored, no voice is started.
            var vm=s.Core.Vm;var v=vm.VoiceTextPlaybackState;loaded=v.HasNativeVoice968&&!vm.AudioState.QueryChannelPlaying(12)&&vm.AudioState.QueryChannelLoops968(12)==0&&vm.AudioState.VoicePlayRequestCount==0&&v.NativeField14930==0&&v.NativeField7209C==0&&v.NativeField14934==0&&v.NativeField7208C==0;
            Console.WriteLine("LOADED voice="+(loaded?"none":"STARTED")+" bgm="+vm.AudioState.BgmSoundId+" musicPlaying="+vm.AudioState.QueryChannelPlaying(11));if(!loaded)throw new InvalidDataException("VoiceSession968: loading starts a voice");
        }
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot),slot,(client,_)=>{if(!loaded)throw new InvalidDataException("VoiceSession968: load hook");var p=new MenuEntries957Tests.Player(client);var watch=new Watch(client);try{result=part.Contains("history")?History(client,p,watch):Play(client,p,filter,off);}finally{Console.WriteLine(watch.Report());Console.WriteLine("SLOWCOUNT "+p.Slow.Count+" worst="+p.Worst.ToString("F1"));foreach(string x in p.Slow)Console.WriteLine("SLOW "+x);watch.Detach();}p.Detach();},beforeFirst962:Loaded);
        Console.WriteLine("PASS968_VOICE_SESSION "+selection+" "+result);
    }
    // The log keeps messages whose voices are no longer prepared (the oldest are dropped; a skip loads none). All are dropped here;
    // the log must ask for those of its page, and the click on a message must not decode.
    private static string History(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p,Watch watch)
    {
        var s=client.Session;var vm=s.Core.Vm;var streams=client.Sound.VoiceStreams968;var device=s.RestoreDeviceInput788!;const System.Reflection.BindingFlags any=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        void Check(bool ok,string why){if(!ok)throw new InvalidDataException("VoiceSession968 history: "+why+" at "+p.last);}
        Sys4VmTrace t=null!;void Until(Func<bool> done,string what,double seconds=40){var c=System.Diagnostics.Stopwatch.StartNew();do{t=p.Step();if(c.Elapsed.TotalSeconds>seconds)throw new TimeoutException(what+" at "+p.last+"@"+t.StopByteOffset.ToString("X")+" "+t.StopLabel);}while(!done());}
        void Point(int x,int y,int wheel=0)=>p.Stage(new Sys4InputSnapshot(true,false,false,false,x,y,wheelDelta:wheel));
        Point(4,4);Until(()=>t.StopLabel=="native-message-wait-pending","first message");
        for(int n=0;n<8;n++){int now=vm.NativeMessageWaitCompletions;device.QueueMouseMessage(0,true);device.QueueMouseMessage(0,false);Until(()=>t.StopLabel=="native-message-wait-pending"&&vm.NativeMessageWaitCompletions!=now,"next message");}
        Until(()=>streams.VoicesIdle968,"voices at rest");var kept=(System.Collections.IDictionary)typeof(Sys4NativeOggPreparedStreams).GetField("kept968",any)!.GetValue(streams)!;int dropped=kept.Count;kept.Clear();
        Point(4,4,120);p.Step();Point(4,4);Until(()=>p.last=="HISTORY.BIN","message log");p.Settle();Check(p.last=="HISTORY.BIN","the log stays open");Until(()=>streams.VoicesIdle968,"page voices");
        int[] ready=kept.Keys.Cast<int>().ToArray();int row=0,x=0,y=0,plays=watch.Plays.Count;
        // The first message under the pointer that has a voice; its click plays it.
        for(y=30;y<560&&watch.Plays.Count==plays;y+=30)for(x=60;x<960&&watch.Plays.Count==plays;x+=100)
        {
            Point(x,y);for(int n=0;n<6;n++)p.Step();row=p.L(0x267);if(row is <9 or >=15)continue;
            p.Press(false,new[]{x,y});for(int n=0;n<10&&watch.Plays.Count==plays;n++)p.Step();Check(p.last=="HISTORY.BIN","the click leaves the log open");x+=1000;
        }
        Check(watch.Plays.Count>plays,"no message of the page plays a voice");var play=watch.Plays[^1];Check(client.Sound.Protocol.Query(12)!=0,"the voice plays");
        Check(ready.Contains(play.Id),"the voice was not prepared by the page: "+play.Id.ToString("X")+" of "+string.Join(",",ready.Select(k=>k.ToString("X"))));
        return "dropped="+dropped+" page="+string.Join(",",ready.Select(k=>k.ToString("X")))+" row="+row+" voice="+play.Id.ToString("X")+" ms="+play.Milliseconds.ToString("F1");
    }
    private static string Play(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p,bool filter,bool off)
    {
        var s=client.Session;var vm=s.Core.Vm;var v=vm.VoiceTextPlaybackState;var bank=client.Sound.Protocol;void Check(bool ok,string why){if(!ok)throw new InvalidDataException("VoiceSession968: "+why+" at "+p.last);}
        Check(vm.AudioState.NativeSoundPlayingRecorded&&v.NativeField14914!=0,"the fixture's voice switch is on");if(off)v.NativeField14914=0;if(filter)vm.SuppressVoiceForExternalCallPredicate=_=>true;
        var clock=System.Diagnostics.Stopwatch.StartNew();int clicked=-1;uint F()=>vm.NativeHostFlagsA5198;
        Sys4VmTrace Until(Func<Sys4VmTrace,bool> done,double seconds,bool click,string what)
        {
            double limit=clock.Elapsed.TotalSeconds+seconds;while(true)
            {
                var t=p.Step();if(done(t))return t;if(clock.Elapsed.TotalSeconds>limit)throw new TimeoutException(what+" at "+p.last+" "+t.StopLabel);
                if(click&&t.StopLabel=="native-message-wait-pending"&&vm.NativeMessageWaitCompletions!=clicked){clicked=vm.NativeMessageWaitCompletions;s.RestoreDeviceInput788!.QueueMouseMessage(0,true);s.RestoreDeviceInput788.QueueMouseMessage(0,false);}
            }
        }
        // 2. The first voice of the story plays, and the music is lower while it does.
        int first=vm.AudioState.VoiceBackendStartCount,known=v.NativeField14930;Until(t=>vm.AudioState.VoiceBackendStartCount!=first&&bank.Query(12)!=0||off&&v.NativeField14930!=known,60,true,"no voice");
        if(off){Check(v.NativeField7208C==0,"voice off: no player");return "off id="+v.NativeField14930.ToString("X");}
        int id=v.NativeField14930;Check(bank.ReadKnownChannel(12)!=null&&vm.AudioState.QueryChannelPlaying(12)&&v.NativeField7208C==1,"the voice plays");
        Check(bank.ReadGainBypass(12)==(filter?1:0),"gain word");int fades=v.VoiceFadeActivationCount;bool lowered=(F()&0x4000)!=0;double at=clock.Elapsed.TotalSeconds;bool early=false;
        // 3. The music comes back only when the voice has ended, and only if 72094 allows it.
        Until(t=>{bool plays=bank.Query(12)!=0;if(plays&&lowered&&(F()&0x4000)==0)early=true;return !plays;},40,false,"the voice does not end");double heard=clock.Elapsed.TotalSeconds-at;
        for(int n=0;n<40;n++)p.Step();Check(!early,"the music stays low while the voice plays");Check(!lowered||(F()&0x4000)==0==(v.NativeField72094!=0&&(v.NativeField72098&1)==0),"the music returns after the voice: flags="+F().ToString("X")+" 72094="+v.NativeField72094);
        string music="lowered="+lowered+" fades="+fades+" flagsAfter="+F().ToString("X")+" 72094="+v.NativeField72094;
        // 4. Auto: the message goes on by itself, but not while its voice plays.
        int starts=vm.AudioState.VoiceBackendStartCount,waits=0;Until(t=>vm.AudioState.VoiceBackendStartCount!=starts,60,true,"no second voice");typeof(Sys4Vm).GetProperty("NativeField59390",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public)!.SetValue(vm,1);
        int autos=vm.NativeAutoMessageCompletions,delays=vm.NativeAutoVoiceDelays;bool too=false;int voice=v.NativeField14930;at=clock.Elapsed.TotalSeconds;
        Until(t=>{if(t.StopLabel=="native-message-wait-pending"){waits++;if(vm.NativeAutoMessageCompletions!=autos&&v.NativeField14930==voice&&bank.Query(12)!=0)too=true;}return vm.NativeAutoMessageCompletions!=autos;},60,false,"Auto does not go on");
        Check(!too&&waits>0&&vm.NativeAutoVoiceDelays>delays&&bank.Query(12)==0,"Auto waited for the voice");double auto=clock.Elapsed.TotalSeconds-at;Check(!vm.NativeRestoreFaulted817,"session is alive");
        return "first="+id.ToString("X")+" heardSeconds="+heard.ToString("F1")+" "+music+" auto="+voice.ToString("X")+" autoSeconds="+auto.ToString("F1");
    }
}
