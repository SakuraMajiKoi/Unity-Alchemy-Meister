using System.Reflection;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

// 0x27 (0041B070, strips), 0x227 (0042B230, read a rotation) and 0x22E (00421940, rotation of the view record).
internal static class Opcodes970Tests
{
    private static int checks;
    private static void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Opcodes970: "+why);}
    private static uint Raw(float x)=>unchecked((uint)BitConverter.SingleToInt32Bits(x));

    private sealed class Device:ISys4NativeTargetTransitionHost
    {
        internal readonly List<string> Calls=new();internal readonly List<int[]> Draws=new();internal (int,int) Size=(1024,576);internal bool Fade;
        public int Device9D738=>1;public int OuterCompositeB61C=>1;public int SelectedTargetB548=>-1;
        public (int Width,int Height) ReadSourceSize(int id){Calls.Add("size"+id);return Size;}
        public void BeginDevice()=>Calls.Add("begin");public void SaveAndResetOuterMatrix()=>Calls.Add("save");
        public void RestoreOuterMatrix()=>Calls.Add("restore");public void EndDevice()=>Calls.Add("end");public void Present()=>Calls.Add("present");
        public void Draw(int id,Sys4NativeSourceRectangle r,float x,float y,uint argb)
        {if(!Fade&&argb!=uint.MaxValue)throw new InvalidDataException("strip colour "+argb.ToString("X"));Draws.Add(new[]{id,r.Left,r.Top,r.Right,r.Bottom,(int)x,(int)y});}
        public void ReportSizeMismatch(int s,int sw,int sh,int d,int dw,int dh)=>Calls.Add("mismatch");
        public bool CreateTarget(int id,int w,int h)=>true;public bool FillTarget(int id,Sys4NativeSourceRectangle r,uint rgb,int alpha)=>true;public bool ReleaseTarget(int id)=>true;
        internal void Clear(){Calls.Clear();Draws.Clear();}
    }
    private static int[] Rect(Sys4NativeSourceRectangle r)=>new[]{r.Left,r.Top,r.Right,r.Bottom};
    private static string Refusal(Action run){try{run();return "";}catch(NotSupportedException e){return e.Message;}}

    // Every setup and pass against the results of the native instructions (tools/strip_oracle.py).
    private static string Strips(string root)
    {
        using var file=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"Tools/Artifacts/Save970Opcodes/strip-cases.json")));
        static int[] Ints(JsonElement e)=>e.EnumerateArray().Select(x=>x.GetInt32()).ToArray();
        int cases=0,refused=0,passes=0,draws=0;
        foreach(var c in file.RootElement.GetProperty("cases").EnumerateArray())
        {
            int mode=c.GetProperty("mode").GetInt32(),count=c.GetProperty("count").GetInt32();int[] region=Ints(c.GetProperty("region")),size=Ints(c.GetProperty("size"));string label="mode"+mode+" count"+count+" region"+string.Join(",",region);cases++;
            var host=new Device{Size=(size[0],size[1])};var t=new Sys4NativeTargetTransition(host,1024,576);
            foreach(var(name,value)in new[]{("Left2000",region[0]),("Top2004",region[1]),("Right2008",region[2]),("Bottom200C",region[3])})
                typeof(Sys4NativeTargetTransition).GetProperty(name,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(t,value);
            if(c.GetProperty("result").ValueKind==JsonValueKind.Null)
            {refused++;Check(Refusal(()=>t.SetupStripes(2,count,mode)).Contains("inexact stripe division")&&!host.Calls.Contains("present")&&host.Draws.Count==0,label+" is refused before a picture");continue;}
            t.SetupStripes(2,count,mode);
            Check(host.Calls.SequenceEqual(new[]{"size2","present"})&&host.Draws.Count==0,label+" setup calls");
            Check(Rect(t.Rectangle2010).SequenceEqual(Ints(c.GetProperty("rect")))&&t.Source1FC0==2&&t.Mode1FBC==mode&&t.Count2020==count&&t.Alpha1FB8==0,label+" setup words");
            if(mode<8)Check(t.Stride2024==0,label+" leaves 2024");
            foreach(var p in c.GetProperty("passes").EnumerateArray())
            {
                host.Clear();bool pending=t.AdvanceStripes(p.GetProperty("ticks").GetInt32());passes++;
                var native=p.GetProperty("draws").EnumerateArray().Select(Ints).ToArray();draws+=native.Length;
                Check(pending==(p.GetProperty("result").GetInt32()!=0),label+" result of pass "+passes);
                Check(host.Calls.SequenceEqual(p.GetProperty("order").EnumerateArray().Select(x=>x.GetString()!)),label+" call order");
                Check(host.Draws.Count==native.Length,label+" draw count "+host.Draws.Count+"/"+native.Length);
                for(int k=0;k<native.Length;k++)if(!host.Draws[k].SequenceEqual(native[k]))Check(false,label+" strip "+k+": "+string.Join(",",host.Draws[k])+" native "+string.Join(",",native[k]));
                Check(Rect(t.Rectangle2010).SequenceEqual(Ints(p.GetProperty("rect"))),label+" 2010 after the pass");
                if(mode<8)Check(t.Alpha1FB8==p.GetProperty("p").GetInt32(),label+" 1FB8 after the pass");
            }
        }
        Check(cases==132&&refused==22&&passes==746&&draws==21283,"oracle size "+cases+"/"+refused+"/"+passes+"/"+draws);
        // The table of the contract, written out once more: 1024x576, 64 strips.
        foreach(int mode in new[]{4,5,6,7})
        {
            int q=mode<6?16:9;var host=new Device();var t=new Sys4NativeTargetTransition(host,1024,576);t.SetupStripes(2,64,mode);int n=0;bool more=true;
            while(more)
            {
                host.Clear();more=t.AdvanceStripes(0);n++;Check(host.Draws.Count==64,"64 strips");
                for(int i=0;i<64;i++)
                {
                    int[] r=mode switch{4=>new[]{q*i,0,q*i+n,576},5=>new[]{1024-q*i-n,0,1024-q*i,576},6=>new[]{0,q*i,1024,q*i+n},_=>new[]{0,576-q*i-n,1024,576-q*i}};
                    Check(host.Draws[i].SequenceEqual(new[]{2,r[0],r[1],r[2],r[3],r[0],r[1]}),"mode"+mode+" pass"+n+" strip"+i);
                }
            }
            Check(n==q&&t.StripeSteps==q&&t.StripeDraws==64*q,"r=0 needs exactly "+q+" passes, actual "+n);
            t.SetupStripes(2,64,mode);host.Clear();Check(!t.AdvanceStripes(0x10000000)&&t.Alpha1FB8==q&&host.Draws.Count==64,"a click ends mode"+mode+" with a complete picture");
        }
        // 1FBC is shared with the fades: mode 4 exists in both, the pumps do not mix.
        var both=new Sys4NativeTargetTransition(new Device{Fade=true},1024,576);both.SetupStripes(2,64,4);bool threw=false;try{both.Advance(0);}catch(InvalidOperationException){threw=true;}Check(threw,"fade pump refuses strips");
        both.Start(1,2,30,0);threw=false;try{both.AdvanceStripes(0);}catch(InvalidOperationException){threw=true;}Check(threw&&both.Advance(0),"strip pump refuses a cross-fade");
        foreach(int mode in new[]{3,10,11,12})Check(Refusal(()=>both.SetupStripes(2,64,mode)).Contains("mode "+mode),"mode "+mode+" stays refused");
        return "cases="+cases+" refused="+refused+" passes="+passes+" draws="+draws;
    }

    private sealed class Input:ISys4NativeFlaggedInputHost
    {internal uint Edge;public uint ReadHeldActionMask()=>0;public uint ReadFlaggedActionMask()=>0;public uint ReadConsumingActionMask(){uint e=Edge;Edge=0;return e;}public void ConsumeEdges(){}}
    private sealed class Bgm:ISys4NativeBgmFadeBackend
    {
        public int ReadStoredBaseVolume()=>10000;public void SetBaseAndPhysicalVolume(int v){}public void StoreBaseVolume(int v){}public void ApplyPhysicalVolume(int v){}
        public void Start(int id,int loop){}public bool IsPlaying()=>false;public void Stop(){}
    }
    private sealed class Range:ISys4NativeRangeRenderHost,ISys4NativeConfiguredViewOwner,ISys4NativeRawRecordOwner
    {
        internal readonly Sys4PreparedConfiguredViewHost View;private readonly Sys4NativeGraphicsWaitState manager;
        public Sys4NativeConfiguredViewState ConfiguredViewState{get;}public Sys4NativeRecordRegistry NativeRecordRegistry{get;}
        internal Range(Sys4PreparedConfiguredViewHost view,Sys4NativeGraphicsWaitState m,Sys4NativeConfiguredViewState s,Sys4NativeRecordRegistry r){View=view;manager=m;ConfiguredViewState=s;NativeRecordRegistry=r;}
        public int SelectedTargetB548=>0;public int OuterCompositeB61C=>1;public int DeviceMode48C=>0;public int OverlayB634=>0;public int PhysicalBeginScene()=>0;public int PhysicalEndScene()=>0;
        public void SelectTarget(int id)=>throw new InvalidOperationException();public void SaveAndResetOuterMatrix(){}public void RestoreOuterMatrix(){}
        public void UpdateConfiguredView()=>View.Update(manager.ClockB56C);public void UpdateQueuedWork(uint clock,Sys4NativeGraphicsWaitState m){}
        public void UpdateRecordAndDraw(int id,uint clock,Sys4NativeGraphicsWaitState m)=>throw new InvalidOperationException();public void DrawOverlay()=>throw new InvalidOperationException();
        public void PublishTarget38()=>throw new InvalidOperationException();public void PresentBackbuffer()=>throw new InvalidOperationException();public void ClearQueuedWork(){}
    }
    private sealed class World
    {
        internal readonly Sys4Header Header;internal readonly Sys4Vm Vm=new();internal readonly Sys4NativeGraphicsWaitState Manager;internal readonly Sys4NativeRecordRegistry Records;internal readonly Sys4NativeConfiguredViewState View;
        internal readonly Sys4PreparedConfiguredViewHost Prepared;internal readonly Device Device=new();internal readonly Sys4NativeTargetTransition Transition;internal readonly Input Keys=new();internal uint Now=1000;internal int Skip;
        internal World(Sys4Header header)
        {
            Header=header;Vm.EnableNativeInputBankShadow();Vm.StartRootScript(Script(0x1f6),"OPCODES970.BIN");Manager=new(Vm.TransitionState);Records=new(Manager);View=new(Manager);
            var identity=new uint[16];for(int n=0;n<16;n++)identity[n]=n%5==0?Raw(1):0;
            var pivot=new Sys4PreparedWindowPivotHost(View,Manager,()=>1,()=>throw new InvalidOperationException(),()=>throw new InvalidOperationException());
            Prepared=Sys4PreparedConfiguredViewHost.CreateWindowAdjusted(View,Manager,identity,pivot);
            var range=new Sys4NativeRangeRenderPass(Vm.RenderState,Records,new Sys4NativeDeviceSceneState(0,0,0),Manager,new Range(Prepared,Manager,View,Records));
            var(_,journal)=WorkspaceHostClockJournal.Record(0,0,()=>Now,_=>{});
            Vm.AttachRecordedNativePresentation(journal.Bind(()=>0),(ISys4NativeFlaggedInputHost)journal.BindInput(()=>0,Keys),journal.BindBgm(()=>0,new Bgm()),()=>true,
                new Sys4PreparedGraphicsWaitHost(Vm,Manager,range,()=>Skip),new Sys4NativeSurfaceTransitionQueue(Manager),_=>{},range);
            Transition=new(Device,1024,576);
        }
        internal void AttachTransition()=>typeof(Sys4Vm).GetField("_nativeTargetTransition",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(Vm,Transition);
        private Sys4Script Script(int op,params Sys4Argument[] args)=>new(Header,new[]{new Sys4Instruction(60,(uint)op,"numeric970",args),new Sys4Instruction(64+8*args.Length,2,"end",Array.Empty<Sys4Argument>())},68+8*args.Length);
        internal Sys4VmTrace Run(int op,params Sys4Argument[] args){Vm.StartRootScript(Script(op,args),"OPCODES970.BIN");return Vm.StepFrame(1);}
        internal void Good(int op,params Sys4Argument[] args){var t=Run(op,args);Check(t.StopReason is not (Sys4VmStopReason.InvalidOperand or Sys4VmStopReason.UnsupportedOpcode),op.ToString("X")+" runs: "+t.StopReason+" "+t.StopLabel);}
        internal void Refused(string part,int op,params Sys4Argument[] args){var t=Run(op,args);Check(t.StopReason==Sys4VmStopReason.InvalidOperand&&t.StopLabel.Contains(part),op.ToString("X")+" refusal '"+part+"', actual "+t.StopReason+" "+t.StopLabel);}
        internal int G(uint k)=>Vm.TryGetGlobalInteger(k,out int n)?n:int.MinValue;
    }
    private static Sys4Argument L(int x)=>new(0,unchecked((uint)x));private static Sys4Argument F(float x)=>new(1,Raw(x));private static Sys4Argument I(uint k)=>new(3,k);
    private static readonly Sys4Argument Bad=new(98,0),Worse=new(99,0);

    private static void Strips27(Sys4Header header)
    {
        var w=new World(header);w.Refused("Native 0x27 transition (0041B070/0043CE80) requires",0x27,L(2),L(40),L(64),L(3));w.AttachTransition();var vm=w.Vm;var t=w.Transition;
        w.Refused("0x62",0x27,Worse,Worse,Worse,Bad);Check(vm.EntryControlState.Progress==9,"progress 9");
        w.Refused("Native 0x27 negative",0x27,L(2),L(40),L(64),L(-1));w.Refused("Native 0x27 direction above4",0x27,L(2),L(40),L(64),L(5));w.Refused("0x62",0x27,Worse,Worse,Bad,L(3));
        Check(w.Device.Calls.Count==0,"refusals draw nothing");
        // Count below 1 and the skip bit: one complete picture, operand 2 is never read, no wait.
        foreach(bool skipped in new[]{false,true})
        {
            if(skipped)vm.TransitionState.SetNativeControlFlag(0x08000000);w.Device.Clear();w.Good(0x27,L(2),Bad,L(skipped?64:0),L(3));
            Check((vm.NativeHostFlagsA5198&0x10)==0&&w.Device.Draws.Count==1&&w.Device.Draws[0].SequenceEqual(new[]{2,0,0,1024,576,0,0}),"immediate picture, skip="+skipped);
            vm.TransitionState.ClearNativeControlFlag(0x08000000);
        }
        w.Refused("inexact stripe division",0x27,L(2),L(40),L(63),L(3));Check((vm.NativeHostFlagsA5198&0x10)==0,"no wait after a refused division");
        // The authored form of SC1050: 2, 40, 64, 3. Nine passes of 40 ms; the next instruction waits for all of them.
        w.Device.Clear();w.Now=5000;var trace=w.Run(0x27,L(2),L(40),L(64),L(3));
        Check(trace.StopReason==Sys4VmStopReason.Waiting&&trace.StopLabel=="native-transition-requested"&&trace.StopOpcode==0x27&&t.Mode1FBC==7&&t.StripeTimer.Duration==40&&(vm.NativeHostFlagsA5198&0x10)!=0,"requested: "+trace.StopLabel);
        int shown=0,polls=0;uint begin=w.Now;
        while(true)
        {
            w.Now+=10;w.Device.Clear();trace=vm.StepFrame(1);polls++;Check(trace.StopOpcode==0x27&&polls<200,"the pump names 0x27: "+trace.StopOpcode.ToString("X")+" "+trace.StopLabel);
            if(w.Device.Draws.Count>0){shown++;Check(w.Device.Draws.Count==64&&w.Device.Draws[63].SequenceEqual(new[]{2,0,9-shown,1024,9,0,9-shown}),"pass "+shown);}
            if(trace.StopLabel=="native-transition-completed")break;Check(trace.StopLabel=="native-transition-pending","pending");
        }
        Check(shown==9&&(vm.NativeHostFlagsA5198&0x10)==0,"nine passes, actual "+shown);uint took=w.Now-begin;Check(took is >=320 and <=400,"nine passes at 40 ms, actual "+took);
        // Interval 0, and a click with the effect skip setting.
        w.Good(0x27,L(2),L(0),L(64),L(1));w.Skip=1;w.Keys.Edge=0x10;w.Device.Clear();trace=vm.StepFrame(1);
        Check(trace.StopLabel=="native-transition-completed"&&w.Device.Draws.Count==64&&t.Mode1FBC==5&&t.Alpha1FB8==16,"click completes in one pass: "+trace.StopLabel);w.Skip=0;
        // Selector 4 of 0x27 is selector 0 of 0x28.
        var seen=new List<string>[2];for(int k=0;k<2;k++){w.Device.Clear();w.Good(k==0?0x27:0x28,L(2),L(0),L(64),L(k==0?4:0));Check(t.Mode1FBC==8,"mode 8");while((vm.NativeHostFlagsA5198&0x10)!=0){w.Now+=1;vm.StepFrame(1);}seen[k]=w.Device.Draws.Select(d=>string.Join(",",d)).ToList();}
        Check(seen[0].Count>64&&seen[0].SequenceEqual(seen[1]),"mode 8 is the same transition");
        w.Refused("Native 0x28 direction above4",0x28,L(2),L(40),L(64),L(5));w.Refused("mode 10",0x28,L(2),L(40),L(64),L(2));
    }

    private static void Read227(Sys4Header header)
    {
        var w=new World(header);var vm=w.Vm;w.Records.PrepareRotationCommands();Sys4Argument[] To(int id)=>new[]{I(600),L(id),I(601),I(602),I(603),I(604)};
        void Fill(){for(uint k=600;k<605;k++)vm.SetGlobalInteger(k,77);}void Is(string why,params int[] v){for(uint k=0;k<5;k++)Check(w.G(600+k)==v[k],why+" cell "+k+"="+w.G(600+k));}
        w.Good(0x1fb,L(400),L(43),L(0),L(0),L(1),L(1),L(0),L(0));w.Good(0x1fe,L(400),L(0),L(0),L(1),L(30));
        Fill();int count=w.Records.Count;w.Good(0x227,To(400));Is("found",0,0,0,1,30);Check(vm.EntryControlState.Progress==13&&w.Records.Count==count,"progress 13, nothing created");
        Fill();w.Good(0x227,To(-9));Is("missing",1,77,77,77,77);Check(w.Records.Count==count,"a missing id is not created");
        // The active bit is not tested.
        w.Good(0x1fe,L(401),L(0),L(1),L(0),L(-45));Check((w.Records.RequireExisting(401).Word(0)&1)==0,"inactive record");Fill();w.Good(0x227,To(401));Is("inactive",0,0,1,0,-45);
        // A running 0x21F shows only in 2D4..2E0; the result changes when it ends.
        w.Good(0x21f,L(400),L(0),L(100),L(0),L(1),L(0),L(90));var record=w.Records.RequireExisting(400);
        foreach(var(clock,ended)in new[]{(2000u,false),(2050u,false),(2100u,true)})
        {
            w.Manager.ObserveClock(clock);Check(w.Manager.BeginManager(true),"pass");record.PrepareFiniteMatrices(clock,false);w.Manager.EndManager();Fill();w.Good(0x227,To(400));
            if(ended)Is("ended",0,0,1,0,90);else Is("running",0,0,0,1,30);
        }
        // Float cells receive the exact words; an integer cell the conversion of the other record getters.
        w.Good(0x1fe,L(400),F(.25f),F(-.5f),F(.75f),F(33.75f));w.Good(0x227,I(600),L(400),new(4,701),new(4,702),new(4,703),new(4,704));
        foreach(var(k,x)in new[]{(701u,.25f),(702u,-.5f),(703u,.75f),(704u,33.75f)})Check(vm.TryGetGlobalFloat(k,out float f)&&Raw(f)==Raw(x),"float cell "+k);
        Fill();w.Good(0x227,To(400));w.Good(0x217,L(400),F(.25f),F(-.5f),F(33.75f));w.Good(0x218,L(400),I(611),I(612),I(613));Check(w.G(601)==w.G(611)&&w.G(602)==w.G(612)&&w.G(604)==w.G(613)&&w.G(604)==33,"integer conversion "+w.G(602)+" "+w.G(604));
        // Order and refusals.
        w.Refused("0x62",0x227,Worse,Bad,Worse,Worse,Worse,Worse);w.Refused("expects 6",0x227,I(600),L(400));
        Fill();w.Refused("0x62",0x227,Worse,L(400),I(601),I(602),I(603),Bad);Check(w.G(601)==0&&w.G(600)==77,"operand 1 is written last");
        var words=new uint[185];record.CopyWordsTo(words);words[0x204/4]=0x7FC00000;record.RestoreRetainedWords(words);Fill();w.Refused("exceptional",0x227,To(400));Check(w.G(600)==77&&w.G(604)==77,"exceptional angle is refused");
    }

    private static string View22E(Sys4Header header)
    {
        var bare=new Sys4Vm();bare.StartRootScript(new Sys4Script(header,new[]{new Sys4Instruction(60,0x22E,"numeric970",new[]{L(0),L(700),L(0),L(0),L(1),L(0)})},112),"BARE970.BIN");var stop=bare.StepFrame(1);
        Check(stop.StopReason==Sys4VmStopReason.InvalidOperand&&stop.StopLabel.Contains("requires the attached configured view"),"no view owner: "+stop.StopLabel);
        var w=new World(header);var vm=w.Vm;var view=w.View;var m=w.Manager;w.Refused("prepared rotation",0x22E,L(0),L(700),L(0),L(0),L(1),L(0));w.Records.PrepareRotationCommands();
        w.Good(0x229,L(0),L(5),L(0),L(0),L(0));w.Good(0x1fb,L(500),L(43),L(0),L(0),L(1),L(1),L(0),L(0));var record=w.Records.RequireExisting(500);int passes=0;
        void Pass(uint clock)
        {
            m.ObserveClock(clock);Check(m.BeginManager(true),"pass");w.Prepared.Update(clock);record.PrepareFiniteMatrices(clock,false);m.EndManager();passes++;
            for(int b=0;b<3;b++)for(int n=0;n<16;n++)if(view.PreparedWord(b,n)!=record.PreparedWord(b,n))Check(false,"clock "+clock+" block "+b+" word "+n);
            foreach(int at in new[]{0x34,0x3c,0x40,0x44,0x50,0x54,0x58,0x1ec,0x1f0,0x1f4,0x1f8,0x1fc,0x200,0x204,0x208,0x2d4,0x2d8,0x2dc,0x2e0})Check(view.RecordWord(at)==record.Word(at),"clock "+clock+" word "+at.ToString("X"));
            for(int at=0xec;at<0x16c;at+=4)Check(view.RecordWord(at)==record.Word(at),"clock "+clock+" word "+at.ToString("X"));Check((view.RecordWord(0)&2)==(record.Word(0)&2),"finite bit");
        }
        // The same command to the view (0x22E) and to an ordinary active record (0x21F).
        void Both(int delay,int duration,Sys4Argument x,Sys4Argument y,Sys4Argument z,Sys4Argument a)
        {
            var before=Enumerable.Range(0,185).Select(n=>view.RecordWord(4*n)).ToArray();w.Good(0x22E,L(delay),L(duration),x,y,z,a);
            Check(vm.EntryControlState.Progress==13&&m.DirtyB574==1&&m.PendingB57C==1,"progress, dirty, pending");
            Check((view.RecordWord(0)&2)!=0&&view.RecordWord(0x34)==0&&view.RecordWord(0x40)==(uint)delay&&view.RecordWord(0x54)==(uint)duration&&view.RecordWord(0x68)==1,"scheduling words");
            var written=new HashSet<int>{0,0x34,0x40,0x54,0x68,0x1f8,0x1fc,0x200,0x208};for(int n=0;n<16;n++)written.Add(0x12c+4*n);
            for(int n=0;n<185;n++)if(!written.Contains(4*n))Check(view.RecordWord(4*n)==before[n],"word "+(4*n).ToString("X")+" is not touched");
            w.Good(0x21F,L(500),L(delay),L(duration),x,y,z,a);
        }
        // SC6400: 0, 700, 0, 0, 1, 0. The picture does not turn.
        Both(0,700,L(0),L(0),L(1),L(0));foreach(uint c in new uint[]{1000,1350,1699,1700,1716}){Pass(c);for(int n=0;n<16;n++)Check(view.PreparedWord(1,n)==(n%5==0?Raw(1):0),"angle 0 is identity at "+c);}
        Check(view.RecordWord(0x54)==0&&view.RecordWord(0x1f4)==Raw(1)&&(view.RecordWord(0)&2)==0,"ended after 700 ms");
        Both(0,700,L(0),L(0),L(1),L(90));Pass(2000);Pass(2350);Check(Math.Abs(BitConverter.Int32BitsToSingle(unchecked((int)view.RecordWord(0x2e0)))-MathF.PI/4)<1e-5f,"45 degrees in the middle");
        // A state that a save carries: the 185 words are enough to go on.
        var copyManager=new Sys4NativeGraphicsWaitState();var copy=new Sys4NativeConfiguredViewState(copyManager);copy.SetRange(0,5);for(int n=0;n<185;n++)copy.RestoreRecordWord(4*n,view.RecordWord(4*n));
        using(var stream=new MemoryStream()){view.WriteWorkspaceState(new BinaryWriter(stream),m);stream.Position=0;var again=Sys4NativeConfiguredViewState.ReadWorkspaceState(new BinaryReader(stream),new());for(int n=0;n<185;n++)Check(again.RecordWord(4*n)==view.RecordWord(4*n),"workspace word "+n);}
        foreach(uint c in new uint[]{2500,2699,2700}){Pass(c);copyManager.ObserveClock(c);copyManager.BeginManager(true);copy.PrepareFiniteMatrices(c);copyManager.EndManager();for(int n=0;n<16;n++)Check(copy.PreparedWord(1,n)==view.PreparedWord(1,n),"restored view at "+c);}
        float turned=BitConverter.Int32BitsToSingle(unchecked((int)view.PreparedWord(1,1)));Check(Math.Abs(turned-1)<1e-5f,"90 degrees at the end, actual "+turned.ToString("R")); // the normalized axis of 492E60 is not exactly 1
        for(int n=0;n<16;n++)Check(w.Prepared.MatrixWord(n)==view.PreparedWord(1,n)||BitConverter.Int32BitsToSingle((int)w.Prepared.MatrixWord(n))==BitConverter.Int32BitsToSingle((int)view.PreparedWord(1,n)),"the view matrix contains the rotation, word "+n);
        // Other axes, delay, all three channels together, a rotation started from the last one, force.
        var random=new Random(970);uint now=5000;
        for(int k=0;k<60;k++)
        {
            int delay=random.Next(0,3)*50,duration=random.Next(1,900);Sys4Argument A()=>random.Next(2)==0?L(random.Next(-3,4)):F((float)(random.NextDouble()*4-2));
            var axis=new[]{A(),A(),F((float)random.NextDouble()+.1f)};Both(delay,duration,axis[0],axis[1],axis[2],F((float)(random.NextDouble()*720-360)));
            if(k%3==0){w.Good(0x22D,L(delay),L(duration),L(120),L(80),L(100));w.Good(0x21E,L(500),L(delay),L(duration),L(120),L(80),L(100));w.Good(0x22F,L(0),L(duration+30),L(5),L(-7),L(0));w.Good(0x220,L(500),L(0),L(duration+30),L(5),L(-7),L(0));}
            for(int n=0;n<4;n++){Pass(now);now+=(uint)random.Next(1,300);}
            if(k%7==0){m.RequestForceCompletion();m.ObserveClock(now);}now+=2000;Pass(now);Check(view.RecordWord(0x54)==0,"ended");
        }
        // Not positive: 00479170 clears the finite bit and leaves the target.
        Both(0,0,L(0),L(0),L(1),L(33));Pass(now+=10);Check(view.RecordWord(0x208)==Raw(33)&&(view.RecordWord(0)&2)==0,"duration 0 schedules nothing");
        // Order 3,4,5,6,2,1 and refusals before any change.
        var kept=Enumerable.Range(0,185).Select(n=>view.RecordWord(4*n)).ToArray();
        w.Refused("0x62",0x22E,Worse,Worse,Bad,Worse,Worse,Worse);w.Refused("0x62",0x22E,Worse,Worse,L(0),L(0),L(1),Bad);w.Refused("0x62",0x22E,Worse,Bad,L(0),L(0),L(1),L(5));w.Refused("0x62",0x22E,Bad,L(5),L(0),L(0),L(1),L(5));
        w.Refused("expects 6",0x22E,L(0));w.Refused("exceptional",0x22E,L(0),L(5),L(0),L(0),new(1,0x7FC00000),L(5));w.Refused("large-angle",0x22E,L(0),L(5),L(0),L(0),L(1),L(2000000000));
        for(int n=0;n<185;n++)Check(view.RecordWord(4*n)==kept[n],"a refusal changes nothing, word "+n);
        return "passes="+passes;
    }

    internal static void Run(string root)
    {
        checks=0;var bytes=File.ReadAllBytes(Path.Combine(root,"Ported Game/Original Game/patch/SC6400.BIN"));var header=Sys4Header.Parse(bytes);
        string strips=Strips(root);int a=checks;Strips27(header);int b=checks;Read227(header);int c=checks;string view=View22E(header);
        Console.WriteLine("PASS970_OPCODES checks="+checks+" strips="+a+" ["+strips+"] vm27="+(b-a)+" read227="+(c-b)+" view22E="+(checks-c)+" ["+view+"]");
    }
}
