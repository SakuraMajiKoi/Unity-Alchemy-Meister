using System.Diagnostics;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

// The authored calls of 0x27, 0x227 and 0x22E in a story that a loaded save plays: the lane of --restored-story964 with
// a count of the opcode and its results. selection: <slot>:<town row>:<27|227|22E>:<script name>[:<story964 options>]
internal static class Story970Tests
{
    internal static void Run(string root,string output,string selection)
    {
        var part=selection.Split(':');int slot=int.Parse(part[0]),row=int.Parse(part[1]);uint op=Convert.ToUInt32(part[2],16);string result="",report="";
        ThreadPool.GetMaxThreads(out int workers,out int io);ThreadPool.SetMinThreads(Math.Min(256,workers),Math.Min(256,io));
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot),slot,(client,_)=>
        {
            var s=client.Session;var names=(Kamidori.Vfs.IReadOnlyVfsResourceCatalog)s.Vfs;
            int scene=s.Adv!.EventScenarios946.Single(id=>names.GetNumericLogicalId(id).EndsWith(part[3]+".BIN",StringComparison.OrdinalIgnoreCase));
            var seen=new Watch(s.Core.Vm,op,part[3]+".BIN");var p=new MenuEntries957Tests.Player(client);
            try{result=RestoredStory964Tests.Play(client,p,row,scene,noSlide965:true);}
            catch(Exception){Console.WriteLine("STOP970 "+Text970(s.Core.Vm));throw;}
            finally{seen.Detach();report=seen.Report();Console.WriteLine("REACHED970 scene="+scene+" "+report);
                foreach(var x in p.Slow.OrderByDescending(x=>double.Parse(x[(x.IndexOf(" ms=")+4)..].Split(' ')[0],System.Globalization.CultureInfo.InvariantCulture)).Take(8))Console.WriteLine("SLOW "+x);p.Detach();}
            seen.Require();
        });
        Console.WriteLine("PASS970_STORY "+selection+" "+report+" "+result);
    }
    // Why a line cannot be drawn: sizes, node and the code of the first missing unit. No text.
    private static string Text970(Sys4Vm vm)
    {
        var adv=vm.NativeAdvText;if(adv==null||adv.UnpreparedNode<0)return "at "+vm.NativeRestoreActiveSource857;
        var keys=((Sys4PreparedPacketIds953)typeof(Sys4NativeAdvText).GetField("packetIds",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(adv)!).Keys.Select(k=>(Item1:k.Node,Item2:k.Character)).ToArray();
        return "text at "+vm.NativeRestoreActiveSource857+" node="+adv.UnpreparedNode+" unitBytes="+adv.UnpreparedUnitBytes+" fontSize="+vm.TextState.FontSize+" packetsOfNode="+keys.Count(k=>k.Item1==adv.UnpreparedNode)+" wide="+string.Join(",",keys.Where(k=>k.Item1==adv.UnpreparedNode&&k.Item2>255).Select(k=>k.Item2.ToString("X")).OrderBy(x=>x).Take(80))+" nodes="+string.Join(",",keys.GroupBy(k=>k.Item1).Select(g=>g.Key+":"+g.Count()));
    }
    private sealed class Watch
    {
        private readonly Sys4Vm vm;private readonly uint op;private readonly string script;private int calls;private readonly List<string> seen=new(),wrong=new();private readonly Stopwatch clock=new();
        private Action? after;
        internal Watch(Sys4Vm vm,uint op,string script){this.vm=vm;this.op=op;this.script=script;vm.ManagedInstruction+=See;}
        internal void Detach()=>vm.ManagedInstruction-=See;
        private int Value(Sys4Argument a)=>vm.ReadReplayOperand698(a);
        private void Expect(bool ok,string why){if(!ok)wrong.Add(why);}
        private Sys4NativeRecordRegistry Records=>vm.NativeRangeRecords970();
        private void See(Sys4Script source,Sys4Instruction i)
        {
            // The event comes before the instruction runs, so the results of the last one are read here.
            var pending=after;after=null;pending?.Invoke();
            if(i.Opcode!=op||vm.NativeRestoreActiveSource857!=script)return;
            calls++;string at=i.ByteOffset.ToString("X");int n=i.ArgumentCount;int[] v=Enumerable.Range(0,n).Select(k=>Value(i.Argument(k))).ToArray();
            if(op==0x27)
            {
                var t=vm.NativeTargetTransition!;clock.Restart();
                after=()=>{int q=(v[3]<2?1024:576)/v[2];int passes=t.FrameCount-1;seen.Add(at+"("+string.Join(",",v)+") mode="+t.Mode1FBC+" passes="+passes+" steps="+t.StripeSteps+" draws="+t.StripeDraws+" ms="+clock.ElapsedMilliseconds);
                    Expect(t.Mode1FBC==v[3]+4&&t.Source1FC0==v[0]&&t.Count2020==v[2]&&t.StripeTimer.Duration==v[1],"operands");Expect(t.Alpha1FB8==q&&t.StripeSteps>=q&&t.StripeSteps-t.LastStripeStep<q,"complete at step "+q);Expect(t.StripeDraws==v[2]*passes&&passes>0,"every pass draws every strip");Expect((vm.NativeHostFlagsA5198&0x10)==0,"wait is over");};
            }
            else if(op==0x227)
            {
                bool found=Records.TryReadRotation(v[1],out uint x,out uint y,out uint z,out uint a);int count=Records.Count;static int N(uint r)=>(int)BitConverter.Int32BitsToSingle(unchecked((int)r));
                after=()=>{int[] r=new[]{0,2,3,4,5}.Select(k=>Value(i.Argument(k))).ToArray();seen.Add(at+" id="+v[1]+" -> "+string.Join(",",r));
                    Expect(r.SequenceEqual(found?new[]{0,N(x),N(y),N(z),N(a)}:new[]{1,v[2],v[3],v[4],v[5]}),"result at "+at);Expect(Records.Count==count,"nothing created");};
            }
            else
            {
                var view=vm.NativeConfiguredView970();clock.Restart();
                after=()=>{seen.Add(at+"("+string.Join(",",v)+") delay="+view.RecordWord(0x40)+" duration="+view.RecordWord(0x54)+" bits="+view.RecordWord(0));Expect(view.RecordWord(0x40)==v[0]&&view.RecordWord(0x54)==v[1]&&(view.RecordWord(0)&2)!=0,"scheduled");Expect(view.RecordWord(0x200)==BitConverter.SingleToUInt32Bits(v[4])&&view.RecordWord(0x208)==BitConverter.SingleToUInt32Bits(v[5]),"target");Follow(view);};
            }
        }
        // The rotation of the view until it ends: seen at the script instructions that follow.
        private void Follow(Sys4NativeConfiguredViewState view)
        {
            int looks=0;after=Look;void Look(){looks++;if(view.RecordWord(0x54)!=0){after=Look;return;}seen.Add("ended ms="+clock.ElapsedMilliseconds+" looks="+looks+" axisZ="+view.RecordWord(0x1f4).ToString("X")+" angle="+view.RecordWord(0x204).ToString("X"));}
        }
        internal string Report()=>"opcode="+op.ToString("X")+" calls="+calls+" "+string.Join(" | ",seen)+(wrong.Count>0?" WRONG "+string.Join("; ",wrong):"");
        internal void Require(){if(calls==0||wrong.Count>0||op==0x22E&&!seen.Any(x=>x.StartsWith("ended")))throw new InvalidDataException("Story970: "+Report());}
    }
    private static T Private<T>(Sys4Vm vm,string name)=>(T)typeof(Sys4Vm).GetField(name,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(vm)!;
    private static Sys4NativeRecordRegistry NativeRangeRecords970(this Sys4Vm vm)=>Private<Sys4NativeRangeRenderPass>(vm,"_nativeRangeRenderPass").NativeRecordRegistry!;
    private static Sys4NativeConfiguredViewState NativeConfiguredView970(this Sys4Vm vm)=>Private<Sys4NativeConfiguredViewState>(vm,"_nativeConfiguredViewState");
}
