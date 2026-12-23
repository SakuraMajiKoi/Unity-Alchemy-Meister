#nullable enable
using System;
using System.Collections.Generic;
using System.Text;

namespace Kamidori.Scripting
{
// Which shared files the live state was built from. The store refuses to replace
// a file that the session never read, so older slots keep their shared data.
internal sealed class Sys4NativeSharedOrigin952
{
    internal enum Kind {NoFile,Imported,WrittenBySession}
    internal readonly Kind Shared,ReadText;internal readonly string? SharedSha256,ReadTextSha256;
    private Sys4NativeSharedOrigin952(Kind shared,string? sharedSha256,Kind readText,string? readTextSha256)
    {
        if((shared==Kind.NoFile)!=(sharedSha256==null)||(readText==Kind.NoFile)!=(readTextSha256==null))throw new ArgumentException("An origin needs a file hash exactly when a file existed.");
        Shared=shared;SharedSha256=sharedSha256;ReadText=readText;ReadTextSha256=readTextSha256;
    }
    // At session start. Null: no main or backup file existed.
    internal static Sys4NativeSharedOrigin952 AtStart(string? sharedSha256,string? readTextSha256)=>new Sys4NativeSharedOrigin952(
        sharedSha256==null?Kind.NoFile:Kind.Imported,sharedSha256,readTextSha256==null?Kind.NoFile:Kind.Imported,readTextSha256);
    // After this session's own completed save: the hashes from its outcome.
    internal static Sys4NativeSharedOrigin952 AfterSave(string sharedSha256,string readTextSha256)=>
        new Sys4NativeSharedOrigin952(Kind.WrittenBySession,sharedSha256,Kind.WrittenBySession,readTextSha256);
}

// Immutable input of the store for both shared files, with the three container
// draws of SAVE.DAT (values four to six). RT.DAT has no draws and no time.
internal sealed class Sys4NativeSharedFiles952
{
    internal readonly Sys4NativeSharedPacket952 Shared;internal readonly Sys4NativeSaveHeader947 Header;
    internal readonly Sys4NativeReadTextPacket952 ReadText;internal readonly Sys4NativeSharedOrigin952 Origin;internal readonly Sys4NativeSharedDraws954 Draws;
    internal Sys4NativeSharedFiles952(Sys4NativeSharedPacket952 shared,Sys4NativeSaveHeader947 header,Sys4NativeReadTextPacket952 readText,Sys4NativeSharedOrigin952 origin,Sys4NativeSharedDraws954 draws)
    {
        if(draws.RandomBefore==draws.RandomAfter)throw new ArgumentException("The three draws of the shared file are missing.",nameof(draws));Draws=draws;
        Shared=shared??throw new ArgumentNullException(nameof(shared));Header=header??throw new ArgumentNullException(nameof(header));
        ReadText=readText??throw new ArgumentNullException(nameof(readText));Origin=origin??throw new ArgumentNullException(nameof(origin));
    }
}

// One observation of the live shared owners at the held 19E command, taken
// before the numbered capture. Each field is copied from its owner or refused
// by name; the header fields are added once the numbered file is committed.
internal sealed class Sys4NativeSharedCapture952
{
    internal const int FieldCount=(int)Sys4NativeSharedField952.Framing;
    internal const string NoNumberedFile="the numbered file is not captured yet";
    internal static readonly Sys4NativeSharedField952[] HeaderFields={Sys4NativeSharedField952.HeaderFormatTag,Sys4NativeSharedField952.HeaderIdentity,
        Sys4NativeSharedField952.HeaderLocalTime,Sys4NativeSharedField952.HeaderPlaySeconds,Sys4NativeSharedField952.ContainerDraws};
    private readonly string?[] refusals;private readonly Sys4NativeSharedCatalog952? catalog;private readonly Sys4NativeCatalogKey952? key;
    private readonly KeyValuePair<uint,int>[] integers;private readonly KeyValuePair<uint,byte[]>[] strings;
    private readonly Sys4NativeReadTextPacket952.Record[] records;private readonly Sys4NativeSharedOrigin952? origin;private bool completed;
    internal int IntegerCount=>integers.Length;internal int StringCount=>strings.Length;internal int ReadTextScripts=>records.Length;
    internal Sys4NativeSharedCapture952(string?[] refusals,Sys4NativeSharedCatalog952? catalog,Sys4NativeCatalogKey952? key,KeyValuePair<uint,int>[] integers,
        KeyValuePair<uint,byte[]>[] strings,Sys4NativeReadTextPacket952.Record[] records,Sys4NativeSharedOrigin952? origin)
    {
        if(refusals.Length!=FieldCount)throw new ArgumentException("Every shared field needs one status.",nameof(refusals));
        this.refusals=(string?[])refusals.Clone();this.catalog=catalog;this.key=key;this.integers=integers;this.strings=strings;this.records=records;this.origin=origin;
    }
    internal Sys4NativeSharedOrigin952? Origin=>origin;
    internal string? Refusal(Sys4NativeSharedField952 field)=>refusals[(int)field];
    // Refused owners, without the header fields that every such capture lacks.
    internal Sys4NativeSharedField952[] UnprovedOwners()
    {
        var result=new List<Sys4NativeSharedField952>();
        for(int n=0;n<FieldCount;n++)if(refusals[n]!=null&&Array.IndexOf(HeaderFields,(Sys4NativeSharedField952)n)<0)result.Add((Sys4NativeSharedField952)n);
        return result.ToArray();
    }
    internal void RequireOwners()
    {
        var unproved=UnprovedOwners();if(unproved.Length==0)return;
        var text=new StringBuilder();foreach(var f in unproved){if(text.Length!=0)text.Append(" | ");text.Append(f).Append(" UNPROVED: ").Append(refusals[(int)f]);}
        throw new Sys4NativeSharedRefusal952(unproved[0],text.ToString());
    }
    // 963: the packet of this capture, one object, for the capture and for the files made from it.
    internal Sys4NativeSharedPacket952 Packet963{get{RequireOwners();return packet963??=Sys4NativeSharedPacket952.FromLive(catalog!,key!,integers,strings);}}
    private Sys4NativeSharedPacket952? packet963;
    internal Sys4NativeSharedFiles952 Complete(Sys4NativeSaveHeader947 header,Sys4NativeSharedDraws954 draws)
    {
        RequireOwners();if(completed)throw new InvalidOperationException("A shared capture serves one save.");completed=true;
        return new Sys4NativeSharedFiles952(Packet963,header,Sys4NativeReadTextPacket952.FromLive(records),origin!,draws);
    }
}
}
