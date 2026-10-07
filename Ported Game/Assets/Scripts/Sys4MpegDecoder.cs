#nullable enable
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace Kamidori.Runtime
{
// Byte-backed decoder only. Native movie ownership, clock, volume and rendering
// belong to their VM/host services. No decoder time is fabricated here.
public sealed class Sys4MpegDecoder : IDisposable
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Metadata
    {
        public int Width, Height;
        public long DecoderReportedStopTimeMilliseconds;
        public int FrameRateNumerator, FrameRateDenominator;
        public int HasAudio, AudioSampleRate, AudioChannels, AudioFrameSamples;
    }
    private sealed class MovieHandle : SafeHandleZeroOrMinusOneIsInvalid
    {
        public MovieHandle(IntPtr value) : base(true) { SetHandle(value); }
        protected override bool ReleaseHandle() { Sys4MpegDecoder.Close(handle); return true; }
    }
    private readonly MovieHandle _handle;
    public Metadata Info { get; }
    public int RgbaByteCount { get; }
    public Sys4MpegDecoder(byte[] bytes)
    {
        if (bytes == null) throw new ArgumentNullException(nameof(bytes));
        if (AbiVersion() != 3) throw new InvalidOperationException("Unsupported movie decoder ABI.");
        var error = new byte[1024];
        var status = Open(bytes,(UIntPtr)(uint)bytes.Length,out var handle,out var info,error,(UIntPtr)(uint)error.Length);
        _handle = new MovieHandle(handle);
        if (status != 0 || _handle.IsInvalid)
        {
            _handle.Dispose();
            var end = Array.IndexOf(error,(byte)0);
            throw new InvalidDataException("Movie decoder open failed: " + Encoding.UTF8.GetString(error,0,end < 0 ? error.Length : end));
        }
        try
        {
            if (info.Width <= 0 || info.Height <= 0) throw new InvalidDataException("Invalid movie dimensions.");
            RgbaByteCount = checked(info.Width * info.Height * 4);
            Info = info;
        }
        catch { _handle.Dispose(); throw; }
    }
    public bool TryDecodeVideo(byte[] rgba, out long presentationMilliseconds)
    {
        RequireOpen();
        if (rgba == null || rgba.Length != RgbaByteCount) throw new ArgumentException("RGBA buffer must match decoded dimensions.");
        var result = DecodeVideo(_handle,rgba,(UIntPtr)(uint)rgba.Length,out presentationMilliseconds);
        if (result == 0) return false;
        if (result != 1) throw Failure("video decode",result);
        return true;
    }
    public void Seek(long positionMilliseconds)
    {
        RequireOpen();
        if (positionMilliseconds < 0) throw new ArgumentOutOfRangeException(nameof(positionMilliseconds));
        var result = SeekNative(_handle,positionMilliseconds);
        if (result != 0) throw Failure("seek",result);
    }
    public bool TryDecodeAudio(float[] stereo, out int frameCount, out long presentationMilliseconds)
    {
        RequireOpen();
        if (stereo == null || stereo.Length == 0 || stereo.Length % 2 != 0) throw new ArgumentException("Audio buffer must hold interleaved stereo frames.");
        var result = DecodeAudio(_handle,stereo,(UIntPtr)(uint)(stereo.Length / 2),out frameCount,out presentationMilliseconds);
        if (result == 0) return false;
        if (result != 1) throw Failure("audio decode",result);
        return true;
    }
    private void RequireOpen() { if (_handle.IsClosed) throw new ObjectDisposedException(nameof(Sys4MpegDecoder)); }
    private Exception Failure(string action,int result) => new InvalidDataException($"Movie {action} failed ({result}): {Marshal.PtrToStringAnsi(LastError(_handle))}");
    public void Dispose() => _handle.Dispose();
    [DllImport("age_movie_ffmpeg",EntryPoint="age_movie_abi_version",CallingConvention=CallingConvention.Cdecl)] private static extern uint AbiVersion();
    [DllImport("age_movie_ffmpeg",EntryPoint="age_movie_open",CallingConvention=CallingConvention.Cdecl)] private static extern int Open([In]byte[] bytes,UIntPtr length,out IntPtr handle,out Metadata info,[Out]byte[] error,UIntPtr errorSize);
    [DllImport("age_movie_ffmpeg",EntryPoint="age_movie_decode_video",CallingConvention=CallingConvention.Cdecl)] private static extern int DecodeVideo(MovieHandle handle,[Out]byte[] rgba,UIntPtr length,out long pts);
    [DllImport("age_movie_ffmpeg",EntryPoint="age_movie_decode_audio",CallingConvention=CallingConvention.Cdecl)] private static extern int DecodeAudio(MovieHandle handle,[Out]float[] stereo,UIntPtr capacity,out int frames,out long pts);
    [DllImport("age_movie_ffmpeg",EntryPoint="age_movie_seek",CallingConvention=CallingConvention.Cdecl)] private static extern int SeekNative(MovieHandle handle,long position);
    [DllImport("age_movie_ffmpeg",EntryPoint="age_movie_last_error",CallingConvention=CallingConvention.Cdecl)] private static extern IntPtr LastError(MovieHandle handle);
    [DllImport("age_movie_ffmpeg",EntryPoint="age_movie_close",CallingConvention=CallingConvention.Cdecl)] private static extern void Close(IntPtr handle);
}
}
