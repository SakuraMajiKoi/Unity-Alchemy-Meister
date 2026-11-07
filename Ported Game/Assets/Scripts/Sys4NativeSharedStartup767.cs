#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Kamidori.Scripting
{
// Development-only fresh-map preparation, not a complete shared profile or
// permission to adopt/load a session. Native selection:40CBB0; maps:431880.
// Catalog/read-text/configuration and the native backup write remain separate.
internal sealed class Sys4NativeSharedStartup767
{
    internal enum SelectedSource { Primary, Backup }
    internal SelectedSource Source {get;}
    internal string SourceSha256 {get;}
    // An explicit uncommitted effect. This reader never writes either input.
    internal bool RequiresBackupRefresh=>Source==SelectedSource.Primary;
    internal int IntegerCount=>snapshot.IntegerCount;
    internal int StringCount=>snapshot.StringCount;
    private readonly byte[] header;
    private readonly Sys4NativeSharedSnapshot762 snapshot;

    private Sys4NativeSharedStartup767(SelectedSource source,byte[] bytes,
        Sys4NativeSaveContainer710.Document document,Sys4NativeSharedSnapshot762 snapshot)
    {
        Source=source;using var hash=SHA256.Create();
        SourceSha256=BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();
        header=document.Header.ToArray();this.snapshot=snapshot;
    }

    // Null means an unavailable/open-failed input, reported by the external
    // immutable-input owner. Native40CBB0 also retries after native decode
    // failure; our parser additionally refuses unproved compatibility cases.
    // Those are not interchangeable. Until typed native-failure admission is
    // proved, any supplied primary that cannot be prepared refuses the import,
    // rather than silently selecting a different profile. Missing primary may
    // select backup. This is deliberately an incomplete caller subset.
    internal static Sys4NativeSharedStartup767 Prepare(byte[]? primary,byte[]? backup,
        ReadOnlySpan<byte> admittedGameId,int maximumInputBytes,int maximumExpandedBytes,int maximumMapBytes)
    {
        if(maximumInputBytes<0||maximumExpandedBytes<8||maximumMapBytes<0)
            throw new ArgumentOutOfRangeException();
        var identity=admittedGameId.ToArray();
        if(identity.Length!=0x100||identity.AsSpan().IndexOf((byte)0)<=0)
            throw new InvalidDataException("Missing admitted shared game identity.");
        byte[]? Freeze(byte[]? input)
        {
            if(input==null)return null;
            if(input.Length>maximumInputBytes)throw new InvalidDataException("Shared input exceeds caller budget.");
            return (byte[])input.Clone();
        }
        var source=primary!=null?SelectedSource.Primary:SelectedSource.Backup;
        var selected=Freeze(primary??backup)??throw new InvalidDataException("No admitted shared input is available.");
        var document=Sys4NativeSaveContainer710.Read(selected,maximumExpandedBytes);
        var shared=Sys4NativeShared710.Read(document,identity);
        var raw=Sys4NativeSharedVariables710.Read(shared);
        var strings=new Dictionary<uint,string>(raw.Strings.Count);
        var strict=(Encoding)Sys4TextEncoding.ShiftJis.Clone();
        strict.DecoderFallback=DecoderFallback.ExceptionFallback;
        strict.EncoderFallback=EncoderFallback.ExceptionFallback;
        long logicalBytes=(long)raw.Integers.Count*8+(long)raw.Strings.Count*4;
        if(logicalBytes>maximumMapBytes)throw new InvalidDataException("Shared maps exceed caller budget.");
        foreach(var pair in raw.Strings)
        {
            string value;
            try
            {
                var bytes=pair.Value.ToArray();value=strict.GetString(bytes);
                if(!strict.GetBytes(value).AsSpan().SequenceEqual(bytes))
                    throw new InvalidDataException("Shared string is not byte-exact in the canonical codec.");
            }
            catch(DecoderFallbackException){throw new InvalidDataException("Shared string decoding is unsupported.");}
            catch(EncoderFallbackException){throw new InvalidDataException("Shared string encoding is unsupported.");}
            logicalBytes+=(long)value.Length*sizeof(char);
            if(logicalBytes>maximumMapBytes)throw new InvalidDataException("Shared maps exceed caller budget.");
            strings.Add(pair.Key,value);
        }
        var snapshot=Sys4NativeSharedSnapshot762.Capture(raw.Integers,strings,maximumMapBytes);
        return new Sys4NativeSharedStartup767(source,selected,document,snapshot);
    }

    internal void RequireIdentity(ReadOnlySpan<byte> admittedGameId)=>Sys4NativeIdentity710.RequireGame(header,admittedGameId);
    internal void CopyToFresh(Dictionary<uint,int> integers,Dictionary<uint,string> strings)=>snapshot.CopyToFresh(integers,strings);
    internal bool Matches(IReadOnlyDictionary<uint,int> integers,IReadOnlyDictionary<uint,string> strings)=>snapshot.Matches(integers,strings);
}
}
