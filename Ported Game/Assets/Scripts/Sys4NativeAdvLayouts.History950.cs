#nullable enable
using System;

namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeAdvLayouts
{
    // Messages restored from a file have no origin: they may stem from a protected
    // scene. Queries treat them as the end of the backlog and rendering refuses,
    // for every session. The records themselves stay complete for the next save.
    internal int HiddenRestoredHistoryQueries950{get;private set;}
    private bool IsRestored950(int record)=>(uint)record<(uint)textHistory.Count&&textHistory[record].Restored950!=null;
    private bool HideRestored950(int record)
    {if(!IsRestored950(record))return false;HiddenRestoredHistoryQueries950++;return true;}
    internal void DemandDisplayable950(int record)
    {if(IsRestored950(record))throw new NotSupportedException("Restored message history has no display admission");}
    private uint HistoryFlags950(int record)=>(uint)record<(uint)textHistory.Count?textHistory[record].Flags:
        throw new NotSupportedException("Native history group points past the last record; the native result is unknown");

    //455130 (opcode85,the loader and text-manager setup) resizes D24 and D34 to0.
    //It leaves cursors D6C/D70, pending starts D44, layouts and glyphs alone.
    internal void ClearHistory950(){textHistory.Clear();history.Clear();}

    //457C34..457D9E. Native writes neither cursor nor D44, so both stay as the
    //fresh candidate has them: the cursor is unknown until the next70/71.
    internal void RestoreHistory950(Sys4NativeHistory950 saved)
    {
        if(saved==null)throw new ArgumentNullException(nameof(saved));
        if(!freshBlockOwnership||textHistory.Count!=0||history.Count!=0||cursorKnown)
            throw new InvalidOperationException("Saved message history needs a fresh private candidate owner.");
        var loaded=saved.AfterNativeLoad();
        foreach(var group in loaded.Groups)history.Add((group.Slot,group.RecordIndex));
        foreach(var r in loaded.Records)textHistory.Add(new TextHistoryRecord(r));
    }

    // Both live vectors, unfiltered, including the last message and open groups.
    internal Sys4NativeHistory950 CaptureHistory950(bool opaquePresentation)
    {
        var groups=new Sys4NativeHistory950.Group[history.Count];
        for(int n=0;n<groups.Length;n++)groups[n]=new Sys4NativeHistory950.Group(history[n].Slot,history[n].RecordIndex);
        var records=new Sys4NativeHistory950.Record[textHistory.Count];
        for(int n=0;n<records.Length;n++)
        {
            var r=textHistory[n];
            if(r.Restored950!=null){records[n]=r.Restored950;continue;}
            // A guarded session records an opaque ID in place of each message.
            // Writing that would overwrite the player's real history.
            Sys4NativeHistory950.Require(!opaquePresentation||r.Text.Length==0,"a guarded session holds placeholder messages");
            records[n]=new Sys4NativeHistory950.Record(r.Slot,r.Left,r.Top,r.Right,r.Bottom,r.Color550,r.Color554,r.Color558,r.Effect55C,r.Size313D4,r.Flags,Bytes950(r.Text));
        }
        return new Sys4NativeHistory950(groups,records);
    }
    private static byte[] Bytes950(string text)
    {
        int end=text.IndexOf('\0');if(end>=0)text=text.Substring(0,end); //457AC0 copies up to the terminator.
        var bytes=Sys4TextEncoding.ShiftJis.GetBytes(text);
        Sys4NativeHistory950.Require(Sys4TextEncoding.ShiftJis.GetString(bytes)==text,"a live message is not representable in the native code page");
        return bytes;
    }
}
public sealed partial class Sys4Vm
{
    // For the writer's appendedHistory argument: CaptureNativeHistory950().Write().
    internal Sys4NativeHistory950 CaptureNativeHistory950()
    {
        if(nativeAdvLayouts==null)throw new InvalidOperationException("Message history needs the canonical ADV layout owner.");
        return nativeAdvLayouts.CaptureHistory950(OpaqueNativePresentation698?.Invoke()==true||OpaqueNativeTextReads698!=opaqueReadsAtHistoryClear950);
    }
    // A guard can end before the save (Replay): placeholders read since the last
    // clear may still be in the history, so they refuse as well.
    private int opaqueReadsAtHistoryClear950;
    private void ClearNativeHistory950(){nativeAdvLayouts!.ClearHistory950();opaqueReadsAtHistoryClear950=OpaqueNativeTextReads698;}
}
}
