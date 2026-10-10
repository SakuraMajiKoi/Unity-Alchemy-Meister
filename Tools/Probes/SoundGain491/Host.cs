using System.Runtime.InteropServices;
using System.Text.Json;
using Kamidori.Scripting;

// Native0048ACD0/0048BA50 physical gain491: pure attenuation versus exact proof
// tables, then real DirectSound SetVolume/GetVolume on a loaded physical channel.
internal static class Host491
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern IntPtr CreateWindowExW(uint exStyle, string className, string? name, uint style, int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);
    [DllImport("user32.dll")] static extern bool DestroyWindow(IntPtr window);
    sealed class Handle : ISys4NativeResourceHandle
    {
        readonly byte[] bytes; internal int Position, Closes;
        internal Handle(byte[] bytes) { this.bytes = bytes; }
        public uint Seek(int value, int origin) { Position = origin == 0 ? value : checked(Position + value); return (uint)Position; }
        public bool Read(byte[] output, int count, out uint read) { int n = Math.Min(count, bytes.Length - Position); Buffer.BlockCopy(bytes, Position, output, 0, n); Position += n; read = (uint)n; return true; }
        public bool Close() { Closes++; return true; }
    }
    static int Main(string[] args)
    {
        try
        {
            if (args.Length != 6 || IntPtr.Size != 8) return 2;
            string output = Path.GetFullPath(args[0]), dll = args[1], worker = args[2], workerSha = args[3], fixture = args[4]; Directory.CreateDirectory(output);
            using var proofDoc = JsonDocument.Parse(File.ReadAllBytes(args[5])); var proof = proofDoc.RootElement;
            int checks = 0; void Check(bool value, string why) { checks++; if (!value) throw new InvalidOperationException("Gain491:" + why); }
            var constants = proof.GetProperty("constants");
            Check(BitConverter.DoubleToInt64Bits(Sys4NativeSoundGain.Multiply) == BitConverter.DoubleToInt64Bits(constants.GetProperty("multiply").GetDouble())
                && BitConverter.DoubleToInt64Bits(Sys4NativeSoundGain.Subtract) == BitConverter.DoubleToInt64Bits(constants.GetProperty("subtract").GetDouble())
                && Sys4NativeSoundGain.Scale == constants.GetProperty("scale").GetDouble() && Sys4NativeSoundGain.Silent == constants.GetProperty("zero").GetDouble(), "managed constants equal native m64 bytes");
            var tables = new Dictionary<Sys4NativePcmPrecision, int[]>
            {
                [Sys4NativePcmPrecision.Single24] = proof.GetProperty("tables").GetProperty("pc24_sse2").EnumerateArray().Select(e => e.GetInt32()).ToArray(),
                [Sys4NativePcmPrecision.Double53] = proof.GetProperty("tables").GetProperty("pc53_sse2").EnumerateArray().Select(e => e.GetInt32()).ToArray(),
            };
            int compared = 0;
            foreach (var (context, table) in tables)
            {
                Check(table.Length == Sys4NativeSoundGain.ProvenMaximum + 1, "proof table domain");
                for (int v = 0; v < table.Length; v++)
                {
                    // master10000 x volume v gives scaled v exactly.
                    if (!Sys4NativeSoundGain.TryAttenuation(10000, v, context, out int a) || a != table[v]) throw new InvalidOperationException($"Gain491:context {context} v {v} managed {a} proof {table[v]}");
                    compared++;
                }
                Check(!Sys4NativeSoundGain.TryAttenuation(10000, -1, context, out _) && !Sys4NativeSoundGain.TryAttenuation(10000, Sys4NativeSoundGain.ProvenMaximum + 1, context, out _), "uncaptured negative/large domain rejects");
            }
            bool rejected = false; try { Sys4NativeSoundGain.TryAttenuation(10000, 5000, Sys4NativePcmPrecision.Extended64, out _); } catch (NotSupportedException) { rejected = true; }
            Check(rejected, "unproven PC64 context rejects");
            Check(Sys4NativeSoundGain.ScaleVolume(5000, 5000) == 2500 && Sys4NativeSoundGain.ScaleVolume(int.MaxValue, 3) == unchecked(int.MaxValue * 3) / 10000, "signed wrapped master scaling");
            // Physical0048ACD0/0048BA50 on a real loaded channel.
            var physical = new List<object>(); var diagnostics = new List<string>(); var codecDiagnostics = new List<string>();
            IntPtr window = CreateWindowExW(0x08000080, "STATIC", null, 0x80000000, 0, 0, 1, 1, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
            Check(window != IntPtr.Zero, "owned hidden window");
            try
            {
                Sys4NativeDirectSoundBank? bank = null;
                var protocol = new Sys4NativeSoundBankProtocol((_, _) => throw new Exception("Unexpected bounds"), (_, _) => throw new Exception("Unexpected readiness"), (channel, volume) => bank!.ApplyVolume(channel, volume));
                bank = new Sys4NativeDirectSoundBank(protocol, diagnostics.Add);
                Check(bank.LoadLibrary() == 1 && bank.Bootstrap(window, 1, 0) == 1, "physical bootstrap");
                byte[] encoded = File.ReadAllBytes(fixture);
                var factory = new Sys4NativeOggSoundFactory(bank, () => Sys4NativeOggCodecWorker.Start(worker, workerSha, dll, 24, codecDiagnostics.Add), diagnostics.Add) { ResourceLength = () => encoded.Length };
                rejected = false;
                try { protocol.Load(0, new Sys4NativeResourceCursor(new Handle(encoded), 0, () => throw new Exception("close")), factory); } catch (NotSupportedException) { rejected = true; }
                Check(rejected && protocol.ReadKnownChannel(0) != null, "post-load base gain without known main-thread precision fails closed after setup");
                Check(protocol.Unload(0) == 1 && protocol.ReadKnownChannel(0) == null, "rejected-gain channel unloads");
                foreach (var context in new[] { Sys4NativePcmPrecision.Single24, Sys4NativePcmPrecision.Double53 })
                {
                    bank.MainThreadPrecision = context;
                    var handle = new Handle(encoded);
                    Check(protocol.Load(0, new Sys4NativeResourceCursor(handle, 0, () => throw new Exception("close")), factory) == 1, "load applies retained base gain");
                    var device = bank.ReadDevice(0);
                    Check(device != null && device.DiagnosticVolume(out int initial) == 0 && initial == 0, "base10000 gives attenuation0");
                    int previous = 0;
                    foreach (int volume in new[] { 0, 1, 2, 2643, 6191, 5000, 9999, 10000 })
                    {
                        int expected = tables[context][volume]; bool accepted = expected >= -10000 && expected <= 0; int logged = diagnostics.Count;
                        int applied = protocol.SetBaseAndPhysicalVolume(0, volume);
                        Check(protocol.ReadBaseVolume(0) == volume && applied == (accepted ? 1 : 0), $"base write and native0048BA50 result v{volume} {context} returned {applied}");
                        Check(accepted ? diagnostics.Count == logged : diagnostics.Count == logged + 1 && diagnostics[^1] == "Sound:0:SetVolume:80070057", "out-of-range attenuation logged DSERR_INVALIDPARAM");
                        if (!accepted) diagnostics.RemoveAt(diagnostics.Count - 1);
                        Check(device!.DiagnosticVolume(out int read) == 0 && read == (accepted ? expected : previous), $"DirectSound attenuation v{volume}");
                        previous = read; physical.Add(new { context = context.ToString(), volume, attenuation = expected, accepted, physical = read });
                    }
                    int before = diagnostics.Count;
                    Check(protocol.SetBaseAndPhysicalVolume(0, 20000) == 0 && diagnostics.Count == before + 1 && diagnostics[^1].StartsWith("Sound:0:SetVolume:", StringComparison.Ordinal), "positive attenuation rejected by DirectSound,logged,returns0");
                    Check(device.DiagnosticVolume(out int kept) == 0 && kept == tables[context][10000], "rejected attenuation preserves physical gain");
                    protocol.Disabled538 = 1;
                    Check(protocol.SetBaseAndPhysicalVolume(0, 1) == 1 && protocol.ReadBaseVolume(0) == 1 && device.DiagnosticVolume(out int bypass) == 0 && bypass == kept, "disabled538 writes base and skips physical gain");
                    protocol.Disabled538 = 0;
                    diagnostics.RemoveAt(diagnostics.Count - 1);
                    Check(protocol.Unload(0) == 1 && handle.Closes == 1, "physical unload");
                    protocol.StoreBaseVolume(0, 10000);
                }
                bank.Dispose();
                Check(!bank.WorkerAlive && bank.WorkerFailure == null && diagnostics.Count == 0, "clean physical retirement");
            }
            finally { DestroyWindow(window); }
            File.WriteAllText(Path.Combine(output, "gain491.json"), JsonSerializer.Serialize(new
            {
                status = "PASS_SCOPED_NATIVE_SOUND_GAIN", checks, compared, physical, codecDiagnostics,
                scope = "Managed0048ACD0/0048BA50 attenuation equals exact PC24/PC53 SSE2 proof tables for v=0..100000;real DirectSound SetVolume/GetVolume on a loaded physical channel in both explicit contexts. Live main-thread context is caller-supplied,not observed here. No audible audio,canonical startup,persistence or gameplay."
            }, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine("PASS:Sound gain491 " + compared + " table values," + checks + " checks"); return 0;
        }
        catch (Exception e) { Console.Error.WriteLine(e.GetType().Name + ":" + e.Message); return 1; }
    }
}
