using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using K = Kamidori.Editor.CanonicalCaptureBandDifferences;

var output = Path.GetFullPath(args.Single());
if (Directory.Exists(output)) throw new InvalidOperationException("Fresh test output required");
Directory.CreateDirectory(output);
long checks = 0;
int cases = 0;
void Check(bool condition) { checks++; if (!condition) throw new InvalidOperationException("Capture-band equivalence assertion " + checks); }

double[] Legacy(byte[] a, byte[] b, int width, int height, K.Band[] bands)
{
    var sums = new double[bands.Length];
    for (var y = 0; y < height; y++) for (var x = 0; x < width; x++)
    {
        var i = (y * width + x) * 4;
        var d = Math.Abs(a[i] - b[i]) + Math.Abs(a[i + 1] - b[i + 1]) + Math.Abs(a[i + 2] - b[i + 2]);
        if (d == 0) continue;
        for (var band = 0; band < bands.Length; band++)
            if (x >= bands[band].X0 && x < bands[band].X1 && y >= bands[band].Y0 && y < bands[band].Y1) sums[band] += d;
    }
    return sums;
}

void Verify(byte[] a, byte[] b, int width, int height, K.Band[] bands)
{
    var hashA = SHA256.HashData(a); var hashB = SHA256.HashData(b);
    var expected = Legacy(a, b, width, height, bands);
    var actual = Enumerable.Repeat(-1L, bands.Length).ToArray();
    var scratch = Enumerable.Repeat(-1L, width + 1).ToArray();
    for (var repeat = 0; repeat < 2; repeat++)
    {
        K.SumRgbAbsolute(a, b, width, height, bands, scratch, actual);
        for (var n = 0; n < bands.Length; n++)
        {
            Check(actual[n] == expected[n]);
            var area = (bands[n].X1 - bands[n].X0) * (bands[n].Y1 - bands[n].Y0) * 3.0;
            Check(Math.Round(actual[n] / area, 3) == Math.Round(expected[n] / area, 3));
        }
    }
    Check(SHA256.HashData(a).SequenceEqual(hashA)); Check(SHA256.HashData(b).SequenceEqual(hashB)); cases++;
}

foreach (var width in new[] { 1, 7, 31, 32, 64, 1024 }) foreach (var height in new[] { 1, 3, 576 }) foreach (var mode in new[] { 0, 1, 2 })
{
    var a = new byte[width * height * 4]; var b = new byte[a.Length];
    var random = new Random(545);
    random.NextBytes(a); Buffer.BlockCopy(a, 0, b, 0, a.Length);
    if (mode == 1) for (var i = 3; i < b.Length; i += 4) b[i] ^= 255; // alpha ignored
    if (mode == 2) random.NextBytes(b);
    var bands = new[] { new K.Band(0, 0, width, height), new K.Band(0, 0, 1, 1), new K.Band(width - 1, height - 1, width, height), new K.Band(0, height / 2, Math.Max(1, width / 2), height) };
    Verify(a, b, width, height, bands);
}

// Single changed pixel proves both inclusive origins and exclusive right/bottom edges.
for (var y = 0; y < 4; y++) for (var x = 0; x < 4; x++)
{
    var a = new byte[64]; var b = new byte[64]; a[(4 * y + x) * 4] = 255;
    var bands = new[] { new K.Band(1, 1, 3, 3), new K.Band(0, 0, 4, 4) };
    Verify(a, b, 4, 4, bands);
    var sums = new long[2]; K.SumRgbAbsolute(a, b, 4, 4, bands, new long[5], sums);
    Check(sums[0] == (x >= 1 && x < 3 && y >= 1 && y < 3 ? 255 : 0)); Check(sums[1] == 255);
}

var regions = new[] { new K.Band(0,0,1024,576), new K.Band(0,0,512,480), new K.Band(512,0,1024,480), new K.Band(0,443,1024,576), new K.Band(364,380,620,443), new K.Band(130,505,460,560), new K.Band(565,505,895,560), new K.Band(344,96,472,264), new K.Band(540,96,680,264) };
double MedianTime(Action action)
{
    action(); action();
    var times = new double[7];
    for (var i = 0; i < times.Length; i++) { var at = Stopwatch.GetTimestamp(); action(); times[i] = Stopwatch.GetElapsedTime(at).TotalMilliseconds; }
    Array.Sort(times); return times[3];
}
var measurements = new List<object>();
foreach (var mode in new[] { "unchanged", "small-rectangle", "whole-changed" })
{
    var a = new byte[1024 * 576 * 4]; var b = new byte[a.Length]; var random = new Random(545); random.NextBytes(a); Buffer.BlockCopy(a, 0, b, 0, a.Length);
    if (mode == "whole-changed") random.NextBytes(b);
    if (mode == "small-rectangle") for (var y = 100; y < 160; y++) for (var x = 400; x < 460; x++) b[(y * 1024 + x) * 4] ^= 255;
    Verify(a, b, 1024, 576, regions);
    var scratch = new long[1025]; var totals = new long[regions.Length];
    measurements.Add(new { mode, legacyMedianMs = MedianTime(() => Legacy(a, b, 1024, 576, regions)), prefixMedianMs = MedianTime(() => K.SumRgbAbsolute(a, b, 1024, 576, regions, scratch, totals)) });
}
var result = new { status = "PASS_CAPTURE_BAND_EQUIVALENCE", cases, checks, measurements, scope = "Synthetic exact integer sums and normalized rounding versus original pixel/rectangle loop; alpha, overlap, edges, reset and input preservation. .NET microbenchmark only; no Unity/native/rendered parity or frame-budget acceptance." };
File.WriteAllText(Path.Combine(output, "result.json"), JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine(JsonSerializer.Serialize(result));
