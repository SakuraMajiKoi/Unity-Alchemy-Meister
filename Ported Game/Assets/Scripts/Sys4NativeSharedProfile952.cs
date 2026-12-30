#nullable enable
using System;
using System.IO;

namespace Kamidori.Scripting
{
// The shared state with which one process starts, in the order of the native
// startup: 48F110 builds the catalog (409D50, all flags zero), then 40CBB0 reads
// SAVE.DAT (SAVE.BAK only without it) and RT.DAT (no backup), before any script.
//  Shared maps and flags go into empty tables: no merge with other state.
//  RT.DAT goes into an empty database, one new array per record (46F880).
//  A missing file changes nothing: empty maps, no used resource, nothing read.
// Native also ignores a file that it cannot read and later overwrites it. Here
// such a file is refused by name, because the next save would destroy it.
internal sealed class Sys4NativeSharedProfile952
{
    internal readonly Sys4NativeSharedStartup767? Maps;internal readonly Sys4NativeCatalogUse952 Catalog;
    internal readonly Sys4NativeSharedOrigin952 Origin;private readonly Sys4NativeReadTextDb.Snapshot764? readText;
    private readonly Sys4NativeSharedSnapshot762? running;private bool claimed;
    // 974: opcode 009 leaves the ten sound identities (SE+4BC) alone, so the next session begins with them. Null: not known.
    internal bool Restarted974=>running!=null;internal int[]? SoundIdentities974;
    internal int StringCount=>Maps?.StringCount??running?.StringCount??0;
    internal int ReadTextScripts=>readText?.ScriptCount??0;
    private Sys4NativeSharedProfile952(Sys4NativeSharedStartup767? maps,Sys4NativeCatalogUse952 catalog,Sys4NativeReadTextDb.Snapshot764? text,Sys4NativeSharedOrigin952 origin,Sys4NativeSharedSnapshot762? running=null)
    {this.running=running;Maps=maps;Catalog=catalog;readText=text;Origin=origin;}

    // Null input: the file does not exist. The caller passes complete file bytes
    // read after the store's Recover. The fresh catalog is used, not copied.
    internal static Sys4NativeSharedProfile952 Prepare(byte[]? shared,byte[]? sharedBackup,byte[]? readTextFile,Sys4NativeCatalogUse952 catalog,
        ReadOnlySpan<byte> gameId,int maximumInputBytes,int maximumExpandedBytes,int maximumMapBytes)
    {
        if(catalog==null)throw new ArgumentNullException(nameof(catalog));
        Sys4NativeSharedStartup767? maps=null;string? textHash=null;Sys4NativeReadTextDb.Snapshot764? text=null;
        if(shared!=null||sharedBackup!=null)
        {
            maps=Sys4NativeSharedStartup767.Prepare(shared,sharedBackup,gameId,maximumInputBytes,maximumExpandedBytes,maximumMapBytes);
            var packet=Sys4NativeSharedPacket952.FromDocument(Sys4NativeSaveContainer710.Read(shared??sharedBackup!,maximumExpandedBytes),gameId);
            catalog.Load(packet.Catalog);
        }
        if(readTextFile!=null)
        {
            if(readTextFile.Length>maximumInputBytes)throw new InvalidDataException("Read-text input exceeds caller budget.");
            Sys4NativeSharedRefusal952.Require(Sys4NativeReadTextPacket952.FromFile(readTextFile,gameId).Intact!=false,Sys4NativeSharedField952.ReadTextFlags,"the read-text file is damaged");
            text=Sys4NativeReadTextDb.CreateFreshNativeCandidate710(Sys4NativeReadTextFile710.Read(readTextFile,gameId)).Capture764(maximumMapBytes);
            textHash=BitConverter.ToString(Sys4Sha256Bytes961.Hash(readTextFile)).Replace("-","").ToLowerInvariant();
        }
        return new Sys4NativeSharedProfile952(maps,catalog,text,Sys4NativeSharedOrigin952.AtStart(maps?.SourceSha256,textHash));
    }
    // Opcode 009 (423B90) restarts the root script inside one process and touches
    // none of these owners. The port builds a new session for it, so that session
    // starts from the running state; reading the files again would lose every
    // shared value written since the last save.
    internal static Sys4NativeSharedProfile952 FromRunning(Sys4NativeSharedSnapshot762 maps,Sys4NativeCatalogUse952 catalog,Sys4NativeReadTextDb.Snapshot764 text,Sys4NativeSharedOrigin952 origin)=>
        new Sys4NativeSharedProfile952(null,catalog,text,origin,maps);
    // One profile serves one session: its catalog becomes the live one.
    internal void Claim(){if(claimed)throw new InvalidOperationException("A shared start profile serves one session.");claimed=true;}
    internal void CopyRunningMapsToFresh(System.Collections.Generic.Dictionary<uint,int> integers,System.Collections.Generic.Dictionary<uint,string> strings){running?.CopyToFresh(integers,strings);}
    internal void CopyReadTextToFresh(Sys4NativeReadTextDb target){readText?.CopyToFresh(target);}
}
}
