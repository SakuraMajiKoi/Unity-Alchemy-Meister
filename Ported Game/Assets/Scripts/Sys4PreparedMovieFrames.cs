#nullable enable
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace Kamidori.Runtime
{
// Preparation foundation only. No native clock, audio, VM entry or Unity API.
// A caller accepts the result only for its exact source/surface generation.
public sealed class Sys4PreparedMovieFrames
{
    public sealed class Identity : IEquatable<Identity>
    {
        public string SourceIdentity { get; }
        public string PayloadSha256 { get; }
        public int ResourceId { get; }
        public int SurfaceId { get; }
        public long SurfaceGeneration { get; }
        public int Width { get; }
        public int Height { get; }
        public Identity(string sourceIdentity,string payloadSha256,int resourceId,int surfaceId,long surfaceGeneration,int width,int height)
        {
            if(string.IsNullOrWhiteSpace(sourceIdentity))throw new ArgumentException("Source identity required.");
            if(payloadSha256 == null || payloadSha256.Length != 64)throw new ArgumentException("SHA-256 identity required.");
            foreach(var ch in payloadSha256)if(!Uri.IsHexDigit(ch))throw new ArgumentException("Invalid SHA-256.");
            if(width <= 0 || height <= 0)throw new ArgumentOutOfRangeException(nameof(width));
            SourceIdentity=sourceIdentity;PayloadSha256=payloadSha256.ToUpperInvariant();ResourceId=resourceId;
            SurfaceId=surfaceId;SurfaceGeneration=surfaceGeneration;Width=width;Height=height;
        }
        public bool Equals(Identity? other) => other != null && SourceIdentity==other.SourceIdentity &&
            PayloadSha256==other.PayloadSha256 && ResourceId==other.ResourceId && SurfaceId==other.SurfaceId &&
            SurfaceGeneration==other.SurfaceGeneration && Width==other.Width && Height==other.Height;
        public override bool Equals(object? obj) => obj is Identity other && Equals(other);
        public override int GetHashCode() => SourceIdentity.GetHashCode() ^ PayloadSha256.GetHashCode() ^
            ResourceId ^ SurfaceId ^ SurfaceGeneration.GetHashCode() ^ Width ^ Height;
    }
    private readonly byte[][] _frames;
    private readonly long[] _timestamps;
    public Identity Key { get; }
    public Sys4MpegDecoder.Metadata DecoderMetadata { get; }
    public int FrameCount => _frames.Length;
    public int PixelByteCount => checked(Key.Width*Key.Height*4);
    private Sys4PreparedMovieFrames(Identity key,byte[][] frames,long[] timestamps,Sys4MpegDecoder.Metadata metadata)
    {Key=key;_frames=frames;_timestamps=timestamps;DecoderMetadata=metadata;}
    public bool Matches(Identity current) => Key.Equals(current);
    public long DecoderTimestampMilliseconds(int frame) => _timestamps[frame];
    public void CopyPixels(Identity current,int frame,byte[] destination)
    {
        if(!Matches(current))throw new InvalidOperationException("Prepared movie owner is stale.");
        if(destination == null || destination.Length != PixelByteCount)throw new ArgumentException("Canonical buffer differs.");
        Buffer.BlockCopy(_frames[frame],0,destination,0,destination.Length);
    }
    public static Task<Sys4PreparedMovieFrames> PrepareAsync(Identity key,byte[] source,CancellationToken cancellation,
        int maximumFrames,long maximumPixelBytes)
    {
        if(key == null || source == null)throw new ArgumentNullException();
        if(maximumFrames <= 0 || maximumPixelBytes <= 0)throw new ArgumentOutOfRangeException(nameof(maximumFrames));
        cancellation.ThrowIfCancellationRequested();
        // Immutable snapshot: caller mutation cannot alter a queued native reader.
        var snapshot=(byte[])source.Clone();
        return Task.Run(() =>
        {
            cancellation.ThrowIfCancellationRequested();
            using(var hash=SHA256.Create())
                if(BitConverter.ToString(hash.ComputeHash(snapshot)).Replace("-",string.Empty)!=key.PayloadSha256)
                    throw new InvalidOperationException("Prepared movie payload differs from source identity.");
            using var decoder=new Sys4MpegDecoder(snapshot);
            if(key.Width>decoder.Info.Width || key.Height>decoder.Info.Height)
                throw new InvalidOperationException("Prepared frame requires destination within decoded bounds.");
            var decoded=new byte[decoder.RgbaByteCount];
            var frames=new List<byte[]>();var timestamps=new List<long>();
            var pixelBytes=checked(key.Width*key.Height*4);
            while(decoder.TryDecodeVideo(decoded,out var pts))
            {
                cancellation.ThrowIfCancellationRequested();
                if(frames.Count>=maximumFrames || (long)(frames.Count+1)*pixelBytes>maximumPixelBytes)
                    throw new InvalidOperationException("Prepared movie exceeds explicit memory/frame budget.");
                if(timestamps.Count>0 && pts<timestamps[timestamps.Count-1])throw new InvalidOperationException("Decoder time moves backwards.");
                var pixels=new byte[pixelBytes];
                Sys4MovieSurfaceCopy.CopyRgb24(decoded,decoder.Info.Width,decoder.Info.Height,pixels,key.Width,key.Height,0,0,key.Width,key.Height);
                frames.Add(pixels);timestamps.Add(pts);
            }
            cancellation.ThrowIfCancellationRequested();
            if(frames.Count==0)throw new InvalidOperationException("Prepared movie has no frames.");
            return new Sys4PreparedMovieFrames(key,frames.ToArray(),timestamps.ToArray(),decoder.Info);
        },cancellation);
    }
}
}
