#nullable enable
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Kamidori.Scripting;
// 961: the Windows SHA-256 against the managed framework function. C# 9 only:
// the same file runs under the player's Mono runtime. Synthetic bytes.
internal static class Sha256Bytes961Tests
{
    private static string Hex(byte[] bytes)=>BitConverter.ToString(bytes).Replace("-","").ToLowerInvariant();
    internal static void Run()
    {
        int checks=0;void Require(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Sha961: "+why);}
        // FIPS 180-4 examples, independent of both implementations.
        Require(Hex(Sys4Sha256Bytes961.Hash(new byte[]{0x61,0x62,0x63}))=="ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad","abc");
        Require(Hex(Sys4Sha256Bytes961.Hash(Array.Empty<byte>()))=="e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855","empty");
        Require(Hex(Sys4Sha256Bytes961.Hash(Enumerable.Repeat((byte)0x61,1000000).ToArray()))=="cdc76e5c9914fb9281a1c7e284d73e67f1809a48a497200e046d39ccc7112cd0","one million a");
        Require(Sys4Sha256Bytes961.UsesWindows,"the Windows function answers");
        var random=new Random(961);
        for(int n=0;n<4000;n++)
        {
            var bytes=new byte[n<300?n:random.Next(200000)];random.NextBytes(bytes);var before=(byte[])bytes.Clone();
            byte[] expected;using(var sha=SHA256.Create())expected=sha.ComputeHash(bytes);
            Require(Sys4Sha256Bytes961.Hash(bytes).AsSpan().SequenceEqual(expected),"length "+bytes.Length);
            int at=random.Next(bytes.Length+1),length=random.Next(bytes.Length-at+1);
            using(var sha=SHA256.Create())expected=sha.ComputeHash(bytes,at,length);
            Require(Sys4Sha256Bytes961.Hash(new ReadOnlySpan<byte>(bytes,at,length)).AsSpan().SequenceEqual(expected),"slice "+at+"+"+length);
            Require(bytes.AsSpan().SequenceEqual(before),"input unchanged");
        }
        bool refused=false;try{Sys4Sha256Bytes961.Hash((byte[])null!);}catch(ArgumentNullException){refused=true;}Require(refused,"no hash without bytes");
        System.Threading.Tasks.Parallel.For(0,64,n=>{var bytes=Enumerable.Repeat((byte)n,100000+n).ToArray();using var sha=SHA256.Create();if(!sha.ComputeHash(bytes).AsSpan().SequenceEqual(Sys4Sha256Bytes961.Hash(bytes)))throw new InvalidDataException("Sha961: parallel "+n);});
        var data=new byte[16*1024*1024];random.NextBytes(data);
        double Speed(){var w=Stopwatch.StartNew();for(int n=0;n<4;n++)Sys4Sha256Bytes961.Hash(data);return 64/w.Elapsed.TotalSeconds;}
        double windows=Speed();Sys4Sha256Bytes961.DiagnosticManaged961=true;double managed;try{managed=Speed();}finally{Sys4Sha256Bytes961.DiagnosticManaged961=false;}
        Console.WriteLine("SHA961 checks="+checks+" windowsMBs="+windows.ToString("F0")+" frameworkMBs="+managed.ToString("F0"));
    }
}
