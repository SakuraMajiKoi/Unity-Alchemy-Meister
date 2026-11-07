#nullable enable
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Kamidori.Runtime
{
// Storage only, deliberately unconnected to GameSession/19E and the canonical
// complete-packet gate. This is not a gameplay snapshot or a native DAT writer.
// Every write is a new file in a fresh owned development directory under Saves.
internal sealed class Sys4DevelopmentSaveCommit942
{
    private const string Namespace="CanonicalDevelopment942";
    private const int Version=1;
    internal const int MaximumPayloadBytes=256*1024*1024; // Host allocation bound, not a native format constant.
    private const int WriteChunkBytes=64*1024; // Host I/O chunk, independent of VM scheduling.
    private static readonly byte[] Magic=Encoding.ASCII.GetBytes("KMDEVCOMMIT942");
    private readonly string root;
    internal string DirectoryPath=>root;
    internal enum Phase { TemporaryCreated, HeaderWritten, PayloadChunkWritten, Flushed, Verified, BeforePublish, Published }
    internal sealed class Receipt
    {
        internal readonly string Path,PayloadSha256;
        internal readonly int PayloadLength;
        internal Receipt(string path,string hash,int length){Path=path;PayloadSha256=hash;PayloadLength=length;}
    }
    internal sealed class CommitFailure:IOException
    {
        internal readonly string TemporaryPath,TargetPath;
        internal readonly bool Published;
        internal readonly bool PublicationKnown;
        internal readonly Phase LastPhase;
        internal CommitFailure(string temporary,string target,bool published,bool publicationKnown,Phase phase,Exception inner)
            :base("Development file commit failed; published="+published+" known="+publicationKnown+" phase="+phase,inner)
        {TemporaryPath=temporary;TargetPath=target;Published=published;PublicationKnown=publicationKnown;LastPhase=phase;}
    }
    private Sys4DevelopmentSaveCommit942(string root){this.root=root;}
    private static void Name(string name)
    {
        if(string.IsNullOrEmpty(name)||name.Length>80)throw new ArgumentException("Explicit bounded development name required.");
        foreach(var c in name)if(!(c>='A'&&c<='Z'||c>='a'&&c<='z'||c>='0'&&c<='9'||c=='_'||c=='-'))throw new ArgumentException("Development name must be one ASCII path component.");
    }
    private static void NoLinks(string path)
    {
        // Cooperative local-workspace confinement; not an ACL or protection
        // against a hostile same-user directory replacement race.
        for(var p=new DirectoryInfo(path);p!=null;p=p.Parent)
            if(p.Exists&&(p.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("Reparse directories are refused for development commits.");
    }
    private static string SessionRoot(string session)
    {
        Name(session);
        var saves=System.IO.Path.GetFullPath(WorkspaceSaveService.SaveDirectory);
        var path=System.IO.Path.GetFullPath(System.IO.Path.Combine(saves,Namespace,"session-"+session));
        if(!path.StartsWith(saves.TrimEnd(System.IO.Path.DirectorySeparatorChar)+System.IO.Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new IOException("Development directory escaped workspace Saves.");
        NoLinks(path);return path;
    }
    internal static Sys4DevelopmentSaveCommit942 CreateNew(bool developmentOptIn,string session)
    {
        if(!developmentOptIn)throw new InvalidOperationException("Development file commits require explicit opt-in.");
        var path=SessionRoot(session);
        if(Directory.Exists(path)||File.Exists(path))throw new IOException("Existing development session directories are immutable to this writer.");
        Directory.CreateDirectory(path);NoLinks(path);
        // CreateNew arbitrates accidental cooperating claims; never truncate an
        // earlier ownership record. Retain failed attempts for diagnosis.
        using(var stream=new FileStream(System.IO.Path.Combine(path,"owner942"),FileMode.CreateNew,FileAccess.Write,FileShare.None))
        {var bytes=Encoding.ASCII.GetBytes("KMDEVOWNER942-1");stream.Write(bytes,0,bytes.Length);stream.Flush(true);}
        return new Sys4DevelopmentSaveCommit942(path);
    }
    private static string FileName(string name){Name(name);return "slot-"+name+".state";}
    private static string Hex(byte[] bytes)=>BitConverter.ToString(bytes).Replace("-","").ToLowerInvariant();
    private static byte[] Hash(byte[] bytes){using var hash=SHA256.Create();return hash.ComputeHash(bytes);}
    private static bool Same(byte[] a,byte[] b)
    {if(a.Length!=b.Length)return false;var difference=0;for(var i=0;i<a.Length;i++)difference|=a[i]^b[i];return difference==0;}
    // The observer is an internal, synchronous fault seam. No production caller
    // supplies it. Payload ownership is captured before the first observer runs.
    internal Receipt CommitNew(string name,byte[] payload,Action<Phase,int>? observe=null,Action? afterMoveBeforeObservation=null)
    {
        if(payload==null)throw new ArgumentNullException(nameof(payload));
        if(payload.Length>MaximumPayloadBytes)throw new ArgumentException("Development payload exceeds host allocation limit.");
        var filename=FileName(name);NoLinks(root);
        var target=System.IO.Path.Combine(root,filename);
        if(File.Exists(target)||Directory.Exists(target))throw new IOException("Existing committed files cannot be overwritten.");
        var captured=(byte[])payload.Clone();var expected=Hash(captured);
        var temporary=System.IO.Path.Combine(root,"partial-"+Guid.NewGuid().ToString("N")+".tmp");
        var phase=Phase.TemporaryCreated;var published=false;var moveStarted=false;
        void Mark(Phase value,int count=0){phase=value;observe?.Invoke(value,count);}
        try
        {
            using(var stream=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            using(var writer=new BinaryWriter(stream,Encoding.UTF8,false))
            {
                Mark(Phase.TemporaryCreated);
                writer.Write(Magic);writer.Write(Version);writer.Write(captured.Length);writer.Write(expected);
                Mark(Phase.HeaderWritten);
                for(var at=0;at<captured.Length;)
                {var count=Math.Min(WriteChunkBytes,captured.Length-at);writer.Write(captured,at,count);at+=count;Mark(Phase.PayloadChunkWritten,at);}
                writer.Flush();stream.Flush(true);Mark(Phase.Flushed,captured.Length);
            }
            var verified=ReadFile(temporary);
            if(!Same(verified,captured))throw new InvalidDataException("Prepared development payload changed before publication.");
            Mark(Phase.Verified,captured.Length);NoLinks(root);Mark(Phase.BeforePublish,captured.Length);
            // Same-directory no-overwrite rename on the supported Windows
            // workspace. A competing existing destination fails closed.
            moveStarted=true;File.Move(temporary,target);
            // Test-only fault window models lost completion between the OS
            // operation and this owner's observation. No live caller uses it.
            afterMoveBeforeObservation?.Invoke();published=true;Mark(Phase.Published,captured.Length);
            return new Receipt(target,Hex(expected),captured.Length);
        }
        catch(Exception error)
        {
            // Never delete evidence or roll back a publication whose outcome
            // is already externally observable. Callers get that distinction.
            throw new CommitFailure(temporary,target,published,!moveStarted||published,phase,error);
        }
    }
    private static byte[] ReadFile(string path)
    {
        if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException("Reparse file refused.");
        using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        using var reader=new BinaryReader(stream,Encoding.UTF8,false);
        if(!Same(reader.ReadBytes(Magic.Length),Magic)||reader.ReadInt32()!=Version)throw new InvalidDataException("Unknown development commit envelope.");
        var length=reader.ReadInt32();
        if(length<0||length>MaximumPayloadBytes||stream.Length!=Magic.Length+sizeof(int)*2+32L+length)throw new InvalidDataException("Incomplete development commit envelope.");
        var expected=reader.ReadBytes(32);var payload=reader.ReadBytes(length);
        if(payload.Length!=length||!Same(expected,Hash(payload)))throw new InvalidDataException("Development payload checksum differs.");
        return payload;
    }
    internal static byte[] ReadCommitted(string session,string name)
    {
        var root=SessionRoot(session);var marker=System.IO.Path.Combine(root,"owner942");
        var expected=Encoding.ASCII.GetBytes("KMDEVOWNER942-1");
        if((File.GetAttributes(marker)&FileAttributes.ReparsePoint)!=0||new FileInfo(marker).Length!=expected.Length||!Same(File.ReadAllBytes(marker),expected))throw new IOException("Unknown development directory ownership.");
        // Partial files have no admitted slot name and are never candidates.
        return ReadFile(System.IO.Path.Combine(root,FileName(name)));
    }
}
}
