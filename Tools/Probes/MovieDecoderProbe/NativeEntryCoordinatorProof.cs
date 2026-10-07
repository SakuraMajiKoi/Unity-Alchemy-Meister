using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeEntryCoordinatorProof
{
    public static async Task Run(string root,string fixture,string executable,string output)
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(fixture));var observed=doc.RootElement.GetProperty("movieEntry");
        var resource=observed.GetProperty("resource").GetInt32();var surface=observed.GetProperty("surface").GetInt32();
        var width=observed.GetProperty("texture").GetProperty("Width").GetInt32();var height=observed.GetProperty("texture").GetProperty("Height").GetInt32();
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game","Original Game"),Path.Combine(root,"Ported Game","Mods"),Path.Combine(root,"Ported Game","Remaster"));
        var source=vfs.ResolveNumeric(resource);var bytes=source.ReadAllBytes();var hash=Convert.ToHexString(SHA256.HashData(bytes));
        var checks=0;void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException(name);}
        Check(hash==Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,"Unapproved live fixture");
        var state=new Sys4RenderState();state.CreateTexture(surface,width,height,0);
        var binding=state.BindMoviePixelSource(surface,source.Provenance,hash,resource);
        var owner=state.MovieState.BindPreparedMovie(surface,resource,true);
        var bridge=await Sys4NativeMovieBridgeProbe.PrepareAsync(executable,binding.Key,bytes,CancellationToken.None,true);
        var life=new Sys4PreparedMovieLifecycle(state,owner,binding,()=>bridge.StartCompletedAsync(binding.Key,2),()=>bridge.RetireAsync());
        double stopSeconds=0;
        async Task<Sys4PreparedMovieQueries.Position> Query()
        {
            Check(life.PendingStart&&!owner.IsPlaying&&bridge.Snapshot().RunCalls==0,"Live query interleaved Run");
            var reply=await bridge.ControlAsync(binding.Key,0).ConfigureAwait(false);stopSeconds=reply.Stop;
            return new(reply.Current,reply.Stop);
        }
        var q=new Sys4PreparedMovieQueries(state.MovieState,owner,life,()=>bridge.PlaybackPass,Query);
        var entry=new Sys4PreparedMovieEntry(life,q);
        try
        {
            var pixels=new byte[width*height*4];Check(bridge.CopyPreroll(binding.Key,pixels,out _)&&entry.PublishReadyFrame(binding.Key,pixels),"Live prepared picture missing");
            var watch=Stopwatch.StartNew();Check(entry.Begin(2,0),"Live entry begin rejected");var submitMs=watch.Elapsed.TotalMilliseconds;
            Check(!entry.AdvanceStart(100,true)&&!owner.IsPlaying,"Live entry started before duration");
            await q.Pending!;var queryCompletedMs=watch.Elapsed.TotalMilliseconds;
            using var origin=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"Tools","Artifacts","CombatC2h3","Verified","Regression","TraceFinal","movie-duration-writeback.json")));
            var row=origin.RootElement.GetProperty("origin").GetProperty("row").GetInt32();
            var btl=vfs.ReadAllBytes("BTL.BIN");var header=Sys4Header.Parse(btl);
            Check(Convert.ToHexString(SHA256.HashData(btl))=="8687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404","BTL source changed");
            Sys4Argument Argument(int offset)=>new(BitConverter.ToUInt32(btl,offset),BitConverter.ToUInt32(btl,offset+4));
            Check(BitConverter.ToUInt32(btl,0x10D48)==0x61&&BitConverter.ToUInt32(btl,0x10D64)==0x23F,"Duration call sites changed");
            var pointer=new Sys4Instruction(0x10D48,0x61,"authored-duration-pointer",new[]{Argument(0x10D4C),Argument(0x10D54),Argument(0x10D5C)});
            var destination=Argument(0x10D68);var cell=unchecked(pointer.Arguments[1].RawValue+(uint)row);
            var vm=new Sys4Vm();vm.SetLocalInteger(0x1000,row);vm.SetGlobalInteger(cell-1,31);vm.SetGlobalInteger(cell+1,-7);var rng=vm.RandomState;
            watch.Restart();
            Check(entry.TryCommitDuration(value=>
            {
                var assignment=new Sys4Instruction(0x10D64,0x55,"explicit-synthetic-completed-query-write",new[]{destination,new Sys4Argument(0,unchecked((uint)value))});
                var end=new Sys4Instruction(0x10D78,2,"isolated-end",Array.Empty<Sys4Argument>());
                Check(vm.Run(new Sys4Script(header,new[]{pointer,assignment,end},0x10D7C)).StopReason==Sys4VmStopReason.Completed,"Actual pointer write failed");
            }),"Live duration commit rejected");
            var commitMs=watch.Elapsed.TotalMilliseconds;
            Check(vm.TryGetGlobalInteger(cell,out var value)&&value==Sys4MovieQueryConversion.StoredDoubleMilliseconds(stopSeconds)&&value==997,"Live stop destination differs");
            Check(vm.TryGetGlobalInteger(cell-1,out var left)&&left==31&&vm.TryGetGlobalInteger(cell+1,out var right)&&right==-7&&vm.RandomState==rng&&vm.RandomModuloCount==0,"Live write changed neighbors/RNG");
            Check(entry.DurationWriteCount==1&&!entry.TryCommitDuration(_=>throw new Exception("Repeated destination write")),"Live write repeated");
            Check(!owner.IsPlaying&&state.QuerySurfaceMovieStatus(surface)==0&&bridge.Snapshot().RunCalls==0,"Duration query published playing");
            watch.Restart();Check(entry.AdvanceStart(100,true),"Live start rejected");var startSubmitMs=watch.Elapsed.TotalMilliseconds;
            await life.StartCompletion!;var ackMs=watch.Elapsed.TotalMilliseconds;
            Check(!owner.IsPlaying&&entry.CompleteStart()&&owner.IsPlaying,"Live host acknowledgment differs");
            var mute=await bridge.ControlAsync(binding.Key,9);Check(mute.AttenuationAfter==-10000,"Live probe unmuted graph");
            await entry.Retire(2);Check(owner.IsRetired&&!life.IsCurrent&&bridge.Snapshot().RunCalls==1,"Live retirement not joined");
            File.WriteAllText(Path.Combine(output,"native-entry-coordinator.json"),JsonSerializer.Serialize(new{status="PASS",checks,submitMs,queryCompletedMs,commitMs,startSubmitMs,ackMs,stopSeconds,duration=value,row,durationCell=$"0x{cell:X}",writes=entry.DurationWriteCount,pixels=Convert.ToHexString(SHA256.HashData(pixels)),scope="fresh-muted-worker:isolated-authored-pointer:synthetic-query-assignment:not-VM-entry",retirement="joined"},new JsonSerializerOptions{WriteIndented=true}));
        }
        finally{await entry.Retire(2);}
        File.WriteAllText(Path.Combine(output,"result.txt"),"PASS: live muted prepared entry/query/pointer write/start acknowledgment/retirement.");
    }
}
