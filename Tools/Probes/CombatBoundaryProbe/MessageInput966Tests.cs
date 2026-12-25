using Kamidori.Runtime;
using Kamidori.Scripting;

// One input while a story message waits (0x72, 00411390): the reaction, the way back to the
// same message, unchanged state, and the next click. Numeric state and hashes only.
// selection: <saved story slot>:<right|right5|space|up|left|rightkey|down|wheelup|wheeldown|pageup|log|bare|bare1>
// bare: staged state without message buttons and without right-click targets (71F30 = -1)
// bare1: the same with ReDrawTextOnKey staged to 1; this game has 0. The native redraw 00451E10 is not modelled and must stay refused.
// Wheel: 0048DD90 @0x20A sets the action bit of SYS4INI WHEELKEYUP=8 / WHEELKEYDOWN=9 (importer 00473780, 00474420 and 00474469).
// The message buttons of the scenes give key 8 to HISTORY.BIN (SC1150: the authored 0x97) and key 9 to nothing.
internal static class MessageInput966Tests
{
    internal static void Run(string root,string output,string selection)
    {
        var part=selection.Split(':');int slot=int.Parse(part[0]);string result="";
        ThreadPool.GetMaxThreads(out int workers,out int io);ThreadPool.SetMinThreads(Math.Min(256,workers),Math.Min(256,io));
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot),slot,(client,mode)=>
        {
            if(mode!=1)throw new InvalidDataException("Save "+slot+" is no story save.");
            var p=new MenuEntries957Tests.Player(client);
            try{result=Play(client,p,part[1]);}finally{var g=new List<string>();foreach(string x in p.Slow)Console.WriteLine("SLOW "+x);foreach(string x in trails??new())if(g.Count==0||g[^1]!=x)g.Add(x);Console.WriteLine("TRAIL "+string.Join(" ",g.Where(x=>!x.Contains("message-wait-pending")&&!x.Contains("sleep-pending")).TakeLast(60)));Console.WriteLine("WORST ms="+p.Worst.ToString("F1")+" slow="+p.Slow.Count+" faulted="+client.Session.Core.Vm.NativeRestoreFaulted817);}
            p.Detach();
        });
        Console.WriteLine("PASS966_MESSAGE_INPUT "+selection+" "+result);
    }
    private static List<string>? trails;
    private static int Count(object vm,string name)=>vm.GetType().GetProperty(name,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public)?.GetValue(vm) is int n?n:-1;
    private static string Play(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p,string kind)
    {
        var s=client.Session;var vm=s.Core.Vm;var device=s.RestoreDeviceInput788!;var clock=System.Diagnostics.Stopwatch.StartNew();
        void Check(bool ok,string why){if(!ok)throw new InvalidDataException("MessageInput966 "+kind+": "+why);}
        var pixels=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];
        string Hash(){s.CaptureNativeRestorePresentation897(pixels);return LoadAdmission946Tests.Hash(pixels)[..16];}
        Sys4VmTrace t=null!;Sys4Script? running=null;vm.ManagedInstruction+=(script,_)=>running=script;
        // Each manager pass ends in Sleep(2); its unfinished host passes run nothing.
        var trail=new List<string>();trails=trail;
        Sys4VmTrace Next(){Sys4VmTrace x;int n=0;do{x=p.Step();trail.Add(p.last+"@"+x.StopByteOffset.ToString("X")+"/"+x.StopLabel+"/"+x.StopReason);if(trail.Count>400)trail.RemoveRange(0,100);if(++n>300)throw new TimeoutException("short sleep never ends at "+p.last+"@"+x.StopByteOffset.ToString("X")+" flags="+vm.NativeHostFlagsA5198.ToString("X8"));}while(x.StopLabel=="native-short-sleep-pending"&&x.FrameExecutedInstructionCount==0);return x;}
        Sys4VmTrace Until(Func<bool> done,double seconds,string what)
        {
            var c=System.Diagnostics.Stopwatch.StartNew();
            do{t=Next();if(c.Elapsed.TotalSeconds>seconds)throw new TimeoutException(what+" not reached; at "+p.last+"@"+t.StopByteOffset.ToString("X")+" op="+t.StopOpcode.ToString("X")+" label="+t.StopLabel+" flags="+vm.NativeHostFlagsA5198.ToString("X8"));}while(!done());
            return t;
        }
        bool Pending()=>t.StopLabel=="native-message-wait-pending";
        void Stage(bool left,bool right,int x,int y,int wheel=0){p.Stage(new Sys4InputSnapshot(true,left,right,false,x,y,wheelDelta:wheel));device.CaptureMouseLevels(left,right,false);}
        // The pictures of 1.2 s: the wait mark and the scene may move on the clock.
        HashSet<string> Pictures(){var set=new HashSet<string>();var c=System.Diagnostics.Stopwatch.StartNew();while(c.ElapsedMilliseconds<1200){t=Next();Check(Pending(),"wait keeps pending, label "+t.StopLabel);set.Add(Hash());}return set;}
        (int At,int Return,uint Flags,string Records,int Completions,Dictionary<uint,int> Globals,Dictionary<uint,int> Locals,int Reads,int First,int Second,string Script) State()
        {
            var locals=new Dictionary<uint,int>();for(uint k=0;k<0x4000;k++)if(vm.TryGetLocalInteger(k,out int n))locals[k]=n;
            return (t.StopByteOffset,vm.NativeSavedInstructionByte716,vm.NativeHostFlagsA5198,vm.NativeAdvText!.InspectCurrentMessageRecords680(),vm.NativeMessageWaitCompletions,vm.CaptureGlobalDataSnapshot().Integers.ToDictionary(x=>x.Key,x=>x.Value),locals,vm.NativeAdvText.TimedShowCount,vm.EntryControlState.FirstTargetByteOffset,vm.EntryControlState.SecondTargetByteOffset,p.last);
        }
        Stage(false,false,4,4);Until(Pending,40,"first message");for(int n=0;n<30;n++){t=Next();Check(Pending(),"settled wait, label "+t.StopLabel);}
        var pictures=Pictures();var before=State();
        Console.WriteLine("BEFORE "+before.Script+"@"+before.At.ToString("X")+" flags="+before.Flags.ToString("X8")+" targets="+before.First.ToString("X")+","+before.Second.ToString("X")+" rightButton="+device.MouseBinding(1)+" regions="+vm.MouseRegionState.Regions.Count+" tracking="+vm.MouseRegionState.LifecycleLatch+" pictures="+pictures.Count);
        var labels=new List<string>();var scripts=new List<string>();
        void Note(){if(labels.Count==0||labels[^1]!=t.StopLabel)if(labels.Count<40)labels.Add(t.StopLabel);if(scripts.Count==0||scripts[^1]!=p.last)scripts.Add(p.last);}
        void Steps(int n){for(int k=0;k<n;k++){t=Next();Note();}}
        void Key(int code){device.CaptureVirtualKeyLevels(k=>k==code);device.QueueKeyDown(code,false);Steps(3);device.CaptureVirtualKeyLevels(_=>false);}
        void RightClick(int held=8){Stage(false,true,4,4);device.QueueMouseMessage(1,true);Steps(held);device.QueueMouseMessage(1,false);Stage(false,false,4,4);}
        string other="",shown="";
        try
        {
            // right: the button function of the saved configuration. right5: action 5, the engine default (00465A10).
            if(kind=="right5")Check(device.BindMouse(1,1),"mouse binding");
            if(kind is "bare" or "bare1")
            {
                vm.MouseRegionState.Reset();vm.EntryControlState.Register(-1,-1);before=before with{First=-1,Second=-1};
                Key(0x20);Key(0x26);Key(0x28);Check(Count(vm,"NativeMessageRedrawRefusals966")==0&&Pending(),"Space, up and down do nothing");
                // 004115B8..004115EF: the redraw needs 1<<WheelKeyUp or 1<<WheelKeyDown (here 0x300, so not Left) and ReDrawTextOnKey==1.
                var config=vm.NativeAdvText!.Config;Check(config.ReDrawTextOnKey==0&&config.WheelKeyUp==8&&config.WheelKeyDown==9,"settings of SYS4INI");
                if(kind=="bare1")typeof(Sys4NativeMessageConfig).GetField("<ReDrawTextOnKey>k__BackingField",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.SetValue(config,1);
                Key(0x25);Check(Count(vm,"NativeMessageRedrawRefusals966")==0&&Pending(),"Left does nothing");
                foreach(int turn in new[]{-120,120}){Stage(false,false,4,4,turn);Steps(1);Stage(false,false,4,4);Steps(2);}
                Check(Count(vm,"NativeMessageWheelKeys966")==2&&Count(vm,"NativeMessageRedrawRefusals966")==(kind=="bare1"?2:0),"the wheel is refused only when the redraw is on");Console.WriteLine("REFUSAL "+vm.NativeMessageRefusal966);
            }
            else if(kind.StartsWith("right")&&kind!="rightkey")RightClick(1);
            else if(kind=="wheelup"||kind=="wheeldown"){Stage(false,false,4,4,kind=="wheelup"?120:-120);t=Next();Note();Stage(false,false,4,4);}
            else if(kind=="log")
            {
                var r=vm.MouseRegionState.Regions.Where(x=>x.X>=0).OrderBy(x=>x.X).ToArray();Check(r.Length>=5,"message buttons");
                // The authored button whose callback calls HISTORY (resource 52).
                var source=running!;var hit=r.Single(x=>source.Instructions.Where(i=>i.ByteOffset>=Sys4Header.Size+x.TertiaryTargetWordOffset*4).TakeWhile(i=>i.Opcode!=5).Any(i=>i.Opcode==3&&i.Argument(0).Type==0&&i.Argument(0).RawValue==52)&&x.Right-x.X>4);
                int x0=(hit.X+hit.Right)/2,y0=(hit.Y+hit.Bottom)/2;Stage(false,false,x0,y0);Steps(10);device.QueueMouseMessage(0,true);device.QueueMouseMessage(0,false);Steps(3);Stage(false,false,4,4);
            }
            else Key(kind switch{"space"=>0x20,"up"=>0x26,"left"=>0x25,"rightkey"=>0x27,"down"=>0x28,"pageup"=>0x21,_=>throw new ArgumentException(kind)});
        }
        catch(Exception e)when(e.Message.StartsWith("stopped ",StringComparison.Ordinal)){Console.WriteLine("STOPPED "+e.Message);throw;}
        bool opens=kind is "right" or "right5" or "space" or "up" or "log" or "wheelup" or "pageup";
        if(opens)
        {
            // The other script has reached its input loop when it stops at one place for a second.
            string place="";var c=System.Diagnostics.Stopwatch.StartNew();var all=System.Diagnostics.Stopwatch.StartNew();
            while(c.ElapsedMilliseconds<1000){t=Next();Note();string now=p.last+"@"+t.StopByteOffset.ToString("X")+(p.last==before.Script?all.ElapsedMilliseconds.ToString():"");if(now!=place){place=now;c.Restart();}if(all.Elapsed.TotalSeconds>20)throw new TimeoutException("no other script waits for input; at "+place+" label="+t.StopLabel);}
            other=p.last;shown=Hash();Check(!pictures.Contains(shown),other+" changes the picture");
            if(kind is "right5" or "space")Check(other=="HIDEWIN.BIN","window hidden by "+other);if(kind is "up" or "log" or "wheelup" or "pageup")Check(other=="HISTORY.BIN","message log opened, not "+other);
            Console.WriteLine("OPEN "+place+" flags="+vm.NativeHostFlagsA5198.ToString("X8")+" transfer="+vm.ControlTransferState.TransferFlags.ToString("X8")+" picture="+shown);
            RightClick();Until(()=>{Note();return Pending()&&p.last==before.Script;},20,"return to the message");
        }
        else{for(int n=0;n<120;n++){t=Next();Note();}Check(Pending()&&p.last==before.Script,"the message still waits, label "+t.StopLabel);}
        Stage(false,false,4,4);for(int n=0;n<60;n++){t=Next();}
        var again=Pictures();var after=State();
        var changed=after.Globals.Where(x=>(before.Globals.TryGetValue(x.Key,out int o)?o:0)!=x.Value).Select(x=>"G"+x.Key.ToString("X")+":"+(before.Globals.TryGetValue(x.Key,out int o)?o:0)+">"+x.Value).ToArray();
        var scratch=after.Locals.Where(x=>(before.Locals.TryGetValue(x.Key,out int o)?o:0)!=x.Value).Select(x=>"L"+x.Key.ToString("X")+":"+(before.Locals.TryGetValue(x.Key,out int o)?o:0)+">"+x.Value).ToArray();
        Console.WriteLine("AFTER "+after.Script+"@"+after.At.ToString("X")+" flags="+after.Flags.ToString("X8")+" globals=["+string.Join(" ",changed)+"] locals=["+string.Join(" ",scratch)+"] commonPictures="+pictures.Intersect(again).Count()+"/"+again.Count);
        Console.WriteLine("PATH labels="+string.Join(">",labels)+" scripts="+string.Join(">",scripts));
        Console.WriteLine("COUNTS cancel="+Count(vm,"NativeMessageCancelRoutes966")+"/"+Count(vm,"NativeMessageCancelReturns966")+" wheel="+Count(vm,"NativeMessageWheelKeys966")+" refused="+Count(vm,"NativeMessageRedrawRefusals966")+" regions="+vm.NativeMessageRegionCallbacks+" pointer="+vm.InputState.CursorX+","+vm.InputState.CursorY);
        Check(after.At==before.At&&after.Return==before.Return&&after.Flags==before.Flags&&after.Script==before.Script,"same wait: "+before.At+"/"+after.At+" "+before.Return+"/"+after.Return+" "+before.Flags.ToString("X8")+"/"+after.Flags.ToString("X8"));
        Check(after.Records==before.Records,"message records: "+before.Records+" | "+after.Records);
        Check(after.Completions==before.Completions&&after.Reads==before.Reads,"the message did not advance");
        Check(after.First==before.First&&after.Second==before.Second,"right-click targets");
        Check(vm.InputState.PendingWheelDelta==0||!kind.StartsWith("wheel"),"wheel delta does not reach a later script");
        Check(pictures.Overlaps(again),"the same picture is shown again");
        device.QueueMouseMessage(0,true);device.QueueMouseMessage(0,false);
        Until(()=>vm.NativeMessageWaitCompletions>before.Completions,10,"click");Until(()=>Pending()&&t.StopByteOffset!=before.At||p.last=="BUNKI.BIN"&&t.StopByteOffset==0xCC8,40,"next message or choice");
        return "same="+before.Script+"@"+before.At.ToString("X")+" next="+p.last+"@"+t.StopByteOffset.ToString("X")+(other.Length==0?"":" via "+other)+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1");
    }
}
