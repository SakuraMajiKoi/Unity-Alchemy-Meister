using System.Diagnostics;
using System.Text.Json;
using Kamidori.Scripting;

internal static class PacketSelection937Tests
{
    internal static void Run(string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException(why);}
        var pool=new Sys4GlyphPacketSelection937();var empty=pool.Capture();
        Check(empty.Count==0&&ReferenceEquals(empty,pool.Capture()),"empty selection stable");
        pool.Set(65,1);var first=pool.Capture();Check(empty.Count==0&&first[65]==1,"prior empty snapshot remains immutable");
        pool.Set(65,1);Check(ReferenceEquals(first,pool.Capture()),"unchanged assignment reuses immutable snapshot");
        pool.Set(65,2);var second=pool.Capture();Check(first[65]==1&&second[65]==2&&!ReferenceEquals(first,second),"last packet replacement leaves prior profile unchanged");
        var profileA=second;var profileB=second;pool.Set(66,3);pool.Set(65,4);
        Check(profileA.Count==1&&profileA[65]==2&&profileB[65]==2,"pool extension never implicitly refreshes profiles");
        profileA=pool.Capture();Check(profileA.Count==2&&profileA[65]==4&&profileA[66]==3&&profileB[65]==2,"explicit refresh advances only selected profile");
        Check(profileA.Keys.SequenceEqual(new uint[]{65,66}),"original insertion order retained after replacement");
        Check(profileA.Values.SequenceEqual(new[]{4,3}),"ordered values retained");
        Check(profileA.TryGetValue(66,out var id)&&id==3&&!profileA.TryGetValue(67,out _),"present and missing selection lookups");
        var source=new Dictionary<uint,int>{{65,10}};var owned=new Sys4GlyphPacketSelection937.Snapshot(source);source[65]=11;source[66]=12;
        Check(owned.Count==1&&owned[65]==10,"snapshot constructor takes independent dictionary ownership");
        Check((object)owned is not IDictionary<uint,int>,"no mutable dictionary interface escapes");
        var ordered=new Dictionary<uint,int>();var many=new Sys4GlyphPacketSelection937();
        var retained=new List<(Sys4GlyphPacketSelection937.Snapshot Saved,KeyValuePair<uint,int>[] Expected)>();
        for(int n=1;n<=300;n++)
        {
            uint key=(uint)(n%37);ordered[key]=n;many.Set(key,n);var captured=many.Capture();
            Check(captured.SequenceEqual(ordered),"ordered last-wins oracle across appended replacements");
            if(n%31==0)retained.Add((captured,ordered.ToArray()));
        }
        foreach(var old in retained)Check(old.Saved.SequenceEqual(old.Expected),"retained historical profile selection unchanged");
        var vocabulary=new Sys4GlyphPacketSelection937();var plain=new Dictionary<uint,int>();
        for(uint n=1;n<=1000;n++){vocabulary.Set(n,(int)n);plain[n]=(int)n;}
        var snapshot=vocabulary.Capture();var count=vocabulary.SnapshotBuilds;
        bool allReused=true;for(int n=0;n<10000;n++)allReused&=ReferenceEquals(snapshot,vocabulary.Capture());
        Check(allReused,"identical profiles share only an immutable selection");
        Check(vocabulary.SnapshotBuilds==count,"no repeated snapshot allocations for identical profiles");
        var watch=Stopwatch.StartNew();long allocated=GC.GetAllocatedBytesForCurrentThread();int total=0;
        for(int n=0;n<10000;n++){var copy=new Dictionary<uint,int>(plain);total+=copy.Count;GC.KeepAlive(copy);}
        var copyMs=watch.Elapsed.TotalMilliseconds;var copyBytes=GC.GetAllocatedBytesForCurrentThread()-allocated;
        watch.Restart();allocated=GC.GetAllocatedBytesForCurrentThread();int selected=0;
        for(int n=0;n<10000;n++)selected+=vocabulary.Capture().Count;
        var snapshotMs=watch.Elapsed.TotalMilliseconds;var snapshotBytes=GC.GetAllocatedBytesForCurrentThread()-allocated;
        Check(total==selected&&snapshotBytes<copyBytes,"same selected counts with bounded immutable-map allocation");
        File.WriteAllText(Path.Combine(output,"packet-selection937.json"),JsonSerializer.Serialize(new{status="PASS937_IMMUTABLE_PACKET_SELECTION",checks,copyMs,copyBytes,snapshotMs,snapshotBytes,
            scope="Pure synthetic ordered packet IDs; original insertion/last-wins semantics, historical snapshots and explicit per-profile refresh. Synthetic copy workload is not game/loading/native acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS937 immutable selection snapshots/order/refresh: {checks} checks");
    }
}
