using System.Runtime.InteropServices;
using System.Text.Json;
using Kamidori.Scripting;

// Canonical Sound boot492: 00471270 defaults/00472530 overrides and 00406980 branches on real DirectSound.
internal static class Host492
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern IntPtr CreateWindowExW(uint exStyle, string className, string? name, uint style, int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);
    [DllImport("user32.dll")] static extern bool DestroyWindow(IntPtr window);
    sealed class BootHost : ISys4NativeSoundBootHost
    {
        internal readonly List<string> Calls = new(); internal bool Answer;
        public void ReportLibraryFailure(IntPtr window) => Calls.Add("library");
        public bool ConfirmDisableAfterBootstrapFailure(IntPtr window) { Calls.Add("confirm"); return Answer; }
        public void ClearEngineFlag24() => Calls.Add("flag24");
        public void WriteStored(string key, int value) => Calls.Add("write:" + key + "=" + value);
    }
    static IntPtr Window() => CreateWindowExW(0x08000080, "STATIC", null, 0x80000000, 0, 0, 1, 1, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
    static int Main(string[] args)
    {
        try
        {
            if (args.Length != 1 || IntPtr.Size != 8) return 2;
            string output = Path.GetFullPath(args[0]); Directory.CreateDirectory(output);
            int checks = 0; void Check(bool value, string why) { checks++; if (!value) throw new InvalidOperationException("Boot492:" + why); }
            var rows = new List<object>();
            var defaults = Sys4NativeSoundPreferences.Resolve(_ => null);
            Check(defaults.Sound == 1 && defaults.UseDirectSound == 1 && defaults.UseDirectSoundEmuration == 1 && defaults.CooperativeLevel == 1, "00471270 defaults");
            var stored = Sys4NativeSoundPreferences.Resolve(key => key == "sound:DirectSoundCooperativeLevel" ? 2 : null);
            Check(stored.CooperativeLevel == 2 && stored.Sound == 1 && stored.UseDirectSound == 1 && stored.UseDirectSoundEmuration == 1, "00472530 overwrites present stored integers only");
            (Sys4NativeSoundBankProtocol, Sys4NativeDirectSoundBank, List<string>) Fresh()
            {
                var d = new List<string>(); var p = new Sys4NativeSoundBankProtocol((_, _) => throw new Exception("bounds"), (_, _) => throw new Exception("readiness"), (_, _) => throw new Exception("gain"));
                return (p, new Sys4NativeDirectSoundBank(p, d.Add), d);
            }
            IntPtr window = Window(); Check(window != IntPtr.Zero, "owned hidden window");
            try
            {
                {   // sound:Sound=0
                    var (p, b, d) = Fresh(); var h = new BootHost();
                    Check(Sys4NativeSoundBoot.Run(p, b, new Sys4NativeSoundPreferences(0, 1, 1, 1), window, h) == 1 && p.Disabled538 == 1 && b.Device408 == IntPtr.Zero && !p.Control408Present && h.Calls.Count == 0, "sound disabled sets538 without library or device");
                    b.Dispose(); rows.Add(new { branch = "sound0", disabled = p.Disabled538 });
                }
                foreach (int use in new[] { 0, 2 })
                {
                    var (p, b, d) = Fresh(); var h = new BootHost();
                    Check(Sys4NativeSoundBoot.Run(p, b, new Sys4NativeSoundPreferences(1, use, 1, 1), window, h) == 1 && p.Disabled538 == 0 && !p.Control408Present && h.Calls.Count == 0, "UseDirectSound!=1 returns1 without device or suppression");
                    b.Dispose(); rows.Add(new { branch = "useDirectSound" + use, disabled = p.Disabled538, control = p.Control408Present });
                }
                foreach (int level in new[] { 1, 0, 2 })
                {
                    var (p, b, d) = Fresh(); var h = new BootHost();
                    var preferences = level == 1 ? defaults : new Sys4NativeSoundPreferences(1, 1, 1, level);
                    Check(Sys4NativeSoundBoot.Run(p, b, preferences, window, h) == 1 && p.Disabled538 == 0 && p.Control408Present && b.Field420 == 1 && b.CreatedEvents == 53 && b.WorkerAlive && h.Calls.Count == 0 && d.Count == 0, "configured bootstrap,field420=UseDirectSoundEmuration");
                    b.Dispose(); Check(!b.WorkerAlive && b.WorkerFailure == null, "bootstrapped bank retires");
                    rows.Add(new { branch = "cooperative" + level, directSoundLevel = level == 0 ? 3 : level == 1 ? 2 : 1, field420 = 1 });
                }
                IntPtr dead = IntPtr.Zero;
                foreach (bool answer in new[] { true, false })
                {
                    var (p, b, d) = Fresh(); var h = new BootHost { Answer = answer };
                    int failed = Sys4NativeSoundBoot.Run(p, b, defaults, dead, h); Check(failed == 1 && p.Disabled538 == 1, $"bootstrap failure disables Sound and returns1:result {failed} disabled {p.Disabled538} control {p.Control408Present} worker {b.WorkerAlive} calls {string.Join(",", h.Calls)} diagnostics {string.Join("|", d)}");
                    var expected = answer ? new[] { "confirm", "flag24", "write:sound:Sound=0" } : new[] { "confirm", "flag24" };
                    Check(h.Calls.SequenceEqual(expected) && d.Count == 1 && d[0].StartsWith("Sound:SetCooperativeLevel:", StringComparison.Ordinal) && !b.WorkerAlive && b.CreatedEvents == 0, "native failure order:prompt,flag24,optional registry write;logged cooperative failure;no events/worker");
                    rows.Add(new { branch = "failure-" + (answer ? "ok" : "cancel"), calls = h.Calls, diagnostic = d[0] });
                    b.Dispose(); Check(!p.Control408Present, "partially bootstrapped bank releases device");
                }
            }
            finally { DestroyWindow(window); }
            File.WriteAllText(Path.Combine(output, "boot492.json"), JsonSerializer.Serialize(new
            {
                status = "PASS_SCOPED_NATIVE_SOUND_BOOT", checks, rows,
                scope = "00471270 Sound defaults,00472530 stored overrides and 00406980 branches on real System32 DirectSound with owned hidden/destroyed windows. Prompt is a host callback,never a desktop MessageBox. Library-load failure path not reproducible on this host. No canonical engine boot,GameSession,persistence or audible content."
            }, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine("PASS:Sound boot492 " + checks + " checks"); return 0;
        }
        catch (Exception e) { Console.Error.WriteLine(e.GetType().Name + ":" + e.Message); return 1; }
    }
}
