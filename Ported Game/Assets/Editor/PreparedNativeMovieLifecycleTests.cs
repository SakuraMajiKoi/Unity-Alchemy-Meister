using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using System.Threading.Tasks;
using Kamidori.Scripting;
using Kamidori.Runtime;

internal static class PreparedNativeMovieLifecycleTests
{
    internal static void RunDirectStart357(string output)
    {
        var checks=0;void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Native direct movie Run357: "+label);}
        foreach(var flags in new[]{0,1,2,4,0x20004,int.MinValue}){
            var renderer=new Sys4RenderState();renderer.CreateTexture(42,4,4,0);
            var binding=renderer.BindMoviePixelSource(42,"OWNED_DIRECT_RUN_FIXTURE",new string('A',64),17458);
            var owner=renderer.MovieState.BindPreparedMovie(42,17458,true);var epoch=owner.SourceEpoch;
            var completion=new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);var runs=0;var retired=0;
            var lifecycle=new Sys4PreparedMovieLifecycle(renderer,owner,binding,()=>{runs++;return completion.Task;},()=>{retired++;return Task.CompletedTask;});
            Check(lifecycle.Schedule(4,60000),"pre-existing pending schedule prepared");
            var pendingFlags=owner.NativeScheduledFlags430;var delay=owner.NativeDelay428;
            Check(lifecycle.SubmitNativeDirectStart(flags)&&runs==1&&lifecycle.Starting,"direct Run submits immediately without delay eligibility");
            Check(owner.NativePendingStart424&&owner.NativeStart42C==0&&owner.NativeDelay428==delay&&owner.NativeScheduledFlags430==pendingFlags,"direct native Run preserves all pending-start fields");
            Check(owner.NativeRetainedFlags440==null&&!owner.IsPlaying&&!lifecycle.CompleteStart(),"retained Run/status remains unpublished before asynchronous acknowledgment");
            var rejected=false;try{lifecycle.SubmitNativeDirectStart(flags);}catch(InvalidOperationException){rejected=true;}
            Check(rejected&&runs==1,"overlapping owned transport submission rejects without extra Run");
            //Native ignores Run HRESULT, then assigns flags and playing state.
            completion.SetResult(unchecked((int)0x80004005));
            Check(lifecycle.CompleteStart()&&owner.NativeRetainedFlags440==flags&&owner.IsPlaying&&lifecycle.CompletedRunHresult==unchecked((int)0x80004005),"completed failing HRESULT still publishes native post-Run fields");
            Check(owner.NativePendingStart424&&owner.NativeStart42C==0&&owner.NativeDelay428==delay&&owner.SourceEpoch==epoch,"direct acknowledgment does not consume schedule/clock or change source epoch");
            lifecycle.Retire(2).GetAwaiter().GetResult();
            Check(!lifecycle.SubmitNativeDirectStart(flags)&&runs==1&&retired==1,"retired captured owner cannot Run again");
        }
        File.WriteAllText(Path.Combine(output,"native-direct-movie-run357-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"scope\":\"Native689C0 direct asynchronous Run ownership versus68AF0 delayed start; six flags, untouched424/428/42C/430, no pre-ack publication, ignored HRESULT then440/playing, source epoch/retirement guards. Owned numeric backend only, no modal opcode/audio/movie playback/native timing acceptance\"}");
    }
    internal static void Run(string output, Sys4Vm vm, Sys4NativeSurfaceGeometryRegistry sources,
        Sys4PreparedNativeSurfaceWriter writer, Sys4PreparedTargetRaster raster,
        Sys4PreparedRecordRasterHost host, Sys4NativeRecordMatrices record, Func<bool> render,
        byte[] frame, byte[] referenceFrame, int restoreWidth, int restoreHeight)
    {
        RunDirectStart357(output);
        NativeModalMoviePassTests.Run(output);
        NativeSoundPlayingQueryTests.Run(output);
        NativeBgmForcedStartTests.Run(output);
        NativePcmBgmOwnerTests.Run(output);
        NativeMusicIndexTests.Run(output);
        NativeSoundBufferPlaybackTests.Run(output);
        NativeSoundStreamRefillTests.Run(output);
        NativeSoundBankProtocolTests.Run(output);
        NativeSoundBankGateTests.Run(output);
        NativeResourceCursorTests.Run(output);
        NativeSoundBankLoadTests.Run(output);
        NativeOggInitializationTests.Run(output);
        NativeOggDecodeTests.Run(output);
        const int width = 17, height = 13, slot = 80;
        var bounds = new Sys4NativeSourceRectangle(2, 1, 15, 12);
        var checks = 0; var pixels = 0; var rendered = 0; var warmSamples = 0;
        void Check(bool value, string label)
        {
            checks++;
            if (!value) throw new InvalidOperationException("Canonical movie lifecycle: " + label);
        }
        var presenceChecks=0;void Presence(bool yes,string label){presenceChecks++;Check(yes,label);}
        var rng = vm.RandomState; var textureCount = vm.RenderState.Textures.Count;
        var revision = vm.RenderState.MoviePixelRevision;
        var times = new double[4096]; var timeAt = 0; long allocation = 0;
        foreach (var flags in new[] { 0, 2, 4, 6 })
        {
            var initial = new byte[width * height * 4];
            var sample = new byte[initial.Length]; var actual = new byte[initial.Length];
            var expected = new byte[initial.Length];
            for (var n = 0; n < initial.Length; n++)
            { initial[n] = unchecked((byte)(n * 13 + 7)); sample[n] = unchecked((byte)(n * 17 + 19)); }
            var keyId = (ulong)(9000 + flags);
            raster.PrepareMutableSource(keyId, width, height, initial);
            var token = raster.PreparedSource(keyId);
            var geometry = sources.CaptureForSetup(slot, width, height, bounds);
            geometry.InitializeCreated(width, height, 0); geometry.SetBounds(bounds);
            var payload = host.PrepareSourcePayload(keyId, token, width);
            host.BindSourcePayload(slot, payload, geometry); writer.BindForSetup(slot, geometry, payload);
            var owner = vm.BindPreparedCanonicalMovie(sources, slot, geometry, 13419);
            var key = new Sys4PreparedMovieFrames.Identity("CanonicalLifecycleFixture", new string('A', 64),
                13419, slot, owner.SourceEpoch, width, height);
            var picture = new Sys4PreparedNativeMoviePicture(vm, owner, sources, geometry, writer, key, width, height);
            var started = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
            var retired = 0; var submitted = 0;
            var lifecycle = new Sys4PreparedMovieLifecycle(vm.RenderState, owner, picture,
                () => started.Task, () => { retired++; return Task.CompletedTask; });
            var bank = new[] { lifecycle };
            var manager = new Sys4NativeMovieWaitManagerPass(vm.RenderState.MovieState);
            var freshPosition = false; var eof = false;
            bool Position(Sys4PreparedMovieLifecycle current)
            {
                if (!freshPosition) return false;
                if (eof) Check(current.ObserveNonloopPosition(1, 1), "fresh native EOF retires canonical owner");
                return true;
            }
            Action<Sys4PreparedMovieLifecycle> onSubmit = _ => submitted++;
            Func<Sys4PreparedMovieLifecycle, bool> position = Position;
            Check(lifecycle.Publish(key, sample) && lifecycle.Schedule(flags, 10), "canonical preroll and explicit numeric delayed schedule");
            //Native zero presence skips even a retained prepared fixture owner.
            //Only successful native load sets the gate, not constructor presence.
            vm.RenderState.MovieState.ClearNativePresenceForScan();
            Presence(manager.Advance(bank,99,true,onSubmit,position),"zero presence skips unscheduled manager bank");
            manager.QueryCachedFrameSignals(out var skippedPicture,out var skippedCopy);
            Presence(!skippedPicture&&!skippedCopy&&!manager.QueryCachedGraphicsWaitPending()&&picture.RendererState.NewPicture5B4==1,
                "skipped bank publishes zero aggregates without consuming renderer readiness");
            vm.RenderState.MovieState.MarkNativePresence();
            freshPosition = true;
            Check(manager.Advance(bank, 100, true, onSubmit, position), "delayed completed manager pass");
            manager.QueryCachedFrameSignals(out var newPicture, out var busy);
            Check(newPicture && !busy && manager.QueryCachedGraphicsWaitPending() == ((flags & 5) == 4) &&
                owner.NativeStart42C == 100 && owner.NativePendingStart424 && submitted == 0,
                "native ready before pending/interlock even before delayed Run");
            freshPosition = false;
            Check(!manager.Advance(bank, 110, true, onSubmit, position) && lifecycle.Starting,
                "submitted Run blocks whole manager publication");
            var rejected = false;
            try { manager.QueryCachedFrameSignals(out _, out _); }
            catch (InvalidOperationException) { rejected = true; }
            Check(rejected, "partial manager signals cannot reach frame gate");
            // A completed asynchronous Run and valid callback preserve captured
            // pass clock. The probe holds renderer interlock only for sampling.
            started.SetResult(0);
            Check(lifecycle.Publish(key, sample) && picture.RendererState.TryBeginCopy(), "callback before resumed pass and held renderer copy interlock");
            Check(!manager.Advance(bank, 999, false, onSubmit, position), "position continuation retains sampled ready/pending/copy");
            picture.RendererState.EndCopy(false);
            Check(lifecycle.Publish(key, sample), "later callback arrives after pass sampling");
            freshPosition = true;
            Check(manager.Advance(bank, 1000, false, onSubmit, position), "position completion preserves original pass");
            manager.QueryCachedFrameSignals(out newPicture, out busy);
            Check(newPicture && busy && submitted == 1 && lifecycle.IsPlaying && owner.NativeStart42C == 100 &&
                picture.RendererState.NewPicture5B4 == 1,
                "sampled busy remains despite release; later ready remains for next pass; no extra Run/clock");
            Check(manager.Advance(bank, 120, true, onSubmit, position), "next pass consumes later callback");
            manager.QueryCachedFrameSignals(out newPicture, out busy);
            Check(newPicture && !busy && !picture.ConsumeNewPicture(), "next pass ready/copy exact");
            record.SetDraw(slot, 0, 0, width, height, 0, 0, 0);
            var uploads = raster.SourcePreparationCount; var grids = host.PreparedPayloadCount;
            void Warm()
            {
                if (!lifecycle.Publish(key, sample) || !manager.Advance(bank, 120, true, onSubmit, position))
                    throw new InvalidOperationException("Warm canonical manager pass failed");
                manager.QueryCachedFrameSignals(out var ready, out var copying);
                if (!ready || copying || !render()) throw new InvalidOperationException("Warm canonical manager/render signals failed");
            }
            for (var n = 0; n < 100; n++) Warm();
            var allocated = GC.GetAllocatedBytesForCurrentThread();
            for (var n = 0; n < 1024; n++)
            {
                var start = Stopwatch.GetTimestamp(); Warm();
                times[timeAt++] = (Stopwatch.GetTimestamp() - start) * 1000.0 / Stopwatch.Frequency;
            }
            allocation += GC.GetAllocatedBytesForCurrentThread() - allocated; warmSamples += 1024;
            Check(allocation == 0 && raster.SourcePreparationCount == uploads && host.PreparedPayloadCount == grids,
                "whole warm publication/manager/render no allocation/source/grid preparation");
            Check(lifecycle.Publish(key, sample), "terminal callback precedes EOF manager sample");
            eof = true;
            Check(manager.Advance(bank, 121, true, onSubmit, position), "EOF completed manager pass");
            manager.QueryCachedFrameSignals(out newPicture, out busy);
            Check(newPicture && !busy && manager.QueryCachedGraphicsWaitPending() == ((flags & 5) == 4) &&
                !lifecycle.IsCurrent && retired == 1, "EOF preserves earlier sampled flags and retires once");
            Presence(vm.RenderState.MovieState.NativePresence9F6EC==1,"EOF pass retains presence sampled before retirement");
            lifecycle.Retire(flags).GetAwaiter().GetResult(); Check(retired == 1, "idempotent backend retirement");
            raster.ReadSource(keyId, token, actual);
            Buffer.BlockCopy(initial, 0, expected, 0, initial.Length);
            for (var y = bounds.Top; y < bounds.Bottom; y++)
                for (var x = bounds.Left; x < bounds.Right; x++)
                {
                    var at = (y * width + x) * 4;
                    for (var channel = 0; channel < 4; channel++)
                        expected[at + channel] = (flags & 3) == 2
                            ? channel == 3 ? (byte)255 : sample[at + channel] : (byte)0;
                }
            for (var at = 0; at < actual.Length; at += 4)
            { pixels++; Check(actual.AsSpan(at, 4).SequenceEqual(expected.AsSpan(at, 4)), "native retained-bounds EOF clear/retain including outside pixels"); }
            Check((flags & 3) == 2 || sources.TryReadCreatedFlag728(slot, out var created) && created == 1,
                "EOF47F960 publishes728 before bounded fill");
            var referenceKey = (ulong)(9100 + flags);
            raster.PrepareSource(referenceKey, width, height, width, expected);
            var referenceGeometry = sources.CaptureForSetup(81, width, height, bounds);
            var referencePayload = host.PrepareSourcePayload(referenceKey, raster.PreparedSource(referenceKey), width);
            host.BindSourcePayload(81, referencePayload, referenceGeometry);
            raster.Clear(2); Check(render(), "settled terminal canonical frame"); raster.Read(2, frame);
            record.SetDraw(81, 0, 0, width, height, 0, 0, 0);
            raster.Clear(2); Check(render(), "independent settled reference frame"); raster.Read(2, referenceFrame);
            Check(frame.AsSpan().SequenceEqual(referenceFrame), "complete EOF settled framebuffer equality"); rendered++;
            Check(manager.Advance(bank, 122, true, onSubmit, position), "next retired-bank pass");
            manager.QueryCachedFrameSignals(out newPicture, out busy);
            Check(!newPicture && !busy && !manager.QueryCachedGraphicsWaitPending(), "next pass clears retired-bank aggregate signals");
            Presence(vm.RenderState.MovieState.NativePresence9F6EC==0,"next empty scan clears presence once");
        }
        vm.RenderState.MovieState.EnsureOwner(999);vm.RenderState.MovieState.MarkNativePresence();
        var incompleteManager=new Sys4NativeMovieWaitManagerPass(vm.RenderState.MovieState);var rejectedBank=false;
        try{incompleteManager.Advance(Array.Empty<Sys4PreparedMovieLifecycle>(),0,false,_=>{},_=>true);}
        catch(InvalidOperationException){rejectedBank=true;}
        Presence(rejectedBank&&vm.RenderState.MovieState.NativePresence9F6EC==1&&!incompleteManager.Active,
            "unprepared retained owner rejects before native scan mutation");
        vm.RenderState.MovieState.Retire(999);vm.RenderState.MovieState.ClearNativePresenceForScan();
        Array.Sort(times);
        Check(times[4095] <= 16.67 && vm.RandomState == rng && vm.RenderState.Textures.Count == textureCount &&
            vm.RenderState.MoviePixelRevision == revision, "frame bound and unchanged RNG/legacy owners");
        record.SetDraw(64, 0, 0, restoreWidth, restoreHeight, 0, 0, 0);
        File.WriteAllText(Path.Combine(output, "native-movie-lifecycle-physical-tests.json"),
            "{\"status\":\"PASS\",\"cases\":4,\"checks\":" + checks + ",\"presenceChecks\":"+presenceChecks+",\"sourcePixels\":" + pixels +
            ",\"renderedComparisons\":" + rendered + ",\"samples\":" + warmSamples + ",\"allocationBytes\":" + allocation +
            ",\"activeUploadDelta\":0,\"activeGridDelta\":0,\"frameP95Ms\":" + times[3891].ToString("R", CultureInfo.InvariantCulture) +
            ",\"frameMaxMs\":" + times[4095].ToString("R", CultureInfo.InvariantCulture) +
            ",\"scope\":\"Canonical RGB24 lifecycle/async captured native manager ready-pending-copy-position order/EOF bounds retain-clear/full frames. Synthetic completed backend; real runtime factory/audio/save/native-video/gameplay separate.\"}");
    }
}
