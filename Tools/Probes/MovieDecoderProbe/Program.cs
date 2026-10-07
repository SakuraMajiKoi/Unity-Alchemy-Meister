using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Vfs;

if(args.Length==4&&args[3]=="--runtime-bridge") { await RuntimeMovieBridgeProof.Run(args[0],args[1],args[2]);return; }

if(args.Length==2&&args[1]=="--entry-proof") {
    Directory.CreateDirectory(args[0]);
    File.WriteAllText(Path.Combine(args[0],"movie-entry-coordinator.json"),JsonSerializer.Serialize(await MovieEntryCoordinatorProof.Run(),new JsonSerializerOptions{WriteIndented=true}));
    File.WriteAllText(Path.Combine(args[0],"movie-lifecycle.json"),JsonSerializer.Serialize(await MovieLifecycleProof.Run()));
    File.WriteAllText(Path.Combine(args[0],"movie-surface.json"),JsonSerializer.Serialize(MovieSurfaceProof.Run()));
    File.WriteAllText(Path.Combine(args[0],"movie-start-acknowledgment.json"),JsonSerializer.Serialize(await MovieStartAcknowledgmentProof.Run()));
    File.WriteAllText(Path.Combine(args[0],"result.txt"),"PASS: prepared entry order, duration, acknowledgment, retirement and existing lifecycle/owner/acknowledgment regressions.");
    Console.WriteLine("PASS: prepared entry order, duration, start acknowledgment and retirement.");return;
}

if(args.Length==5&&args[4]=="--bridge-entry") {
    Directory.CreateDirectory(args[3]);
    await NativeEntryCoordinatorProof.Run(Path.GetFullPath(args[0]),args[1],args[2],Path.GetFullPath(args[3]));
    return;
}
if(args.Length==5&&args[4]=="--bridge-readiness") {
    Directory.CreateDirectory(args[3]);
    await MovieReadinessTimingProof.Run(Path.GetFullPath(args[0]),args[1],args[2],Path.GetFullPath(args[3]));
    return;
}

if(args.Length==4&&args[3]=="--query-proof") {
    Directory.CreateDirectory(args[2]);
    File.WriteAllText(Path.Combine(args[2],"movie-queries.json"),JsonSerializer.Serialize(await MovieQueryProof.Run(args[0],args[1],args[2]),new JsonSerializerOptions{WriteIndented=true}));
    Console.WriteLine("PASS: native conversion oracle, fresh query ownership and numeric authored wait inventory.");return;
}

if(args.Length==3&&args[2]=="--audio-policy") {
    Directory.CreateDirectory(args[1]);
    File.WriteAllText(Path.Combine(args[1],"movie-audio.json"),JsonSerializer.Serialize(MovieAudioProof.Run(args[0]),new JsonSerializerOptions{WriteIndented=true}));
    File.WriteAllText(Path.Combine(args[1],"movie-surface.json"),JsonSerializer.Serialize(MovieSurfaceProof.Run()));
    File.WriteAllText(Path.Combine(args[1],"movie-lifecycle.json"),JsonSerializer.Serialize(await MovieLifecycleProof.Run()));
    File.WriteAllText(Path.Combine(args[1],"result.txt"),"PASS: movie audio selectors, independent arithmetic, owner guards, stopped backend volumes and muted numeric timing; 40 lifecycle + 28 owner/pixel regressions.");return;
}
if(args.Length==5&&(args[4]=="--bridge"||args[4]=="--bridge-controls"||args[4]=="--bridge-audio")) {
    Directory.CreateDirectory(args[3]);File.WriteAllText(Path.Combine(args[3],"movie-surface.json"),JsonSerializer.Serialize(MovieSurfaceProof.Run()));
    File.WriteAllText(Path.Combine(args[3],"movie-lifecycle.json"),JsonSerializer.Serialize(await MovieLifecycleProof.Run()));
    File.WriteAllText(Path.Combine(args[3],"movie-start-acknowledgment.json"),JsonSerializer.Serialize(await MovieStartAcknowledgmentProof.Run()));
    if(args[4]=="--bridge-audio") {
        File.WriteAllText(Path.Combine(args[3],"movie-audio-updates.json"),JsonSerializer.Serialize(MovieAudioUpdateProof.Run()));
        await NativeAudioControlBridgeProof.Run(Path.GetFullPath(args[0]),args[1],args[2],Path.GetFullPath(args[3]));
    }
    if(args[4]=="--bridge-controls")await NativeControlBridgeProof.Run(Path.GetFullPath(args[0]),args[1],args[2],Path.GetFullPath(args[3]));
    await NativeBridgeProof.Run(Path.GetFullPath(args[0]),args[1],args[2],Path.GetFullPath(args[3]));return;
}
if (args.Length != 4) throw new ArgumentException("MovieDecoderProbe <root> <entry-fixture> <native-directory> <output>");
var root = Path.GetFullPath(args[0]);
var output = Path.GetFullPath(args[3]);
if (!output.StartsWith(root + Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Output outside workspace.");
Directory.CreateDirectory(output);
File.WriteAllText(Path.Combine(output,"movie-surface.json"),JsonSerializer.Serialize(MovieSurfaceProof.Run()));
File.WriteAllText(Path.Combine(output,"surface-copy.json"),JsonSerializer.Serialize(SurfaceCopyProof.Run()));
NativeLibrary.SetDllImportResolver(typeof(Sys4MpegDecoder).Assembly, (name,assembly,path) =>
    name == "age_movie_ffmpeg" ? NativeLibrary.Load(Path.Combine(Path.GetFullPath(args[2]),"age_movie_ffmpeg.dll")) : IntPtr.Zero);
using var fixture = JsonDocument.Parse(File.ReadAllText(args[1]));
var entry = fixture.RootElement.GetProperty("movieEntry");
var resource = entry.GetProperty("resource").GetInt32();
var vfs = new LegacyGameVfs(Path.Combine(root,"Ported Game","Original Game"),Path.Combine(root,"Ported Game","Mods"),Path.Combine(root,"Ported Game","Remaster"));
var source = vfs.ResolveNumeric(resource);
var bytes = source.ReadAllBytes();
File.WriteAllText(Path.Combine(output,"directshow-metadata.json"),JsonSerializer.Serialize(DirectShowMetadataProbe.Read(source,output),new JsonSerializerOptions{WriteIndented=true}));
string Hash(byte[] data) => Convert.ToHexString(SHA256.HashData(data));
if (Hash(bytes) != entry.GetProperty("asset").GetProperty("sha256").GetString()) throw new InvalidDataException("Movie bytes differ from entry fixture.");
File.WriteAllText(Path.Combine(output,"raw-pes.json"),JsonSerializer.Serialize(PacketHeaderProof.Read(bytes),new JsonSerializerOptions{WriteIndented=true}));
var samples = new List<object>();
var croppedFrames = new List<object>();
var sequences = new List<(long Pts,string Hash)>();
Sys4MpegDecoder.Metadata metadata = default;
for (var repeat = 0; repeat < 3; repeat++)
{
    var watch = Stopwatch.StartNew();
    using var decoder = new Sys4MpegDecoder(bytes);
    metadata = decoder.Info;
    var openMs = watch.Elapsed.TotalMilliseconds;
    var rgba = new byte[decoder.RgbaByteCount];
    if (!decoder.TryDecodeVideo(rgba,out var pts)) throw new InvalidDataException("Movie has no first frame.");
    var readyMs = watch.Elapsed.TotalMilliseconds;
    var frames = new List<(long Pts,string Hash)> { (pts,Hash(rgba)) };
    if (repeat == 0)
    {
        var surface = entry.GetProperty("texture");
        var width = surface.GetProperty("Width").GetInt32();
        var height = surface.GetProperty("Height").GetInt32();
        var cropped = new byte[checked(width*height*4)];
        Sys4MovieSurfaceCopy.CopyRgb24(rgba,metadata.Width,metadata.Height,cropped,width,height,0,0,width,height);
        croppedFrames.Add(new {pts,width,height,sha256=Hash(cropped)});
    }
    while (decoder.TryDecodeVideo(rgba,out pts))
    {
        if (frames.Count >= 10000) throw new InvalidDataException("Movie probe frame bound exceeded.");
        if (pts < frames[^1].Pts) throw new InvalidDataException("Video timestamps move backward.");
        frames.Add((pts,Hash(rgba)));
    }
    if (repeat != 0 && !frames.SequenceEqual(sequences)) throw new InvalidDataException("Decoder sequence nondeterministic.");
    sequences = frames;
    if (frames.Select(frame=>frame.Hash).Distinct().Count() < 2) throw new InvalidDataException("Movie frames do not change.");
    decoder.Seek(0);
    if (!decoder.TryDecodeVideo(rgba,out pts) || pts != frames[0].Pts || Hash(rgba) != frames[0].Hash)
        throw new InvalidDataException("Movie seek-zero restart differs.");
    var badBufferRejected = false;
    try { decoder.TryDecodeVideo(new byte[1],out _); } catch(ArgumentException) { badBufferRejected = true; }
    if (!badBufferRejected) throw new InvalidDataException("Buffer dimensions not enforced.");
    samples.Add(new {repeat,openMs,firstFrameReadyMs=readyMs,frames=frames.Count,seekZero="PASS",badBuffer="PASS"});
}
// Decoder audio is hashed only: no AudioSource, device playback or audition.
using (var audio = new Sys4MpegDecoder(bytes))
{
    var buffer = new float[Math.Max(audio.Info.AudioFrameSamples,4096)*2];
    var audioFrames = 0;
    long lastPts = -1;
    var blocks = 0;
    while (audio.TryDecodeAudio(buffer,out var frames,out var pts))
    {
        if (++blocks > 10000 || pts < lastPts) throw new InvalidDataException("Audio timeline invalid.");
        lastPts = pts; audioFrames += frames;
    }
    File.WriteAllText(Path.Combine(output,"audio-summary.json"),JsonSerializer.Serialize(new {blocks,audioFrames,lastPts,audio.Info.AudioSampleRate,scope="no-playback"}));
}
File.WriteAllText(Path.Combine(output,"decoder.json"),JsonSerializer.Serialize(new {status="PASS",resource,source.LogicalId,sha256=Hash(bytes),metadata,samples,
    video=sequences.Select(frame=>new{pts=frame.Pts,sha256=frame.Hash}),scope="no-image-export:no-playback"},new JsonSerializerOptions{WriteIndented=true,IncludeFields=true}));
File.WriteAllText(Path.Combine(output,"canonical-copy.json"),JsonSerializer.Serialize(croppedFrames,new JsonSerializerOptions{WriteIndented=true}));
using(var first=JsonDocument.Parse(JsonSerializer.Serialize(croppedFrames))) {
    var oracle=first.RootElement[0];
    File.WriteAllText(Path.Combine(output,"prepared-frames.json"),JsonSerializer.Serialize(PreparedFramesProof.Run(bytes,resource,
        entry.GetProperty("surface").GetInt32(),oracle.GetProperty("width").GetInt32(),oracle.GetProperty("height").GetInt32(),
        oracle.GetProperty("sha256").GetString()!),new JsonSerializerOptions{WriteIndented=true}));
}
File.WriteAllText(Path.Combine(output,"result.txt"),"PASS\nfirst-changing-frames=deterministic\nseek-zero=PASS\naudio-timeline=PASS\n");
Console.WriteLine("PASS: first/changing frames, deterministic decode, seek zero, audio timeline; timings recorded.");
