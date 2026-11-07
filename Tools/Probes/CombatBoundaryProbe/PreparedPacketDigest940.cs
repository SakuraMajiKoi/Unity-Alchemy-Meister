using System.Reflection;
using System.Security.Cryptography;
using Kamidori.Scripting;

internal static class PreparedPacketDigest940
{
    internal static string Compute(Sys4PreparedNativeDirectTextState pool)
    {
        using var digest=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var baseRecord=typeof(Sys4PreparedNativeDirectGlyph).GetField("baseRecord",BindingFlags.Instance|BindingFlags.NonPublic)!;
        void Word(int value)=>digest.AppendData(BitConverter.GetBytes(value));
        Word(1);Word(pool.PacketCount); // Diagnostic format1, not a save format.
        for(int id=1;id<=pool.PacketCount;id++)
        {
            var p=pool.Packet(id);Word(id);digest.AppendData((byte[])baseRecord.GetValue(p)!);
            digest.AppendData(p.CopySelectedRecord());digest.AppendData(p.CopyCurrentReference());
            Word(unchecked((int)p.Character));Word(p.LocalSize);Word(p.RequestedSize);Word(p.Aspect);Word(p.Native31478);
            Word(p.CatalogIndex);Word(p.CatalogPitch);Word(unchecked((int)p.ReferenceBox));Word(p.Ascent);Word(p.NativeCallCount);
            Word(p.Calibrated?1:0);Word(p.WritesCurrentReference?1:0);Word(p.Glyph.Format);
            digest.AppendData(p.Glyph.CopyMetrics());var bitmap=p.Glyph.CopyBitmap();Word(bitmap.Length);digest.AppendData(bitmap);
            var shifted=p.Glyph.CopyArithmeticShiftBitmap939();Word(shifted.Length);digest.AppendData(shifted);
        }
        return Convert.ToHexString(digest.GetHashAndReset()).ToLowerInvariant();
    }
}
