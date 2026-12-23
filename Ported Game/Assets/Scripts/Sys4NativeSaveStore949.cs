#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// Everything one new slot needs. Every value is required and none has a default:
// the header holds the format tag, game identity, local time and play seconds;
// the keys hold the three RNG draws; history is the stream appended to the DAT;
// thumbnail is the complete STH file. The draws of the shared file belong to
// Sys4NativeSharedFiles952: they do not exist before the DAT is written. Byte inputs are copied here, and the
// packet and header are immutable, so later caller writes cannot reach the save.
internal sealed partial class Sys4NativeSaveRequest949
{
    internal readonly int Slot;
    internal readonly Sys4NativeSavePacket947 Packet;
    internal readonly Sys4NativeSaveHeader947 Header;
    internal readonly Sys4NativeSaveEncoder947.Keys Keys;
    internal readonly byte[] History,Thumbnail; //Private copies; only the store reads them.
    internal Sys4NativeSaveRequest949(int slot,Sys4NativeSavePacket947 packet,Sys4NativeSaveHeader947 header,
        Sys4NativeSaveEncoder947.Keys keys,ReadOnlySpan<byte> history,ReadOnlySpan<byte> thumbnail)
    {
        Slot=slot;Packet=packet??throw new ArgumentNullException(nameof(packet));Header=header??throw new ArgumentNullException(nameof(header));
        Keys=keys;History=history.ToArray();Thumbnail=thumbnail.ToArray();
    }

    // The live route: a complete numbered capture (948/954). An unproved field
    // refuses the save by name.
    internal static Sys4NativeSaveRequest949 FromCapture(int slot,Sys4NativeSaveCapture948 capture,ReadOnlySpan<byte> thumbnail)
    {
        if(capture==null)throw new ArgumentNullException(nameof(capture));
        void Refuse(Sys4NativeSaveField948 field,string? reason)
        {if(reason!=null)throw new Sys4NativeSaveRefusal947(Sys4NativeSaveCapture948.Section(field),field+" UNPROVED: "+reason);}
        foreach(var field in capture.UnprovedFields())Refuse(field,capture.Refusal(field));
        if(capture.Payload==null||!capture.FormatTag.HasValue||!capture.PlaySeconds.HasValue||capture.Draws.Length!=3)throw new InvalidOperationException("The capture reports values it does not hold.");
        return new Sys4NativeSaveRequest949(slot,capture.Payload,
            new Sys4NativeSaveHeader947(capture.FormatTag.Value,capture.GameIdentity,capture.LocalTime,capture.PlaySeconds.Value),
            Sys4NativeSaveEncoder947.Keys.FromNativeDraws(capture.Draws[0],capture.Draws[1],capture.Draws[2]),capture.History,thumbnail){RandomAfter952=capture.RandomAfter};
    }
}

// Opt-in development writer for NEW native-format slots. It has no caller in the
// game, and the canonical session's save gate is unchanged. The worker thread
// uses only the pure encoder/readers and file calls: no Unity API, no VM.
//
// A slot is SAVEnn.STH plus SAVEnn.DAT. Every existing reader (1A0 listing, 1A1
// load) starts at the DAT, so the DAT is published last and makes the slot
// visible. Native order is the reverse (SAVE@33F0 19E, then @34C0 1AE), and it
// truncates the target in place (428610 CreateFileA CREATE_ALWAYS); a failed
// native write returns status4 (40D1E0) and leaves the damaged file. Writing to
// temporary files first is an intentional divergence. Shared SAVE.DAT and RT.DAT,
// which 40C7C0 rewrites during each native numbered save, are part of a request
// made WithSharedFiles952 (Sys4NativeSaveStore949.Shared952.cs).
internal sealed partial class Sys4NativeSaveStore949
{
    internal const int SlotCount=200; //SAVE.BIN pages0..19. Slots200..209 are its automatic-save page.
    private const string Namespace="DevelopmentSlots949",OwnerName="owner949";
    private const string PartialSuffix=".partial949",IntentSuffix=".intent949";
    private static readonly byte[] OwnerBytes=Encoding.ASCII.GetBytes("KMDEVSLOTS949-1");
    private static readonly Regex Temporary=new Regex(@"\ASAVE([0-9]{2,3})(\.DAT|\.STH)?\.([0-9a-f]{32})\.(partial949|intent949)\z",RegexOptions.CultureInvariant);
    // The immutable save snapshot lives below the writable Saves root, so names
    // matter as well as location. A root also needs this writer's owner file.
    private static readonly string[] ForbiddenNames={"Eushully","Original Save Games","Original Translated Game","Original Game","NativeImport710"};

    internal enum Admission {Accepted,Busy,ResultNotCollected,Closed,ReservedSlot}
    // Unknown comes first, so an outcome that was never set cannot read as saved.
    internal enum State {Unknown,Saved,SavedUnverified,Refused,Cancelled,Failed,Pending} //Pending: committed; Recover finishes it.
    internal enum Visibility {Unknown,Hidden,Visible}
    internal enum Reason
    {
        None,SlotExists,ThumbnailExists,UnfinishedEarlierSave,InvalidHistory,InvalidThumbnail,PacketRefused,
        CancelRequested,DiskFull,Locked,AccessDenied,TargetAppeared,ReadBackDiffers,CandidateRejected,PublishedFileDiffers,FileError,InternalError,
        SharedOriginDiffers,SharedDamaged
    }
    internal enum Step
    {
        Started,Encoded,IntentWritten,ThumbnailCreated,ThumbnailChunk,ThumbnailFlushed,DataCreated,DataChunk,DataFlushed,
        ReadBackVerified,BeforeThumbnailPublish,ThumbnailPublished,BeforeDataPublish,DataPublished,FinalVerified,IntentRemoved
    }
    internal sealed class Outcome
    {
        internal int Slot;internal State State;internal Visibility Visibility;internal Reason Reason;internal Step LastStep;
        internal string DataPath="",DataSha256="",ThumbnailSha256="",SharedSha256="",ReadTextSha256="",LastFile="";internal int DataBytes;
        internal double EncodeMs,WriteMs,VerifyMs,WaitMs,PublishMs,TotalMs;
        internal IReadOnlyList<string> Leftovers=Array.Empty<string>();
        internal Exception? Error; //Names files, sections and offsets only; never saved text.
        // The slot is saved but has no STH, as after a failed native1AE.
        internal bool ThumbnailMissing;internal Exception? ThumbnailError;
    }
    internal enum RecoveryAction {RolledBack,CompletedEarlier,Conflict,RolledForward,SlotDropped,RestoredFromBackup,SharedNotUpdated,OldSlotKept}
    internal sealed class Recovery
    {
        internal readonly int Slot;internal readonly RecoveryAction Action;internal readonly IReadOnlyList<string> Files;
        internal Recovery(int slot,RecoveryAction action,IReadOnlyList<string> files){Slot=slot;Action=action;Files=files;}
    }
    private sealed class StopException:Exception
    {
        internal readonly State State;internal readonly Reason Reason;
        internal StopException(State state,Reason reason,Exception? inner=null):base("Save stopped: "+reason,inner){State=state;Reason=reason;}
    }

    private readonly object gate=new object();
    private readonly string root;
    private readonly FileStream owner; //Held open: one writer per root, and the folder cannot be moved or replaced.
    private readonly Action<Step,string>? observe; //Test fault seam, called on the worker.
    private Thread? worker;private Outcome? finished;
    private bool active,closed;private volatile bool cancel;
    internal string DirectoryPath=>root;

    private Sys4NativeSaveStore949(string root,FileStream owner,Action<Step,string>? observe){this.root=root;this.owner=owner;this.observe=observe;}

    // The permitted runtime root. Call on the main thread: the resolver uses Unity.
    internal static Sys4NativeSaveStore949 OpenWorkspace(bool developmentOptIn,string profile)
    {
        RequireOptIn(developmentOptIn);
        return Open(WorkspaceRoot(profile),null);
    }
    internal static string WorkspaceRoot(string profile)
    {Sys4DevelopmentSaveCommit942.Name(profile);return Path.Combine(Path.GetFullPath(WorkspaceSaveService.SaveDirectory),Namespace,"profile-"+profile);}
    internal static Sys4NativeSaveStore949 OpenIsolatedTest(bool developmentOptIn,string absoluteRoot,Action<Step,string>? observe=null)
    {
        RequireOptIn(developmentOptIn);
        if(string.IsNullOrEmpty(absoluteRoot)||!Path.IsPathRooted(absoluteRoot)||!string.Equals(Path.GetFullPath(absoluteRoot),absoluteRoot,StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Isolated test root must be a normalized absolute path.");
        // By name as well: the resolver below can point at a stand-in workspace.
        foreach(var part in absoluteRoot.Split(Path.DirectorySeparatorChar))foreach(var name in new[]{"Ported Game","Readable_BIN_Files"})
            if(part.StartsWith(name,StringComparison.OrdinalIgnoreCase))throw new IOException("Isolated test root is inside the game or reference folder.");
        // Not only the Saves folder: any test root inside "Ported Game" is a mistake.
        string port=Path.GetDirectoryName(Path.GetFullPath(WorkspaceSaveService.SaveDirectory))!;
        if(IsInside(absoluteRoot,port))throw new IOException("Isolated test root is inside the game folder; use OpenWorkspace.");
        return Open(absoluteRoot,observe);
    }
    private static void RequireOptIn(bool value)
    {if(!value)throw new InvalidOperationException("The native slot writer requires explicit development opt-in.");}
    private static bool IsInside(string path,string folder)=>
        (path+Path.DirectorySeparatorChar).StartsWith(folder.TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase);
    private static Sys4NativeSaveStore949 Open(string root,Action<Step,string>? observe)
    {
        if(root.StartsWith(@"\\",StringComparison.Ordinal))throw new IOException("Network and device save roots are refused.");
        foreach(var part in root.Split(Path.DirectorySeparatorChar))foreach(var name in ForbiddenNames)
            if(part.StartsWith(name,StringComparison.OrdinalIgnoreCase))throw new IOException("Reference and installed save folders are refused.");
        // Resolve the nearest existing folder before creating anything.
        string existing=root;while(!Directory.Exists(existing))existing=Path.GetDirectoryName(existing)??throw new IOException("Save root has no existing parent.");
        Sys4DevelopmentSaveCommit942.NoLinks(existing);RequireSamePath(existing);
        string ownerPath=Path.Combine(root,OwnerName);
        if(Directory.Exists(root)&&!File.Exists(ownerPath)&&Directory.GetFileSystemEntries(root).Length!=0)
            throw new IOException("Existing folder does not belong to this writer.");
        Directory.CreateDirectory(root);
        var stream=new FileStream(ownerPath,FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.Read);
        try
        {
            if((File.GetAttributes(ownerPath)&FileAttributes.ReparsePoint)!=0)throw new IOException("Linked owner file refused.");
            Sys4DevelopmentSaveCommit942.NoLinks(root);RequireSamePath(ownerPath);
            var found=new byte[OwnerBytes.Length+1];int count=stream.Read(found,0,found.Length);
            if(count!=OwnerBytes.Length||!found.AsSpan(0,count).SequenceEqual(OwnerBytes))
            {
                // A crash while creating the folder can leave a cut-off owner file, and nothing else.
                if(count>=OwnerBytes.Length||!found.AsSpan(0,count).SequenceEqual(OwnerBytes.AsSpan(0,count))||Directory.GetFileSystemEntries(root).Length!=1)
                    throw new IOException("Unknown save folder owner.");
                stream.Position=0;stream.Write(OwnerBytes,0,OwnerBytes.Length);stream.Flush(true);
            }
            return new Sys4NativeSaveStore949(root,stream,observe);
        }
        catch{stream.Dispose();throw;}
    }

    // What Submit would answer now. A live save asks before it draws.
    internal Admission Check(int slot)
    {
        if(slot<0||slot>=SlotCount)return Admission.ReservedSlot;
        lock(gate)return closed?Admission.Closed:!active?Admission.Accepted:Volatile.Read(ref finished)==null?Admission.Busy:Admission.ResultNotCollected;
    }
    // Constant-time on the calling thread, apart from starting the worker.
    internal Admission Submit(Sys4NativeSaveRequest949 request)
    {
        if(request==null)throw new ArgumentNullException(nameof(request));
        if((request.Slot<0||request.Slot>=SlotCount)&&!request.SharedOnly956)return Admission.ReservedSlot;
        if(request.SlotExists956.HasValue&&request.Origin952==null)throw new ArgumentException("Replacing a slot needs the complete save transaction.",nameof(request));
        lock(gate)
        {
            if(closed)return Admission.Closed;
            if(active)return Volatile.Read(ref finished)==null?Admission.Busy:Admission.ResultNotCollected;
            cancel=false;supplied952=null;refused952=null;current952=request;
            var thread=new Thread(()=>Volatile.Write(ref finished,request.Origin952==null?Run(request):Run952(request))){IsBackground=true,Name="NativeSave949"};
            thread.Start();worker=thread;active=true;return Admission.Accepted;
        }
    }
    // The only way a result reaches the caller. Null means still running, or idle.
    internal Outcome? Poll()
    {
        lock(gate)
        {
            var result=Volatile.Read(ref finished);if(result==null)return null;
            finished=null;worker=null;active=false;current952=null;return result;
        }
    }
    // Takes effect at the next step before publication. A slot that is already
    // being published is finished, so the caller must still read the outcome.
    internal void Cancel(){lock(gate){cancel=true;Monitor.PulseAll(gate);}}
    // The session of this request is gone. A save that still needs it ends as
    // Cancelled; with its shared files supplied it is finished. Another request
    // is not touched. The result still has to be collected.
    internal void Abandon952(Sys4NativeSaveRequest949 request)
    {lock(gate){if(!ReferenceEquals(current952,request)||supplied952!=null)return;cancel=true;Monitor.PulseAll(gate);}}
    // For shutdown. False: the worker did not stop in time; the result, or after
    // process exit the next Recover, still tells what happened.
    internal bool Close(int waitMilliseconds)
    {
        Thread? running;
        lock(gate){closed=true;cancel=true;running=worker;Monitor.PulseAll(gate);}
        if(running!=null&&!running.Join(waitMilliseconds))return false;
        owner.Dispose();return true;
    }

    private static string DataName(int slot)=>Sys4NativeSaveListing.SlotFileName(slot);
    private static string ThumbnailName(int slot)=>Path.ChangeExtension(DataName(slot),"STH");
    private void Mark(Outcome result,Step step,string path,bool cancellable=true)
    {
        result.LastStep=step;result.LastFile=Path.GetFileName(path);observe?.Invoke(step,path);
        if(cancellable&&cancel)throw new StopException(State.Cancelled,Reason.CancelRequested);
    }
    private Outcome Run(Sys4NativeSaveRequest949 request)
    {
        var result=new Outcome{Slot=request.Slot,Visibility=Visibility.Hidden};var total=Stopwatch.StartNew();var clock=Stopwatch.StartNew();
        double Lap(){double value=clock.Elapsed.TotalMilliseconds;clock.Restart();return value;}
        string id=Guid.NewGuid().ToString("N"),stem=Path.GetFileNameWithoutExtension(DataName(request.Slot));
        string data=Path.Combine(root,DataName(request.Slot)),thumbnail=Path.Combine(root,ThumbnailName(request.Slot));
        string dataTemp=data+"."+id+PartialSuffix,thumbnailTemp=thumbnail+"."+id+PartialSuffix,intent=Path.Combine(root,stem+"."+id+IntentSuffix);
        bool thumbnailPublished=false,uncertain=false;byte[] file=Array.Empty<byte>();result.DataPath=data;
        try
        {
            Mark(result,Step.Started,root);
            Preflight(request,data,thumbnail);
            byte[] payload;
            try
            {
                file=Sys4NativeSaveEncoder947.Encode(request.Packet,request.Header,request.Keys,request.History,out payload);
            }
            catch(Sys4NativeSaveRefusal947 e){throw new StopException(State.Refused,Reason.PacketRefused,e);}
            byte[] dataHash=Sys4DevelopmentSaveCommit942.Hash(file),thumbnailHash=Sys4DevelopmentSaveCommit942.Hash(request.Thumbnail);
            result.DataBytes=file.Length;result.DataSha256=Sys4DevelopmentSaveCommit942.Hex(dataHash);result.ThumbnailSha256=Sys4DevelopmentSaveCommit942.Hex(thumbnailHash);
            result.EncodeMs=Lap();Mark(result,Step.Encoded,root);
            // The intent names both files by hash. It is complete on disk before
            // anything is published, so Recover can prove what belongs to us.
            var plan=Encoding.ASCII.GetBytes("KMSLOTINTENT949-1\n"+result.DataSha256+"\n"+result.ThumbnailSha256+"\nend\n");
            WriteNew(result,intent,plan,null,null);Mark(result,Step.IntentWritten,intent);
            WriteNew(result,thumbnailTemp,request.Thumbnail,Step.ThumbnailCreated,Step.ThumbnailChunk);Mark(result,Step.ThumbnailFlushed,thumbnailTemp);
            WriteNew(result,dataTemp,file,Step.DataCreated,Step.DataChunk);Mark(result,Step.DataFlushed,dataTemp);
            result.WriteMs=Lap();
            var written=ReadAll(dataTemp);
            if(!Sys4DevelopmentSaveCommit942.Same(written,file)||!Sys4DevelopmentSaveCommit942.Same(ReadAll(thumbnailTemp),request.Thumbnail))
                throw new StopException(State.Failed,Reason.ReadBackDiffers);
            RequireCandidate(written,request,payload);
            result.VerifyMs=Lap();Mark(result,Step.ReadBackVerified,dataTemp);
            Sys4DevelopmentSaveCommit942.NoLinks(root);
            Mark(result,Step.BeforeThumbnailPublish,thumbnailTemp); //Last point where cancellation is honoured.
            Publish(thumbnailTemp,thumbnail,request.Thumbnail,ref uncertain);thumbnailPublished=true;
            Mark(result,Step.ThumbnailPublished,thumbnail,false);Mark(result,Step.BeforeDataPublish,dataTemp,false);
            Publish(dataTemp,data,file,ref uncertain);
            result.Visibility=Visibility.Visible;
        }
        catch(Exception error)
        {
            Classify(result,error);
            if(uncertain){result.State=State.Unknown;result.Visibility=Visibility.Unknown;} //Keep every file for Recover.
            else Withdraw(thumbnailPublished?thumbnail:null,thumbnailTemp,dataTemp,intent);
            result.PublishMs=Lap();return Finish(result,id,total);
        }
        // The slot is complete and visible from here on. Nothing below may report it as unsaved.
        bool verified=false;
        try
        {
            Mark(result,Step.DataPublished,data,false);
            if(!Sys4DevelopmentSaveCommit942.Same(ReadAll(thumbnail),request.Thumbnail)||!Sys4DevelopmentSaveCommit942.Same(ReadAll(data),file))
                throw new StopException(State.Failed,Reason.PublishedFileDiffers);
            verified=true;Mark(result,Step.FinalVerified,data,false);
            File.Delete(intent);Mark(result,Step.IntentRemoved,data,false);
            result.State=State.Saved;
        }
        catch(StopException error)
        {
            // Never leave a damaged slot listed: hide the DAT again first.
            Classify(result,error);
            try{File.Move(data,dataTemp);result.Visibility=Visibility.Hidden;Withdraw(thumbnail,thumbnailTemp,dataTemp,intent);}
            catch(Exception e)when(IsFileError(e)){result.State=State.Unknown;result.Visibility=Visibility.Unknown;}
        }
        catch(Exception error)
        {
            // Bytes were verified before the rename; only a later check or the
            // intent clean-up failed, for example because a reader has the file open.
            Classify(result,error);result.State=verified?State.Saved:State.SavedUnverified;
        }
        result.PublishMs=Lap();return Finish(result,id,total);
    }
    private Outcome Finish(Outcome result,string id,Stopwatch total)
    {
        var left=new List<string>();
        try{foreach(var path in Directory.GetFiles(root))if(Path.GetFileName(path).Contains("."+id+"."))left.Add(path);}
        catch(Exception e)when(IsFileError(e)){result.Error??=e;}
        result.Leftovers=left;result.TotalMs=total.Elapsed.TotalMilliseconds;return result;
    }
    private void Preflight(Sys4NativeSaveRequest949 request,string data,string thumbnail)
    {
        Sys4DevelopmentSaveCommit942.NoLinks(root);
        void Refuse(bool bad,Reason reason,Exception? inner=null){if(bad)throw new StopException(State.Refused,reason,inner);}
        // 956: the authored list showed this slot as existing, and its own
        // confirmation ran. A file that the list did not show is never replaced.
        Refuse(Directory.Exists(data)||File.Exists(data)&&request.SlotExists956!=true,Reason.SlotExists);
        Refuse(Scan952().Count!=0,Reason.UnfinishedEarlierSave); //Shared files belong to every slot.
        foreach(var item in Scan())Refuse(item.Slot==request.Slot,Reason.UnfinishedEarlierSave);
        Refuse(Directory.Exists(thumbnail)||File.Exists(thumbnail)&&request.SlotExists956==null,Reason.ThumbnailExists);
        // 40D1E0@40DF5A always appends this stream. Its reader457B30 takes: expanded
        // size, the same again, stored size, stored bytes. If the stream is missing or
        // cut off, a native load keeps the previous session's history. Native ignores a
        // failed append; here it is part of the DAT, so it fails the whole save.
        Refuse(!Sys4NativeSaveCapture948.IsFramedHistory(request.History),Reason.InvalidHistory);
        if(request.ThumbnailDeferred952){Refuse(!request.HasThumbnailSource952,Reason.InvalidThumbnail);return;} //One picture, one save.
        try{RequireThumbnail(request.Thumbnail);}catch(NotSupportedException e){Refuse(true,Reason.InvalidThumbnail,e);}
    }
    private static void RequireThumbnail(byte[]? file)
    {
        if(file==null||file.Length<54)throw new NotSupportedException("The picture file has no complete header.");
        Sys4NativeSaveThumbnail735.ParseHeader(file,file.Length);
    }
    // The existing readers rebuild the slot from the bytes that reached the disk.
    private static void RequireCandidate(byte[] written,Sys4NativeSaveRequest949 request,byte[] payload)
    {
        try
        {
            var document=Sys4NativeSaveContainer710.Read(written,Math.Max(written.Length,payload.Length+8));
            var slot=Sys4NativeSaveSlot710.Read(document);var admission=request.Packet.Admission!;admission.RequireSlot(slot);
            var header=new byte[document.Header.Length];request.Header.Write(header,payload.Length+8);
            var again=Sys4NativeSavePacket947.FromSlot(slot,admission);
            if(!document.Header.Span.SequenceEqual(header)||!document.Payload.Span.SequenceEqual(payload)||!document.Trailer.Span.SequenceEqual(request.History)||
                !Sys4DevelopmentSaveCommit942.Same(Sys4NativeSaveEncoder947.EncodePayload(again),payload))
                throw new InvalidDataException("Reconstructed slot differs from the submitted packet.");
        }
        catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException)
        {throw new StopException(State.Failed,Reason.CandidateRejected,e);}
    }
    private void WriteNew(Outcome result,string path,byte[] bytes,Step? created,Step? chunk)
    {
        using var stream=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None);
        if(created.HasValue)Mark(result,created.Value,path);
        for(int at=0;at<bytes.Length;)
        {
            int count=Math.Min(Sys4DevelopmentSaveCommit942.WriteChunkBytes,bytes.Length-at);
            stream.Write(bytes,at,count);at+=count;if(chunk.HasValue)Mark(result,chunk.Value,path);
        }
        stream.Flush(true);
    }
    private static byte[] ReadAll(string path)
    {
        if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException("Linked save file refused.");
        using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read|FileShare.Delete);
        var bytes=new byte[checked((int)stream.Length)];int at=0;
        while(at<bytes.Length){int count=stream.Read(bytes,at,bytes.Length-at);if(count==0)throw new EndOfStreamException();at+=count;}
        return bytes;
    }
    // Same-folder rename that never replaces a file. If it reports an error, the
    // folder itself decides whether the rename happened.
    private static void Publish(string temporary,string target,byte[] bytes,ref bool uncertain)
    {
        try{File.Move(temporary,target);}
        catch(Exception e)when(IsFileError(e))
        {
            bool moved;
            try{moved=!File.Exists(temporary);if(moved&&!Sys4DevelopmentSaveCommit942.Same(ReadAll(target),bytes))uncertain=true;}
            catch(Exception other)when(IsFileError(other)){uncertain=true;throw;}
            if(!moved||uncertain)throw;
        }
    }
    // Best effort, own files only; Finish lists what is left. The intent stays
    // while a published thumbnail remains, because Recover needs it as proof.
    private static void Withdraw(string? publishedThumbnail,string thumbnailTemp,string dataTemp,string intent)
    {
        bool Delete(string path){try{File.Delete(path);return true;}catch(Exception e)when(IsFileError(e)){return false;}}
        bool hidden=publishedThumbnail==null||Delete(publishedThumbnail);
        Delete(thumbnailTemp);Delete(dataTemp);if(hidden)Delete(intent);
    }
    private static bool IsFileError(Exception e)=>e is IOException or UnauthorizedAccessException;
    private static void Classify(Outcome result,Exception error)
    {
        result.Error=error;result.State=State.Failed;
        if(error is StopException stop){result.State=stop.State;result.Reason=stop.Reason;result.Error=stop.InnerException;return;}
        result.Reason=error is UnauthorizedAccessException?Reason.AccessDenied:error is not IOException?Reason.InternalError:(error.HResult&0xffff)switch
        {32 or 33=>Reason.Locked,39 or 112=>Reason.DiskFull,80 or 183=>Reason.TargetAppeared,_=>Reason.FileError}; //Win32 codes.
    }

    // Read-only: temporary files of unfinished saves, grouped per save.
    private sealed class Unfinished
    {internal int Slot;internal string Id="";internal string? Intent;internal readonly List<string> Files=new List<string>();}
    private List<Unfinished> Scan()
    {
        var found=new Dictionary<string,Unfinished>(StringComparer.Ordinal);
        foreach(var path in Directory.GetFiles(root))
        {
            var match=Temporary.Match(Path.GetFileName(path));if(!match.Success)continue;
            string id=match.Groups[3].Value;
            if(!found.TryGetValue(id,out var item))found.Add(id,item=new Unfinished{Id=id,Slot=int.Parse(match.Groups[1].Value,CultureInfo.InvariantCulture)});
            item.Files.Add(path);if(match.Groups[4].Value=="intent949")item.Intent=path;
        }
        return new List<Unfinished>(found.Values);
    }
    // Explicit clean-up after a crash. Call at setup, with no save running: it
    // reads and hashes files of unfinished saves on the calling thread.
    internal IReadOnlyList<Recovery> Recover()
    {
        lock(gate)
        {
            if(active||closed)throw new InvalidOperationException("Recovery needs an open, idle store.");
            Sys4DevelopmentSaveCommit942.NoLinks(root);
            var done=new List<Recovery>();Recover952(done);
            foreach(var item in Scan())
            {
                string data=Path.Combine(root,DataName(item.Slot)),thumbnail=Path.Combine(root,ThumbnailName(item.Slot));
                var intent=item.Intent==null?null:ReadIntent(item.Intent);RecoveryAction action;
                if(File.Exists(data))action=Matches(data,intent?.Data)&&Matches(thumbnail,intent?.Thumbnail)?RecoveryAction.CompletedEarlier:RecoveryAction.Conflict;
                else if(!File.Exists(thumbnail))action=RecoveryAction.RolledBack;
                else if(Matches(thumbnail,intent?.Thumbnail)){File.Delete(thumbnail);action=RecoveryAction.RolledBack;}
                else action=RecoveryAction.Conflict;
                if(action!=RecoveryAction.Conflict) //A conflict is reported and left untouched.
                {
                    foreach(var path in item.Files)if(path!=item.Intent)File.Delete(path);
                    if(item.Intent!=null)File.Delete(item.Intent);
                }
                done.Add(new Recovery(item.Slot,action,item.Files));
            }
            return done;
        }
    }
    private static (string Data,string Thumbnail)? ReadIntent(string path)
    {
        var lines=Encoding.ASCII.GetString(ReadAll(path)).Split('\n');
        return lines.Length==5&&lines[0]=="KMSLOTINTENT949-1"&&lines[1].Length==64&&lines[2].Length==64&&lines[3]=="end"&&lines[4].Length==0?(lines[1],lines[2]):((string,string)?)null;
    }
    private static bool Matches(string path,string? sha256)=>
        sha256!=null&&File.Exists(path)&&Sys4DevelopmentSaveCommit942.Hex(Sys4DevelopmentSaveCommit942.Hash(ReadAll(path)))==sha256;

    // Attribute checks miss substituted drives and 8.3 names; Windows itself says where a path leads.
    private static void RequireSamePath(string path)
    {
        const uint ShareAll=7,OpenExisting=3,BackupSemantics=0x02000000;
        IntPtr handle=CreateFileW(path,0,ShareAll,IntPtr.Zero,OpenExisting,BackupSemantics,IntPtr.Zero);
        if(handle==new IntPtr(-1))throw new IOException("Save root cannot be resolved; Windows error "+Marshal.GetLastWin32Error()+".");
        try
        {
            var text=new StringBuilder(1024);uint length=GetFinalPathNameByHandleW(handle,text,(uint)text.Capacity,0);
            if(length==0||length>=text.Capacity||!string.Equals(text.ToString(),@"\\?\"+path,StringComparison.OrdinalIgnoreCase))
                throw new IOException("Save root resolves to a different location.");
        }
        finally{CloseHandle(handle);}
    }
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    private static extern IntPtr CreateFileW(string name,uint access,uint share,IntPtr security,uint disposition,uint flags,IntPtr template);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    private static extern uint GetFinalPathNameByHandleW(IntPtr file,StringBuilder path,uint length,uint flags);
    [DllImport("kernel32.dll",SetLastError=true)]
    private static extern bool CloseHandle(IntPtr handle);
}
}
