#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using Kamidori.Scripting;
using UnityEditor;
using UnityEngine;

namespace Kamidori.Editor
{
// Scoped Unity-host portability/lifetime proof. No scene,asset,audio device,
// physical input,clock adoption or production factory is exercised here.
internal static class NativeSoundOwnedChannelProbe
{
    private sealed class Decoder : ISys4NativeSoundOwnedDecoder
    {
        internal readonly List<int> Calls;
        internal int Destroyed;
        internal Decoder(List<int> calls) { Calls = calls; }
        public object Initialize(Sys4NativeResourceCursor resource) => new Sys4NativeOggPcmFormat(1,44100);
        public int DecodeNext() => 0;
        public int ReadLength() => 0;
        public byte[] ReadData() => Array.Empty<byte>();
        public void Rewind() { }
        public void Destroy() { Destroyed++; Calls.Add(26); }
    }
    private sealed class Device : ISys4NativeSoundChannelDevice
    {
        internal readonly List<int> Calls;
        internal bool Control = true;
        internal byte[] Ring = Array.Empty<byte>();
        private Func<int,int>? refill;
        internal Device(List<int> calls) { Calls = calls; }
        public bool ControlPresent => Control;
        public bool BufferPresent { get; private set; }
        public bool NotificationPresent { get; private set; }
        public int Prepare(object format,int size) { Ring = new byte[size]; BufferPresent = NotificationPresent = true; return 1; }
        public void BindRefill(Func<int,int> callback) => refill = callback;
        public int StopBuffer() { Calls.Add(13); return 0; }
        public int SetPositionZero() => 0;
        public void RewindDecoder() { }
        public int Refill(int notification,Sys4NativeSoundBufferPlayback state) => refill!(notification);
        public int PlayLoopingBuffer() => 0;
        public int RestoreBuffer() => throw new NotSupportedException();
        public void ReportFailure(int result) => throw new NotSupportedException();
        public int Lock(int offset,int count,out Sys4NativeSoundBufferLock regions) { regions = new Sys4NativeSoundBufferLock(Ring,offset,count,0); return 0; }
        public int Unlock(Sys4NativeSoundBufferLock regions) => 0;
        public int Restore() => throw new NotSupportedException();
        public void ReleaseBuffer() { Calls.Add(20); BufferPresent = false; }
        public void ReleaseNotification() { Calls.Add(21); NotificationPresent = false; }
    }
    [Serializable] private sealed class Result
    {
        public string status = "PASS_SCOPED_UNITY_OWNED_SOUND_CHANNEL";
        public int cases,checks;
        public string editorVersion = Application.unityVersion;
        public string scope = "Unity host pure channel setup/native destructor ownership only;synthetic EOF decoder/memory device,no rendered/physical audio/canonical factory/persistence/gameplay acceptance.";
    }
    public static void Run()
    {
        var args = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(args,"-ownedSoundArtifacts");
        if (index < 0 || index+1 >= args.Length) throw new ArgumentException("Owned artifact path required.");
        var result = new Result();
        void Check(bool value) { result.checks++; if (!value) throw new Exception("Owned Sound channel Unity contract mismatch."); }
        foreach (bool control in new[] { true,false })
        {
            var calls = new List<int>();var decoder = new Decoder(calls);var device = new Device(calls);var gate = new Sys4NativeSoundBankGate();
            var channel = new Sys4NativeSoundOwnedChannel(device,gate);
            Check(channel.Playing2460 == 0);channel.AdoptDecoder(decoder);
            Check(channel.PrepareBuffer(new Sys4NativeOggPcmFormat(1,44100)) == 1);
            Check(device.Ring.Length == 176400 && channel.Playback.Fresh245C == 1);
            int before = calls.Count;bool rejected = false;
            try { channel.PrepareBuffer(new Sys4NativeOggPcmFormat(1,44100)); } catch (NotSupportedException) { rejected = true; }
            Check(rejected && calls.Count == before && device.BufferPresent && device.NotificationPresent);
            Check(channel.Start(0) == 1 && channel.Playing2460 == 1);
            calls.Clear();device.Control = control;channel.Destroy();
            Check(string.Join(",",calls) == (control ? "13,20,21,26" : "26"));
            Check(decoder.Destroyed == 1 && device.BufferPresent == !control && device.NotificationPresent == !control);
            before = calls.Count;rejected = false;
            try { channel.Destroy(); } catch (ObjectDisposedException) { rejected = true; }
            Check(rejected && before == calls.Count);result.cases++;
        }
        Directory.CreateDirectory(args[index+1]);File.WriteAllText(Path.Combine(args[index+1],"unity-channel488.json"),JsonUtility.ToJson(result,true));
        Debug.Log("PASS owned Sound channel Unity host:"+result.checks+" checks");
    }
}
}
