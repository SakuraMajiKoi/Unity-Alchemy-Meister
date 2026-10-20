using System;
using System.Runtime.InteropServices;

namespace Kamidori.Editor
{
    // Editor diagnostic only. SHA-256 digest identity is unchanged; the Windows
    // provider avoids Mono's measured managed hashing cost in live captures.
    // Public API: https://learn.microsoft.com/windows/win32/api/bcrypt/nf-bcrypt-bcrypthash
    internal static class CanonicalCaptureFrameHash
    {
        private const int Sha256Bytes = 32;
        [DllImport("bcrypt.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
        private static extern int BCryptOpenAlgorithmProvider(out IntPtr algorithm, string algorithmId, string implementation, uint flags);
        [DllImport("bcrypt.dll", ExactSpelling = true)]
        private static extern int BCryptHash(IntPtr algorithm, IntPtr secret, uint secretBytes, [In] byte[] input, uint inputBytes, [Out] byte[] output, uint outputBytes);
        [DllImport("bcrypt.dll", ExactSpelling = true)]
        private static extern int BCryptCloseAlgorithmProvider(IntPtr algorithm, uint flags);

        internal static byte[] ComputeSha256(byte[] input)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            var output = new byte[Sha256Bytes];
            Check(BCryptOpenAlgorithmProvider(out var algorithm, "SHA256", null, 0), "open SHA256 provider");
            bool completed = false;
            try
            {
                Check(BCryptHash(algorithm, IntPtr.Zero, 0, input, checked((uint)input.Length), output, Sha256Bytes), "hash capture");
                completed = true;
                return output;
            }
            finally
            {
                var closed = BCryptCloseAlgorithmProvider(algorithm, 0);
                // Preserve a hash exception if both operations fail. Every
                // successfully opened provider receives exactly one close.
                if (completed) Check(closed, "close SHA256 provider");
            }
        }

        private static void Check(int status, string operation)
        {
            if (status < 0) throw new InvalidOperationException(operation + ": NTSTATUS 0x" + unchecked((uint)status).ToString("X8"));
        }
    }
}
