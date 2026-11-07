using System;
using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeInputSnapshot788Tests
{
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string name)
        {checks++;if(!value)throw new InvalidOperationException("Native input snapshot 788: "+name);}

        var sourceLatch=new Sys4NativeSkipClickLatch721{Value=-123456789};
        var source=new Sys4NativeInputCallbacks(sourceLatch);
        Check(source.Register(0,0,int.MinValue)&&source.Register(39,31,int.MaxValue),"signed callback targets admitted");
        source.Begin(3,5,(1u<<2)|(1u<<4));
        Check(source.Select(3,5,out var action,out _,out var resumes)&&action==2&&resumes&&source.ScanIndex(3)==3,
            "scan position advanced through authored selection");
        source.Begin(39,31,0);
        source.FinishFlush();
        source.AccumulatePendingMask(uint.MaxValue);
        sourceLatch.Value=-123456789;

        // Expected values are retained independently from the source arrays.
        var expectedTargets=new int[40*33];Array.Fill(expectedTargets,-1);
        expectedTargets[0]=int.MinValue;expectedTargets[39*33+31]=int.MaxValue;
        var expectedScans=new int[40];expectedScans[3]=3;expectedScans[39]=0;
        var expectedCounts=new int[40];expectedCounts[3]=5;expectedCounts[39]=31;
        var expectedPending=uint.MaxValue;const int expected71F1C=1,expected71F28=-123456789;

        var snapshot=source.Capture788(Sys4NativeInputCallbacks.SnapshotLogicalBytes788);
        var rejected=false;
        try{source.Capture788(Sys4NativeInputCallbacks.SnapshotLogicalBytes788-1);}
        catch(InvalidOperationException){rejected=true;}
        Check(rejected,"one-byte-short logical budget refused");

        var candidateLatch=new Sys4NativeSkipClickLatch721();
        var candidate=snapshot.Create788(candidateLatch);
        Check(snapshot.Matches788(candidate),"candidate exactly matches full snapshot");
        Check(candidate.NativeField71F1C==expected71F1C&&candidate.NativeField71F28==expected71F28&&
            candidate.PendingMask==expectedPending,"scalar and full unsigned mask preserved");
        for(var context=0;context<40;context++)
        {
            Check(candidate.ScanIndex(context)==expectedScans[context]&&candidate.CountSnapshot(context)==expectedCounts[context],
                "all per-context scan/count values preserved");
            for(var slot=0;slot<33;slot++)
                Check(candidate.Target(context,slot)==expectedTargets[context*33+slot],"all callback targets preserved");
        }

        candidateLatch.Value=456;
        Check(candidate.NativeField71F28==456&&snapshot.Matches788(candidate)==false,
            "candidate owns supplied fresh shared latch and mutation is detected");
        candidateLatch.Value=expected71F28;
        Check(snapshot.Matches788(candidate),"restored latch returns to exact snapshot state");

        source.Register(0,0,7);sourceLatch.Value=99;source.ClearPendingMask();
        Check(snapshot.Matches788(candidate),"source mutations cannot alter snapshot or candidate");
        candidate.Register(0,0,8);
        Check(source.Target(0,0)==7&&!snapshot.Matches788(candidate),"candidate arrays are independent from source");

        File.WriteAllText(System.IO.Path.Combine(output,"native-input-snapshot-788-tests.json"),
            JsonSerializer.Serialize(new{status="PASS",checks,logicalBytes=Sys4NativeInputCallbacks.SnapshotLogicalBytes788,
                sourceReferencesRetained=false,hostAttached=false,vmDispatchIntegrated=false,
                scope="synthetic deep snapshot/import and fresh latch alias only"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
