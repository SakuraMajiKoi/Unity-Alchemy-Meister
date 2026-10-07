using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeQueueOwnershipTests
{
    internal static void Run(string output)
    {
        var checks=0;var calls=new List<int>();
        void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException("Queue ownership: "+reason);}
        bool Create(int resource){calls.Add(resource);return true;}
        var setup=new Sys4NativeQueueInitialization(0,false);
        Check(setup.Prepare(0,2,Create)&&calls.Count==0,"empty queue never compiles effects");
        Check(setup.Prepare(1,0,Create)&&calls.Count==0,"level0 never compiles effects");
        Check(setup.Prepare(1,1,Create)&&calls.SequenceEqual(new[]{200})&&setup.AlphaResource==200,"level1 selects200");
        calls.Clear();Check(setup.Prepare(1,2,Create)&&calls.SequenceEqual(new[]{203})&&setup.AlphaResource==200&&setup.BlurReady,"promotion retains200 and adds203");
        calls.Clear();Check(setup.Prepare(1,2,Create)&&calls.Count==0,"prepared handles never recompile");
        setup=new Sys4NativeQueueInitialization(0,false);calls.Clear();
        Check(setup.Prepare(1,2,Create)&&calls.SequenceEqual(new[]{201,203}),"level2 ordered201 then203");
        calls.Clear();Check(setup.Prepare(1,1,Create)&&setup.AlphaResource==201&&calls.Count==0,"demotion preserves201");
        setup=new Sys4NativeQueueInitialization(0,false);calls.Clear();
        Check(!setup.Prepare(1,2,r=>{calls.Add(r);return false;})&&calls.SequenceEqual(new[]{201})&&setup.AlphaResource==0&&!setup.BlurReady,"first failure aborts before203");
        calls.Clear();Check(!setup.Prepare(1,2,r=>{calls.Add(r);return r!=203;})&&calls.SequenceEqual(new[]{201,203})&&setup.AlphaResource==201&&!setup.BlurReady,"second failure preserves successful201");
        calls.Clear();Check(setup.Prepare(1,2,Create)&&calls.SequenceEqual(new[]{203}),"retry only missing203");
        var raw=Enumerable.Range(0,48).Select(i=>unchecked((uint)(0x80000000u+(uint)i*0x1020304u))).ToArray();
        raw[1]=0x80000000;raw[7]=0x7FC01234;
        var saved=Enumerable.Range(0,48).Select(i=>unchecked((uint)(0x12345678+i))).ToArray();
        var matrix=new Sys4NativeOuterMatrixState(raw,saved,0,73,99);
        matrix.SaveAndReset();
        for(var i=0;i<48;i++){Check(matrix.SavedWord(i)==raw[i],"raw saved word"+i);Check(matrix.CurrentWord(i)==(i%16%5==0?0x3F800000u:0u),"identity word"+i);}
        Check(matrix.NestingA5A0==1&&matrix.CurrentModeA598==0&&matrix.SavedModeA59C==73,"outer mode ownership");
        matrix.SetCurrentWord(3,0x7FA00019);matrix.SaveAndReset();
        Check(matrix.NestingA5A0==2&&matrix.CurrentWord(3)==0x7FA00019&&matrix.SavedWord(7)==raw[7],"nested save neither resets nor overwrites saved slot");
        matrix.Restore();Check(matrix.NestingA5A0==1&&matrix.CurrentWord(3)==0x7FA00019,"nested restore defers");
        matrix.Restore();
        for(var i=0;i<48;i++){Check(matrix.CurrentWord(i)==raw[i],"bit-exact restored word"+i);Check(matrix.SavedWord(i)==(i%16%5==0?0x3F800000u:0u),"saved slot reset"+i);}
        Check(matrix.CurrentModeA598==73&&matrix.SavedModeA59C==0,"restored mode clears saved mode");
        matrix.Restore();Check(matrix.NestingA5A0==-1&&matrix.CurrentWord(3)==0&&matrix.CurrentModeA598==0,"unbalanced restore follows signed native counter");
        matrix=new Sys4NativeOuterMatrixState(raw,saved,int.MaxValue,73,99);matrix.SaveAndReset();
        Check(matrix.NestingA5A0==int.MinValue&&matrix.CurrentWord(3)==0,"signed increment wraps before native gate");
        matrix=new Sys4NativeOuterMatrixState(raw,saved,int.MinValue,73,99);matrix.Restore();
        Check(matrix.NestingA5A0==int.MaxValue&&matrix.CurrentWord(3)==raw[3],"signed decrement wraps before restore gate");
        matrix=new Sys4NativeOuterMatrixState(raw,saved,0,73,99);matrix.SaveAndReset();matrix.Restore();
        var start=GC.GetAllocatedBytesForCurrentThread();for(var i=0;i<1000;i++){matrix.SaveAndReset();matrix.Restore();}
        Check(GC.GetAllocatedBytesForCurrentThread()==start,"prewarmed matrix save/restore allocates zero");
        var queue=new Sys4NativeSurfaceTransitionQueue();
        foreach(var key in new[]{7,int.MinValue,-1,int.MaxValue})queue.Enqueue(key,70,1,1,2,1,0,1,_=>{});
        queue.PrepareKeyTraversal();Check(queue.PreparedKeys.SequenceEqual(new[]{int.MinValue,-1,7,int.MaxValue}),"prepared signed key order");
        foreach(var key in queue.PreparedKeys)queue.Visit(key,100);
        Check(queue.OrderedCommands.All(c=>c.Start4==100),"live value replacement preserves prepared key order");
        queue.Enqueue(9,70,1,1,2,1,0,1,_=>{});var rejected=false;
        try{var length=queue.PreparedKeys.Length;}catch(InvalidOperationException){rejected=true;}
        Check(rejected,"new key invalidates prepared traversal");queue.PrepareKeyTraversal();queue.Clear();rejected=false;
        try{var length=queue.PreparedKeys.Length;}catch(InvalidOperationException){rejected=true;}
        Check(rejected,"clear invalidates traversal");
        File.WriteAllText(Path.Combine(output,"native-queue-ownership-tests.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Native effect initialization/failure/sticky ownership; exact raw matrix nesting; prepared signed type0 keys; no production/full manager activation"}));
    }
}
