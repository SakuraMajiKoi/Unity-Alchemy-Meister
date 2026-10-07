using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Security.Cryptography;
#if UNITY_EDITOR
using UnityEngine;
#else
using System.Text.Json;
#endif
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeMovieWaitRuntimeTests
{
    private static string Hash(byte[] bytes){using var hash=SHA256.Create();return BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-","");}
    [Serializable] private sealed class Report
    {
        public string status="PASS",sourceHash="",executableSha256="",scope="Actual muted owned movie runtime native wait and forced scheduled effect completion: captured Run clock, pre-EOF/next-pass cache, fresh Stop/seek/native Run bypassing delay, volume/enable ownership; no full gameplay/native-video acceptance";
        public bool systemClock;
        public int checks,clockCaptures,capturesDuringBarrier,RunCount,EofCount,PublishedFrameCount,journalObservations;
    }
    internal static async Task Run(IReadOnlyVfs vfs,string executable,string output)
    {
        void Stage(string name)=>File.AppendAllText(Path.Combine(output,"native-movie-stages.log"),DateTime.UtcNow.ToString("O")+" "+name+Environment.NewLine);
        Stage("fixture-start");
        var checks=0;void Check(bool value,string label){checks++;if(!value)throw new InvalidOperationException("Native movie wait runtime: "+label);}
        var source=vfs.ResolveNumeric(13419);var sourceHash=Hash(source.ReadAllBytes());
        Check(sourceHash==Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,"immutable approved ordinary movie identity");
        var vm=new Sys4Vm();vm.RenderState.CreateTexture(43,304,304,0);
        var runtime=new Sys4PreparedBattleMovieRuntime(vm,vfs,executable,true,false);
        var clockCaptures=0;runtime.EnableNativeGraphicsWait(()=>{clockCaptures++;return 1000u;});
        var wait=(ISys4NativeMovieWaitRuntime)runtime;
        try
        {
            Check(!wait.QueryNativeGraphicsWaitPending()&&!runtime.HasPendingHostWork,"prepared empty bank publishes false cache without clock sampling");
            await runtime.PrepareSourcesAsync(new[]{new Sys4BattleMovieCatalog.Source(13419,304,304)});
            Stage("initial-leases-prepared");
            runtime.Load(13419,43);runtime.Configure(43,4,vm.AudioState);runtime.Schedule(43,4,0);
            var watch=Stopwatch.StartNew();var sawPending=false;var sawPartial=false;var eofPending=false;var capturesDuringBarrier=0;
            while(runtime.EofCount==0)
            {
                runtime.Update(0,true);
                if(runtime.HasPendingHostWork)
                {
                    sawPartial=true;var rejected=false;try{wait.QueryNativeGraphicsWaitPending();}catch(InvalidOperationException){rejected=true;}
                    Check(rejected,"outstanding Run cannot expose partial wait cache");
                    var captured=clockCaptures;runtime.Update(uint.MaxValue,false);
                    Check(clockCaptures==captured,"asynchronous continuation does not resample captured pass clock");capturesDuringBarrier++;
                }
                else
                {
                    sawPending|=wait.QueryNativeGraphicsWaitPending();
                    if(runtime.EofCount!=0)eofPending=wait.QueryNativeGraphicsWaitPending();
                }
                if(watch.ElapsedMilliseconds>15000)throw new TimeoutException("Owned native movie wait runtime timeout");
                await Task.Delay(1);
            }
            Check(sawPartial&&capturesDuringBarrier!=0&&sawPending&&eofPending,"actual Run barrier and pre-EOF effect sample observed");
            runtime.Update(0,true);
            Check(!wait.QueryNativeGraphicsWaitPending()&&!runtime.HasPendingHostWork,"next retired-bank manager pass clears cached pending");
            Check(runtime.RunCount==1&&runtime.EofCount==1&&runtime.PublishedFrameCount>0,"actual owned MPEG starts once, publishes frames and retires at fresh backend EOF");
            Stage("normal-movie-EOF");
            await runtime.PrepareSourcesAsync(new[]{new Sys4BattleMovieCatalog.Source(13419,304,304)});
            vm.RenderState.CreateTexture(44,304,304,0);vm.RenderState.CreateTexture(45,304,304,0);
            var (_,recordedClock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new Exception("Unexpected sleep"));
            vm.TimerState.AttachNativeClock(recordedClock.Bind(()=>0));
            var journal=new WorkspaceMovieJournal();var recording=journal.Record(vm,vfs,runtime);
            var operations=new List<Action<ISys4MovieRuntime>>();
            void Record(Action<ISys4MovieRuntime> operation){operation(recording);operations.Add(operation);}
            bool ReadWait()
            {
                var expected=((ISys4NativeMovieWaitRuntime)recording).QueryNativeGraphicsWaitPending();
                operations.Add(r=>Check(((ISys4NativeMovieWaitRuntime)r).QueryNativeGraphicsWaitPending()==expected,"physical pending observation replays exactly"));
                return expected;
            }
            Record(r=>r.Load(13419,44));Record(r=>r.Configure(44,4,vm.AudioState));Record(r=>r.Schedule(44,4,60000));
            Record(r=>r.Load(13419,45));Record(r=>r.Configure(45,4,vm.AudioState));Record(r=>r.Schedule(45,4,60000));
            Record(r=>r.Update(0,true));
            Check(runtime.RunCount==1&&ReadWait()&&
                vm.RenderState.MovieState.TryGet(44,out var delayed)&&delayed.NativePendingStart424,
                "authored delay retains scheduled owner and effect wait without Run");
            vm.RenderState.MovieState.TryGet(44,out var forcedOwner);var enabled=forcedOwner.SoundEnabled;
            vm.RenderState.MovieState.TryGet(45,out var laterOwner);
            Record(r=>((ISys4NativeMovieEffectsRuntime)r).BeginNativeEffectCompletion());
            Check(forcedOwner.RequestedSoundVolume==0&&forcedOwner.SoundEnabled==enabled,
                "force completion changes requested volume only");
            Check(laterOwner.RequestedSoundVolume==10000&&laterOwner.NativePendingStart424,
                "later ascending slot stays untouched behind first asynchronous effect operation");
            var loadRejected=false;try{runtime.Load(13419,46);}catch(InvalidOperationException){loadRejected=true;}
            Check(loadRejected&&runtime.LoadCount==3,"movie bank replacement rejects before publication during force completion");
            var forcePartial=false;watch.Restart();
            while(runtime.EofCount<3)
            {
                if(runtime.HasPendingHostWork)
                {
                    forcePartial=true;var rejected=false;try{wait.QueryNativeGraphicsWaitPending();}catch(InvalidOperationException){rejected=true;}
                    Check(rejected,"force seek and Run cannot expose stale manager cache");
                }
                Record(r=>r.Update(0,true));
                if(watch.ElapsedMilliseconds>15000)throw new TimeoutException("Owned native movie force completion timeout");
                await Task.Delay(1);
            }
            Check(forcePartial&&runtime.RunCount==3&&!forcedOwner.NativePendingStart424&&forcedOwner.IsRetired&&
                laterOwner.IsRetired&&laterOwner.RequestedSoundVolume==0&&laterOwner.SoundEnabled==enabled,
                "fresh Stop/seek/native Run bypasses delay and reaches backend EOF");
            Record(r=>r.Update(0,true));Check(!ReadWait(),"forced retired bank clears wait on next manager pass");
            using var bytes=new MemoryStream();using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))journal.Write(writer);bytes.Position=0;
            WorkspaceMovieJournal decoded;using(var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true))decoded=WorkspaceMovieJournal.Read(reader);
            var replayVm=new Sys4Vm();replayVm.RenderState.CreateTexture(44,304,304,0);replayVm.RenderState.CreateTexture(45,304,304,0);
            var (_,replayClock)=WorkspaceHostClockJournal.Record(0,0,()=>500000u,_=>throw new Exception("Unexpected replay sleep"));
            replayVm.TimerState.AttachNativeClock(replayClock.Bind(()=>0));var replay=decoded.Replay(replayVm,vfs);
            foreach(var operation in operations)operation(replay);
            WorkspaceMovieJournal.RequireConsumed(replay);
            Check(replayVm.RenderState.MovieState.Movies.Count==0&&runtime.RunCount==3&&runtime.EofCount==3,
                "physical ordered force/volume/Run/EOF observations serialize and replay without a backend");
            Stage("forced-slots-and-replay-complete");
            await runtime.PrepareSourcesAsync(new[]{new Sys4BattleMovieCatalog.Source(13419,304,304)});
            vm.RenderState.CreateTexture(46,304,304,0);runtime.Load(13419,46);runtime.Configure(46,4,vm.AudioState);runtime.Schedule(46,4,60000);
            runtime.Update(0,true);runtime.BeginNativeEffectCompletion();
            Check(runtime.HasPendingHostWork,"owned Stop/seek operation pending before retirement");
            var retirement=runtime.RetireAsync();Check(ReferenceEquals(retirement,runtime.RetireAsync()),"retirement joins exactly one owned task");
            Stage("pending-effect-retirement-requested");
            await retirement;
            Stage("pending-effect-retirement-joined");
            Check(vm.RenderState.MovieState.Movies.Count==0&&runtime.RunCount==3,
                "retiring pending native effect joins worker and submits no later seek/Run or owner publication");
            var report=new Report{
                status="PASS",systemClock=false,checks=checks,clockCaptures=clockCaptures,capturesDuringBarrier=capturesDuringBarrier,
                RunCount=runtime.RunCount,EofCount=runtime.EofCount,PublishedFrameCount=runtime.PublishedFrameCount,
                sourceHash=sourceHash,executableSha256=Hash(File.ReadAllBytes(executable)),journalObservations=journal.Count
            };
#if UNITY_EDITOR
            var json=JsonUtility.ToJson(report,true);
#else
            var json=JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true,IncludeFields=true});
#endif
            File.WriteAllText(Path.Combine(output,"native-movie-wait-runtime-tests.json"),json);
        }
        finally{await runtime.RetireAsync();}
    }
}
