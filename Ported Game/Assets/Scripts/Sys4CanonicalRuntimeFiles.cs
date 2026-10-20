#nullable enable
using System;
using System.IO;
using System.Security.Cryptography;

namespace Kamidori.Runtime
{
// Owned helper builds547/489 and public BSD codec384. These are deployment
// identities, not native constants or a claim of complete codec/game parity.
// The host supplies its runtime directory; no Tools/reference/game-install path.
// Helper657 (video-only graphs, truthful absent-audio replies) is a separate
// package selected explicitly; the547 package and default Load stay unchanged.
internal sealed class Sys4CanonicalRuntimeFiles
{
    internal const string MovieSha256="1457c48ceac1caa09812a5f9d09c28991ecb4347ac1c8b3da36fed43a4a5c1cb";
    internal const string MovieVideo657Sha256="62e40b4682d72bbacdf2c45d09b5cc213592bdf8ba8ce0652123a06c474516dd";
    internal const string MovieVideo657Directory="CanonicalRuntime/Win32Movie657";
    internal const string WorkerSha256="e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b";
    internal const string CodecSha256="665e4826467e0fa9ef06c85325bda2969014aae62d17ad4b6f8900d2aec2cf97";
    internal string DirectoryPath {get;}
    internal string MovieHelper {get;}
    internal string MovieHelperSha256 {get;}
    internal string CodecWorker {get;}
    internal string CodecDll {get;}
    private Sys4CanonicalRuntimeFiles(string directory,string movieSha)
    {
        DirectoryPath=Path.GetFullPath(directory);MovieHelperSha256=movieSha;
        string File(string name,string sha)
        {
            var path=Path.Combine(DirectoryPath,name);
            using var stream=System.IO.File.OpenRead(path);using var hash=SHA256.Create();
            var actual=BitConverter.ToString(hash.ComputeHash(stream)).Replace("-","");
            if(!string.Equals(actual,sha,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Canonical runtime file identity differs: "+name);
            return path;
        }
        MovieHelper=File("movie_graph_probe.exe",movieSha);
        CodecWorker=File("kamidori_ogg_codec_worker489.exe",WorkerSha256);
        CodecDll=File("ogg_codec_candidate382.dll",CodecSha256);
        File("Microsoft-LICENSE.txt","3645a237b872306e4955bc2ce75783537bd7123bcb57332f8819e4cfbcf50b45");
        File("Vorbis-COPYING.txt","85ecc32fd3e0ba175d476a738be0c1806a3f9b46353b2244553f6d3644522633");
        File("Ogg-COPYING.txt","67f8c51f45535639ff1731cc52db377c2ab2f27f67850e080a40aa111305c93d");
    }
    internal static Sys4CanonicalRuntimeFiles Load(string directory)
    {
        if(string.IsNullOrWhiteSpace(directory))throw new ArgumentException("Explicit deployed runtime directory required.",nameof(directory));
        return new Sys4CanonicalRuntimeFiles(directory,MovieSha256);
    }
    internal static Sys4CanonicalRuntimeFiles LoadMovieVideo657(string directory)
    {
        if(string.IsNullOrWhiteSpace(directory))throw new ArgumentException("Explicit deployed runtime directory required.",nameof(directory));
        return new Sys4CanonicalRuntimeFiles(directory,MovieVideo657Sha256);
    }
    internal void Configure(Sys4CanonicalBootstrapClient.Host host)
    {
        if(host==null)throw new ArgumentNullException(nameof(host));
        host.MovieHelper=MovieHelper;host.MovieHelperSha256=MovieHelperSha256;
        host.CodecWorker=CodecWorker;host.CodecWorkerSha256=WorkerSha256;
        host.CodecDll=CodecDll;host.CodecDllSha256=CodecSha256;
    }
}
}
