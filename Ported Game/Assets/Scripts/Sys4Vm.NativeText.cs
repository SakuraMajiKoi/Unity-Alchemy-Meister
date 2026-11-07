#nullable enable
using System;
namespace Kamidori.Scripting
{
internal interface ISys4PreparedNativeTextCommands
{
    bool IsOwnedBy(Sys4Vm vm, Sys4NativeSurfaceGeometryRegistry sources);
    bool FormatNumeric(int value, int width, uint flags, ref int x, byte[] output, out int length);
    bool DrawText(int slot, int x, int y, string text);
    bool DrawAnsi(int slot, int x, int y, byte[] text, int length);
}
// 163D0/52320 workers are separately owned: selecting a color/effect also rebuilds fonts.
// Implementations must use prepared native profiles; command dispatch never falls back to GDI.
internal interface ISys4PreparedNativeFontCommands
{
    bool IsOwnedBy(Sys4Vm vm, Sys4NativeSurfaceGeometryRegistry sources);
    bool SetSizeAndRebuild(int requestedSize);
    bool Rebuild();
}
internal interface ISys4PreparedNativeFontSelectionCommands:ISys4PreparedNativeFontCommands
{
    //2C080 logs absent catalog family, then raw writes/rebuild/primary history/logical face/rotated history.
    bool SelectFaceAndRebuild(string face);
}
// 0041D500 writes 355D8, 50C/18E90=-size and 510/18E94=-(size/2), then tail-calls 44EFE0
// (secondary and rotated-secondary GDI fonts, TEXTMETRIC 490, scaled 355CC/355D0/355D4).
internal interface ISys4PreparedNativeSecondaryFontCommands
{
    bool IsOwnedBy(Sys4Vm vm, Sys4NativeSurfaceGeometryRegistry sources);
    bool RebuildSecondary(int requestedSize);
}
internal interface ISys4PreparedNativeFontCatalogCommands
{
    bool IsOwnedBy(Sys4Vm vm, Sys4NativeSurfaceGeometryRegistry sources);
    int Count();
    string Name(int index);
    bool Find(string query,out int index);
}
public sealed partial class Sys4Vm
{
    private ISys4PreparedNativeTextCommands? nativeTextCommands;
    private readonly byte[] nativeNumericTextBytes = new byte[32];
    private bool nativeTextCommandActive;
    private ISys4PreparedNativeFontCommands? nativeFontCommands;
    private bool nativeFontCommandActive;
    private ISys4PreparedNativeFontCatalogCommands? nativeFontCatalogCommands;
    private bool nativeFontCatalogCommandActive;
    private bool TryNativeFontSelectionInstruction(Sys4NativeRecordRegistry records,Sys4Script script,Sys4Instruction instruction,out string? error)
    {
        error=null;
        if(nativeFontCommands is not ISys4PreparedNativeFontSelectionCommands producer||!producer.IsOwnedBy(this,records.Surfaces))return false;
        if(nativeFontCommandActive||nativeTextCommandActive||nativeFontCatalogCommandActive)
        {error="Native font selection command reentry requires separate recovery";return false;}
        if(instruction.ArgumentCount!=1){error="Native font selection argument count mismatch";return false;}
        EntryControlState.SetProgress(3);
        var face=ReadString(script,instruction.Argument(0),out error);if(error!=null)return false;
        nativeFontCommandActive=true;
        try
        {
            if(producer.SelectFaceAndRebuild(face))return true;
            error="Native font family selection remains unprepared";return false;
        }
        finally{nativeFontCommandActive=false;}
    }
    internal void PrepareNativeFontCatalogCommands(ISys4PreparedNativeFontCatalogCommands producer)
    {
        var sources = _nativeRangeRenderPass?.NativeRecordRegistry?.Surfaces;
        if(producer==null||sources==null||!sources.SourceSetupAllowed||nativeFontCatalogCommandActive||nativeFontCommandActive||nativeTextCommandActive||!producer.IsOwnedBy(this,sources))
            throw new InvalidOperationException("Native font catalog producer requires current inactive VM/source-table owner.");
        nativeFontCatalogCommands=producer;
    }
    private bool TryNativeFontCatalogInstruction(Sys4NativeRecordRegistry records,Sys4Script script,Sys4Instruction instruction,out string? error)
    {
        error=null;var producer=nativeFontCatalogCommands;
        if(producer==null||!producer.IsOwnedBy(this,records.Surfaces))return false;
        if(instruction.Opcode!=0x2de&&producer is Sys4PreparedNativeFontCatalogCommands catalog&&!catalog.EnumerationPrepared)return false;
        if(nativeFontCatalogCommandActive||nativeFontCommandActive||nativeTextCommandActive)
        {error="Native font catalog command reentry requires separate recovery";return false;}
        var count=instruction.Opcode==0x2dc?1:2;
        if(instruction.ArgumentCount!=count){error="Native font catalog argument count mismatch";return false;}
        EntryControlState.SetProgress(1+2*count);nativeFontCatalogCommandActive=true;
        try
        {
            if(instruction.Opcode==0x2dc)return TryWrite(instruction.Argument(0),producer.Count(),ref error);
            if(instruction.Opcode==0x2dd)
            {
                var index=Read(instruction.Argument(1),out error);if(error!=null)return false;
                var name=producer.Name(index);
                if(!TryResolveStringAddress(instruction.Argument(0),out var destination,out error))return false;
                WriteStringAddress(destination,name);return true;
            }
            var query=ReadString(script,instruction.Argument(1),out error);if(error!=null)return false;
            if(!producer.Find(query,out var result)){error="Native font catalog query remains unprepared";return false;}
            return TryWrite(instruction.Argument(0),result,ref error);
        }
        finally{nativeFontCatalogCommandActive=false;}
    }
    internal void PrepareNativeFontCommands(ISys4PreparedNativeFontCommands producer)
    {
        var sources = _nativeRangeRenderPass?.NativeRecordRegistry?.Surfaces;
        if (producer == null || sources == null || !sources.SourceSetupAllowed || nativeFontCommandActive || nativeTextCommandActive || nativeFontCatalogCommandActive || !producer.IsOwnedBy(this, sources))
            throw new InvalidOperationException("Native font producer requires current inactive VM/source-table owner.");
        nativeFontCommands = producer;
    }
    private bool TryNativeFontInstruction(Sys4NativeRecordRegistry records, Sys4Instruction instruction, out string? error)
    {
        error = null; var producer = nativeFontCommands;
        if (producer == null || !producer.IsOwnedBy(this, records.Surfaces)) return false;
        if (nativeFontCommandActive || nativeTextCommandActive || nativeFontCatalogCommandActive)
        { error = "Native font command reentry requires separate recovery"; return false; }
        if (instruction.ArgumentCount != 1)
        { error = "Native font argument count mismatch"; return false; }
        EntryControlState.SetProgress(3);
        var value = Read(instruction.Argument(0), out error); if (error != null) return false;
        nativeFontCommandActive = true;
        try
        {
            switch (instruction.Opcode)
            {
                case 0x75: TextState.SetFontSize(value); break;
                case 0x76: TextState.SetColor(false, value); break;
                case 0x77: TextState.SetColor(true, value); break;
                case 0x78: TextState.SetNativeField55C(value); break;
                case 0x2bd: TextState.SetFontWeightEnabled(value); break;
                case 0x2db: TextState.SetNativeField313D0(value); break;
            }
            if (instruction.Opcode == 0x75 ? producer.SetSizeAndRebuild(value) : producer.Rebuild()) return true;
            error = "Native selected font rebuild remains unprepared"; return false;
        }
        finally { nativeFontCommandActive = false; }
    }
    private bool TryNativeSecondaryFontInstruction(Sys4NativeRecordRegistry records,Sys4Instruction instruction,out string? error)
    {
        error=null;
        if(nativeFontCommands is not ISys4PreparedNativeSecondaryFontCommands producer||!producer.IsOwnedBy(this,records.Surfaces))return false;
        if(nativeFontCommandActive||nativeTextCommandActive||nativeFontCatalogCommandActive)
        {error="Native secondary font command reentry requires separate recovery";return false;}
        if(instruction.ArgumentCount!=1){error="Native secondary font argument count mismatch";return false;}
        EntryControlState.SetProgress(3);
        var value=Read(instruction.Argument(0),out error);if(error!=null)return false;
        nativeFontCommandActive=true;
        try
        {
            TextState.SetSecondaryFontSize(value);
            if(producer.RebuildSecondary(value))return true;
            error="Native secondary font rebuild remains unprepared";return false;
        }
        finally{nativeFontCommandActive=false;}
    }
    internal void PrepareNativeTextCommands(ISys4PreparedNativeTextCommands producer)
    {
        var sources = _nativeRangeRenderPass?.NativeRecordRegistry?.Surfaces;
        if (producer == null || sources == null || !sources.SourceSetupAllowed || nativeTextCommandActive || nativeFontCommandActive || nativeFontCatalogCommandActive || !producer.IsOwnedBy(this, sources))
            throw new InvalidOperationException("Native text producer requires current inactive VM/source-table owner.");
        nativeTextCommands = producer;
    }
    private bool TryNativeTextInstruction(Sys4NativeRecordRegistry records, Sys4Script script, Sys4Instruction instruction, out string? error)
    {
        error = null; var producer = nativeTextCommands;
        if (producer == null || !producer.IsOwnedBy(this, records.Surfaces)) return false;
        if (nativeTextCommandActive || nativeFontCommandActive || nativeFontCatalogCommandActive) { error = "Native text command reentry requires separate recovery"; return false; }
        var numeric = instruction.Opcode == 0x205; var count = numeric ? 6 : 4;
        if (instruction.ArgumentCount != count) { error = "Native text argument count mismatch"; return false; }
        EntryControlState.SetProgress(1 + 2 * count);
        nativeTextCommandActive = true;
        try
        {
            if (!numeric)
            {
                var y = Read(instruction.Argument(2), out error); if (error != null) return false;
                var x = Read(instruction.Argument(1), out error); if (error != null) return false;
                var text = ReadNativePresentation698(script, instruction.Argument(3), out error); if (error != null) return false;
                var slot = Read(instruction.Argument(0), out error); if (error != null) return false;
                if (producer.DrawText(slot, x, y, text)) return true;
                error = "Native selected font/source/text producer remains unprepared"; return false;
            }
            var origin = Read(instruction.Argument(1), out error); if (error != null) return false;
            var flags = Read(instruction.Argument(5), out error); if (error != null) return false;
            var width = Read(instruction.Argument(4), out error); if (error != null) return false;
            var value = Read(instruction.Argument(3), out error); if (error != null) return false;
            if (!producer.FormatNumeric(value, width, unchecked((uint)flags), ref origin, nativeNumericTextBytes, out var length))
            { error = "Native selected-font extent/formatter remains unprepared"; return false; }
            if ((uint)length >= 32 || nativeNumericTextBytes[length] != 0)
            { error = "Native prepared formatter output is incomplete"; return false; }
            var top = Read(instruction.Argument(2), out error); if (error != null) return false;
            var id = Read(instruction.Argument(0), out error); if (error != null) return false;
            if (producer.DrawAnsi(id, origin, top, nativeNumericTextBytes, length)) return true;
            error = "Native selected font/source/text producer remains unprepared"; return false;
        }
        finally { nativeTextCommandActive = false; }
    }
}
}
