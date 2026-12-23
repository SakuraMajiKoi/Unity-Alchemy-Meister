#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
internal sealed partial class Sys4NativeSaveRequest949
{
    // Set for a complete save: slot files, shared SAVE.DAT and RT.DAT together.
    internal Sys4NativeSharedOrigin952? Origin952{get;private set;}
    internal Sys4NativeSharedFiles952? SharedFiles952{get;private set;} //Null: the worker waits for SupplySharedFiles952.
    internal uint? RandomAfter952{get;private set;}                    //Set for a live capture: where the shared draws must begin.
    private Func<byte[]>? thumbnailSource;
    internal bool ThumbnailDeferred952{get;private set;}
    internal bool HasThumbnailSource952=>Volatile.Read(ref thumbnailSource)!=null;
    internal Sys4NativeSaveRequest949 WithSharedFiles952(Sys4NativeSharedFiles952 files)
    {if(files==null)throw new ArgumentNullException(nameof(files));var r=(Sys4NativeSaveRequest949)MemberwiseClone();r.SharedFiles952=files;r.Origin952=files.Origin;return r;}
    // The live order: the shared files are supplied after the numbered file is
    // on disk, and the picture file is made on the worker, once.
    internal Sys4NativeSaveRequest949 AwaitingSharedFiles952(Sys4NativeSharedOrigin952 origin,Func<byte[]> thumbnail)
    {
        if(origin==null||thumbnail==null)throw new ArgumentNullException();
        var r=(Sys4NativeSaveRequest949)MemberwiseClone();r.Origin952=origin;r.SharedFiles952=null;r.thumbnailSource=thumbnail;r.ThumbnailDeferred952=true;return r;
    }
    // 963: the content that the shared SAVE.DAT of this save will have. It was
    // copied before the numbered capture and nothing writes it later, so its
    // payload can be encoded and compressed beside the numbered file. The files
    // supplied later still decide: another packet is encoded then, as before.
    internal Sys4NativeSharedPacket952? EarlyShared963{get;private set;}
    internal Sys4NativeSaveRequest949 WithEarlyShared963(Sys4NativeSharedPacket952 packet)
    {if(packet==null)throw new ArgumentNullException(nameof(packet));var r=(Sys4NativeSaveRequest949)MemberwiseClone();r.EarlyShared963=packet;return r;}
    // 956: whether the authored list showed this slot as existing. True allows
    // the native overwrite (428610 CREATE_ALWAYS) after the authored question;
    // the old files stay complete until the commit. Null: new slots only.
    internal bool? SlotExists956{get;private set;}
    internal Sys4NativeSaveRequest949 WithSlotState956(bool exists)
    {var r=(Sys4NativeSaveRequest949)MemberwiseClone();r.SlotExists956=exists;return r;}
    // 956: SAVE.DAT and RT.DAT without a slot, for the closing game (48E0D2).
    internal bool SharedOnly956{get;private set;}
    private Sys4NativeSaveRequest949(Sys4NativeSharedFiles952 files)
    {Slot=-1;Packet=null!;Header=null!;History=Thumbnail=Array.Empty<byte>();SharedFiles952=files;Origin952=files.Origin;SharedOnly956=true;}
    internal static Sys4NativeSaveRequest949 ForSharedOnly956(Sys4NativeSharedFiles952 files)=>new Sys4NativeSaveRequest949(files??throw new ArgumentNullException(nameof(files)));
    internal Func<byte[]>? TakeThumbnailSource952()=>Interlocked.Exchange(ref thumbnailSource,null);
}

// One transaction, published in this order: SAVE.BAK, SAVE.DAT, RT.BAK, RT.DAT,
// SAVEnn.STH, SAVEnn.DAT.
//
// Native40C7C0 deletes BAK, moves DAT to BAK, then moves $$DAT to DAT, and it
// ignores the writer's result. That is not enough here: between the two moves no
// DAT exists, and40CBB0 falls back to SAVE.BAK but never to RT.BAK; a damaged DAT
// would also replace the last good BAK. So every new file is written and verified
// first, then the intent is renamed to a commit marker, then each file is renamed
// over its target. Before the marker Recover undoes the save, after it Recover
// finishes the save. Each main file is complete at every moment.
//
// Order inside one save, as in40D1E0: the numbered file is written and verified
// first (as a temporary file). Only then the game thread takes the shared draws
// and the second time (40DF61,43155C) and supplies the shared files. The picture
// comes last: SAVE runs1AE@34C0 only after19E returned0, so a picture that
// cannot be made leaves a saved slot without STH (Outcome.ThumbnailMissing).
//
// Kept from native: BAK holds the previous main file. Divergences: the slot DAT
// comes last instead of first, so no slot is listed before its shared state. If
// the process stops in between, the shared files can be newer than the slot list;
// native has that state too, because48E0D2 writes them when the window closes.
internal sealed partial class Sys4NativeSaveStore949
{
    private const string Shared="SAVE",ReadText="RT",Partial952=".partial952",Intent952=".intent952",Commit952=".commit952";
    private static readonly Regex Temporary952=new Regex(@"\A(?:(?:SAVE|RT|SAVE[0-9]{2,3})\.(?:DAT|BAK|STH)|SAVE[0-9]{2,3})\.([0-9a-f]{32})\.(partial952|intent952|commit952)\z",RegexOptions.CultureInvariant);
    private static readonly Regex Slot952=new Regex(@"\ASAVE([0-9]{2,3})\.",RegexOptions.CultureInvariant);
    private Sys4NativeSharedFiles952? supplied952;private Exception? refused952;private bool awaiting952;private Sys4NativeSaveRequest949? current952;
    // Game thread. True while the worker holds the verified numbered file and
    // waits for the shared files of the same save.
    internal bool AwaitsSharedFiles952{get{lock(gate)return awaiting952&&!cancel;}}
    internal void SupplySharedFiles952(Sys4NativeSharedFiles952 files)
    {if(files==null)throw new ArgumentNullException(nameof(files));Answer952(files,null);}
    internal void RefuseSharedFiles952(Exception reason)
    {if(reason==null)throw new ArgumentNullException(nameof(reason));Answer952(null,reason);}
    private void Answer952(Sys4NativeSharedFiles952? files,Exception? reason)
    {
        lock(gate)
        {
            if(!awaiting952){if(cancel)return;throw new InvalidOperationException("No save waits for shared files.");}
            awaiting952=false;supplied952=files;refused952=reason;Monitor.PulseAll(gate);
        }
    }
    private Sys4NativeSharedFiles952 Await952(Sys4NativeSaveRequest949 request)
    {
        if(request.SharedFiles952!=null)return request.SharedFiles952;
        lock(gate)
        {
            awaiting952=true;
            try{while(awaiting952&&!cancel)Monitor.Wait(gate);}finally{awaiting952=false;}
            if(refused952!=null)throw new StopException(State.Refused,Reason.PacketRefused,refused952);
            return supplied952??throw new StopException(State.Cancelled,Reason.CancelRequested);
        }
    }
    private static byte[]? Picture952(Sys4NativeSaveRequest949 request,Outcome result)
    {
        if(!request.ThumbnailDeferred952)return request.Thumbnail;
        try{var file=(byte[]?)request.TakeThumbnailSource952()!()?.Clone();RequireThumbnail(file);return file;}
        catch(Exception e){result.ThumbnailMissing=true;result.ThumbnailError=e;return null;}
    }
    private sealed class Item952
    {
        internal readonly string Name,Sha;internal readonly string? Old;internal readonly byte[]? Bytes; //Old: hash of the file to replace.
        internal Item952(string name,string sha,string? old,byte[]? bytes){Name=name;Sha=sha;Old=old;Bytes=bytes;}
        internal bool IsBackup=>Name.EndsWith(".BAK",StringComparison.Ordinal);
        internal bool IsMain=>Name==Shared+".DAT"||Name==ReadText+".DAT";
    }
    private static string Sha952(byte[] bytes)=>Sys4DevelopmentSaveCommit942.Hex(Sys4DevelopmentSaveCommit942.Hash(bytes));
    private static Sys4NativeSharedPacket952 ParseShared952(byte[] file)
    {
        if(file.Length<0x138)throw new InvalidDataException("Incomplete shared file.");
        return Sys4NativeSharedPacket952.FromDocument(Sys4NativeSaveContainer710.Read(file,64*1024*1024),file.AsSpan(8,0x100));
    }
    private static Sys4NativeReadTextPacket952 ParseReadText952(byte[] file)
    {if(file.Length<0x114)throw new InvalidDataException("Incomplete read-text file.");var packet=Sys4NativeReadTextPacket952.FromFile(file,file.AsSpan(8,0x100));
        if(packet.Intact==false)throw new InvalidDataException("Damaged read-text record.");return packet;}
    private static bool Valid952(string kind,byte[]? file)=>Valid952(kind,file,out _);
    private static bool Valid952(string kind,byte[]? file,out object? parsed)
    {
        parsed=null;if(file==null)return false;
        try{parsed=kind==Shared?(object)ParseShared952(file):ParseReadText952(file);return true;}
        catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException){return false;}
    }
    private static byte[]? ReadIfPresent(string path)=>File.Exists(path)?ReadAll(path):null;
    // The file a session must have been built from. Recover has to run first when
    // the main file is missing or damaged; a save never chooses a backup itself.
    private byte[]? Current952(string kind,string? originSha,out object? parsed)
    {
        byte[]? main=ReadIfPresent(Path.Combine(root,kind+".DAT"));parsed=null;
        if(main==null&&File.Exists(Path.Combine(root,kind+".BAK"))||main!=null&&!Valid952(kind,main,out parsed))throw new StopException(State.Refused,Reason.SharedDamaged);
        if((main==null?null:Sha952(main))!=originSha)throw new StopException(State.Refused,Reason.SharedOriginDiffers);
        return main;
    }

    // 963: one helper task per save. Only the save worker starts it and takes its
    // result; it reads one immutable packet and touches no file, store field, VM or
    // Unity object. Its refusal is thrown where the worker takes the result. A
    // save that ends earlier leaves it to finish unseen.
    private static (byte[] Payload,byte[] Packed) Pack963(Sys4NativeSharedPacket952 packet)
    {byte[] payload=packet.EncodePayload();return (payload,Sys4NativeSaveEncoder947.Pack963(payload));}
    private Outcome Run952(Sys4NativeSaveRequest949 request)
    {
        var result=new Outcome{Slot=request.Slot,Visibility=Visibility.Hidden};var total=Stopwatch.StartNew();var clock=Stopwatch.StartNew();
        double Lap(){double value=clock.Elapsed.TotalMilliseconds;clock.Restart();return value;}
        bool slotted=!request.SharedOnly956;
        string id=Guid.NewGuid().ToString("N"),stem=slotted?Path.GetFileNameWithoutExtension(DataName(request.Slot)):Shared+".DAT";
        string intent=Path.Combine(root,stem+"."+id+Intent952),commit=Path.Combine(root,stem+"."+id+Commit952);
        string Target(Item952 x)=>Path.Combine(root,x.Name);string Temp(Item952 x)=>Target(x)+"."+id+Partial952;
        string slotTemp=result.DataPath=Path.Combine(root,slotted?DataName(request.Slot):Shared+".DAT");slotTemp+="."+id+(slotted?Partial952:".unused956");
        var items=new List<Item952>();bool committed=false,mainReplaced=false;int published=0;
        try
        {
            Mark(result,Step.Started,root);
            string pictureName=slotted?ThumbnailName(request.Slot):"";
            if(slotted)Preflight(request,result.DataPath,Path.Combine(root,pictureName));
            else
            {
                Sys4DevelopmentSaveCommit942.NoLinks(root);
                if(Scan952().Count!=0||Scan().Count!=0)throw new StopException(State.Refused,Reason.UnfinishedEarlierSave);
            }
            byte[]? oldData=slotted?ReadIfPresent(result.DataPath):null,oldPicture=slotted?ReadIfPresent(Path.Combine(root,pictureName)):null; //Only 956 may find one here.
            byte[]? oldShared=Current952(Shared,request.Origin952!.SharedSha256,out var sharedBefore),oldText=Current952(ReadText,request.Origin952.ReadTextSha256,out var textBefore);
            var early=request.SharedFiles952?.Shared??request.EarlyShared963;
            var ahead=early==null?null:System.Threading.Tasks.Task.Factory.StartNew(()=>Pack963(early),CancellationToken.None,System.Threading.Tasks.TaskCreationOptions.LongRunning,System.Threading.Tasks.TaskScheduler.Default);
            byte[] data=Array.Empty<byte>(),payload,shared,sharedPayload,text,read;byte[]? picture;
            if(slotted){
            try{data=Sys4NativeSaveEncoder947.Encode(request.Packet,request.Header,request.Keys,request.History,out payload);}
            catch(Sys4NativeSaveRefusal947 e){throw new StopException(State.Refused,Reason.PacketRefused,e);}
            result.DataBytes=data.Length;result.DataSha256=Sha952(data);result.EncodeMs=Lap();Mark(result,Step.Encoded,root);
            WriteNew(result,slotTemp,data,Step.DataCreated,Step.DataChunk);Mark(result,Step.DataFlushed,slotTemp);result.WriteMs=Lap();
            read=ReadAll(slotTemp);if(!Sys4DevelopmentSaveCommit942.Same(read,data))throw new StopException(State.Failed,Reason.ReadBackDiffers);
            RequireCandidate(read,request,payload);result.VerifyMs=Lap();Mark(result,Step.ReadBackVerified,slotTemp);
            }
            var files=Await952(request);result.WaitMs=Lap();
            try
            {
                Sys4NativeSharedRefusal952.Require(ReferenceEquals(files.Origin,request.Origin952),Sys4NativeSharedField952.Origin,"differs from the request");
                Sys4NativeSharedRefusal952.Require(!request.RandomAfter952.HasValue||files.Draws.RandomBefore==request.RandomAfter952,Sys4NativeSharedField952.ContainerDraws,"do not directly follow the numbered-file draws");
                if(slotted)Sys4NativeSharedRefusal952.Require(files.Header.FormatTag==request.Header.FormatTag,Sys4NativeSharedField952.HeaderFormatTag,"differs from the numbered file");
                if(slotted)Sys4NativeSharedRefusal952.Require(files.Header.GameIdentity.SequenceEqual(request.Header.GameIdentity),Sys4NativeSharedField952.HeaderIdentity,"differs from the numbered file");
                var draws=files.Draws;var keys=Sys4NativeSaveEncoder947.Keys.FromNativeDraws(draws.High,draws.Low,draws.Divisor);
                var packed=ahead!=null&&ReferenceEquals(early,files.Shared)?ahead.GetAwaiter().GetResult():Pack963(files.Shared);
                sharedPayload=packed.Payload;shared=Sys4NativeSaveEncoder947.EncodeContainer(sharedPayload,files.Header,keys,default,packed.Packed);
                text=files.ReadText.Encode(files.Header.FormatTag,files.Header.GameIdentity);
                if(oldShared!=null)Sys4NativeSharedPacket952.RequireKeeps((Sys4NativeSharedPacket952)sharedBefore!,files.Shared);
                if(oldText!=null)Sys4NativeReadTextPacket952.RequireKeeps((Sys4NativeReadTextPacket952)textBefore!,files.ReadText);
            }
            catch(Exception e)when(e is Sys4NativeSaveRefusal947 or Sys4NativeSharedRefusal952){throw new StopException(State.Refused,Reason.PacketRefused,e);}
            picture=slotted?Picture952(request,result):null;
            void Add(string name,byte[] bytes,byte[]? old)=>items.Add(new Item952(name,Sha952(bytes),old==null?null:Sha952(old),bytes));
            void AddMain(string kind,byte[] bytes,byte[]? old)
            {if(old!=null)Add(kind+".BAK",old,ReadIfPresent(Path.Combine(root,kind+".BAK")));Add(kind+".DAT",bytes,old);}
            AddMain(Shared,shared,oldShared);AddMain(ReadText,text,oldText);if(picture!=null)Add(pictureName,picture,oldPicture);if(slotted)Add(DataName(request.Slot),data,oldData);
            if(picture!=null)result.ThumbnailSha256=items[items.Count-2].Sha;result.SharedSha256=Sha952(shared);result.ReadTextSha256=Sha952(text);result.EncodeMs+=Lap();
            var plan=new StringBuilder("KMSAVETX952-1\n");foreach(var x in items)plan.Append(x.Name).Append(' ').Append(x.Sha).Append(' ').Append(x.Old??"-").Append('\n');
            WriteNew(result,intent,Encoding.ASCII.GetBytes(plan.Append("end\n").ToString()),null,null);Mark(result,Step.IntentWritten,intent);
            foreach(var x in items)if(Temp(x)!=slotTemp){WriteNew(result,Temp(x),x.Bytes!,Step.DataCreated,Step.DataChunk);Mark(result,Step.DataFlushed,Temp(x));}
            result.WriteMs+=Lap();
            foreach(var x in items)
            {
                read=ReadAll(Temp(x));if(!Sys4DevelopmentSaveCommit942.Same(read,x.Bytes!))throw new StopException(State.Failed,Reason.ReadBackDiffers);
                if(x.Name==Shared+".DAT")RequireShared952(read,sharedPayload,files);else if(x.Name==ReadText+".DAT")RequireReadText952(read,text,files);
            }
            result.VerifyMs+=Lap();Mark(result,Step.ReadBackVerified,root);
            Sys4DevelopmentSaveCommit942.NoLinks(root);
            Mark(result,Step.BeforeThumbnailPublish,intent); //Last point where cancellation is honoured.
            RequireTargets952(items);
            Rename952(intent,commit,false);committed=true;Mark(result,Step.IntentWritten,commit,false);
            foreach(var x in items)
            {
                bool last=published==items.Count-1;if(last)Mark(result,Step.BeforeDataPublish,Temp(x),false);
                Publish952(Temp(x),Target(x),x);published++;mainReplaced|=x.IsMain;
                if(last)result.Visibility=Visibility.Visible;
                Mark(result,last?Step.DataPublished:Step.ThumbnailPublished,Target(x),false);
            }
            foreach(var x in items)if(!Sys4DevelopmentSaveCommit942.Same(ReadAll(Target(x)),x.Bytes!))
            {
                // Never list a damaged slot. Recover settles the rest from the marker.
                if(slotted&&published==items.Count&&x.Name==DataName(request.Slot)){File.Move(Target(x),Temp(x));result.Visibility=Visibility.Hidden;}
                throw new StopException(State.Pending,Reason.PublishedFileDiffers);
            }
            result.State=State.Saved;Mark(result,Step.FinalVerified,root,false);File.Delete(commit);Mark(result,Step.IntentRemoved,root,false);
        }
        catch(Exception error)
        {
            bool saved=result.State==State.Saved;Classify(result,error);
            if(saved)result.State=State.Saved;                                              //Only the marker clean-up failed.
            else if(published==items.Count&&committed)result.State=result.Visibility==Visibility.Visible&&result.Reason!=Reason.PublishedFileDiffers?State.SavedUnverified:State.Pending;
            else if(!committed&&!File.Exists(commit))Undo(intent);
            else if(!mainReplaced)Undo(commit); //At most SAVE.BAK changed, and it now equals SAVE.DAT.
            else result.State=State.Pending;
        }
        result.PublishMs=Lap();return Finish(result,id,total);

        // The marker goes first: without it the remaining files mean "undo".
        void Undo(string marker)
        {
            try{File.Delete(marker);File.Delete(slotTemp);foreach(var x in items)File.Delete(Temp(x));}
            catch(Exception e)when(IsFileError(e)){if(File.Exists(commit))result.State=State.Pending;}
        }
    }
    // Directly before the commit, because the wait for the game thread has no
    // limit: the main files are still the compared ones, a slot is still empty or
    // (956) still holds the files that its list showed, and no target blocks its
    // rename. Another program can still interfere between this check and the renames.
    private void RequireTargets952(List<Item952> items)
    {
        foreach(var x in items)
        {
            string target=Path.Combine(root,x.Name);if(Blocked952(target))throw new StopException(State.Refused,Reason.AccessDenied);
            if(x.IsBackup)continue;var now=ReadIfPresent(target);
            if((now==null?null:Sha952(now))!=x.Old)throw new StopException(State.Refused,x.IsMain?Reason.SharedOriginDiffers:x.Name.EndsWith(".STH",StringComparison.Ordinal)?Reason.ThumbnailExists:Reason.SlotExists);
        }
    }
    private static bool Blocked952(string path)=>Directory.Exists(path)||File.Exists(path)&&(File.GetAttributes(path)&FileAttributes.ReadOnly)!=0;
    private static void RequireShared952(byte[] file,byte[] payload,Sys4NativeSharedFiles952 files)
    {
        try
        {
            var document=Sys4NativeSaveContainer710.Read(file,payload.Length+8);var header=new byte[document.Header.Length];files.Header.Write(header,payload.Length+8);
            if(!document.Header.Span.SequenceEqual(header)||!document.Payload.Span.SequenceEqual(payload)||!Sys4DevelopmentSaveCommit942.Same(Sys4NativeSharedPacket952.FromDocument(document,file.AsSpan(8,0x100)).EncodePayload(),payload))
                throw new InvalidDataException("Reconstructed shared file differs from the submitted packet.");
        }
        catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException){throw new StopException(State.Failed,Reason.CandidateRejected,e);}
    }
    private static void RequireReadText952(byte[] file,byte[] expected,Sys4NativeSharedFiles952 files)
    {
        try
        {
            if(!Sys4DevelopmentSaveCommit942.Same(ParseReadText952(file).Encode(files.Header.FormatTag,files.Header.GameIdentity),expected))
                throw new InvalidDataException("Reconstructed read-text file differs from the submitted packet.");
        }
        catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException){throw new StopException(State.Failed,Reason.CandidateRejected,e);}
    }

    // One rename inside the folder. A slot file replaces only the old file that
    // its plan names (956); without one it never replaces anything.
    private static void Rename952(string from,string to,bool replace)
    {
        const uint ReplaceExisting=1,WriteThrough=8;
        if(MoveFileExW(from,to,WriteThrough|(replace?ReplaceExisting:0)))return;
        int error=Marshal.GetLastWin32Error();string text="Rename to "+Path.GetFileName(to)+" failed; Windows error "+error+".";
        if(error==5)throw new UnauthorizedAccessException(text);throw new IOException(text,unchecked((int)0x80070000)|error);
    }
    private static void Publish952(string temporary,string target,Item952 item)
    {
        try{Rename952(temporary,target,item.IsMain||item.IsBackup||item.Old!=null);}
        catch(Exception e)when(IsFileError(e))
        {
            // The folder decides whether an operation that reported an error took place.
            bool moved=false;try{moved=!File.Exists(temporary)&&Matches(target,item.Sha);}catch(Exception other)when(IsFileError(other)){}
            if(!moved)throw;
        }
    }
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    [return:MarshalAs(UnmanagedType.Bool)]
    private static extern bool MoveFileExW(string from,string to,uint flags);

    private sealed class Unfinished952
    {internal int Slot=-1;internal string Id="";internal string? Intent,Commit;internal readonly List<string> Files=new List<string>();}
    // Files that only Recover may settle, whoever left them. Reads the folder list only.
    internal bool Unfinished956{get{lock(gate)return !active&&!closed&&Scan952().Count!=0;}}
    private List<Unfinished952> Scan952()
    {
        var found=new SortedDictionary<string,Unfinished952>(StringComparer.Ordinal);
        foreach(var path in Directory.GetFiles(root))
        {
            var match=Temporary952.Match(Path.GetFileName(path));if(!match.Success)continue;string id=match.Groups[1].Value;
            if(!found.TryGetValue(id,out var x))found.Add(id,x=new Unfinished952{Id=id});
            x.Files.Add(path);var slot=Slot952.Match(Path.GetFileName(path));if(slot.Success)x.Slot=int.Parse(slot.Groups[1].Value,System.Globalization.CultureInfo.InvariantCulture);
            if(match.Groups[2].Value=="intent952")x.Intent=path;else if(match.Groups[2].Value=="commit952")x.Commit=path;
        }
        return new List<Unfinished952>(found.Values);
    }
    private static List<Item952>? ReadPlan952(string path)
    {
        var lines=Encoding.ASCII.GetString(ReadAll(path)).Split('\n');var items=new List<Item952>();
        if(lines.Length<5||lines[0]!="KMSAVETX952-1"||lines[lines.Length-2]!="end"||lines[lines.Length-1].Length!=0)return null;
        for(int n=1;n<lines.Length-2;n++)
        {
            var part=lines[n].Split(' ');
            if(part.Length!=3||part[1].Length!=64||part[2]!="-"&&part[2].Length!=64||!Regex.IsMatch(part[0],@"\A(?:(?:SAVE|RT)\.(?:DAT|BAK)|SAVE[0-9]{2,3}\.(?:DAT|STH))\z"))return null;
            items.Add(new Item952(part[0],part[1],part[2]=="-"?null:part[2],null));
        }
        return items;
    }
    // Repeatable: a crash inside recovery leaves a state that the next call settles.
    private void Recover952(List<Recovery> done)
    {
        bool conflict=false;
        foreach(var x in Scan952())
        {
            var action=RecoveryAction.RolledBack;
            if(x.Commit!=null)
            {
                var plan=ReadPlan952(x.Commit);action=plan==null?RecoveryAction.Conflict:Finish952(x,plan);
                if(action==RecoveryAction.Conflict){conflict=true;done.Add(new Recovery(x.Slot,action,x.Files));continue;} //Reported and left untouched.
            }
            foreach(var path in x.Files)if(path!=x.Commit&&path!=x.Intent)File.Delete(path);
            if(x.Intent!=null)File.Delete(x.Intent);if(x.Commit!=null)File.Delete(x.Commit);
            done.Add(new Recovery(x.Slot,action,x.Files));
        }
        if(!conflict)foreach(string kind in new[]{Shared,ReadText})Repair952(kind,done);
    }
    private RecoveryAction Finish952(Unfinished952 x,List<Item952> plan)
    {
        string Target(Item952 i)=>Path.Combine(root,i.Name);string Temp(Item952 i)=>Target(i)+"."+x.Id+Partial952;
        string Kind(Item952 i)=>i.Name.StartsWith(ReadText,StringComparison.Ordinal)?ReadText:Shared;
        // Decide first, so that a conflict changes nothing.
        foreach(var i in plan)
        {
            if((i.IsMain||i.IsBackup||i.Old!=null)&&!Matches(Target(i),i.Sha)&&Blocked952(Target(i)))return RecoveryAction.Conflict; //Read-only, or a folder.
            if(!i.IsMain)continue;var now=ReadIfPresent(Target(i));string? sha=now==null?null:Sha952(now);
            if(sha!=null&&sha!=i.Sha&&sha!=i.Old&&Valid952(Kind(i),now))return RecoveryAction.Conflict; //Another program wrote it.
        }
        bool moved=false,slot=true,kept=false,old=false;
        foreach(var i in plan)
        {
            if(Matches(Target(i),i.Sha))continue;
            bool ready=Matches(Temp(i),i.Sha);
            if(i.IsMain||i.IsBackup)
            {
                // A lost new file keeps the old main file, or Repair952 restores it.
                if(ready){Publish952(Temp(i),Target(i),i);moved=true;}
                else if(i.IsMain&&Valid952(Kind(i),ReadIfPresent(Target(i))))kept=true; //Older than the slot; say so.
            }
            else if(ready&&slot&&!Directory.Exists(Target(i))&&(!File.Exists(Target(i))||i.Old!=null&&Matches(Target(i),i.Old))){Publish952(Temp(i),Target(i),i);moved=true;}
            else{slot=false;old=i.Old!=null&&i.Name.EndsWith(".DAT",StringComparison.Ordinal)&&Matches(Target(i),i.Old);}
        }
        if(slot&&kept)return RecoveryAction.SharedNotUpdated;
        if(slot)return moved?RecoveryAction.RolledForward:RecoveryAction.CompletedEarlier;
        // The slot cannot be completed: withdraw what is ours, keep foreign files.
        foreach(var i in plan)if(!i.IsMain&&!i.IsBackup&&Matches(Target(i),i.Sha))File.Delete(Target(i));
        return old?RecoveryAction.OldSlotKept:RecoveryAction.SlotDropped;
    }
    // 956, once per root, before the first session: a new root starts from
    // copies of the player's imported shared files, so the origin that the
    // session compares is this root's own file. RT.DAT first, SAVE.DAT last;
    // without SAVE.DAT and slots the root is still new. False: nothing to do.
    internal bool SeedShared956(byte[] shared,byte[] readText)
    {
        if(shared==null||readText==null)throw new ArgumentNullException();
        lock(gate)
        {
            if(active||closed)throw new InvalidOperationException("Seeding needs an open, idle store.");
            Sys4DevelopmentSaveCommit942.NoLinks(root);string main=Path.Combine(root,Shared+".DAT"),text=Path.Combine(root,ReadText+".DAT");
            if(File.Exists(main))return false;
            foreach(var path in Directory.GetFiles(root))
            {string name=Path.GetFileName(path);if(name!=OwnerName&&name!=ReadText+".DAT")throw new IOException("The save folder has no SAVE.DAT but holds "+name+"; it is not a new folder.");}
            if(!Valid952(Shared,shared)||!Valid952(ReadText,readText))throw new InvalidDataException("The imported shared files are not complete.");
            foreach(var (target,bytes,replace) in new[]{(text,readText,true),(main,shared,false)})
            {
                string temporary=target+"."+Guid.NewGuid().ToString("N")+Partial952;WriteNew(new Outcome(),temporary,bytes,null,null);
                if(!Sys4DevelopmentSaveCommit942.Same(ReadAll(temporary),bytes))throw new IOException("A copied shared file failed its read-back check.");
                Rename952(temporary,target,replace);
            }
            return true;
        }
    }
    // Main thread, at start and after 009: the current file bytes, or null.
    internal byte[]? ReadFile956(string name)=>ReadIfPresent(Path.Combine(root,name));
    //40CBB0 takes SAVE.BAK when SAVE.DAT does not open or decode. It has no such
    // retry for RT.DAT (40CFE6..40D045); restoring RT.BAK is a port addition.
    private void Repair952(string kind,List<Recovery> done)
    {
        string main=Path.Combine(root,kind+".DAT"),backup=Path.Combine(root,kind+".BAK");
        var now=ReadIfPresent(main);if(Valid952(kind,now))return;
        var saved=ReadIfPresent(backup);if(now==null&&saved==null)return;
        if(!Valid952(kind,saved)){done.Add(new Recovery(-1,RecoveryAction.Conflict,new[]{main,backup}));return;}
        string id=Guid.NewGuid().ToString("N"),temporary=main+"."+id+Partial952;var none=new Outcome();
        if(now!=null)WriteNew(none,main+"."+id+".damaged952",now,null,null); //Evidence; never deleted here.
        WriteNew(none,temporary,saved!,null,null);
        if(!Sys4DevelopmentSaveCommit942.Same(ReadAll(temporary),saved!))throw new IOException("Restored shared file failed its read-back check.");
        Rename952(temporary,main,true);done.Add(new Recovery(-1,RecoveryAction.RestoredFromBackup,new[]{main}));
    }
}
}
