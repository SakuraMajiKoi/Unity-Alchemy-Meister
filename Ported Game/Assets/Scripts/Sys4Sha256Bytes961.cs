#nullable enable
using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace Kamidori.Scripting
{
// 961: SHA-256 of complete source bytes. Unity's Mono computes SHA256.Create()
// in managed code, which took about 0.7 s of every load. Windows computes the
// same function; .NET 8 already uses it. The identity checks, their inputs and
// their order are unchanged. If Windows refuses the call, the managed
// function answers instead.
internal static class Sys4Sha256Bytes961
{
    private static readonly IntPtr Algorithm=new IntPtr(0x41); // BCRYPT_SHA256_ALG_HANDLE, Windows 10 and later
    private static volatile bool unavailable;
    internal static bool DiagnosticManaged961;                 // test oracle: the former computation
    internal static bool UsesWindows=>!DiagnosticManaged961&&!unavailable;
    internal static byte[] Hash(byte[] bytes)
    {if(bytes==null)throw new ArgumentNullException(nameof(bytes));return Hash(new ReadOnlySpan<byte>(bytes));}
    internal static byte[] Hash(ReadOnlySpan<byte> bytes)
    {
        if(UsesWindows&&!bytes.IsEmpty)
        {
            var result=new byte[32];
            try{if(BCryptHash(Algorithm,IntPtr.Zero,0,ref MemoryMarshal.GetReference(bytes),(uint)bytes.Length,result,32)==0)return result;}
            catch(DllNotFoundException){}
            catch(EntryPointNotFoundException){}
            unavailable=true;
        }
        using var sha=SHA256.Create();return sha.ComputeHash(bytes.ToArray());
    }
    [DllImport("bcrypt.dll",ExactSpelling=true)]
    private static extern int BCryptHash(IntPtr algorithm,IntPtr secret,uint secretLength,ref byte input,uint inputLength,[Out] byte[] output,uint outputLength);
}
}
