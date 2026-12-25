using System.Reflection;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

// Opcode 0x250 (422F60 -> 4869E0 -> 4890E7..4894EA, mode 0), the blur along an angle. The expected values come from
// the exported native instructions, which slide_oracle.py interprets.
internal static class SlideBlur250Tests
{
    private sealed class Host:ISys4NativeType0QueueHost,ISys4NativeRawRecordOwner,ISys4NativeType3QueueHost
    {
        internal readonly List<string> Events=new();internal readonly Queue<int> Begins=new();internal bool Ready=true;internal int Target=-1;
        internal Host(Sys4NativeRecordRegistry registry)=>NativeRecordRegistry=registry;
        public Sys4NativeRecordRegistry? NativeRecordRegistry{get;}public bool CanRenderType3=>Ready;
        public int SelectedTarget=>Target;public int ShaderLevelB614=>2;public bool HasAlphaShaderB55C=>true;public int ViewFirst428=>0;public int ViewCount42C=>0;
        public void SelectTarget(int id){Target=id;Events.Add("select"+id);}public void ClearSelectedTarget()=>Events.Add("clear"+Target);
        public int PhysicalBeginScene()=>Begins.Count==0?0:Begins.Dequeue();public int PhysicalEndScene(){Events.Add("end"+Target);return 0;}
        public void UpdateRecordAndDraw(int id,bool view)=>Events.Add("draw"+id);
        public void SaveAndResetOuterMatrix()=>Events.Add("matrix-save");public void RestoreOuterMatrix()=>Events.Add("matrix-restore");
        public void CompositeFallback(Sys4NativeSurfaceTransitionQueue.Command c,uint clock,bool pending)=>Events.Add("fallback");
        public void CompositeShader(Sys4NativeSurfaceTransitionQueue.Command c,uint clock,bool pending)=>Events.Add("shader");
        public void CompositeType3(Sys4NativeQueueType3.Command c,Sys4NativeQueueType3.Sample s)=>Events.Add("blur mode="+c.Mode34+" length="+s.Length+" angle="+s.Angle);
    }
    private const BindingFlags Any=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    private static readonly MethodInfo Execute=typeof(Sys4Vm).GetMethod("TryExecuteInstruction",Any)!;
    private static string Call(Sys4Vm vm,int[] n)
    {
        var call=new object?[]{null,new Sys4Instruction(60,0x250,"single",n.Select(v=>new Sys4Argument(0,unchecked((uint)v))).ToArray()),null,null};
        return(bool)Execute.Invoke(vm,call)!?"":call[3] as string??"no reason";
    }
    internal static void Run(string root)
    {
        int checks=0,ticks=0,nodes=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("SlideBlur250: "+why);}
        (Sys4Vm Vm,Sys4NativeSurfaceTransitionQueue Q,Sys4NativeGraphicsWaitState M,List<int> Targets) Make(bool type3=true)
        {
            var m=new Sys4NativeGraphicsWaitState();var q=new Sys4NativeSurfaceTransitionQueue(m);if(type3)q.EnableType3();var vm=new Sys4Vm();var targets=new List<int>();
            typeof(Sys4Vm).GetField("_nativeSurfaceTransitionQueue",Any)!.SetValue(vm,q);typeof(Sys4Vm).GetField("_nativePrepareTransitionTarget",Any)!.SetValue(vm,(Action<int>)(t=>targets.Add(q.Count*1000+t)));return(vm,q,m,targets);
        }
        using var file=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"Tools/Artifacts/Save965Ops/slide-cases.json")));
        foreach(var row in file.RootElement.GetProperty("cases").EnumerateArray())
        {
            int[] n=row.GetProperty("operands").EnumerateArray().Select(x=>x.GetInt32()).ToArray();var x=Make();string refused=Call(x.Vm,n);Check(refused=="","refused: "+refused);
            var c=x.Q.OrderedCommands.Single();var p=c.Type3!;int[] actual={3,p.Start4,p.Delay8,p.DurationC,p.Target10,p.RangeStart14,p.Count1C,p.Mode34,p.Start40[0],p.Start40[1],p.Start40[2],p.Start40[3],p.End50[0],p.End50[1],p.End50[2],p.End50[3]};
            var native=row.GetProperty("node").EnumerateObject().ToDictionary(e=>Convert.ToInt32(e.Name,16),e=>e.Value.GetInt32());int[] at={0,4,8,0xC,0x10,0x14,0x1C,0x34,0x40,0x44,0x48,0x4C,0x50,0x54,0x58,0x5C};nodes++;
            Check(native.Count==16&&actual.SequenceEqual(at.Select(a=>native[a])),"record words "+string.Join(",",actual)+" native "+string.Join(",",at.Select(a=>native[a])));
            Check(c.Key==n[0]&&p.Key==n[0]&&c.Surface10==n[1]&&c.FirstA14==n[2]&&c.CountA1C==n[3]&&c.Delay8==n[8]&&c.DurationC==n[9]&&x.M.DirtyB574==1&&x.Vm.EntryControlState.Progress==21&&x.Targets.SequenceEqual(new[]{n[1]}),"tree entry, dirty word, progress word, target step before the entry");
            foreach(var t in row.GetProperty("ticks").EnumerateArray())
            {
                Sys4NativeQueueType3.Write250(p,n);p.Start4=t.GetProperty("start").GetInt32();var s=Sys4NativeQueueType3.TickSingle24(p,t.GetProperty("now").GetUInt32(),t.GetProperty("force").GetBoolean());ticks++;
                string ours="SlideBlur Angle="+(float)s.Angle+" Width="+(float)row.GetProperty("width").GetInt32()+" Height="+(float)row.GetProperty("height").GetInt32()+" Length="+(float)s.Length;
                string theirs=string.Join(" ",t.GetProperty("effect").EnumerateArray().Select(e=>e[0].GetString()=="technique"?e[1].GetString():e[0].GetString()+"="+(float)e[1].GetDouble()));
                Check(ours==theirs&&s.Complete==t.GetProperty("cleared").GetBoolean()&&s.Complete==(t.GetProperty("pending").GetInt32()==0)&&(p.DurationC==0)==s.Complete,"operands "+string.Join(",",n)+" tick "+t+": "+ours);
            }
        }
        // One tree with 0x251: the same key keeps its node.
        var k=Make();k.Q.Enqueue251(new[]{5,14,1,1,40,300,200,10,1,2,0,500},_=>{});var node=k.Q.OrderedCommands.Single().Type3;int[] slide={5,14,10,1,30,90,0,45,0,500};
        Check(Call(k.Vm,slide)==""&&k.Q.OrderedCommands.Single().Type3==node&&node is{Mode34:0}&&node.Start40.SequenceEqual(new[]{30,0,0,90})&&node.End50.SequenceEqual(new[]{0,0,0,45}),"replaces 0x251 in its node");
        // Refusals change nothing.
        var off=Make(false);string why=Call(off.Vm,slide);Check(why.Contains("481200")&&off.Q.Count==0&&off.Targets.Count==0,"without the blur effect: "+why);
        why=Call(new Sys4Vm(),slide);Check(why.Contains("native graphics queue"),"without the queue: "+why);
        // Worker: source range into 36, then the destination, blur, pending state, completion.
        (Sys4NativeSurfaceTransitionQueue Q,Sys4NativeGraphicsWaitState M,Host H,Sys4NativeType0QueueWorker W,Sys4NativeRecordRegistry R) Work(uint clock)
        {
            var m=new Sys4NativeGraphicsWaitState();var r=new Sys4NativeRecordRegistry(m);foreach(int id in new[]{10,20})r.EnsureForCommand(id);var q=new Sys4NativeSurfaceTransitionQueue(m);q.EnableType3();
            m.ObserveClock(clock);m.BeginManager(true);var h=new Host(r);q.Enqueue250(slide,_=>{});return(q,m,h,new Sys4NativeType0QueueWorker(new Sys4RenderState(),r,q,new Sys4NativeDeviceSceneState(0,0,0),m,h),r);
        }
        var w=Work(100);Check(w.W.ExecuteCommand(5,100)&&w.H.Events.SequenceEqual(new[]{"select36","clear36","draw10","end36","select14","clear14","blur mode=0 length=30 angle=90","end14"}),"native order: "+string.Join(" ",w.H.Events));
        Check(w.M.PendingB57C==1&&(w.R.RequireExisting(10).Word(0)&0x10000)!=0&&(w.R.RequireExisting(20).Word(0)&0x10000)==0,"pending, the source range is hidden from the ordinary pass");
        w=Work(100);w.M.RequestForceCompletion();w.W.ExecuteCommand(5,100);Check(w.M.PendingB57C==0&&w.H.Events.Contains("blur mode=0 length=0 angle=45"),"a skip shows the end state");
        w=Work(100);w.H.Begins.Enqueue(0);w.H.Begins.Enqueue(-1);w.W.ExecuteCommand(5,100);Check(!w.H.Events.Any(e=>e.StartsWith("blur"))&&w.M.PendingB57C==0,"a failed destination scene draws nothing");
        w=Work(100);w.H.Ready=false;why="";try{w.W.ExecuteCommand(5,100);}catch(NotSupportedException e){why=e.Message;}Check(why.Contains("shader203")&&w.H.Events.Count==0,"missing effect: "+why);
        Console.WriteLine("PASS965_SLIDE_BLUR checks="+checks+" records="+nodes+" ticks="+ticks);
    }
    // In a story, on the real raster: every drawn blur has the values that its own operands and clock give, a longer blur
    // changes the picture. 481FF0 sets no blend state, so the state of the last record drawn into the source target applies:
    // for an ordinary record a blur of length 0 leaves colour times alpha on the cleared destination. Numbers only.
    internal static Func<string> Watch(Sys4CanonicalSession s)
    {
        var vm=s.Core.Vm;var host=s.Device!.QueueHost;var raster=s.Raster;int calls=0,frames=0,ended=0,compared=0,changed=0;var forms=new List<string>();string error="";var values=new List<string>();var detail=new List<string>();
        vm.ManagedInstruction+=(_,i)=>{if(i.Opcode!=0x250)return;calls++;var n=Enumerable.Range(0,10).Select(k=>vm.ReadReplayOperand698(i.Argument(k))).ToArray();forms.Add(string.Join("/",n));};
        byte[] Read(ulong key){var t=raster.PreparedTarget(key);var b=new byte[t.Width*t.Height*4];raster.Read(key,b);return b;}
        host.DiagnosticType3=(command,sample)=>
        {
            if(command.Mode34!=0)return;frames++;if(sample.Complete)ended++;values.Add(sample.Length+"@"+sample.Angle);
            bool flat=sample.Length==0;if(!(flat?compared<2:changed<4))return;
            var a=Read(host.ScratchKey24F(36));if(!host.TryReadDestination250(command.Target10,out var key)){error="no destination";return;}var b=Read(key);
            if(a.Length!=b.Length){error="sizes "+a.Length+"/"+b.Length;return;}int worst=0,alpha=0;for(int k=0;k<a.Length;k++){int d=Math.Abs((a[k]*a[k|3]+127)/255-b[k]);if(k%4==3)alpha=Math.Max(alpha,d);else worst=Math.Max(worst,d);}detail.Add(sample.Length+":"+worst+"/a"+alpha);
            if(flat){compared++;if(worst>2)error="length 0 differs from the blended source by "+worst;}else if(worst>2)changed++;
        };
        return ()=>{string text="calls="+calls+" frames="+frames+" ended="+ended+" flat="+compared+" changed="+changed+" forms="+string.Join(" ",forms.Take(12))+" length:colour/alpha difference="+string.Join(",",detail)+" length@angle="+string.Join(",",values.Where((_,k)=>k%Math.Max(1,values.Count/24)==0));if(calls==0||frames==0||ended==0||changed==0||error.Length>0)throw new InvalidDataException("SlideBlur250 live: "+text+" "+error);return text;};
    }
}
