#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
//464960/464830 layout construction;58C10/44EE10 startup;453CD0 and44F650.
//Numeric layout/history plus bounded pristine native reset ownership.
//Glyph emission, populated read-text queue and non-D3D/error policies remain open.
internal sealed class Sys4NativeAdvLayouts
{
    internal sealed class Layout
    {
        private readonly uint[] words=new uint[0xe0/4];
        private readonly bool[] known=new bool[0xe0/4];
        private readonly uint[] resetRecord=new uint[5];
        internal bool ResetRecordWritten {get;private set;}
        internal uint ResetRecordWord(int word)=>ResetRecordWritten&&(uint)word<5?resetRecord[word]:throw new InvalidOperationException("ADV reset record not written");
        internal Layout()
        {
            foreach(var offset in new[]{4,0x24,0x28,0x58,0x64,0x68,0x6c,0x70,0x84,0x88,0xa8,0xac,0xb0,0xb4,0xb8,0xbc,0xc0,0xc4,0xc8,0xcc})Set(offset,0);
            Set(8,2);Set(0x1c,10);Set(0x20,15);Set(0x74,0x3f800000);Set(0x78,0x3f800000);
        }
        internal uint Word(int offset)
        {if(offset<0||offset>=0xe0||(offset&3)!=0||!known[offset/4])throw new NotSupportedException("Unwritten native ADV layout field remains unknown");return words[offset/4];}
        internal void Set(int offset,int value){words[offset/4]=unchecked((uint)value);known[offset/4]=true;}
        internal void BeginEmptyResetRecord()
        {
            //454A80 snapshots deferred cursor/overflow bounds into five-word record.
            resetRecord[0]=0;resetRecord[1]=Word(0x1c);resetRecord[2]=Word(0x20);resetRecord[3]=Word(0x24);resetRecord[4]=Word(0x28);ResetRecordWritten=true;
        }
        internal void ResetEmptyGlyphState()
        {
            //4544E0 clears the constructor-empty text/glyph state. No glyph
            //emission is admitted through this bounded startup owner yet.
            foreach(var offset in new[]{0xac,0xb0,0xa8,0xb8,0xbc,0xb4,0xc0,0xc4,0xc8,0xcc,0x88})Set(offset,0);
        }
    }
    internal readonly Sys4NativeSurfaceGeometryRegistry Sources;
    private readonly Layout[] layouts=new Layout[10]; //44EE10 ten0xE0 allocations.
    private readonly List<(int Slot,int RecordIndex)> history=new List<(int,int)>();
    private readonly bool[] groupStart=new bool[10];
    internal int CurrentSlot {get;}=1; //58C10 after native layout reinitialization.
    internal int HistoryCount=>history.Count;
    private int historyCursor,historySelection;
    private bool cursorKnown;
    private bool freshBlockOwnership;
    private readonly uint[] legacyDescriptors=new uint[300],legacyBackup=new uint[300];
    internal bool FreshBlockOwnership=>freshBlockOwnership;
    internal int BlockResetCount {get;private set;}
    internal int LastBlockWordOffset {get;private set;}=-1; //405300 initial5800C.
    //Only native timer+18 configuration is recovered here. Origin/NextTick
    //and live wait-indicator advancement require the actual recorded clock owner.
    internal int WaitIndicatorPeriod {get;private set;}=500; //40C2B0->44C930.
    private int? waitIndicatorFollowLastGlyph;
    internal int WaitIndicatorFollowLastGlyph=>waitIndicatorFollowLastGlyph??throw new NotSupportedException("Native wait-indicator anchoring has no reached write");
    internal void SetWaitIndicatorFollowLastGlyph(int value)=>waitIndicatorFollowLastGlyph=value; //41D5F0 engine14EA8, no boolean coercion.
    internal void SetWaitIndicatorPeriod(int period)=>WaitIndicatorPeriod=period==0?1:period;
    internal void ConfigureWaitIndicator(ReadOnlySpan<int> args)
    {
        if(args.Length!=10)throw new ArgumentException("Native wait-indicator descriptor requires ten words");
        var layout=Require(args[0]);
        //44F750 copies ten words to layout3C..60. Native integer overflow wraps.
        layout.Set(0x3c,args[3]);layout.Set(0x40,args[4]);layout.Set(0x44,args[5]);
        layout.Set(0x48,unchecked(args[4]+args[6]));layout.Set(0x4c,unchecked(args[5]+args[7]));
        layout.Set(0x50,args[1]);layout.Set(0x54,args[2]);layout.Set(0x58,1);layout.Set(0x5c,args[8]);layout.Set(0x60,args[9]);
    }
    internal void InitializeFreshBlockOwnership()
    {
        if(freshBlockOwnership||history.Count!=0||!Sources.FreshDescriptorsInitialized)
            throw new InvalidOperationException("Fresh ADV block ownership requires reached engine descriptor initialization before script writes");
        //40C2B0->48CFE0 fills100 legacy inline descriptors and their backup.
        for(var n=0;n<100;n++){legacyDescriptors[n*3]=uint.MaxValue;legacyDescriptors[n*3+1]=legacyDescriptors[n*3+2]=0;}
        Array.Copy(legacyDescriptors,legacyBackup,300);freshBlockOwnership=true;
    }
    internal uint LegacyBackupWord(int offset)=>freshBlockOwnership&&(uint)offset<300?legacyBackup[offset]:throw new InvalidOperationException("Legacy ADV descriptor owner absent");
    internal void ResetPristineBlock(int slot,uint wordOffset,uint historyFlags5939C,Sys4NativeRecordRegistry records)
    {
        if(!freshBlockOwnership||!ReferenceEquals(records.Surfaces,Sources))
            throw new NotSupportedException("Native ADV reset requires same reached pristine engine/read-text owners");
        slot=Resolve(slot);var layout=layouts[slot];
        layout.BeginEmptyResetRecord();
        if(Sources.BeginTextureWriteForCommand(slot+20,out _)){
            try{if(!Sources.ZeroTextureRowsForCommand(slot+20,checked((int)layout.Word(0x80))))throw new NotSupportedException("Native ADV locked clear owner absent");}
            finally{if(!Sources.EndTextureWriteForCommand(slot+20))throw new InvalidOperationException("Native ADV clear failed to release texture lock");}
        }
        records.EraseRangeForCommand(unchecked((int)layout.Word(0x68)),unchecked((int)layout.Word(0x6c)));
        if((historyFlags5939C&0x80000000u)==0){history.Add((slot,0));groupStart[slot]=true;historyCursor=historySelection=history.Count-1;cursorKnown=true;}
        layout.ResetEmptyGlyphState(); //4544E0 runs after clear/erase/history.
        LastBlockWordOffset=unchecked((int)wordOffset);
        Array.Copy(legacyDescriptors,legacyBackup,300);Sources.CaptureDescriptorBackupForCommand();
        //46F690 constructs read-text queue460/464/470 all0; no producer
        //may enqueue through this scope.46FB90 then performs zero iterations.
        BlockResetCount++;
    }
    internal Sys4NativeAdvLayouts(Sys4NativeSurfaceGeometryRegistry sources,int drawMode,float factorX,float factorY)
    {
        Sources=sources??throw new ArgumentNullException(nameof(sources));
        if(!sources.SourceSetupAllowed||drawMode!=1||factorX!=1f||factorY!=1f)
            throw new NotSupportedException("Native ADV startup currently requires captured D3D draw-mode1 and unit physical scale");
        for(var n=0;n<layouts.Length;n++)layouts[n]=new Layout();
    }
    private int Resolve(int slot)
    {if(slot==0)slot=CurrentSlot;if((uint)slot>=10)throw new NotSupportedException("Native ADV invalid layout/error policy requires recovery");return slot;}
    internal Layout Require(int slot)=>layouts[Resolve(slot)];
    internal Layout RequireDirectSlot(int slot)=>((uint)slot<10)?layouts[slot]:throw new NotSupportedException("Native direct ADV layout index/error policy requires recovery");
    internal void SetIndicatorHandle(int slot,int handle)=>RequireDirectSlot(slot).Set(0x64,handle); //4210E0 direct table indexing;0 does not mean current.
    internal void SetGlyphRange(int slot,int first,int count){var layout=RequireDirectSlot(slot);layout.Set(0x68,first);layout.Set(0x6c,count);} //421130.
    internal bool GroupStart(int slot)=>groupStart[Resolve(slot)];
    internal (int Slot,int RecordIndex) HistoryAt(int index)=>history[index];
    internal int ReadHistoryCursor()=>cursorKnown?historyCursor:throw new NotSupportedException("Native history cursor has no reached write");
    internal void Define(int slot,int width,int height,int x,int y)
    {
        slot=Resolve(slot);var layout=layouts[slot];
        if(width<=0||height<=0||width>=8388608||height>=8388608)
            throw new NotSupportedException("Native ADV dimension/error policy outside reached domain");
        layout.Set(0xc,x);layout.Set(0x10,y);layout.Set(0x14,width);layout.Set(0x18,height);
        layout.Set(0x7c,width);layout.Set(0x80,height);layout.Set(0x24,width);layout.Set(0x28,height);
        //81FB0 forwards native ordinary kind0; no1F8 movie retirement and no clear.
        if(!Sources.CreateForCommand(slot+20,width,height,0))
            throw new NotSupportedException("Native ADV creation requires prepared canonical physical owner");
        //41C5C0 passes flags0, unlike the other revision's conditional history.
        //Retained record vector is empty during this startup scope. Glyph/history
        //record emission is blocked until its canonical owner is recovered.
        history.Add((slot,0));groupStart[slot]=true;
        historyCursor=historySelection=history.Count-1;cursorKnown=true;
    }
    internal void SetDeferredCursor(int slot,int x,int y)
    {var layout=Require(slot);layout.Set(0x1c,x);layout.Set(0x20,y);} //44F650 only these two words.
    internal void SetOverflowBounds(int slot,int right,int bottom)
    {var layout=Require(slot);layout.Set(0x24,right);layout.Set(0x28,bottom);} //44F680; no clear/history/glyph mutation.
}
public sealed partial class Sys4Vm
{
    private Sys4NativeAdvLayouts? nativeAdvLayouts;
    internal void AttachNativeAdvLayouts(Sys4NativeAdvLayouts owner)
    {
        if(nativeAdvLayouts!=null||owner==null||!OwnsNativeSourceTable(owner.Sources))
            throw new InvalidOperationException("Native ADV requires one same-VM canonical source owner");
        nativeAdvLayouts=owner;
    }
    private bool TryNativeAdvLayout(Sys4Instruction instruction,out string? error)
    {
        error=null;var count=instruction.Opcode==0x70?5:3;
        if(instruction.ArgumentCount!=count){error="Native ADV layout operand count differs";return false;}
        EntryControlState.SetProgress(1+2*count);
        var args=new int[count];for(var n=count-1;n>=0;n--){args[n]=Read(instruction.Argument(n),out error);if(error!=null)return false;}
        if(instruction.Opcode==0x70)nativeAdvLayouts!.Define(args[0],args[1],args[2],args[3],args[4]);
        else if(instruction.Opcode==0x79)nativeAdvLayouts!.SetDeferredCursor(args[0],args[1],args[2]);
        else nativeAdvLayouts!.SetOverflowBounds(args[0],args[1],args[2]);return true;
    }
    private bool TryNativeAdvReset(Sys4Instruction instruction,out string? error)
    {
        error=null;
        if(instruction.ArgumentCount!=1){error="Native ADV reset operand count differs";return false;}
        //No native timing/read-state inference from legacy BeginBlock snapshots.
        if(!nativeAdvLayouts!.FreshBlockOwnership||TextState.ReadTextSkipEnabled||
            _externalFrames.Count!=0||_activeNativeContextId.HasValue||NativeHostCallbackActive)return false;
        EntryControlState.SetProgress(3);var slot=Read(instruction.Argument(0),out error);if(error!=null)return false;
        nativeAdvLayouts.ResetPristineBlock(slot,instruction.WordOffset,TbState,_nativeRangeRenderPass!.NativeRecordRegistry!);
        //41C620 disabled-message:ReadTextSkip branch only writes7207C when set.
        if(TextState.NativeField7207C!=0)TextState.SetNativeField7207C(0);
        return true;
    }
    private bool TryNativeAdvHistoryFlag(Sys4Instruction instruction,out string? error)
    {
        error=null;if(instruction.ArgumentCount!=1){error="Native ADV history flag operand count differs";return false;}
        EntryControlState.SetProgress(3);
        //41D750 reads operand1 again when the first result is nonzero.
        var value=Read(instruction.Argument(0),out error);if(error!=null)return false;
        if(value==0){TbState=0x80000000u;return true;}
        value=Read(instruction.Argument(0),out error);if(error!=null)return false;
        if(value==1){TbState=0;return true;}
        error="Native ADV history flag outside recovered boolean error policy";return false;
    }
    private bool TryNativeAdvWaitIndicator(Sys4Instruction instruction,out string? error)
    {
        error=null;if(instruction.ArgumentCount!=11){error="Native grid wait-indicator expects eleven arguments";return false;}
        EntryControlState.SetProgress(23);
        var period=Read(instruction.Argument(10),out error);if(error!=null)return false;
        nativeAdvLayouts!.SetWaitIndicatorPeriod(period); //44C930 before other operand reads.
        Span<int> values=stackalloc int[10];
        for(var n=9;n>=0;n--){values[n]=Read(instruction.Argument(n),out error);if(error!=null)return false;}
        nativeAdvLayouts.ConfigureWaitIndicator(values);
        //4231E0 legacy surface33 creation runs only for DrawMode0; captured
        //owner construction requires native DrawMode1, so it is not reached.
        return true;
    }
    private bool TryNativeAdvIndicatorAnchor(Sys4Instruction instruction,out string? error)
    {
        error=null;if(instruction.ArgumentCount!=1){error="Native wait-indicator anchor expects one argument";return false;}
        EntryControlState.SetProgress(3);
        var value=Read(instruction.Argument(0),out error);if(error!=null)return false;
        nativeAdvLayouts!.SetWaitIndicatorFollowLastGlyph(value);return true;
    }
    private bool TryNativeAdvRecordRange(Sys4Instruction instruction,out string? error)
    {
        error=null;var count=instruction.Opcode==0x212?2:3;
        if(instruction.ArgumentCount!=count){error="Native ADV retained handle/range operand count differs";return false;}
        EntryControlState.SetProgress(1+2*count);Span<int> values=stackalloc int[3];
        for(var n=count-1;n>=0;n--){values[n]=Read(instruction.Argument(n),out error);if(error!=null)return false;}
        if(count==2)nativeAdvLayouts!.SetIndicatorHandle(values[0],values[1]);else nativeAdvLayouts!.SetGlyphRange(values[0],values[1],values[2]);return true;
    }
}
}
