using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;

internal static class PreparedNativeMovieCallbackTests
{
    private static string Hash(byte[] bytes)
    {
        using var hash = SHA256.Create();
        return BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-", "");
    }

    // Synchronous fixture owns all GPU/VM publication on the calling raster thread.
    // The pipe reader owns bytes only. Neither callback arrival nor diagnostic
    // comparisons are adopted as a new production clock or animation boundary.
    internal static void Run(string root, string output, IReadOnlyVfs vfs, Sys4Vm vm,
        Sys4NativeSurfaceGeometryRegistry sources, Sys4PreparedNativeSurfaceWriter writer,
        Sys4PreparedTargetRaster raster, Sys4PreparedRecordRasterHost host,
        Sys4NativeRecordMatrices record, Func<bool> render, byte[] frame,
        byte[] referenceFrame, int restoreWidth, int restoreHeight)
    {
        const int width = 304, height = 304, slot = 80, referenceSlot = 81;
        const string helperHash = "4D27ADB8E7997B882CB673FCB8E35455E50442C2DCFD63F4131EB8017DAEC9A3";
        var helper = Path.Combine(root, "Tools/Artifacts/CombatC3Animated/NativeMovieControls172/Native/x86/movie_graph_probe.exe");
        var entry = vfs.ResolveNumeric(13419);
        var source = entry.ReadAllBytes();
        var sourceHash = Hash(source);
        void Stage(string value) => File.AppendAllText(Path.Combine(output, "native-movie-callback-stages.log"), DateTime.UtcNow.ToString("O") + " " + value + Environment.NewLine);
        var checks = 0;
        void Check(bool yes, string label)
        {
            checks++;
            if (!yes) throw new InvalidOperationException("Canonical native movie callback: " + label);
        }
        Check(Hash(File.ReadAllBytes(helper)) == helperHash, "owned helper identity");
        Check(sourceHash == Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256, "effective VFS approved ordinary movie identity");
        var rng = vm.RandomState;
        var textures = vm.RenderState.Textures.Count;
        var revision = vm.RenderState.MoviePixelRevision;
        var sample = new byte[width * height * 4];
        var first = new byte[sample.Length];
        var expected = new byte[sample.Length];
        var actual = new byte[sample.Length];
        var initial = new byte[sample.Length];
        var sourcePixels = 0;
        var comparisons = 0;
        var changes = 0;
        var timings = new double[4096];
        long allocation = 0;
        var worstFrame = 0.0;
        var worstP95 = 0.0;
        var retainedHashes = "";
        for (var mode = 0; mode < 2; mode++)
        {
            var sourceKey = (ulong)(6000 + mode);
            raster.PrepareMutableSource(sourceKey, width, height, initial);
            var token = raster.PreparedSource(sourceKey);
            var bounds = new Sys4NativeSourceRectangle(0, 0, width, height);
            var geometry = sources.CaptureForSetup(slot, width, height, bounds);
            geometry.InitializeCreated(width, height, 0);
            var payload = host.PrepareSourcePayload(sourceKey, token, width);
            host.BindSourcePayload(slot, payload, geometry);
            writer.BindForSetup(slot, geometry, payload);
            var owner = vm.BindPreparedCanonicalMovie(sources, slot, geometry, 13419);
            var key = new Sys4PreparedMovieFrames.Identity(entry.LogicalId, sourceHash,
                13419, slot, owner.SourceEpoch, width, height);
            var picture = new Sys4PreparedNativeMoviePicture(vm, owner, sources, geometry,
                writer, key, width, height);
            var uploads = raster.SourcePreparationCount;
            var grids = host.PreparedPayloadCount;
            record.SetDraw(slot, 0, 0, width, height, 0, 0, 0);
            void Publish()
            {
                var version = token.ContentVersion;
                Check(picture.PublishRgb24(key, sample), "current native callback publishes");
                Check(picture.ConsumeNewPicture() && !picture.ConsumeNewPicture() && !picture.QueryCopyInterlocked(), "real callback renderer ready flag consumed once after unlock");
                Check(token.ContentVersion == version + 1 && raster.SourcePreparationCount == uploads &&
                    host.PreparedPayloadCount == grids, "one publication without active source/grid creation");
                raster.ReadSource(sourceKey, token, actual);
                // Independent byte oracle: native RGB24 ignores supplied alpha.
                for (var at = 0; at < sample.Length; at += 4)
                {
                    expected[at] = sample[at]; expected[at + 1] = sample[at + 1];
                    expected[at + 2] = sample[at + 2]; expected[at + 3] = 255;
                    sourcePixels++;
                    Check(actual.AsSpan(at, 4).SequenceEqual(expected.AsSpan(at, 4)), "entire real sample equals opaque native RGB24 source");
                }
                var refKey = (ulong)(7000 + comparisons);
                raster.PrepareSource(refKey, width, height, width, expected);
                var refToken = raster.PreparedSource(refKey);
                var refGeometry = sources.CaptureForSetup(referenceSlot, width, height, bounds);
                var refPayload = host.PrepareSourcePayload(refKey, refToken, width);
                host.BindSourcePayload(referenceSlot, refPayload, refGeometry);
                raster.Clear(2); Check(render(), "real callback canonical frame"); raster.Read(2, frame);
                record.SetDraw(referenceSlot, 0, 0, width, height, 0, 0, 0);
                raster.Clear(2); Check(render(), "independent reference canonical frame"); raster.Read(2, referenceFrame);
                Check(frame.AsSpan().SequenceEqual(referenceFrame), "complete native callback framebuffer equality");
                record.SetDraw(slot, 0, 0, width, height, 0, 0, 0);
                comparisons++;
                retainedHashes += (retainedHashes.Length == 0 ? "" : ",") + "\"" + Hash(actual) + "\"";
                uploads = raster.SourcePreparationCount; grids = host.PreparedPayloadCount;
            }
            Sys4NativeMovieBridgeProbe bridge = null;
            using var cancellation = new CancellationTokenSource(20000);
            T Bounded<T>(Task<T> task)
            {
                if (!task.Wait(10000)) throw new TimeoutException("Native callback control deadline");
                return task.GetAwaiter().GetResult();
            }
            try
            {
                Stage("prepare mode=" + mode);
                bridge = Bounded(Sys4NativeMovieBridgeProbe.PrepareObservedAsync(helper, key, source, cancellation.Token, mode != 0, 32));
                Stage("prepared mute query");
                var mute = Bounded(bridge.ControlAsync(key, 9));
                Check(mute.Hresult >= 0 && mute.AudioQueryHresult >= 0 && mute.AttenuationAfter == -10000, "verified muted before Run");
                var pass = bridge.PlaybackPass;
                Check(bridge.CopyPlaybackPass(key, pass, sample, true, out _, out _), "real native preroll available before Run");
                Buffer.BlockCopy(sample, 0, first, 0, first.Length);
                Publish();
                Stage("preroll published; Run");
                Check(Bounded(bridge.ControlAsync(key, 3)).Hresult >= 0, "default native clock Run succeeds");
                var watch = Stopwatch.StartNew();
                while (!bridge.CopyFirstRenderedPass(key, pass, sample))
                {
                    if (watch.ElapsedMilliseconds > 15000) throw new TimeoutException("Native first callback deadline");
                    Thread.Sleep(1);
                }
                Check(sample.AsSpan().SequenceEqual(first), "first rendered callback equals preroll");
                Publish();
                var lastHash = Hash(sample);
                var observed = 0;
                var sequence = -1L;
                var captureIndex = 1;
                while (observed < 3)
                {
                    if (bridge.CopyObservedRenderedPass(key, pass, captureIndex, sample, out var nextSequence, out _) && nextSequence > sequence)
                    {
                        sequence = nextSequence; captureIndex++;
                        var hash = Hash(sample);
                        if (hash != lastHash)
                        {
                            lastHash = hash; observed++; changes++;
                            Publish();
                        }
                    }
                    if (watch.ElapsedMilliseconds > 15000) throw new TimeoutException("Native changing callbacks deadline");
                    Thread.Sleep(1);
                }
                Stage("changing callbacks complete; Stop");
                Check(Bounded(bridge.ControlAsync(key, 4)).Hresult >= 0, "bounded native Stop");
                mute = Bounded(bridge.ControlAsync(key, 9));
                Check(mute.Hresult >= 0 && mute.AudioQueryHresult >= 0 && mute.AttenuationAfter == -10000, "still muted after changing callbacks");
                void Warm()
                {
                    if (!picture.PublishRgb24(key, sample) || !render())
                        throw new InvalidOperationException("Native callback warm publication failed");
                }
                for (var n = 0; n < 100; n++) Warm();
                var slowIndex=-1;var slowPublicationMs=0.0;var slowRenderMs=0.0;var slowTotalMs=0.0;
                var allocated = GC.GetAllocatedBytesForCurrentThread();
                for (var n = 0; n < timings.Length; n++)
                {
                    var began=Stopwatch.GetTimestamp();if(!picture.PublishRgb24(key,sample))throw new InvalidOperationException("Native callback warm publication failed");
                    var publicationDone=Stopwatch.GetTimestamp();if(!render())throw new InvalidOperationException("Native callback warm publication failed");var done=Stopwatch.GetTimestamp();
                    timings[n]=(done-began)*1000.0/Stopwatch.Frequency;
                    if(timings[n]>slowTotalMs){slowIndex=n;slowTotalMs=timings[n];slowPublicationMs=(publicationDone-began)*1000.0/Stopwatch.Frequency;slowRenderMs=(done-publicationDone)*1000.0/Stopwatch.Frequency;}
                }
                allocation += GC.GetAllocatedBytesForCurrentThread() - allocated;
                Array.Sort(timings);
                worstFrame = Math.Max(worstFrame, timings[4095]); worstP95 = Math.Max(worstP95, timings[3891]);
                if(allocation!=0||raster.SourcePreparationCount!=uploads||host.PreparedPayloadCount!=grids||timings[4095]>16.67)
                {
                    File.WriteAllText(Path.Combine(output,"native-movie-callback-warm-phases363.json"),"{\"status\":\"FAIL\",\"slowSample\":"+slowIndex+",\"publicationMs\":"+slowPublicationMs.ToString("R",CultureInfo.InvariantCulture)+",\"renderMs\":"+slowRenderMs.ToString("R",CultureInfo.InvariantCulture)+",\"totalMs\":"+slowTotalMs.ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Isolated unpaced warmed callback publication/render; strict16.67 unchanged, no gameplay or stall-cause conclusion.\"}");
                    File.WriteAllText(Path.Combine(output,"native-movie-callback-warm-failure.json"),"{\"status\":\"FAIL\",\"samples\":4096,\"allocationBytes\":"+allocation+",\"activeUploadDelta\":"+(raster.SourcePreparationCount-uploads)+",\"activeGridDelta\":"+(host.PreparedPayloadCount-grids)+",\"frameP95Ms\":"+timings[3891].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"frameMaxMs\":"+timings[4095].ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",\"overBudgetSamples\":"+Array.FindAll(timings,t=>t>16.67).Length+"}");
                }
                Check(allocation == 0 && raster.SourcePreparationCount == uploads &&
                    host.PreparedPayloadCount == grids && timings[4095] <= 16.67, "real callback warmed publication/render has no allocation/preparation/stall");
            }
            catch (Exception error)
            {
                Stage("failure: " + error);
                throw;
            }
            finally
            {
                if (bridge != null)
                {
                    Stage("retire mode=" + mode);
                    var retirement = bridge.RetireAsync();
                    if (!retirement.Wait(10000)) throw new TimeoutException("Native callback retirement deadline");
                    retirement.GetAwaiter().GetResult();
                }
                vm.RenderState.MovieState.Retire(slot);
            }
            var beforeReject = token.ContentVersion;
            Check(!picture.IsCurrent && !picture.PublishRgb24(key, sample) && token.ContentVersion == beforeReject,
                "retired canonical owner rejects late callback without mutation");
        }
        Check(vm.RandomState == rng && vm.RenderState.Textures.Count == textures &&
            vm.RenderState.MoviePixelRevision == revision, "native callback publication preserves RNG and legacy state");
        record.SetDraw(64, 0, 0, restoreWidth, restoreHeight, 0, 0, 0);
        File.WriteAllText(Path.Combine(output, "native-movie-callback-physical-tests.json"),
            "{\"status\":\"PASS\",\"modes\":2,\"checks\":" + checks + ",\"sourcePixels\":" + sourcePixels +
            ",\"renderedComparisons\":" + comparisons + ",\"changingFrames\":" + changes +
            ",\"samples\":8192,\"allocationBytes\":" + allocation + ",\"activeUploadDelta\":0,\"activeGridDelta\":0," +
            "\"frameP95Ms\":" + worstP95.ToString("R", CultureInfo.InvariantCulture) + ",\"frameMaxMs\":" + worstFrame.ToString("R", CultureInfo.InvariantCulture) +
            ",\"helperSha256\":\"" + helperHash + "\",\"sourceSha256\":\"" + sourceHash + "\",\"sourceHashes\":[" + retainedHashes +
            "],\"scope\":\"Owned native controls/runtime default-clock muted preroll, first and ordered captured changing callbacks through canonical RGB24 private source/full frames. Production ready5B4/lifecycle/cadence/manager/audio/save/factory/native-video/full gameplay separate.\"}");
    }
}
