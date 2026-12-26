#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace Kamidori.Scripting
{
// Raw DirectSound COM vtable access. Descriptor sizes follow the host ABI
// (scoped367: x64 is not a byte match for native32 structures).
internal static class Sys4DirectSoundCom
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct BufferDescription { internal uint Size, Flags, BufferBytes, Reserved; internal IntPtr Format; internal Guid Algorithm; }
    [StructLayout(LayoutKind.Sequential, Pack = 2)]
    internal struct WaveFormat { internal ushort Tag, Channels; internal uint Rate, AverageBytes; internal ushort BlockAlign, Bits, ExtraSize; }
    [StructLayout(LayoutKind.Sequential)]
    internal struct PositionNotify { internal uint Offset; internal IntPtr Event; }

    [UnmanagedFunctionPointer(CallingConvention.StdCall)] internal delegate int CreateDevice(IntPtr guid, out IntPtr device, IntPtr outer);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] internal delegate int Query(IntPtr self, ref Guid iid, out IntPtr result);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] internal delegate uint Release(IntPtr self);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] internal delegate int CreateBuffer(IntPtr self, ref BufferDescription description, out IntPtr buffer, IntPtr outer);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] internal delegate int Cooperative(IntPtr self, IntPtr window, uint level);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] internal delegate int Cursor(IntPtr self, out uint play, out uint write);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] internal delegate int Status(IntPtr self, out uint status);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] internal delegate int Lock(IntPtr self, uint offset, uint bytes, out IntPtr first, out uint firstBytes, out IntPtr second, out uint secondBytes, uint flags);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] internal delegate int Play(IntPtr self, uint reserved, uint priority, uint flags);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] internal delegate int Position(IntPtr self, uint position);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] internal delegate int Format(IntPtr self, IntPtr format);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] internal delegate int Unary(IntPtr self);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] internal delegate int Volume(IntPtr self, int volume);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] internal delegate int ReadVolume(IntPtr self, out int volume);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] internal delegate int Unlock(IntPtr self, IntPtr first, uint firstBytes, IntPtr second, uint secondBytes);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] internal delegate int Notify(IntPtr self, uint count, [In] PositionNotify[] positions);

    // IDirectSound/IDirectSoundBuffer/IDirectSoundNotify slot indices (native byte offset / 4).
    internal const int SlotQuery = 0, SlotRelease = 2, SlotCreateBuffer = 3, SlotCooperative = 6;
    internal const int SlotReadVolume = 6, SlotVolume = 15;
    internal const int SlotCursor = 4, SlotStatus = 9, SlotLock = 11, SlotPlay = 12, SlotPosition = 13, SlotFormat = 14, SlotStop = 18, SlotUnlock = 19, SlotRestore = 20;
    internal const int SlotNotifyPositions = 3;
    // IID_IDirectSoundNotify; native pins the same16 bytes at0059DF70.
    internal static Guid NotifyIid = new Guid("b0210783-89cd-11d0-af08-00a0c925cd16");

    internal static T Slot<T>(IntPtr self, int index) where T : Delegate
    {
        if (self == IntPtr.Zero) throw new NotSupportedException("Native Sound COM owner is absent.");
        return Marshal.GetDelegateForFunctionPointer<T>(Marshal.ReadIntPtr(Marshal.ReadIntPtr(self), index * IntPtr.Size));
    }
    // Host setup warm-up (535): generates the interop stub of every COM slot delegate type once, over a valid function pointer of a live owner, without invoking any.
    // The first call per delegate type otherwise generates its stub inside the first Sound load of a VM pass. No COM method runs, so no device state changes.
    internal static int WarmInteropStubs(IntPtr owner)
    {
        if (owner == IntPtr.Zero) throw new NotSupportedException("Native Sound COM owner is absent.");
        var function = Marshal.ReadIntPtr(Marshal.ReadIntPtr(owner), 0); var count = 0;
        foreach (var type in typeof(Sys4DirectSoundCom).GetNestedTypes(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic))
            if (typeof(Delegate).IsAssignableFrom(type) && !type.ContainsGenericParameters) { Marshal.GetDelegateForFunctionPointer(function, type); count++; }
        return count;
    }
    internal static void ReleaseOwned(ref IntPtr owner)
    {
        if (owner == IntPtr.Zero) return;
        var value = owner; owner = IntPtr.Zero;
        Slot<Release>(value, SlotRelease)(value);
    }
    // Native passes the decoder's format pointer: raw fmt bytes for WavePCM. PCM
    // DirectSound ignores cbSize; the zero tail stands in for unspecified heap bytes.
    internal static byte[] Bytes(object format)
    {
        if (format is Sys4NativeRawWaveFormat wave)
        {
            var bytes = new byte[Math.Max(wave.Bytes.Length, 18)];
            Buffer.BlockCopy(wave.Bytes, 0, bytes, 0, wave.Bytes.Length);
            return bytes;
        }
        if (format is Sys4NativeOggPcmFormat ogg)
        {
            var value = From(ogg); var bytes = new byte[Marshal.SizeOf(typeof(WaveFormat))];
            var pinned = GCHandle.Alloc(bytes, GCHandleType.Pinned);
            try { Marshal.StructureToPtr(value, pinned.AddrOfPinnedObject(), false); } finally { pinned.Free(); }
            return bytes;
        }
        throw new NotSupportedException("Sound format provenance is not implemented.");
    }
    internal static WaveFormat From(Sys4NativeOggPcmFormat format) => new WaveFormat
    {
        Tag = format.Tag, Channels = format.Channels, Rate = format.Rate, AverageBytes = format.AverageBytesPerSecond,
        BlockAlign = format.BlockAlignment, Bits = format.Bits, ExtraSize = format.ExtraSize
    };

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] internal static extern IntPtr LoadLibraryExW(string name, IntPtr file, uint flags);
    [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true, BestFitMapping = false)] internal static extern IntPtr GetProcAddress(IntPtr module, string name);
    [DllImport("kernel32.dll", SetLastError = true)] internal static extern bool FreeLibrary(IntPtr module);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] internal static extern IntPtr CreateEventW(IntPtr attributes, bool manualReset, bool initialState, string? name);
    [DllImport("kernel32.dll", SetLastError = true)] internal static extern bool SetEvent(IntPtr handle);
    [DllImport("kernel32.dll", SetLastError = true)] internal static extern bool CloseHandle(IntPtr handle);
    [DllImport("kernel32.dll", SetLastError = true)] internal static extern uint WaitForMultipleObjects(uint count, IntPtr[] handles, bool waitAll, uint milliseconds);
}

// Physical Sound bank owner: 0048A710 library load, 0048A7B0 device/cooperative/
// primary/silence/53-event/worker bootstrap and 0048A570 event worker. Channel
// gate/counter/refill semantics stay in Sys4NativeSoundBankProtocol.
internal sealed class Sys4NativeDirectSoundBank : IDisposable
{
    internal const int EventCount = 53, RetireEvent = 52;
    private const uint SilenceBytes = 0x15888; // 0048A7B0 literal: 88200 bytes, one second mono44100/16.
    private readonly Sys4NativeSoundBankProtocol protocol;
    private readonly Action<string> diagnostic;
    private readonly IntPtr[] events = new IntPtr[EventCount];
    private IntPtr module, create, device, primary, silence;
    private Thread? worker;
    private int liveChannels;
    private readonly Sys4NativeDirectSoundChannel?[] devices = new Sys4NativeDirectSoundChannel?[Sys4NativeSoundBankProtocol.ChannelCount];
    // Live main-thread x87 precision at 0048ACD0; supplied by the canonical owner, never defaulted.
    internal Sys4NativePcmPrecision? MainThreadPrecision { get; set; }
    // Diagnostic automation profile only: every secondary is held at DSBVOLUME_MIN;
    // native attenuation requests are recorded per channel, never altered.
    internal bool DiagnosticMute { get; set; }
    internal Action<int, int>? ObserveAttenuation;
    private bool retired;
    internal int Field420 { get; private set; } // 0048A7B0 stores its fourth argument; meaning unassessed.
    internal Exception? WorkerFailure { get; private set; }
    // Diagnostic observation only: wait result before dispatch and after it returns.
    internal Action<uint, bool>? ObserveDispatch;
    internal IntPtr Device408 => device;
    internal IntPtr Primary40C => primary;
    internal IntPtr Silence410 => silence;
    internal bool WorkerAlive => worker != null && worker.IsAlive;
    internal bool IsWorkerThread => worker != null && Thread.CurrentThread == worker;
    internal ThreadPriority? WorkerPriority => worker?.Priority;
    internal int CreatedEvents { get { int n = 0; foreach (var e in events) if (e != IntPtr.Zero) n++; return n; } }

    internal Sys4NativeDirectSoundBank(Sys4NativeSoundBankProtocol protocol, Action<string> diagnostic)
    {
        this.protocol = protocol ?? throw new ArgumentNullException(nameof(protocol));
        this.diagnostic = diagnostic ?? throw new ArgumentNullException(nameof(diagnostic));
    }

    //0048A710. Safety divergence: System32-only search instead of the native
    // default DLL search order, so no planted DSOUND.DLL can load.
    internal int LoadLibrary()
    {
        RequireLive();
        if (protocol.Disabled538 != 0) return 1;
        module = Sys4DirectSoundCom.LoadLibraryExW("DSOUND.DLL", IntPtr.Zero, 0x800);
        if (module == IntPtr.Zero) { diagnostic("Sound:LoadLibrary:" + Marshal.GetLastWin32Error()); return 0; }
        create = Sys4DirectSoundCom.GetProcAddress(module, "DirectSoundCreate");
        if (create == IntPtr.Zero) { diagnostic("Sound:GetProcAddress:" + Marshal.GetLastWin32Error()); return 0; }
        return 1;
    }

    //0048A7B0(window, mode, field420).
    internal int Bootstrap(IntPtr window, int mode, int field420)
    {
        RequireLive();
        if (protocol.Disabled538 != 0) return 1;
        if (create == IntPtr.Zero) { diagnostic("Sound:DirectSoundCreate absent"); return 0; }
        int result = Marshal.GetDelegateForFunctionPointer<Sys4DirectSoundCom.CreateDevice>(create)(IntPtr.Zero, out device, IntPtr.Zero);
        protocol.Control408Present = device != IntPtr.Zero;
        if (result != 0) { diagnostic("Sound:DirectSoundCreate:" + result.ToString("X8")); return 0; }
        Field420 = field420;
        uint level = mode == 0 ? 3u : mode == 1 ? 2u : 1u;
        result = Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Cooperative>(device, Sys4DirectSoundCom.SlotCooperative)(device, window, level);
        if (result != 0) { diagnostic("Sound:SetCooperativeLevel:" + result.ToString("X8")); return 0; }
        var description = new Sys4DirectSoundCom.BufferDescription { Size = (uint)Marshal.SizeOf(typeof(Sys4DirectSoundCom.BufferDescription)), Flags = 0x81 };
        var createBuffer = Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.CreateBuffer>(device, Sys4DirectSoundCom.SlotCreateBuffer);
        result = createBuffer(device, ref description, out primary, IntPtr.Zero);
        if (result != 0) { diagnostic("Sound:CreatePrimary:" + result.ToString("X8")); return 0; }
        Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Play>(primary, Sys4DirectSoundCom.SlotPlay)(primary, 0, 0, 1); // Result ignored.
        var format = new Sys4DirectSoundCom.WaveFormat { Tag = 1, Channels = 1, Rate = 0xac44, AverageBytes = SilenceBytes, BlockAlign = 2, Bits = 16 };
        var pinned = GCHandle.Alloc(format, GCHandleType.Pinned);
        try
        {
            description = new Sys4DirectSoundCom.BufferDescription { Size = description.Size, Flags = 0x18188, BufferBytes = SilenceBytes, Format = pinned.AddrOfPinnedObject() };
            result = createBuffer(device, ref description, out silence, IntPtr.Zero);
        }
        finally { pinned.Free(); }
        if (result != 0) { diagnostic("Sound:CreateSilence:" + result.ToString("X8")); return 0; }
        // Native ignores Lock and writes88200 zero bytes through the first pointer.
        if (Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Lock>(silence, Sys4DirectSoundCom.SlotLock)(silence, 0, SilenceBytes, out var first, out var firstBytes, out var second, out var secondBytes, 0) != 0
            || first == IntPtr.Zero || firstBytes != SilenceBytes)
            throw new NotSupportedException("Native silence fill through an uncaptured lock region.");
        Marshal.Copy(new byte[SilenceBytes], 0, first, (int)SilenceBytes);
        Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Unlock>(silence, Sys4DirectSoundCom.SlotUnlock)(silence, first, firstBytes, second, secondBytes);
        Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Play>(silence, Sys4DirectSoundCom.SlotPlay)(silence, 0, 0, 1);
        for (int i = 0; i < EventCount; i++)
        {
            events[i] = Sys4DirectSoundCom.CreateEventW(IntPtr.Zero, false, false, null);
            if (events[i] == IntPtr.Zero) throw new NotSupportedException("Native Sound event creation failure is uncaptured.");
        }
        // Native: suspended CreateThread, ResumeThread, then THREAD_PRIORITY_HIGHEST.
        worker = new Thread(Worker) { IsBackground = true, Name = "Sys4 Sound worker 0048A570" };
        worker.Start();
        worker.Priority = ThreadPriority.Highest;
        return 1;
    }

    //0048A570.
    private void Worker()
    {
        try
        {
            for (;;)
            {
                uint result = Sys4DirectSoundCom.WaitForMultipleObjects(EventCount, events, false, 0xffffffff);
                ObserveDispatch?.Invoke(result, false);
                bool next = protocol.DispatchNotification(result);
                ObserveDispatch?.Invoke(result, true);
                if (!next) return;
            }
        }
        catch (Exception e) { WorkerFailure = e; } // Fail closed; native exceptional behavior is not claimed.
    }

    //0048AF80 primary SetFormat on +40C, first decoder format only.
    internal int SetPrimaryFormat(object format)
    {
        RequireLive();
        var pinned = GCHandle.Alloc(Sys4DirectSoundCom.Bytes(format), GCHandleType.Pinned);
        try { return Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Format>(primary, Sys4DirectSoundCom.SlotFormat)(primary, pinned.AddrOfPinnedObject()); }
        finally { pinned.Free(); }
    }

    // 0048AF80 passes &events[4*channel] into 0048B400.
    internal Sys4NativeDirectSoundChannel CreateChannelDevice(int channel)
    {
        RequireLive();
        if ((uint)channel >= Sys4NativeSoundBankProtocol.ChannelCount) throw new NotSupportedException("Uncaptured Sound channel.");
        var handles = new IntPtr[4];
        Array.Copy(events, channel * 4, handles, 0, 4);
        Interlocked.Increment(ref liveChannels);
        return devices[channel] = new Sys4NativeDirectSoundChannel(this, channel, handles, diagnostic);
    }
    internal Sys4NativeDirectSoundChannel? ReadDevice(int channel) => devices[channel];
    internal void ChannelRetired(int channel, Sys4NativeDirectSoundChannel device)
    {
        if (devices[channel] == device) devices[channel] = null;
        Interlocked.Decrement(ref liveChannels);
    }

    //0048ACD0 then buffer0048BA50 SetVolume. Known callers pass channels0..12;
    // other indices read uncaptured Sound fields and reject.
    internal int ApplyVolume(int channel, int volume)
    {
        RequireLive();
        if (protocol.Disabled538 != 0) return 1;
        if ((uint)channel >= Sys4NativeSoundBankProtocol.ChannelCount) throw new NotSupportedException("Native Sound gain index reads uncaptured fields.");
        if (protocol.ReadGainBypass(channel) != 0) return 1;
        if (device == IntPtr.Zero || protocol.ReadKnownChannel(channel) == null) return 0;
        var owner = devices[channel] ?? throw new NotSupportedException("Sound channel has no physical device owner.");
        if (!owner.BufferPresent) throw new NotSupportedException("Native Sound gain dereferences an absent buffer.");
        var context = MainThreadPrecision ?? throw new NotSupportedException("Live main-thread x87 precision is unknown.");
        if (!Sys4NativeSoundGain.TryAttenuation(protocol.Master530, volume, context, out var attenuation))
            throw new NotSupportedException("Native Sound attenuation outside the proven domain.");
        int result = owner.SetVolume(attenuation);
        if (result != 0) { diagnostic("Sound:" + channel + ":SetVolume:" + result.ToString("X8")); return 0; }
        return 1;
    }

    // A private restore candidate stays physically muted until the previous
    // owner has retired. Then restore only successful, known buffer gains;
    // native failed writes leave the previous physical gain in place.
    internal IReadOnlyList<(int Channel, int Attenuation)> ReleaseDiagnosticMute969(bool verifyReadback)
    {
        RequireLive();
        if (!DiagnosticMute) throw new InvalidOperationException("Sound candidate is not diagnostic-muted.");
        var restored = new List<(int Channel, int Attenuation)>();
        var changed = new List<Sys4NativeDirectSoundChannel>();
        DiagnosticMute = false;
        try
        {
            if (protocol.Disabled538 == 0)
            {
                for (var channel = 0; channel < Sys4NativeSoundBankProtocol.ChannelCount; channel++)
                {
                    if (protocol.ReadGainBypass(channel) != 0 || protocol.ReadKnownChannel(channel) == null) continue;
                    var owner = devices[channel];
                    if (owner == null || !owner.BufferPresent || owner.LastSuccessfulAttenuation969 is not int attenuation) continue;
                    changed.Add(owner);
                    var result = owner.ApplyPhysicalAttenuation969(attenuation);
                    if (result != 0) throw new InvalidOperationException("Sound gain restore failed for channel " + channel + ": " + result.ToString("X8"));
                    if (verifyReadback)
                    {
                        result = owner.DiagnosticVolume(out var actual);
                        if (result != 0 || actual != attenuation)
                            throw new InvalidOperationException("Sound gain readback mismatch for channel " + channel + ": expected " + attenuation + ", actual " + actual + ", result " + result.ToString("X8"));
                    }
                    restored.Add((channel, attenuation));
                }
            }
            return restored;
        }
        catch (Exception releaseFailure)
        {
            DiagnosticMute = true;
            var rollbackFailures = new List<Exception>();
            foreach (var owner in changed)
            {
                Exception? volumeFailure = null;
                try
                {
                    var result = owner.ApplyPhysicalAttenuation969(-10000);
                    if (result != 0)
                        volumeFailure=new InvalidOperationException("Sound mute rollback failed for channel " + owner.ChannelId969 + ": " + result.ToString("X8"));
                }
                catch (Exception rollbackFailure) { volumeFailure=rollbackFailure; }
                if(volumeFailure==null)continue;
                rollbackFailures.Add(volumeFailure);
                try
                {
                    var stopped=owner.StopBuffer();
                    if(stopped==0)continue;
                    rollbackFailures.Add(new InvalidOperationException("Sound stop after mute rollback failure failed for channel " + owner.ChannelId969 + ": " + stopped.ToString("X8")));
                }
                catch(Exception stopFailure){rollbackFailures.Add(stopFailure);}
                try
                {
                    var unloaded=protocol.Unload(owner.ChannelId969);
                    if(unloaded!=1)rollbackFailures.Add(new InvalidOperationException("Sound unload after mute rollback failure failed for channel " + owner.ChannelId969 + "."));
                }
                catch(Exception unloadFailure){rollbackFailures.Add(unloadFailure);}
            }
            if (rollbackFailures.Count != 0)
            {
                rollbackFailures.Insert(0, releaseFailure);
                throw new AggregateException("Sound gain release and mute rollback failed.", rollbackFailures);
            }
            throw;
        }
    }

    private void RequireLive() { if (retired) throw new ObjectDisposedException(nameof(Sys4NativeDirectSoundBank)); }

    // Owned retirement order (native bank destructor not recovered): event52
    // retires the worker before any COM/event/module release.
    public void Dispose()
    {
        if (retired) return;
        // Devices whose native setup never created a buffer/notification own no COM state.
        foreach (var owner in devices) owner?.RetireUnprepared();
        if (Volatile.Read(ref liveChannels) != 0) throw new InvalidOperationException("Unload Sound channels before bank retirement.");
        if (worker != null)
        {
            Sys4DirectSoundCom.SetEvent(events[RetireEvent]);
            if (!worker.Join(30000)) throw new InvalidOperationException("Sound worker retirement not proven.");
        }
        Sys4DirectSoundCom.ReleaseOwned(ref silence);
        Sys4DirectSoundCom.ReleaseOwned(ref primary);
        Sys4DirectSoundCom.ReleaseOwned(ref device);
        protocol.Control408Present = false;
        for (int i = 0; i < EventCount; i++) if (events[i] != IntPtr.Zero) { Sys4DirectSoundCom.CloseHandle(events[i]); events[i] = IntPtr.Zero; }
        if (module != IntPtr.Zero) { Sys4DirectSoundCom.FreeLibrary(module); module = IntPtr.Zero; create = IntPtr.Zero; }
        retired = true;
    }
}

// Physical channel device for 0048BB00 setup, 0048B500/BD20/B5D0 buffer calls and
// 0048BAB0 release. Lock regions are read back into managed staging and written
// back on Unlock, so bytes refill does not write keep their physical contents.
internal sealed class Sys4NativeDirectSoundChannel : ISys4NativeSoundChannelDevice
{
    // Diagnostic accounting (Stopwatch ticks in Prepare and in Lock+Unlock across channels); measurement only (535).
    internal static long PrepareTicks, LockTicks;
    private readonly Sys4NativeDirectSoundBank bank;
    private readonly int channel;
    private readonly IntPtr[] handles;
    private readonly Action<string> diagnostic;
    private IntPtr buffer, notify;
    private Func<int, int>? refill;
    private byte[] staging = new byte[0], second = new byte[0];
    private IntPtr lockedFirst, lockedSecond;
    private uint lockedFirstBytes, lockedSecondBytes;
    private int lockedOffset = -1;
    private bool retired;
    private int? lastSuccessfulAttenuation969;
    // Factory-wired decoder for 0048BD20 rewind (native buffer+decoder pointer).
    internal ISys4NativeSoundStreamDecoder? Decoder { get; set; }
    internal Sys4NativeDirectSoundChannel(Sys4NativeDirectSoundBank bank, int channel, IntPtr[] handles, Action<string> diagnostic)
    { this.bank = bank; this.channel = channel; this.handles = handles; this.diagnostic = diagnostic; }

    public bool ControlPresent => bank.Device408 != IntPtr.Zero;
    public bool BufferPresent => buffer != IntPtr.Zero;
    public bool NotificationPresent => notify != IntPtr.Zero;
    internal int RingBytes => staging.Length;
    internal int ChannelId969 => channel;
    internal int? LastSuccessfulAttenuation969 => lastSuccessfulAttenuation969;

    public int Prepare(object format, int bufferBytes)
    {
        var began = System.Diagnostics.Stopwatch.GetTimestamp();
        try { return PrepareCore(format, bufferBytes); }
        finally { System.Threading.Interlocked.Add(ref PrepareTicks, System.Diagnostics.Stopwatch.GetTimestamp() - began); }
    }
    private int PrepareCore(object format, int bufferBytes)
    {
        RequireLive();
        if (bufferBytes <= 0) throw new NotSupportedException("Uncaptured Sound ring size.");
        var device = bank.Device408;
        var pinned = GCHandle.Alloc(Sys4DirectSoundCom.Bytes(format), GCHandleType.Pinned);
        int result;
        try
        {
            var description = new Sys4DirectSoundCom.BufferDescription { Size = (uint)Marshal.SizeOf(typeof(Sys4DirectSoundCom.BufferDescription)), Flags = 0x18188, BufferBytes = (uint)bufferBytes, Format = pinned.AddrOfPinnedObject() };
            result = Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.CreateBuffer>(device, Sys4DirectSoundCom.SlotCreateBuffer)(device, ref description, out buffer, IntPtr.Zero);
        }
        finally { pinned.Free(); }
        if (result != 0) { diagnostic("Sound:" + channel + ":CreateSoundBuffer:" + result.ToString("X8")); return 0; }
        if (bank.DiagnosticMute && PhysicalVolume(-10000) != 0) throw new NotSupportedException("Diagnostic mute could not be established.");
        var iid = Sys4DirectSoundCom.NotifyIid;
        result = Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Query>(buffer, Sys4DirectSoundCom.SlotQuery)(buffer, ref iid, out notify);
        if (result != 0) { diagnostic("Sound:" + channel + ":QueryInterface:" + result.ToString("X8")); return 0; }
        var positions = new Sys4DirectSoundCom.PositionNotify[4];
        for (int k = 0; k < 4; k++) positions[k] = new Sys4DirectSoundCom.PositionNotify { Offset = (uint)(unchecked(bufferBytes * k) / 4), Event = handles[k] };
        result = Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Notify>(notify, Sys4DirectSoundCom.SlotNotifyPositions)(notify, 4, positions);
        if (result != 0) { diagnostic("Sound:" + channel + ":SetNotificationPositions:" + result.ToString("X8")); return 0; }
        staging = new byte[bufferBytes];
        return 1;
    }

    public void BindRefill(Func<int, int> callback) { RequireLive(); refill = callback ?? throw new ArgumentNullException(nameof(callback)); }
    public int Refill(int notification, Sys4NativeSoundBufferPlayback state) => (refill ?? throw new NotSupportedException("Sound refill is not bound."))(notification);
    public int StopBuffer() => Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Unary>(buffer, Sys4DirectSoundCom.SlotStop)(buffer);
    public int SetPositionZero() => Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Position>(buffer, Sys4DirectSoundCom.SlotPosition)(buffer, 0);
    public void RewindDecoder() => (Decoder ?? throw new NotSupportedException("Sound decoder is not wired.")).Rewind();
    public int PlayLoopingBuffer() => Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Play>(buffer, Sys4DirectSoundCom.SlotPlay)(buffer, 0, 0, 1);
    public int RestoreBuffer() => Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Unary>(buffer, Sys4DirectSoundCom.SlotRestore)(buffer);
    public int Restore() => RestoreBuffer();
    public void ReportFailure(int result) => diagnostic("Sound:" + channel + ":" + result.ToString("X8"));
    internal int SetVolume(int attenuation)
    {
        bank.ObserveAttenuation?.Invoke(channel, attenuation);
        // DirectSound range contract (physically verified in491) decides the result.
        // A successful diagnostic request records its logical accepted value while
        // the actual buffer remains at minimum; failed requests retain prior state.
        if (bank.DiagnosticMute && (attenuation < -10000 || attenuation > 0))
            return unchecked((int)0x80070057);
        var result = PhysicalVolume(bank.DiagnosticMute ? -10000 : attenuation);
        if (result == 0) lastSuccessfulAttenuation969 = attenuation;
        return result;
    }
    // Handoff gain restoration is a physical compensation for the diagnostic
    // mute, not a new SYS4/native volume request or journal observation.
    internal int ApplyPhysicalAttenuation969(int attenuation)=>PhysicalVolume(attenuation);
    private int PhysicalVolume(int attenuation) => Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Volume>(buffer, Sys4DirectSoundCom.SlotVolume)(buffer, attenuation);
    internal int DiagnosticVolume(out int attenuation) => Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.ReadVolume>(buffer, Sys4DirectSoundCom.SlotReadVolume)(buffer, out attenuation);

    public int Lock(int offset, int count, out Sys4NativeSoundBufferLock regions)
    {
        var began = System.Diagnostics.Stopwatch.GetTimestamp();
        try { return LockCore(offset, count, out regions); }
        finally { System.Threading.Interlocked.Add(ref LockTicks, System.Diagnostics.Stopwatch.GetTimestamp() - began); }
    }
    private int LockCore(int offset, int count, out Sys4NativeSoundBufferLock regions)
    {
        if (lockedOffset >= 0) throw new NotSupportedException("Nested Sound buffer lock is uncaptured.");
        regions = default;
        int result = Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Lock>(buffer, Sys4DirectSoundCom.SlotLock)(buffer, unchecked((uint)offset), unchecked((uint)count), out var first, out var firstBytes, out var secondPointer, out var secondBytes, 0);
        if (result != 0) return result;
        if (offset < 0 || firstBytes > (uint)(staging.Length - offset) || secondBytes > (uint)staging.Length || (first == IntPtr.Zero && firstBytes != 0) || (secondPointer == IntPtr.Zero && secondBytes != 0))
        {
            Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Unlock>(buffer, Sys4DirectSoundCom.SlotUnlock)(buffer, first, firstBytes, secondPointer, secondBytes);
            throw new NotSupportedException("Physical lock region outside the known Sound ring.");
        }
        if (firstBytes != 0) Marshal.Copy(first, staging, offset, (int)firstBytes);
        second = new byte[secondBytes];
        if (secondBytes != 0) Marshal.Copy(secondPointer, second, 0, (int)secondBytes);
        lockedFirst = first; lockedFirstBytes = firstBytes; lockedSecond = secondPointer; lockedSecondBytes = secondBytes; lockedOffset = offset;
        regions = new Sys4NativeSoundBufferLock(staging, offset, (int)firstBytes, (int)secondBytes);
        return 0;
    }

    public int Unlock(Sys4NativeSoundBufferLock regions)
    {
        var began = System.Diagnostics.Stopwatch.GetTimestamp();
        try { return UnlockCore(regions); }
        finally { System.Threading.Interlocked.Add(ref LockTicks, System.Diagnostics.Stopwatch.GetTimestamp() - began); }
    }
    private int UnlockCore(Sys4NativeSoundBufferLock regions)
    {
        if (lockedOffset < 0 || regions.First != staging || regions.Offset != lockedOffset) throw new NotSupportedException("Sound unlock does not match its lock.");
        if (lockedFirstBytes != 0) Marshal.Copy(staging, lockedOffset, lockedFirst, (int)lockedFirstBytes);
        if (lockedSecondBytes != 0) Marshal.Copy(second, 0, lockedSecond, (int)lockedSecondBytes);
        var first = lockedFirst; var firstBytes = lockedFirstBytes; var secondPointer = lockedSecond; var secondBytes = lockedSecondBytes;
        lockedOffset = -1; lockedFirst = lockedSecond = IntPtr.Zero; lockedFirstBytes = lockedSecondBytes = 0;
        return Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Unlock>(buffer, Sys4DirectSoundCom.SlotUnlock)(buffer, first, firstBytes, secondPointer, secondBytes);
    }

    // 0048BAB0 release order is owned by Sys4NativeSoundOwnedChannel.Destroy.
    public void ReleaseBuffer() { Sys4DirectSoundCom.ReleaseOwned(ref buffer); Retire(); }
    public void ReleaseNotification() { Sys4DirectSoundCom.ReleaseOwned(ref notify); Retire(); }
    private void Retire()
    {
        if (retired || buffer != IntPtr.Zero || notify != IntPtr.Zero) return;
        retired = true; bank.ChannelRetired(channel, this);
    }
    // A channel whose device never prepared still releases its bank reference.
    internal void RetireUnprepared() { if (buffer == IntPtr.Zero && notify == IntPtr.Zero) Retire(); }
    private void RequireLive() { if (retired) throw new ObjectDisposedException(nameof(Sys4NativeDirectSoundChannel)); }

    // Diagnostic-only physical access (485 boundary): never part of native playback.
    internal int DiagnosticCursor(out uint play, out uint write) => Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Cursor>(buffer, Sys4DirectSoundCom.SlotCursor)(buffer, out play, out write);
    internal int DiagnosticStatus(out uint status) => Sys4DirectSoundCom.Slot<Sys4DirectSoundCom.Status>(buffer, Sys4DirectSoundCom.SlotStatus)(buffer, out status);
    internal byte[] DiagnosticReadRing(bool zero)
    {
        if (Lock(0, staging.Length, out var regions) != 0 || regions.FirstLength != staging.Length || regions.SecondLength != 0)
            throw new NotSupportedException("Whole-ring diagnostic lock unavailable.");
        var copy = (byte[])staging.Clone();
        if (zero) Array.Clear(staging, 0, staging.Length);
        if (Unlock(regions) != 0) throw new NotSupportedException("Whole-ring diagnostic unlock failed.");
        return copy;
    }
}
}
