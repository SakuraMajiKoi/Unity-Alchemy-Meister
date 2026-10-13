using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Legacy;

// Functional checks of the type3 ZoomBlur/SlideBlur draw through the prepared auxiliary effect (user-supplied RCDATA 203,
// identity-pinned, compiled by the installed D3DX24 runtime). No native pixel oracle exists for these techniques yet, so
// this is NOT parity evidence: it proves wiring, determinism, endpoint behaviour within the nominal weight sum and rejection.
internal static class PreparedQueueBlurTests
{
    internal static void Run(string output)
    {
        var checks = 0; void Check(bool ok, string reason) { checks++; if (!ok) throw new InvalidOperationException("Prepared blur: " + reason); }
        using var raster = new Sys4PreparedTargetRaster();
        var src = new byte[256 * 4]; for (var x = 0; x < 256; x++) { src[x * 4] = (byte)x; src[x * 4 + 1] = (byte)(255 - x); src[x * 4 + 2] = (byte)(x * 7); src[x * 4 + 3] = 255; }
        raster.PrepareSource(1, 256, 1, 0, src);
        var effects = Path.Combine(TitleAssetResolver.WorkspaceRoot, "Tools/Artifacts/CombatC3Animated/NativeQueueEffectPayload188Final");
        raster.PrepareAuxiliary(203, File.ReadAllBytes(Path.Combine(effects, "rcdata-203-1041.bin")));
        raster.PrepareFade(200, 1, File.ReadAllBytes(Path.Combine(effects, "rcdata-200-1041.bin")));
        raster.PrepareTarget(36, 256, 1); raster.PrepareTarget(14, 256, 1);
        var draw = new[] { new Sys4PreparedTargetRaster.Draw { Source = 1, Width = 256, Height = 1, M11 = 1, M22 = 1, Argb = uint.MaxValue } };
        raster.Clear(36); raster.Render(36, draw);
        var scratch = new byte[1024]; raster.Read(36, scratch);
        byte[] Zoom(float u, float v, float length) { raster.Clear(14); raster.BeginScene(); raster.ZoomBlur(14, 36, 203, u, v, length); raster.EndScene(); var p = new byte[1024]; raster.Read(14, p); return p; }
        byte[] Slide(float angle, float length) { raster.Clear(14); raster.BeginScene(); raster.SlideBlur(14, 36, 203, angle, 256, 1, length); raster.EndScene(); var p = new byte[1024]; raster.Read(14, p); return p; }
        int MaxDelta(byte[] a, byte[] b) { var m = 0; for (var i = 0; i < a.Length; i++) m = Math.Max(m, Math.Abs(a[i] - b[i])); return m; }
        // Centre off-surface (u=2): D is nonzero for every pixel, so Length0 collapses all taps to uv (nominal weight sum 1).
        var z0 = Zoom(2f, 0.5f, 0f); Check(MaxDelta(z0, scratch) <= 1, "ZoomBlur Length0 reproduces the source within the nominal weight sum (max delta " + MaxDelta(z0, scratch) + ")");
        var z100 = Zoom(2f, 0.5f, 100f); Check(MaxDelta(z100, scratch) > 1, "ZoomBlur Length100 changes pixels");
        Check(Zoom(2f, 0.5f, 100f).SequenceEqual(z100), "ZoomBlur repeat is byte-identical");
        var s0 = Slide(0f, 0f); Check(MaxDelta(s0, scratch) <= 1, "SlideBlur Length0 stays within the nominal .9996 weight sum of the source (max delta " + MaxDelta(s0, scratch) + ")");
        var s50 = Slide(0f, 50f); Check(MaxDelta(s50, scratch) > 1 && Slide(0f, 50f).SequenceEqual(s50), "SlideBlur Length50 changes pixels deterministically");
        var before = new byte[1024]; raster.Read(14, before);
        void Reject(Action a, string why) { var rejected = false; try { raster.BeginScene(); a(); } catch (InvalidOperationException) { rejected = true; } finally { raster.EndScene(); } var after = new byte[1024]; raster.Read(14, after); Check(rejected && after.SequenceEqual(before), why); }
        Reject(() => raster.ZoomBlur(36, 36, 203, 2f, .5f, 10f), "feedback (destination == source) rejects without mutating the destination");
        Reject(() => raster.ZoomBlur(14, 36, 200, 2f, .5f, 10f), "a Fade effect is not accepted as the auxiliary blur effect");
        File.WriteAllText(Path.Combine(output, "prepared-queue-blur.json"), JsonSerializer.Serialize(new
        {
            status = "PASS", checks, zoomLength0MaxDelta = MaxDelta(z0, scratch), slideLength0MaxDelta = MaxDelta(s0, scratch),
            zoom100Sha256 = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(z100)), slide50Sha256 = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(s50)),
            scope = "Functional type3 ZoomBlur/SlideBlur draw through the identity-pinned user-supplied RCDATA203 effect compiled by installed D3DX24; no native pixel oracle (not parity)"
        }));
        Console.WriteLine($"PASS prepared queue blur checks={checks}");
    }
}
