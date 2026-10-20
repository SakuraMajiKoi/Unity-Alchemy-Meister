#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Kamidori.Legacy;
using Kamidori.Scripting;
using Kamidori.Vfs;

namespace Kamidori.Runtime
{

public sealed class WorkspaceSaveInfo
{
    public string Path { get; }
    public int InputCount { get; }
    public int MessageCount { get; }
    public string MessageText { get; }

    public WorkspaceSaveInfo(string path, int inputCount, int messageCount, string messageText)
    {
        Path = path;
        InputCount = inputCount;
        MessageCount = messageCount;
        MessageText = messageText;
    }
}

// Validated read-only input to development bootstrap. Decoding does not create,
// mutate or replace a GameSession, and is not canonical-owner restoration.
internal sealed class WorkspaceCheckpoint
{
    internal readonly string Path,ActiveScript,MessageText;
    internal readonly int Version,StopOffset,PendingCount,AcknowledgementCount;
    internal readonly uint StopOpcode;
    internal readonly IReadOnlyList<Sys4InputSnapshot> Inputs;
    internal readonly IReadOnlyList<WorkspaceHostEvent> HostEvents;
    internal readonly WorkspaceStartupConfiguration? Configuration;
    internal readonly WorkspaceMovieJournal? Movies;
    internal readonly WorkspaceHostClockJournal? Clock;
    internal WorkspaceCheckpoint(string path,int version,string activeScript,uint opcode,int offset,int pending,int acknowledged,
        string text,IReadOnlyList<Sys4InputSnapshot> inputs,IReadOnlyList<WorkspaceHostEvent> events,
        WorkspaceStartupConfiguration? configuration,WorkspaceMovieJournal? movies,WorkspaceHostClockJournal? clock)
    {Path=path;Version=version;ActiveScript=activeScript;StopOpcode=opcode;StopOffset=offset;PendingCount=pending;AcknowledgementCount=acknowledged;
        MessageText=text;Inputs=inputs;HostEvents=events;Configuration=configuration;Movies=movies;Clock=clock;}
}

public static class WorkspaceSaveService
{
    private static readonly byte[] FileMagic = Encoding.ASCII.GetBytes("KAMIPORTSAVE");
    private const int FormatVersion = 4;
    private const int NativeFormatVersion = 5;
    private const int MaximumInputCount = 2_000_000;
    private const int MaximumHostEventCount = 100_000;
    // The September 30 field checkpoint predates host-event journaling. Its
    // checksum identifies the one witnessed Skip control activation.
    private const string LegacyFieldCheckpointSha256 =
        "00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2";
    public const string QuickSaveFileName = "QUICKSAVE.KPS";

    public static string SaveDirectory => TitleAssetResolver.ResolveWorkspaceSaveDirectory();
    public static string QuickSavePath => Path.Combine(SaveDirectory, QuickSaveFileName);
    public static bool QuickSaveExists => File.Exists(QuickSavePath);

    public static WorkspaceSaveInfo SaveQuick(GameSession session, IReadOnlyVfs vfs) =>
        Save(session, vfs, QuickSavePath);

    public static WorkspaceSaveInfo Save(GameSession session, IReadOnlyVfs vfs, string path)
    {
        if (session.Prologue == null || session.Screen != GameScreen.PrologueReady)
            throw new InvalidOperationException("Save requires an active game.");
        session.ValidateNativeSavePolicy();
        if(session.Prologue.Vm.RenderState.MovieState.Movies.Count!=0||session.MovieJournal.HasRetainedPicture)
            throw new InvalidOperationException("Save during active movie playback is not yet supported.");
        path = RequireWorkspaceSavePath(path);
        Directory.CreateDirectory(SaveDirectory);
        var payload = BuildPayload(session, vfs);
        var checksum = Hash(payload);
        var temporaryPath = path + ".tmp";
        var backupPath = path + ".bak";
        using (var stream = new FileStream(temporaryPath, FileMode.Create, FileAccess.Write, FileShare.None))
        using (var writer = new BinaryWriter(stream, Encoding.UTF8, false))
        {
            writer.Write(FileMagic);
            writer.Write(payload.Length);
            writer.Write(payload);
            writer.Write(checksum);
            stream.Flush(true);
        }
        if (File.Exists(path))
            File.Replace(temporaryPath, path, backupPath, true);
        else
            File.Move(temporaryPath, path);
        return Describe(session, path);
    }

    public static WorkspaceSaveInfo LoadQuick(GameSession session, IReadOnlyVfs vfs) =>
        Load(session, vfs, QuickSavePath);

    public static WorkspaceSaveInfo Load(GameSession session, IReadOnlyVfs vfs, string path)
    {
        var checkpoint=ReadCheckpoint(vfs,path);
        return RestoreValidatedCheckpoint(session,vfs,checkpoint);
    }

    internal static WorkspaceCheckpoint ReadCheckpoint(IReadOnlyVfs vfs,string path)
    {
        path = RequireWorkspaceSavePath(path);
        var bytes = File.ReadAllBytes(path);
        using var stream = new MemoryStream(bytes, false);
        using var reader = new BinaryReader(stream, Encoding.UTF8, false);
        var magic = reader.ReadBytes(FileMagic.Length);
        if (!Equal(magic, FileMagic))
            throw new InvalidDataException("Workspace save magic differs.");
        var payloadLength = reader.ReadInt32();
        if (payloadLength < 0 || payloadLength > bytes.Length - FileMagic.Length - sizeof(int) - 32)
            throw new InvalidDataException("Workspace save payload length is invalid.");
        var payload = reader.ReadBytes(payloadLength);
        var expectedChecksum = reader.ReadBytes(32);
        if (stream.Position != stream.Length || !Equal(Hash(payload), expectedChecksum))
            throw new InvalidDataException("Workspace save checksum differs.");

        IReadOnlyList<Sys4InputSnapshot> inputs;
        IReadOnlyList<WorkspaceHostEvent> hostEvents;
        string activeScript;
        uint stopOpcode;
        int stopOffset;
        int pendingCount;
        int acknowledgementCount;
        string messageText;
        WorkspaceStartupConfiguration? startupConfiguration=null;
        WorkspaceMovieJournal? movieJournal=null;
        WorkspaceHostClockJournal? hostClock=null;
        int version;
        using (var payloadStream = new MemoryStream(payload, false))
        using (var payloadReader = new BinaryReader(payloadStream, Encoding.UTF8, false))
        {
            version = payloadReader.ReadInt32();
            if (version is not (1 or 2 or 3 or FormatVersion or NativeFormatVersion))
                throw new InvalidDataException("Workspace save version is unsupported.");
            var startupHash = payloadReader.ReadBytes(32);
            var sceneHash = payloadReader.ReadBytes(32);
            if (!Equal(startupHash, Hash(vfs.Resolve("GAMESTART.BIN").ReadAllBytes())) ||
                !Equal(sceneHash, Hash(vfs.Resolve("SC0000.BIN").ReadAllBytes())))
                throw new InvalidDataException("Workspace save belongs to different startup scripts.");
            activeScript = payloadReader.ReadString();
            stopOpcode = payloadReader.ReadUInt32();
            stopOffset = payloadReader.ReadInt32();
            pendingCount = payloadReader.ReadInt32();
            acknowledgementCount = payloadReader.ReadInt32();
            messageText = payloadReader.ReadString();
            inputs = ReadInputs(payloadReader);
            hostEvents = version >= 2
                ? ReadHostEvents(payloadReader, inputs.Count)
                : BitConverter.ToString(Hash(bytes)).Replace("-", "") == LegacyFieldCheckpointSha256
                    ? new[] { new WorkspaceHostEvent(5164, WorkspaceHostEventKind.ToggleSkipAllText) }
                    : Array.Empty<WorkspaceHostEvent>();
            if(version>=3)startupConfiguration=WorkspaceStartupConfiguration.Read(payloadReader);
            if(version>=4)movieJournal=WorkspaceMovieJournal.Read(payloadReader);
            if(version>=NativeFormatVersion)hostClock=WorkspaceHostClockJournal.Read(payloadReader,inputs.Count);
            if (payloadStream.Position != payloadStream.Length)
                throw new InvalidDataException("Workspace save has trailing payload data.");
        }

        return new WorkspaceCheckpoint(path,version,activeScript,stopOpcode,stopOffset,pendingCount,acknowledgementCount,
            messageText,inputs,hostEvents,startupConfiguration,movieJournal,hostClock);
    }

    private static WorkspaceSaveInfo RestoreValidatedCheckpoint(GameSession session,IReadOnlyVfs vfs,WorkspaceCheckpoint checkpoint)
    {
        var inputs=checkpoint.Inputs;var hostEvents=checkpoint.HostEvents;var hostClock=checkpoint.Clock;
        var activeScript=checkpoint.ActiveScript;var stopOpcode=checkpoint.StopOpcode;var stopOffset=checkpoint.StopOffset;
        var pendingCount=checkpoint.PendingCount;var acknowledgementCount=checkpoint.AcknowledgementCount;var messageText=checkpoint.MessageText;
        if (!session.TryRestoreRecordedInputs(inputs, hostEvents,checkpoint.Configuration,checkpoint.Movies,hostClock,out var replayError) || session.Prologue == null)
            throw new InvalidDataException($"Workspace save replay failed: {replayError}");
        var vm = session.Prologue.Vm;
        var trace = session.Prologue.VmTrace;
        if (trace.ActiveScriptName != activeScript || trace.StopOpcode != stopOpcode ||
            trace.StopByteOffset != stopOffset ||
            vm.TextState.MessageAcknowledgementPendingCount != pendingCount ||
            vm.TextState.MessageAcknowledgementCount != acknowledgementCount ||
            vm.TextState.LastText != messageText)
        {
            session.ReturnToTitle();
            throw new InvalidDataException(
                $"Workspace save replay outcome differs from recorded checkpoint: " +
                $"script={trace.ActiveScriptName}/{activeScript}, " +
                $"opcode=0x{trace.StopOpcode:X}/0x{stopOpcode:X}, " +
                $"offset=0x{trace.StopByteOffset:X}/0x{stopOffset:X}, " +
                $"pending={vm.TextState.MessageAcknowledgementPendingCount}/{pendingCount}, " +
                $"acknowledged={vm.TextState.MessageAcknowledgementCount}/{acknowledgementCount}, " +
                $"text_equal={vm.TextState.LastText == messageText}.");
        }
        try{if(hostClock!=null)session.ResumeNativePresentation();}
        catch{session.ReturnToTitle();throw;}
        return new WorkspaceSaveInfo(checkpoint.Path, inputs.Count, pendingCount, messageText);
    }

    private static byte[] BuildPayload(GameSession session, IReadOnlyVfs vfs)
    {
        var prologue = session.Prologue!;
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, Encoding.UTF8, true))
        {
            writer.Write(session.NativeTimingJournal==null?FormatVersion:NativeFormatVersion);
            writer.Write(Hash(vfs.Resolve("GAMESTART.BIN").ReadAllBytes()));
            writer.Write(Hash(vfs.Resolve("SC0000.BIN").ReadAllBytes()));
            writer.Write(prologue.VmTrace.ActiveScriptName);
            writer.Write(prologue.VmTrace.StopOpcode);
            writer.Write(prologue.VmTrace.StopByteOffset);
            writer.Write(prologue.Vm.TextState.MessageAcknowledgementPendingCount);
            writer.Write(prologue.Vm.TextState.MessageAcknowledgementCount);
            writer.Write(prologue.Vm.TextState.LastText ?? "");
            WriteInputs(writer, session.RecordedInputs);
            WriteHostEvents(writer, session.RecordedHostEvents, session.RecordedInputs.Count);
            (session.StartupConfiguration??throw new InvalidOperationException("Initial replay configuration is absent.")).Write(writer);
            session.MovieJournal.Write(writer);
            session.NativeTimingJournal?.Write(writer,session.RecordedInputs.Count);
        }
        return stream.ToArray();
    }

    private static void WriteInputs(BinaryWriter writer, IReadOnlyList<Sys4InputSnapshot> inputs)
    {
        if (inputs.Count > MaximumInputCount)
            throw new InvalidOperationException($"Checkpoint input history exceeds {MaximumInputCount} frames.");
        writer.Write(inputs.Count);
        var runCountPosition = writer.BaseStream.Position;
        writer.Write(0);
        var runCount = 0;
        for (var index = 0; index < inputs.Count;)
        {
            var value = inputs[index];
            var repeat = 1;
            while (index + repeat < inputs.Count && Same(value, inputs[index + repeat]))
                repeat++;
            writer.Write(repeat);
            WriteInput(writer, value);
            runCount++;
            index += repeat;
        }
        var end = writer.BaseStream.Position;
        writer.BaseStream.Position = runCountPosition;
        writer.Write(runCount);
        writer.BaseStream.Position = end;
    }

    private static IReadOnlyList<Sys4InputSnapshot> ReadInputs(BinaryReader reader)
    {
        var inputCount = reader.ReadInt32();
        var runCount = reader.ReadInt32();
        if (inputCount < 0 || inputCount > MaximumInputCount || runCount < 0 || runCount > inputCount)
            throw new InvalidDataException("Workspace save input history size is invalid.");
        var inputs = new List<Sys4InputSnapshot>(inputCount);
        for (var run = 0; run < runCount; run++)
        {
            var repeat = reader.ReadInt32();
            if (repeat <= 0 || inputs.Count + repeat > inputCount)
                throw new InvalidDataException("Workspace save input run is invalid.");
            var input = ReadInput(reader);
            for (var copy = 0; copy < repeat; copy++)
                inputs.Add(input);
        }
        if (inputs.Count != inputCount)
            throw new InvalidDataException("Workspace save input history is incomplete.");
        return inputs;
    }

    private static void WriteHostEvents(BinaryWriter writer,
        IReadOnlyList<WorkspaceHostEvent> events, int inputCount)
    {
        if (events.Count > MaximumHostEventCount)
            throw new InvalidOperationException("Workspace host event history exceeds its limit.");
        writer.Write(events.Count);
        var priorIndex = 0;
        foreach (var item in events)
        {
            if (item.InputIndex < priorIndex || item.InputIndex > inputCount)
                throw new InvalidOperationException("Workspace host event order is invalid.");
            writer.Write(item.InputIndex);
            writer.Write((byte)item.Kind);
            priorIndex = item.InputIndex;
        }
    }

    private static IReadOnlyList<WorkspaceHostEvent> ReadHostEvents(BinaryReader reader, int inputCount)
    {
        var count = reader.ReadInt32();
        if (count < 0 || count > MaximumHostEventCount)
            throw new InvalidDataException("Workspace host event count is invalid.");
        var events = new List<WorkspaceHostEvent>(count);
        var priorIndex = 0;
        for (var index = 0; index < count; index++)
        {
            var inputIndex = reader.ReadInt32();
            var kind = (WorkspaceHostEventKind)reader.ReadByte();
            if (inputIndex < priorIndex || inputIndex > inputCount ||
                kind is not (WorkspaceHostEventKind.ToggleAutoMessage or
                    WorkspaceHostEventKind.ToggleSkipAllText or
                    WorkspaceHostEventKind.YieldAfterAimReturn or
                    WorkspaceHostEventKind.ActivateNativePresentation))
                throw new InvalidDataException("Workspace host event is invalid.");
            events.Add(new WorkspaceHostEvent(inputIndex, kind));
            priorIndex = inputIndex;
        }
        return events;
    }

    private static void WriteInput(BinaryWriter writer, Sys4InputSnapshot input)
    {
        writer.Write(input.IsAvailable);
        writer.Write(input.PhysicalLeftButtonDown);
        writer.Write(input.PhysicalRightButtonDown);
        writer.Write(input.SwapMouseButtons);
        writer.Write(input.CursorX);
        writer.Write(input.CursorY);
        writer.Write(input.HeldActionMask);
        writer.Write(input.TriggeredActionMask);
    }

    private static Sys4InputSnapshot ReadInput(BinaryReader reader) => new(
        reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadBoolean(),
        reader.ReadInt32(), reader.ReadInt32(), reader.ReadUInt32(), reader.ReadUInt32());

    private static bool Same(Sys4InputSnapshot left, Sys4InputSnapshot right) =>
        left.IsAvailable == right.IsAvailable &&
        left.PhysicalLeftButtonDown == right.PhysicalLeftButtonDown &&
        left.PhysicalRightButtonDown == right.PhysicalRightButtonDown &&
        left.SwapMouseButtons == right.SwapMouseButtons &&
        left.CursorX == right.CursorX && left.CursorY == right.CursorY &&
        left.HeldActionMask == right.HeldActionMask &&
        left.TriggeredActionMask == right.TriggeredActionMask;

    private static byte[] Hash(byte[] bytes)
    {
        using var sha = SHA256.Create();
        return sha.ComputeHash(bytes);
    }

    private static bool Equal(byte[] left, byte[] right)
    {
        if (left.Length != right.Length)
            return false;
        var difference = 0;
        for (var index = 0; index < left.Length; index++)
            difference |= left[index] ^ right[index];
        return difference == 0;
    }

    private static string RequireWorkspaceSavePath(string path)
    {
        var root = Path.GetFullPath(SaveDirectory).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        var fullPath = Path.GetFullPath(path);
        if (!fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Save path must remain inside Ported Game/Saves.");
        return fullPath;
    }

    private static WorkspaceSaveInfo Describe(GameSession session, string path)
    {
        var text = session.Prologue?.Vm.TextState.LastText ?? "";
        var count = session.Prologue?.Vm.TextState.MessageAcknowledgementPendingCount ?? 0;
        return new WorkspaceSaveInfo(path, session.RecordedInputs.Count, count, text);
    }
}
}
