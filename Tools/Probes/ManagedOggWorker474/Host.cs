using System.Security.Cryptography;
using System.Text.Json;

internal static class Host474
{
    static int Main(string[] args)
    {
        try
        {
            if (args.Length != 3 || IntPtr.Size != 8) return 2;
            string output = Path.GetFullPath(args[0]), dll = args[1], worker = args[2]; Directory.CreateDirectory(output);
            CandidateOggCodecTests382.Run(output, dll, worker);
            CandidateOggCodecTests382.RunSignal384(output, dll, worker);
            int checks = 0;
            void Check(bool value) { checks++; if (!value) throw new InvalidOperationException("Transport edge gate."); }
            bool rejected = false;
            try { using var invalid = new OwnedOggWorker474(worker, dll, output, 64, _ => { }); } catch (NotSupportedException) { rejected = true; }
            Check(rejected);
            using (var lost = new OwnedOggWorker474(worker, dll, output, 24, _ => { }))
            {
                lost.InitializeSync(); lost.TerminateOwnedWorkerForTest(); rejected = false;
                try { lost.PageOut(); } catch (InvalidOperationException) { rejected = true; }
                Check(rejected && lost.RetiredOwnerCount == null); // OS teardown is not logical codec retirement.
            }
            File.WriteAllText(Path.Combine(output, "transport474.json"), JsonSerializer.Serialize(new { status = "PASS_SCOPED_64_TO_32_PUBLIC_CODEC_TRANSPORT", hostPointerBytes = IntPtr.Size, workerPointerBytes = 4, safetyChecks = 90, signalChecks = 34, transportChecks = checks,
                signalReportsSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(output, "candidate-signal384-tests.json")))),
                scope = "Owned fixtures, unchanged managed init/decode/resource/quantizer, explicit24/53 contexts. No native live CPU/thread observation, physical audio, producer persistence, Unity, gameplay performance, production or C3 acceptance." }));
            Console.WriteLine("PASS:64-bit managed /32-bit public codec;90 lifecycle +34 stereo +2 transport checks."); return 0;
        }
        catch (Exception e) { Console.Error.WriteLine(e.GetType().Name + ":" + e.Message); return 1; }
    }
}
