using System;
using System.IO;
using System.Collections.Generic;
using Kamidori.Scripting;
internal static class NativeRecordRegistryTests
{
    private sealed class Host:ISys4PreparedNativeRecordDrawHost
    {
        internal readonly Sys4NativeRecordRegistry Registry;
        internal readonly Sys4NativeGraphicsWaitState Manager;
        internal int Calls;
        internal bool Result=true,Fail,Mutate,TryReentry,ReentryRejected;
        internal Host(Sys4NativeRecordRegistry registry,Sys4NativeGraphicsWaitState manager){Registry=registry;Manager=manager;}
        public bool IsOwnedBy(Sys4NativeGraphicsWaitState manager,Sys4NativeRecordMatrices record)=>ReferenceEquals(Manager,manager)&&ReferenceEquals(Registry.CopiedRecord,record);
        public bool Draw(int id)
        {
            Calls++;if(Fail)throw new InvalidOperationException("Controlled unsupported draw exception");
            if(TryReentry){try{Registry.DrawCopied(id,this);}catch(InvalidOperationException){ReentryRejected=true;}}
            var stored=Registry.RequireExisting(id);var before=stored.Word(0x34);
            Registry.CopiedRecord.PrepareFiniteMatrices(Manager.ClockB56C,false);
            if(stored.Word(0x34)!=before)throw new InvalidOperationException("Registry published evaluated clock before draw returned.");
            if(Mutate)stored.SetColor(0,0x12345678);
            return Result;
        }
    }
    private static int RunLifecycle()
    {
        var checks=0;
        void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException("Native record lifecycle: "+message);}
        var manager=new Sys4NativeGraphicsWaitState();var registry=new Sys4NativeRecordRegistry(manager);
        var model=new SortedDictionary<int,uint[]>();var scratch=new uint[185];var erase=new List<int>();uint seed=0x236185;
        uint Next(){seed=unchecked(seed*1664525+1013904223);return seed;}
        for(var step=0;step<3000;step++)
        {
            manager.BeginManager(true);manager.EndManager();var dirty=0;
            var a=(int)(Next()%17)-8;var b=(int)(Next()%17)-8;var op=Next()%6;
            if(op==0)
            {
                if(model.ContainsKey(a)){registry.EraseForCommand(a);model.Remove(a);dirty=1;}
                for(var n=0;n<185;n++)scratch[n]=Next();
                registry.AddRetainedForSetup(a,scratch);model[a]=(uint[])scratch.Clone();
                // setup does not mark dirty; any preceding erase does.

            }
            else if(op==1)
            {
                var found=model.TryGetValue(a,out var source);Check(registry.CopyForCommand(a,b)==found,"copy result/missing source");
                if(found){model[b]=(uint[])source!.Clone();dirty=1;}
            }
            else if(op==2)
            {
                var ha=model.TryGetValue(a,out var av);var hb=model.TryGetValue(b,out var bv);
                registry.SwapForCommand(a,b);
                if(a!=b){model.Remove(a);model.Remove(b);if(ha)model[b]=av!;if(hb)model[a]=bv!;}dirty=1;
            }
            else if(op==3)
            {var removed=model.Remove(a);Check(registry.EraseForCommand(a)==removed,"erase result");dirty=removed?1:0;}
            else if(op==4)
            {
                var count=(int)(Next()%11)-3;registry.EraseRangeForCommand(a,count);erase.Clear();
                foreach(var key in model.Keys)if(count<=1?key==a:key>=a&&key<a+count)erase.Add(key);
                foreach(var key in erase)model.Remove(key);dirty=erase.Count==0?0:1;
            }
            else{registry.ResetForCommand();model.Clear();}
            Check(manager.DirtyB574==dirty,"native dirty ownership");Check(registry.Count==model.Count,"count");var at=0;
            foreach(var pair in model)
            {
                Check(registry.IdAt(at++)==pair.Key,"signed ordering");var record=registry.RequireExisting(pair.Key);
                Check(record.RetainedWordsEqual(pair.Value),"all185 raw words retained");
                Check(registry.QueryActiveSource(pair.Key)==((pair.Value[0]&1)!=0?unchecked((int)pair.Value[1]):-1),"active-bit query");
            }
            Check(registry.QueryActiveSource(999)==-1,"missing query does not insert");
        }
        registry.ResetForCommand();
        var original=registry.EnsureForCommand(1);original.SetDraw(7,0,0,1,1,0,0,0);
        var other=registry.EnsureForCommand(2);other.SetDraw(9,0,0,1,1,0,0,0);
        registry.SwapForCommand(1,2);Check(ReferenceEquals(original,registry.RequireExisting(1))&&ReferenceEquals(other,registry.RequireExisting(2))&&registry.QueryActiveSource(1)==9,"swap copies payloads, preserves slots");
        registry.SwapForCommand(1,3);Check(!ReferenceEquals(original,registry.RequireExisting(3))&&registry.QueryActiveSource(3)==9,"sole record moves by copy");
        registry.EnsureForCommand(int.MaxValue);registry.EnsureForCommand(int.MinValue);
        manager.BeginManager(true);manager.EndManager();registry.EraseRangeForCommand(int.MaxValue,2);
        Check(manager.DirtyB574==0&&registry.RequireExisting(int.MaxValue)!=null,"wrapped positive range is empty");
        registry.EraseRangeForCommand(int.MinValue,int.MaxValue);Check(registry.QueryActiveSource(2)==7&&registry.Count==3,"large sparse signed range");
        manager.CaptureManagerClock(71);manager.CaptureManagerClock(99);manager.BeginManager(true);manager.ReportOtherManagerPending(true);manager.EndManager();
        manager.SetDelay(100);Check(manager.QueryPending()&&manager.OriginB580==99,"delay origin captured");
        manager.RequestForceCompletion();manager.SetDelay(100);manager.QueryPending();manager.SetFlags(0x80000002);
        registry.ResetForCommand();Check(manager.ClockB56C==99&&manager.PreviousClockB570==71&&manager.PendingB57C==1&&!manager.ManagerPassActive,"reset retains clocks/pending/pass state");
        Check(manager.DirtyB574==0&&manager.ForceB578==0&&manager.OriginB580==0&&manager.DelayB584==0&&manager.FlagsB588==0x80000002,"reset mask without10000");
        manager.SetFlags(0x80010002);registry.ResetForCommand();Check(manager.FlagsB588==0&&manager.PendingB57C==1,"reset10000 clears whole flags only");
        var control=new Sys4TransitionState();var linked=new Sys4NativeGraphicsWaitState(control);linked.RequestForceCompletion();linked.SetDelay(5);linked.SetFlags(0x10004);linked.ResetRecordManager();
        Check(control.NativeField55DFC==0&&control.NativeField55E04==0&&control.NativeField55E08==0&&control.NativeField55E0C==0,"reset writes canonical transition aliases");
        registry.EnsureForCommand(1).SetDraw(7,0,0,1,1,0,0,0);registry.EnsureForCommand(2).SetDraw(9,0,0,1,1,0,0,0);
        for(var n=0;n<1000;n++){registry.CopyForCommand(1,2);registry.SwapForCommand(1,2);registry.QueryActiveSource(1);registry.EraseRangeForCommand(int.MaxValue,2);}
        var allocated=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<10000;n++){registry.CopyForCommand(1,2);registry.SwapForCommand(1,2);registry.QueryActiveSource(1);registry.EraseRangeForCommand(int.MaxValue,2);}
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0,"existing copy/swap/query/empty-range zero allocations");
        return checks;
    }
    internal static void Run(string fixture,string output)
    {
        var lifecycleChecks=RunLifecycle();
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"oracle-initializer.bin"));
        var cases=BitConverter.ToInt32(input,0);var checks=0;
        void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Native record registry: "+message);}
        Check(cases==1024&&input.Length==4+740*cases&&oracle.Length==4+744*cases,"complete independent initializer fixture");
        var words=new uint[185];
        for(var n=0;n<cases;n++)
        {
            Buffer.BlockCopy(input,4+n*740,words,0,740);Sys4NativeRecordInitializer.ResetWords(words);
            for(var j=0;j<185;j++)Check(words[j]==BitConverter.ToUInt32(oracle,4+n*744+j*4),"every native initialized word overwrites prior storage");
        }
        var manager=new Sys4NativeGraphicsWaitState();var registry=new Sys4NativeRecordRegistry(manager);var host=new Host(registry,manager);
        var stored=registry.EnsureForCommand(-7);stored.CopyWordsTo(words);
        for(var j=0;j<185;j++)Check(words[j]==BitConverter.ToUInt32(oracle,4+j*4),"missing signed-key slot uses native initializer");
        Check(manager.DirtyB574==1&&stored.Word(0)==0,"missing ensure dirties but does not activate");
        manager.ObserveClock(100);manager.BeginManager(true);
        Check(ReferenceEquals(stored,registry.EnsureForCommand(-7))&&manager.DirtyB574==0,"existing ensure preserves identity and does not dirty");
        Check(!registry.DrawCopied(-7,host)&&host.Calls==0,"inactive ordinary record skips copied host");manager.EndManager();
        var retained=(uint[])words.Clone();retained[0x2dc/4]=0xdeadbeef;registry.AddRetainedForSetup(42,retained);retained[0x2dc/4]=0;
        Check(registry.RequireExisting(42).Word(0x2dc)==0xdeadbeef,"retained setup owns all raw words independently");
        registry.EnsureForCommand(int.MaxValue);registry.EnsureForCommand(int.MinValue);registry.EnsureForCommand(0);
        Check(registry.Count==5&&registry.IdAt(0)==int.MinValue&&registry.IdAt(1)==-7&&registry.IdAt(2)==0&&registry.IdAt(3)==42&&registry.IdAt(4)==int.MaxValue,"native signed-key iteration order retained independently of hot lookup");
        stored.SetDraw(7,0,0,128,128,1,2,3);stored.SetTimedScale(0,100,2,3,1);
        manager.ObserveClock(100);manager.BeginManager(true);host.Result=false;
        Check(!registry.DrawCopied(-7,host)&&stored.Word(0x34)==100&&host.Calls==1,"false physical draw result still commits evaluated clock after return");manager.EndManager();
        manager.ObserveClock(200);manager.BeginManager(true);host.Result=true;host.TryReentry=true;
        Check(registry.DrawCopied(-7,host)&&host.ReentryRejected&&stored.Word(0x50)==0&&stored.Word(0x6c)==0x40000000,"endpoint writeback and rejected reentry");manager.EndManager();host.TryReentry=false;
        var rejected=false;try{registry.DrawCopied(-7,new Host(registry,new Sys4NativeGraphicsWaitState()));}catch(InvalidOperationException){rejected=true;}Check(rejected,"foreign captured manager rejects");
        rejected=false;try{registry.DrawCopied(999,host);}catch(InvalidOperationException){rejected=true;}Check(rejected,"missing direct lookup rejects undefined native stack insertion");
        for(var n=0;n<1000;n++){manager.ObserveClock((uint)(201+n));manager.BeginManager(true);registry.DrawCopied(-7,host);manager.EndManager();}
        var allocated=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<10000;n++){manager.ObserveClock((uint)(1201+n));manager.BeginManager(true);registry.EnsureForCommand(-7);registry.DrawCopied(-7,host);manager.EndManager();}
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;
        if(allocated!=0)
        {
            long Meter(Action action){action();var before=GC.GetAllocatedBytesForCurrentThread();for(var n=0;n<1000;n++)action();return GC.GetAllocatedBytesForCurrentThread()-before;}
            var ensure=Meter(()=>registry.EnsureForCommand(-7));var lookup=Meter(()=>registry.RequireExisting(-7));
            manager.BeginManager(true);var draw=Meter(()=>registry.DrawCopied(-7,host));var finite=Meter(()=>registry.CopiedRecord.PrepareFiniteMatrices(manager.ClockB56C,false));manager.EndManager();
            File.WriteAllText(Path.Combine(output,"registry-allocation-diagnostic.json"),"{\"activeLoopBytes\":"+allocated+",\"ensure1000\":"+ensure+",\"lookup1000\":"+lookup+",\"draw1000\":"+draw+",\"finite1000\":"+finite+"}");
        }
        Check(allocated==0,"existing-slot copied finite evaluation/writeback zero allocations: "+allocated);
        Check(registry.RequireExisting(42).Word(0x2dc)==0xdeadbeef,"reused copied owner leaves other slot untouched");
        stored.CopyWordsTo(words);host.Fail=true;manager.BeginManager(true);
        rejected=false;try{registry.DrawCopied(-7,host);}catch(InvalidOperationException){rejected=true;}manager.EndManager();
        Check(rejected&&stored.RetainedWordsEqual(words),"unproved exception does not commit copy");
        rejected=false;try{registry.EnsureForCommand(-7);}catch(InvalidOperationException){rejected=true;}Check(rejected,"unproved exception requires registry retirement");
        var mutationManager=new Sys4NativeGraphicsWaitState();var mutationRegistry=new Sys4NativeRecordRegistry(mutationManager);var mutationRecord=mutationRegistry.EnsureForCommand(1);mutationRecord.SetDraw(7,0,0,1,1,0,0,0);
        var mutationHost=new Host(mutationRegistry,mutationManager){Mutate=true};mutationManager.BeginManager(true);rejected=false;
        try{mutationRegistry.DrawCopied(1,mutationHost);}catch(InvalidOperationException){rejected=true;}mutationManager.EndManager();Check(rejected,"retained raw mutation through stale record reference rejects completion");
        File.WriteAllText(Path.Combine(output,"native-record-registry-tests.json"),"{\"status\":\"PASS\",\"cases\":"+cases+",\"checks\":"+(checks+lifecycleChecks)+",\"allocationBytes\":"+allocated+",\"scope\":\"Native raw initializer185 words, 3000 independent model lifecycle steps/reset mask/signed overflow/copy/swap/query and supplied same-manager copied draw ordering/false-result writeback/lifetime against integer fixture; synthetic reached finite callback, not live VM/source/window/device/render/factory/native-video/FPS acceptance\"}");
    }
}
