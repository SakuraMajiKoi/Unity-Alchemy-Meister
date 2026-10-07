#nullable enable
using System;
using System.IO;
using Kamidori.Scripting;
internal static class NativeFiniteRotationTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"oracle.bin"));
        var cases=BitConverter.ToInt32(input,0);var checks=0;
        void Check(bool ok,string text){checks++;if(!ok)throw new InvalidOperationException("Finite rotation: "+text);}
        Check(cases==4096&&input.Length==4+44*cases&&oracle.Length==4+80*cases,"complete independent fixture");
        Sys4NativeRotationMath.Prepare();var initial=new uint[185];Sys4NativeRecordInitializer.ResetWords(initial);
        Sys4NativeRecordMatrices? hot=null;Sys4NativeGraphicsWaitState? hotManager=null;
        for(var n=0;n<cases;n++)
        {
            var at=4+44*n;var manager=new Sys4NativeGraphicsWaitState();var record=new Sys4NativeRecordMatrices(manager,initial);
            float Value(int p)=>BitConverter.ToSingle(input,at+4*p);
            var elapsed=BitConverter.ToInt32(input,at+32);var duration=BitConverter.ToInt32(input,at+40);
            record.SetDraw(43,0,0,1,1,0,0,0);record.SetRotation(Value(0),Value(1),Value(2),Value(3));
            record.SetTimedRotation(0,duration,Value(4),Value(5),Value(6),Value(7));
            manager.ObserveClock(1);manager.BeginManager(true);record.PrepareFiniteMatrices(1,false);
            Check(record.Word(0x34)==1&&record.Word(0x2d4)==0&&manager.PendingB57C==1,"strict delay retains tail/start/pending");manager.EndManager();
            manager.ObserveClock((uint)(1+elapsed));manager.BeginManager(true);record.PrepareFiniteMatrices((uint)(1+elapsed),false);
            for(var p=0;p<4;p++)Check(record.Word(0x2d4+4*p)==BitConverter.ToUInt32(oracle,4+80*n+4*p),"independent intermediate axis/radians raw tail");
            for(var p=0;p<16;p++)Check(record.PreparedWord(1,p)==BitConverter.ToUInt32(oracle,4+80*n+16+4*p),"independent intermediate matrix");
            Check(record.Word(0x204)==unchecked((uint)BitConverter.SingleToInt32Bits(Value(3)))&&record.Word(0x208)==unchecked((uint)BitConverter.SingleToInt32Bits(Value(7)))&&manager.PendingB57C==1,"interior retains current/target and pending");manager.EndManager();
            if(n==cases-1){hot=record;hotManager=manager;}
            else
            {
                var target=new uint[16];for(var p=0;p<16;p++)target[p]=record.Word(0x12c+4*p);
                manager.ObserveClock(unchecked(1u+(uint)duration));manager.BeginManager(true);record.PrepareFiniteMatrices(unchecked(1u+(uint)duration),false);
                for(var p=0;p<16;p++)Check(record.Word(0xec+4*p)==target[p]&&record.Word(0x12c+4*p)==(p%5==0?0x3f800000u:0u),"endpoint target copy/identity reset");
                Check(record.Word(0x40)==0&&record.Word(0x54)==0&&record.Word(0x208)==0&&record.Word(0x1f8)==0&&record.Word(0x34)==0&&record.Word(0)==1&&manager.PendingB57C==0,"endpoint coupled raw/reset/pending");manager.EndManager();
            }
        }
        if(hot==null||hotManager==null)throw new InvalidOperationException("Missing prepared active case");
        hotManager.ObserveClock(123456789);hotManager.BeginManager(true);
        for(var n=0;n<1000;n++)hot.PrepareFiniteMatrices(123456789,false);
        var allocated=GC.GetAllocatedBytesForCurrentThread();for(var n=0;n<10000;n++)hot.PrepareFiniteMatrices(123456789,false);
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0,"hot finite rotation allocates zero");hotManager.EndManager();
        hotManager.RequestForceCompletion();hotManager.ObserveClock(123456790);hotManager.BeginManager(true);hot.PrepareFiniteMatrices(123456790,false);
        Check(hot.Word(0x54)==0&&hotManager.PendingB57C==0&&hot.Word(0x34)==0,"force endpoint no added animation pacing");hotManager.EndManager();
        var detachedManager=new Sys4NativeGraphicsWaitState();var detached=new Sys4NativeRecordMatrices(detachedManager,initial);
        detached.SetDraw(43,0,0,1,1,0,0,0);detached.SetRotation(0,0,1,0);detached.SetTimedRotation(50,100,0,1,0,90);detached.SetControlWord(1);
        detachedManager.RequestForceCompletion();
        foreach(var clock in new[]{0u,1u,20u,75u})
        {
            detachedManager.ObserveClock(clock);detachedManager.BeginManager(true);detached.PrepareFiniteMatrices(clock,false);
            Check(detached.Word(0x54)==100&&detachedManager.PendingB57C==0&&detachedManager.DirtyB574==1,"detached excludes force/pending, retains authored duration");
            Check(detached.Word(0x34)==(clock==0?0u:1u),"zero sentinel recaptures once");
            if(clock<=20)Check(detached.Word(0x2d4)==0&&detached.Word(0x2e0)==0,"strict delayed raw tail untouched");
            detachedManager.EndManager();
        }
        detachedManager.ObserveClock(151);detachedManager.BeginManager(true);detached.PrepareFiniteMatrices(151,false);
        Check(detached.Word(0x54)==0&&detached.Word(0x2d0)==0&&detached.Word(0x2d8)==0x3f800000&&detached.Word(0x204)==0x42b40000,"detached endpoint clears control and publishes target axis/angle");detachedManager.EndManager();
        File.WriteAllText(Path.Combine(output,"native-finite-rotation-tests.json"),"{\"status\":\"PASS\",\"cases\":"+cases+",\"checks\":"+checks+",\"allocationBytes\":"+allocated+",\"scope\":\"Native-shaped x86/rational24/hardware witness versus copied rotation/intermediate tail/matrix/endpoints; no full live presentation/video/FPS acceptance\"}");
    }
}
