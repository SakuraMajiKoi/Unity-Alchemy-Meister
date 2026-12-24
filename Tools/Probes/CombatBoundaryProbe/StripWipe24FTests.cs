using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

// Opcode 0x24F (422ED0 -> 486800 -> 4872A1..4890E2), the strip wipe between two pictures.
internal static class StripWipe24FTests
{
    private sealed class Strips:Sys4NativeQueueType2.IStrips
    {internal readonly List<int[]> Parts=new();public void Draw(int source,int left,int top,int right,int bottom)=>Parts.Add(new[]{source,left,top,right,bottom});}
    private sealed class Host:ISys4NativeType0QueueHost,ISys4NativeRawRecordOwner,ISys4NativeType2QueueHost
    {
        internal readonly List<string> Events=new();internal readonly Queue<int> Begins=new();internal int Target=-1;internal Sys4NativeQueueType2.Place Place;
        internal Host(Sys4NativeRecordRegistry registry)=>NativeRecordRegistry=registry;
        public Sys4NativeRecordRegistry? NativeRecordRegistry{get;}
        public int SelectedTarget=>Target;public int ShaderLevelB614=>2;public bool HasAlphaShaderB55C=>true;public int ViewFirst428=>0;public int ViewCount42C=>0;
        public void SelectTarget(int id){Target=id;Events.Add("select"+id);}public void ClearSelectedTarget()=>Events.Add("clear"+Target);
        public int PhysicalBeginScene()=>Begins.Count==0?0:Begins.Dequeue();public int PhysicalEndScene(){Events.Add("end"+Target);return 0;}
        public void UpdateRecordAndDraw(int id,bool view)=>Events.Add("draw"+id);
        public void SaveAndResetOuterMatrix()=>Events.Add("matrix-save");public void RestoreOuterMatrix()=>Events.Add("matrix-restore");
        public void CompositeFallback(Sys4NativeSurfaceTransitionQueue.Command c,uint clock,bool pending)=>Events.Add("fallback");
        public void CompositeShader(Sys4NativeSurfaceTransitionQueue.Command c,uint clock,bool pending)=>Events.Add("shader");
        public void CompositeType2(Sys4NativeSurfaceTransitionQueue.Command c,Sys4NativeQueueType2.Place place,uint clock){Place=place;Events.Add("wipe");}
    }
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("StripWipe24F: "+why);}
        void Refused(Action run,string part){string why="";try{run();}catch(NotSupportedException e){why=e.Message;}Check(why.Contains(part),"refusal '"+part+"', actual '"+why+"'");}

        // Oracle: the exported native instructions of all twelve branches, run by wipe_oracle.py.
        using var fixture=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"Tools/Artifacts/Save964Op24F/wipe-cases.json")));int parts=0,rows=0;
        foreach(var row in fixture.RootElement.GetProperty("cases").EnumerateArray())
        {
            long[] v=row.GetProperty("input").EnumerateArray().Select(x=>x.GetInt64()).ToArray();int[][] native=row.GetProperty("draws").EnumerateArray().Select(d=>d.EnumerateArray().Select(x=>x.GetInt32()).ToArray()).ToArray();
            var actual=new Strips();Sys4NativeQueueType2.Draw((int)v[0],(int)v[5],(int)v[6],(int)v[7],(int)v[8],(uint)v[9],new Sys4NativeQueueType2.Place((int)v[1],(int)v[2],(int)v[3],(int)v[4]),actual);rows++;
            Check(actual.Parts.Count==native.Length,"part count of "+row.GetProperty("input"));
            for(int k=0;k<native.Length;k++)
            {parts++;if(!actual.Parts[k].SequenceEqual(native[k].Take(5))||native[k][5]!=(long)(float)native[k][1]-v[1]||native[k][6]!=(long)(float)native[k][2]-v[2])Check(false,"part "+k+" of "+row.GetProperty("input")+": "+string.Join(",",actual.Parts[k])+" native "+string.Join(",",native[k]));}
        }
        Check(rows==819&&parts==26942,"oracle size "+rows+"/"+parts);
        Refused(()=>Sys4NativeQueueType2.Draw(0,16,100,0,0,100,new Sys4NativeQueueType2.Place(0,0,64,64),new Strips()),"signed32 domain");

        // 486800: field map, one signed tree with the other types, target step first, refusals before any change.
        (Sys4NativeSurfaceTransitionQueue Q,Sys4NativeGraphicsWaitState M,Sys4NativeRecordRegistry R,Host H,Sys4NativeType0QueueWorker W) Make(bool record=true,uint clock=100)
        {
            var m=new Sys4NativeGraphicsWaitState();var r=new Sys4NativeRecordRegistry(m);foreach(int id in new[]{10,20})r.EnsureForCommand(id);
            if(record)
            {
                var x=new uint[185];Sys4NativeRecordInitializer.ResetWords(x);uint F(float n)=>unchecked((uint)BitConverter.SingleToInt32Bits(n));
                x[0x8/4]=3;x[0xC/4]=4;x[0x10/4]=103;x[0x14/4]=54;x[0x24/4]=F(7.9f);x[0x28/4]=F(-2.5f);r.AddRetainedForSetup(30,x);
            }
            var q=new Sys4NativeSurfaceTransitionQueue(m);m.ObserveClock(clock);m.BeginManager(true);var h=new Host(r);return(q,m,r,h,new Sys4NativeType0QueueWorker(new Sys4RenderState(),r,q,new Sys4NativeDeviceSceneState(0,0,0),m,h));
        }
        int[] wipe={30,70,10,1,20,1,2,16,5,50};
        var f=Make();f.Q.Enqueue(30,71,1,2,3,4,5,6,_=>{});bool before=false;f.Q.Enqueue24F(wipe,t=>before=t==70&&f.Q.OrderedCommands.Single().Type2==null);
        var c=f.Q.OrderedCommands.Single();Check(before&&c is{Key:30,Start4:0,Delay8:5,DurationC:50,Surface10:70,FirstA14:10,CountA1C:1,FirstB18:20,CountB20:1,Type3:null,Type2:{Mode34:2,Thickness38:16,Record3C:30}},"field map, target first, replaces 0x223 by key");
        f.Q.Enqueue(30,71,1,2,3,4,5,6,_=>{});Check(f.Q.OrderedCommands.Single().Type2==null,"0x223 replaces 0x24F by key");
        int targets=0;foreach(var(at,value,part)in new[]{(7,0,"thickness 0"),(6,12,"mode 12"),(6,-1,"mode -1")}){var bad=(int[])wipe.Clone();bad[at]=value;Refused(()=>f.Q.Enqueue24F(bad,_=>targets++),part);}
        Check(targets==0&&f.Q.OrderedCommands.Single().Type2==null,"refused operands change nothing");

        // The manager branch: record place, both ranges into 36 and 37, destination, one pending state, completion.
        f=Make();f.Q.Enqueue24F(wipe,_=>{});Check(f.W.ExecuteCommand(30,100),"command runs");
        Check(f.H.Events.SequenceEqual(new[]{"select36","clear36","draw10","end36","select37","clear37","draw20","end37","select70","clear70","matrix-save","wipe","matrix-restore","end70"}),"native order: "+string.Join(" ",f.H.Events));
        Check(f.H.Place is{Left:7,Top:-2,Width:100,Height:50},"record place, truncated");
        Check(f.M.PendingB57C==1&&f.Q.OrderedCommands.Single() is{Start4:100,DurationC:50}&&new[]{10,20}.All(id=>(f.R.RequireExisting(id).Word(0)&0x10000)!=0)&&(f.R.RequireExisting(30).Word(0)&0x10000)==0,"pending, started, both ranges hidden from the ordinary pass");
        f=Make(clock:155);f.Q.Enqueue24F(wipe,_=>{});f.Q.Visit(30,100);f.W.ExecuteCommand(30,155);Check(f.M.PendingB57C==0&&f.Q.OrderedCommands.Single() is{DurationC:0,Type2:not null},"complete at start+delay+duration");
        f=Make();f.M.RequestForceCompletion();f.Q.Enqueue24F(wipe,_=>{});f.W.ExecuteCommand(30,100);Check(f.M.PendingB57C==0&&f.Q.OrderedCommands.Single().DurationC==0&&f.H.Events.Contains("wipe"),"a skip completes it");
        f=Make(false);f.Q.Enqueue24F(wipe,_=>{});Check(!f.W.ExecuteCommand(30,100)&&f.H.Events.Count==0&&f.Q.OrderedCommands.Single() is{DurationC:0,Start4:100},"missing record: 489BB8 returns before any target");
        f=Make();f.Q.Enqueue24F(wipe,_=>{});f.H.Begins.Enqueue(0);f.H.Begins.Enqueue(0);f.H.Begins.Enqueue(-1);Check(f.W.ExecuteCommand(30,100)&&!f.H.Events.Contains("wipe")&&f.Q.OrderedCommands.Single().DurationC==50,"failed destination scene keeps the command");
        Console.WriteLine("PASS964_STRIP_WIPE checks="+checks+" native parts="+parts);
        File.WriteAllText(Path.Combine(output,"strip-wipe-24f.json"),JsonSerializer.Serialize(new{status="PASS",checks,rows,parts,scope="Twelve native branches from exported instructions, producer, worker order. No physical device."}));
    }
    // The authored call in a story, on the real raster: every wipe frame equals the two scratch pictures put together
    // from the parts, and the parts are the ones of the native formula. Prints numbers only.
    private static readonly bool Compare=Environment.GetEnvironmentVariable("WIPECOMPARE964")!="0"; // off only to measure frame times
    internal static Func<string> Watch(Sys4CanonicalSession s)
    {
        var vm=s.Core.Vm;var host=s.Device!.QueueHost;var raster=s.Raster;var parts=new List<int[]>();int calls=0,frames=0,mixed=0;long first=0,last=0;var modes=new SortedSet<string>();string error="";
        vm.ManagedInstruction+=(_,i)=>{if(i.Opcode!=0x24F)return;calls++;modes.Add(string.Join("/",Enumerable.Range(6,4).Select(k=>vm.ReadReplayOperand698(i.Argument(k)))));};
        byte[] Read(ulong key){var t=raster.PreparedTarget(key);var b=new byte[t.Width*t.Height*4];raster.Read(key,b);return b;}
        host.DiagnosticType2=(source,l,t,r,b)=>parts.Add(new[]{source,l,t,r,b});
        host.DiagnosticType2Done=(command,place,destination)=>
        {
            frames++;long now=s.Core.Manager.ClockB56C;if(first==0)first=now;last=now;if(parts.Select(p=>p[0]).Distinct().Count()==2)mixed++;
            if(Compare&&(frames<=4||frames%8==0))
            {
                var a=Read(host.ScratchKey24F(36));var b=Read(host.ScratchKey24F(37));var d=Read(destination);var size=raster.PreparedTarget(destination);int stride=raster.PreparedTarget(host.ScratchKey24F(36)).Width;var expected=new byte[d.Length];
                foreach(var p in parts){var from=p[0]==36?a:b;for(int y=p[2];y<p[4];y++)for(int x=p[1];x<p[3];x++){int dx=x-place.Left,dy=y-place.Top;if(dx<0||dy<0||dx>=size.Width||dy>=size.Height)continue;Array.Copy(from,(y*stride+x)*4,expected,(dy*size.Width+dx)*4,4);}}
                int wrong=0;for(int k=0;k<d.Length;k++)if(k%4!=3&&d[k]!=expected[k])wrong++;if(wrong>0&&error.Length==0)error="frame "+frames+": "+wrong+" different bytes";
            }
            parts.Clear();
        };
        return ()=>{if(calls==0||frames==0||mixed==0||error.Length>0)throw new InvalidDataException("StripWipe24F live: calls="+calls+" frames="+frames+" mixed="+mixed+" "+error);return "calls="+calls+" frames="+frames+" bothPictures="+mixed+" clockSpan="+(last-first)+" mode/thickness/delay/duration="+string.Join(" ",modes);};
    }
    // A session from the Title. Fixture: a two-line root script calls the story by its number, instead of the days of play before it,
    // and the chapter flag 0x2068 is set, as script SC0510 leaves it. The story is the original script; it stops after the wipe.
    internal static void Title(string root)
    {
        const int Story=911;using var client=SetupCosts941Tests.Fresh963(root,false,p=>{p.PrepareRoomOverview689=p.PrepareAppendix691=p.PrepareGallery693=p.PrepareReplay696=p.PrepareReplayPlayback698=true;});
        var s=client.Prepared;var vm=s.Core.Vm;typeof(GameSession).GetField("_canonicalInteractiveLifetime",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.SetValue(client.Game,true);
        var header=s.Closure.Values.First().Script.Header;var seen=Watch(s);int before=s.ScenePictures964!.Targets;vm.SetGlobalInteger(0x2068,1);
        // Field 7207C is 1 from the constructor until the first message sets it; the story reads it (0x1CC) and would finish its effects at once (0x243).
        vm.TextState.SetNativeField7207C(0);
        vm.StartRootScript(new Sys4Script(header,new[]{new Sys4Instruction(60,3,"call",new[]{new Sys4Argument(0,Story)}),new Sys4Instruction(72,2,"end",Array.Empty<Sys4Argument>())},76),"TITLESTORY.BIN");
        bool called=false;vm.ManagedInstruction+=(_,i)=>called|=i.Opcode==0x24F;var clock=System.Diagnostics.Stopwatch.StartNew();bool drawn=false;long until=0;
        string at="";while(true)
        {
            if(clock.Elapsed.TotalSeconds>90)throw new TimeoutException("Title story: called="+called+" at "+at);
            // The clock of this start is advanced by its driver, one step per pass, as Sys4CanonicalFieldDevelopment does.
            client.DevelopmentTiming!.BeginInitializationPass(client.Game.CanonicalWorkPending,s.Movies!.Runtime.HasPendingHostWork);
            var tick=client.Game.Tick(client.Game.CanonicalWorkPending?default:new Sys4InputSnapshot(true,false,false,false,4,4));var t=tick.Trace;at=t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X")+"/op "+t.StopOpcode.ToString("X")+"/"+t.StopLabel+"/"+t.StopReason;
            if(tick.Status!=GameTickStatus.Advanced)throw new InvalidDataException("Title story stopped: "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X")+"/"+t.StopLabel+" called="+called);
            if(!client.Game.CanonicalWorkPending)client.Game.PresentCanonicalFrame();if(t.FrameExecutedInstructionCount==0||Sys4CanonicalFrameHost.IsBlockedHostPass(t))Thread.Sleep(1);
            if(called&&!drawn){drawn=true;until=s.Core.Manager.ClockB56C+1800;}if(drawn&&s.Core.Manager.ClockB56C>until)break;
        }
        Console.WriteLine("TITLE WIPE "+seen()+" targetsOnDemand="+(s.ScenePictures964.Targets-before));Console.WriteLine("PASS964_TITLE_STRIP_WIPE");
    }
}
