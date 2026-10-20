using System.Text.Json;
using Kamidori.Runtime;

internal static class RuntimeFiles566Tests
{
    internal static Sys4CanonicalRuntimeFiles Run(string root,string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool yes,string name){checks++;if(!yes)throw new InvalidOperationException("RuntimeFiles566: "+name);}
        var package=Path.GetFullPath(Path.Combine(root,"Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32"));
        var files=Sys4CanonicalRuntimeFiles.Load(package);Check(files.DirectoryPath==Path.GetFullPath(package),"runtime package resolves supplied deployment directory");
        Check(files.MovieHelper==Path.Combine(package,"movie_graph_probe.exe"),"movie uses deployed package");
        Check(files.CodecWorker==Path.Combine(package,"kamidori_ogg_codec_worker489.exe"),"worker uses deployed package");
        Check(files.CodecDll==Path.Combine(package,"ogg_codec_candidate382.dll"),"codec uses deployed package");
        var host=new Sys4CanonicalBootstrapClient.Host();files.Configure(host);
        Check(host.MovieHelper==files.MovieHelper&&host.MovieHelperSha256==Sys4CanonicalRuntimeFiles.MovieSha256,"movie pin handed to bootstrap");
        Check(host.CodecWorker==files.CodecWorker&&host.CodecWorkerSha256==Sys4CanonicalRuntimeFiles.WorkerSha256,"worker pin handed to bootstrap");
        Check(host.CodecDll==files.CodecDll&&host.CodecDllSha256==Sys4CanonicalRuntimeFiles.CodecSha256,"codec pin handed to bootstrap");
        Check(host.DeviceInput==null&&host.SoundWindow==IntPtr.Zero&&!host.MainThreadPrecision.HasValue,"file package invents no window/input/FPU capabilities");
        var corrupt=Path.Combine(output,"tampered-package");Directory.CreateDirectory(corrupt);
        foreach(var name in new[]{"movie_graph_probe.exe","kamidori_ogg_codec_worker489.exe","ogg_codec_candidate382.dll","Microsoft-LICENSE.txt","Vorbis-COPYING.txt","Ogg-COPYING.txt"})File.Copy(Path.Combine(package,name),Path.Combine(corrupt,name));
        File.WriteAllBytes(Path.Combine(corrupt,"movie_graph_probe.exe"),new byte[]{1,2,3});
        var rejected=false;try{Sys4CanonicalRuntimeFiles.Load(corrupt);}catch(InvalidDataException){rejected=true;}
        Check(rejected,"tampered helper rejected before any execution");
        File.WriteAllBytes(Path.Combine(corrupt,"movie_graph_probe.exe"),File.ReadAllBytes(files.MovieHelper));
        File.WriteAllText(Path.Combine(corrupt,"Vorbis-COPYING.txt"),"fixture changed notice");
        rejected=false;try{Sys4CanonicalRuntimeFiles.Load(corrupt);}catch(InvalidDataException){rejected=true;}
        Check(rejected,"changed distribution notice rejected");
        File.WriteAllText(Path.Combine(output,"runtime-files566.json"),JsonSerializer.Serialize(new{status="PASS",checks,package,scope="Deployed owned/public package and notices pinned; bootstrap receives deployed paths without guessed input/window/FPU; tampered helper/notice reject. Tampered copies never executed; no native/gameplay acceptance."}));
        Console.WriteLine($"PASS {checks} runtime deployment checks");return files;
    }
}
