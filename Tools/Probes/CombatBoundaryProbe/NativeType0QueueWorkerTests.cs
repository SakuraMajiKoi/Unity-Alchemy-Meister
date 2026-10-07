using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeType0QueueWorkerTests
{
    private sealed class Host : ISys4NativeType0QueueHost
    {
        internal readonly List<string> Events=new();internal readonly Queue<int> Begins=new();
        internal int Target=197,Level;internal bool Shader;
        internal Action<int>? OnDraw;internal Action? OnComposite;
        public int SelectedTarget=>Target;
        public int ShaderLevelB614=>Level;
        public bool HasAlphaShaderB55C=>Shader;
        public int ViewFirst428=>8;
        public int ViewCount42C=>4;
        public void SelectTarget(int id){Target=id;Events.Add("select"+id);}
        public void ClearSelectedTarget()=>Events.Add("clear"+Target);
        public int PhysicalBeginScene(){Events.Add("begin"+Target);return Begins.Count==0?0:Begins.Dequeue();}
        public int PhysicalEndScene(){Events.Add("end"+Target);return 0;}
        public void UpdateRecordAndDraw(int id,bool view){Events.Add($"draw{id}:{view}");OnDraw?.Invoke(id);}
        public void SaveAndResetOuterMatrix()=>Events.Add("matrix-save");
        public void RestoreOuterMatrix()=>Events.Add("matrix-restore");
        public void CompositeFallback(Sys4NativeSurfaceTransitionQueue.Command c,uint clock,bool pending){Events.Add("fallback:"+pending);OnComposite?.Invoke();}
        public void CompositeShader(Sys4NativeSurfaceTransitionQueue.Command c,uint clock,bool pending){Events.Add("shader:"+pending);OnComposite?.Invoke();}
    }
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Type0 queue worker: "+label);}
        (Sys4RenderState r,Sys4NativeSurfaceTransitionQueue q,Sys4NativeGraphicsWaitState m,Host h,Sys4NativeType0QueueWorker w) Fixture(int level=0,bool shader=false,uint clock=100)
        {
            var r=new Sys4RenderState();foreach(var id in new[]{1,10,20})r.Draw(id,1,0,0,1,1,0,0);
            var q=new Sys4NativeSurfaceTransitionQueue();q.Enqueue(7,70,10,1,20,1,5,10,_=>{});
            var m=new Sys4NativeGraphicsWaitState();m.ObserveClock(clock);m.BeginManager(true);
            var h=new Host{Level=level,Shader=shader};return(r,q,m,h,new Sys4NativeType0QueueWorker(r,q,new Sys4NativeDeviceSceneState(0,0,0),m,h));
        }
        var f=Fixture();f.w.ExecuteCommand(7,100);
        Check(f.h.Events.SequenceEqual(new[]{"select36","clear36","begin36","draw1:True","draw10:True","end36","select37","clear37","begin37","draw1:True","draw20:True","end37","select70","clear70","begin70","matrix-save","fallback:True","matrix-restore","end70"}),"scratch/destination/clear/draw/end order and shared view argument");
        Check(f.r.Layers.Where(r=>r.LayerId!=1).All(r=>(r.NativeFlags&0x10000)!=0),"own ranges suppressed");
        Check(f.m.PendingB57C==1&&f.m.DirtyB574==0,"pending becomes visible before dirty tail");
        f.w.FinishQueue(197);Check(f.h.Target==197&&f.m.DirtyB574==1&&f.q.Count==1,"restore once/dirty tail preserves queue");
        var count=f.h.Events.Count;f.w.FinishQueue(197);Check(f.h.Events.Count==count,"no redundant target restore");
        f=Fixture(2,true);f.w.ExecuteCommand(7,100);
        Check(!f.h.Events.Contains("draw1:True")&&f.h.Events.Contains("shader:True"),"level2 omits prefix and selects shader");
        f=Fixture(1,true);f.w.ExecuteCommand(7,100);Check(f.h.Events.Count(e=>e=="draw1:True")==2&&f.h.Events.Contains("shader:True"),"level1 retains prefix with shader");
        f=Fixture(2,false);f.w.ExecuteCommand(7,100);Check(f.h.Events.Contains("fallback:True"),"missing shader uses fallback even level2");
        f=Fixture(0,true);f.w.ExecuteCommand(7,100);Check(f.h.Events.Contains("fallback:True"),"level0 ignores shader owner");
        f=Fixture();f.h.Begins.Enqueue(-1);f.w.ExecuteCommand(7,100);
        Check(!f.h.Events.Contains("draw10:True")&&!f.h.Events.Contains("end36")&&(f.r.Layers.Single(r=>r.LayerId==10).NativeFlags&0x10000)==0,"failed scratch begin skips draw/suppression/end");
        Check(f.h.Events.Contains("draw20:True")&&f.h.Events.Contains("fallback:True"),"scratch failure continues next target");
        f=Fixture();f.h.Begins.Enqueue(0);f.h.Begins.Enqueue(0);f.h.Begins.Enqueue(-1);f.w.ExecuteCommand(7,100);
        Check(f.q.OrderedCommands.Single().Start4==100&&f.q.OrderedCommands.Single().DurationC==10,"failed destination preserves duration but assigns start");
        Check(f.m.PendingB57C==0&&!f.h.Events.Any(e=>e.StartsWith("fallback"))&&!f.h.Events.Contains("end70"),"failed destination skips pending/composite/end");
        f=Fixture();f.m.RequestForceCompletion();f.h.OnComposite=()=>Check(f.q.OrderedCommands.Single().DurationC==0&&f.m.ForceB578==1,"completion writes live duration before composite without consuming force");
        f.w.ExecuteCommand(7,100);f.w.FinishQueue(197);
        Check(f.h.Events.Contains("fallback:False")&&f.m.PendingB57C==0&&f.m.DirtyB574==1,"force exact1 endpoint/dirty tail");
        f=Fixture();f.q.Enqueue(7,70,10,1,20,1,0,0,_=>{});f.w.ExecuteCommand(7,100);
        Check(f.h.Events.Contains("fallback:False"),"zero duration completes at equality");
        f=Fixture();f.r.Layers.Single(r=>r.LayerId==10).NativeFlags=0;f.w.ExecuteCommand(7,100);
        Check(f.h.Events.Contains("draw10:True")&&(f.r.Layers.Single(r=>r.LayerId==10).NativeFlags&0x10000)!=0,"existing inactive own record still reaches draw helper and suppression");
        f=Fixture();f.q.Enqueue(7,70,10,1,10,1,5,10,_=>{});var suppressedAtSecond=false;var visits=0;
        f.h.OnDraw=id=>{if(id==10&&++visits==2)suppressedAtSecond=(f.r.Layers.Single(r=>r.LayerId==10).NativeFlags&0x10000)!=0;};f.w.ExecuteCommand(7,100);
        Check(visits==2&&suppressedAtSecond,"overlap re-enters native helper with live suppression");
        f=Fixture(clock:0);f.w.ExecuteCommand(7,0);Check(f.q.OrderedCommands.Single().Start4==0,"clock zero retains sentinel");
        f=Fixture();var rejected=false;try{f.w.ExecuteCommand(7,101);}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&f.h.Events.Count==0&&f.q.OrderedCommands.Single().Start4==0,"foreign clock rejects before target/queue mutation");
        f=Fixture();f.q.Clear();f.m.RequestForceCompletion();f.h.Target=70;f.w.FinishQueue(197);
        Check(f.h.Events.Count==0&&f.h.Target==70&&f.m.DirtyB574==0,"empty tree bypasses restore/dirty tail");
        f=Fixture(level:2);var setup=new Sys4NativeQueueInitialization(0,false);var resources=new List<int>();f.q.PrepareKeyTraversal();
        var result=f.w.ExecutePreparedCommands(100,setup,resource=>{resources.Add(resource);return resource!=203;});
        Check(!result&&resources.SequenceEqual(new[]{201,203})&&setup.AlphaResource==201&&!setup.BlurReady,"203 failure retains201 and aborts traversal");
        Check(f.h.Events.Count==0&&f.q.OrderedCommands.Single().Start4==0&&f.m.PendingB57C==0&&f.m.DirtyB574==0,"initialization failure preserves target/start/pending/dirty");
        resources.Clear();f.h.Shader=true;result=f.w.ExecutePreparedCommands(100,setup,resource=>{resources.Add(resource);return true;});
        Check(result&&resources.SequenceEqual(new[]{203})&&f.h.Events.Contains("shader:True")&&f.h.Target==197,"retry prepares missing resource then draws/restores");
        Check(!f.h.Events.Contains("matrix-save"),"shader branch does not enter fallback matrix scope");
        f=Fixture();f.q.Enqueue(-3,71,10,1,20,1,5,10,_=>{});f.q.PrepareKeyTraversal();var surfaces=new List<int>();f.h.OnComposite=()=>surfaces.Add(f.h.Target);
        result=f.w.ExecutePreparedCommands(100,new Sys4NativeQueueInitialization(0,false),_=>throw new InvalidOperationException("Unexpected compiler call"));
        Check(result&&surfaces.SequenceEqual(new[]{71,70})&&f.h.Events.Count(e=>e=="select197")==1,"signed key traversal restores selected target once");
        f=Fixture();f.q.PrepareKeyTraversal();f.h.OnComposite=()=>f.q.Enqueue(8,71,10,1,20,1,5,10,_=>{});rejected=false;
        try{f.w.ExecutePreparedCommands(100,new Sys4NativeQueueInitialization(0,false),_=>true);}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&f.h.Target==70,"structural callback mutation invalidates prepared tree before tail");
        File.WriteAllText(Path.Combine(output,"native-type0-queue-worker-tests.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Isolated type0 scratch/destination/draw/suppression/pending/dispatch ordering; no physical shader/raster/global queue traversal/production activation"}));
    }
}
